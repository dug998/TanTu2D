using System;
using System.IO;
using Game.Shared.Serialization;

namespace Game.Shared.Net
{
    /// <summary>
    /// Gom byte nhận từ socket (có thể đứt khúc bất kỳ chỗ nào) và tách thành từng khung hoàn chỉnh.
    /// Không an toàn đa luồng: mỗi kết nối một instance, chỉ luồng đọc dùng.
    /// </summary>
    public sealed class FrameReader
    {
        private const int LengthPrefixBytes = 4;

        private byte[] _pending = new byte[8192];
        private int _count;

        public void Append(byte[] data, int offset, int length)
        {
            if (_count + length > _pending.Length)
            {
                int newSize = _pending.Length;
                while (newSize < _count + length)
                {
                    newSize *= 2;
                }

                Array.Resize(ref _pending, newSize);
            }

            Buffer.BlockCopy(data, offset, _pending, _count, length);
            _count += length;
        }

        /// <summary>Lấy một khung nếu đủ byte. Khung trả về là ByteBuffer đặt con trỏ ở đầu header.</summary>
        public bool TryRead(out ByteBuffer frame)
        {
            frame = null;
            if (_count < LengthPrefixBytes)
            {
                return false;
            }

            int length = _pending[0] | (_pending[1] << 8) | (_pending[2] << 16) | (_pending[3] << 24);
            if (length < 0 || length > ProtocolInfo.MaxFrameBytes)
            {
                throw new InvalidDataException($"Độ dài khung không hợp lệ: {length}.");
            }

            int total = LengthPrefixBytes + length;
            if (_count < total)
            {
                return false;
            }

            var payload = new byte[length];
            Buffer.BlockCopy(_pending, LengthPrefixBytes, payload, 0, length);
            Buffer.BlockCopy(_pending, total, _pending, 0, _count - total);
            _count -= total;

            frame = new ByteBuffer(length);
            frame.Load(payload);
            return true;
        }
    }
}
