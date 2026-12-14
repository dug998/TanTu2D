using System;
using System.Collections.Generic;
using Game.Shared.Kiep;
using Game.Shared.Net.Messages;
using Game.Shared.Random;
using Xunit;

namespace Game.Tests
{
    /// <summary>Kiểm thử bộ máy Thiên Kiếp (Game.Shared.Kiep): sát thương v10, thẻ kiếp, Tử Chiến, rút thẻ, gợi ý, mô phỏng.</summary>
    public class KiepTests
    {
        [Fact]
        public void BaseDamage_And_BoltsThisWave_MatchFormula()
        {
            KiepSetup setup = CreateSetup(hpGoc: 10000, hp: 100000, hpMax: 100000, cards: new[] { CreateTk01() });
            var run = new KiepRun(setup, new FixedRandom(10000));

            // Đợt 1: 10000 × 1794/10000 × 1.1^0 = 1794
            Assert.Equal(1794, run.BaseDamage(1));
            // Đợt 3: 10000 × 1794/10000 × 1.1^2 = 2170.74 -> 2170
            Assert.Equal(2170, run.BaseDamage(3));

            int[] expectedBolts = { 1, 1, 2, 2, 3, 3 };
            for (int i = 0; i < expectedBolts.Length; i++)
            {
                Assert.Equal(i + 1, run.Wave);
                Assert.Equal(expectedBolts[i], run.BoltsThisWave);
                KiepStrike strike = run.Strike();
                Assert.Equal(i + 1, strike.Wave);
                Assert.Equal(expectedBolts[i], strike.Hits.Length);
            }

            Assert.True(run.Finished);
            Assert.True(run.Success);
        }

        [Fact]
        public void GetDamageRange_MatchesMinMaxRoll_And_ZeroesWhenSingleBoltBlocked()
        {
            KiepSetup setup = CreateSetup(hpGoc: 10000, hp: 10000, hpMax: 10000, cards: new[] { CreateTk02() });
            var run = new KiepRun(setup, new FixedRandom(10000));

            KiepDamageRange before = run.GetDamageRange();
            // BaseDamage(1) = 1794; ×0.6 = 1076; ×1.8 = 3229
            Assert.Equal(1076, before.Min);
            Assert.Equal(3229, before.Max);
            Assert.Equal(KiepDanger.AnToan, run.GetDanger());

            run.Pick(0);

            KiepDamageRange after = run.GetDamageRange();
            Assert.Equal(0, after.Min);
            Assert.Equal(0, after.Max);
        }

        [Fact]
        public void Pick_TK01_HealsAndClamps_And_TK06_ChargesNextPick()
        {
            // Hồi 8% và kẹp ≤ HpMax
            KiepSetup clampSetup = CreateSetup(hpGoc: 1000, hp: 9500, hpMax: 10000, cards: new[] { CreateTk01() });
            var clampRun = new KiepRun(clampSetup, new FixedRandom(10000));
            KiepPickOutcome clampOutcome = clampRun.Pick(0);

            Assert.Equal(10000, clampRun.Hp);
            Assert.False(clampOutcome.Rerolled);
            Assert.Equal("Chọn Hồi Nguyên trước đợt sét 1: Hồi 8% HP tối đa", clampOutcome.Log);

            // Chọn TK_06 (Tụ Khí) lượt 1 rồi TK_01 lượt 2 -> hồi 12%
            KiepSetup chargeSetup = CreateSetup(hpGoc: 100, hp: 5000, hpMax: 10000, cards: new[] { CreateTk01(), CreateTk06() });
            var chargeRun = new KiepRun(chargeSetup, new FixedRandom(10000));

            int idxTk06 = FindCardIndex(chargeRun.Offer, "TK_06");
            Assert.True(idxTk06 >= 0);
            chargeRun.Pick(idxTk06);
            Assert.Contains("Tụ Khí", chargeRun.DescribeActive());

            // Đợt 1: BaseDamage = Floor(100 × 1794/10000) = 17 -> Hp = 4983
            KiepStrike wave1 = chargeRun.Strike();
            Assert.Equal(4983, wave1.HpAfter);

            int idxTk01 = FindCardIndex(chargeRun.Offer, "TK_01");
            Assert.True(idxTk01 >= 0);
            chargeRun.Pick(idxTk01);

            // 8% × 1.5 = 12% của 10000 = 1200 -> 4983 + 1200 = 6183
            Assert.Equal(6183, chargeRun.Hp);
            Assert.DoesNotContain("Tụ Khí", chargeRun.DescribeActive());
        }

        [Fact]
        public void Strike_TK02_BlocksFirstBolt_HpUnchanged()
        {
            KiepSetup setup = CreateSetup(hpGoc: 10000, hp: 10000, hpMax: 10000, cards: new[] { CreateTk02() });
            var run = new KiepRun(setup, new FixedRandom(10000));

            run.Pick(0);
            Assert.Contains("Chặn 1 tia", run.DescribeActive());

            KiepStrike strike = run.Strike();

            Assert.Equal(1, strike.Blocked);
            Assert.Single(strike.Hits);
            Assert.Equal(0, strike.Hits[0]);
            Assert.Equal(10000, strike.HpAfter);
            Assert.Equal(10000, run.Hp);
            Assert.False(strike.Finished);
        }

        [Fact]
        public void Strike_HpZeroFails_And_SurvivingSixWavesSucceeds()
        {
            // Chết ở đợt 1
            KiepSetup failSetup = CreateSetup(hpGoc: 100000, hp: 500, hpMax: 1000, cards: new[] { CreateTk01() });
            var failRun = new KiepRun(failSetup, new FixedRandom(10000));
            KiepStrike failStrike = failRun.Strike();

            Assert.True(failStrike.Finished);
            Assert.False(failStrike.Success);
            Assert.Equal(0, failStrike.HpAfter);
            Assert.True(failRun.Finished);
            Assert.False(failRun.Success);
            Assert.Equal(0, failRun.Hp);
            Assert.Throws<InvalidOperationException>(() => failRun.Strike());

            // Sống qua 6 đợt (HpGoc nhỏ so với Hp)
            KiepSetup winSetup = CreateSetup(hpGoc: 500, hp: 10000, hpMax: 10000, cards: new[] { CreateTk01() });
            var winRun = new KiepRun(winSetup, new FixedRandom(18000));
            KiepStrike lastStrike = null;
            for (int w = 0; w < 6; w++)
            {
                lastStrike = winRun.Strike();
            }

            Assert.NotNull(lastStrike);
            Assert.True(lastStrike.Finished);
            Assert.True(lastStrike.Success);
            Assert.True(winRun.Finished);
            Assert.True(winRun.Success);
            Assert.True(winRun.Hp > 0);
        }

        [Fact]
        public void LastStand_TK09_TriggersWhenHpDropsBelow15Percent()
        {
            KiepSetup setup = CreateSetup(hpGoc: 10000, hp: 2500, hpMax: 10000, cards: new[] { CreateTk09() });
            var run = new KiepRun(setup, new FixedRandom(10000));

            run.Pick(0);
            Assert.Contains("Tử Chiến", run.DescribeActive());

            // Đợt 1 có +10%: 1794 × 1.1 = 1973. Hp = 2500 - 1973 = 527 (< 1500 = 15% HpMax)
            // Tử Chiến kích hoạt: hồi 20% HpMax (2000) -> 527 + 2000 = 2527 và mất trạng thái giữ.
            KiepStrike strike = run.Strike();

            Assert.Equal(1973, strike.Hits[0]);
            Assert.Equal(2527, strike.HpAfter);
            Assert.Equal(2527, run.Hp);
            Assert.False(run.Finished);
            Assert.DoesNotContain("Tử Chiến", run.DescribeActive());
        }

        [Fact]
        public void DrawOffer_EnforcesSafeCard_TamMa_Wave6Bans_And_TK07RerollLimit()
        {
            // 1. Luôn có ≥1 thẻ AnToan và không bao giờ ra TK_13 khi TamMa = false (200 lần rút)
            KiepSetup fullSetup = CreateSetup(hpGoc: 10000, hp: 10000, hpMax: 10000, cards: CreateAllTestCards(), tamMa: false);
            var rng = new XorShiftRandom(2026);
            for (int i = 0; i < 200; i++)
            {
                var run = new KiepRun(fullSetup, rng);
                Assert.Equal(4, run.Offer.Count);

                bool hasSafe = false;
                var seen = new HashSet<string>();
                for (int j = 0; j < run.Offer.Count; j++)
                {
                    KiepCardRow card = run.Offer[j];
                    Assert.True(seen.Add(card.Id));
                    Assert.NotEqual("TK_13", card.Id);
                    if (card.Kind == KiepCardKind.AnToan)
                    {
                        hasSafe = true;
                    }
                }

                Assert.True(hasSafe);
            }

            // 2. TK_12 và TK_06 không xuất hiện ở đợt 6
            KiepSetup wave6Setup = CreateSetup(
                hpGoc: 100,
                hp: 10000,
                hpMax: 10000,
                cards: new[] { CreateTk01(), CreateTk02(), CreateTk06(), CreateTk12() });
            var wave6Run = new KiepRun(wave6Setup, new XorShiftRandom(77));
            for (int w = 1; w <= 5; w++)
            {
                wave6Run.Strike();
            }

            Assert.Equal(6, wave6Run.Wave);
            Assert.Equal(2, wave6Run.Offer.Count);
            Assert.Equal(-1, FindCardIndex(wave6Run.Offer, "TK_12"));
            Assert.Equal(-1, FindCardIndex(wave6Run.Offer, "TK_06"));

            // 3. TK_07 sau khi chọn thì không có trong lần rút lại cùng đợt (MOI_LUOT = 1)
            KiepSetup rerollSetup = CreateSetup(
                hpGoc: 100,
                hp: 10000,
                hpMax: 10000,
                cards: new[] { CreateTk01(), CreateTk02(), CreateTk03(), CreateTk07() });
            var rerollRun = new KiepRun(rerollSetup, new XorShiftRandom(99));
            int idxTk07 = FindCardIndex(rerollRun.Offer, "TK_07");
            Assert.True(idxTk07 >= 0);

            KiepPickOutcome outcome = rerollRun.Pick(idxTk07);

            Assert.True(outcome.Rerolled);
            Assert.Equal(1, rerollRun.Wave);
            Assert.Equal(9700, rerollRun.Hp);
            Assert.Equal(-1, FindCardIndex(rerollRun.Offer, "TK_07"));

            // Sang đợt 2 thì bộ đếm MOI_LUOT được đặt lại -> TK_07 có thể xuất hiện lại
            rerollRun.Strike();
            Assert.Equal(2, rerollRun.Wave);
            Assert.True(FindCardIndex(rerollRun.Offer, "TK_07") >= 0);
        }

        [Fact]
        public void RecommendedIndex_DoesNotMutateRngState()
        {
            KiepSetup setup = CreateSetup(hpGoc: 10000, hp: 10000, hpMax: 10000, cards: CreateAllTestCards(), tamMa: false);
            var runA = new KiepRun(setup, new XorShiftRandom(42));
            var runB = new KiepRun(setup, new XorShiftRandom(42));

            for (int i = 0; i < 10; i++)
            {
                int rec = runB.RecommendedIndex;
                Assert.InRange(rec, 0, runB.Offer.Count - 1);
                runB.GetDamageRange();
                runB.GetDanger();
                runB.DescribeActive();
                runB.Clone();
            }

            Assert.Equal(runA.RecommendedIndex, runB.RecommendedIndex);

            while (!runA.Finished && !runB.Finished)
            {
                KiepStrike strikeA = runA.Strike();
                KiepStrike strikeB = runB.Strike();
                Assert.Equal(strikeA.Hits, strikeB.Hits);
                Assert.Equal(strikeA.HpAfter, strikeB.HpAfter);
                Assert.Equal(strikeA.Finished, strikeB.Finished);
                Assert.Equal(strikeA.Success, strikeB.Success);
            }
        }

        [Fact]
        public void EstimateSuccessBp_IsInValidRange_And_DeterministicForSameSeed()
        {
            KiepSetup setup = CreateSetup(
                hpGoc: 10000,
                hp: 10000,
                hpMax: 10000,
                cards: CreateAllTestCards(),
                khangLoiBp: 1000,
                tamMa: false);

            int first = KiepSimulator.EstimateSuccessBp(setup, 50, new XorShiftRandom(12345));
            int second = KiepSimulator.EstimateSuccessBp(setup, 50, new XorShiftRandom(12345));

            Assert.InRange(first, 0, KiepRun.FullBp);
            Assert.Equal(first, second);
        }

        [Fact]
        public void KiepCardKinds_And_TK03_TK12_EffectsWorkAsExpected()
        {
            Assert.Equal(KiepCardKind.AnToan, KiepCardKinds.Parse("AN_TOAN"));
            Assert.Equal(KiepCardKind.ChienLuoc, KiepCardKinds.Parse("CHIEN_LUOC"));
            Assert.Equal(KiepCardKind.MaoHiem, KiepCardKinds.Parse("MAO_HIEM"));
            Assert.Equal(KiepLimit.None, KiepCardKinds.ParseLimit("NONE"));
            Assert.Equal(KiepLimit.MoiKiep, KiepCardKinds.ParseLimit("MOI_KIEP"));
            Assert.Equal(KiepLimit.MoiLuot, KiepCardKinds.ParseLimit("MOI_LUOT"));
            Assert.Equal(KiepLimit.MoiCanhGioi, KiepCardKinds.ParseLimit("MOI_CANH_GIOI"));

            // TK_03 (+4% giảm sét đến hết kiếp) + TK_12 (đợt 1 +15%, đợt 2–3 -12%)
            KiepSetup setup = CreateSetup(hpGoc: 10000, hp: 50000, hpMax: 50000, cards: new[] { CreateTk03(), CreateTk12() });
            var run = new KiepRun(setup, new FixedRandom(10000));

            int idxTk12 = FindCardIndex(run.Offer, "TK_12");
            run.Pick(idxTk12);
            IReadOnlyList<string> active = run.DescribeActive();
            Assert.Contains("Đợt 1 +15%", active);
            Assert.Contains("Đợt 2 -12%", active);
            Assert.Contains("Đợt 3 -12%", active);

            // Đợt 1: 1794 × 1.15 = 2063
            KiepStrike s1 = run.Strike();
            Assert.Equal(2063, s1.Hits[0]);

            // Đợt 2: chọn TK_03 (-4% giảm sét), mod đợt 2 đang là -12%
            int idxTk03 = FindCardIndex(run.Offer, "TK_03");
            run.Pick(idxTk03);
            Assert.Contains("Giảm sét 4%", run.DescribeActive());

            // BaseDamage(2) = Floor(1794 × 1.1) = 1973; × 0.88 = 1736; × 0.96 = 1666
            KiepStrike s2 = run.Strike();
            Assert.Equal(1666, s2.Hits[0]);
        }

        private static int FindCardIndex(IReadOnlyList<KiepCardRow> offer, string cardId)
        {
            for (int i = 0; i < offer.Count; i++)
            {
                if (offer[i].Id == cardId)
                {
                    return i;
                }
            }

            return -1;
        }

        private static KiepSetup CreateSetup(
            long hpGoc,
            long hp,
            long hpMax,
            IReadOnlyList<KiepCardRow> cards,
            int khangLoiBp = 0,
            int hoPhap = 0,
            bool tamMa = false)
        {
            return new KiepSetup
            {
                Row = CreateRealm02Row(tamMa),
                Cards = cards,
                Effects = CreateAllTestEffects(),
                HpGoc = hpGoc,
                Hp = hp,
                HpMax = hpMax,
                KhangLoiBp = khangLoiBp,
                HoPhap = hoPhap
            };
        }

        private static KiepRow CreateRealm02Row(bool tamMa)
        {
            return new KiepRow
            {
                DenRealm = "REALM_02",
                DanId = "PIL_TRUCCO",
                KBp = 1794,
                GBp = 1000,
                SoDot = 6,
                GiayChonThe = 15,
                TamMa = tamMa
            };
        }

        private static IReadOnlyList<KiepCardRow> CreateAllTestCards()
        {
            return new[]
            {
                CreateTk01(),
                CreateTk02(),
                CreateTk03(),
                CreateTk06(),
                CreateTk07(),
                CreateTk09(),
                CreateTk12(),
                CreateTk13()
            };
        }

        private static KiepCardRow CreateTk01()
        {
            return new KiepCardRow
            {
                Id = "TK_01",
                Kind = KiepCardKind.AnToan,
                Hiem = false,
                TrongSo = 20,
                Limit = KiepLimit.None,
                LimitCount = 0,
                CanHoPhap = false,
                CamODot = 0,
                Effects = new[] { "EF_TK_01_1" },
                Icon = "ICO_TK_01",
                Ten = "Hồi Nguyên"
            };
        }

        private static KiepCardRow CreateTk02()
        {
            return new KiepCardRow
            {
                Id = "TK_02",
                Kind = KiepCardKind.AnToan,
                Hiem = true,
                TrongSo = 8,
                Limit = KiepLimit.None,
                LimitCount = 0,
                CanHoPhap = false,
                CamODot = 0,
                Effects = new[] { "EF_TK_02_1" },
                Icon = "ICO_TK_02",
                Ten = "Kim Cang Tráo"
            };
        }

        private static KiepCardRow CreateTk03()
        {
            return new KiepCardRow
            {
                Id = "TK_03",
                Kind = KiepCardKind.AnToan,
                Hiem = false,
                TrongSo = 18,
                Limit = KiepLimit.MoiKiep,
                LimitCount = 4,
                CanHoPhap = false,
                CamODot = 0,
                Effects = new[] { "EF_TK_03_1" },
                Icon = "ICO_TK_03",
                Ten = "Thạch Phu"
            };
        }

        private static KiepCardRow CreateTk06()
        {
            return new KiepCardRow
            {
                Id = "TK_06",
                Kind = KiepCardKind.ChienLuoc,
                Hiem = false,
                TrongSo = 10,
                Limit = KiepLimit.None,
                LimitCount = 0,
                CanHoPhap = false,
                CamODot = 0,
                Effects = new[] { "EF_TK_06_1" },
                Icon = "ICO_TK_06",
                Ten = "Tụ Khí"
            };
        }

        private static KiepCardRow CreateTk07()
        {
            return new KiepCardRow
            {
                Id = "TK_07",
                Kind = KiepCardKind.ChienLuoc,
                Hiem = false,
                TrongSo = 10,
                Limit = KiepLimit.MoiLuot,
                LimitCount = 1,
                CanHoPhap = false,
                CamODot = 0,
                Effects = new[] { "EF_TK_07_1", "EF_TK_07_2" },
                Icon = "ICO_TK_07",
                Ten = "Chuyển Vận"
            };
        }

        private static KiepCardRow CreateTk09()
        {
            return new KiepCardRow
            {
                Id = "TK_09",
                Kind = KiepCardKind.MaoHiem,
                Hiem = true,
                TrongSo = 6,
                Limit = KiepLimit.MoiKiep,
                LimitCount = 1,
                CanHoPhap = false,
                CamODot = 0,
                Effects = new[] { "EF_TK_09_1", "EF_TK_09_2" },
                Icon = "ICO_TK_09",
                Ten = "Tử Chiến"
            };
        }

        private static KiepCardRow CreateTk12()
        {
            return new KiepCardRow
            {
                Id = "TK_12",
                Kind = KiepCardKind.MaoHiem,
                Hiem = false,
                TrongSo = 8,
                Limit = KiepLimit.None,
                LimitCount = 0,
                CanHoPhap = false,
                CamODot = 6,
                Effects = new[] { "EF_TK_12_1", "EF_TK_12_2" },
                Icon = "ICO_TK_12",
                Ten = "Nghịch Lôi"
            };
        }

        private static KiepCardRow CreateTk13()
        {
            return new KiepCardRow
            {
                Id = "TK_13",
                Kind = KiepCardKind.AnToan,
                Hiem = false,
                TrongSo = 12,
                Limit = KiepLimit.MoiKiep,
                LimitCount = 2,
                CanHoPhap = false,
                CamODot = 0,
                Effects = new[] { "EF_TK_13_1" },
                Icon = "ICO_TK_13",
                Ten = "Định Tâm"
            };
        }

        private static IReadOnlyDictionary<string, KiepEffectRow> CreateAllTestEffects()
        {
            return new Dictionary<string, KiepEffectRow>
            {
                ["EF_TK_01_1"] = new KiepEffectRow
                {
                    Id = "EF_TK_01_1",
                    Loai = "HEAL_MAXHP",
                    MucTieu = "SELF",
                    GiaTri = 800,
                    MoTa = "Hồi 8% HP tối đa"
                },
                ["EF_TK_02_1"] = new KiepEffectRow
                {
                    Id = "EF_TK_02_1",
                    Loai = "KIEP_BLOCK_BOLT",
                    MucTieu = "SELF",
                    GiaTri = 1,
                    SoDot = 1,
                    MoTa = "Chặn 1 tia đợt kế"
                },
                ["EF_TK_03_1"] = new KiepEffectRow
                {
                    Id = "EF_TK_03_1",
                    Loai = "STAT_MOD",
                    MucTieu = "SELF",
                    GiaTri = 400,
                    ChiSo = "DEF",
                    SoDot = 0,
                    MoTa = "+4% Thủ đến hết kiếp"
                },
                ["EF_TK_06_1"] = new KiepEffectRow
                {
                    Id = "EF_TK_06_1",
                    Loai = "KIEP_CHARGE_NEXT",
                    MucTieu = "SELF",
                    GiaTri = 15000,
                    MoTa = "Thẻ lượt sau ×1,5"
                },
                ["EF_TK_07_1"] = new KiepEffectRow
                {
                    Id = "EF_TK_07_1",
                    Loai = "KIEP_HP_COST_MAX",
                    MucTieu = "SELF",
                    GiaTri = 300,
                    MoTa = "Mất 3% HP tối đa"
                },
                ["EF_TK_07_2"] = new KiepEffectRow
                {
                    Id = "EF_TK_07_2",
                    Loai = "KIEP_REROLL",
                    MucTieu = "SELF",
                    GiaTri = 4,
                    MoTa = "Rút lại 4 thẻ"
                },
                ["EF_TK_09_1"] = new KiepEffectRow
                {
                    Id = "EF_TK_09_1",
                    Loai = "KIEP_LAST_STAND",
                    MucTieu = "SELF",
                    GiaTri = 2000,
                    DieuKien = "HP_BELOW",
                    DieuKienThamSo = 1500,
                    SoDot = 0,
                    MoTa = "Một lần: HP dưới 15% hồi 20% HP tối đa"
                },
                ["EF_TK_09_2"] = new KiepEffectRow
                {
                    Id = "EF_TK_09_2",
                    Loai = "KIEP_WAVE_DMG_MOD",
                    MucTieu = "SELF",
                    GiaTri = 1000,
                    SoDot = 1,
                    MoTa = "Đợt kế +10%"
                },
                ["EF_TK_12_1"] = new KiepEffectRow
                {
                    Id = "EF_TK_12_1",
                    Loai = "KIEP_WAVE_DMG_MOD",
                    MucTieu = "SELF",
                    GiaTri = 1500,
                    SoDot = 1,
                    MoTa = "Đợt kế +15%"
                },
                ["EF_TK_12_2"] = new KiepEffectRow
                {
                    Id = "EF_TK_12_2",
                    Loai = "KIEP_WAVE_DMG_MOD",
                    MucTieu = "SELF",
                    GiaTri = -1200,
                    SoDot = 2,
                    TreDot = 1,
                    MoTa = "2 đợt sau đó mỗi đợt −12%"
                },
                ["EF_TK_13_1"] = new KiepEffectRow
                {
                    Id = "EF_TK_13_1",
                    Loai = "STAT_MOD",
                    MucTieu = "TAM_MA",
                    GiaTri = -800,
                    ChiSo = "ALL_CORE",
                    MoTa = "v10 Định Tâm: bóng Tâm Ma −8% HP/Công/Thủ, tối đa 2 lần"
                }
            };
        }

        private sealed class FixedRandom : IRandom
        {
            private readonly int _value;

            public FixedRandom(int value)
            {
                _value = value;
            }

            public int NextInt(int minInclusive, int maxExclusive)
            {
                if (_value < minInclusive)
                {
                    return minInclusive;
                }

                if (_value >= maxExclusive)
                {
                    return maxExclusive - 1;
                }

                return _value;
            }

            public float NextFloat()
            {
                return 0f;
            }
        }
    }
}
