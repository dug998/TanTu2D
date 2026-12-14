using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>INV_FULL S→C: toàn bộ hành trang, trang bị và linh thạch khi vào game.</summary>
    public sealed class InvFull : IMessage
    {
        public short Capacity;
        public long Lt;
        public long LtKhoa;
        public ItemView[] Items = Array.Empty<ItemView>();

        public void Write(IByteWriter writer)
        {
            writer.WriteInt16(Capacity);
            writer.WriteInt64(Lt);
            writer.WriteInt64(LtKhoa);

            int itemCount = Items != null ? Items.Length : 0;
            writer.WriteInt16((short)itemCount);
            for (int i = 0; i < itemCount; i++)
            {
                ItemView item = Items[i] ?? new ItemView();
                item.Write(writer);
            }
        }

        public void Read(IByteReader reader)
        {
            Capacity = reader.ReadInt16();
            Lt = reader.ReadInt64();
            LtKhoa = reader.ReadInt64();

            int itemCount = reader.ReadInt16();
            Items = itemCount <= 0 ? Array.Empty<ItemView>() : new ItemView[itemCount];
            for (int i = 0; i < itemCount; i++)
            {
                Items[i] = PacketCodec.ReadBody<ItemView>(reader);
            }
        }
    }
}
