using System;

namespace Game.Shared.Item
{
    /// <summary>Danh sách 5 dòng đặc biệt chỉ xuất hiện trên trang bị phẩm Tiên (file 04 §2.5).</summary>
    public static class SpecialLines
    {
        public const string ThienPhat = "TIEN_THIEN_PHAT";
        public const string BatDong = "TIEN_BAT_DONG";
        public const string HuyetMa = "TIEN_HUYET_MA";
        public const string NguHanh = "TIEN_NGU_HANH";
        public const string TruongThanh = "TIEN_TRUONG_THANH";

        /// <summary>Mảng 5 mã dòng đặc biệt của đồ Tiên.</summary>
        public static readonly string[] All =
        {
            ThienPhat,
            BatDong,
            HuyetMa,
            NguHanh,
            TruongThanh
        };

        /// <summary>Kiểm tra mã dòng có thuộc danh sách dòng đặc biệt đồ Tiên hay không.</summary>
        public static bool IsSpecial(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }

            for (int i = 0; i < All.Length; i++)
            {
                if (string.Equals(All[i], id, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
