using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>SECT_CHOOSE C→S: yêu cầu gia nhập tông phái.</summary>
    public sealed class SectChooseReq : IMessage
    {
        public string SectId;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(SectId);
        }

        public void Read(IByteReader reader)
        {
            SectId = reader.ReadString();
        }
    }
}
