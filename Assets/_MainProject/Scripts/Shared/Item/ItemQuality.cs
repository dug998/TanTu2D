using System.Globalization;

namespace Game.Shared.Item
{
    /// <summary>Quy tắc phẩm chất và số dòng phụ trang bị (file 04 §1.3, §2.3–2.4).</summary>
    public static class ItemQuality
    {
        /// <summary>Mốc độ tinh Hoàn Mỹ (100%).</summary>
        public const int HoanMy = 100;

        /// <summary>Hệ số chỉ số chính theo phẩm 0..4 tính bằng bp (ngoài khoảng sẽ kẹp về [0, 4]).</summary>
        public static int PhamCoefBp(int pham)
        {
            if (pham <= 0)
            {
                return 10000;
            }

            switch (pham)
            {
                case 1:
                    return 11000;
                case 2:
                    return 12000;
                case 3:
                    return 13500;
                default:
                    return 15000;
            }
        }

        /// <summary>
        /// Đọc số dòng phụ cho phẩm thứ <paramref name="pham"/> từ chuỗi cấu hình <c>so_dong_theo_pham</c>
        /// dạng <c>"PHAM:0;PHAP:1;LINH:2;BAO:3;TIEN:4"</c> (lấy theo thứ tự xuất hiện).
        /// </summary>
        public static int SubStatCount(string soDongTheoPham, int pham)
        {
            if (string.IsNullOrEmpty(soDongTheoPham) || pham < 0)
            {
                return 0;
            }

            int currentIndex = 0;
            int start = 0;
            int length = soDongTheoPham.Length;
            while (start <= length)
            {
                int sep = soDongTheoPham.IndexOf(';', start);
                if (sep < 0)
                {
                    sep = length;
                }

                if (currentIndex == pham)
                {
                    int colon = soDongTheoPham.IndexOf(':', start, sep - start);
                    if (colon < 0 || colon + 1 >= sep)
                    {
                        return 0;
                    }

                    string valueText = soDongTheoPham.Substring(colon + 1, sep - colon - 1).Trim();
                    if (int.TryParse(valueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) && count > 0)
                    {
                        return count;
                    }

                    return 0;
                }

                if (sep >= length)
                {
                    break;
                }

                currentIndex++;
                start = sep + 1;
            }

            return 0;
        }
    }
}
