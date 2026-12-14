using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>NPC_SELL_OK S→C: kết quả bán vật phẩm cho NPC.</summary>
    public sealed class NpcSellOk : IMessage
    {
        public int Count;
        public long Gained;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt32(Count);
            writer.WriteInt64(Gained);
        }

        public void Read(IByteReader reader)
        {
            Count = reader.ReadInt32();
            Gained = reader.ReadInt64();
        }
    }
}
