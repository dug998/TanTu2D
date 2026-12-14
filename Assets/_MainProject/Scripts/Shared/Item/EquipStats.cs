using System;
using System.Collections.Generic;
using Game.Shared.Combat;

namespace Game.Shared.Item
{
    /// <summary>Tính chỉ số chính, cộng dồn trang bị đang mặc và áp vào StatBlock (file 04 §2.3–2.4, §3.2).</summary>
    public static class EquipStats
    {
        /// <summary>
        /// Tính một chỉ số chính theo tuần tự bằng long và làm tròn xuống:
        /// goc &times; PhamCoefBp / 10000 &times; quality / 100 &times; (100 + enhancePct) / 100; tối thiểu 1 nếu goc &gt; 0.
        /// </summary>
        public static long MainValue(long goc, int pham, int quality, int enhancePct)
        {
            if (goc <= 0L)
            {
                return 0L;
            }

            int phamBp = ItemQuality.PhamCoefBp(pham);
            long value = goc * phamBp / StatBlock.BaseBp;
            value = value * quality / 100L;
            value = value * (100L + enhancePct) / 100L;
            return value < 1L ? 1L : value;
        }

        /// <summary>
        /// Tính mọi chỉ số chính của một món trang bị sau khi nhân phẩm, độ tinh và cường hóa,
        /// ghi vào <paramref name="output"/> (người gọi tự Clear danh sách nếu tái sử dụng).
        /// </summary>
        public static void MainStats(EquipTables t, ItemInstance item, List<KeyValuePair<string, long>> output)
        {
            if (t == null)
            {
                throw new ArgumentNullException(nameof(t));
            }

            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            if (!item.IsEquip)
            {
                return;
            }

            int enhancePct = 0;
            if (item.Enhance > 0 && t.TryGetEnhance(item.Enhance, out EnhanceRow enhanceRow))
            {
                enhancePct = enhanceRow.TongTangChiSoPct;
            }

            int startIndex = output.Count;
            t.MainBase(item.Bac, item.EqSlot, output);
            for (int i = startIndex; i < output.Count; i++)
            {
                KeyValuePair<string, long> entry = output[i];
                long scaled = MainValue(entry.Value, item.Pham, item.Quality, enhancePct);
                output[i] = new KeyValuePair<string, long>(entry.Key, scaled);
            }
        }

        /// <summary>Cộng dồn mọi chỉ số chính và dòng phụ từ các món đang mặc (<see cref="ItemLocation.Mac"/>).</summary>
        public static EquipBonus Sum(EquipTables t, IEnumerable<ItemInstance> equipped)
        {
            if (t == null)
            {
                throw new ArgumentNullException(nameof(t));
            }

            var bonus = new EquipBonus();
            if (equipped == null)
            {
                return bonus;
            }

            var mainBuffer = new List<KeyValuePair<string, long>>(4);
            foreach (ItemInstance item in equipped)
            {
                if (item == null || item.Loc != ItemLocation.Mac || !item.IsEquip)
                {
                    continue;
                }

                mainBuffer.Clear();
                MainStats(t, item, mainBuffer);
                for (int i = 0; i < mainBuffer.Count; i++)
                {
                    AddMainStat(bonus, mainBuffer[i].Key, mainBuffer[i].Value);
                }

                if (item.Subs != null)
                {
                    for (int i = 0; i < item.Subs.Count; i++)
                    {
                        AddSubStat(bonus, item.Subs[i]);
                    }
                }
            }

            return bonus;
        }

        /// <summary>
        /// Áp <see cref="EquipBonus"/> vào <see cref="StatBlock"/>:
        /// cộng chỉ số flat trước, rồi nhân thêm Công%/HP%/Thủ% (chia nguyên 10000), sau đó cộng các chỉ số bp và ngũ hành.
        /// </summary>
        public static void ApplyTo(EquipBonus b, StatBlock s)
        {
            if (b == null)
            {
                throw new ArgumentNullException(nameof(b));
            }

            if (s == null)
            {
                throw new ArgumentNullException(nameof(s));
            }

            s.Atk += b.Atk;
            s.Hp += b.Hp;
            s.Def += b.Def;
            s.Mp += b.Mp;
            s.Hit += b.Hit;
            s.Eva += b.Eva;
            s.ElemAtk += b.ElemAtk;

            if (b.ElemRes != null)
            {
                if (s.ElemRes == null)
                {
                    s.ElemRes = new long[ElementRules.ElementCount];
                }

                int len = Math.Min(s.ElemRes.Length, b.ElemRes.Length);
                for (int i = 0; i < len; i++)
                {
                    s.ElemRes[i] += b.ElemRes[i];
                }
            }

            if (b.AtkPct != 0)
            {
                s.Atk += s.Atk * b.AtkPct / StatBlock.BaseBp;
            }

            if (b.HpPct != 0)
            {
                s.Hp += s.Hp * b.HpPct / StatBlock.BaseBp;
            }

            if (b.DefPct != 0)
            {
                s.Def += s.Def * b.DefPct / StatBlock.BaseBp;
            }

            s.CritBp += b.Crit;
            s.CritDmgBp += b.CritDmg;
            s.CritResBp += b.CritRes;
            s.PenBp += b.Pen;
            s.LifestealBp += b.Lifesteal;
            s.DmgUpBp += b.DmgUp;
            s.DmgDownBp += b.DmgDown;
        }

        private static void AddMainStat(EquipBonus bonus, string chiSo, long value)
        {
            if (string.IsNullOrEmpty(chiSo))
            {
                return;
            }

            switch (chiSo.ToLowerInvariant())
            {
                case "atk":
                    bonus.Atk += value;
                    break;
                case "hp":
                    bonus.Hp += value;
                    break;
                case "df":
                    bonus.Def += value;
                    break;
                case "mp":
                    bonus.Mp += value;
                    break;
                case "hit":
                    bonus.Hit += value;
                    break;
                case "eva":
                    bonus.Eva += value;
                    break;
            }
        }

        private static void AddSubStat(EquipBonus bonus, SubStat sub)
        {
            if (string.IsNullOrEmpty(sub.Id))
            {
                return;
            }

            switch (sub.Id)
            {
                case "ATK_PCT":
                    bonus.AtkPct += sub.Value;
                    break;
                case "HP_PCT":
                    bonus.HpPct += sub.Value;
                    break;
                case "DEF_PCT":
                    bonus.DefPct += sub.Value;
                    break;
                case "CRIT":
                    bonus.Crit += sub.Value;
                    break;
                case "CRIT_DMG":
                    bonus.CritDmg += sub.Value;
                    break;
                case "CRIT_RES":
                    bonus.CritRes += sub.Value;
                    break;
                case "PEN":
                    bonus.Pen += sub.Value;
                    break;
                case "LIFESTEAL":
                    bonus.Lifesteal += sub.Value;
                    break;
                case "ELEM_ATK":
                    bonus.ElemAtk += sub.Value;
                    break;
                case "ELEM_RES":
                    if (sub.Elem >= 1 && sub.Elem <= ElementRules.ElementCount && bonus.ElemRes != null)
                    {
                        bonus.ElemRes[sub.Elem - 1] += sub.Value;
                    }
                    break;
                case "DMG_UP":
                    bonus.DmgUp += sub.Value;
                    break;
                case "DMG_RED":
                    bonus.DmgDown += sub.Value;
                    break;
                case "MOVE":
                    bonus.Move += sub.Value;
                    break;
                case "CDR":
                    bonus.Cdr += sub.Value;
                    break;
                case "HEAL_UP":
                    bonus.HealUp += sub.Value;
                    break;
                case "TU_VI":
                    bonus.TuVi += sub.Value;
                    break;
                case "DROP":
                    bonus.Drop += sub.Value;
                    break;
            }
        }
    }
}
