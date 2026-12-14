using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ITEM_EQUIP C→S: yêu cầu mặc một trang bị trong hành trang.</summary>
    public sealed class ItemEquipReq : IMessage
    {
        public long Uid;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Uid);
        }

        public void Read(IByteReader reader)
        {
            Uid = reader.ReadInt64();
        }
    }
}
