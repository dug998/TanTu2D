using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>NPC_SELL C→S: yêu cầu bán danh sách vật phẩm trong túi cho NPC.</summary>
    public sealed class NpcSellReq : IMessage
    {
        public long[] Uids = Array.Empty<long>();

        public void Write(IByteWriter writer)
        {
            int count = Uids != null ? Uids.Length : 0;
            writer.WriteInt16((short)count);
            for (int i = 0; i < count; i++)
            {
                writer.WriteInt64(Uids[i]);
            }
        }

        public void Read(IByteReader reader)
        {
            int count = reader.ReadInt16();
            Uids = count <= 0 ? Array.Empty<long>() : new long[count];
            for (int i = 0; i < count; i++)
            {
                Uids[i] = reader.ReadInt64();
            }
        }
    }
}
