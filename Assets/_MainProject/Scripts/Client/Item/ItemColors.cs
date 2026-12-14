using System.Globalization;
using UnityEngine;

namespace Game.Client.Item
{
    /// <summary>
    /// Bảng màu phẩm vật phẩm (file 04 §1.3), màu Hoàn Mỹ, màu ngũ hành vũ khí và định dạng số có dấu chấm nghìn.
    /// </summary>
    public static class ItemColors
    {
        public static readonly Color Pham0 = new Color(0.902f, 0.902f, 0.902f, 1f);     // #E6E6E6 Phàm
        public static readonly Color Pham1 = new Color(0.357f, 0.820f, 0.357f, 1f);     // #5BD15B Pháp
        public static readonly Color Pham2 = new Color(0.290f, 0.659f, 1.000f, 1f);     // #4AA8FF Linh
        public static readonly Color Pham3 = new Color(0.714f, 0.420f, 1.000f, 1f);     // #B66BFF Bảo
        public static readonly Color Pham4 = new Color(1.000f, 0.604f, 0.180f, 1f);     // #FF9A2E Tiên
        public static readonly Color HoanMyGold = new Color(1.000f, 0.835f, 0.290f, 1f); // #FFD54A Hoàn Mỹ

        private static readonly Color ElemKim = new Color(0.910f, 0.894f, 0.816f, 1f);  // #E8E4D0
        private static readonly Color ElemMoc = new Color(0.357f, 0.820f, 0.357f, 1f);  // #5BD15B
        private static readonly Color ElemTho = new Color(0.851f, 0.643f, 0.255f, 1f);  // #D9A441
        private static readonly Color ElemThuy = new Color(0.384f, 0.776f, 1.000f, 1f); // #62C6FF
        private static readonly Color ElemHoa = new Color(1.000f, 0.416f, 0.165f, 1f);  // #FF6A2A

        private static readonly NumberFormatInfo DotGroupFormat = new NumberFormatInfo
        {
            NumberGroupSeparator = "."
        };

        /// <summary>Trả màu theo phẩm 0..4 (ngoài khoảng kẹp về 0 hoặc 4).</summary>
        public static Color GetPhamColor(int pham)
        {
            switch (pham)
            {
                case 1:
                    return Pham1;
                case 2:
                    return Pham2;
                case 3:
                    return Pham3;
                case 4:
                    return Pham4;
                default:
                    return pham > 4 ? Pham4 : Pham0;
            }
        }

        /// <summary>Tên tiếng Việt của phẩm 0..4.</summary>
        public static string GetPhamName(int pham)
        {
            switch (pham)
            {
                case 1:
                    return "Pháp";
                case 2:
                    return "Linh";
                case 3:
                    return "Bảo";
                case 4:
                    return "Tiên";
                default:
                    return pham > 4 ? "Tiên" : "Phàm";
            }
        }

        /// <summary>Trả màu ngũ hành theo mã byte Element (1=Kim, 2=Mộc, 3=Thổ, 4=Thủy, 5=Hỏa).</summary>
        public static Color GetElementColor(byte elem)
        {
            switch (elem)
            {
                case 1:
                    return ElemKim;
                case 2:
                    return ElemMoc;
                case 3:
                    return ElemTho;
                case 4:
                    return ElemThuy;
                case 5:
                    return ElemHoa;
                default:
                    return HoanMyGold;
            }
        }

        /// <summary>Tên tiếng Việt của hệ ngũ hành theo mã byte Element (1..5).</summary>
        public static string GetElementName(byte elem)
        {
            switch (elem)
            {
                case 1:
                    return "Kim";
                case 2:
                    return "Mộc";
                case 3:
                    return "Thổ";
                case 4:
                    return "Thủy";
                case 5:
                    return "Hỏa";
                default:
                    return "";
            }
        }

        /// <summary>Định dạng số nguyên có dấu chấm phân cách hàng nghìn (ví dụ 1.250).</summary>
        public static string FormatNumber(long value)
        {
            return value.ToString("#,0", DotGroupFormat);
        }
    }
}
