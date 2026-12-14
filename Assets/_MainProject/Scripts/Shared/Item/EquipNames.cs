namespace Game.Shared.Item
{
    /// <summary>Tên hiển thị của trang bị theo bậc (0–7) và mã ô (file 04 §2.2).</summary>
    public static class EquipNames
    {
        private static readonly string[] _tierNames =
        {
            "Phàm Thiết",
            "Thanh Đồng",
            "Hàn Thiết",
            "Tinh Ngân",
            "Huyền Kim",
            "Tử Tinh",
            "Thiên Thạch",
            "Thái Cổ"
        };

        /// <summary>Trả tên bậc trang bị 0–7 (ngoài khoảng sẽ kẹp về [0, 7]).</summary>
        public static string GetTierName(int bac)
        {
            if (bac < 0)
            {
                bac = 0;
            }
            else if (bac >= _tierNames.Length)
            {
                bac = _tierNames.Length - 1;
            }

            return _tierNames[bac];
        }

        /// <summary>Trả tên tiếng Việt của ô trang bị theo mã ô (VK, MU, AO…).</summary>
        public static string GetSlotName(string eqSlot)
        {
            if (string.IsNullOrEmpty(eqSlot))
            {
                return "";
            }

            switch (eqSlot.Trim().ToUpperInvariant())
            {
                case "VK":
                    return "Kiếm khí";
                case "MU":
                    return "Mũ";
                case "AO":
                    return "Áo";
                case "QU":
                    return "Quần";
                case "GI":
                    return "Giày";
                case "HU":
                    return "Hộ uyển";
                case "DA":
                    return "Đai";
                case "DC":
                    return "Dây chuyền";
                case "NH":
                    return "Nhẫn";
                case "NB":
                    return "Ngọc bội";
                default:
                    return eqSlot;
            }
        }

        /// <summary>Trả tên hiển thị dạng "{tên bậc} {tên ô}", ví dụ "Thanh Đồng Kiếm khí".</summary>
        public static string Display(int bac, string eqSlot)
        {
            string tier = GetTierName(bac);
            string slot = GetSlotName(eqSlot);
            return slot.Length > 0 ? $"{tier} {slot}" : tier;
        }
    }
}
