namespace Game.Shared.Net
{
    /// <summary>Luật di chuyển dùng chung để client dự đoán giống server.</summary>
    public static class MoveRules
    {
        /// <summary>Tốc chạy gốc 4 ô/giây (thiet_ke_map_lop1.md, 26_ra_soat_vai_tro.md). Phái nhân hệ số toc_chay_bp ở sect.csv (11000 = 110%); chưa có phái = 10000.</summary>
        public const float BaseSpeedTilesPerSec = 4f;

        /// <summary>Đơn vị 1/100% của các cột _bp (10000 = 100%).</summary>
        public const int BasisPoints = 10000;

        /// <summary>Lệch quá ngưỡng này (ô) giữa client và server thì client kéo về vị trí server.</summary>
        public const float SnapDistanceTiles = 1.5f;

        public static float SpeedFromBp(int tocChayBp) => BaseSpeedTilesPerSec * tocChayBp / BasisPoints;
    }
}
