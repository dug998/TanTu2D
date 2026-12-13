using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>PING C↔S: client gửi t của mình, server trả PING_OK cùng t để đo độ trễ.</summary>
    public sealed class PingMsg : IMessage
    {
        public long ClientTime;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(ClientTime);
        }

        public void Read(IByteReader reader)
        {
            ClientTime = reader.ReadInt64();
        }
    }
}
