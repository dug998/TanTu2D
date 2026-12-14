using System;

namespace Game.Shared.Item
{
    /// <summary>Danh sách 10 ô trang bị chuẩn theo thứ tự 0..9 (file 04 §2.1).</summary>
    public static class EquipSlots
    {
        /// <summary>Mảng mã 10 ô trang bị: VK, MU, AO, QU, GI, HU, DA, DC, NH, NB.</summary>
        public static readonly string[] All =
        {
            "VK", "MU", "AO", "QU", "GI", "HU", "DA", "DC", "NH", "NB"
        };

        /// <summary>Trả chỉ số 0..9 của mã ô trang bị; trả -1 nếu mã không hợp lệ.</summary>
        public static int IndexOf(string o)
        {
            if (string.IsNullOrEmpty(o))
            {
                return -1;
            }

            for (int i = 0; i < All.Length; i++)
            {
                if (string.Equals(All[i], o, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Kiểm tra mã ô trang bị có nằm trong 10 ô chuẩn hay không.</summary>
        public static bool IsValid(string o)
        {
            return IndexOf(o) >= 0;
        }
    }
}
