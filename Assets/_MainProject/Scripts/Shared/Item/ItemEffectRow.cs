using System;

namespace Game.Shared.Item
{
    /// <summary>Hiệu ứng khi dùng vật phẩm tiêu hao từ item_effect.csv.</summary>
    public class ItemEffectRow
    {
        public string ItemId { get; set; }
        public string[] Effects { get; set; } = Array.Empty<string>();
        public int HoiChieuMs { get; set; }
        public string NhomHoiChieu { get; set; }
    }
}
