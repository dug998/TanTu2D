using System;
using System.Collections.Generic;
using Game.Shared.Combat;
using Game.Shared.Random;

namespace Game.Shared.Item
{
    /// <summary>Bộ sinh trang bị ngẫu nhiên theo bậc, phẩm, ô, độ tinh và dòng phụ (file 04 §2).</summary>
    public static class EquipGenerator
    {
        private const int SubStatMinRollBp = 4000;
        private const int SubStatMaxRollBp = 10000;
        private const int FullBp = 10000;
        private const int DefaultQuality = 90;
        private const int TienPham = 4;
        private const string ElemResId = "ELEM_RES";

        /// <summary>
        /// Sinh một món trang bị mới với bậc và phẩm cho trước.
        /// Nếu <paramref name="fixedSlot"/> hợp lệ thì dùng ô đó, ngược lại rút đều trong 10 ô.
        /// </summary>
        public static ItemInstance Generate(EquipTables t, IRandom rng, int bac, int pham, string fixedSlot = null)
        {
            if (t == null)
            {
                throw new ArgumentNullException(nameof(t));
            }

            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            string eqSlot = EquipSlots.IsValid(fixedSlot)
                ? fixedSlot
                : EquipSlots.All[rng.NextInt(0, EquipSlots.All.Length)];

            int quality = RollQuality(t, rng);
            List<SubStat> subs = RollSubStats(t, rng, eqSlot, bac, pham);

            return new ItemInstance
            {
                Uid = 0L,
                ItemId = EquipCode.Make(bac, pham),
                Qty = 1,
                Loc = ItemLocation.Tui,
                Slot = 0,
                Locked = false,
                EqSlot = eqSlot,
                Bac = bac,
                Pham = pham,
                Quality = quality,
                Enhance = 0,
                EnhanceAccumBp = 0,
                Subs = subs
            };
        }

        /// <summary>
        /// Giá trị tối đa của một dòng phụ tại bậc <paramref name="bac"/>:
        /// bậc &le; 1 lấy MaxBac1, bậc &ge; 7 lấy MaxBac7, bậc 2..6 nội suy tuyến tính chia nguyên bằng long.
        /// </summary>
        public static int MaxAtBac(SubStatRow row, int bac)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (bac <= 1)
            {
                return row.MaxBac1;
            }

            if (bac >= 7)
            {
                return row.MaxBac7;
            }

            long delta = (long)row.MaxBac7 - row.MaxBac1;
            return (int)(row.MaxBac1 + delta * (bac - 1) / 6L);
        }

        private static int RollQuality(EquipTables t, IRandom rng)
        {
            IReadOnlyList<QualityWeightRow> weights = t.QualityWeights;
            int totalWeight = 0;
            for (int i = 0; i < weights.Count; i++)
            {
                QualityWeightRow row = weights[i];
                if (row != null && row.TrongSo > 0)
                {
                    totalWeight += row.TrongSo;
                }
            }

            if (totalWeight <= 0)
            {
                return DefaultQuality;
            }

            int roll = rng.NextInt(0, totalWeight);
            int acc = 0;
            for (int i = 0; i < weights.Count; i++)
            {
                QualityWeightRow row = weights[i];
                if (row == null || row.TrongSo <= 0)
                {
                    continue;
                }

                acc += row.TrongSo;
                if (roll < acc)
                {
                    return row.DoTinh;
                }
            }

            return DefaultQuality;
        }

        private static List<SubStat> RollSubStats(EquipTables t, IRandom rng, string eqSlot, int bac, int pham)
        {
            int targetCount = ItemQuality.SubStatCount(t.SoDongTheoPham, pham);
            var result = new List<SubStat>(targetCount + (pham == TienPham ? 1 : 0));

            if (targetCount > 0)
            {
                IReadOnlyList<SubStatRow> pool = t.SubStatsFor(eqSlot);
                var candidates = new List<SubStatRow>(pool.Count);
                for (int i = 0; i < pool.Count; i++)
                {
                    SubStatRow row = pool[i];
                    if (row != null && !string.IsNullOrEmpty(row.Id))
                    {
                        candidates.Add(row);
                    }
                }

                for (int k = 0; k < targetCount && candidates.Count > 0; k++)
                {
                    int idx = rng.NextInt(0, candidates.Count);
                    SubStatRow picked = candidates[idx];
                    RemoveCandidatesById(candidates, picked.Id);

                    int maxVal = MaxAtBac(picked, bac);
                    int rollBp = rng.NextInt(SubStatMinRollBp, SubStatMaxRollBp + 1);
                    long rawValue = (long)maxVal * rollBp / FullBp;
                    int finalValue = rawValue < 1L ? 1 : (int)rawValue;

                    byte elem = 0;
                    if (string.Equals(picked.Id, ElemResId, StringComparison.Ordinal))
                    {
                        elem = (byte)rng.NextInt(1, ElementRules.ElementCount + 1);
                    }

                    result.Add(new SubStat(picked.Id, finalValue, elem));
                }
            }

            if (pham == TienPham)
            {
                string specialId = SpecialLines.All[rng.NextInt(0, SpecialLines.All.Length)];
                result.Add(new SubStat(specialId, 0, 0));
            }

            return result;
        }

        private static void RemoveCandidatesById(List<SubStatRow> candidates, string id)
        {
            for (int i = candidates.Count - 1; i >= 0; i--)
            {
                if (string.Equals(candidates[i].Id, id, StringComparison.Ordinal))
                {
                    candidates.RemoveAt(i);
                }
            }
        }
    }
}
