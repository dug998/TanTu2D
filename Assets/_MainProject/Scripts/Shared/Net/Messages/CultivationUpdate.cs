using Game.Shared.Cultivation;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>
    /// CULTIVATION_UPDATE S→C (file 27): level, tu_vi, tich_tru, tuoi, block.
    /// Thêm cuối (TU_QUYET 14/12): tu_vi_can (thanh đầy), realm_id, tich_luy_bp, tran (tu vi vừa tràn).
    /// </summary>
    public sealed class CultivationUpdate : IMessage
    {
        public byte Level;
        public long TuVi;
        public long TichTru;
        public int Tuoi;
        public CultivationBlock Block;
        public long TuViCan;
        public string RealmId;
        public int TichLuyBp;
        public long Tran;

        public void Write(IByteWriter writer)
        {
            writer.WriteByte(Level);
            writer.WriteInt64(TuVi);
            writer.WriteInt64(TichTru);
            writer.WriteInt32(Tuoi);
            writer.WriteByte((byte)Block);
            writer.WriteInt64(TuViCan);
            writer.WriteString(RealmId);
            writer.WriteInt32(TichLuyBp);
            writer.WriteInt64(Tran);
        }

        public void Read(IByteReader reader)
        {
            Level = reader.ReadByte();
            TuVi = reader.ReadInt64();
            TichTru = reader.ReadInt64();
            Tuoi = reader.ReadInt32();
            Block = (CultivationBlock)reader.ReadByte();
            TuViCan = reader.ReadInt64();
            RealmId = reader.ReadString();
            TichLuyBp = reader.ReadInt32();
            Tran = reader.ReadInt64();
        }
    }
}
