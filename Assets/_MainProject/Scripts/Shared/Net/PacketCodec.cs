using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net
{
    /// <summary>Đóng gói thành khung TCP: [int32 độ dài][header][body].</summary>
    public static class PacketCodec
    {
        private const int LengthPrefixBytes = 4;

        /// <summary>Trả mảng byte sẵn sàng gửi qua socket (đã có tiền tố độ dài).</summary>
        public static byte[] Encode(string op, int seq, long t, IMessage body)
        {
            var buffer = new ByteBuffer();
            buffer.WriteInt32(0);
            new PacketHeader(op, seq, t).Write(buffer);
            body?.Write(buffer);

            byte[] frame = buffer.ToArray();
            int payloadLength = frame.Length - LengthPrefixBytes;
            if (payloadLength > ProtocolInfo.MaxFrameBytes)
            {
                throw new InvalidOperationException($"Gói {op} quá lớn: {payloadLength} byte.");
            }

            frame[0] = (byte)payloadLength;
            frame[1] = (byte)(payloadLength >> 8);
            frame[2] = (byte)(payloadLength >> 16);
            frame[3] = (byte)(payloadLength >> 24);
            return frame;
        }

        /// <summary>Đọc body kiểu T từ reader đã qua header.</summary>
        public static T ReadBody<T>(IByteReader reader) where T : IMessage, new()
        {
            var message = new T();
            message.Read(reader);
            return message;
        }
    }
}
