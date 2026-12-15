using System;

namespace Game.Client.Data
{
    /// <summary>Một NPC từ npc.csv với tọa độ thế giới đã quy đổi theo kích thước bản đồ.</summary>
    public sealed class ClientNpcRow
    {
        public string Id;
        public string MapId;
        public string Ten;
        public float WorldX;
        public float WorldY;
        public string SectId;
        public string Role;
        public string Huong;
        public string VisibleQuest;
        public string ChucNang;
        public string ShopId;

        /// <summary>Kiểm tra cột chuc_nang (phân tách bằng ';') có chứa chức năng chỉ định không.</summary>
        public bool HasFunction(string functionName)
        {
            if (string.IsNullOrWhiteSpace(ChucNang) || string.IsNullOrWhiteSpace(functionName))
            {
                return false;
            }

            int start = 0;
            int length = ChucNang.Length;
            while (start < length)
            {
                int sep = ChucNang.IndexOf(';', start);
                if (sep < 0)
                {
                    sep = length;
                }

                int tokenStart = start;
                int tokenEnd = sep;
                while (tokenStart < tokenEnd && char.IsWhiteSpace(ChucNang[tokenStart]))
                {
                    tokenStart++;
                }

                while (tokenEnd > tokenStart && char.IsWhiteSpace(ChucNang[tokenEnd - 1]))
                {
                    tokenEnd--;
                }

                int tokenLen = tokenEnd - tokenStart;
                if (tokenLen == functionName.Length
                    && string.Compare(ChucNang, tokenStart, functionName, 0, tokenLen, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    return true;
                }

                start = sep + 1;
            }

            return false;
        }

        /// <summary>Lấy mã shop đầu tiên trong cột tham_chieu (phân tách bằng ';'); rỗng nếu không có.</summary>
        public string GetPrimaryShopId()
        {
            if (string.IsNullOrWhiteSpace(ShopId))
            {
                return "";
            }

            int sep = ShopId.IndexOf(';');
            string first = sep >= 0 ? ShopId.Substring(0, sep) : ShopId;
            return first.Trim();
        }
    }
}
