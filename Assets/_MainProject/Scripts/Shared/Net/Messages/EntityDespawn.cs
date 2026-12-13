using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ENTITY_DESPAWN S→C.</summary>
    public sealed class EntityDespawn : IMessage
    {
        public long EntityId;
        public DespawnReason Reason;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(EntityId);
            writer.WriteByte((byte)Reason);
        }

        public void Read(IByteReader reader)
        {
            EntityId = reader.ReadInt64();
            Reason = (DespawnReason)reader.ReadByte();
        }
    }
}
