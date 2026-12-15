using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class QuestUpdate : IMessage
    {
        public string QuestId;
        public byte Step;
        public int Progress;
        public int Target;
        public byte State;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(QuestId);
            writer.WriteByte(Step);
            writer.WriteInt32(Progress);
            writer.WriteInt32(Target);
            writer.WriteByte(State);
        }

        public void Read(IByteReader reader)
        {
            QuestId = reader.ReadString();
            Step = reader.ReadByte();
            Progress = reader.ReadInt32();
            Target = reader.ReadInt32();
            State = reader.ReadByte();
        }
    }
}
