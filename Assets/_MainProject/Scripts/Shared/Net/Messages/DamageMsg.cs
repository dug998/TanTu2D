using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>DAMAGE S→C: một lần gây sát thương hoặc hồi máu (file 27 §3).</summary>
    public sealed class DamageMsg : IMessage
    {
        public long SrcId;
        public long DstId;
        public long Value;
        public DamageKind Kind;
        public sbyte Elem;
        public long HpAfter;
        public sbyte HitIndex;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(SrcId);
            writer.WriteInt64(DstId);
            writer.WriteInt64(Value);
            writer.WriteByte((byte)Kind);
            writer.WriteByte((byte)Elem);
            writer.WriteInt64(HpAfter);
            writer.WriteByte((byte)HitIndex);
        }

        public void Read(IByteReader reader)
        {
            SrcId = reader.ReadInt64();
            DstId = reader.ReadInt64();
            Value = reader.ReadInt64();
            Kind = (DamageKind)reader.ReadByte();
            Elem = (sbyte)reader.ReadByte();
            HpAfter = reader.ReadInt64();
            HitIndex = (sbyte)reader.ReadByte();
        }
    }
}
