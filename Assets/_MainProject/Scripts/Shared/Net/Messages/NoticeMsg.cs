using System.Collections.Generic;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>NOTICE S→C: kind, text_id (text.csv), args. Action thêm sau (ghi vào cuối).</summary>
    public sealed class NoticeMsg : IMessage
    {
        public NoticeKind Kind;
        public string TextId;
        public Dictionary<string, string> Args = new Dictionary<string, string>();

        public void Write(IByteWriter writer)
        {
            writer.WriteByte((byte)Kind);
            writer.WriteString(TextId);
            MessageIo.WriteStringMap(writer, Args);
        }

        public void Read(IByteReader reader)
        {
            Kind = (NoticeKind)reader.ReadByte();
            TextId = reader.ReadString();
            Args = MessageIo.ReadStringMap(reader);
        }
    }
}
