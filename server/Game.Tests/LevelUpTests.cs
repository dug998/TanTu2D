using System.Net.Sockets;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Net;
using Game.Server.Rng;
using Game.Server.World;
using Game.Shared.Combat;
using Game.Shared.Cultivation;
using Game.Shared.Item;
using Game.Shared.Net;
using Game.Shared.Random;
using Xunit;

namespace Game.Tests
{
    /// <summary>M1d: tu vi, lên tầng, điểm chặn, kho tích trữ, phá bình cảnh (file 02 §2, §2.1, §2.2). Số lấy từ level_exp/pha_chuong.csv.</summary>
    public class LevelUpTests
    {
        internal const string MapId = "MAP_T";

        // level_exp.csv cấp 0–11: (cấp, cảnh giới, tầng, tu_vi_can).
        private static readonly (int Level, string Realm, int Tang, long Can)[] Levels =
        {
            (0, "REALM_00", 0, 0),
            (1, "REALM_01", 1, 3860), (2, "REALM_01", 2, 4440), (3, "REALM_01", 3, 5110),
            (4, "REALM_01", 4, 5870), (5, "REALM_01", 5, 6750), (6, "REALM_01", 6, 7760),
            (7, "REALM_01", 7, 8930), (8, "REALM_01", 8, 10300), (9, "REALM_01", 9, 11800),
            (10, "REALM_02", 1, 27000), (11, "REALM_02", 2, 31100)
        };

        [Fact]
        public void BlockAt_StopsAtTang3And6AndRealmWithKiep()
        {
            CultivationTable table = CreateTable();

            Assert.Equal(CultivationBlock.None, table.BlockAt(0));
            Assert.Equal(CultivationBlock.None, table.BlockAt(2));
            Assert.Equal(CultivationBlock.PhaChuong, table.BlockAt(3));
            Assert.Equal(CultivationBlock.PhaChuong, table.BlockAt(6));
            Assert.Equal(CultivationBlock.DoKiep, table.BlockAt(9));
            Assert.Equal(CultivationBlock.None, table.BlockAt(10));
            Assert.Equal(-1, table.NeedToNext(11));
        }

        [Fact]
        public void AddTuVi_LevelsUpOneTierAtATime_KeepsRemainder()
        {
            CultivationTable table = CreateTable();
            var state = new CultivationState();

            TuViGain gain = CultivationRules.AddTuVi(table, state, 3860 + 100);

            Assert.Equal(1, gain.LevelsGained);
            Assert.Equal(1, state.Level);
            Assert.Equal(100, state.TuVi);
            Assert.Equal(0, gain.Overflow);
        }

        [Fact]
        public void AddTuVi_BigGain_StopsAtFirstBlock_ThenStoresUpToNextBar_ThenOverflows()
        {
            CultivationTable table = CreateTable();
            var state = new CultivationState();

            // Lên 0→3 hết 13410, đầy thanh tầng 3 (5870), kho tối đa = thanh tầng 4 (6750), dư 1000 tràn.
            TuViGain gain = CultivationRules.AddTuVi(table, state, 13410 + 5870 + 6750 + 1000);

            Assert.Equal(3, gain.LevelsGained);
            Assert.Equal(3, state.Level);
            Assert.Equal(5870, state.TuVi);
            Assert.Equal(6750, state.TichTru);
            Assert.Equal(1000, gain.Overflow);
            Assert.True(CultivationRules.CanPhaChuong(table, state));
        }

        [Fact]
        public void PhaChuongSuccess_LevelsUp_PoursStore_ResetsTichLuy()
        {
            CultivationTable table = CreateTable();
            var state = new CultivationState { Level = 3, TuVi = 5870, TichTru = 6750, PhaChuongTichLuyBp = 1600 };

            int gained = CultivationRules.ResolvePhaChuong(table, state, true);

            // Lên tầng 4, kho 6750 đổ vào thanh tầng 4 (6750) → lên tầng 5 luôn.
            Assert.Equal(2, gained);
            Assert.Equal(5, state.Level);
            Assert.Equal(0, state.TuVi);
            Assert.Equal(0, state.TichTru);
            Assert.Equal(0, state.PhaChuongTichLuyBp);
        }

        [Fact]
        public void PhaChuongFail_KeepsNinetyPercentBar_AddsTichLuyUpToMax()
        {
            CultivationTable table = CreateTable();
            var state = new CultivationState { Level = 3, TuVi = 5870, TichTru = 200 };

            Assert.Equal(0, CultivationRules.ResolvePhaChuong(table, state, false));
            Assert.Equal(3, state.Level);
            Assert.Equal(5870 * 9000 / 10000, state.TuVi);
            Assert.Equal(200, state.TichTru);
            Assert.Equal(800, state.PhaChuongTichLuyBp);
            Assert.False(CultivationRules.CanPhaChuong(table, state));

            for (int i = 0; i < 10; i++)
            {
                CultivationRules.ResolvePhaChuong(table, state, false);
            }

            Assert.Equal(4000, state.PhaChuongTichLuyBp);
        }

        [Fact]
        public void PhaChuongChance_BasePlusTichLuy_CappedAtFull()
        {
            CultivationTable table = CreateTable();
            var trungKy = new CultivationState { Level = 3, PhaChuongTichLuyBp = 800 };
            var hauKy = new CultivationState { Level = 6, PhaChuongTichLuyBp = 4000 };

            PhaChuongChance a = CultivationRules.GetPhaChuongChance(table, trungKy, 0);
            PhaChuongChance b = CultivationRules.GetPhaChuongChance(table, hauKy, 0);

            Assert.Equal(9500, a.BaseBp);
            Assert.Equal(10000, a.FinalBp);
            Assert.Equal(9000, b.BaseBp);
            Assert.Equal(10000, b.FinalBp);
            Assert.Equal(9300, CultivationRules.GetPhaChuongChance(table, new CultivationState { Level = 6 }, 300).FinalBp);
        }

        [Fact]
        public void DoKiepBlock_BarFillsThenStores_NoPhaChuong()
        {
            CultivationTable table = CreateTable();
            var state = new CultivationState { Level = 9 };

            TuViGain gain = CultivationRules.AddTuVi(table, state, 27000 + 31100 + 5);

            Assert.Equal(0, gain.LevelsGained);
            Assert.Equal(27000, state.TuVi);
            Assert.Equal(31100, state.TichTru);
            Assert.Equal(5, gain.Overflow);
            Assert.False(CultivationRules.CanPhaChuong(table, state));
        }

        [Fact]
        public void KillMob_GivesTuViToKiller_LevelUpHealsToNewMax()
        {
            StaticData data = CreateData();
            var map = new MapInstance(new MapDef(MapId, "Thử", 40, 30), 1, data, new XorShiftRandom(7));
            MobEntity mob = map.Mobs[0];
            PlayerEntity player = AddPlayer(data, map, level: 0);
            player.Record.TuVi = 3860 - 4;
            player.Hp = 1;
            player.X = mob.X + 1f;
            player.Y = mob.Y;
            mob.Hp = 1;

            Assert.Null(map.PlayerAttack(player, mob.Id, 1000));

            Assert.True(mob.IsDead);
            Assert.Equal(1, player.Record.Level);
            Assert.Equal(6, player.Record.TuVi);
            Assert.Equal(1, player.Level);
            Assert.Equal(StatCalculator.CalculateBaseStats(1).Hp, player.HpMax);
            Assert.Equal(player.HpMax, player.Hp);
            Assert.True(player.SaveDirty);
            Assert.Equal("REALM_01", player.ToSave().RealmId);
        }

        [Fact]
        public void DoPhaChuong_RejectsWhenNotBlocked_AlwaysSucceedsAtFullChance()
        {
            StaticData data = CreateData();
            var map = new MapInstance(new MapDef(MapId, "Thử", 40, 30), 1, data, new XorShiftRandom(7));
            PlayerEntity player = AddPlayer(data, map, level: 2);
            var rng = new RngService(1);

            Assert.Equal(ErrorCode.KhongHopLe, PlayerProgress.DoPhaChuong(data, player, rng, out _));

            player.Record.Level = 3;
            player.Record.TuVi = 5870;
            player.Record.Cultivation.PhaChuongTichLuyBp = 4000;
            Assert.True(PlayerItems.GiveItem(data, player, "PIL_PHACHUONG_1", 1, "TEST"));
            Assert.Null(PlayerProgress.PreviewPhaChuong(data, player, out var preview));
            Assert.Equal(9500, preview.TiLeGocBp);
            Assert.Equal(10000, preview.TiLeCuoiBp);

            Assert.Null(PlayerProgress.DoPhaChuong(data, player, rng, out var result));
            Assert.True(result.ThanhCong);
            Assert.Equal(4, result.Level);
            Assert.Equal(4, player.Level);
            Assert.Equal(0, player.Bag.CountOf("PIL_PHACHUONG_1"));
        }

        private static CultivationTable CreateTable() => CreateData().Cultivation;

        internal static StaticData CreateData()
        {
            var data = new StaticData();
            data.AddMap(new MapDef(MapId, "Thử", 40, 30));
            foreach ((int level, string realm, int tang, long can) in Levels)
            {
                StatBlock stats = StatCalculator.CalculateBaseStats(level);
                data.AddLevel(new LevelStats(level, stats.Hp, 100, realm));
                data.Cultivation.AddLevel(new LevelRow(level, realm, tang, can));
            }

            data.Cultivation.AddKiepRealm("REALM_02");
            data.AddRealmDanDotPha("REALM_02", "PIL_TRUCCO");
            data.Cultivation.AddPhaChuong(new PhaChuongRow("REALM_01", "PIL_PHACHUONG_1", 9500, 9000, 800, 4000, 9000));
            data.Cultivation.AddPhaChuong(new PhaChuongRow("REALM_02", "PIL_PHACHUONG_2", 9000, 8500, 800, 4000, 9000));
            data.Items.AddItem(new ItemRow { Id = "PIL_PHACHUONG_1", Ten = "Phá Chướng Đan cấp 1", Loai = "DAN", StackMax = 99 });
            data.Items.AddItem(new ItemRow { Id = "PIL_TRUCCO", Ten = "Trúc Cơ Đan", Loai = "DAN", StackMax = 99 });
            data.AddAiProfile(new AiProfileDef { Id = "AI_T", DetectRange = 4f, AttackRange = 1.5f, SpeedBp = 9000, AttackCycleMs = 1500, PatrolRadius = 6f, IdleMinMs = 3000, IdleMaxMs = 8000, Leash = 10f, GiveUpMs = 8000, SwitchTargetBp = 11000, ReturnSpeedBp = 15000 });
            data.AddMob(new MobDef("MOB_T", MapId, 0, "", "AI_T", 120, 30, 5, 10, 10000, "Quái thử"));
            data.AddSpawn(new SpawnDef(MapId, "A", 20, 15, 5, "MOB_T", 1, 10, 0));
            return data;
        }

        internal static PlayerEntity AddPlayer(StaticData data, MapInstance map, int level)
        {
            var record = new PlayerRecord { PlayerId = 7, Name = "Thử", Gender = "M", Level = level, MapId = MapId };
            var player = new PlayerEntity(new ClientSession(new TcpClient(), null), record) { Speed = 4f };
            PlayerProgress.ApplyLevelStats(data, player);
            player.Hp = player.HpMax;
            map.Add(player);
            return player;
        }
    }
}
