using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class NpcTeleportReq : IMessage
    {
        public string NpcId;
        public string MapId;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(NpcId);
            writer.WriteString(MapId);
        }

        public void Read(IByteReader reader)
        {
            NpcId = reader.ReadString();
            MapId = reader.ReadString();
        }
    }
}
