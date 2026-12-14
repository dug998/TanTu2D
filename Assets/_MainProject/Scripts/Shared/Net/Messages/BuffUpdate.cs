using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>BUFF_UPDATE S→C: cập nhật trạng thái hiệu ứng (thêm, làm mới hoặc gỡ) trên một thực thể.</summary>
    public sealed class BuffUpdate : IMessage
    {
        public long EntityId;
        public string BuffId;
        public byte Stack;
        public int RemainMs;
        public BuffOp Op;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(EntityId);
            writer.WriteString(BuffId);
            writer.WriteByte(Stack);
            writer.WriteInt32(RemainMs);
            writer.WriteByte((byte)Op);
        }

        public void Read(IByteReader reader)
        {
            EntityId = reader.ReadInt64();
            BuffId = reader.ReadString();
            Stack = reader.ReadByte();
            RemainMs = reader.ReadInt32();
            Op = (BuffOp)reader.ReadByte();
        }
    }
}
