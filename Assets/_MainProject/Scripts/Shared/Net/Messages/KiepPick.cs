using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>KIEP_PICK C→S: người chơi chọn một thẻ trong đợt Thiên Kiếp.</summary>
    public sealed class KiepPick : IMessage
    {
        public byte Wave;
        public byte CardIndex;

        public void Write(IByteWriter writer)
        {
            writer.WriteByte(Wave);
            writer.WriteByte(CardIndex);
        }

        public void Read(IByteReader reader)
        {
            Wave = reader.ReadByte();
            CardIndex = reader.ReadByte();
        }
    }
}
