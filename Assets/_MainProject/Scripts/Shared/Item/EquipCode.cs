using System;
using System.Globalization;

namespace Game.Shared.Item
{
    /// <summary>Mã sinh trang bị động dạng EQ_T&lt;bậc&gt;_PHAM&lt;phẩm&gt; (file 25 §2.1, file 04 v10.1).</summary>
    public static class EquipCode
    {
        private const string Prefix = "EQ_T";
        private const string Middle = "_PHAM";
        private const int MinBac = 0;
        private const int MaxBac = 7;
        private const int MinPham = 0;
        private const int MaxPham = 4;

        /// <summary>Phân tích mã <c>EQ_T&lt;bậc&gt;_PHAM&lt;phẩm&gt;</c> với bậc 0..7 và phẩm 0..4.</summary>
        public static bool TryParse(string itemId, out int bac, out int pham)
        {
            bac = 0;
            pham = 0;

            if (string.IsNullOrEmpty(itemId) || !itemId.StartsWith(Prefix, StringComparison.Ordinal))
            {
                return false;
            }

            int midIndex = itemId.IndexOf(Middle, Prefix.Length, StringComparison.Ordinal);
            if (midIndex <= Prefix.Length)
            {
                return false;
            }

            int phamStart = midIndex + Middle.Length;
            if (phamStart >= itemId.Length)
            {
                return false;
            }

            if (!TryParseStrictDigits(itemId, Prefix.Length, midIndex - Prefix.Length, out int parsedBac)
                || !TryParseStrictDigits(itemId, phamStart, itemId.Length - phamStart, out int parsedPham))
            {
                return false;
            }

            if (parsedBac < MinBac || parsedBac > MaxBac || parsedPham < MinPham || parsedPham > MaxPham)
            {
                return false;
            }

            bac = parsedBac;
            pham = parsedPham;
            return true;
        }

        /// <summary>Tạo mã sinh trang bị dạng <c>EQ_T&lt;bậc&gt;_PHAM&lt;phẩm&gt;</c>.</summary>
        public static string Make(int bac, int pham)
        {
            return Prefix + bac.ToString(CultureInfo.InvariantCulture) + Middle + pham.ToString(CultureInfo.InvariantCulture);
        }

        private static bool TryParseStrictDigits(string source, int start, int length, out int value)
        {
            value = 0;
            if (length <= 0 || (length > 1 && source[start] == '0'))
            {
                return false;
            }

            int acc = 0;
            for (int i = 0; i < length; i++)
            {
                char c = source[start + i];
                if (c < '0' || c > '9')
                {
                    return false;
                }

                acc = acc * 10 + (c - '0');
            }

            value = acc;
            return true;
        }
    }
}
