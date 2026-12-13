using Game.Shared.Serialization;

namespace Game.Shared.Net
{
    /// <summary>Vỏ gói tin (file 27 §1): op, seq, t. Body đọc tiếp từ cùng reader.</summary>
    public struct PacketHeader
    {
        public string Op;
        public int Seq;
        public long T;

        public PacketHeader(string op, int seq, long t)
        {
            Op = op;
            Seq = seq;
            T = t;
        }

        public void Write(IByteWriter writer)
        {
            writer.WriteString(Op);
            writer.WriteInt32(Seq);
            writer.WriteInt64(T);
        }

        public static PacketHeader Read(IByteReader reader)
        {
            string op = reader.ReadString();
            int seq = reader.ReadInt32();
            long t = reader.ReadInt64();
            return new PacketHeader(op, seq, t);
        }
    }
}
