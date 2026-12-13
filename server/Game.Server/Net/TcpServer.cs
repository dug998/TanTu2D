using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Game.Server.Logging;

namespace Game.Server.Net
{
    /// <summary>Nhận kết nối TCP, mỗi kết nối một <see cref="ClientSession"/> chạy bất đồng bộ.</summary>
    public sealed class TcpServer
    {
        private const string Tag = "TCP";

        private readonly int _port;
        private readonly IPacketHandler _handler;

        public TcpServer(int port, IPacketHandler handler)
        {
            _port = port;
            _handler = handler;
        }

        public async Task RunAsync(CancellationToken token)
        {
            var listener = new TcpListener(IPAddress.Any, _port);
            listener.Start();
            ServerLog.Info(Tag, $"nghe cổng {_port}");
            try
            {
                while (!token.IsCancellationRequested)
                {
                    TcpClient client = await listener.AcceptTcpClientAsync(token);
                    var session = new ClientSession(client, _handler);
                    ServerLog.Info(Tag, $"#{session.Id} kết nối từ {session.RemoteEndPoint}");
                    _ = Task.Run(session.RunAsync, CancellationToken.None);
                }
            }
            catch (OperationCanceledException)
            {
                // Tắt server.
            }
            catch (Exception ex)
            {
                ServerLog.Error(Tag, "lỗi nhận kết nối", ex);
                throw;
            }
            finally
            {
                listener.Stop();
            }
        }
    }
}
