using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>
    /// Phần PlayerFull (file 27 §2) có ở M0. Các trường còn lại (kỹ năng, trang bị, tiền, buff…) thêm ở M1–M3;
    /// thêm vào CUỐI để không đổi thứ tự ghi.
    /// </summary>
    public sealed class PlayerInfo : IMessage
    {
        public long Id;
        public string Name;
        public Gender Gender;
        public byte HairColor;
        public string Sect;
        public byte Level;
        public long TuVi;
        public float SpeedTilesPerSec;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Id);
            writer.WriteString(Name);
            writer.WriteByte((byte)Gender);
            writer.WriteByte(HairColor);
            writer.WriteString(Sect);
            writer.WriteByte(Level);
            writer.WriteInt64(TuVi);
            writer.WriteFloat(SpeedTilesPerSec);
        }

        public void Read(IByteReader reader)
        {
            Id = reader.ReadInt64();
            Name = reader.ReadString();
            Gender = (Gender)reader.ReadByte();
            HairColor = reader.ReadByte();
            Sect = reader.ReadString();
            Level = reader.ReadByte();
            TuVi = reader.ReadInt64();
            SpeedTilesPerSec = reader.ReadFloat();
        }
    }
}
