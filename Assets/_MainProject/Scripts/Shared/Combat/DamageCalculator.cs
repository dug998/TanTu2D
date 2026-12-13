using System;
using Game.Shared.Random;

namespace Game.Shared.Combat
{
    /// <summary>
    /// Công thức chiến đấu duy nhất chạy đúng 8 bước mục 2 và các tác động mục 2b (DoT, hồi máu).
    /// Mọi phép tính trung gian dùng số thực double, chỉ làm tròn xuống ở kết quả cuối.
    /// </summary>
    public static class DamageCalculator
    {
        private const double BaseBpDouble = 10000.0;
        private const double MinHitChance = 0.60;
        private const double MaxHitChance = 1.00;
        private const double BaseHitChance = 0.90;
        private const double MinElemBonus = 0.80;
        private const double MaxElemBonus = 1.50;
        private const double MinRealmFactor = 0.40;
        private const double MaxRealmFactor = 1.30;
        private const double PvpDamageFactor = 0.50;
        private const double VarianceMin = 0.95;
        private const double VarianceSpan = 0.10;
        private const double HealCritFactor = 1.50;
        private const double PvpHealFactor = 0.50;
        private const double PvpLifestealFactor = 0.60;

        /// <summary>
        /// Tính sát thương một đòn đánh trực tiếp theo đúng bước 1–7 mục 2.
        /// Thứ tự rút số ngẫu nhiên cố định:
        /// (1) trúng (chỉ rút khi !AlwaysHit; nếu trượt thì dừng ngay, không rút tiếp),
        /// (2) bạo kích,
        /// (3) dao động sát thương [0,95; 1,05).
        /// </summary>
        public static DamageResult Compute(DamageInput i, IRandom rng)
        {
            ValidateInput(i);
            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            int elementBp = ElementRules.RelationBp(i.AttackerElement, i.DefenderElement, i.Pvp);

            // Bước 1 – Trúng hay trượt.
            if (!i.AlwaysHit)
            {
                double hitChance = CalculateHitChance(i.Attacker.Hit, i.Defender.Eva, i.AttackerLevel);
                // Rút ngẫu nhiên (1): kiểm tra trúng.
                double hitRoll = rng.NextFloat();
                if (hitRoll >= hitChance)
                {
                    return new DamageResult(false, false, 0L, elementBp, 0L);
                }
            }

            // Bước 2 – Sát thương thô.
            double raw = i.Attacker.Atk * (i.SkillCoefBp / BaseBpDouble) + i.SkillFlat;

            // Bước 3 – Giảm theo Thủ.
            double defReduction = CalculateDefReduction(i.Defender.Def, i.Attacker.PenBp, i.AttackerLevel);
            double afterDef = raw * (1.0 - defReduction);

            // Bước 4 – Ngũ hành tương khắc và thưởng ngũ hành.
            double elementFactor = elementBp / BaseBpDouble;
            double elemBonus = CalculateElementBonus(i.Attacker, i.Defender, i.AttackerElement);

            // Bước 5 – Áp chế cảnh giới.
            double realmFactor = CalculateRealmSuppression(i.AttackerRealm, i.DefenderRealm);

            // Bước 6 – Bạo kích.
            int critChanceBp = Math.Clamp(i.Attacker.CritBp - i.Defender.CritResBp, 0, StatBlock.MaxCritChanceBp);
            // Rút ngẫu nhiên (2): kiểm tra bạo kích.
            double critRoll = rng.NextFloat();
            bool isCrit = critRoll < (critChanceBp / BaseBpDouble);
            double critFactor = isCrit ? (1.0 + i.Attacker.CritDmgBp / BaseBpDouble) : 1.0;

            // Bước 7 – Tổng hợp và hút huyết.
            double dmgUpFactor = Math.Max(0.0, 1.0 + i.Attacker.DmgUpBp / BaseBpDouble);
            int effectiveDmgDownBp = Math.Min(i.Defender.DmgDownBp, StatBlock.MaxDmgDownBp);
            double dmgDownFactor = 1.0 - effectiveDmgDownBp / BaseBpDouble;
            double pvpFactor = i.Pvp ? (PvpDamageFactor * (i.PvpSectBp / BaseBpDouble)) : 1.0;

            // Rút ngẫu nhiên (3): dao động [0,95; 1,05).
            double varianceRoll = rng.NextFloat();
            double variance = VarianceMin + varianceRoll * VarianceSpan;

            double finalRaw = afterDef
                * elementFactor
                * elemBonus
                * realmFactor
                * critFactor
                * dmgUpFactor
                * dmgDownFactor
                * pvpFactor
                * variance;

            long amount = Math.Max(1L, (long)Math.Floor(finalRaw));

            int effectiveLifestealBp = Math.Clamp(i.Attacker.LifestealBp, 0, StatBlock.MaxLifestealBp);
            long lifesteal = (amount * effectiveLifestealBp) / StatBlock.BaseBp;
            if (i.Pvp)
            {
                lifesteal = (long)Math.Floor(lifesteal * PvpLifestealFactor);
            }

            return new DamageResult(true, isCrit, amount, elementBp, lifesteal);
        }

        /// <summary>
        /// Tính sát thương mỗi nhịp cho hiệu ứng theo thời gian (thiêu, độc, chảy máu – mục 2b):
        /// đi qua bước 3 (Thủ), bước 4 (ngũ hành), bước 5 (áp chế); không bạo kích, không ngẫu nhiên.
        /// </summary>
        public static long DotPerTick(DamageInput i)
        {
            ValidateInput(i);

            double raw = i.Attacker.Atk * (i.SkillCoefBp / BaseBpDouble) + i.SkillFlat;
            double defReduction = CalculateDefReduction(i.Defender.Def, i.Attacker.PenBp, i.AttackerLevel);
            double afterDef = raw * (1.0 - defReduction);

            int elementBp = ElementRules.RelationBp(i.AttackerElement, i.DefenderElement, i.Pvp);
            double elementFactor = elementBp / BaseBpDouble;
            double elemBonus = CalculateElementBonus(i.Attacker, i.Defender, i.AttackerElement);
            double realmFactor = CalculateRealmSuppression(i.AttackerRealm, i.DefenderRealm);
            double pvpFactor = i.Pvp ? (PvpDamageFactor * (i.PvpSectBp / BaseBpDouble)) : 1.0;

            double total = afterDef * elementFactor * elemBonus * realmFactor * pvpFactor;
            return Math.Max(1L, (long)Math.Floor(total));
        }

        /// <summary>
        /// Tính lượng hồi máu (mục 2b): có thể bạo kích với tỉ lệ 1/2 Crit người hồi (×1,5),
        /// trong PvP nhân 0,5 (TU_QUYET 13/12, soát #12). Kẹp HP tối đa là việc của người gọi.
        /// </summary>
        public static long Heal(
            long atk,
            int coefBp,
            int healUpBp,
            int healDownBp,
            bool pvp,
            IRandom rng,
            int healerCritBp)
        {
            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            double heal = atk
                * (coefBp / BaseBpDouble)
                * Math.Max(0.0, 1.0 + healUpBp / BaseBpDouble)
                * Math.Max(0.0, 1.0 - healDownBp / BaseBpDouble);

            double critChance = Math.Clamp(
                (healerCritBp * 0.5) / BaseBpDouble,
                0.0,
                StatBlock.MaxCritChanceBp / BaseBpDouble);

            if (rng.NextFloat() < critChance)
            {
                heal *= HealCritFactor;
            }

            if (pvp)
            {
                heal *= PvpHealFactor;
            }

            return Math.Max(0L, (long)Math.Floor(heal));
        }

        private static void ValidateInput(DamageInput i)
        {
            if (i == null)
            {
                throw new ArgumentNullException(nameof(i));
            }

            if (i.Attacker == null)
            {
                throw new ArgumentNullException(nameof(i.Attacker));
            }

            if (i.Defender == null)
            {
                throw new ArgumentNullException(nameof(i.Defender));
            }
        }

        private static double CalculateHitChance(long hit, long eva, int attackerLevel)
        {
            double denominator = 10.0 * (attackerLevel + 10);
            double chance = BaseHitChance + (double)(hit - eva) / denominator;
            return Math.Clamp(chance, MinHitChance, MaxHitChance);
        }

        private static double CalculateDefReduction(long def, int penBp, int attackerLevel)
        {
            int effectivePenBp = Math.Clamp(penBp, 0, StatBlock.MaxPenBp);
            double effectiveDef = Math.Max(0.0, def * (1.0 - effectivePenBp / BaseBpDouble));
            double k = 300.0 + 50.0 * attackerLevel;
            return effectiveDef / (effectiveDef + k);
        }

        private static double CalculateElementBonus(StatBlock attacker, StatBlock defender, Element attackerElement)
        {
            if (attackerElement == Element.None)
            {
                return 1.0;
            }

            long elemRes = defender.GetElemRes(attackerElement);
            double bonus = 1.0 + (double)(attacker.ElemAtk - elemRes) / 1000.0;
            return Math.Clamp(bonus, MinElemBonus, MaxElemBonus);
        }

        private static double CalculateRealmSuppression(int attackerRealm, int defenderRealm)
        {
            int diff = attackerRealm - defenderRealm;
            if (diff < 0)
            {
                return Math.Max(MinRealmFactor, 1.0 + 0.15 * diff);
            }

            if (diff > 0)
            {
                return Math.Min(MaxRealmFactor, 1.0 + 0.10 * diff);
            }

            return 1.0;
        }
    }
}
