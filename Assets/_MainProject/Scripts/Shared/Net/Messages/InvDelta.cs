using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>INV_DELTA S→C: danh sách thay đổi tăng giảm vật phẩm trong túi hoặc ô trang bị.</summary>
    public sealed class InvDelta : IMessage
    {
        public InvChange[] Changes = Array.Empty<InvChange>();

        public void Write(IByteWriter writer)
        {
            int count = Changes != null ? Changes.Length : 0;
            writer.WriteInt16((short)count);
            for (int i = 0; i < count; i++)
            {
                InvChange change = Changes[i];
                writer.WriteInt64(change.Uid);
                writer.WriteBool(change.Removed);
                ItemView item = change.Removed || change.Item == null ? new ItemView() : change.Item;
                item.Write(writer);
            }
        }

        public void Read(IByteReader reader)
        {
            int count = reader.ReadInt16();
            Changes = count <= 0 ? Array.Empty<InvChange>() : new InvChange[count];
            for (int i = 0; i < count; i++)
            {
                Changes[i] = new InvChange
                {
                    Uid = reader.ReadInt64(),
                    Removed = reader.ReadBool(),
                    Item = PacketCodec.ReadBody<ItemView>(reader)
                };
            }
        }
    }
}
