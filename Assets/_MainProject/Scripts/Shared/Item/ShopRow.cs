namespace Game.Shared.Item
{
    /// <summary>Một dòng hàng hóa trong shop NPC từ shop.csv (file 05 §3).</summary>
    public class ShopRow
    {
        public string ShopId { get; set; }
        public string ItemId { get; set; }
        public long Gia { get; set; }
        public string TienTe { get; set; }
        public int CanhGioiYc { get; set; }

        /// <summary>Loại giới hạn mua (KHONG, NGAY, TUAN hoặc TAI_KHOAN).</summary>
        public string GioiHan { get; set; }

        public int SoLuongGioiHan { get; set; }
    }
}
