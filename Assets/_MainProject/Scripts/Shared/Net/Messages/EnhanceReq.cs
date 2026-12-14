using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ENHANCE C→S: yêu cầu cường hóa trang bị kèm danh sách bùa hỗ trợ.</summary>
    public sealed class EnhanceReq : IMessage
    {
        public long Uid;
        public string[] Charms = Array.Empty<string>();

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Uid);

            int charmCount = Charms != null ? Charms.Length : 0;
            writer.WriteInt16((short)charmCount);
            for (int i = 0; i < charmCount; i++)
            {
                writer.WriteString(Charms[i]);
            }
        }

        public void Read(IByteReader reader)
        {
            Uid = reader.ReadInt64();

            int charmCount = reader.ReadInt16();
            Charms = charmCount <= 0 ? Array.Empty<string>() : new string[charmCount];
            for (int i = 0; i < charmCount; i++)
            {
                Charms[i] = reader.ReadString();
            }
        }
    }
}
