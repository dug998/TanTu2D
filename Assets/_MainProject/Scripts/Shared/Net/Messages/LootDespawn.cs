using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>LOOT_DESPAWN S→C: gỡ các vật phẩm rơi trên mặt đất do đã nhặt hoặc hết hạn.</summary>
    public sealed class LootDespawn : IMessage
    {
        public long[] GroundIds = Array.Empty<long>();
        /// <summary>Mã người nhặt (0 = hết hạn tự biến mất).</summary>
        public long PickerId;

        public void Write(IByteWriter writer)
        {
            int count = GroundIds != null ? GroundIds.Length : 0;
            writer.WriteInt16((short)count);
            for (int i = 0; i < count; i++)
            {
                writer.WriteInt64(GroundIds[i]);
            }

            writer.WriteInt64(PickerId);
        }

        public void Read(IByteReader reader)
        {
            int count = reader.ReadInt16();
            GroundIds = count <= 0 ? Array.Empty<long>() : new long[count];
            for (int i = 0; i < count; i++)
            {
                GroundIds[i] = reader.ReadInt64();
            }

            PickerId = reader.ReadInt64();
        }
    }
}
