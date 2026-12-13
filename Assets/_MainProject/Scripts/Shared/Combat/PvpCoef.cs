using System;

namespace Game.Shared.Combat
{
    /// <summary>Nội suy hệ số sát thương PvP theo level từ các mốc của pvp_he_so.csv.</summary>
    public static class PvpCoef
    {
        /// <summary>
        /// Nội suy tuyến tính giữa hai mốc gần nhất; level ngoài khoảng lấy mốc gần nhất.
        /// Nếu danh sách mốc rỗng thì trả 10000 (100%).
        /// </summary>
        public static int Interpolate(int level, (int level, int bp)[] marks)
        {
            if (marks == null || marks.Length == 0)
            {
                return StatBlock.BaseBp;
            }

            if (marks.Length == 1)
            {
                return marks[0].bp;
            }

            (int level, int bp)[] sorted = EnsureSorted(marks);

            if (level <= sorted[0].level)
            {
                return sorted[0].bp;
            }

            int lastIndex = sorted.Length - 1;
            if (level >= sorted[lastIndex].level)
            {
                return sorted[lastIndex].bp;
            }

            for (int i = 0; i < lastIndex; i++)
            {
                (int level, int bp) lo = sorted[i];
                (int level, int bp) hi = sorted[i + 1];

                if (level == lo.level)
                {
                    return lo.bp;
                }

                if (level == hi.level)
                {
                    return hi.bp;
                }

                if (level > lo.level && level < hi.level)
                {
                    double interpolated = lo.bp
                        + (double)(hi.bp - lo.bp) * (level - lo.level) / (hi.level - lo.level);
                    return (int)Math.Floor(interpolated);
                }
            }

            return sorted[lastIndex].bp;
        }

        private static (int level, int bp)[] EnsureSorted((int level, int bp)[] marks)
        {
            bool isSorted = true;
            for (int i = 1; i < marks.Length; i++)
            {
                if (marks[i].level < marks[i - 1].level)
                {
                    isSorted = false;
                    break;
                }
            }

            if (isSorted)
            {
                return marks;
            }

            (int level, int bp)[] copy = new (int level, int bp)[marks.Length];
            Array.Copy(marks, copy, marks.Length);
            Array.Sort(copy, CompareByLevel);
            return copy;
        }

        private static int CompareByLevel((int level, int bp) a, (int level, int bp) b)
        {
            return a.level.CompareTo(b.level);
        }
    }
}
