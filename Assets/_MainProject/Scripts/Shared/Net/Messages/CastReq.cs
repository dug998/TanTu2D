using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>CAST C→S: yêu cầu xuất chiêu thức.</summary>
    public sealed class CastReq : IMessage
    {
        public string SkillId;
        public long TargetId;
        public float X;
        public float Y;
        public int Seq;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(SkillId);
            writer.WriteInt64(TargetId);
            writer.WriteFloat(X);
            writer.WriteFloat(Y);
            writer.WriteInt32(Seq);
        }

        public void Read(IByteReader reader)
        {
            SkillId = reader.ReadString();
            TargetId = reader.ReadInt64();
            X = reader.ReadFloat();
            Y = reader.ReadFloat();
            Seq = reader.ReadInt32();
        }
    }
}
