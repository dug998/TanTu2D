using System;
using System.Globalization;
using Game.Shared.Random;

namespace Game.Shared.Item
{
    /// <summary>Quy tắc cường hóa trang bị +1..+16: mốc mở khóa, phí, đá, tỉ lệ và kết quả quay (file 04 §3).</summary>
    public static class EnhanceRules
    {
        public const int MaxLevel = 16;
        public const int AccumStepBp = 200;
        public const int AccumMaxBp = 2000;
        public const int GateLevel = 8;

        private const int FullBp = 10000;
        private const int GateRealmIndex = 2;
        private const int GateTang = 5;
        private const int ResetLevel = 12;

        /// <summary>
        /// Kiểm tra nhân vật đã mở khóa cường hóa lên mức <paramref name="targetLevel"/> chưa:
        /// mức &le; 8 luôn mở; trên +8 cần cảnh giới &gt; 2 hoặc cảnh giới == 2 (Trúc Cơ) từ tầng 5 trở lên.
        /// </summary>
        public static bool IsUnlocked(int targetLevel, int realmIndex, int tangTrongCanhGioi)
        {
            if (targetLevel <= GateLevel)
            {
                return true;
            }

            return realmIndex > GateRealmIndex
                || (realmIndex == GateRealmIndex && tangTrongCanhGioi >= GateTang);
        }

        /// <summary>Tính phí linh thạch cho một lần cường hóa theo công thức v9: PhiXBacCong1 &times; FeeCoefX10(bac) / 10.</summary>
        public static long Fee(EquipTables t, EnhanceRow row, int bac)
        {
            if (t == null)
            {
                throw new ArgumentNullException(nameof(t));
            }

            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            return row.PhiXBacCong1 * t.FeeCoefX10(bac) / 10L;
        }

        /// <summary>Trả mã vật phẩm đá cường hóa tương ứng cấp đá yêu cầu (ví dụ STN_CH_01).</summary>
        public static string StoneId(EnhanceRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            return "STN_CH_" + row.DaCap.ToString("00", CultureInfo.InvariantCulture);
        }

        /// <summary>Tỉ lệ cường hóa cuối (bp): kẹp trong [0, 10000] từ TiLeBp + accumBp + bonusBp.</summary>
        public static int FinalRateBp(EnhanceRow row, int accumBp, int bonusBp)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            long sum = (long)row.TiLeBp + accumBp + bonusBp;
            if (sum <= 0L)
            {
                return 0;
            }

            return sum >= FullBp ? FullBp : (int)sum;
        }

        /// <summary>
        /// Quay kết quả một lần cường hóa từ <paramref name="currentLevel"/> lên mức <paramref name="row"/>.
        /// Thành công tăng mức và đưa tích lũy về 0; thất bại áp hình phạt (GIU/TUT_1/VE_12) và cộng +200 bp tích lũy (tối đa 2000),
        /// nếu mức bị thay đổi thì tích lũy về 0.
        /// </summary>
        public static EnhanceOutcome Roll(IRandom rng, EnhanceRow row, int currentLevel, int accumBp, int bonusBp)
        {
            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            int rateBp = FinalRateBp(row, accumBp, bonusBp);
            int roll = rng.NextInt(0, FullBp);
            if (roll < rateBp)
            {
                return new EnhanceOutcome(true, currentLevel + 1, 0, rateBp);
            }

            int newLevel = ResolveFailedLevel(row.ThatBai, currentLevel);
            int newAccumBp;
            if (newLevel != currentLevel)
            {
                newAccumBp = 0;
            }
            else
            {
                int nextAccum = accumBp + AccumStepBp;
                newAccumBp = nextAccum > AccumMaxBp ? AccumMaxBp : nextAccum;
            }

            return new EnhanceOutcome(false, newLevel, newAccumBp, rateBp);
        }

        private static int ResolveFailedLevel(string thatBai, int currentLevel)
        {
            if (string.Equals(thatBai, "TUT_1", StringComparison.OrdinalIgnoreCase))
            {
                return currentLevel > 0 ? currentLevel - 1 : 0;
            }

            if (string.Equals(thatBai, "VE_12", StringComparison.OrdinalIgnoreCase))
            {
                return ResetLevel;
            }

            return currentLevel;
        }
    }
}
