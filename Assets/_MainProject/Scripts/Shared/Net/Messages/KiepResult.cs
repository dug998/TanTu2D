using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>KIEP_RESULT S→C: kết quả sau một đợt Thiên Kiếp hoặc kết thúc độ kiếp.</summary>
    public sealed class KiepResult : IMessage
    {
        public byte Wave;
        public long[] Hits = Array.Empty<long>();
        public long HpAfter;
        public string Log;
        public bool Finished;
        public bool Success;
        public byte Blocked;

        public void Write(IByteWriter writer)
        {
            writer.WriteByte(Wave);
            int count = Hits != null ? Hits.Length : 0;
            writer.WriteByte((byte)count);
            for (int i = 0; i < count; i++)
            {
                writer.WriteInt64(Hits[i]);
            }

            writer.WriteInt64(HpAfter);
            writer.WriteString(Log);
            writer.WriteBool(Finished);
            writer.WriteBool(Success);
            writer.WriteByte(Blocked);
        }

        public void Read(IByteReader reader)
        {
            Wave = reader.ReadByte();
            int count = reader.ReadByte();
            Hits = count == 0 ? Array.Empty<long>() : new long[count];
            for (int i = 0; i < count; i++)
            {
                Hits[i] = reader.ReadInt64();
            }

            HpAfter = reader.ReadInt64();
            Log = reader.ReadString();
            Finished = reader.ReadBool();
            Success = reader.ReadBool();
            Blocked = reader.ReadByte();
        }
    }
}
