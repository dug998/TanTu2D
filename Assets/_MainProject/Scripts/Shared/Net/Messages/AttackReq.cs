using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ATTACK C→S: đánh thường vào mục tiêu.</summary>
    public sealed class AttackReq : IMessage
    {
        public long TargetId;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(TargetId);
        }

        public void Read(IByteReader reader)
        {
            TargetId = reader.ReadInt64();
        }
    }
}
