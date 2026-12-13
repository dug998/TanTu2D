using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>DEATH S→C: thông báo thực thể tử vong và các lựa chọn hồi sinh.</summary>
    public sealed class DeathMsg : IMessage
    {
        public long EntityId;
        public long KillerId;
        public ReviveMode[] ReviveOptions = Array.Empty<ReviveMode>();

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(EntityId);
            writer.WriteInt64(KillerId);
            int count = ReviveOptions != null ? ReviveOptions.Length : 0;
            writer.WriteByte((byte)count);
            for (int i = 0; i < count; i++)
            {
                writer.WriteByte((byte)ReviveOptions[i]);
            }
        }

        public void Read(IByteReader reader)
        {
            EntityId = reader.ReadInt64();
            KillerId = reader.ReadInt64();
            int count = reader.ReadByte();
            ReviveOptions = count == 0 ? Array.Empty<ReviveMode>() : new ReviveMode[count];
            for (int i = 0; i < count; i++)
            {
                ReviveOptions[i] = (ReviveMode)reader.ReadByte();
            }
        }
    }
}
