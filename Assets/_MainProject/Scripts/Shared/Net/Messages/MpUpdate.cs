using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>MP_UPDATE S→C: cập nhật linh lực hiện tại và tối đa (chỉ gửi chủ nhân vật).</summary>
    public sealed class MpUpdate : IMessage
    {
        public long Mp;
        public long MpMax;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Mp);
            writer.WriteInt64(MpMax);
        }

        public void Read(IByteReader reader)
        {
            Mp = reader.ReadInt64();
            MpMax = reader.ReadInt64();
        }
    }
}
