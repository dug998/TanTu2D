using Game.Shared.Combat;

namespace Game.Shared.Item
{
    /// <summary>Tổng chỉ số cộng thêm từ toàn bộ trang bị đang mặc (cả chỉ số chính lẫn dòng phụ).</summary>
    public class EquipBonus
    {
        public long Atk { get; set; }
        public long Hp { get; set; }
        public long Def { get; set; }
        public long Mp { get; set; }
        public long Hit { get; set; }
        public long Eva { get; set; }
        public long ElemAtk { get; set; }

        /// <summary>Kháng 5 hệ ngũ hành, chỉ số mảng = (int)Element - 1.</summary>
        public long[] ElemRes { get; set; } = new long[ElementRules.ElementCount];

        public int AtkPct { get; set; }
        public int HpPct { get; set; }
        public int DefPct { get; set; }
        public int Crit { get; set; }
        public int CritDmg { get; set; }
        public int CritRes { get; set; }
        public int Pen { get; set; }
        public int Lifesteal { get; set; }
        public int DmgUp { get; set; }
        public int DmgDown { get; set; }
        public int Move { get; set; }
        public int Cdr { get; set; }
        public int HealUp { get; set; }
        public int TuVi { get; set; }
        public int Drop { get; set; }
    }
}
