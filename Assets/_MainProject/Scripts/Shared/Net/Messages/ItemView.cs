using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>Thông tin hiển thị một vật phẩm trong hành trang hoặc ô trang bị.</summary>
    public sealed class ItemView : IMessage
    {
        public long Uid;
        public string ItemId;
        public int Qty;
        /// <summary>Vị trí vật phẩm: 0 = túi, 1 = đang mặc.</summary>
        public byte Loc;
        public short Slot;
        public bool Locked;
        /// <summary>Mã ô trang bị (rỗng nếu không phải trang bị).</summary>
        public string EqSlot;
        public byte Bac;
        public byte Pham;
        public byte Quality;
        public byte Enhance;
        public int EnhanceAccumBp;
        public SubStatView[] Subs = Array.Empty<SubStatView>();

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Uid);
            writer.WriteString(ItemId);
            writer.WriteInt32(Qty);
            writer.WriteByte(Loc);
            writer.WriteInt16(Slot);
            writer.WriteBool(Locked);
            writer.WriteString(EqSlot);
            writer.WriteByte(Bac);
            writer.WriteByte(Pham);
            writer.WriteByte(Quality);
            writer.WriteByte(Enhance);
            writer.WriteInt32(EnhanceAccumBp);

            int subCount = Subs != null ? Subs.Length : 0;
            writer.WriteInt16((short)subCount);
            for (int i = 0; i < subCount; i++)
            {
                writer.WriteString(Subs[i].Id);
                writer.WriteInt32(Subs[i].Value);
                writer.WriteByte(Subs[i].Elem);
            }
        }

        public void Read(IByteReader reader)
        {
            Uid = reader.ReadInt64();
            ItemId = reader.ReadString();
            Qty = reader.ReadInt32();
            Loc = reader.ReadByte();
            Slot = reader.ReadInt16();
            Locked = reader.ReadBool();
            EqSlot = reader.ReadString();
            Bac = reader.ReadByte();
            Pham = reader.ReadByte();
            Quality = reader.ReadByte();
            Enhance = reader.ReadByte();
            EnhanceAccumBp = reader.ReadInt32();

            int subCount = reader.ReadInt16();
            Subs = subCount <= 0 ? Array.Empty<SubStatView>() : new SubStatView[subCount];
            for (int i = 0; i < subCount; i++)
            {
                Subs[i] = new SubStatView
                {
                    Id = reader.ReadString(),
                    Value = reader.ReadInt32(),
                    Elem = reader.ReadByte()
                };
            }
        }
    }
}
