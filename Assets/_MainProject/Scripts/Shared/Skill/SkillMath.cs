using System;

namespace Game.Shared.Skill
{
    /// <summary>Các công thức số học cơ bản cho kỹ năng (file 03 §2.3–2.4).</summary>
    public static class SkillMath
    {
        private const int MinSkillLevel = 1;
        private const int MaxSkillLevel = 10;
        private const int FullBp = 10000;

        /// <summary>Nội suy tuyến tính giá trị từ cấp 1 đến cấp 10 (kẹp cấp trong [1, 10], chia nguyên bằng long).</summary>
        public static int Lerp(int lv1, int lv10, int level)
        {
            if (level < MinSkillLevel)
            {
                level = MinSkillLevel;
            }
            else if (level > MaxSkillLevel)
            {
                level = MaxSkillLevel;
            }

            long delta = (long)lv10 - lv1;
            return (int)(lv1 + delta * (level - MinSkillLevel) / (MaxSkillLevel - MinSkillLevel));
        }

        /// <summary>Thời gian hiệu lực (ms) của effect theo cấp; nếu ThoiGianLv10Ms bằng 0 thì giữ nguyên ThoiGianLv1Ms.</summary>
        public static int DurationMs(SkillEffectRow e, int level)
        {
            if (e == null)
            {
                throw new ArgumentNullException(nameof(e));
            }

            if (e.ThoiGianLv10Ms == 0)
            {
                return e.ThoiGianLv1Ms;
            }

            return Lerp(e.ThoiGianLv1Ms, e.ThoiGianLv10Ms, level);
        }

        /// <summary>Cấp kỹ năng tối đa theo chỉ số đại cảnh giới: min(10, realmIndex + 3), dưới 1 coi như 1 (file 03 §2.3).</summary>
        public static int MaxLevelForRealm(int realmIndex)
        {
            int clampedRealm = realmIndex < 1 ? 1 : realmIndex;
            return Math.Min(MaxSkillLevel, clampedRealm + 3);
        }

        /// <summary>Linh lực tiêu hao từ phần vạn linh lực tối đa; tối thiểu 1 nếu linhLucBp &gt; 0.</summary>
        public static long MpCost(long mpMax, int linhLucBp)
        {
            if (linhLucBp <= 0)
            {
                return 0L;
            }

            long cost = mpMax > 0L ? mpMax * linhLucBp / FullBp : 0L;
            return cost < 1L ? 1L : cost;
        }

        /// <summary>Đổi khoảng cách lưu dạng ×100 trong CSV sang đơn vị ô.</summary>
        public static float Tiles(int x100)
        {
            return x100 / 100f;
        }
    }
}
