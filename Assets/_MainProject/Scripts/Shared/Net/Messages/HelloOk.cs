using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>HELLO_OK S→C.</summary>
    public sealed class HelloOk : IMessage
    {
        public long ServerTime;
        public string ConfigHash;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(ServerTime);
            writer.WriteString(ConfigHash);
        }

        public void Read(IByteReader reader)
        {
            ServerTime = reader.ReadInt64();
            ConfigHash = reader.ReadString();
        }
    }
}
