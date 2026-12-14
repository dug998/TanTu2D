namespace Game.Shared.Item
{
    /// <summary>Một dòng chỉ số gốc trang bị từ equip_base.csv (file 04 §2.3).</summary>
    public class EquipBaseRow
    {
        public int Bac { get; set; }
        public int LevelThamChieu { get; set; }
        public string O { get; set; }
        public string TenO { get; set; }

        /// <summary>Mã chỉ số chính (atk, hp, df, mp, hit, eva).</summary>
        public string ChiSo { get; set; }

        public long GiaTriPhamTrang { get; set; }
    }
}
