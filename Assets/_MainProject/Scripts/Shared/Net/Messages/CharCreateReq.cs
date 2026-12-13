using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>CHAR_CREATE C→S: name 2–12, gender M/F, hair_color 0–5. Thành công trả CHAR_CREATE_OK = CharBrief.</summary>
    public sealed class CharCreateReq : IMessage
    {
        public const byte MaxHairColor = 5;

        public string Name;
        public Gender Gender;
        public byte HairColor;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(Name);
            writer.WriteByte((byte)Gender);
            writer.WriteByte(HairColor);
        }

        public void Read(IByteReader reader)
        {
            Name = reader.ReadString();
            Gender = (Gender)reader.ReadByte();
            HairColor = reader.ReadByte();
        }
    }
}
