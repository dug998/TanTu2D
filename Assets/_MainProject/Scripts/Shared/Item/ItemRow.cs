namespace Game.Shared.Item
{
    /// <summary>Một dòng định nghĩa vật phẩm từ item.csv (file 04 §1.1).</summary>
    public class ItemRow
    {
        public string Id { get; set; }
        public string Ten { get; set; }
        public string Loai { get; set; }
        public int Pham { get; set; }
        public int CanhGioiYc { get; set; }
        public string PhaiYc { get; set; }
        public int StackMax { get; set; }
        public string Khoa { get; set; }
        public long BanNpc { get; set; }
        public bool VutDuoc { get; set; }
        public string KieuHan { get; set; }
        public string Icon { get; set; }
    }
}
