using System.Net.Sockets;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Gm;
using Game.Server.Net;
using Game.Server.Rng;
using Game.Server.World;
using Game.Shared.Combat;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;
using Game.Shared.Skill;
using Xunit;

namespace Game.Tests
{
    /// <summary>M2-G3: nạp/đồng bộ kỹ năng lớp 1, chọn phái (MAP_002), chỉ số bị động, hồi linh lực và lệnh GM.</summary>
    public class SkillServerTests
    {
        [Fact]
        public void SyncLearned_LearnsLayer1WithinLevel_SkipsHigherLevelAndChanTruyen()
        {
            StaticData data = CreateSkillData();
            data.TryGetMap(LevelUpTests.MapId, out MapDef mapDef);
            var map = new MapInstance(mapDef, 1, data, new XorShiftRandom(7));
            PlayerEntity player = LevelUpTests.AddPlayer(data, map, level: 3);
            player.Record.SectId = "SECT_KIM";

            int addedAt3 = PlayerSkills.SyncLearned(data, player);

            Assert.Equal(2, addedAt3);
            Assert.True(player.SkillsDirty);
            Assert.Equal(1, player.SkillLevels["SKL_KIM_A01"]);
            Assert.Equal(1, player.SkillLevels["SKL_KIM_P01"]);
            Assert.False(player.SkillLevels.ContainsKey("SKL_KIM_A03"));
            Assert.False(player.SkillLevels.ContainsKey("SKL_KIM_A06a"));
            Assert.False(player.SkillLevels.ContainsKey("SKL_KIM_A05"));

            // Lên cấp 5 mở thêm SKL_KIM_A03; gọi lại lần nữa không thêm trùng.
            player.Record.Level = 5;
            Assert.Equal(1, PlayerSkills.SyncLearned(data, player));
            Assert.Equal(1, player.SkillLevels["SKL_KIM_A03"]);
            Assert.Equal(0, PlayerSkills.SyncLearned(data, player));

            // Kiểm tra thứ tự CSV và thời gian hồi chiêu còn lại trong BuildSlots.
            player.SkillReadyMs["SKL_KIM_A01"] = 5000;
            player.SkillReadyMs["SKL_KIM_A03"] = 1000;
            SkillSlot[] slots = PlayerSkills.BuildSlots(data, player, nowMs: 2000);
            Assert.Equal(3, slots.Length);
            Assert.Equal("SKL_KIM_A01", slots[0].SkillId);
            Assert.Equal(3000, slots[0].CdRemainMs);
            Assert.Equal("SKL_KIM_A03", slots[1].SkillId);
            Assert.Equal(0, slots[1].CdRemainMs);
            Assert.Equal("SKL_KIM_P01", slots[2].SkillId);
        }

        [Fact]
        public void SectChoose_ChecksMapAndLayer1_AndRejectsSecondChoice()
        {
            StaticData data = CreateSkillData();
            var map001 = new MapDef("MAP_001", "Vương Gia Thôn", 40, 30);
            var map002 = new MapDef("MAP_002", "Hằng Nhạc Trấn", 40, 30);
            data.AddMap(map001);
            data.AddMap(map002);

            var world = new GameWorld(data, null, new RngService(1), 30);
            var session = new ClientSession(new TcpClient(), null);
            var record = new PlayerRecord { PlayerId = 42, Name = "TánTu", Gender = "M", Level = 3, MapId = "MAP_001", X = 5, Y = 5 };
            world.Join(session, record, 1, "MAP_001", 5, 5);
            Assert.True(world.TryGetPlayer(42, out PlayerEntity player));

            // Phái lớp 2 chưa mở.
            Assert.Equal(ErrorCode.PhaiChuaMo, world.ApplySectChoice(player, "SECT_THO", enforcePlayerRules: true, 1000, out _));

            // Sai map (MAP_001 ≠ MAP_002) → XA_BAN_TUYEN.
            Assert.Equal(ErrorCode.XaBanTuyen, world.ApplySectChoice(player, "SECT_KIM", enforcePlayerRules: true, 1000, out _));
            Assert.Null(player.Record.SectId);

            // Chuyển sang MAP_002 → chọn phái thành công, có chiêu và chỉ số phái.
            world.ChangeMap(player, map002, 10f, 10f);
            Assert.Null(world.ApplySectChoice(player, "SECT_KIM", enforcePlayerRules: true, 1000, out SectChooseOk ok));
            Assert.Equal("SECT_KIM", player.Record.SectId);
            Assert.Equal(Element.Kim, player.Element);
            Assert.Equal(MoveRules.SpeedFromBp(11000), player.Speed);
            Assert.True(player.SkillLevels.ContainsKey("SKL_KIM_A01"));
            Assert.True(player.SkillLevels.ContainsKey("SKL_KIM_P01"));
            Assert.True(player.SaveDirty);
            Assert.True(player.SkillsDirty);
            Assert.NotNull(ok);
            Assert.Equal("SECT_KIM", ok.SectId);
            Assert.Equal(2, ok.Skills.Length);
            Assert.Equal(player.MpMax, ok.MpMax);

            // Chọn lần 2 → DA_CO_PHAI.
            Assert.Equal(ErrorCode.DaCoPhai, world.ApplySectChoice(player, "SECT_KIM", enforcePlayerRules: true, 2000, out _));
        }

        [Fact]
        public void ApplyLevelStats_AppliesPassiveAtkCritMpAndMpRegen()
        {
            StaticData data = CreateSkillData();
            data.TryGetMap(LevelUpTests.MapId, out MapDef mapDef);
            var map = new MapInstance(mapDef, 1, data, new XorShiftRandom(7));
            PlayerEntity player = LevelUpTests.AddPlayer(data, map, level: 10);

            StatBlock baseStats = StatCalculator.CalculateBaseStats(10);
            Assert.Equal(baseStats.Atk, player.Stats.Atk);
            Assert.Equal(baseStats.Mp, player.MpMax);

            player.SkillLevels["SKL_KIM_P01"] = 1;
            player.SkillLevels["SKL_KIM_P02"] = 1;
            player.SkillLevels["SKL_THUY_P01"] = 1;
            player.Mp = 99999;

            PlayerProgress.ApplyLevelStats(data, player);

            long expectedAtk = baseStats.Atk * (StatBlock.BaseBp + 200) / StatBlock.BaseBp;
            long expectedMp = baseStats.Mp * (StatBlock.BaseBp + 300) / StatBlock.BaseBp;
            Assert.Equal(expectedAtk, player.Stats.Atk);
            Assert.Equal(baseStats.CritBp + 100, player.Stats.CritBp);
            Assert.Equal(expectedMp, player.MpMax);
            Assert.Equal(expectedMp, player.Mp);
            Assert.Equal(100, player.MpRegenBonusBp);

            // Cấp chiêu 10 dùng giá trị lv10 (ATK +1200 bp).
            player.SkillLevels["SKL_KIM_P01"] = 10;
            PlayerProgress.ApplyLevelStats(data, player);
            Assert.Equal(baseStats.Atk * (StatBlock.BaseBp + 1200) / StatBlock.BaseBp, player.Stats.Atk);
        }

        [Fact]
        public void RegenPlayers_RestoresMpAtOutOfCombatAndInCombatRates()
        {
            StaticData data = CreateSkillData();
            data.TryGetMap(LevelUpTests.MapId, out MapDef mapDef);
            var map = new MapInstance(mapDef, 1, data, new XorShiftRandom(7));
            PlayerEntity player = LevelUpTests.AddPlayer(data, map, level: 10);

            // Đầy HP vẫn phải hồi MP bình thường.
            player.Hp = player.HpMax;
            player.Mp = 0;

            // Nhịp đầu (now=50): ngoài chiến đấu hồi 300 bp (3% của 400 = 12).
            map.Tick(0.05f, 50);
            long outOfCombatGain = player.MpMax * 300 / StatBlock.BaseBp;
            Assert.Equal(outOfCombatGain, player.Mp);

            // Cộng thêm bị động +100 bp → tổng 400 bp (4% của 400 = 16).
            player.MpRegenBonusBp = 100;
            map.Tick(0.05f, 50 + MapInstance.RegenIntervalMs);
            long bonusGain = player.MpMax * 400 / StatBlock.BaseBp;
            Assert.Equal(outOfCombatGain + bonusGain, player.Mp);

            // Trong chiến đấu hồi 100 bp (không cộng bị động).
            player.MpRegenBonusBp = 0;
            long combatTick = 50 + MapInstance.RegenIntervalMs * 2L;
            player.LastCombatMs = combatTick - 500;
            map.Tick(0.05f, combatTick);
            long inCombatGain = player.MpMax * 100 / StatBlock.BaseBp;
            Assert.Equal(outOfCombatGain + bonusGain + inCombatGain, player.Mp);
        }

        [Fact]
        public void GmCommands_PhaiAndMp_BypassMapAndResetCleanly()
        {
            StaticData data = CreateSkillData();
            data.AddMap(new MapDef("MAP_001", "Vương Gia Thôn", 40, 30));
            var world = new GameWorld(data, null, new RngService(1), 30);
            var gm = new GmCommandHandler(world);
            var session = new ClientSession(new TcpClient(), null);
            var record = new PlayerRecord { PlayerId = 99, Name = "ThửGM", Gender = "M", Level = 3, MapId = "MAP_001", X = 5, Y = 5 };
            world.Join(session, record, 1, "MAP_001", 5, 5);
            Assert.True(world.TryGetPlayer(99, out PlayerEntity player));

            // /phai trên MAP_001 vẫn đặt được phái.
            gm.Run(null, "/phai ThửGM KIM");
            Assert.Equal("SECT_KIM", player.Record.SectId);
            Assert.Equal(2, player.SkillLevels.Count);

            // /mp hồi đầy linh lực.
            player.Mp = 1;
            gm.Run(null, "/mp ThửGM");
            Assert.Equal(player.MpMax, player.Mp);

            // /phai NONE bỏ phái và xoá chiêu đã học.
            gm.Run(null, "/phai ThửGM NONE");
            Assert.Null(player.Record.SectId);
            Assert.Empty(player.SkillLevels);
        }

        private static StaticData CreateSkillData()
        {
            StaticData data = LevelUpTests.CreateData();
            data.AddSect(new SectDef("SECT_KIM", Element.Kim, ranged: false, normalAttackBp: 10000, speedBp: 11000));
            data.AddSect(new SectDef("SECT_THO", Element.Tho, ranged: false, normalAttackBp: 7000, speedBp: 10000));

            data.Skills.AddSkill(new SkillRow
            {
                Id = "SKL_KIM_A01",
                SectId = "SECT_KIM",
                Slot = "A01",
                Active = true,
                MoLevel = 1,
                ChanTruyen = "",
                Shape = SkillShape.Don,
                Ten = "Phong Nhận Trảm"
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = "SKL_KIM_A03",
                SectId = "SECT_KIM",
                Slot = "A03",
                Active = true,
                MoLevel = 5,
                ChanTruyen = "",
                Shape = SkillShape.Luot,
                Ten = "Lưu Quang Bộ"
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = "SKL_KIM_A05",
                SectId = "SECT_KIM",
                Slot = "A05",
                Active = true,
                MoLevel = 1,
                ChanTruyen = "",
                Shape = SkillShape.TronDiem,
                Ten = "Vạn Kiếm Quy Tông"
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = "SKL_KIM_A06a",
                SectId = "SECT_KIM",
                Slot = "A06a",
                Active = true,
                MoLevel = 1,
                ChanTruyen = "A",
                Shape = SkillShape.Buff,
                Ten = "Kiếm Tâm Thông Minh"
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = "SKL_KIM_P01",
                SectId = "SECT_KIM",
                Slot = "P01",
                Active = false,
                MoLevel = 3,
                ChanTruyen = "",
                Shape = SkillShape.BiDong,
                EffectsBiDong = new[] { "EF_KIM_P01_1" },
                Ten = "Kim Cốt Quyết"
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = "SKL_KIM_P02",
                SectId = "SECT_KIM",
                Slot = "P02",
                Active = false,
                MoLevel = 10,
                ChanTruyen = "",
                Shape = SkillShape.BiDong,
                EffectsBiDong = new[] { "EF_KIM_P02_1" },
                Ten = "Phong Hành Quyết"
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = "SKL_THUY_P01",
                SectId = "SECT_THUY",
                Slot = "P01",
                Active = false,
                MoLevel = 3,
                ChanTruyen = "",
                Shape = SkillShape.BiDong,
                EffectsBiDong = new[] { "EF_THUY_P01_1", "EF_THUY_P01_2" },
                Ten = "Huyền Thủy Tâm"
            });

            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_KIM_P01_1",
                Loai = "STAT_MOD",
                MucTieu = "SELF",
                GiaTriLv1 = 200,
                GiaTriLv10 = 1200,
                ChiSo = "ATK"
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_KIM_P02_1",
                Loai = "STAT_MOD",
                MucTieu = "SELF",
                GiaTriLv1 = 100,
                GiaTriLv10 = 800,
                ChiSo = "CRIT"
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_THUY_P01_1",
                Loai = "STAT_MOD",
                MucTieu = "SELF",
                GiaTriLv1 = 300,
                GiaTriLv10 = 1500,
                ChiSo = "MP"
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_THUY_P01_2",
                Loai = "STAT_MOD",
                MucTieu = "SELF",
                GiaTriLv1 = 100,
                GiaTriLv10 = 500,
                ChiSo = "MP_REGEN"
            });

            data.Skills.AddLayer1Skill("SKL_KIM_A01");
            data.Skills.AddLayer1Skill("SKL_KIM_A03");
            data.Skills.AddLayer1Skill("SKL_KIM_A06a");
            data.Skills.AddLayer1Skill("SKL_KIM_P01");
            data.Skills.AddLayer1Skill("SKL_KIM_P02");
            return data;
        }
    }
}
