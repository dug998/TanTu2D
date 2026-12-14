using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ITEM_UNEQUIP C→S: yêu cầu tháo trang bị ở một ô về hành trang.</summary>
    public sealed class ItemUnequipReq : IMessage
    {
        public string Slot;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(Slot);
        }

        public void Read(IByteReader reader)
        {
            Slot = reader.ReadString();
        }
    }
}
