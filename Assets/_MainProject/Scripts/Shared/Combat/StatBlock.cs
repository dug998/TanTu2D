using System;

namespace Game.Shared.Combat
{
    /// <summary>Khối chỉ số chiến đấu; các tỉ lệ phần trăm lưu theo bp nguyên (10000 = 100%).</summary>
    public class StatBlock
    {
        /// <summary>Đơn vị 100% theo bp (10000 = 100%).</summary>
        public const int BaseBp = 10000;

        /// <summary>Bạo kích mặc định (5%).</summary>
        public const int DefaultCritBp = 500;

        /// <summary>Bạo thương mặc định (+50%, đòn bạo gây 150%).</summary>
        public const int DefaultCritDmgBp = 5000;

        /// <summary>Giới hạn tỉ lệ bạo kích thực tế (75%).</summary>
        public const int MaxCritChanceBp = 7500;

        /// <summary>Giới hạn xuyên thủ áp khi tính (50%).</summary>
        public const int MaxPenBp = 5000;

        /// <summary>Giới hạn hút huyết áp khi tính (15%).</summary>
        public const int MaxLifestealBp = 1500;

        /// <summary>Giới hạn giảm sát thương nhận áp khi tính (40%).</summary>
        public const int MaxDmgDownBp = 4000;

        public long Hp { get; set; }
        public long Mp { get; set; }
        public long Atk { get; set; }
        public long Def { get; set; }
        public long Hit { get; set; }
        public long Eva { get; set; }
        public long ElemAtk { get; set; }

        /// <summary>Kháng 5 hệ ngũ hành, chỉ số mảng = (int)Element - 1.</summary>
        public long[] ElemRes { get; set; } = new long[ElementRules.ElementCount];

        public int CritBp { get; set; } = DefaultCritBp;
        public int CritDmgBp { get; set; } = DefaultCritDmgBp;
        public int CritResBp { get; set; }
        public int PenBp { get; set; }
        public int LifestealBp { get; set; }
        public int DmgUpBp { get; set; }
        public int DmgDownBp { get; set; }

        /// <summary>Lấy kháng của một hệ ngũ hành; trả 0 nếu hệ None hoặc mảng không đủ phần tử.</summary>
        public long GetElemRes(Element element)
        {
            int index = (int)element - 1;
            if (index < 0 || ElemRes == null || index >= ElemRes.Length)
            {
                return 0;
            }

            return ElemRes[index];
        }

        /// <summary>Tạo bản sao độc lập (sao chép sâu mảng ElemRes).</summary>
        public StatBlock Clone()
        {
            long[] clonedRes = new long[ElementRules.ElementCount];
            if (ElemRes != null)
            {
                int copyLen = Math.Min(ElemRes.Length, clonedRes.Length);
                Array.Copy(ElemRes, clonedRes, copyLen);
            }

            return new StatBlock
            {
                Hp = Hp,
                Mp = Mp,
                Atk = Atk,
                Def = Def,
                Hit = Hit,
                Eva = Eva,
                ElemAtk = ElemAtk,
                ElemRes = clonedRes,
                CritBp = CritBp,
                CritDmgBp = CritDmgBp,
                CritResBp = CritResBp,
                PenBp = PenBp,
                LifestealBp = LifestealBp,
                DmgUpBp = DmgUpBp,
                DmgDownBp = DmgDownBp
            };
        }
    }
}
