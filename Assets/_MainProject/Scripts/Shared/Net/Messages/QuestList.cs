using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class QuestList : IMessage
    {
        public QuestUpdate[] Items;

        public void Write(IByteWriter writer)
        {
            int count = Items?.Length ?? 0;
            writer.WriteUInt16(checked((ushort)count));
            for (int i = 0; i < count; i++)
            {
                Items[i].Write(writer);
            }
        }

        public void Read(IByteReader reader)
        {
            Items = new QuestUpdate[reader.ReadUInt16()];
            for (int i = 0; i < Items.Length; i++)
            {
                Items[i] = new QuestUpdate();
                Items[i].Read(reader);
            }
        }
    }
}
