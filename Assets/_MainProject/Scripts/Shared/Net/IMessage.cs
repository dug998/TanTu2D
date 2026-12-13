using Game.Shared.Serialization;

namespace Game.Shared.Net
{
    /// <summary>Phần body của một gói tin (file 27 §1). Ghi và đọc phải đối xứng.</summary>
    public interface IMessage
    {
        void Write(IByteWriter writer);

        void Read(IByteReader reader);
    }
}
