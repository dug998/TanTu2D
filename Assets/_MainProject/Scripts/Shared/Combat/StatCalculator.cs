using System;

namespace Game.Shared.Combat
{
    /// <summary>Tính chỉ số gốc theo level (mục 1.3), chỉ số cuối (mục 1.4) và Lực chiến (mục 6).</summary>
    public static class StatCalculator
    {
        /// <summary>
        /// Tính chỉ số gốc theo công thức mục 1.3 (làm tròn xuống), khớp bảng base_stats.csv.
        /// </summary>
        public static StatBlock CalculateBaseStats(int level)
        {
            long l = Math.Max(0, level);
            long l2 = l * l;

            return new StatBlock
            {
                Hp = 200L + 60L * l + 3L * l2,
                Mp = 100L + 20L * l + l2,
                Atk = 20L + 6L * l + (3L * l2) / 10L,
                Def = 10L + 3L * l + (15L * l2) / 100L,
                Hit = 100L + 5L * l,
                Eva = 50L + 3L * l
            };
        }

        /// <summary>
        /// Tính chỉ số cuối theo mục 1.4: mỗi chỉ số số (Hp, Mp, Atk, Def, Hit, Eva, ElemAtk)
        /// nhân (1 + percentBp / 10000) và làm tròn xuống; các chỉ số bp và ElemRes giữ nguyên.
        /// </summary>
        public static StatBlock Final(StatBlock flatSum, int percentBp)
        {
            if (flatSum == null)
            {
                throw new ArgumentNullException(nameof(flatSum));
            }

            StatBlock result = flatSum.Clone();
            decimal factor = Math.Max(0m, (StatBlock.BaseBp + (decimal)percentBp) / StatBlock.BaseBp);

            result.Hp = ScaleStat(flatSum.Hp, factor);
            result.Mp = ScaleStat(flatSum.Mp, factor);
            result.Atk = ScaleStat(flatSum.Atk, factor);
            result.Def = ScaleStat(flatSum.Def, factor);
            result.Hit = ScaleStat(flatSum.Hit, factor);
            result.Eva = ScaleStat(flatSum.Eva, factor);
            result.ElemAtk = ScaleStat(flatSum.ElemAtk, factor);

            return result;
        }

        /// <summary>Tính Lực chiến theo mục 6 (quy đổi bp về thập phân, làm tròn xuống).</summary>
        public static long CombatPower(StatBlock s)
        {
            if (s == null)
            {
                throw new ArgumentNullException(nameof(s));
            }

            long elemResSum = 0;
            if (s.ElemRes != null)
            {
                for (int i = 0; i < s.ElemRes.Length; i++)
                {
                    elemResSum += s.ElemRes[i];
                }
            }

            int effectivePenBp = Math.Min(s.PenBp, StatBlock.MaxPenBp);
            int effectiveDmgDownBp = Math.Min(s.DmgDownBp, StatBlock.MaxDmgDownBp);

            decimal bpDecimalSum =
                (s.CritBp + s.CritDmgBp * 0.5m + s.CritResBp + effectivePenBp + s.DmgUpBp + effectiveDmgDownBp)
                / StatBlock.BaseBp;

            decimal power =
                s.Atk * 2m
                + s.Def * 1.5m
                + s.Hp * 0.2m
                + s.Mp * 0.1m
                + s.Hit
                + s.Eva
                + bpDecimalSum * 1000m
                + s.ElemAtk * 2m
                + elemResSum * 0.5m;

            return (long)Math.Floor(power);
        }

        private static long ScaleStat(long flatValue, decimal factor)
        {
            return (long)Math.Floor(flatValue * factor);
        }
    }
}
