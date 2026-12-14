using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>SHOP_OPEN C→S: yêu cầu mở danh sách hàng của một cửa hàng NPC.</summary>
    public sealed class ShopOpenReq : IMessage
    {
        public string ShopId;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(ShopId);
        }

        public void Read(IByteReader reader)
        {
            ShopId = reader.ReadString();
        }
    }
}
