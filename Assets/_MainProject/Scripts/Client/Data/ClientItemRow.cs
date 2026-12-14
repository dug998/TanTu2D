namespace Game.Client.Data
{
    /// <summary>Một dòng vật phẩm đọc từ item.csv dùng để hiển thị phía client.</summary>
    public sealed class ClientItemRow
    {
        public string Id;
        public string Ten;
        public string Loai;
        public int Pham;
        public int CanhGioiYc;
        public string PhaiYc;
        public int StackMax;
        public string Khoa;
        public long BanNpc;
        public bool VutDuoc;
        public string KieuHan;
        public string Icon;
    }
}
