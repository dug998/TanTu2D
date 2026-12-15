using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class MobSkillWarn : IMessage
    {
        public long MobId;
        public string SkillId;
        public byte Shape;
        public float X;
        public float Y;
        public float DirX;
        public float DirY;
        public float Length;
        public float Width;
        public float Radius;
        public float AngleDeg;
        public float[] Points;
        public int WarnMs;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(MobId);
            writer.WriteString(SkillId);
            writer.WriteByte(Shape);
            writer.WriteFloat(X);
            writer.WriteFloat(Y);
            writer.WriteFloat(DirX);
            writer.WriteFloat(DirY);
            writer.WriteFloat(Length);
            writer.WriteFloat(Width);
            writer.WriteFloat(Radius);
            writer.WriteFloat(AngleDeg);
            int count = Points?.Length ?? 0;
            writer.WriteUInt16(checked((ushort)count));
            for (int i = 0; i < count; i++)
            {
                writer.WriteFloat(Points[i]);
            }
            writer.WriteInt32(WarnMs);
        }

        public void Read(IByteReader reader)
        {
            MobId = reader.ReadInt64();
            SkillId = reader.ReadString();
            Shape = reader.ReadByte();
            X = reader.ReadFloat();
            Y = reader.ReadFloat();
            DirX = reader.ReadFloat();
            DirY = reader.ReadFloat();
            Length = reader.ReadFloat();
            Width = reader.ReadFloat();
            Radius = reader.ReadFloat();
            AngleDeg = reader.ReadFloat();
            Points = new float[reader.ReadUInt16()];
            for (int i = 0; i < Points.Length; i++)
            {
                Points[i] = reader.ReadFloat();
            }
            WarnMs = reader.ReadInt32();
        }
    }
}
