using Game.Shared.Serialization;

namespace Game.Shared.Net
{
    /// <summary>Body rỗng: lệnh không có trường (CHAR_LIST) hoặc kết quả _OK không trả dữ liệu.</summary>
    public sealed class EmptyMessage : IMessage
    {
        public static readonly EmptyMessage Instance = new EmptyMessage();

        public void Write(IByteWriter writer)
        {
        }

        public void Read(IByteReader reader)
        {
        }
    }
}
