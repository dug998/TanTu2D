using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>SHOP_BUY C→S: yêu cầu mua vật phẩm từ cửa hàng NPC.</summary>
    public sealed class ShopBuyReq : IMessage
    {
        public string ShopId;
        public string ItemId;
        public short Qty;
        public long ExpectedPrice;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(ShopId);
            writer.WriteString(ItemId);
            writer.WriteInt16(Qty);
            writer.WriteInt64(ExpectedPrice);
        }

        public void Read(IByteReader reader)
        {
            ShopId = reader.ReadString();
            ItemId = reader.ReadString();
            Qty = reader.ReadInt16();
            ExpectedPrice = reader.ReadInt64();
        }
    }
}
