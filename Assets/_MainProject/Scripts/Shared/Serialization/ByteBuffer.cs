using System;
using System.IO;
using System.Text;

namespace Game.Shared.Serialization
{
    /// <summary>
    /// Buffer nhị phân tái sử dụng được (ghi rồi đọc lại). Little-endian cố định, không phụ thuộc
    /// endianness của máy. Không alloc khi ghi số; chỉ mở rộng mảng khi thiếu chỗ.
    /// </summary>
    public sealed class ByteBuffer : IByteWriter, IByteReader
    {
        private const int NullStringLength = -1;

        private byte[] _data;
        private int _length;
        private int _position;

        public ByteBuffer(int capacity = 256)
        {
            _data = new byte[Math.Max(16, capacity)];
        }

        public int Length => _length;

        public int Position => _position;

        public int Remaining => _length - _position;

        /// <summary>Xoá nội dung để ghi lại từ đầu.</summary>
        public void Clear()
        {
            _length = 0;
            _position = 0;
        }

        /// <summary>Đưa con trỏ đọc về đầu, giữ nguyên nội dung đã ghi.</summary>
        public void ResetRead()
        {
            _position = 0;
        }

        /// <summary>Đưa con trỏ đọc về vị trí đã ghi nhớ trước đó (vd đầu phần thân gói, sau phần đầu gói).</summary>
        public void SeekRead(int position)
        {
            if (position < 0 || position > _length)
            {
                throw new ArgumentOutOfRangeException(nameof(position));
            }

            _position = position;
        }

        /// <summary>Thay nội dung bằng bản sao của source và đưa con trỏ đọc về đầu.</summary>
        public void Load(byte[] source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            Clear();
            EnsureCapacity(source.Length);
            Buffer.BlockCopy(source, 0, _data, 0, source.Length);
            _length = source.Length;
        }

        public byte[] ToArray()
        {
            var copy = new byte[_length];
            Buffer.BlockCopy(_data, 0, copy, 0, _length);
            return copy;
        }

        public void WriteByte(byte value)
        {
            EnsureCapacity(1);
            _data[_length++] = value;
        }

        public void WriteBool(bool value) => WriteByte(value ? (byte)1 : (byte)0);

        public void WriteInt16(short value) => WriteUInt16((ushort)value);

        public void WriteUInt16(ushort value)
        {
            EnsureCapacity(2);
            _data[_length++] = (byte)value;
            _data[_length++] = (byte)(value >> 8);
        }

        public void WriteInt32(int value) => WriteUInt32((uint)value);

        public void WriteUInt32(uint value)
        {
            EnsureCapacity(4);
            _data[_length++] = (byte)value;
            _data[_length++] = (byte)(value >> 8);
            _data[_length++] = (byte)(value >> 16);
            _data[_length++] = (byte)(value >> 24);
        }

        public void WriteFloat(float value) => WriteInt32(BitConverter.SingleToInt32Bits(value));

        public void WriteString(string value)
        {
            if (value == null)
            {
                WriteInt32(NullStringLength);
                return;
            }

            int byteCount = Encoding.UTF8.GetByteCount(value);
            WriteInt32(byteCount);
            EnsureCapacity(byteCount);
            Encoding.UTF8.GetBytes(value, 0, value.Length, _data, _length);
            _length += byteCount;
        }

        public byte ReadByte()
        {
            RequireReadable(1);
            return _data[_position++];
        }

        public bool ReadBool() => ReadByte() != 0;

        public short ReadInt16() => (short)ReadUInt16();

        public ushort ReadUInt16()
        {
            RequireReadable(2);
            int value = _data[_position] | (_data[_position + 1] << 8);
            _position += 2;
            return (ushort)value;
        }

        public int ReadInt32() => (int)ReadUInt32();

        public uint ReadUInt32()
        {
            RequireReadable(4);
            uint value = _data[_position]
                         | ((uint)_data[_position + 1] << 8)
                         | ((uint)_data[_position + 2] << 16)
                         | ((uint)_data[_position + 3] << 24);
            _position += 4;
            return value;
        }

        public float ReadFloat() => BitConverter.Int32BitsToSingle(ReadInt32());

        public string ReadString()
        {
            int byteCount = ReadInt32();
            if (byteCount == NullStringLength)
            {
                return null;
            }

            if (byteCount < 0)
            {
                throw new InvalidDataException($"Độ dài chuỗi không hợp lệ: {byteCount}.");
            }

            RequireReadable(byteCount);
            string value = Encoding.UTF8.GetString(_data, _position, byteCount);
            _position += byteCount;
            return value;
        }

        private void EnsureCapacity(int extraBytes)
        {
            int required = _length + extraBytes;
            if (required <= _data.Length)
            {
                return;
            }

            int newSize = _data.Length * 2;
            while (newSize < required)
            {
                newSize *= 2;
            }

            Array.Resize(ref _data, newSize);
        }

        private void RequireReadable(int byteCount)
        {
            if (Remaining < byteCount)
            {
                throw new EndOfStreamException(
                    $"Cần đọc {byteCount} byte nhưng chỉ còn {Remaining} (vị trí {_position}/{_length}).");
            }
        }
    }
}
