using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class NpcTalkReq : IMessage
    {
        public string NpcId;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(NpcId);
        }

        public void Read(IByteReader reader)
        {
            NpcId = reader.ReadString();
        }
    }
}
