using System;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;

namespace Game.Bot
{
    /// <summary>Client TCP tối giản: gửi lệnh, chờ đúng phản hồi theo seq, gom sự kiện server đẩy.</summary>
    public sealed class BotClient : IDisposable
    {
        private const int ResponseTimeoutMs = 5000;

        private readonly TcpClient _tcp = new TcpClient();
        private readonly ConcurrentDictionary<int, TaskCompletionSource<(PacketHeader, ByteBuffer)>> _waiting =
            new ConcurrentDictionary<int, TaskCompletionSource<(PacketHeader, ByteBuffer)>>();
        private NetworkStream _stream;
        private int _seq;

        public event Action<PacketHeader, ByteBuffer> EventReceived;

        public async Task ConnectAsync(string host, int port)
        {
            await _tcp.ConnectAsync(host, port);
            _tcp.NoDelay = true;
            _stream = _tcp.GetStream();
            _ = Task.Run(ReadLoopAsync);
        }

        /// <summary>Gửi lệnh, trả (header, body) của phản hồi cùng seq: &lt;OP&gt;_OK hoặc ERROR.</summary>
        public async Task<(PacketHeader Header, ByteBuffer Body)> RequestAsync(string op, IMessage body)
        {
            int seq = Interlocked.Increment(ref _seq);
            var tcs = new TaskCompletionSource<(PacketHeader, ByteBuffer)>(TaskCreationOptions.RunContinuationsAsynchronously);
            _waiting[seq] = tcs;
            await SendAsync(op, seq, body);
            Task done = await Task.WhenAny(tcs.Task, Task.Delay(ResponseTimeoutMs));
            _waiting.TryRemove(seq, out _);
            if (done != tcs.Task)
            {
                throw new TimeoutException($"Không có phản hồi cho {op} (seq {seq}).");
            }

            return await tcs.Task;
        }

        public Task SendAsync(string op, IMessage body) => SendAsync(op, Interlocked.Increment(ref _seq), body);

        public void Dispose()
        {
            _tcp.Dispose();
        }

        private async Task SendAsync(string op, int seq, IMessage body)
        {
            byte[] frame = PacketCodec.Encode(op, seq, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), body);
            await _stream.WriteAsync(frame);
        }

        private async Task ReadLoopAsync()
        {
            var buffer = new byte[8192];
            var frames = new FrameReader();
            try
            {
                while (true)
                {
                    int read = await _stream.ReadAsync(buffer);
                    if (read <= 0)
                    {
                        return;
                    }

                    frames.Append(buffer, 0, read);
                    while (frames.TryRead(out ByteBuffer frame))
                    {
                        PacketHeader header = PacketHeader.Read(frame);
                        bool isReply = header.Seq != 0 && _waiting.TryGetValue(header.Seq, out var tcs);
                        if (isReply && (header.Op == Op.Error || header.Op.EndsWith(Op.OkSuffix) || header.Op == Op.EnterOk))
                        {
                            _waiting[header.Seq].TrySetResult((header, frame));
                        }
                        else
                        {
                            EventReceived?.Invoke(header, frame);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is System.IO.IOException || ex is ObjectDisposedException)
            {
                // Đóng kết nối.
            }
        }
    }
}
