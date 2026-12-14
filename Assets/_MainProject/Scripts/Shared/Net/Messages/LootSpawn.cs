using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>LOOT_SPAWN S→C: phát cho cả bản đồ khi có vật phẩm rơi ra mặt đất.</summary>
    public sealed class LootSpawn : IMessage
    {
        /// <summary>Mã thực thể làm rơi đồ (quái, 0 = không có nguồn).</summary>
        public long SourceId;
        public float FromX;
        public float FromY;
        public GroundItem[] Items = Array.Empty<GroundItem>();

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(SourceId);
            writer.WriteFloat(FromX);
            writer.WriteFloat(FromY);

            int itemCount = Items != null ? Items.Length : 0;
            writer.WriteInt16((short)itemCount);
            for (int i = 0; i < itemCount; i++)
            {
                writer.WriteInt64(Items[i].GroundId);
                writer.WriteString(Items[i].ItemId);
                writer.WriteInt32(Items[i].Qty);
                writer.WriteByte(Items[i].Pham);
                writer.WriteByte(Items[i].Quality);
                writer.WriteFloat(Items[i].X);
                writer.WriteFloat(Items[i].Y);
                writer.WriteInt64(Items[i].OwnerId);
                writer.WriteInt32(Items[i].OwnerRemainMs);
            }
        }

        public void Read(IByteReader reader)
        {
            SourceId = reader.ReadInt64();
            FromX = reader.ReadFloat();
            FromY = reader.ReadFloat();

            int itemCount = reader.ReadInt16();
            Items = itemCount <= 0 ? Array.Empty<GroundItem>() : new GroundItem[itemCount];
            for (int i = 0; i < itemCount; i++)
            {
                Items[i] = new GroundItem
                {
                    GroundId = reader.ReadInt64(),
                    ItemId = reader.ReadString(),
                    Qty = reader.ReadInt32(),
                    Pham = reader.ReadByte(),
                    Quality = reader.ReadByte(),
                    X = reader.ReadFloat(),
                    Y = reader.ReadFloat(),
                    OwnerId = reader.ReadInt64(),
                    OwnerRemainMs = reader.ReadInt32()
                };
            }
        }
    }
}
