using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class MobSkillHit : IMessage
    {
        public long MobId;
        public string SkillId;
        public bool Interrupted;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(MobId);
            writer.WriteString(SkillId);
            writer.WriteBool(Interrupted);
        }

        public void Read(IByteReader reader)
        {
            MobId = reader.ReadInt64();
            SkillId = reader.ReadString();
            Interrupted = reader.ReadBool();
        }
    }
}
