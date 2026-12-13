using System.Collections.Generic;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>Ghi/đọc các kiểu ghép dùng trong body: map chuỗi, mảng.</summary>
    public static class MessageIo
    {
        public static void WriteStringMap(IByteWriter writer, Dictionary<string, string> map)
        {
            if (map == null)
            {
                writer.WriteInt16(0);
                return;
            }

            writer.WriteInt16((short)map.Count);
            foreach (KeyValuePair<string, string> pair in map)
            {
                writer.WriteString(pair.Key);
                writer.WriteString(pair.Value);
            }
        }

        public static Dictionary<string, string> ReadStringMap(IByteReader reader)
        {
            int count = reader.ReadInt16();
            var map = new Dictionary<string, string>(count);
            for (int i = 0; i < count; i++)
            {
                string key = reader.ReadString();
                map[key] = reader.ReadString();
            }

            return map;
        }
    }
}
