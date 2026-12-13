using System.IO;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using Xunit;

namespace Game.Tests
{
    public class FrameReaderTests
    {
        [Fact]
        public void SplitsFrames_DeliveredOneByteAtATime()
        {
            byte[] a = PacketCodec.Encode(Op.Ping, 1, 0, new PingMsg { ClientTime = 1 });
            byte[] b = PacketCodec.Encode(Op.Ping, 2, 0, new PingMsg { ClientTime = 2 });
            var reader = new FrameReader();
            int frames = 0;
            foreach (byte[] packet in new[] { a, b })
            {
                for (int i = 0; i < packet.Length; i++)
                {
                    reader.Append(packet, i, 1);
                    while (reader.TryRead(out ByteBuffer frame))
                    {
                        frames++;
                        Assert.Equal(frames, PacketHeader.Read(frame).Seq);
                    }
                }
            }

            Assert.Equal(2, frames);
        }

        [Fact]
        public void SplitsFrames_DeliveredTogether()
        {
            byte[] a = PacketCodec.Encode(Op.Hello, 1, 0, new HelloReq { ClientVersion = "x" });
            byte[] b = PacketCodec.Encode(Op.Login, 2, 0, LoginReq.FromCredentials("u", "pppp"));
            var joined = new byte[a.Length + b.Length];
            a.CopyTo(joined, 0);
            b.CopyTo(joined, a.Length);
            var reader = new FrameReader();
            reader.Append(joined, 0, joined.Length);
            Assert.True(reader.TryRead(out ByteBuffer first));
            Assert.Equal(Op.Hello, PacketHeader.Read(first).Op);
            Assert.True(reader.TryRead(out ByteBuffer second));
            Assert.Equal(Op.Login, PacketHeader.Read(second).Op);
            Assert.False(reader.TryRead(out _));
        }

        [Fact]
        public void RejectsOversizedLength()
        {
            var reader = new FrameReader();
            byte[] bad = { 0xFF, 0xFF, 0xFF, 0x7F };
            reader.Append(bad, 0, bad.Length);
            Assert.Throws<InvalidDataException>(() => reader.TryRead(out _));
        }

        [Fact]
        public void TruncatedBody_ThrowsOnRead()
        {
            byte[] frame = PacketCodec.Encode(Op.CharEnter, 1, 0, EmptyMessage.Instance);
            var reader = new FrameReader();
            reader.Append(frame, 0, frame.Length);
            Assert.True(reader.TryRead(out ByteBuffer payload));
            PacketHeader.Read(payload);
            Assert.Throws<EndOfStreamException>(() => PacketCodec.ReadBody<CharEnterReq>(payload));
        }
    }
}
