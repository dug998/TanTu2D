using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class BossWarn : IMessage
    {
        public string BossId;
        public float X;
        public float Y;
        public int Sec;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(BossId);
            writer.WriteFloat(X);
            writer.WriteFloat(Y);
            writer.WriteInt32(Sec);
        }

        public void Read(IByteReader reader)
        {
            BossId = reader.ReadString();
            X = reader.ReadFloat();
            Y = reader.ReadFloat();
            Sec = reader.ReadInt32();
        }
    }
}
