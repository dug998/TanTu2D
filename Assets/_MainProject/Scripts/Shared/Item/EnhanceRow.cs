namespace Game.Shared.Item
{
    /// <summary>Một mức cường hóa từ cuong_hoa.csv (file 04 §3.1–3.2).</summary>
    public class EnhanceRow
    {
        public int Muc { get; set; }
        public int TiLeBp { get; set; }
        public int DaCap { get; set; }
        public int CucPhamLinhThach { get; set; }
        public long PhiXBacCong1 { get; set; }

        /// <summary>Hình phạt khi thất bại ("", GIU, TUT_1 hoặc VE_12).</summary>
        public string ThatBai { get; set; }

        public int TongTangChiSoPct { get; set; }
    }
}
