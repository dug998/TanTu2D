using System.Collections.Generic;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>CHAR_LIST_OK S→C.</summary>
    public sealed class CharListOk : IMessage
    {
        public List<CharBrief> Chars = new List<CharBrief>();

        public void Write(IByteWriter writer)
        {
            writer.WriteByte((byte)Chars.Count);
            foreach (CharBrief brief in Chars)
            {
                brief.Write(writer);
            }
        }

        public void Read(IByteReader reader)
        {
            int count = reader.ReadByte();
            Chars = new List<CharBrief>(count);
            for (int i = 0; i < count; i++)
            {
                Chars.Add(PacketCodec.ReadBody<CharBrief>(reader));
            }
        }
    }
}
