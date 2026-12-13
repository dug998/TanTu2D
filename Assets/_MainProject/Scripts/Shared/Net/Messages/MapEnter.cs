using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>MapEnter (file 27 §2): map, khu, vị trí (ô). Dùng trong ENTER_OK và MAP_CHANGE.</summary>
    public sealed class MapEnter : IMessage
    {
        public string MapId;
        public byte Channel;
        public float X;
        public float Y;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(MapId);
            writer.WriteByte(Channel);
            writer.WriteFloat(X);
            writer.WriteFloat(Y);
        }

        public void Read(IByteReader reader)
        {
            MapId = reader.ReadString();
            Channel = reader.ReadByte();
            X = reader.ReadFloat();
            Y = reader.ReadFloat();
        }
    }
}
