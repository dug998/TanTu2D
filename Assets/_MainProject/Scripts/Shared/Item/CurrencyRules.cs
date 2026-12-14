namespace Game.Shared.Item
{
    /// <summary>Quy tắc chi tiêu tiền tệ, chặn mức tối đa và tính mốc đổi ngày/tuần theo giờ UTC+7 (file 05 §1, §6).</summary>
    public static class CurrencyRules
    {
        private const long UtcPlus7OffsetMs = 7L * 3600L * 1000L;
        private const long DayMs = 24L * 3600L * 1000L;

        // 1970-01-01 là thứ Năm (cách thứ Hai 3 ngày): cộng 3 để thứ Hai chia hết cho 7.
        private const long EpochMondayOffsetDays = 3L;
        private const long DaysPerWeek = 7L;

        /// <summary>
        /// Chi tiêu linh thạch: trừ phần khóa trước, thiếu mới trừ phần thường;
        /// nếu tổng không đủ hoặc tham số âm thì trả false và không thay đổi số dư.
        /// </summary>
        public static bool TrySpendLinhThach(ref long free, ref long locked, long cost)
        {
            if (cost < 0L || free < 0L || locked < 0L)
            {
                return false;
            }

            if (cost == 0L)
            {
                return true;
            }

            if (locked >= cost)
            {
                locked -= cost;
                return true;
            }

            long remain = cost - locked;
            if (free < remain)
            {
                return false;
            }

            locked = 0L;
            free -= remain;
            return true;
        }

        /// <summary>Cộng tiền tệ có chặn dưới 0 và chặn trên <paramref name="max"/> (max &le; 0 là không giới hạn).</summary>
        public static long AddCapped(long current, long amount, long max)
        {
            long sum;
            if (amount > 0L && current > long.MaxValue - amount)
            {
                sum = long.MaxValue;
            }
            else if (amount < 0L && current < long.MinValue - amount)
            {
                sum = 0L;
            }
            else
            {
                sum = current + amount;
            }

            if (sum < 0L)
            {
                sum = 0L;
            }

            if (max > 0L && sum > max)
            {
                sum = max;
            }

            return sum;
        }

        /// <summary>Khóa ngày theo mốc 0:00 UTC+7 (đổi ngày lúc 17:00 UTC).</summary>
        public static long DayKey(long unixMs)
        {
            return FloorDivide(unixMs + UtcPlus7OffsetMs, DayMs);
        }

        /// <summary>Khóa tuần bắt đầu từ thứ Hai 0:00 UTC+7 (đổi tuần lúc Chủ nhật 17:00 UTC).</summary>
        public static long WeekKey(long unixMs)
        {
            return FloorDivide(DayKey(unixMs) + EpochMondayOffsetDays, DaysPerWeek);
        }

        private static long FloorDivide(long dividend, long divisor)
        {
            long quotient = dividend / divisor;
            long remainder = dividend % divisor;
            if (remainder != 0L && dividend < 0L)
            {
                quotient--;
            }

            return quotient;
        }
    }
}
