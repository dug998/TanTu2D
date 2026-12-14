using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using GameUp.Core;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using UnityEngine;

namespace Game.Client.Net
{
    /// <summary>
    /// Socket TCP tới server (file 27). Đọc/ghi trên luồng riêng; mọi sự kiện và callback chạy trên luồng chính trong Update.
    /// Lệnh gửi qua <see cref="Request"/> nhận đúng một phản hồi (&lt;OP&gt;_OK / ENTER_OK / ERROR) khớp theo seq.
    /// </summary>
    public sealed class NetClient : MonoSingleton<NetClient>
    {
        private const string Tag = "Net";
        private const int ConnectTimeoutMs = 5000;

        private readonly ConcurrentQueue<NetEvent> _events = new ConcurrentQueue<NetEvent>();
        private readonly Dictionary<int, Action<PacketHeader, ByteBuffer>> _pending = new Dictionary<int, Action<PacketHeader, ByteBuffer>>();
        private BlockingCollection<byte[]> _sendQueue;
        private TcpClient _tcp;
        private int _generation;
        private int _seq;
        private float _lastReceiveAt;
        private float _nextPingAt;

        protected override bool IsPersistent => true;

        public NetState State { get; private set; } = NetState.Disconnected;

        /// <summary>Độ trễ khứ hồi đo bằng PING (ms); -1 khi chưa đo.</summary>
        public int PingMs { get; private set; } = -1;

        public event Action Connected;
        public event Action<string> Disconnected;

        /// <summary>Gói server tự đẩy (ENTITY_*, NOTICE…) hoặc phản hồi không ai chờ.</summary>
        public event Action<PacketHeader, ByteBuffer> PacketReceived
        {
            add => _packetListeners.Add(value);
            remove => _packetListeners.Remove(value);
        }

        private readonly List<Action<PacketHeader, ByteBuffer>> _packetListeners = new List<Action<PacketHeader, ByteBuffer>>();

        public void Connect(string host, int port)
        {
            if (State != NetState.Disconnected)
            {
                return;
            }

            State = NetState.Connecting;
            int generation = ++_generation;
            var tcp = new TcpClient { NoDelay = true };
            var sendQueue = new BlockingCollection<byte[]>();
            _tcp = tcp;
            _sendQueue = sendQueue;
            var thread = new Thread(() => RunConnection(tcp, sendQueue, host, port, generation)) { IsBackground = true, Name = "net-read" };
            thread.Start();
        }

        public void Disconnect(string reason)
        {
            if (State == NetState.Disconnected)
            {
                return;
            }

            _generation++;
            CloseSocket();
            State = NetState.Disconnected;
            _pending.Clear();
            GULogger.Log(Tag, $"ngắt kết nối: {reason}");
            Disconnected?.Invoke(reason);
        }

        /// <summary>Gửi lệnh; onReply (có thể null) nhận phản hồi cùng seq trên luồng chính. Trả seq.</summary>
        public int Request(string op, IMessage body, Action<PacketHeader, ByteBuffer> onReply)
        {
            if (State != NetState.Connected || _sendQueue == null)
            {
                return 0;
            }

            int seq = ++_seq;
            if (onReply != null)
            {
                _pending[seq] = onReply;
            }

            long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            _sendQueue.Add(PacketCodec.Encode(op, seq, now, body ?? EmptyMessage.Instance));
            return seq;
        }

        private void Update()
        {
            while (_events.TryDequeue(out NetEvent e))
            {
                if (e.Generation != _generation)
                {
                    continue;
                }

                HandleEvent(e);
            }

            if (State != NetState.Connected)
            {
                return;
            }

            float now = Time.unscaledTime;
            if (now - _lastReceiveAt > ProtocolInfo.TimeoutMs / 1000f)
            {
                Disconnect("hết thời gian chờ");
                return;
            }

            if (now >= _nextPingAt)
            {
                _nextPingAt = now + ProtocolInfo.PingIntervalMs / 1000f;
                long sentAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                Request(Op.Ping, new PingMsg { ClientTime = sentAt }, OnPong);
            }
        }

        private void OnDestroy()
        {
            _generation++;
            CloseSocket();
        }

        private void HandleEvent(NetEvent e)
        {
            switch (e.Kind)
            {
                case NetEventKind.Connected:
                    State = NetState.Connected;
                    _lastReceiveAt = Time.unscaledTime;
                    _nextPingAt = Time.unscaledTime + ProtocolInfo.PingIntervalMs / 1000f;
                    GULogger.Log(Tag, "đã kết nối");
                    Connected?.Invoke();
                    break;
                case NetEventKind.Disconnected:
                    Disconnect(e.Reason);
                    break;
                case NetEventKind.Packet:
                    _lastReceiveAt = Time.unscaledTime;
                    DispatchPacket(e.Header, e.Body);
                    break;
            }
        }

        private void DispatchPacket(PacketHeader header, ByteBuffer body)
        {
            bool isReply = header.Op == Op.Error || header.Op == Op.EnterOk || header.Op.EndsWith(Op.OkSuffix, StringComparison.Ordinal);
            if (isReply && header.Seq != 0 && _pending.TryGetValue(header.Seq, out Action<PacketHeader, ByteBuffer> callback))
            {
                _pending.Remove(header.Seq);
                callback(header, body);
                return;
            }

            // Nhiều nơi nghe cùng một gói (vd ERROR: GameSession + WorldView): đưa con trỏ đọc về đầu cho từng nơi.
            // Duyệt ngược để nơi nghe tự gỡ mình trong lúc xử lý không làm lệch chỉ số.
            int bodyStart = body.Position;
            for (int i = _packetListeners.Count - 1; i >= 0; i--)
            {
                if (i >= _packetListeners.Count)
                {
                    continue;
                }

                body.SeekRead(bodyStart);
                _packetListeners[i](header, body);
            }
        }

        private void OnPong(PacketHeader header, ByteBuffer body)
        {
            if (header.Op != Op.Ok(Op.Ping))
            {
                return;
            }

            long sentAt = PacketCodec.ReadBody<PingMsg>(body).ClientTime;
            PingMs = (int)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - sentAt);
        }

        private void CloseSocket()
        {
            _sendQueue?.CompleteAdding();
            try
            {
                _tcp?.Close();
            }
            catch (ObjectDisposedException)
            {
                // Đã đóng.
            }

            _tcp = null;
            _sendQueue = null;
        }

        private void RunConnection(TcpClient tcp, BlockingCollection<byte[]> sendQueue, string host, int port, int generation)
        {
            string reason = "server đóng kết nối";
            try
            {
                if (!tcp.ConnectAsync(host, port).Wait(ConnectTimeoutMs))
                {
                    throw new SocketException((int)SocketError.TimedOut);
                }

                NetworkStream stream = tcp.GetStream();
                var writer = new Thread(() => RunWriter(stream, sendQueue)) { IsBackground = true, Name = "net-write" };
                writer.Start();
                _events.Enqueue(new NetEvent(NetEventKind.Connected, generation, default, null, null));

                var buffer = new byte[8192];
                var frames = new FrameReader();
                while (true)
                {
                    int read = stream.Read(buffer, 0, buffer.Length);
                    if (read <= 0)
                    {
                        break;
                    }

                    frames.Append(buffer, 0, read);
                    while (frames.TryRead(out ByteBuffer frame))
                    {
                        PacketHeader header = PacketHeader.Read(frame);
                        _events.Enqueue(new NetEvent(NetEventKind.Packet, generation, header, frame, null));
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException || ex is AggregateException || ex is InvalidDataException)
            {
                reason = ex is AggregateException agg && agg.InnerException != null ? agg.InnerException.Message : ex.Message;
            }

            _events.Enqueue(new NetEvent(NetEventKind.Disconnected, generation, default, null, reason));
        }

        private static void RunWriter(NetworkStream stream, BlockingCollection<byte[]> sendQueue)
        {
            try
            {
                foreach (byte[] frame in sendQueue.GetConsumingEnumerable())
                {
                    stream.Write(frame, 0, frame.Length);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is InvalidOperationException)
            {
                // Luồng đọc sẽ báo mất kết nối.
            }
        }
    }
}
