using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>KIEP_PREVIEW_OK S→C: thông tin xem trước Thiên Kiếp (đủ đan, khả năng, hỗ trợ, số đợt, kháng lôi).</summary>
    public sealed class KiepPreviewOk : IMessage
    {
        public bool DuDan;
        public int KhaNangBp;
        public string[] HoTro = Array.Empty<string>();
        public string DanId;
        public byte SoDot;
        public int KhangLoiBp;

        public void Write(IByteWriter writer)
        {
            writer.WriteBool(DuDan);
            writer.WriteInt32(KhaNangBp);
            int count = HoTro != null ? HoTro.Length : 0;
            writer.WriteByte((byte)count);
            for (int i = 0; i < count; i++)
            {
                writer.WriteString(HoTro[i]);
            }

            writer.WriteString(DanId);
            writer.WriteByte(SoDot);
            writer.WriteInt32(KhangLoiBp);
        }

        public void Read(IByteReader reader)
        {
            DuDan = reader.ReadBool();
            KhaNangBp = reader.ReadInt32();
            int count = reader.ReadByte();
            HoTro = count == 0 ? Array.Empty<string>() : new string[count];
            for (int i = 0; i < count; i++)
            {
                HoTro[i] = reader.ReadString();
            }

            DanId = reader.ReadString();
            SoDot = reader.ReadByte();
            KhangLoiBp = reader.ReadInt32();
        }
    }
}
