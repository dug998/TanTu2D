using System.Net.Sockets;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Net;
using Game.Server.World;
using Game.Shared.Combat;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;
using Game.Shared.Skill;
using Xunit;

namespace Game.Tests
{
    /// <summary>M2-G4: tung chiêu, bộ xử lý effect, buff trên người/quái và vùng kỹ năng trên server.</summary>
    public class SkillFlowTests
    {
        private const string MapId = "MAP_T";
        private const int MapW = 40;
        private const int MapH = 30;

        private const string SkillDon = "SKL_T_DON";
        private const string SkillAoe = "SKL_T_AOE";
        private const string SkillLuot = "SKL_T_LUOT";
        private const string SkillCombo = "SKL_T_COMBO";
        private const string SkillFreeze = "SKL_T_FREEZE";
        private const string SkillZone = "SKL_T_ZONE";
        private const string SkillPassive = "SKL_T_PASSIVE";

        private const string BuffThieu = "BUFF_THIEU";
        private const string BuffDongBang = "BUFF_DONGBANG";
        private const string BuffCham = "BUFF_CHAM";

        [Fact]
        public void Cast_ValidatesLearnedControlCooldownMpAndRange()
        {
            StaticData data = CreateTestData(aggressive: false, soCon: 1);
            MapInstance map = CreateMap(data);
            MobEntity mob = map.Mobs[0];
            mob.X = 11f;
            mob.Y = 10f;
            PlayerEntity player = AddPlayer(map, 10f, 10f);

            // Chưa học chiêu.
            Assert.Equal(ErrorCode.ChuaHocChieu, SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillDon, TargetId = mob.Id }, 1000));

            // Chiêu bị động không tung được.
            player.SkillLevels[SkillPassive] = 1;
            Assert.Equal(ErrorCode.ChuaHocChieu, SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillPassive, TargetId = mob.Id }, 1000));

            // Học chiêu chủ động.
            player.SkillLevels[SkillDon] = 1;

            // Thiếu linh lực.
            player.Mp = 0;
            Assert.Equal(ErrorCode.ThieuLinhLuc, SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillDon, TargetId = mob.Id }, 1000));
            player.Mp = player.MpMax;

            // Ngoài tầm (tầm 2 + dung sai 0,5 = 2,5 ô).
            mob.X = 15f;
            Assert.Equal(ErrorCode.NgoaiTam, SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillDon, TargetId = mob.Id }, 1000));
            mob.X = 11f;

            // Tung thành công rồi tung lại trong lúc hồi chiêu.
            Assert.Null(SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillDon, TargetId = mob.Id }, 1000));
            Assert.Equal(ErrorCode.HoiChieu, SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillDon, TargetId = mob.Id }, 2000));

            // Bị khống chế không tung được chiêu.
            data.Skills.TryGetBuff(BuffDongBang, out BuffRow freezeRow);
            player.Buffs.Apply(freezeRow, mob.Id, 0, 2000, 3000, 10, 1);
            Assert.Equal(ErrorCode.BiKhongChe, SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillDon, TargetId = mob.Id }, 3000));
        }

        [Fact]
        public void Cast_Don_DealsDamageDeductsMpAndSetsCooldown()
        {
            StaticData data = CreateTestData(aggressive: false, soCon: 1);
            MapInstance map = CreateMap(data);
            MobEntity mob = map.Mobs[0];
            mob.X = 11.5f;
            mob.Y = 10f;
            PlayerEntity player = AddPlayer(map, 10f, 10f);
            player.SkillLevels[SkillDon] = 1;

            long mpBefore = player.Mp;
            long expectedCost = SkillMath.MpCost(player.MpMax, 500);
            const long now = 1000;

            string error = SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillDon, TargetId = mob.Id, Seq = 7 }, now);

            Assert.Null(error);
            Assert.True(mob.Hp < mob.HpMax);
            Assert.Equal(mpBefore - expectedCost, player.Mp);
            Assert.Equal(now + 1500, player.SkillReadyMs[SkillDon]);
        }

        [Fact]
        public void Cast_TronQuanh_HitsInsideRadiusAppliesBurnTicksDotAndExpires()
        {
            StaticData data = CreateTestData(aggressive: false, soCon: 3);
            MapInstance map = CreateMap(data);
            MobEntity inside1 = map.Mobs[0];
            MobEntity inside2 = map.Mobs[1];
            MobEntity outside = map.Mobs[2];
            inside1.X = 11f;
            inside1.Y = 10f;
            inside2.X = 10f;
            inside2.Y = 11.8f;
            outside.X = 15f;
            outside.Y = 10f;

            PlayerEntity player = AddPlayer(map, 10f, 10f);
            player.SkillLevels[SkillAoe] = 1;
            long now = 1000;

            string error = SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillAoe, Seq = 1 }, now);

            Assert.Null(error);
            Assert.True(inside1.Hp < inside1.HpMax);
            Assert.True(inside2.Hp < inside2.HpMax);
            Assert.Equal(outside.HpMax, outside.Hp);
            Assert.True(inside1.Buffs.Has(BuffThieu));
            Assert.True(inside2.Buffs.Has(BuffThieu));
            Assert.False(outside.Buffs.Has(BuffThieu));

            long hp1AfterCast = inside1.Hp;
            long hp2AfterCast = inside2.Hp;
            long expectedDotPerTick = player.Stats.Atk * 2000 / StatBlock.BaseBp;

            // 3 nhịp 1 giây: DOT đánh tại 2000, 3000, 4000 rồi hết hạn ở 4000.
            Run(map, ref now, 3000);

            Assert.Equal(hp1AfterCast - 3 * expectedDotPerTick, inside1.Hp);
            Assert.Equal(hp2AfterCast - 3 * expectedDotPerTick, inside2.Hp);
            Assert.Equal(outside.HpMax, outside.Hp);
            Assert.False(inside1.Buffs.Has(BuffThieu));
            Assert.False(inside2.Buffs.Has(BuffThieu));
        }

        [Fact]
        public void Cast_Luot_MovesExactDistanceHitsFirstMobAndClampsToMap()
        {
            StaticData data = CreateTestData(aggressive: false, soCon: 2);
            MapInstance map = CreateMap(data);
            MobEntity nearMob = map.Mobs[0];
            MobEntity farMob = map.Mobs[1];
            nearMob.X = 11.5f;
            nearMob.Y = 10f;
            farMob.X = 13f;
            farMob.Y = 10f;

            PlayerEntity player = AddPlayer(map, 10f, 10f);
            player.SkillLevels[SkillLuot] = 1;

            string error = SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillLuot, X = 20f, Y = 10f }, 1000);

            Assert.Null(error);
            Assert.Equal(14f, player.X, 3);
            Assert.Equal(10f, player.Y, 3);
            Assert.True(nearMob.Hp < nearMob.HpMax);
            Assert.Equal(farMob.HpMax, farMob.Hp);

            // Lướt sát biên phải (bản đồ rộng 40): phải kẹp tại X = 40.
            player.X = 38f;
            player.Y = 10f;
            error = SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillLuot, X = 50f, Y = 10f }, 5000);

            Assert.Null(error);
            Assert.Equal(MapW, player.X, 3);
            Assert.Equal(10f, player.Y, 3);
        }

        [Fact]
        public void Cast_Combo_AddsBonusDamageAndConsumesBuffOnlyWhenTargetHasBuff()
        {
            StaticData data = CreateTestData(aggressive: false, soCon: 1);
            data.Skills.TryGetBuff(BuffThieu, out BuffRow burnRow);

            // Hai bản đồ cùng hạt giống RNG để so sánh sát thương chính xác.
            MapInstance mapWithBuff = CreateMap(data, seed: 42);
            MobEntity mobWithBuff = mapWithBuff.Mobs[0];
            mobWithBuff.X = 12f;
            mobWithBuff.Y = 10f;
            PlayerEntity playerWithBuff = AddPlayer(mapWithBuff, 10f, 10f);
            playerWithBuff.SkillLevels[SkillCombo] = 1;
            mobWithBuff.Buffs.Apply(burnRow, playerWithBuff.Id, 2000, 3000, 1000, playerWithBuff.Stats.Atk, playerWithBuff.Level);

            MapInstance mapNoBuff = CreateMap(data, seed: 42);
            MobEntity mobNoBuff = mapNoBuff.Mobs[0];
            mobNoBuff.X = 12f;
            mobNoBuff.Y = 10f;
            PlayerEntity playerNoBuff = AddPlayer(mapNoBuff, 10f, 10f);
            playerNoBuff.SkillLevels[SkillCombo] = 1;

            Assert.Null(SkillFlow.Cast(mapWithBuff, data, playerWithBuff, new CastReq { SkillId = SkillCombo, TargetId = mobWithBuff.Id }, 1000));
            Assert.Null(SkillFlow.Cast(mapNoBuff, data, playerNoBuff, new CastReq { SkillId = SkillCombo, TargetId = mobNoBuff.Id }, 1000));

            long dmgWithBuff = mobWithBuff.HpMax - mobWithBuff.Hp;
            long dmgNoBuff = mobNoBuff.HpMax - mobNoBuff.Hp;

            Assert.True(dmgWithBuff > dmgNoBuff);
            Assert.False(mobWithBuff.Buffs.Has(BuffThieu));
        }

        [Fact]
        public void FrozenMob_DoesNotMoveOrAttackWhileBuffActive_ThenResumesAfterExpiry()
        {
            StaticData data = CreateTestData(aggressive: true, soCon: 1);
            MapInstance map = CreateMap(data);
            MobEntity mob = map.Mobs[0];
            mob.X = 10f;
            mob.Y = 10f;

            PlayerEntity player = AddPlayer(map, 11f, 10f);
            player.SkillLevels[SkillFreeze] = 1;
            long now = 1000;

            // Đóng băng 2 giây (đến mốc 3000).
            Assert.Null(SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillFreeze, TargetId = mob.Id }, now));
            Assert.True(mob.Buffs.Has(BuffDongBang));

            float frozenX = mob.X;
            float frozenY = mob.Y;
            long hpBefore = player.Hp;

            // Trong tầm đánh nhưng đang đóng băng → không đánh, không di chuyển.
            Run(map, ref now, 1500);
            Assert.True(mob.Buffs.Has(BuffDongBang));
            Assert.Equal(frozenX, mob.X);
            Assert.Equal(frozenY, mob.Y);
            Assert.Equal(hpBefore, player.Hp);

            // Kéo người ra ngoài tầm đánh khi vẫn còn đóng băng → quái đứng yên.
            player.X = 14f;
            Run(map, ref now, 400);
            Assert.Equal(frozenX, mob.X);
            Assert.Equal(frozenY, mob.Y);

            // Hết hạn đóng băng ở mốc 3000 → quái đuổi theo và đánh.
            Run(map, ref now, 2500);
            Assert.False(mob.Buffs.Has(BuffDongBang));
            Assert.True(mob.X > frozenX);
            Assert.True(player.Hp < hpBefore);
        }

        [Fact]
        public void ZoneAndMovementBuffs_TickAndRespectControlAndSlow()
        {
            StaticData data = CreateTestData(aggressive: false, soCon: 1);
            MapInstance map = CreateMap(data);
            MobEntity mob = map.Mobs[0];
            mob.X = 12f;
            mob.Y = 10f;

            PlayerEntity player = AddPlayer(map, 10f, 10f);
            player.SkillLevels[SkillZone] = 1;
            long now = 1000;

            // Lướt để lại vệt lửa 2 giây (mỗi 1 giây đốt 1 lần).
            Assert.Null(SkillFlow.Cast(map, data, player, new CastReq { SkillId = SkillZone, X = 18f, Y = 10f }, now));
            Assert.Single(map.Zones);
            long hpBeforeZone = mob.Hp;

            Run(map, ref now, 1000);
            Assert.True(mob.Hp < hpBeforeZone);

            // Chủ rời map → vùng bị bỏ ngay.
            map.Remove(player, DespawnReason.Leave);
            Assert.Empty(map.Zones);

            // Kiểm tra chậm (50%) và chặn di chuyển/đánh thường trên người chơi.
            PlayerEntity runner = AddPlayer(map, 10f, 10f);
            data.Skills.TryGetBuff(BuffCham, out BuffRow slowRow);
            data.Skills.TryGetBuff(BuffDongBang, out BuffRow freezeRow);

            runner.Buffs.Apply(slowRow, mob.Id, 5000, 5000, now, 10, 1);
            Assert.True(MapInstance.SetInput(runner, 0));
            Run(map, ref now, 1000);
            Assert.Equal(12f, runner.X, 2);

            runner.Buffs.Apply(freezeRow, mob.Id, 0, 2000, now, 10, 1);
            Assert.False(MapInstance.SetInput(runner, 2));
            Assert.Equal(ErrorCode.BiKhongChe, map.PlayerAttack(runner, mob.Id, now));
        }

        private static void Run(MapInstance map, ref long now, int ms)
        {
            const int step = 50;
            for (int t = 0; t < ms; t += step)
            {
                now += step;
                map.Tick(step / 1000f, now);
            }
        }

        private static StaticData CreateTestData(bool aggressive, int soCon)
        {
            var data = new StaticData();
            data.AddMap(new MapDef(MapId, "Thử", MapW, MapH));
            data.AddLevel(new LevelStats(0, 200, 100, "REALM_00"));
            data.AddLevel(new LevelStats(1, 263, 121, "REALM_01"));
            data.AddLevel(new LevelStats(10, 1100, 400, "REALM_02"));
            data.AddAiProfile(new AiProfileDef
            {
                Id = "AI_T",
                Aggressive = aggressive,
                DetectRange = 5f,
                AttackRange = 1.5f,
                SpeedBp = 9000,
                AttackCycleMs = 500,
                PatrolRadius = 4f,
                IdleMinMs = 3000,
                IdleMaxMs = 8000,
                Leash = 10f,
                GiveUpMs = 8000,
                SwitchTargetBp = 11000,
                ReturnSpeedBp = 15000
            });
            data.AddMob(new MobDef("MOB_T", MapId, 1, "", "AI_T", 2000, 30, 40, 10, 10000, "Quái thử"));
            data.AddSpawn(new SpawnDef(MapId, "A", 10, 20, 1, "MOB_T", soCon, 10, 0));

            data.Skills.AddBuff(new BuffRow
            {
                Id = BuffThieu,
                Nhom = "GAY_HAI",
                Tot = false,
                TangToiDa = 1,
                LuatGanLai = "LAM_MOI",
                TickMs = 1000,
                TickLoai = "DMG_PCT_ATK",
                KieuSt = "DOT_THIEU"
            });
            data.Skills.AddBuff(new BuffRow
            {
                Id = BuffDongBang,
                Nhom = "KHONG_CHE",
                Tot = false,
                TangToiDa = 1,
                LuatGanLai = "LAM_MOI",
                ChanDiChuyen = true,
                ChanDanhThuong = true,
                ChanThanThong = true,
                NgatVanChieu = true,
                LenBoss = "DOI_THANH_CHAM_50"
            });
            data.Skills.AddBuff(new BuffRow
            {
                Id = BuffCham,
                Nhom = "GIAM",
                Tot = false,
                TangToiDa = 1,
                LuatGanLai = "LAY_LON",
                ChiSo = "MOVE_SPD",
                GioiHanTongBp = 7000
            });

            // DON: 1 effect DAMAGE.
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_DON_1",
                Loai = "DAMAGE",
                MucTieu = "TARGET",
                GiaTriLv1 = 15000,
                GiaTriLv10 = 20000
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = SkillDon,
                SectId = "SECT_KIM",
                Active = true,
                Shape = SkillShape.Don,
                Chon = "ENEMY",
                TamX100 = 200,
                LinhLucBp = 500,
                CdMs = 1500,
                Effects = new[] { "EF_T_DON_1" }
            });

            // TRON_QUANH: DAMAGE + APPLY_BUFF THIEU.
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_AOE_1",
                Loai = "DAMAGE",
                MucTieu = "AREA_ENEMY",
                GiaTriLv1 = 14000,
                GiaTriLv10 = 19500
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_AOE_2",
                Loai = "APPLY_BUFF",
                MucTieu = "AREA_ENEMY",
                GiaTriLv1 = 2000,
                GiaTriLv10 = 3500,
                ThoiGianLv1Ms = 3000,
                BuffId = BuffThieu
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = SkillAoe,
                SectId = "SECT_HOA",
                Active = true,
                Shape = SkillShape.TronQuanh,
                Chon = "SELF",
                BanKinhX100 = 200,
                LinhLucBp = 400,
                CdMs = 6000,
                Effects = new[] { "EF_T_AOE_1", "EF_T_AOE_2" }
            });

            // LUOT: DASH 4 ô + DAMAGE FIRST_HIT.
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_LUOT_1",
                Loai = "DASH",
                MucTieu = "SELF",
                KhoangCachX100 = 400
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_LUOT_2",
                Loai = "DAMAGE",
                MucTieu = "TARGET",
                GiaTriLv1 = 10000,
                GiaTriLv10 = 14500,
                DieuKien = "FIRST_HIT"
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = SkillLuot,
                SectId = "SECT_KIM",
                Active = true,
                Shape = SkillShape.Luot,
                Chon = "POINT",
                TamX100 = 400,
                HuongLuot = "TOI",
                LinhLucBp = 300,
                CdMs = 1000,
                Effects = new[] { "EF_T_LUOT_1", "EF_T_LUOT_2" }
            });

            // Combo: DAMAGE gốc + DAMAGE TARGET_HAS_BUFF (TRUE) + CONSUME_BUFF.
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_CB_1",
                Loai = "DAMAGE",
                MucTieu = "TARGET",
                GiaTriLv1 = 10000,
                GiaTriLv10 = 10000
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_CB_2",
                Loai = "DAMAGE",
                MucTieu = "TARGET",
                GiaTriLv1 = 10000,
                GiaTriLv10 = 10000,
                KieuSt = "TRUE",
                DieuKien = "TARGET_HAS_BUFF",
                DieuKienThamSo = BuffThieu
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_CB_3",
                Loai = "CONSUME_BUFF",
                MucTieu = "TARGET",
                BuffId = BuffThieu,
                DieuKien = "TARGET_HAS_BUFF",
                DieuKienThamSo = BuffThieu
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = SkillCombo,
                SectId = "SECT_HOA",
                Active = true,
                Shape = SkillShape.Don,
                Chon = "ENEMY",
                TamX100 = 500,
                LinhLucBp = 200,
                CdMs = 1000,
                Effects = new[] { "EF_T_CB_1", "EF_T_CB_2", "EF_T_CB_3" }
            });

            // Đóng băng: DAMAGE + APPLY_BUFF BUFF_DONGBANG 2 giây.
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_FRZ_1",
                Loai = "DAMAGE",
                MucTieu = "TARGET",
                GiaTriLv1 = 10000,
                GiaTriLv10 = 10000
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_FRZ_2",
                Loai = "APPLY_BUFF",
                MucTieu = "TARGET",
                ThoiGianLv1Ms = 2000,
                BuffId = BuffDongBang
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = SkillFreeze,
                SectId = "SECT_THUY",
                Active = true,
                Shape = SkillShape.Don,
                Chon = "ENEMY",
                TamX100 = 500,
                LinhLucBp = 200,
                CdMs = 1000,
                Effects = new[] { "EF_T_FRZ_1", "EF_T_FRZ_2" }
            });

            // Vùng lửa trên đường lướt (kiểm ZONE + bỏ qua effect con ở vòng lặp chính).
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_ZN_1",
                Loai = "DASH",
                MucTieu = "SELF",
                KhoangCachX100 = 400
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_ZN_2",
                Loai = "ZONE",
                MucTieu = "AREA_ENEMY",
                ThoiGianLv1Ms = 2000,
                ChuKyMs = 1000,
                BanKinhX100 = 50,
                ZoneHinh = "DUONG_LUOT",
                Con = "EF_T_ZN_3"
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_T_ZN_3",
                Loai = "DAMAGE",
                MucTieu = "AREA_ENEMY",
                GiaTriLv1 = 3000,
                GiaTriLv10 = 4500,
                KieuSt = "DOT_THIEU"
            });
            data.Skills.AddSkill(new SkillRow
            {
                Id = SkillZone,
                SectId = "SECT_HOA",
                Active = true,
                Shape = SkillShape.Luot,
                Chon = "POINT",
                TamX100 = 400,
                HuongLuot = "TOI",
                LinhLucBp = 300,
                CdMs = 1000,
                Effects = new[] { "EF_T_ZN_1", "EF_T_ZN_2", "EF_T_ZN_3" }
            });

            // Công pháp bị động (không tung chủ động được).
            data.Skills.AddSkill(new SkillRow
            {
                Id = SkillPassive,
                SectId = "SECT_KIM",
                Active = false,
                Shape = SkillShape.BiDong,
                Chon = "SELF"
            });

            return data;
        }

        private static MapInstance CreateMap(StaticData data, uint seed = 42)
        {
            data.TryGetMap(MapId, out MapDef def);
            return new MapInstance(def, 1, data, new XorShiftRandom(seed));
        }

        private static PlayerEntity AddPlayer(MapInstance map, float x, float y)
        {
            var record = new PlayerRecord { PlayerId = 7, Name = "Thử", Gender = "M", Level = 10, MapId = MapId };
            var session = new ClientSession(new TcpClient(), null);
            StatBlock stats = StatCalculator.CalculateBaseStats(10);
            var player = new PlayerEntity(session, record)
            {
                Speed = 4f,
                Stats = stats,
                Level = 10,
                RealmIndex = 2,
                HpMax = stats.Hp,
                Hp = stats.Hp,
                MpMax = stats.Mp,
                Mp = stats.Mp
            };
            map.Add(player);
            player.X = x;
            player.Y = y;
            return player;
        }
    }
}
