using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class BossState : IMessage
    {
        public string BossId;
        public long EntityId;
        public byte Phase;
        public int HpPctBp;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(BossId);
            writer.WriteInt64(EntityId);
            writer.WriteByte(Phase);
            writer.WriteInt32(HpPctBp);
        }

        public void Read(IByteReader reader)
        {
            BossId = reader.ReadString();
            EntityId = reader.ReadInt64();
            Phase = reader.ReadByte();
            HpPctBp = reader.ReadInt32();
        }
    }
}
