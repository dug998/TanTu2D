using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class MountRideReq : IMessage
    {
        public string MountId;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(MountId);
        }

        public void Read(IByteReader reader)
        {
            MountId = reader.ReadString();
        }
    }
}
