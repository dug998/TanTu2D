using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>PHACHUONG_DO_OK S→C: {thanh_cong, level, tich_luy_bp} (file 27).</summary>
    public sealed class PhaChuongDoOk : IMessage
    {
        public bool ThanhCong;
        public byte Level;
        public int TichLuyBp;

        public void Write(IByteWriter writer)
        {
            writer.WriteBool(ThanhCong);
            writer.WriteByte(Level);
            writer.WriteInt32(TichLuyBp);
        }

        public void Read(IByteReader reader)
        {
            ThanhCong = reader.ReadBool();
            Level = reader.ReadByte();
            TichLuyBp = reader.ReadInt32();
        }
    }
}
