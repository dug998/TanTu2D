namespace Game.Shared.Serialization
{
    /// <summary>Ghi/đọc số nguyên 64 bit (tiền, tu vi — GDD 00 §5.3) bằng 2 lần Int32 (thấp trước, cao sau).</summary>
    public static class Int64Codec
    {
        public static void WriteInt64(this IByteWriter writer, long value)
        {
            writer.WriteInt32((int)value);
            writer.WriteInt32((int)(value >> 32));
        }

        public static long ReadInt64(this IByteReader reader)
        {
            long low = (uint)reader.ReadInt32();
            long high = reader.ReadInt32();
            return low | (high << 32);
        }
    }
}
