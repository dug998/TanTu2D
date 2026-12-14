using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>CAST_OK S→C: xác nhận xuất chiêu thành công kèm thời gian hồi chiêu và linh lực.</summary>
    public sealed class CastOk : IMessage
    {
        public int Seq;
        public string SkillId;
        public int CdMs;
        public long Mp;
        public long MpMax;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt32(Seq);
            writer.WriteString(SkillId);
            writer.WriteInt32(CdMs);
            writer.WriteInt64(Mp);
            writer.WriteInt64(MpMax);
        }

        public void Read(IByteReader reader)
        {
            Seq = reader.ReadInt32();
            SkillId = reader.ReadString();
            CdMs = reader.ReadInt32();
            Mp = reader.ReadInt64();
            MpMax = reader.ReadInt64();
        }
    }
}
