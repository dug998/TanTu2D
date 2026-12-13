using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>GM_COMMAND_OK S→C: kết quả dạng chữ cho GM đọc (không phải chữ người chơi, không qua text ID).</summary>
    public sealed class GmCommandOk : IMessage
    {
        public string Output;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(Output);
        }

        public void Read(IByteReader reader)
        {
            Output = reader.ReadString();
        }
    }
}
