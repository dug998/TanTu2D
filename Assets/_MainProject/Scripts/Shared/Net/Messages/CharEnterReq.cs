using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>CHAR_ENTER C→S. Thành công trả ENTER_OK.</summary>
    public sealed class CharEnterReq : IMessage
    {
        public long CharId;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(CharId);
        }

        public void Read(IByteReader reader)
        {
            CharId = reader.ReadInt64();
        }
    }
}
