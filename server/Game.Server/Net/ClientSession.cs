using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Game.Server.Db;
using Game.Server.Logging;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;

namespace Game.Server.Net
{
    /// <summary>
    /// Một kết nối TCP. Luồng đọc xử lý lệnh tuần tự; gửi đi qua hàng đợi nên gọi <see cref="Send"/> được từ mọi luồng.
    /// </summary>
    public sealed class ClientSession
    {
        private const string Tag = "PHIEN";
        private const int ReadBufferBytes = 8192;
        private const int MaxQueuedFrames = 2048;

        private static long _nextId;

        private readonly TcpClient _client;
        private readonly IPacketHandler _handler;
        private readonly Channel<byte[]> _outbox;
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
        private readonly SeqGuard _seqGuard = new SeqGuard();
        private readonly RateLimiter _rateLimiter = new RateLimiter();
        private int _closed;

        public ClientSession(TcpClient client, IPacketHandler handler)
        {
            _client = client;
            _client.NoDelay = true;
            _handler = handler;
            _outbox = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(MaxQueuedFrames)
            {
                SingleReader = true,
                FullMode = BoundedChannelFullMode.DropWrite
            });
            Id = Interlocked.Increment(ref _nextId);
            RemoteEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "?";
        }

        public long Id { get; }
        public string RemoteEndPoint { get; }

        /// <summary>Đổi trên luồng đọc của phiên (và World khi vào/ra game).</summary>
        public volatile SessionState State = SessionState.Connected;

        public AccountRecord Account { get; set; }
        public bool IsGm { get; set; }

        /// <summary>Id nhân vật đang ở trong thế giới (0 = chưa vào).</summary>
        public long PlayerId { get; set; }

        public bool IsClosed => Volatile.Read(ref _closed) != 0;

        public async Task RunAsync()
        {
            Task writer = WriteLoopAsync();
            try
            {
                await ReadLoopAsync();
            }
            catch (Exception ex) when (ex is IOException || ex is SocketException || ex is OperationCanceledException || ex is ObjectDisposedException)
            {
                // Mất kết nối / hết thời gian chờ: đóng bình thường.
            }
            catch (Exception ex)
            {
                ServerLog.Error(Tag, $"#{Id} lỗi đọc", ex);
            }
            finally
            {
                Close("hết đọc");
            }

            await writer;
        }

        public void Send(byte[] frame)
        {
            if (IsClosed)
            {
                return;
            }

            if (!_outbox.Writer.TryWrite(frame))
            {
                ServerLog.Warn(Tag, $"#{Id} hàng gửi đầy, ngắt kết nối");
                Close("hàng gửi đầy");
            }
        }

        public void Send(string op, int seq, IMessage body) => Send(PacketCodec.Encode(op, seq, NowMs(), body));

        public void SendOk(string op, int seq, IMessage body) => Send(Op.Ok(op), seq, body ?? EmptyMessage.Instance);

        public void SendError(int requestSeq, string code)
        {
            Send(Op.Error, requestSeq, new ErrorMsg { RequestSeq = requestSeq, Code = code });
        }

        public void Close(string reason)
        {
            if (Interlocked.Exchange(ref _closed, 1) != 0)
            {
                return;
            }

            State = SessionState.Closed;
            // Không xóa hàng gửi: vòng ghi gửi nốt gói còn lại (ví dụ ERROR khi bị đá) rồi mới đóng socket.
            ServerLog.Info(Tag, $"#{Id} đóng ({reason}) tài khoản={Account?.UserName ?? "-"}");
            _outbox.Writer.TryComplete();
            _cts.Cancel();
            try
            {
                _handler.OnClosed(this);
            }
            catch (Exception ex)
            {
                ServerLog.Error(Tag, $"#{Id} lỗi khi đóng", ex);
            }
        }

        public static long NowMs() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        private async Task ReadLoopAsync()
        {
            NetworkStream stream = _client.GetStream();
            var buffer = new byte[ReadBufferBytes];
            var frames = new FrameReader();
            while (!IsClosed)
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
                timeout.CancelAfter(ProtocolInfo.TimeoutMs);
                int read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), timeout.Token);
                if (read <= 0)
                {
                    return;
                }

                frames.Append(buffer, 0, read);
                while (frames.TryRead(out ByteBuffer frame))
                {
                    PacketHeader header = PacketHeader.Read(frame);
                    long now = NowMs();
                    if (!_rateLimiter.Allow(header.Op ?? "", now))
                    {
                        ServerLog.Warn(Tag, $"#{Id} quá nhanh: {header.Op}");
                        SendError(header.Seq, ErrorCode.QuaNhanh);
                        continue;
                    }

                    if (header.Op != Op.Ping && header.Op != Op.MoveInput && !_seqGuard.TryAccept(header.Seq, now))
                    {
                        continue;
                    }

                    await _handler.HandleAsync(this, header, frame);
                }
            }
        }

        private async Task WriteLoopAsync()
        {
            NetworkStream stream = _client.GetStream();
            try
            {
                await foreach (byte[] frame in _outbox.Reader.ReadAllAsync())
                {
                    await stream.WriteAsync(frame);
                }

                await stream.FlushAsync();
            }
            catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException)
            {
                Close("lỗi ghi");
            }
            finally
            {
                _client.Close();
            }
        }
    }
}
