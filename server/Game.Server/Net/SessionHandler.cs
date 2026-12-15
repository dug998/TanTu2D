using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Server.Auth;
using Game.Server.Config;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Gm;
using Game.Server.Logging;
using Game.Server.World;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;

namespace Game.Server.Net
{
    /// <summary>
    /// Xử lý lệnh của một phiên. Lệnh sảnh (HELLO, LOGIN, CHAR_*) chạy trên luồng phiên vì cần DB;
    /// lệnh trong thế giới chuyển sang luồng game qua <see cref="GameWorld.Post"/>.
    /// Mỗi lệnh kiểm tra trạng thái phiên và đầu vào (file 27 §4).
    /// </summary>
    public sealed class SessionHandler : IPacketHandler
    {
        private const string Tag = "LENH";
        private const int MaxUserNameLength = 32;
        private const int MaxPasswordLength = 64;
        private const int MinPasswordLength = 4;

        private readonly ServerConfig _config;
        private readonly StaticData _data;
        private readonly PlayerStore _store;
        private readonly GameWorld _world;
        private readonly GmCommandHandler _gm;
        private readonly SessionRegistry _registry = new SessionRegistry();

        public SessionHandler(ServerConfig config, StaticData data, PlayerStore store, GameWorld world, GmCommandHandler gm)
        {
            _config = config;
            _data = data;
            _store = store;
            _world = world;
            _gm = gm;
        }

        public async Task HandleAsync(ClientSession session, PacketHeader header, ByteBuffer body)
        {
            try
            {
                await DispatchAsync(session, header, body);
            }
            catch (Exception ex) when (ex is System.IO.EndOfStreamException || ex is System.IO.InvalidDataException)
            {
                ServerLog.Warn(Tag, $"#{session.Id} gói {header.Op} hỏng: {ex.Message}");
                session.SendError(header.Seq, ErrorCode.KhongHopLe);
            }
            catch (Exception ex)
            {
                ServerLog.Error(Tag, $"#{session.Id} lỗi xử lý {header.Op} seq={header.Seq}", ex);
                session.SendError(header.Seq, ErrorCode.LoiMayChu);
            }
        }

        public void OnClosed(ClientSession session)
        {
            if (session.Account != null)
            {
                _registry.Unregister(session.Account.AccountId, session);
            }

            _world.Post(() => _world.Leave(session));
        }

        private async Task DispatchAsync(ClientSession session, PacketHeader header, ByteBuffer body)
        {
            switch (header.Op)
            {
                case Op.Ping:
                    session.SendOk(Op.Ping, header.Seq, PacketCodec.ReadBody<PingMsg>(body));
                    return;
                case Op.Hello:
                    HandleHello(session, header.Seq, PacketCodec.ReadBody<HelloReq>(body));
                    return;
            }

            if (session.State == SessionState.Connected)
            {
                Reject(session, header, "chưa HELLO");
                return;
            }

            switch (header.Op)
            {
                case Op.Login:
                    await HandleLoginAsync(session, header.Seq, PacketCodec.ReadBody<LoginReq>(body));
                    return;
            }

            if (session.Account == null)
            {
                Reject(session, header, "chưa LOGIN");
                return;
            }

            switch (header.Op)
            {
                case Op.CharList:
                    await HandleCharListAsync(session, header.Seq);
                    return;
                case Op.CharCreate:
                    await HandleCharCreateAsync(session, header.Seq, PacketCodec.ReadBody<CharCreateReq>(body));
                    return;
                case Op.CharEnter:
                    await HandleCharEnterAsync(session, header.Seq, PacketCodec.ReadBody<CharEnterReq>(body));
                    return;
            }

            if (session.State != SessionState.InWorld)
            {
                Reject(session, header, "chưa vào game");
                return;
            }

            switch (header.Op)
            {
                case Op.MoveInput:
                {
                    byte dir = PacketCodec.ReadBody<MoveInputReq>(body).Dir;
                    int seq = header.Seq;
                    _world.Post(() => _world.MoveInput(session, seq, dir));
                    return;
                }
                case Op.Attack:
                {
                    long targetId = PacketCodec.ReadBody<AttackReq>(body).TargetId;
                    int seq = header.Seq;
                    _world.Post(() => _world.Attack(session, seq, targetId));
                    return;
                }
                case Op.Cast:
                {
                    CastReq req = PacketCodec.ReadBody<CastReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.Cast(session, seq, req));
                    return;
                }
                case Op.Revive:
                {
                    ReviveMode mode = PacketCodec.ReadBody<ReviveReq>(body).Mode;
                    int seq = header.Seq;
                    _world.Post(() => _world.Revive(session, seq, mode));
                    return;
                }
                case Op.PhaChuongPreview:
                {
                    int seq = header.Seq;
                    _world.Post(() => _world.PhaChuongPreview(session, seq));
                    return;
                }
                case Op.PhaChuongDo:
                {
                    // use_ngungkhi bỏ qua tới khi có túi đồ (M3).
                    PacketCodec.ReadBody<PhaChuongDoReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.PhaChuongDo(session, seq));
                    return;
                }
                case Op.KiepPreview:
                case Op.KiepStart:
                {
                    // support_items bỏ qua tới khi có túi đồ (M3).
                    PacketCodec.ReadBody<KiepSupportReq>(body);
                    int seq = header.Seq;
                    if (header.Op == Op.KiepPreview)
                    {
                        _world.Post(() => _world.KiepPreview(session, seq));
                    }
                    else
                    {
                        _world.Post(() => _world.KiepStart(session, seq));
                    }

                    return;
                }
                case Op.KiepPick:
                {
                    KiepPick pick = PacketCodec.ReadBody<KiepPick>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.KiepPick(session, seq, pick.Wave, pick.CardIndex));
                    return;
                }
                case Op.NpcTalk:
                {
                    var req = PacketCodec.ReadBody<NpcTalkReq>(body);
                    _world.Post(() => _world.QuestRequest(session, header.Seq, Op.NpcTalk, req.NpcId));
                    return;
                }
                case Op.QuestAccept:
                {
                    var req = PacketCodec.ReadBody<QuestAcceptReq>(body);
                    _world.Post(() => _world.QuestRequest(session, header.Seq, Op.QuestAccept, req.QuestId));
                    return;
                }
                case Op.QuestSubmit:
                {
                    var req = PacketCodec.ReadBody<QuestSubmitReq>(body);
                    _world.Post(() => _world.QuestRequest(session, header.Seq, Op.QuestSubmit, req.QuestId));
                    return;
                }
                case Op.MountRide:
                {
                    var req = PacketCodec.ReadBody<MountRideReq>(body);
                    _world.Post(() => _world.QuestRequest(session, header.Seq, Op.MountRide, req.MountId));
                    return;
                }
                case Op.NpcTeleport:
                {
                    NpcTeleportReq req = PacketCodec.ReadBody<NpcTeleportReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.NpcTeleport(session, seq, req));
                    return;
                }
                case Op.SectChoose:
                {
                    SectChooseReq req = PacketCodec.ReadBody<SectChooseReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.SectChoose(session, seq, req));
                    return;
                }
                case Op.ItemEquip:
                {
                    ItemEquipReq req = PacketCodec.ReadBody<ItemEquipReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.ItemEquip(session, seq, req));
                    return;
                }
                case Op.ItemUnequip:
                {
                    ItemUnequipReq req = PacketCodec.ReadBody<ItemUnequipReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.ItemUnequip(session, seq, req));
                    return;
                }
                case Op.ItemUse:
                {
                    ItemUseReq req = PacketCodec.ReadBody<ItemUseReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.ItemUse(session, seq, req));
                    return;
                }
                case Op.ShopOpen:
                {
                    ShopOpenReq req = PacketCodec.ReadBody<ShopOpenReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.ShopOpen(session, seq, req));
                    return;
                }
                case Op.ShopBuy:
                {
                    ShopBuyReq req = PacketCodec.ReadBody<ShopBuyReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.ShopBuy(session, seq, req));
                    return;
                }
                case Op.NpcSell:
                {
                    NpcSellReq req = PacketCodec.ReadBody<NpcSellReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.NpcSell(session, seq, req));
                    return;
                }
                case Op.LootPick:
                {
                    LootPickReq req = PacketCodec.ReadBody<LootPickReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.LootPick(session, seq, req));
                    return;
                }
                case Op.Enhance:
                {
                    EnhanceReq req = PacketCodec.ReadBody<EnhanceReq>(body);
                    int seq = header.Seq;
                    _world.Post(() => _world.Enhance(session, seq, req));
                    return;
                }
                case Op.GmCommand:
                {
                    if (!session.IsGm)
                    {
                        Reject(session, header, "không phải GM");
                        return;
                    }

                    string line = PacketCodec.ReadBody<GmCommandReq>(body).Line;
                    int seq = header.Seq;
                    ServerLog.Info("GM", $"{session.Account.UserName}: {line}");
                    _world.Post(() => _gm.Execute(session, seq, line));
                    return;
                }
                default:
                    Reject(session, header, "lệnh chưa hỗ trợ");
                    return;
            }
        }

        private static void Reject(ClientSession session, PacketHeader header, string why)
        {
            ServerLog.Warn(Tag, $"#{session.Id} từ chối {header.Op} seq={header.Seq}: {why}");
            session.SendError(header.Seq, ErrorCode.KhongHopLe);
        }

        private void HandleHello(ClientSession session, int seq, HelloReq req)
        {
            if (req.ClientVersion != ProtocolInfo.Version)
            {
                ServerLog.Info(Tag, $"#{session.Id} client {req.ClientVersion} ≠ {ProtocolInfo.Version}");
                session.SendError(seq, ErrorCode.PhienBanCu);
                return;
            }

            if (session.State == SessionState.Connected)
            {
                session.State = SessionState.Greeted;
            }

            session.SendOk(Op.Hello, seq, new HelloOk { ServerTime = ClientSession.NowMs(), ConfigHash = ProtocolInfo.Version });
        }

        private async Task HandleLoginAsync(ClientSession session, int seq, LoginReq req)
        {
            if (session.Account != null)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            string token = req.AccountToken ?? "";
            int split = token.IndexOf(LoginReq.Separator);
            string user = split > 0 ? token.Substring(0, split).Trim().ToLowerInvariant() : "";
            string password = split > 0 ? token.Substring(split + 1) : "";
            if (user.Length == 0 || user.Length > MaxUserNameLength || password.Length < MinPasswordLength || password.Length > MaxPasswordLength)
            {
                session.SendError(seq, ErrorCode.SaiDangNhap);
                return;
            }

            AccountRecord account = await _store.FindAccountAsync(user);
            if (account == null && _config.AutoRegister)
            {
                account = await _store.CreateAccountAsync(user, PasswordHasher.Hash(password));
                if (account != null)
                {
                    ServerLog.Info(Tag, $"tạo tài khoản {user} (#{account.AccountId})");
                }
                else
                {
                    account = await _store.FindAccountAsync(user);
                }
            }

            if (account == null || !PasswordHasher.Verify(password, account.PasswordHash))
            {
                ServerLog.Info(Tag, $"#{session.Id} đăng nhập sai: {user}");
                session.SendError(seq, ErrorCode.SaiDangNhap);
                return;
            }

            if (account.LockedUntil.HasValue && account.LockedUntil.Value > DateTime.UtcNow)
            {
                session.SendError(seq, ErrorCode.TaiKhoanKhoa);
                return;
            }

            session.Account = account;
            session.IsGm = _config.GmAccounts.Exists(name => string.Equals(name, user, StringComparison.OrdinalIgnoreCase));
            session.State = SessionState.LoggedIn;

            ClientSession previous = _registry.Register(account.AccountId, session);
            if (previous != null)
            {
                ServerLog.Info(Tag, $"{user} đăng nhập nơi khác, đá phiên #{previous.Id}");
                previous.SendError(0, ErrorCode.DaDangNhap);
                previous.Close("đăng nhập nơi khác");
            }

            ServerLog.Info(Tag, $"#{session.Id} đăng nhập {user}{(session.IsGm ? " (GM)" : "")}");
            session.SendOk(Op.Login, seq, null);
        }

        private async Task HandleCharListAsync(ClientSession session, int seq)
        {
            List<PlayerRecord> players = await _store.ListPlayersAsync(session.Account.AccountId);
            var result = new CharListOk();
            foreach (PlayerRecord player in players)
            {
                result.Chars.Add(ToBrief(player));
            }

            session.SendOk(Op.CharList, seq, result);
        }

        private async Task HandleCharCreateAsync(ClientSession session, int seq, CharCreateReq req)
        {
            string name = req.Name?.Trim();
            if (!NameRules.IsValid(name))
            {
                session.SendError(seq, ErrorCode.TenSai);
                return;
            }

            if (!Enum.IsDefined(typeof(Gender), req.Gender) || req.HairColor > CharCreateReq.MaxHairColor)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            const int startLevel = 0; // Phàm nhân REALM_00 (TU_QUYET soát #1)
            if (!_data.TryGetLevel(startLevel, out LevelStats stats))
            {
                ServerLog.Error(Tag, "thiếu base_stats cho cấp khởi đầu");
                session.SendError(seq, ErrorCode.LoiMayChu);
                return;
            }

            var record = new PlayerRecord
            {
                AccountId = session.Account.AccountId,
                Name = name,
                Gender = req.Gender == Gender.F ? "F" : "M",
                HairColor = req.HairColor,
                Level = startLevel,
                MapId = _config.SpawnMap,
                X = _config.NewbieSpawnX,
                Y = _config.NewbieSpawnY,
                Hp = stats.Hp,
                Mp = stats.LinhLuc
            };
            CreateCharResult result = await _store.CreatePlayerAsync(record, stats.RealmId, _config.MaxCharsPerAccount);
            if (!result.Ok)
            {
                session.SendError(seq, result.ErrorCode);
                return;
            }

            ServerLog.Info(Tag, $"{session.Account.UserName} tạo nhân vật {name} (#{record.PlayerId})");
            session.SendOk(Op.CharCreate, seq, ToBrief(result.Player));
        }

        private async Task HandleCharEnterAsync(ClientSession session, int seq, CharEnterReq req)
        {
            if (session.State != SessionState.LoggedIn)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            PlayerRecord record = await _store.LoadPlayerAsync(req.CharId);
            if (record == null || record.AccountId != session.Account.AccountId)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            session.State = SessionState.Entering;
            _world.Post(() => _world.Join(session, record, seq, _config.SpawnMap, _config.NewbieSpawnX, _config.NewbieSpawnY));
        }

        private static CharBrief ToBrief(PlayerRecord player)
        {
            return new CharBrief
            {
                Id = player.PlayerId,
                Name = player.Name,
                Sect = player.SectId,
                Level = (byte)player.Level,
                OutfitTier = 0,
                LastLogin = player.LastLoginUnixMs
            };
        }
    }
}
