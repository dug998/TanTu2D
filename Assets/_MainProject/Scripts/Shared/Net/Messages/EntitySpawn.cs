using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ENTITY_SPAWN S→C: thực thể vào tầm nhìn.</summary>
    public sealed class EntitySpawn : IMessage
    {
        public EntityView Entity = new EntityView();

        public void Write(IByteWriter writer)
        {
            Entity.Write(writer);
        }

        public void Read(IByteReader reader)
        {
            Entity = PacketCodec.ReadBody<EntityView>(reader);
        }
    }
}
