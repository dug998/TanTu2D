using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ITEM_USE_OK S→C: kết quả sử dụng vật phẩm kèm thời gian hồi chiêu nhóm.</summary>
    public sealed class ItemUseOk : IMessage
    {
        public long Uid;
        public string ItemId;
        /// <summary>Thời gian hồi chiêu nhóm (ms), 0 nếu không có.</summary>
        public int CdMs;
        /// <summary>Câu thông báo kết quả ngắn.</summary>
        public string Text;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Uid);
            writer.WriteString(ItemId);
            writer.WriteInt32(CdMs);
            writer.WriteString(Text);
        }

        public void Read(IByteReader reader)
        {
            Uid = reader.ReadInt64();
            ItemId = reader.ReadString();
            CdMs = reader.ReadInt32();
            Text = reader.ReadString();
        }
    }
}
