using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>GM_COMMAND C→S: một dòng lệnh, ví dụ "/tp MAP_001 20 10". Chỉ tài khoản GM.</summary>
    public sealed class GmCommandReq : IMessage
    {
        public string Line;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(Line);
        }

        public void Read(IByteReader reader)
        {
            Line = reader.ReadString();
        }
    }
}
