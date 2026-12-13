using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;

namespace Game.Bot
{
    /// <summary>
    /// Bot thử server. Dùng: dotnet run --project server/Game.Bot -- &lt;tài khoản&gt; &lt;tên nhân vật&gt; [giây=10] [host=127.0.0.1] [--can-thay-nguoi]
    /// Đăng nhập (tự tạo tài khoản, mật khẩu = "bot123"), tạo nhân vật nếu chưa có, vào game, đổi hướng mỗi giây.
    /// Mã thoát 0 = đạt; 2 = có --can-thay-nguoi mà không thấy người khác đi lại; 3 = mất kết nối.
    /// --kiem-loi: chạy test chấp nhận giao thức (ProtocolChecks).
    /// </summary>
    public static class Program
    {
        private const string Password = "bot123";

        public static async Task<int> Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            if (Array.IndexOf(args, "--kiem-loi") >= 0)
            {
                return await new ProtocolChecks("127.0.0.1").RunAsync();
            }

            try
            {
                return await RunWalkerAsync(args);
            }
            catch (System.IO.IOException)
            {
                Console.WriteLine("Mất kết nối với server.");
                return 3;
            }
        }

        private static async Task<int> RunWalkerAsync(string[] args)
        {
            string user = args.Length > 0 ? args[0] : "bot1";
            string charName = args.Length > 1 ? args[1] : "Bot1";
            int seconds = args.Length > 2 && int.TryParse(args[2], out int s) ? s : 10;
            string host = args.Length > 3 && !args[3].StartsWith("--") ? args[3] : "127.0.0.1";
            bool needOthers = Array.IndexOf(args, "--can-thay-nguoi") >= 0;

            using var client = new BotClient();
            var seenOthers = new HashSet<long>();
            var movedOthers = new HashSet<long>();
            long myId = 0;
            int myMoves = 0;
            client.EventReceived += (header, body) =>
            {
                switch (header.Op)
                {
                    case Op.EntitySpawn:
                        EntityView view = PacketCodec.ReadBody<EntitySpawn>(body).Entity;
                        seenOthers.Add(view.Id);
                        Log(charName, $"thấy {view.Name} (#{view.Id}) ở ({view.X:0.#},{view.Y:0.#})");
                        break;
                    case Op.EntityMove:
                        EntityMove move = PacketCodec.ReadBody<EntityMove>(body);
                        if (move.EntityId == myId)
                        {
                            myMoves++;
                        }
                        else
                        {
                            movedOthers.Add(move.EntityId);
                        }

                        break;
                    case Op.EntityDespawn:
                        Log(charName, $"#{PacketCodec.ReadBody<EntityDespawn>(body).EntityId} rời đi");
                        break;
                    case Op.Error:
                        Log(charName, $"ERROR {PacketCodec.ReadBody<ErrorMsg>(body).Code}");
                        break;
                }
            };

            await client.ConnectAsync(host, ProtocolInfo.DefaultPort);
            Expect(await client.RequestAsync(Op.Hello, new HelloReq { ClientVersion = ProtocolInfo.Version, DeviceId = "bot", Lang = "vi" }), Op.Hello);
            Expect(await client.RequestAsync(Op.Login, LoginReq.FromCredentials(user, Password)), Op.Login);

            var list = PacketCodec.ReadBody<CharListOk>(Expect(await client.RequestAsync(Op.CharList, EmptyMessage.Instance), Op.CharList));
            CharBrief brief = list.Chars.Find(c => c.Name == charName);
            if (brief == null)
            {
                var create = new CharCreateReq { Name = charName, Gender = Gender.M, HairColor = 1 };
                brief = PacketCodec.ReadBody<CharBrief>(Expect(await client.RequestAsync(Op.CharCreate, create), Op.CharCreate));
                Log(charName, $"tạo nhân vật #{brief.Id}");
            }

            var enter = PacketCodec.ReadBody<EnterOk>(Expect(await client.RequestAsync(Op.CharEnter, new CharEnterReq { CharId = brief.Id }), Op.EnterOk));
            myId = enter.Player.Id;
            Log(charName, $"vào {enter.Map.MapId} ({enter.Map.X:0.#},{enter.Map.Y:0.#}) tốc {enter.Player.SpeedTilesPerSec} ô/giây");

            var random = new Random(charName.GetHashCode());
            for (int i = 0; i < seconds; i++)
            {
                await client.SendAsync(Op.MoveInput, new MoveInputReq { Dir = (byte)random.Next(0, MoveDir.Count) });
                await Task.Delay(1000);
            }

            await client.SendAsync(Op.MoveInput, new MoveInputReq { Dir = MoveDir.Stop });
            var pong = PacketCodec.ReadBody<PingMsg>(Expect(await client.RequestAsync(Op.Ping, new PingMsg { ClientTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() }), Op.Ping));
            long rtt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - pong.ClientTime;
            Log(charName, $"KẾT QUẢ: ENTITY_MOVE của mình {myMoves} · thấy {seenOthers.Count} người · {movedOthers.Count} người đi lại · ping {rtt} ms");
            return needOthers && movedOthers.Count == 0 ? 2 : 0;
        }

        private static ByteBuffer Expect((PacketHeader Header, ByteBuffer Body) reply, string op)
        {
            string expected = op == Op.EnterOk ? Op.EnterOk : Op.Ok(op);
            if (reply.Header.Op != expected)
            {
                string code = reply.Header.Op == Op.Error ? PacketCodec.ReadBody<ErrorMsg>(reply.Body).Code : reply.Header.Op;
                throw new InvalidOperationException($"{op} thất bại: {code}");
            }

            return reply.Body;
        }

        private static void Log(string who, string message) => Console.WriteLine($"[{who}] {message}");
    }
}
