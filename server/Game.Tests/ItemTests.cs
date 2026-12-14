using System;
using System.Collections.Generic;
using Game.Shared.Combat;
using Game.Shared.Item;
using Game.Shared.Random;
using Xunit;

namespace Game.Tests
{
    /// <summary>Kiểm thử bộ máy vật phẩm, trang bị, cường hóa, rơi đồ, túi và tiền tệ (Game.Shared.Item).</summary>
    public class ItemTests
    {
        private const string SoDongMacDinh = "PHAM:0;PHAP:1;LINH:2;BAO:3;TIEN:4";

        [Fact]
        public void EquipCode_TryParseAndMake_AcceptsValidAndRejectsInvalid()
        {
            Assert.Equal("EQ_T0_PHAM0", EquipCode.Make(0, 0));
            Assert.Equal("EQ_T7_PHAM4", EquipCode.Make(7, 4));

            Assert.True(EquipCode.TryParse("EQ_T0_PHAM0", out int bac0, out int pham0));
            Assert.Equal(0, bac0);
            Assert.Equal(0, pham0);

            Assert.True(EquipCode.TryParse("EQ_T7_PHAM4", out int bac7, out int pham4));
            Assert.Equal(7, bac7);
            Assert.Equal(4, pham4);

            Assert.True(EquipCode.TryParse("EQ_T3_PHAM2", out int bac3, out int pham2));
            Assert.Equal(3, bac3);
            Assert.Equal(2, pham2);

            Assert.False(EquipCode.TryParse(null, out _, out _));
            Assert.False(EquipCode.TryParse("", out _, out _));
            Assert.False(EquipCode.TryParse("PIL_HP_1", out _, out _));
            Assert.False(EquipCode.TryParse("EQ_T8_PHAM0", out _, out _));
            Assert.False(EquipCode.TryParse("EQ_T0_PHAM5", out _, out _));
            Assert.False(EquipCode.TryParse("EQ_T-1_PHAM0", out _, out _));
            Assert.False(EquipCode.TryParse("EQ_T01_PHAM0", out _, out _));
            Assert.False(EquipCode.TryParse("EQ_T1_PHAM", out _, out _));
            Assert.False(EquipCode.TryParse("EQ_T1_PHAM2_EXTRA", out _, out _));
        }

        [Fact]
        public void EquipSlots_And_ItemQuality_FollowSpec()
        {
            Assert.Equal(10, EquipSlots.All.Length);
            Assert.Equal(0, EquipSlots.IndexOf("VK"));
            Assert.Equal(9, EquipSlots.IndexOf("NB"));
            Assert.Equal(-1, EquipSlots.IndexOf("KHAC"));
            Assert.Equal(-1, EquipSlots.IndexOf(null));
            Assert.True(EquipSlots.IsValid("AO"));
            Assert.False(EquipSlots.IsValid("ao"));

            Assert.Equal(10000, ItemQuality.PhamCoefBp(-1));
            Assert.Equal(10000, ItemQuality.PhamCoefBp(0));
            Assert.Equal(11000, ItemQuality.PhamCoefBp(1));
            Assert.Equal(12000, ItemQuality.PhamCoefBp(2));
            Assert.Equal(13500, ItemQuality.PhamCoefBp(3));
            Assert.Equal(15000, ItemQuality.PhamCoefBp(4));
            Assert.Equal(15000, ItemQuality.PhamCoefBp(9));
            Assert.Equal(100, ItemQuality.HoanMy);

            Assert.Equal(0, ItemQuality.SubStatCount(SoDongMacDinh, 0));
            Assert.Equal(1, ItemQuality.SubStatCount(SoDongMacDinh, 1));
            Assert.Equal(2, ItemQuality.SubStatCount(SoDongMacDinh, 2));
            Assert.Equal(3, ItemQuality.SubStatCount(SoDongMacDinh, 3));
            Assert.Equal(4, ItemQuality.SubStatCount(SoDongMacDinh, 4));
            Assert.Equal(0, ItemQuality.SubStatCount(SoDongMacDinh, -1));
            Assert.Equal(0, ItemQuality.SubStatCount(SoDongMacDinh, 5));
        }

        [Fact]
        public void EquipGenerator_Pham0HasNoSubStats_Pham3HasThreeUniqueValidSlotSubStats()
        {
            EquipTables tables = CreateTables();
            var rng = new XorShiftRandom(101);

            ItemInstance pham0 = EquipGenerator.Generate(tables, rng, bac: 1, pham: 0, fixedSlot: "VK");
            Assert.Equal("EQ_T1_PHAM0", pham0.ItemId);
            Assert.Equal(1, pham0.Qty);
            Assert.Equal(0, pham0.Enhance);
            Assert.Equal(0L, pham0.Uid);
            Assert.Equal("VK", pham0.EqSlot);
            Assert.True(pham0.IsEquip);
            Assert.Empty(pham0.Subs);

            IReadOnlyList<SubStatRow> vkPool = tables.SubStatsFor("VK");
            var allowedIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < vkPool.Count; i++)
            {
                allowedIds.Add(vkPool[i].Id);
            }

            for (int run = 0; run < 20; run++)
            {
                ItemInstance pham3 = EquipGenerator.Generate(tables, rng, bac: 3, pham: 3, fixedSlot: "VK");
                Assert.Equal("EQ_T3_PHAM3", pham3.ItemId);
                Assert.Equal(3, pham3.Subs.Count);

                var seen = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < pham3.Subs.Count; i++)
                {
                    SubStat sub = pham3.Subs[i];
                    Assert.Contains(sub.Id, allowedIds);
                    Assert.True(seen.Add(sub.Id), "Các dòng phụ trên cùng một món không được trùng Id.");
                }
            }
        }

        [Fact]
        public void EquipGenerator_SubStatValueAlwaysWithin40To100PercentOfMax()
        {
            EquipTables tables = CreateTables();
            var rng = new XorShiftRandom(202);
            IReadOnlyList<SubStatRow> vkPool = tables.SubStatsFor("VK");

            var maxById = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < vkPool.Count; i++)
            {
                maxById[vkPool[i].Id] = EquipGenerator.MaxAtBac(vkPool[i], 4);
            }

            for (int run = 0; run < 50; run++)
            {
                ItemInstance item = EquipGenerator.Generate(tables, rng, bac: 4, pham: 3, fixedSlot: "VK");
                for (int i = 0; i < item.Subs.Count; i++)
                {
                    SubStat sub = item.Subs[i];
                    int maxVal = maxById[sub.Id];
                    int minExpected = Math.Max(1, (int)((long)maxVal * 4000L / 10000L));
                    int maxExpected = Math.Max(1, maxVal);
                    Assert.InRange(sub.Value, minExpected, maxExpected);
                }
            }
        }

        [Fact]
        public void EquipGenerator_MaxAtBac_InterpolatesAndClampsProperly()
        {
            var atkPct = new SubStatRow { Id = "ATK_PCT", MaxBac1 = 300, MaxBac7 = 800 };
            Assert.Equal(300, EquipGenerator.MaxAtBac(atkPct, 0));
            Assert.Equal(300, EquipGenerator.MaxAtBac(atkPct, 1));
            Assert.Equal(550, EquipGenerator.MaxAtBac(atkPct, 4));
            Assert.Equal(800, EquipGenerator.MaxAtBac(atkPct, 7));
            Assert.Equal(800, EquipGenerator.MaxAtBac(atkPct, 9));

            var elemRes = new SubStatRow { Id = "ELEM_RES", MaxBac1 = 20, MaxBac7 = 160 };
            Assert.Equal(20, EquipGenerator.MaxAtBac(elemRes, 1));
            Assert.Equal(90, EquipGenerator.MaxAtBac(elemRes, 4));
            Assert.Equal(160, EquipGenerator.MaxAtBac(elemRes, 7));
        }

        [Fact]
        public void EquipGenerator_ElemResHasValidElement1To5_OthersHaveZero()
        {
            var onlyElemResAndHp = new List<SubStatRow>
            {
                new SubStatRow { Id = "ELEM_RES", ORa = new[] { "NB" }, MaxBac1 = 20, MaxBac7 = 160, DonVi = "DIEM" },
                new SubStatRow { Id = "CDR", ORa = new[] { "NB" }, MaxBac1 = 100, MaxBac7 = 400, DonVi = "PCT_BP" }
            };
            var tables = new EquipTables(
                CreateEquipBaseRows(),
                onlyElemResAndHp,
                CreateQualityWeightRows(),
                CreateEnhanceRows(),
                CreateEnhanceTierRows(),
                SoDongMacDinh);

            var rng = new XorShiftRandom(303);
            var seenElems = new HashSet<byte>();

            for (int i = 0; i < 40; i++)
            {
                ItemInstance item = EquipGenerator.Generate(tables, rng, bac: 2, pham: 2, fixedSlot: "NB");
                Assert.Equal(2, item.Subs.Count);
                for (int j = 0; j < item.Subs.Count; j++)
                {
                    SubStat sub = item.Subs[j];
                    if (sub.Id == "ELEM_RES")
                    {
                        Assert.InRange(sub.Elem, (byte)1, (byte)5);
                        seenElems.Add(sub.Elem);
                    }
                    else
                    {
                        Assert.Equal((byte)0, sub.Elem);
                    }
                }
            }

            Assert.True(seenElems.Count >= 3, "ELEM_RES phải phân bổ ngẫu nhiên trên các hệ 1..5.");
        }

        [Fact]
        public void EquipGenerator_Pham4AddsSpecialLineAfterRegularSubStats()
        {
            EquipTables tables = CreateTables();
            var rng = new XorShiftRandom(404);

            for (int run = 0; run < 20; run++)
            {
                ItemInstance tien = EquipGenerator.Generate(tables, rng, bac: 5, pham: 4, fixedSlot: "VK");
                Assert.Equal(5, tien.Subs.Count);

                for (int i = 0; i < 4; i++)
                {
                    Assert.False(SpecialLines.IsSpecial(tien.Subs[i].Id));
                    Assert.True(tien.Subs[i].Value >= 1);
                }

                SubStat last = tien.Subs[4];
                Assert.True(SpecialLines.IsSpecial(last.Id));
                Assert.Equal(0, last.Value);
                Assert.Equal((byte)0, last.Elem);
            }
        }

        [Fact]
        public void EquipGenerator_QualityIn90To100_AndAlways100WhenOnly100HasWeight()
        {
            EquipTables normalTables = CreateTables();
            var rng = new XorShiftRandom(505);

            for (int i = 0; i < 100; i++)
            {
                ItemInstance item = EquipGenerator.Generate(normalTables, rng, bac: 1, pham: 0, fixedSlot: null);
                Assert.InRange(item.Quality, 90, 100);
                Assert.True(EquipSlots.IsValid(item.EqSlot));
            }

            var onlyHoanMy = new EquipTables(
                CreateEquipBaseRows(),
                CreateSubStatRows(),
                new List<QualityWeightRow> { new QualityWeightRow { DoTinh = 100, TrongSo = 1, Nhan = "HOAN_MY" } },
                CreateEnhanceRows(),
                CreateEnhanceTierRows(),
                SoDongMacDinh);

            for (int i = 0; i < 20; i++)
            {
                ItemInstance item = EquipGenerator.Generate(onlyHoanMy, rng, bac: 1, pham: 1, fixedSlot: "VK");
                Assert.Equal(ItemQuality.HoanMy, item.Quality);
            }
        }

        [Fact]
        public void EquipStats_MainValueAndMainStats_ComputeSequentiallyInLong()
        {
            // goc 40, phẩm 1 (11000 bp) -> 44, độ tinh 95 -> 41, +8 (+36%) -> 55
            Assert.Equal(55L, EquipStats.MainValue(40L, pham: 1, quality: 95, enhancePct: 36));
            Assert.Equal(0L, EquipStats.MainValue(0L, pham: 4, quality: 100, enhancePct: 110));
            Assert.Equal(1L, EquipStats.MainValue(1L, pham: 0, quality: 90, enhancePct: 0));

            EquipTables tables = CreateTables();
            Assert.Equal(3, tables.MaxBac);

            var vk = new ItemInstance
            {
                EqSlot = "VK",
                Bac = 1,
                Pham = 1,
                Quality = 95,
                Enhance = 8
            };
            var mainOut = new List<KeyValuePair<string, long>>();
            EquipStats.MainStats(tables, vk, mainOut);

            Assert.Single(mainOut);
            Assert.Equal("atk", mainOut[0].Key);
            Assert.Equal(55L, mainOut[0].Value);
        }

        [Fact]
        public void EquipStats_SumAndApplyTo_AddsFlatBeforePercentAndMapsAllStats()
        {
            EquipTables tables = CreateTables();

            var weapon = new ItemInstance
            {
                Uid = 1,
                Loc = ItemLocation.Mac,
                EqSlot = "VK",
                Bac = 1,
                Pham = 1,
                Quality = 95,
                Enhance = 8, // atk = 55
                Subs = new List<SubStat>
                {
                    new SubStat("ATK_PCT", 1000), // +10%
                    new SubStat("CRIT", 300),
                    new SubStat("CRIT_DMG", 800),
                    new SubStat("PEN", 250),
                    new SubStat("LIFESTEAL", 100),
                    new SubStat("ELEM_ATK", 40),
                    new SubStat(SpecialLines.ThienPhat, 0) // bỏ qua
                }
            };

            var armor = new ItemInstance
            {
                Uid = 2,
                Loc = ItemLocation.Mac,
                EqSlot = "AO",
                Bac = 1,
                Pham = 0,
                Quality = 100,
                Enhance = 0, // hp = 201, df = 17
                Subs = new List<SubStat>
                {
                    new SubStat("HP_PCT", 500),  // +5%
                    new SubStat("DEF_PCT", 2000), // +20%
                    new SubStat("CRIT_RES", 200),
                    new SubStat("DMG_UP", 150),
                    new SubStat("DMG_RED", 250),
                    new SubStat("ELEM_RES", 35, (byte)Element.Hoa),
                    new SubStat("MOVE", 400),
                    new SubStat("CDR", 150),
                    new SubStat("HEAL_UP", 300),
                    new SubStat("TU_VI", 250),
                    new SubStat("DROP", 200)
                }
            };

            var bagOnly = new ItemInstance
            {
                Uid = 3,
                Loc = ItemLocation.Tui,
                EqSlot = "VK",
                Bac = 1,
                Pham = 4,
                Quality = 100,
                Enhance = 8
            };

            EquipBonus bonus = EquipStats.Sum(tables, new[] { weapon, armor, bagOnly });
            Assert.Equal(55L, bonus.Atk);
            Assert.Equal(201L, bonus.Hp);
            Assert.Equal(17L, bonus.Def);
            Assert.Equal(40L, bonus.ElemAtk);
            Assert.Equal(35L, bonus.ElemRes[(int)Element.Hoa - 1]);
            Assert.Equal(400, bonus.Move);
            Assert.Equal(150, bonus.Cdr);
            Assert.Equal(300, bonus.HealUp);
            Assert.Equal(250, bonus.TuVi);
            Assert.Equal(200, bonus.Drop);

            var stats = new StatBlock
            {
                Atk = 145L, // + 55 flat = 200, rồi +10% = 220
                Hp = 799L,  // + 201 flat = 1000, rồi +5% = 1050
                Def = 83L   // + 17 flat = 100, rồi +20% = 120
            };
            EquipStats.ApplyTo(bonus, stats);

            Assert.Equal(220L, stats.Atk);
            Assert.Equal(1050L, stats.Hp);
            Assert.Equal(120L, stats.Def);
            Assert.Equal(40L, stats.ElemAtk);
            Assert.Equal(35L, stats.GetElemRes(Element.Hoa));
            Assert.Equal(StatBlock.DefaultCritBp + 300, stats.CritBp);
            Assert.Equal(StatBlock.DefaultCritDmgBp + 800, stats.CritDmgBp);
            Assert.Equal(200, stats.CritResBp);
            Assert.Equal(250, stats.PenBp);
            Assert.Equal(100, stats.LifestealBp);
            Assert.Equal(150, stats.DmgUpBp);
            Assert.Equal(250, stats.DmgDownBp);
        }

        [Fact]
        public void EnhanceRules_Roll_HandlesSuccessGiuTut1Ve12AndAccumulationCap()
        {
            var rowSuccess = new EnhanceRow { Muc = 6, TiLeBp = 7000, ThatBai = "GIU" };
            var rowGiu = new EnhanceRow { Muc = 6, TiLeBp = 0, ThatBai = "GIU" };
            var rowTut1 = new EnhanceRow { Muc = 9, TiLeBp = 4000, ThatBai = "TUT_1" };
            var rowVe12 = new EnhanceRow { Muc = 14, TiLeBp = 1100, ThatBai = "VE_12" };

            // Thành công: tăng mức và reset tích lũy về 0
            EnhanceOutcome ok = EnhanceRules.Roll(new StubRandom(0), rowSuccess, currentLevel: 5, accumBp: 600, bonusBp: 0);
            Assert.True(ok.Success);
            Assert.Equal(6, ok.NewLevel);
            Assert.Equal(0, ok.NewAccumBp);
            Assert.Equal(7600, ok.RateBp);

            // Thất bại GIU: giữ mức, cộng +200 mỗi lần tới trần 2000
            int accum = 0;
            for (int step = 1; step <= 12; step++)
            {
                EnhanceOutcome failGiu = EnhanceRules.Roll(new StubRandom(9999), rowGiu, currentLevel: 5, accumBp: accum, bonusBp: 0);
                Assert.False(failGiu.Success);
                Assert.Equal(5, failGiu.NewLevel);
                int expectedAccum = Math.Min(EnhanceRules.AccumMaxBp, step * EnhanceRules.AccumStepBp);
                Assert.Equal(expectedAccum, failGiu.NewAccumBp);
                accum = failGiu.NewAccumBp;
            }

            Assert.Equal(EnhanceRules.AccumMaxBp, accum);

            // Thất bại TUT_1: tụt 1 mức và tích lũy về 0
            EnhanceOutcome failTut = EnhanceRules.Roll(new StubRandom(9999), rowTut1, currentLevel: 8, accumBp: 400, bonusBp: 0);
            Assert.False(failTut.Success);
            Assert.Equal(7, failTut.NewLevel);
            Assert.Equal(0, failTut.NewAccumBp);

            // Thất bại VE_12 từ mức 13: về +12 và tích lũy về 0 vì mức đã đổi
            EnhanceOutcome failVe12Drop = EnhanceRules.Roll(new StubRandom(9999), rowVe12, currentLevel: 13, accumBp: 600, bonusBp: 0);
            Assert.False(failVe12Drop.Success);
            Assert.Equal(12, failVe12Drop.NewLevel);
            Assert.Equal(0, failVe12Drop.NewAccumBp);

            // Thất bại VE_12 khi đang ở mức 12 (lên +13): mức không đổi nên vẫn tích lũy +200
            EnhanceOutcome failVe12Stay = EnhanceRules.Roll(new StubRandom(9999), rowVe12, currentLevel: 12, accumBp: 600, bonusBp: 0);
            Assert.False(failVe12Stay.Success);
            Assert.Equal(12, failVe12Stay.NewLevel);
            Assert.Equal(800, failVe12Stay.NewAccumBp);
        }

        [Fact]
        public void EnhanceRules_FinalRateUnlockFeeAndStoneId_MatchRules()
        {
            EquipTables tables = CreateTables();
            var row = new EnhanceRow { Muc = 8, TiLeBp = 9500, DaCap = 5, PhiXBacCong1 = 1500 };

            Assert.Equal(10000, EnhanceRules.FinalRateBp(row, accumBp: 1000, bonusBp: 2000));
            Assert.Equal(9500, EnhanceRules.FinalRateBp(row, accumBp: 0, bonusBp: 0));

            Assert.True(EnhanceRules.IsUnlocked(8, realmIndex: 0, tangTrongCanhGioi: 0));
            Assert.True(EnhanceRules.IsUnlocked(8, realmIndex: 2, tangTrongCanhGioi: 4));
            Assert.False(EnhanceRules.IsUnlocked(9, realmIndex: 1, tangTrongCanhGioi: 9));
            Assert.False(EnhanceRules.IsUnlocked(9, realmIndex: 2, tangTrongCanhGioi: 4));
            Assert.True(EnhanceRules.IsUnlocked(9, realmIndex: 2, tangTrongCanhGioi: 5));
            Assert.True(EnhanceRules.IsUnlocked(16, realmIndex: 3, tangTrongCanhGioi: 1));

            // Bậc 3 có hệ số phí 14 (×14/10): 1500 × 14 / 10 = 2100
            Assert.Equal(2100L, EnhanceRules.Fee(tables, row, bac: 3));
            // Bậc không có trong bảng mặc định hệ số 10: 1500 × 10 / 10 = 1500
            Assert.Equal(1500L, EnhanceRules.Fee(tables, row, bac: 99));

            Assert.Equal("STN_CH_05", EnhanceRules.StoneId(row));
            Assert.Equal("STN_CH_12", EnhanceRules.StoneId(new EnhanceRow { DaCap = 12 }));
        }

        [Fact]
        public void DropRoller_RollLinhThachAndSplitLocked_FollowRules()
        {
            var rows = new List<DropRow>
            {
                new DropRow { PoolId = "P1", ItemId = "ALWAYS", TiLeBp = 10000, SlMin = 2, SlMax = 2, DieuKien = "" },
                new DropRow { PoolId = "P1", ItemId = "NEVER", TiLeBp = 0, SlMin = 1, SlMax = 3, DieuKien = "" },
                new DropRow { PoolId = "P1", ItemId = "EVENT_ONLY", TiLeBp = 10000, SlMin = 1, SlMax = 1, DieuKien = "EVT_TET" },
                new DropRow { PoolId = "P1", ItemId = "CLAMP_QTY", TiLeBp = 10000, SlMin = 3, SlMax = 1, DieuKien = null },
                new DropRow { PoolId = "P1", ItemId = "MIN_ONE", TiLeBp = 10000, SlMin = 0, SlMax = 0, DieuKien = "" }
            };

            var rng = new XorShiftRandom(606);
            var drops = new List<KeyValuePair<string, int>>();

            for (int i = 0; i < 10; i++)
            {
                drops.Clear();
                DropRoller.Roll(rng, rows, dropBonusBp: 9000, drops);

                Assert.Equal(3, drops.Count);
                Assert.Equal("ALWAYS", drops[0].Key);
                Assert.Equal(2, drops[0].Value);
                Assert.Equal("CLAMP_QTY", drops[1].Key);
                Assert.Equal(3, drops[1].Value);
                Assert.Equal("MIN_ONE", drops[2].Key);
                Assert.Equal(1, drops[2].Value);
            }

            // Kiểm tra trần dropBonusBp = 5000 (×1.5): TiLeBp 5000 -> tối đa 7500 (roll 7500 phải trượt)
            var bonusRows = new List<DropRow>
            {
                new DropRow { PoolId = "P2", ItemId = "CAP_CHECK", TiLeBp = 5000, SlMin = 1, SlMax = 1 }
            };
            drops.Clear();
            DropRoller.Roll(new StubRandom(7500), bonusRows, dropBonusBp: 10000, drops);
            Assert.Empty(drops);

            drops.Clear();
            DropRoller.Roll(new StubRandom(7499), bonusRows, dropBonusBp: 10000, drops);
            Assert.Single(drops);

            // Linh thạch ±30% và chia 40:60
            for (int i = 0; i < 50; i++)
            {
                long lt = DropRoller.RollLinhThach(rng, 1000L);
                Assert.InRange(lt, 700L, 1300L);
            }

            DropRoller.SplitLocked(1000L, out long free, out long locked);
            Assert.Equal(400L, free);
            Assert.Equal(600L, locked);

            DropRoller.SplitLocked(1L, out long free1, out long locked1);
            Assert.Equal(0L, free1);
            Assert.Equal(1L, locked1);
        }

        [Fact]
        public void Inventory_StackingFullBagConsumeAndRemoveQty_WorkCorrectly()
        {
            var inv = new Inventory(capacity: 2);
            long nextUid = 100;
            Func<long> allocUid = () => ++nextUid;
            var changed = new List<ItemInstance>();
            var removed = new List<long>();

            Assert.True(inv.CanAdd("PIL_HP_1", 15, stackMax: 10));
            Assert.False(inv.CanAdd("PIL_HP_1", 21, stackMax: 10));

            inv.AddStack("PIL_HP_1", 15, stackMax: 10, allocUid, changed);
            Assert.Equal(2, changed.Count);
            Assert.Equal(0, inv.FreeSlots);
            Assert.Equal(-1, inv.FirstFreeSlot());
            Assert.Equal(15, inv.CountOf("PIL_HP_1"));

            // Chồng thêm 5 vào ô thứ 2 đang có 5 (không cần ô trống mới)
            Assert.True(inv.CanAdd("PIL_HP_1", 5, stackMax: 10));
            Assert.False(inv.CanAdd("PIL_HP_1", 6, stackMax: 10));
            changed.Clear();
            inv.AddStack("PIL_HP_1", 5, stackMax: 10, allocUid, changed);
            Assert.Single(changed);
            Assert.Equal(20, inv.CountOf("PIL_HP_1"));

            // Không thêm được instance khi đầy
            Assert.False(inv.AddInstance(new ItemInstance { Uid = 999, ItemId = "STN_CH_01", Qty = 1 }, changed));

            // Giảm ô đầu xuống 3 để thử Consume trừ ô số lượng nhỏ nhất trước
            changed.Clear();
            removed.Clear();
            long firstUid = inv.Items[0].Uid;
            long secondUid = inv.Items[1].Uid;
            Assert.True(inv.RemoveQty(firstUid, 7, changed, removed));
            Assert.Equal(3, inv.Find(firstUid).Qty);
            Assert.Equal(10, inv.Find(secondUid).Qty);

            // Consume thiếu -> false, không thay đổi
            changed.Clear();
            removed.Clear();
            Assert.False(inv.Consume("PIL_HP_1", 14, changed, removed));
            Assert.Equal(13, inv.CountOf("PIL_HP_1"));

            // Consume 5 -> xóa sạch ô nhỏ (3) rồi trừ 2 ở ô lớn (10 -> 8)
            Assert.True(inv.Consume("PIL_HP_1", 5, changed, removed));
            Assert.Single(removed);
            Assert.Equal(firstUid, removed[0]);
            Assert.Single(changed);
            Assert.Equal(secondUid, changed[0].Uid);
            Assert.Equal(8, changed[0].Qty);
            Assert.Equal(1, inv.FreeSlots);
            Assert.Equal(0, inv.FirstFreeSlot());
        }

        [Fact]
        public void Inventory_EquipSwapAndUnequipWhenFull_FollowRules()
        {
            var inv = new Inventory(capacity: 2);
            var changed = new List<ItemInstance>();

            var sword1 = new ItemInstance { Uid = 1, ItemId = "EQ_T1_PHAM0", Qty = 1, EqSlot = "VK", Bac = 1 };
            var sword2 = new ItemInstance { Uid = 2, ItemId = "EQ_T1_PHAM2", Qty = 1, EqSlot = "VK", Bac = 1, Pham = 2 };
            var potion = new ItemInstance { Uid = 3, ItemId = "PIL_HP_1", Qty = 5 };

            Assert.True(inv.AddInstance(sword1, changed));
            Assert.True(inv.AddInstance(sword2, changed));
            Assert.Equal(0, inv.FreeSlots);

            // Mặc sword1 vào ô VK -> chuyển sang Mac và giải phóng 1 ô túi
            Assert.True(inv.Equip(1, out ItemInstance unequipped1));
            Assert.Null(unequipped1);
            Assert.Equal(ItemLocation.Mac, sword1.Loc);
            Assert.Equal(EquipSlots.IndexOf("VK"), sword1.Slot);
            Assert.Same(sword1, inv.EquippedAt("VK"));
            Assert.Equal(1, inv.FreeSlots);
            Assert.Equal(0, inv.CountOf("EQ_T1_PHAM0"));

            // Lấp kín ô túi còn lại bằng thuốc; không thể mặc vật phẩm không phải trang bị
            Assert.True(inv.AddInstance(potion, changed));
            Assert.Equal(0, inv.FreeSlots);
            Assert.False(inv.Equip(3, out _));

            // Túi đầy vẫn đổi chỗ được giữa sword2 (ở ô túi 1) và sword1 (đang mặc)
            int sword2BagSlot = sword2.Slot;
            Assert.True(inv.Equip(2, out ItemInstance swappedOut));
            Assert.Same(sword1, swappedOut);
            Assert.Equal(ItemLocation.Tui, sword1.Loc);
            Assert.Equal(sword2BagSlot, sword1.Slot);
            Assert.Equal(ItemLocation.Mac, sword2.Loc);
            Assert.Same(sword2, inv.EquippedAt("VK"));
            Assert.Equal(1, inv.CountOf("EQ_T1_PHAM0"));

            var equippedList = new List<ItemInstance>(inv.Equipped());
            Assert.Single(equippedList);
            Assert.Same(sword2, equippedList[0]);

            // Túi đang đầy -> Unequip phải thất bại
            Assert.False(inv.Unequip("VK", out ItemInstance failUnequip));
            Assert.Null(failUnequip);
            Assert.Same(sword2, inv.EquippedAt("VK"));

            // Gỡ thuốc để có 1 ô trống -> Unequip thành công
            Assert.True(inv.RemoveQty(3, 5, changed, null));
            Assert.True(inv.Unequip("VK", out ItemInstance unequipped2));
            Assert.Same(sword2, unequipped2);
            Assert.Equal(ItemLocation.Tui, sword2.Loc);
            Assert.Null(inv.EquippedAt("VK"));
        }

        [Fact]
        public void CurrencyRules_TrySpendLinhThachAndAddCapped_FollowRules()
        {
            long free = 500L;
            long locked = 300L;

            // Tiêu ít hơn khóa -> chỉ trừ khóa
            Assert.True(CurrencyRules.TrySpendLinhThach(ref free, ref locked, 200L));
            Assert.Equal(500L, free);
            Assert.Equal(100L, locked);

            // Tiêu vượt khóa -> trừ hết khóa rồi trừ phần thiếu ở thường
            Assert.True(CurrencyRules.TrySpendLinhThach(ref free, ref locked, 250L));
            Assert.Equal(350L, free);
            Assert.Equal(0L, locked);

            // Không đủ tổng -> false, không thay đổi cả hai số dư
            Assert.False(CurrencyRules.TrySpendLinhThach(ref free, ref locked, 400L));
            Assert.Equal(350L, free);
            Assert.Equal(0L, locked);

            // AddCapped: có trần, không giới hạn (max <= 0), và không âm
            Assert.Equal(1000L, CurrencyRules.AddCapped(900L, 500L, 1000L));
            Assert.Equal(1400L, CurrencyRules.AddCapped(900L, 500L, 0L));
            Assert.Equal(1400L, CurrencyRules.AddCapped(900L, 500L, -1L));
            Assert.Equal(0L, CurrencyRules.AddCapped(100L, -300L, 1000L));
        }

        [Fact]
        public void CurrencyRules_DayKeyResetsAt17Utc_AndWeekKeyResetsMonday0hUtcPlus7()
        {
            // 16:59:59.999 UTC = 23:59:59.999 UTC+7; 17:00:00.000 UTC = 00:00:00.000 UTC+7 ngày hôm sau
            long beforeMidnightVn = new DateTimeOffset(2026, 12, 14, 16, 59, 59, TimeSpan.Zero).ToUnixTimeMilliseconds() + 999L;
            long atMidnightVn = new DateTimeOffset(2026, 12, 14, 17, 0, 0, TimeSpan.Zero).ToUnixTimeMilliseconds();

            Assert.Equal(CurrencyRules.DayKey(beforeMidnightVn) + 1L, CurrencyRules.DayKey(atMidnightVn));

            // 2026-12-13 là Chủ nhật -> 17:00 UTC là thứ Hai 2026-12-14 00:00 UTC+7 (sang tuần mới)
            var sundayUtc = new DateTimeOffset(2026, 12, 13, 17, 0, 0, TimeSpan.Zero);
            Assert.Equal(DayOfWeek.Sunday, sundayUtc.DayOfWeek);

            long endOfSundayVn = sundayUtc.ToUnixTimeMilliseconds() - 1L;
            long startOfMondayVn = sundayUtc.ToUnixTimeMilliseconds();
            long endOfNextSundayVn = sundayUtc.AddDays(7).ToUnixTimeMilliseconds() - 1L;
            long startOfNextMondayVn = sundayUtc.AddDays(7).ToUnixTimeMilliseconds();

            long weekPrev = CurrencyRules.WeekKey(endOfSundayVn);
            long weekCur = CurrencyRules.WeekKey(startOfMondayVn);
            Assert.Equal(weekPrev + 1L, weekCur);
            Assert.Equal(weekCur, CurrencyRules.WeekKey(endOfNextSundayVn));
            Assert.Equal(weekCur + 1L, CurrencyRules.WeekKey(startOfNextMondayVn));
        }

        [Fact]
        public void ItemInstance_Clone_DeepCopiesSubStats()
        {
            var original = new ItemInstance
            {
                Uid = 42,
                ItemId = "EQ_T2_PHAM1",
                Qty = 1,
                Loc = ItemLocation.Mac,
                Slot = 0,
                Locked = true,
                EqSlot = "VK",
                Bac = 2,
                Pham = 1,
                Quality = 97,
                Enhance = 6,
                EnhanceAccumBp = 400,
                Subs = new List<SubStat> { new SubStat("CRIT", 200) }
            };

            ItemInstance copy = original.Clone();
            copy.Subs.Add(new SubStat("PEN", 150));
            copy.Enhance = 9;

            Assert.Single(original.Subs);
            Assert.Equal(6, original.Enhance);
            Assert.Equal(2, copy.Subs.Count);
            Assert.Equal(42L, copy.Uid);
            Assert.True(copy.Locked);
        }

        private static EquipTables CreateTables()
        {
            return new EquipTables(
                CreateEquipBaseRows(),
                CreateSubStatRows(),
                CreateQualityWeightRows(),
                CreateEnhanceRows(),
                CreateEnhanceTierRows(),
                SoDongMacDinh);
        }

        private static List<EquipBaseRow> CreateEquipBaseRows()
        {
            return new List<EquipBaseRow>
            {
                new EquipBaseRow { Bac = 1, LevelThamChieu = 5, O = "VK", TenO = "Vũ khí", ChiSo = "atk", GiaTriPhamTrang = 40 },
                new EquipBaseRow { Bac = 1, LevelThamChieu = 5, O = "AO", TenO = "Áo", ChiSo = "hp", GiaTriPhamTrang = 201 },
                new EquipBaseRow { Bac = 1, LevelThamChieu = 5, O = "AO", TenO = "Áo", ChiSo = "df", GiaTriPhamTrang = 17 },
                new EquipBaseRow { Bac = 3, LevelThamChieu = 23, O = "VK", TenO = "Vũ khí", ChiSo = "atk", GiaTriPhamTrang = 221 }
            };
        }

        private static List<SubStatRow> CreateSubStatRows()
        {
            return new List<SubStatRow>
            {
                new SubStatRow { Id = "ATK_PCT", Ten = "Công %", ORa = new[] { "VK", "HU", "NH", "DC" }, MaxBac1 = 300, MaxBac7 = 800, DonVi = "PCT_BP" },
                new SubStatRow { Id = "CRIT", Ten = "Bạo kích", ORa = new[] { "VK", "DC", "NH", "HU" }, MaxBac1 = 150, MaxBac7 = 400, DonVi = "PCT_BP" },
                new SubStatRow { Id = "CRIT_DMG", Ten = "Bạo thương", ORa = new[] { "VK", "DC" }, MaxBac1 = 500, MaxBac7 = 1500, DonVi = "PCT_BP" },
                new SubStatRow { Id = "PEN", Ten = "Xuyên thủ", ORa = new[] { "VK", "NH" }, MaxBac1 = 150, MaxBac7 = 500, DonVi = "PCT_BP" },
                new SubStatRow { Id = "LIFESTEAL", Ten = "Hút huyết", ORa = new[] { "VK" }, MaxBac1 = 50, MaxBac7 = 150, DonVi = "PCT_BP" },
                new SubStatRow { Id = "ELEM_ATK", Ten = "Ngũ hành công", ORa = new[] { "VK", "NH", "DC", "NB" }, MaxBac1 = 15, MaxBac7 = 120, DonVi = "DIEM" },
                new SubStatRow { Id = "ELEM_RES", Ten = "Kháng một hệ", ORa = new[] { "NB", "DA", "AO" }, MaxBac1 = 20, MaxBac7 = 160, DonVi = "DIEM" },
                new SubStatRow { Id = "HP_PCT", Ten = "HP %", ORa = new[] { "MU", "AO", "QU", "DA" }, MaxBac1 = 300, MaxBac7 = 800, DonVi = "PCT_BP" }
            };
        }

        private static List<QualityWeightRow> CreateQualityWeightRows()
        {
            return new List<QualityWeightRow>
            {
                new QualityWeightRow { DoTinh = 90, TrongSo = 1600, Nhan = "" },
                new QualityWeightRow { DoTinh = 95, TrongSo = 900, Nhan = "" },
                new QualityWeightRow { DoTinh = 100, TrongSo = 200, Nhan = "HOAN_MY" }
            };
        }

        private static List<EnhanceRow> CreateEnhanceRows()
        {
            return new List<EnhanceRow>
            {
                new EnhanceRow { Muc = 1, TiLeBp = 10000, DaCap = 1, PhiXBacCong1 = 50, ThatBai = "", TongTangChiSoPct = 4 },
                new EnhanceRow { Muc = 6, TiLeBp = 7000, DaCap = 4, PhiXBacCong1 = 800, ThatBai = "GIU", TongTangChiSoPct = 25 },
                new EnhanceRow { Muc = 8, TiLeBp = 5000, DaCap = 5, PhiXBacCong1 = 1500, ThatBai = "GIU", TongTangChiSoPct = 36 },
                new EnhanceRow { Muc = 9, TiLeBp = 4000, DaCap = 6, PhiXBacCong1 = 2000, ThatBai = "TUT_1", TongTangChiSoPct = 43 },
                new EnhanceRow { Muc = 13, TiLeBp = 1500, DaCap = 10, CucPhamLinhThach = 1, PhiXBacCong1 = 8000, ThatBai = "VE_12", TongTangChiSoPct = 76 }
            };
        }

        private static List<EnhanceTierRow> CreateEnhanceTierRows()
        {
            return new List<EnhanceTierRow>
            {
                new EnhanceTierRow { Bac = 0, HeSoPhiX10 = 10 },
                new EnhanceTierRow { Bac = 1, HeSoPhiX10 = 10 },
                new EnhanceTierRow { Bac = 3, HeSoPhiX10 = 14 }
            };
        }

        /// <summary>Nguồn ngẫu nhiên cố định dùng kiểm thử ranh giới tỉ lệ cường hóa và rơi đồ.</summary>
        private sealed class StubRandom : IRandom
        {
            private readonly int _value;

            public StubRandom(int value)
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
