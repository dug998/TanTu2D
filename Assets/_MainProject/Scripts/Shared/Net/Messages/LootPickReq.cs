using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>LOOT_PICK C→S: yêu cầu nhặt một vật phẩm trên mặt đất.</summary>
    public sealed class LootPickReq : IMessage
    {
        public long GroundId;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(GroundId);
        }

        public void Read(IByteReader reader)
        {
            GroundId = reader.ReadInt64();
        }
    }
}
