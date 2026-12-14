using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ENHANCE_OK S→C: kết quả cường hóa trang bị.</summary>
    public sealed class EnhanceOk : IMessage
    {
        public long Uid;
        public bool Success;
        public byte Level;
        public int AccumBp;
        public int RateBp;
        public long FeePaid;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Uid);
            writer.WriteBool(Success);
            writer.WriteByte(Level);
            writer.WriteInt32(AccumBp);
            writer.WriteInt32(RateBp);
            writer.WriteInt64(FeePaid);
        }

        public void Read(IByteReader reader)
        {
            Uid = reader.ReadInt64();
            Success = reader.ReadBool();
            Level = reader.ReadByte();
            AccumBp = reader.ReadInt32();
            RateBp = reader.ReadInt32();
            FeePaid = reader.ReadInt64();
        }
    }
}
