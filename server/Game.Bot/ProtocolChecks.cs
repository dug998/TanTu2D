using System;
using System.Threading.Tasks;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;

namespace Game.Bot
{
    /// <summary>
    /// Test chấp nhận giao thức M0 (file 27 §4): mỗi lệnh ít nhất 1 ca thành công và 1 ca lỗi, chạy với server thật + MySQL.
    /// Tài khoản dùng một lần (tên theo thời gian) để chạy lại không bị dính dữ liệu cũ.
    /// </summary>
    public sealed class ProtocolChecks
    {
        private const string Password = "kiem123";

        private readonly string _host;
        private int _passed;
        private int _failed;

        public ProtocolChecks(string host)
        {
            _host = host;
        }

        public async Task<int> RunAsync()
        {
            string stamp = DateTime.UtcNow.ToString("HHmmssfff");
            string user = $"kt{stamp}";

            using (var client = await ConnectAsync())
            {
                await Check(client, "LOGIN trước HELLO", Op.Login, LoginReq.FromCredentials(user, Password), ErrorCode.KhongHopLe);
                await Check(client, "HELLO sai phiên bản", Op.Hello, Hello("0.0.0"), ErrorCode.PhienBanCu);
                await Check(client, "HELLO đúng", Op.Hello, Hello(ProtocolInfo.Version), null);
                await Check(client, "CHAR_LIST trước LOGIN", Op.CharList, EmptyMessage.Instance, ErrorCode.KhongHopLe);
                await Check(client, "LOGIN mật khẩu quá ngắn", Op.Login, LoginReq.FromCredentials(user, "1"), ErrorCode.SaiDangNhap);
                await Check(client, "LOGIN thiếu dấu :", Op.Login, new LoginReq { AccountToken = user }, ErrorCode.SaiDangNhap);
                await Check(client, "LOGIN tạo tài khoản mới", Op.Login, LoginReq.FromCredentials(user, Password), null);
                await Check(client, "CHAR_LIST rỗng", Op.CharList, EmptyMessage.Instance, null);
                await Check(client, "CHAR_CREATE tên 1 ký tự", Op.CharCreate, Create("A"), ErrorCode.TenSai);
                await Check(client, "CHAR_CREATE tên có khoảng trắng", Op.CharCreate, Create("Lâm Phong"), ErrorCode.TenSai);
                await Check(client, "CHAR_CREATE tên 13 ký tự", Op.CharCreate, Create("Mườihaikýtựnè"), ErrorCode.TenSai);
                await Check(client, "CHAR_CREATE màu tóc 6", Op.CharCreate, new CharCreateReq { Name = "T" + stamp, HairColor = 6 }, ErrorCode.KhongHopLe);
                await Check(client, "CHAR_CREATE tên tiếng Việt", Op.CharCreate, Create("Đạo" + stamp), null);
                await Check(client, "CHAR_CREATE tên trùng", Op.CharCreate, Create("Đạo" + stamp), ErrorCode.TenTrung);
                await Check(client, "CHAR_CREATE thứ 2", Op.CharCreate, Create("B" + stamp), null);
                await Check(client, "CHAR_CREATE thứ 3", Op.CharCreate, Create("C" + stamp), null);
                await Check(client, "CHAR_CREATE thứ 4 (quá 3)", Op.CharCreate, Create("D" + stamp), ErrorCode.DuNhanVat);
                await Check(client, "MOVE_INPUT trước khi vào game", Op.MoveInput, new MoveInputReq { Dir = 0 }, ErrorCode.KhongHopLe);
                await Check(client, "CHAR_ENTER nhân vật người khác", Op.CharEnter, new CharEnterReq { CharId = 1 }, ErrorCode.KhongHopLe);

                CharListOk list = PacketCodec.ReadBody<CharListOk>((await client.RequestAsync(Op.CharList, EmptyMessage.Instance)).Body);
                Report("CHAR_LIST có 3 nhân vật", list.Chars.Count == 3, $"có {list.Chars.Count}");
                var enter = await client.RequestAsync(Op.CharEnter, new CharEnterReq { CharId = list.Chars[0].Id });
                Report("CHAR_ENTER → ENTER_OK", enter.Header.Op == Op.EnterOk, enter.Header.Op);
                await Check(client, "CHAR_ENTER lần 2 khi đã trong game", Op.CharEnter, new CharEnterReq { CharId = list.Chars[0].Id }, ErrorCode.KhongHopLe);
                await Check(client, "MOVE_INPUT hướng 9", Op.MoveInput, new MoveInputReq { Dir = 9 }, ErrorCode.KhongHopLe);
                await Check(client, "GM_COMMAND khi không phải GM", Op.GmCommand, new GmCommandReq { Line = "/who" }, ErrorCode.KhongHopLe);
                await Check(client, "PING", Op.Ping, new PingMsg { ClientTime = 42 }, null);
                await Check(client, "LOGIN lần 2 trong cùng phiên", Op.Login, LoginReq.FromCredentials(user, Password), ErrorCode.KhongHopLe);
            }

            using (var client = await ConnectAsync())
            {
                await Check(client, "HELLO", Op.Hello, Hello(ProtocolInfo.Version), null);
                await Check(client, "LOGIN sai mật khẩu", Op.Login, LoginReq.FromCredentials(user, "sai-mat-khau"), ErrorCode.SaiDangNhap);
                await Check(client, "LOGIN đúng (tài khoản đã có)", Op.Login, LoginReq.FromCredentials(user, Password), null);
            }

            using (var gm = await ConnectAsync())
            {
                await Check(gm, "HELLO (gm)", Op.Hello, Hello(ProtocolInfo.Version), null);
                await Check(gm, "LOGIN gm", Op.Login, LoginReq.FromCredentials("gm", Password), null);
                CharListOk list = PacketCodec.ReadBody<CharListOk>((await gm.RequestAsync(Op.CharList, EmptyMessage.Instance)).Body);
                CharBrief gmChar = list.Chars.Count > 0
                    ? list.Chars[0]
                    : PacketCodec.ReadBody<CharBrief>((await gm.RequestAsync(Op.CharCreate, Create("Quản" + "Trò"))).Body);
                await gm.RequestAsync(Op.CharEnter, new CharEnterReq { CharId = gmChar.Id });
                var who = await gm.RequestAsync(Op.GmCommand, new GmCommandReq { Line = "/who" });
                string whoText = who.Header.Op == Op.Ok(Op.GmCommand) ? PacketCodec.ReadBody<GmCommandOk>(who.Body).Output : who.Header.Op;
                Report("GM /who", whoText.StartsWith("online"), whoText);
                var tp = await gm.RequestAsync(Op.GmCommand, new GmCommandReq { Line = "/tp MAP_001 5 5" });
                string tpText = tp.Header.Op == Op.Ok(Op.GmCommand) ? PacketCodec.ReadBody<GmCommandOk>(tp.Body).Output : tp.Header.Op;
                Report("GM /tp", tpText.Contains("MAP_001"), tpText);
                var bad = await gm.RequestAsync(Op.GmCommand, new GmCommandReq { Line = "/tp MAP_KHONG_CO 1 1" });
                string badText = PacketCodec.ReadBody<GmCommandOk>(bad.Body).Output;
                Report("GM /tp map không có", badText.StartsWith("Không có map"), badText);
            }

            Console.WriteLine($"KIỂM GIAO THỨC: đạt {_passed}/{_passed + _failed}");
            return _failed == 0 ? 0 : 1;
        }

        private async Task<BotClient> ConnectAsync()
        {
            var client = new BotClient();
            await client.ConnectAsync(_host, ProtocolInfo.DefaultPort);
            return client;
        }

        private static HelloReq Hello(string version) => new HelloReq { ClientVersion = version, DeviceId = "kiem", Lang = "vi" };

        private static CharCreateReq Create(string name) => new CharCreateReq { Name = name, Gender = Gender.F, HairColor = 2 };

        /// <summary>expectedError = null nghĩa là phải trả _OK (hoặc ENTER_OK).</summary>
        private async Task Check(BotClient client, string name, string op, IMessage body, string expectedError)
        {
            (PacketHeader header, ByteBuffer reply) = await client.RequestAsync(op, body);
            string got = header.Op == Op.Error ? PacketCodec.ReadBody<ErrorMsg>(reply).Code : header.Op;
            bool ok = expectedError == null ? header.Op != Op.Error : got == expectedError;
            Report(name, ok, got);
        }

        private void Report(string name, bool ok, string detail)
        {
            if (ok)
            {
                _passed++;
            }
            else
            {
                _failed++;
            }

            Console.WriteLine($"{(ok ? "ĐẠT " : "TRƯỢT")} {name} → {detail}");
        }
    }
}
