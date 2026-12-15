using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Game.Server.Config;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Gm;
using Game.Server.Logging;
using Game.Server.Net;
using Game.Server.Rng;
using Game.Server.World;
using Game.Shared.Net;

namespace Game.Server
{
    /// <summary>Điểm vào server: nạp cấu hình + dữ liệu tĩnh, chạy luồng game và cổng TCP. Ctrl+C để tắt (lưu hết trước khi thoát).</summary>
    public static class Program
    {
        private const string Tag = "SERVER";

        public static async Task<int> Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ServerConfig config = ServerConfig.Load();
            ServerLog.Init(Path.Combine(config.ConfigDir, config.LogDir));
            ServerLog.Info(Tag, $"Tán Tu server · giao thức {ProtocolInfo.Version} · cấu hình {config.ConfigDir}");

            string connectionString = config.MySql.ToConnectionString();
            StaticData data;
            try
            {
                data = await StaticData.LoadAsync(connectionString);
                data.Layouts.Load(config.MapsDir);
                data.ConfigureNewbies(config);
                data.BossFirstSpawnSec = config.BossFirstSpawnSec;
            }
            catch (Exception ex)
            {
                ServerLog.Error(Tag, $"không nối được MySQL {config.MySql.Host}:{config.MySql.Port}/{config.MySql.Database} – MySQL đã chạy chưa? mật khẩu ở appsettings.Local.json", ex);
                return 1;
            }

            ServerLog.Info(Tag, $"dữ liệu tĩnh: {data.MapCount} map, {data.Items.ItemCount} vật phẩm");
            uint seed = config.RngMasterSeed != 0 ? config.RngMasterSeed : (uint)Environment.TickCount;
            var store = new PlayerStore(connectionString);
            long maxItemUid = await store.LoadMaxItemUidAsync();
            var itemUids = new ItemUidSource(maxItemUid);
            ItemUidSource.SetShared(itemUids);
            var world = new GameWorld(data, store, new RngService(seed), config.SavePositionSeconds, itemUids);
            var handler = new SessionHandler(config, data, store, world, new GmCommandHandler(world));

            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                ServerLog.Info(Tag, "đang tắt…");
                cts.Cancel();
            };

            var gameThread = new Thread(() => world.Run(cts.Token)) { Name = "game", IsBackground = false };
            gameThread.Start();
            await new TcpServer(config.Port, handler).RunAsync(cts.Token);
            gameThread.Join();
            ServerLog.Info(Tag, "đã tắt");
            return 0;
        }
    }
}
