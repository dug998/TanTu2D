using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>KIEP_PREVIEW và KIEP_START C→S: danh sách vật phẩm hỗ trợ mang vào Thiên Kiếp.</summary>
    public sealed class KiepSupportReq : IMessage
    {
        public string[] SupportItems = Array.Empty<string>();

        public void Write(IByteWriter writer)
        {
            int count = SupportItems != null ? SupportItems.Length : 0;
            writer.WriteByte((byte)count);
            for (int i = 0; i < count; i++)
            {
                writer.WriteString(SupportItems[i]);
            }
        }

        public void Read(IByteReader reader)
        {
            int count = reader.ReadByte();
            SupportItems = count == 0 ? Array.Empty<string>() : new string[count];
            for (int i = 0; i < count; i++)
            {
                SupportItems[i] = reader.ReadString();
            }
        }
    }
}
