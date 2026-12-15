using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class QuestSubmitReq : IMessage
    {
        public string QuestId;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(QuestId);
        }

        public void Read(IByteReader reader)
        {
            QuestId = reader.ReadString();
        }
    }
}
