using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ITEM_USE C→S: yêu cầu sử dụng một vật phẩm trong hành trang.</summary>
    public sealed class ItemUseReq : IMessage
    {
        public long Uid;
        public short Qty;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Uid);
            writer.WriteInt16(Qty);
        }

        public void Read(IByteReader reader)
        {
            Uid = reader.ReadInt64();
            Qty = reader.ReadInt16();
        }
    }
}
