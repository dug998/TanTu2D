using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>HELLO C→S: mở phiên.</summary>
    public sealed class HelloReq : IMessage
    {
        public string ClientVersion;
        public string DeviceId;
        public string Lang;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(ClientVersion);
            writer.WriteString(DeviceId);
            writer.WriteString(Lang);
        }

        public void Read(IByteReader reader)
        {
            ClientVersion = reader.ReadString();
            DeviceId = reader.ReadString();
            Lang = reader.ReadString();
        }
    }
}
