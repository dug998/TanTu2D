using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>SHOP_OPEN_OK S→C: danh sách mặt hàng hiện có của cửa hàng NPC.</summary>
    public sealed class ShopList : IMessage
    {
        public string ShopId;
        public ShopEntry[] Entries = Array.Empty<ShopEntry>();

        public void Write(IByteWriter writer)
        {
            writer.WriteString(ShopId);

            int entryCount = Entries != null ? Entries.Length : 0;
            writer.WriteInt16((short)entryCount);
            for (int i = 0; i < entryCount; i++)
            {
                writer.WriteString(Entries[i].ItemId);
                writer.WriteInt64(Entries[i].Price);
                writer.WriteString(Entries[i].Currency);
                writer.WriteByte(Entries[i].RealmReq);
                writer.WriteInt16(Entries[i].Remain);
            }
        }

        public void Read(IByteReader reader)
        {
            ShopId = reader.ReadString();

            int entryCount = reader.ReadInt16();
            Entries = entryCount <= 0 ? Array.Empty<ShopEntry>() : new ShopEntry[entryCount];
            for (int i = 0; i < entryCount; i++)
            {
                Entries[i] = new ShopEntry
                {
                    ItemId = reader.ReadString(),
                    Price = reader.ReadInt64(),
                    Currency = reader.ReadString(),
                    RealmReq = reader.ReadByte(),
                    Remain = reader.ReadInt16()
                };
            }
        }
    }
}
