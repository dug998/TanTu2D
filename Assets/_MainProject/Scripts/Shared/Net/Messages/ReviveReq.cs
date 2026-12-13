using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>REVIVE C→S: yêu cầu hồi sinh theo hình thức đã chọn.</summary>
    public sealed class ReviveReq : IMessage
    {
        public ReviveMode Mode;

        public void Write(IByteWriter writer)
        {
            writer.WriteByte((byte)Mode);
        }

        public void Read(IByteReader reader)
        {
            Mode = (ReviveMode)reader.ReadByte();
        }
    }
}
