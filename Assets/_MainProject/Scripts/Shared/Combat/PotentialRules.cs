using System;

namespace Game.Shared.Combat
{
    /// <summary>Quy tắc tính tổng điểm, kiểm tra chặn 60% và cộng chỉ số từ tiềm năng (mục 1.1).</summary>
    public static class PotentialRules
    {
        private const int BasePoints = 20;
        private const int PointsPerLevel = 5;
        private const int PointsPerBreakthrough = 10;
        private const int MaxSingleStatPercent = 60;

        /// <summary>Tổng điểm tiềm năng nhân vật có ở level và số lần đột phá đại cảnh giới cho trước.</summary>
        public static int TotalPoints(int level, int realmBreakthroughs)
        {
            int safeLevel = Math.Max(0, level);
            int safeBreakthroughs = Math.Max(0, realmBreakthroughs);
            return BasePoints + PointsPerLevel * safeLevel + PointsPerBreakthrough * safeBreakthroughs;
        }

        /// <summary>
        /// Kiểm tra có thể cộng thêm điểm vào tiềm năng hiện tại không:
        /// điểm cộng không âm, không vượt tổng điểm đã có và mỗi tiềm năng không vượt 60% tổng (làm tròn xuống).
        /// </summary>
        public static bool CanAdd(Potential p, int total, int luc, int than, int thanPhap, int canCot)
        {
            if (p == null || total < 0)
            {
                return false;
            }

            if (p.Luc < 0 || p.Than < 0 || p.ThanPhap < 0 || p.CanCot < 0)
            {
                return false;
            }

            if (luc < 0 || than < 0 || thanPhap < 0 || canCot < 0)
            {
                return false;
            }

            long newLuc = (long)p.Luc + luc;
            long newThan = (long)p.Than + than;
            long newThanPhap = (long)p.ThanPhap + thanPhap;
            long newCanCot = (long)p.CanCot + canCot;
            long newTotal = newLuc + newThan + newThanPhap + newCanCot;
            if (newTotal > total)
            {
                return false;
            }

            long maxPerStat = (long)total * MaxSingleStatPercent / 100L;
            return newLuc <= maxPerStat
                && newThan <= maxPerStat
                && newThanPhap <= maxPerStat
                && newCanCot <= maxPerStat;
        }

        /// <summary>Cộng chỉ số từ tiềm năng vào StatBlock theo hệ cận chiến hoặc tầm xa (mục 1.1).</summary>
        public static void Apply(StatBlock s, Potential p, bool melee)
        {
            if (s == null)
            {
                throw new ArgumentNullException(nameof(s));
            }

            if (p == null)
            {
                throw new ArgumentNullException(nameof(p));
            }

            // Lực Đạo: +3 Công (cận chiến) / +1 Công (tầm xa).
            // Ngộ Tính: +3 Công (tầm xa) / +1 Công (cận chiến), +15 Linh lực.
            if (melee)
            {
                s.Atk += (long)p.Luc * 3 + p.Than;
            }
            else
            {
                s.Atk += p.Luc + (long)p.Than * 3;
            }

            s.Mp += (long)p.Than * 15;

            // Thân Pháp: +3 Chính xác, +2 Né tránh, +0,02% (+2 bp) Bạo kích mỗi điểm.
            s.Hit += (long)p.ThanPhap * 3;
            s.Eva += (long)p.ThanPhap * 2;
            s.CritBp += p.ThanPhap * 2;

            // Căn Cốt: +25 HP, +1,5 Thủ (làm tròn xuống khi tính tổng).
            s.Hp += (long)p.CanCot * 25;
            s.Def += (long)Math.Floor(p.CanCot * 1.5);
        }
    }
}
