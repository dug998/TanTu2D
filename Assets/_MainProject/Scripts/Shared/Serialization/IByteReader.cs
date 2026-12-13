namespace Game.Shared.Serialization
{
    /// <summary>Đọc dữ liệu nhị phân little-endian — đối xứng với IByteWriter.</summary>
    public interface IByteReader
    {
        byte ReadByte();
        bool ReadBool();
        short ReadInt16();
        ushort ReadUInt16();
        int ReadInt32();
        uint ReadUInt32();
        float ReadFloat();
        string ReadString();
    }
}
