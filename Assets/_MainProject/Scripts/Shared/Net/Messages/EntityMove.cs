using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ENTITY_MOVE S→C: vị trí do server tính, gửi 10 lần/giây cho người trong tầm nhìn.</summary>
    public sealed class EntityMove : IMessage
    {
        public long EntityId;
        public float X;
        public float Y;
        public byte Dir;
        public float Speed;
        public long T;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(EntityId);
            writer.WriteFloat(X);
            writer.WriteFloat(Y);
            writer.WriteByte(Dir);
            writer.WriteFloat(Speed);
            writer.WriteInt64(T);
        }

        public void Read(IByteReader reader)
        {
            EntityId = reader.ReadInt64();
            X = reader.ReadFloat();
            Y = reader.ReadFloat();
            Dir = reader.ReadByte();
            Speed = reader.ReadFloat();
            T = reader.ReadInt64();
        }
    }
}
