using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class NpcQuestOption : IMessage
    {
        public string QuestId;
        public string Name;
        public byte State;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(QuestId);
            writer.WriteString(Name);
            writer.WriteByte(State);
        }

        public void Read(IByteReader reader)
        {
            QuestId = reader.ReadString();
            Name = reader.ReadString();
            State = reader.ReadByte();
        }
    }
}
