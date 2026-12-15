using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>EntityView (file 27 §2). DisplaySet thêm ở A0/M3 (ghi vào cuối).</summary>
    public sealed class EntityView : IMessage
    {
        public long Id;
        public EntityKind Kind;
        public string TemplateId;
        public string Name;
        public float X;
        public float Y;
        public byte Dir;
        public long Hp;
        public long HpMax;
        public byte Level;
        public byte Elem;
        public int Flags;
        public byte WeaponEnhance;
        public byte WeaponPham;
        public byte Rank;
        public ushort SizeBp = 10000;
        public string MountId = "";

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Id);
            writer.WriteByte((byte)Kind);
            writer.WriteString(TemplateId);
            writer.WriteString(Name);
            writer.WriteFloat(X);
            writer.WriteFloat(Y);
            writer.WriteByte(Dir);
            writer.WriteInt64(Hp);
            writer.WriteInt64(HpMax);
            writer.WriteByte(Level);
            writer.WriteByte(Elem);
            writer.WriteInt32(Flags);
            writer.WriteByte(WeaponEnhance);
            writer.WriteByte(WeaponPham);
            writer.WriteByte(Rank);
            writer.WriteUInt16(SizeBp);
            writer.WriteString(MountId);
        }

        public void Read(IByteReader reader)
        {
            Id = reader.ReadInt64();
            Kind = (EntityKind)reader.ReadByte();
            TemplateId = reader.ReadString();
            Name = reader.ReadString();
            X = reader.ReadFloat();
            Y = reader.ReadFloat();
            Dir = reader.ReadByte();
            Hp = reader.ReadInt64();
            HpMax = reader.ReadInt64();
            Level = reader.ReadByte();
            Elem = reader.ReadByte();
            Flags = reader.ReadInt32();
            WeaponEnhance = reader.ReadByte();
            WeaponPham = reader.ReadByte();
            Rank = reader.ReadByte();
            SizeBp = reader.ReadUInt16();
            MountId = reader.ReadString();
        }
    }
}
