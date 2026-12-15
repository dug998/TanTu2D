using System;

namespace Game.Server.Data
{
    /// <summary>Một NPC từ bảng npc (tọa độ CSV ô nguyên gốc trên-trái; quy đổi thế giới qua <see cref="MapDef"/>).</summary>
    public sealed class NpcDef
    {
        public string Id { get; set; } = "";
        public string MapId { get; set; } = "";
        public int X { get; set; }
        public int Y { get; set; }
        public string SectId { get; set; } = "";
        public string VisibleQuest { get; set; } = "";
        public string VaiTro { get; set; } = "";
        public string ChucNang { get; set; } = "";
        public string ShopId { get; set; } = "";
        public string Ten { get; set; } = "";

        /// <summary>Kiểm tra cột chuc_nang (tách theo ';') có chứa chức năng <paramref name="functionName"/> hay không.</summary>
        public bool HasFunction(string functionName)
            => ContainsToken(ChucNang, functionName);

        /// <summary>Kiểm tra cột tham_chieu/shop_id (tách theo ';') có khớp <paramref name="shopId"/> hay không.</summary>
        public bool HasShop(string shopId)
            => HasReference(shopId);

        // Cột tham_chieu cũng chứa mã map của NPC mở phó bản.
        public bool HasReference(string id)
            => ContainsToken(ShopId, id);

        private static bool ContainsToken(string list, string target)
        {
            if (string.IsNullOrWhiteSpace(list) || string.IsNullOrWhiteSpace(target))
            {
                return false;
            }

            int start = 0;
            int length = list.Length;
            while (start < length)
            {
                int sep = list.IndexOf(';', start);
                if (sep < 0)
                {
                    sep = length;
                }

                int tokenStart = start;
                int tokenEnd = sep;
                while (tokenStart < tokenEnd && char.IsWhiteSpace(list[tokenStart]))
                {
                    tokenStart++;
                }

                while (tokenEnd > tokenStart && char.IsWhiteSpace(list[tokenEnd - 1]))
                {
                    tokenEnd--;
                }

                int tokenLen = tokenEnd - tokenStart;
                if (tokenLen == target.Length
                    && string.Compare(list, tokenStart, target, 0, tokenLen, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    return true;
                }

                start = sep + 1;
            }

            return false;
        }
    }
}
