namespace Game.Shared.Item
{
    /// <summary>Một dòng định nghĩa vật phẩm từ item.csv (file 04 §1.1).</summary>
    public class ItemRow
    {
        // Nguyên liệu map (ton_tai.csv: "viền phẩm Pháp", "bán NPC 2 LT"); item.csv chưa có dòng, stack theo nguyên liệu khác.
        private const string MaterialLoai = "NGUYEN_LIEU";
        private const int MaterialPham = 1;
        private const int MaterialStackMax = 999;
        private const long MaterialBanNpc = 2;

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

        /// <summary>Dòng item cho nguyên liệu map: phẩm Pháp, bán NPC 2 LT, cộng dồn, giao dịch được (ton_tai.csv mục MAT_*).</summary>
        public static T CreateMaterial<T>(string matId, string ten) where T : ItemRow, new()
        {
            return new T
            {
                Id = matId,
                Ten = ten,
                Loai = MaterialLoai,
                Pham = MaterialPham,
                CanhGioiYc = 0,
                PhaiYc = "",
                StackMax = MaterialStackMax,
                Khoa = "KHONG",
                BanNpc = MaterialBanNpc,
                VutDuoc = true,
                KieuHan = "VINH_VIEN",
                Icon = $"ICO_{matId}"
            };
        }
    }
}
