using System;
using System.Collections.Generic;
using Game.Shared.Random;

namespace Game.Shared.Item
{
    /// <summary>Bộ quay rơi vật phẩm và linh thạch từ bảng drop_pool (file 06 §6, file 25 §2.1).</summary>
    public static class DropRoller
    {
        private const int FullBp = 10000;
        private const int MaxDropBonusBp = 5000;
        private const int LinhThachMinPct = 70;
        private const int LinhThachMaxPct = 130;
        private const int FreeLinhThachPct = 40;

        /// <summary>
        /// Quay độc lập từng dòng trong bảng rơi <paramref name="rows"/> và thêm kết quả vào <paramref name="output"/>.
        /// Bỏ qua các dòng có <see cref="DropRow.DieuKien"/> khác rỗng; thưởng rơi đồ kẹp tối đa +5000 bp (&times;1,5).
        /// </summary>
        public static void Roll(IRandom rng, IList<DropRow> rows, int dropBonusBp, List<KeyValuePair<string, int>> output)
        {
            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            if (rows == null || rows.Count == 0)
            {
                return;
            }

            int clampedBonus = dropBonusBp < 0 ? 0 : (dropBonusBp > MaxDropBonusBp ? MaxDropBonusBp : dropBonusBp);
            long bonusMultiplier = FullBp + clampedBonus;

            for (int i = 0; i < rows.Count; i++)
            {
                DropRow row = rows[i];
                if (row == null || string.IsNullOrEmpty(row.ItemId) || !string.IsNullOrWhiteSpace(row.DieuKien))
                {
                    continue;
                }

                long effectiveRateBp = row.TiLeBp > 0
                    ? (long)row.TiLeBp * bonusMultiplier / FullBp
                    : 0L;

                if (rng.NextInt(0, FullBp) >= effectiveRateBp)
                {
                    continue;
                }

                int minQty = row.SlMin <= 0 ? 1 : row.SlMin;
                int maxQty = row.SlMax < minQty ? minQty : row.SlMax;
                int qty = rng.NextInt(minQty, maxQty + 1);
                output.Add(new KeyValuePair<string, int>(row.ItemId, qty));
            }
        }

        /// <summary>Quay lượng linh thạch rơi trong biên &plusmn;30% quanh mức trung bình (file 06 §6.1), tối thiểu 0.</summary>
        public static long RollLinhThach(IRandom rng, long ltTb)
        {
            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            if (ltTb <= 0L)
            {
                return 0L;
            }

            long value = ltTb * rng.NextInt(LinhThachMinPct, LinhThachMaxPct + 1) / 100L;
            return value < 0L ? 0L : value;
        }

        /// <summary>Chia tổng linh thạch thành phần thường (40%) và phần khóa (phần còn lại, 60%) theo file 05 §2.</summary>
        public static void SplitLocked(long total, out long free, out long locked)
        {
            if (total <= 0L)
            {
                free = 0L;
                locked = 0L;
                return;
            }

            free = total * FreeLinhThachPct / 100L;
            locked = total - free;
        }
    }
}
