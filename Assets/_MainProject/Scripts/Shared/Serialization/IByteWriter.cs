namespace Game.Shared.Serialization
{
    /// <summary>Ghi dữ liệu nhị phân little-endian cho protocol và save.</summary>
    public interface IByteWriter
    {
        void WriteByte(byte value);
        void WriteBool(bool value);
        void WriteInt16(short value);
        void WriteUInt16(ushort value);
        void WriteInt32(int value);
        void WriteUInt32(uint value);
        void WriteFloat(float value);

        /// <summary>UTF-8, tiền tố độ dài int32; null ghi -1.</summary>
        void WriteString(string value);
    }
}
