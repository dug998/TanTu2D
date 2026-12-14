using Game.Server.Data;
using Game.Server.Rng;
using Game.Server.World;
using Game.Shared.Cultivation;
using Game.Shared.Kiep;
using Game.Shared.Net;
using Game.Shared.Random;
using Xunit;

namespace Game.Tests
{
    /// <summary>M1e: phiên độ Thiên Kiếp trên server (file 02 §3, file 33 §4) – nơi độ kiếp, nhịp đợt, tự chọn Gợi ý, kết quả.</summary>
    public class KiepFlowTests
    {
        private const int Tang9 = 9;
        private const long StepMs = 1000;

        [Fact]
        public void Start_OnBattleMap_IsRejected()
        {
            (StaticData data, MapInstance map) = CreateWorld("BAI");
            PlayerEntity player = CreateReadyPlayer(data, map);

            Assert.Equal(ErrorCode.KhongHopLe, KiepFlow.Start(data, player, new RngService(1), 0));
            Assert.Null(player.Kiep);
        }

        [Fact]
        public void Start_BeforeBarFull_IsRejected()
        {
            (StaticData data, MapInstance map) = CreateWorld("THON");
            PlayerEntity player = LevelUpTests.AddPlayer(data, map, Tang9);

            Assert.Equal(ErrorCode.KhongHopLe, KiepFlow.Start(data, player, new RngService(1), 0));
        }

        [Fact]
        public void Preview_ReturnsChanceInRange()
        {
            (StaticData data, MapInstance map) = CreateWorld("THON");
            PlayerEntity player = CreateReadyPlayer(data, map);

            Assert.Null(KiepFlow.Preview(data, player, new RngService(3), out var preview));
            Assert.InRange(preview.KhaNangBp, 0, 10000);
            Assert.Equal(6, preview.SoDot);
            Assert.True(preview.DuDan);
        }

        [Fact]
        public void Kiep_RunsAllWavesByTimeout_ThenResolvesCultivation()
        {
            (StaticData data, MapInstance map) = CreateWorld("THON");
            PlayerEntity player = CreateReadyPlayer(data, map);

            Assert.Null(KiepFlow.Start(data, player, new RngService(5), 0));
            Assert.NotNull(player.Kiep);
            Assert.True(player.Untargetable);
            Assert.Equal(ErrorCode.KiepDangDien, KiepFlow.Start(data, player, new RngService(5), 0));
            Assert.False(KiepFlow.Pick(player, 2, 0, 0));

            long now = 0;
            int guard = 0;
            while (player.Kiep != null && guard++ < 500)
            {
                now += StepMs;
                KiepFlow.Tick(data, player, now);
            }

            Assert.Null(player.Kiep);
            CultivationState state = player.Record.Cultivation;
            if (player.IsDead)
            {
                Assert.Equal(Tang9, state.Level);
                Assert.Equal(1, state.KiepThatBai);
                Assert.Equal(data.Cultivation.NeedToNext(Tang9) * CultivationRules.KiepFailKeepBp / CultivationRules.FullBp, state.TuVi);
            }
            else
            {
                Assert.Equal(Tang9 + 1, state.Level);
                Assert.Equal(0, state.KiepThatBai);
                Assert.Equal(player.HpMax, player.Hp);
            }
        }

        [Fact]
        public void Kiep_WeakLightning_PlayerPicks_Succeeds()
        {
            (StaticData data, MapInstance map) = CreateWorld("THON", kBp: 1);
            PlayerEntity player = CreateReadyPlayer(data, map);

            Assert.Null(KiepFlow.Start(data, player, new RngService(9), 0));
            long now = 0;
            for (int wave = 1; wave <= 6; wave++)
            {
                Assert.True(KiepFlow.Pick(player, wave, 0, now));
                now += 10 * StepMs;
                KiepFlow.Tick(data, player, now);
            }

            Assert.Null(player.Kiep);
            Assert.Equal(Tang9 + 1, player.Record.Cultivation.Level);
            Assert.Equal(Tang9 + 1, player.Level);
        }

        [Fact]
        public void FinishNow_OnLeave_ResolvesWithoutSession()
        {
            (StaticData data, MapInstance map) = CreateWorld("THON", kBp: 1);
            PlayerEntity player = CreateReadyPlayer(data, map);
            Assert.Null(KiepFlow.Start(data, player, new RngService(11), 0));

            KiepFlow.FinishNow(data, player, 0);

            Assert.Null(player.Kiep);
            Assert.Equal(Tang9 + 1, player.Record.Cultivation.Level);
            Assert.True(player.SaveDirty);
        }

        private static (StaticData, MapInstance) CreateWorld(string mapKind, int kBp = 1794)
        {
            StaticData data = LevelUpTests.CreateData();
            data.TryGetMap(LevelUpTests.MapId, out MapDef def);
            def.Loai = mapKind;
            data.Kiep.AddRow(new KiepRow { DenRealm = "REALM_02", DanId = "PIL_TRUCCO", KBp = kBp, GBp = 1000, SoDot = 6, GiayChonThe = 15 });
            data.Kiep.AddEffect(new KiepEffectRow { Id = "EF_TK_01_1", Loai = "HEAL_MAXHP", MucTieu = "SELF", GiaTri = 800, MoTa = "Hồi 8% HP tối đa" });
            data.Kiep.AddEffect(new KiepEffectRow { Id = "EF_TK_03_1", Loai = "STAT_MOD", MucTieu = "SELF", GiaTri = 400, ChiSo = "DEF", MoTa = "+4% Thủ" });
            data.Kiep.AddCard(new KiepCardRow { Id = "TK_01", Kind = KiepCardKind.AnToan, TrongSo = 20, Effects = new[] { "EF_TK_01_1" }, Ten = "Hồi Nguyên" });
            data.Kiep.AddCard(new KiepCardRow { Id = "TK_03", Kind = KiepCardKind.AnToan, TrongSo = 18, Limit = KiepLimit.MoiKiep, LimitCount = 4, Effects = new[] { "EF_TK_03_1" }, Ten = "Thạch Phu" });
            var map = new MapInstance(def, 1, data, new XorShiftRandom(7));
            return (data, map);
        }

        private static PlayerEntity CreateReadyPlayer(StaticData data, MapInstance map)
        {
            PlayerEntity player = LevelUpTests.AddPlayer(data, map, Tang9);
            player.Record.Cultivation.TuVi = data.Cultivation.NeedToNext(Tang9);
            PlayerItems.GiveItem(data, player, "PIL_TRUCCO", 1, "TEST");
            return player;
        }
    }
}
