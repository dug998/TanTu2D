using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>CURRENCY_UPDATE S→C: cập nhật số dư linh thạch và linh thạch khóa.</summary>
    public sealed class CurrencyUpdate : IMessage
    {
        public long Lt;
        public long LtKhoa;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt64(Lt);
            writer.WriteInt64(LtKhoa);
        }

        public void Read(IByteReader reader)
        {
            Lt = reader.ReadInt64();
            LtKhoa = reader.ReadInt64();
        }
    }
}
