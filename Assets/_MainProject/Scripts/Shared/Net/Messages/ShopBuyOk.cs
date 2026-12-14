using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>SHOP_BUY_OK S→C: xác nhận đã mua vật phẩm từ cửa hàng NPC.</summary>
    public sealed class ShopBuyOk : IMessage
    {
        public string ItemId;
        public short Qty;
        public long Paid;
        public short Remain;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(ItemId);
            writer.WriteInt16(Qty);
            writer.WriteInt64(Paid);
            writer.WriteInt16(Remain);
        }

        public void Read(IByteReader reader)
        {
            ItemId = reader.ReadString();
            Qty = reader.ReadInt16();
            Paid = reader.ReadInt64();
            Remain = reader.ReadInt16();
        }
    }
}
