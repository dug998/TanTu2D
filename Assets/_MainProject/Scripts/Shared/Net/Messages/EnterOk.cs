using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ENTER_OK S→C: người chơi + map vào.</summary>
    public sealed class EnterOk : IMessage
    {
        public PlayerInfo Player = new PlayerInfo();
        public MapEnter Map = new MapEnter();

        public void Write(IByteWriter writer)
        {
            Player.Write(writer);
            Map.Write(writer);
        }

        public void Read(IByteReader reader)
        {
            Player = PacketCodec.ReadBody<PlayerInfo>(reader);
            Map = PacketCodec.ReadBody<MapEnter>(reader);
        }
    }
}
