using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>CharBrief (file 27 §2): dòng nhân vật ở màn chọn.</summary>
    public sealed class CharBrief : IMessage
    {
        public long Id;
        public string Name;
        public string Sect;
        public byte Level;
        public byte OutfitTier;
        public long LastLogin;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Id);
            writer.WriteString(Name);
            writer.WriteString(Sect);
            writer.WriteByte(Level);
            writer.WriteByte(OutfitTier);
            writer.WriteInt64(LastLogin);
        }

        public void Read(IByteReader reader)
        {
            Id = reader.ReadInt64();
            Name = reader.ReadString();
            Sect = reader.ReadString();
            Level = reader.ReadByte();
            OutfitTier = reader.ReadByte();
            LastLogin = reader.ReadInt64();
        }
    }
}
