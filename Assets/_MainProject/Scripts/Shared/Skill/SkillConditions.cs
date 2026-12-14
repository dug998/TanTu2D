using System;
using System.Collections.Generic;

namespace Game.Shared.Skill
{
    /// <summary>Kiểm tra điều kiện kích hoạt effect và tính thưởng sát thương theo buff mục tiêu.</summary>
    public static class SkillConditions
    {
        /// <summary>Kiểm tra điều kiện của một <see cref="SkillEffectRow"/> trên mục tiêu.</summary>
        public static bool Check(SkillEffectRow e, BuffSet targetBuffs, bool firstHit)
        {
            if (e == null)
            {
                throw new ArgumentNullException(nameof(e));
            }

            if (string.IsNullOrWhiteSpace(e.DieuKien))
            {
                return true;
            }

            if (string.Equals(e.DieuKien, "TARGET_HAS_BUFF", StringComparison.OrdinalIgnoreCase))
            {
                return HasAnyBuff(targetBuffs, e.DieuKienThamSo);
            }

            if (string.Equals(e.DieuKien, "FIRST_HIT", StringComparison.OrdinalIgnoreCase))
            {
                return firstHit;
            }

            return true;
        }

        /// <summary>
        /// Cộng dồn phần vạn sát thương thưởng (bp) từ các công pháp bị động loại BONUS_VS_BUFF
        /// khi mục tiêu đang mang buff khớp <see cref="SkillEffectRow.BuffId"/> hoặc một trong các buff trong <see cref="SkillEffectRow.DieuKienThamSo"/>.
        /// </summary>
        public static int BonusVsBuffBp(
            IReadOnlyList<SkillEffectRow> passives,
            IReadOnlyList<int> levels,
            BuffSet targetBuffs)
        {
            if (passives == null || levels == null || targetBuffs == null)
            {
                return 0;
            }

            int count = Math.Min(passives.Count, levels.Count);
            int total = 0;
            for (int i = 0; i < count; i++)
            {
                SkillEffectRow ef = passives[i];
                if (ef == null || !string.Equals(ef.Loai, "BONUS_VS_BUFF", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                bool matched = (!string.IsNullOrEmpty(ef.BuffId) && targetBuffs.Has(ef.BuffId))
                    || HasAnyBuff(targetBuffs, ef.DieuKienThamSo);
                if (matched)
                {
                    total += SkillMath.Lerp(ef.GiaTriLv1, ef.GiaTriLv10, levels[i]);
                }
            }

            return total;
        }

        private static bool HasAnyBuff(BuffSet targetBuffs, string semicolonList)
        {
            if (targetBuffs == null || string.IsNullOrWhiteSpace(semicolonList))
            {
                return false;
            }

            int start = 0;
            int length = semicolonList.Length;
            while (start < length)
            {
                int sep = semicolonList.IndexOf(';', start);
                if (sep < 0)
                {
                    sep = length;
                }

                int itemStart = start;
                int itemEnd = sep;
                while (itemStart < itemEnd && char.IsWhiteSpace(semicolonList[itemStart]))
                {
                    itemStart++;
                }

                while (itemEnd > itemStart && char.IsWhiteSpace(semicolonList[itemEnd - 1]))
                {
                    itemEnd--;
                }

                if (itemEnd > itemStart)
                {
                    string buffId = itemStart == 0 && itemEnd == length
                        ? semicolonList
                        : semicolonList.Substring(itemStart, itemEnd - itemStart);
                    if (targetBuffs.Has(buffId))
                    {
                        return true;
                    }
                }

                start = sep + 1;
            }

            return false;
        }
    }
}
