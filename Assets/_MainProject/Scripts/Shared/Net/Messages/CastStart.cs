using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>CAST_START S→C: phát cho mọi người trong bản đồ khi một thực thể bắt đầu xuất chiêu.</summary>
    public sealed class CastStart : IMessage
    {
        public long CasterId;
        public string SkillId;
        public long TargetId;
        public float FromX;
        public float FromY;
        public float ToX;
        public float ToY;
        public float DirX;
        public float DirY;
        public int CastMs;
        public int HitDelayMs;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(CasterId);
            writer.WriteString(SkillId);
            writer.WriteInt64(TargetId);
            writer.WriteFloat(FromX);
            writer.WriteFloat(FromY);
            writer.WriteFloat(ToX);
            writer.WriteFloat(ToY);
            writer.WriteFloat(DirX);
            writer.WriteFloat(DirY);
            writer.WriteInt32(CastMs);
            writer.WriteInt32(HitDelayMs);
        }

        public void Read(IByteReader reader)
        {
            CasterId = reader.ReadInt64();
            SkillId = reader.ReadString();
            TargetId = reader.ReadInt64();
            FromX = reader.ReadFloat();
            FromY = reader.ReadFloat();
            ToX = reader.ReadFloat();
            ToY = reader.ReadFloat();
            DirX = reader.ReadFloat();
            DirY = reader.ReadFloat();
            CastMs = reader.ReadInt32();
            HitDelayMs = reader.ReadInt32();
        }
    }
}
