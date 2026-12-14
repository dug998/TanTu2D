using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>PHACHUONG_PREVIEW_OK S→C: {ti_le_goc_bp, cac_dong:[{ten,bp}], ti_le_cuoi_bp} (file 27).</summary>
    public sealed class PhaChuongPreviewOk : IMessage
    {
        public int TiLeGocBp;
        public PhaChuongLine[] CacDong = Array.Empty<PhaChuongLine>();
        public int TiLeCuoiBp;

        public void Write(IByteWriter writer)
        {
            writer.WriteInt32(TiLeGocBp);
            int count = CacDong != null ? CacDong.Length : 0;
            writer.WriteByte((byte)count);
            for (int i = 0; i < count; i++)
            {
                writer.WriteString(CacDong[i].Ten);
                writer.WriteInt32(CacDong[i].Bp);
            }

            writer.WriteInt32(TiLeCuoiBp);
        }

        public void Read(IByteReader reader)
        {
            TiLeGocBp = reader.ReadInt32();
            int count = reader.ReadByte();
            CacDong = count == 0 ? Array.Empty<PhaChuongLine>() : new PhaChuongLine[count];
            for (int i = 0; i < count; i++)
            {
                CacDong[i] = new PhaChuongLine { Ten = reader.ReadString(), Bp = reader.ReadInt32() };
            }

            TiLeCuoiBp = reader.ReadInt32();
        }
    }
}
