using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Logging;
using Game.Server.Net;
using Game.Server.Rng;
using Game.Shared.Combat;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    /// <summary>
    /// Luồng game: nhịp 20 lần/giây (file 21 §1). Mọi thay đổi trạng thái thế giới chạy ở đây qua <see cref="Post"/>;
    /// luồng mạng không chạm trực tiếp vào map/người chơi.
    /// </summary>
    public sealed class GameWorld
    {
        public const int TickHz = 20;
        private const string Tag = "THE_GIOI";
        private const byte DefaultChannel = 1;
        private const string CombatRngSystem = "CHIEN_DAU";
        private const string ItemRngSystem = "VAT_PHAM";
        private const string EnhanceRngSystem = "CUONG_HOA";
        private const string SectChooseMapId = "MAP_002";

        private readonly ConcurrentQueue<Action> _inbox = new ConcurrentQueue<Action>();
        private readonly Dictionary<string, MapInstance> _maps = new Dictionary<string, MapInstance>();
        private readonly Dictionary<long, PlayerEntity> _players = new Dictionary<long, PlayerEntity>();

        // Vị trí cuối của người vừa rời mà DB có thể chưa lưu xong: vào lại ngay (mất mạng, đăng nhập máy khác) thì dùng bản này.
        private readonly Dictionary<long, PlayerSave> _recentLeaves = new Dictionary<long, PlayerSave>();
        private readonly List<PlayerSave> _kiepDone = new List<PlayerSave>();
        private readonly StaticData _data;
        private readonly PlayerStore _store;
        private readonly int _saveIntervalMs;

        public GameWorld(StaticData data, PlayerStore store, RngService rng, int saveIntervalSeconds, ItemUidSource itemUids = null)
        {
            _data = data;
            _store = store;
            Rng = rng;
            _saveIntervalMs = saveIntervalSeconds * 1000;
            ItemUids = itemUids ?? ItemUidSource.Shared;
        }

        public RngService Rng { get; }
        public StaticData Data => _data;
        public PlayerStore Store => _store;
        public ItemUidSource ItemUids { get; }
        public int OnlineCount => _players.Count;
        public IEnumerable<PlayerEntity> Players => _players.Values;

        public void Post(Action action) => _inbox.Enqueue(action);

        public void Run(CancellationToken token)
        {
            const int tickMs = 1000 / TickHz;
            int broadcastEvery = TickHz / ProtocolInfo.MoveBroadcastHz;
            var clock = Stopwatch.StartNew();
            long nextTick = 0;
            long nextSave = _saveIntervalMs;
            long tickIndex = 0;
            ServerLog.Info(Tag, $"chạy nhịp {TickHz}/giây, phát di chuyển {ProtocolInfo.MoveBroadcastHz}/giây");

            while (!token.IsCancellationRequested)
            {
                DrainInbox();
                long tickNow = ClientSession.NowMs();
                foreach (MapInstance map in _maps.Values)
                {
                    map.Tick(tickMs / 1000f, tickNow);
                }

                TickKieps(tickNow);

                tickIndex++;
                if (tickIndex % broadcastEvery == 0)
                {
                    long now = ClientSession.NowMs();
                    foreach (MapInstance map in _maps.Values)
                    {
                        map.BroadcastMoves(now);
                    }
                }

                if (clock.ElapsedMilliseconds >= nextSave)
                {
                    nextSave = clock.ElapsedMilliseconds + _saveIntervalMs;
                    SaveDirtyPositions();
                }

                nextTick += tickMs;
                long wait = nextTick - clock.ElapsedMilliseconds;
                if (wait > 0)
                {
                    Thread.Sleep((int)wait);
                }
                else if (wait < -1000)
                {
                    ServerLog.Warn(Tag, $"chậm nhịp {-wait} ms, bỏ qua để bắt kịp");
                    nextTick = clock.ElapsedMilliseconds;
                }
            }

            DrainInbox();
            SaveAllNow();
        }

        /// <summary>Đưa nhân vật vào thế giới, trả ENTER_OK. Gọi trên luồng game.</summary>
        public void Join(ClientSession session, PlayerRecord record, int seq, string fallbackMap, int fallbackX, int fallbackY)
        {
            if (session.IsClosed)
            {
                return;
            }

            if (_players.ContainsKey(record.PlayerId))
            {
                // Phiên cũ chưa ra hết (mất mạng rồi vào lại ngay): cho phiên cũ ra trước.
                Leave(_players[record.PlayerId].Session);
            }

            if (_recentLeaves.Remove(record.PlayerId, out PlayerSave last))
            {
                record.SectId = last.SectId;
                record.MapId = last.MapId;
                record.X = last.X;
                record.Y = last.Y;
                record.Level = last.Level;
                record.TuVi = last.TuVi;
                record.Cultivation.TichTru = last.TichTru;
                record.Cultivation.PhaChuongTichLuyBp = last.PhaChuongTichLuyBp;
                record.Cultivation.KiepThatBai = last.KiepThatBai;
                record.Hp = last.Hp;
                record.Mp = last.Mp;
                if (last.ClearSkills)
                {
                    record.Skills.Clear();
                }

                if (last.Skills != null)
                {
                    foreach (KeyValuePair<string, int> pair in last.Skills)
                    {
                        record.Skills[pair.Key] = pair.Value;
                    }
                }

                if (last.SaveItems)
                {
                    record.BagCapacity = last.BagCapacity;
                    record.Lt = last.Lt;
                    record.LtKhoa = last.LtKhoa;
                    record.Items.Clear();
                    if (last.Items != null)
                    {
                        for (int i = 0; i < last.Items.Count; i++)
                        {
                            record.Items.Add(last.Items[i].Clone());
                        }
                    }

                    record.ShopBought.Clear();
                    if (last.ShopBought != null)
                    {
                        foreach (KeyValuePair<string, (long ky, int daMua)> pair in last.ShopBought)
                        {
                            record.ShopBought[pair.Key] = pair.Value;
                        }
                    }
                }
            }

            if (!_data.TryGetMap(record.MapId, out MapDef def))
            {
                ServerLog.Warn(Tag, $"nhân vật {record.PlayerId} ở map lạ {record.MapId}, đưa về {fallbackMap}");
                _data.TryGetMap(fallbackMap, out def);
                record.X = fallbackX;
                record.Y = fallbackY;
            }

            PlayerEntity player = CreatePlayer(session, record);
            player.World = this;
            _players[player.Id] = player;
            session.PlayerId = player.Id;
            session.State = SessionState.InWorld;

            MapInstance map = GetOrCreateMap(def);
            session.Send(Op.EnterOk, seq, BuildEnterOk(player, map));
            map.Add(player);
            PlayerProgress.SendCultivation(_data, player, 0);
            PlayerItems.SendInvFull(player);
            ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) vào {def.Id} ({player.X:0.#},{player.Y:0.#}) · online {_players.Count}");
        }

        /// <summary>Đưa nhân vật của phiên ra khỏi thế giới và lưu vị trí. Gọi trên luồng game; gọi nhiều lần không sao.</summary>
        public void Leave(ClientSession session)
        {
            if (session.PlayerId == 0 || !_players.TryGetValue(session.PlayerId, out PlayerEntity player) || player.Session != session)
            {
                return;
            }

            KiepFlow.FinishNow(_data, player, ClientSession.NowMs());
            _players.Remove(player.Id);
            player.World = null;
            PlayerSave save = player.ToSave();
            player.SaveDirty = false;
            player.SkillsDirty = false;
            player.ItemsDirty = false;
            player.Map?.Remove(player, DespawnReason.Leave);
            session.PlayerId = 0;
            _recentLeaves[save.PlayerId] = save;
            SaveAsync(new List<PlayerSave> { save });
            ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) rời game · online {_players.Count}");
        }

        public void MoveInput(ClientSession session, int seq, byte dir)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            if (MapInstance.SetInput(player, dir))
            {
                session.SendOk(Op.MoveInput, seq, null);
            }
            else
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
            }
        }

        /// <summary>Gói ATTACK: đánh thường mục tiêu.</summary>
        public void Attack(ClientSession session, int seq, long targetId)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player) || player.Map == null)
            {
                return;
            }

            string error = player.Map.PlayerAttack(player, targetId, ClientSession.NowMs());
            if (error == null)
            {
                session.SendOk(Op.Attack, seq, null);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói CAST: thi triển kỹ năng.</summary>
        public void Cast(ClientSession session, int seq, CastReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player) || player.Map == null)
            {
                return;
            }

            string error = SkillFlow.Cast(player.Map, _data, player, req, ClientSession.NowMs(), seq);
            if (error != null)
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói REVIVE: hồi sinh sau khi chết.</summary>
        public void Revive(ClientSession session, int seq, ReviveMode mode)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player) || player.Map == null)
            {
                return;
            }

            string error = player.Map.Revive(player, mode);
            if (error == null)
            {
                session.SendOk(Op.Revive, seq, null);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói PHACHUONG_PREVIEW: tỉ lệ phá bình cảnh hiện tại.</summary>
        public void PhaChuongPreview(ClientSession session, int seq)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            string error = PlayerProgress.PreviewPhaChuong(_data, player, out PhaChuongPreviewOk preview);
            if (error == null)
            {
                session.SendOk(Op.PhaChuongPreview, seq, preview);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói PHACHUONG_DO: thử phá bình cảnh, lưu DB ngay.</summary>
        public void PhaChuongDo(ClientSession session, int seq)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            string error = PlayerProgress.DoPhaChuong(_data, player, Rng, out PhaChuongDoOk result);
            if (error != null)
            {
                session.SendError(seq, error);
                return;
            }

            PlayerSave save = player.ToSave();
            player.SaveDirty = false;
            player.SkillsDirty = false;
            player.ItemsDirty = false;
            SaveAsync(new List<PlayerSave> { save });
            session.SendOk(Op.PhaChuongDo, seq, result);
        }

        /// <summary>Gói KIEP_PREVIEW: dự báo khả năng vượt kiếp (mô phỏng 500 lần).</summary>
        public void KiepPreview(ClientSession session, int seq)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            string error = KiepFlow.Preview(_data, player, Rng, out KiepPreviewOk preview);
            if (error == null)
            {
                session.SendOk(Op.KiepPreview, seq, preview);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói KIEP_START: mở phiên độ kiếp, server tự đẩy KIEP_WAVE / KIEP_RESULT.</summary>
        public void KiepStart(ClientSession session, int seq)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            string error = KiepFlow.Start(_data, player, Rng, ClientSession.NowMs());
            if (error == null)
            {
                session.SendOk(Op.KiepStart, seq, null);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói KIEP_PICK: chọn thẻ. Sai thì bỏ qua, không báo lỗi (file 33 §4.4).</summary>
        public void KiepPick(ClientSession session, int seq, int wave, int cardIndex)
        {
            if (_players.TryGetValue(session.PlayerId, out PlayerEntity player)
                && KiepFlow.Pick(player, wave, cardIndex, ClientSession.NowMs()))
            {
                session.SendOk(Op.KiepPick, seq, null);
            }
        }

        /// <summary>Gói SECT_CHOOSE: chọn tông phái tại bàn tuyển (MAP_002).</summary>
        public void SectChoose(ClientSession session, int seq, SectChooseReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            string sectId = (req?.SectId ?? "").Trim();
            string error = ApplySectChoice(player, sectId, enforcePlayerRules: true, ClientSession.NowMs(), out SectChooseOk ok);
            if (error == null)
            {
                session.SendOk(Op.SectChoose, seq, ok);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>
        /// Áp chọn/đổi/bỏ phái cho nhân vật (dùng chung cho SECT_CHOOSE và GM /phai). Trả mã lỗi, null = thành công.
        /// </summary>
        public string ApplySectChoice(PlayerEntity player, string sectId, bool enforcePlayerRules, long nowMs, out SectChooseOk ok)
        {
            ok = null;
            if (enforcePlayerRules)
            {
                if (player.IsDead)
                {
                    return ErrorCode.KhongHopLe;
                }

                if (player.Kiep != null)
                {
                    return ErrorCode.KiepDangDien;
                }

                if (!string.IsNullOrEmpty(player.Record.SectId))
                {
                    return ErrorCode.DaCoPhai;
                }

                if (!_data.Skills.IsLayer1Sect(sectId))
                {
                    return ErrorCode.PhaiChuaMo;
                }

                if (player.Map == null || !string.Equals(player.Map.Def.Id, SectChooseMapId, StringComparison.Ordinal))
                {
                    return ErrorCode.XaBanTuyen;
                }
            }
            else if (!string.IsNullOrEmpty(sectId) && !_data.Skills.IsLayer1Sect(sectId))
            {
                return ErrorCode.PhaiChuaMo;
            }

            string previousSect = player.Record.SectId;
            bool clearSkillsInDb = false;
            if (string.IsNullOrEmpty(sectId))
            {
                player.Record.SectId = null;
                player.SkillLevels.Clear();
                player.SkillReadyMs.Clear();
                player.SkillsDirty = false;
                clearSkillsInDb = true;
            }
            else
            {
                if (!string.IsNullOrEmpty(previousSect) && !string.Equals(previousSect, sectId, StringComparison.Ordinal))
                {
                    player.SkillLevels.Clear();
                    player.SkillReadyMs.Clear();
                    clearSkillsInDb = true;
                }

                player.Record.SectId = sectId;
            }

            ApplySect(player, player.Record.SectId);
            if (!string.IsNullOrEmpty(player.Record.SectId))
            {
                PlayerSkills.SyncLearned(_data, player);
            }

            PlayerProgress.ApplyLevelStats(_data, player);
            player.SaveDirty = true;

            if (clearSkillsInDb)
            {
                PlayerSave save = player.ToSave(clearSkills: true);
                player.SaveDirty = false;
                player.SkillsDirty = false;
                player.ItemsDirty = false;
                SaveAsync(new List<PlayerSave> { save });
            }

            if (player.Map != null)
            {
                player.Map.Broadcast(PacketCodec.Encode(Op.EntitySpawn, 0, nowMs, new EntitySpawn { Entity = player.ToView() }));
            }

            ok = new SectChooseOk
            {
                SectId = player.Record.SectId ?? "",
                Skills = PlayerSkills.BuildSlots(_data, player, nowMs),
                Mp = player.Mp,
                MpMax = player.MpMax
            };

            if (string.IsNullOrEmpty(player.Record.SectId))
            {
                ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) bỏ phái");
            }
            else
            {
                ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) gia nhập {player.Record.SectId} · {ok.Skills.Length} chiêu");
            }

            return null;
        }

        /// <summary>Gói ITEM_EQUIP: mặc trang bị trong túi.</summary>
        public void ItemEquip(ClientSession session, int seq, ItemEquipReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            if (req == null)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            string error = PlayerItems.Equip(_data, player, req.Uid, ClientSession.NowMs());
            if (error == null)
            {
                session.SendOk(Op.ItemEquip, seq, null);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói ITEM_UNEQUIP: tháo trang bị đang mặc về túi.</summary>
        public void ItemUnequip(ClientSession session, int seq, ItemUnequipReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            if (req == null)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            string error = PlayerItems.Unequip(_data, player, req.Slot, ClientSession.NowMs());
            if (error == null)
            {
                session.SendOk(Op.ItemUnequip, seq, null);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói ITEM_USE: dùng đan dược hoặc vật phẩm chức năng.</summary>
        public void ItemUse(ClientSession session, int seq, ItemUseReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            if (req == null)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            string error = PlayerItems.UseItem(_data, player, req.Uid, req.Qty, ClientSession.NowMs(), out ItemUseOk ok);
            if (error == null)
            {
                session.SendOk(Op.ItemUse, seq, ok);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói SHOP_OPEN: mở danh sách mặt hàng của cửa hàng NPC.</summary>
        public void ShopOpen(ClientSession session, int seq, ShopOpenReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            if (req == null)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            string error = PlayerItems.OpenShop(_data, player, req.ShopId, ClientSession.NowMs(), out ShopList list);
            if (error == null)
            {
                session.SendOk(Op.ShopOpen, seq, list);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói SHOP_BUY: mua hàng tại cửa hàng NPC; ghi DB giới hạn ngay nếu có giới hạn.</summary>
        public void ShopBuy(ClientSession session, int seq, ShopBuyReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            string error = PlayerItems.BuyFromShop(
                _data,
                player,
                req,
                ClientSession.NowMs(),
                Rng.StreamFor(ItemRngSystem),
                ItemUids,
                out ShopBuyOk ok,
                out bool limitUpdated,
                out long limitKy,
                out int limitBought);
            if (error != null)
            {
                session.SendError(seq, error);
                return;
            }

            if (limitUpdated && _store != null)
            {
                UpsertShopLimitAsync(player.Id, req.ShopId, req.ItemId, limitKy, limitBought);
            }

            session.SendOk(Op.ShopBuy, seq, ok);
        }

        /// <summary>Gói NPC_SELL: bán vật phẩm trong túi cho NPC.</summary>
        public void NpcSell(ClientSession session, int seq, NpcSellReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            if (req == null)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            string error = PlayerItems.SellToNpc(_data, player, req.Uids, out NpcSellOk ok);
            if (error == null)
            {
                session.SendOk(Op.NpcSell, seq, ok);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói LOOT_PICK: nhặt một vật phẩm rơi trên mặt đất.</summary>
        public void LootPick(ClientSession session, int seq, LootPickReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player) || player.Map == null)
            {
                return;
            }

            if (req == null)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            string error = LootFlow.Pick(player.Map, _data, player, req.GroundId, ClientSession.NowMs(), ItemUids);
            if (error == null)
            {
                session.SendOk(Op.LootPick, seq, null);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Gói ENHANCE: cường hóa trang bị tại NPC có chức năng UPGRADE.</summary>
        public void Enhance(ClientSession session, int seq, EnhanceReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player))
            {
                return;
            }

            if (req == null)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            string error = EnhanceFlow.Enhance(
                _data,
                player,
                req.Uid,
                req.Charms,
                Rng.StreamFor(EnhanceRngSystem),
                ClientSession.NowMs(),
                out EnhanceOk ok);
            if (error == null)
            {
                session.SendOk(Op.Enhance, seq, ok);
            }
            else
            {
                session.SendError(seq, error);
            }
        }

        /// <summary>Phát thông báo NOTICE tới toàn bộ người chơi đang online.</summary>
        public void BroadcastNotice(NoticeMsg notice, long nowMs)
        {
            if (notice == null)
            {
                return;
            }

            byte[] frame = PacketCodec.Encode(Op.Notice, 0, nowMs, notice);
            foreach (PlayerEntity player in _players.Values)
            {
                player.Session?.Send(frame);
            }
        }

        public bool TryFindPlayer(string name, out PlayerEntity found)
        {
            foreach (PlayerEntity player in _players.Values)
            {
                if (string.Equals(player.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    found = player;
                    return true;
                }
            }

            found = null;
            return false;
        }

        public bool TryGetPlayer(long playerId, out PlayerEntity player) => _players.TryGetValue(playerId, out player);

        /// <summary>Chuyển map (GM /tp, sau này: cổng). Gọi trên luồng game.</summary>
        public void ChangeMap(PlayerEntity player, MapDef def, float x, float y)
        {
            if (player.Map != null && player.Map.Def.Id == def.Id)
            {
                player.Map.Teleport(player, x, y);
                return;
            }

            player.Map?.Remove(player, DespawnReason.Leave);
            player.X = x;
            player.Y = y;
            player.Dir = MoveDir.Stop;
            player.SaveDirty = true;
            MapInstance map = GetOrCreateMap(def);
            player.Session.Send(Op.MapChange, 0, new MapEnter { MapId = def.Id, Channel = map.Channel, X = x, Y = y });
            map.Add(player);
        }

        private void TickKieps(long nowMs)
        {
            bool finished = false;
            foreach (PlayerEntity player in _players.Values)
            {
                if (player.Kiep == null)
                {
                    continue;
                }

                KiepFlow.Tick(_data, player, nowMs);
                if (player.Kiep == null)
                {
                    finished = true;
                    _kiepDone.Add(player.ToSave());
                    player.SaveDirty = false;
                    player.SkillsDirty = false;
                    player.ItemsDirty = false;
                }
            }

            if (finished)
            {
                SaveAsync(new List<PlayerSave>(_kiepDone));
                _kiepDone.Clear();
            }
        }

        private PlayerEntity CreatePlayer(ClientSession session, PlayerRecord record)
        {
            var player = new PlayerEntity(session, record);
            ApplySect(player, record.SectId);
            PlayerSkills.SyncLearned(_data, player);

            player.Hp = record.Hp;
            player.Mp = record.Mp;
            PlayerProgress.ApplyLevelStats(_data, player);

            // Vào game nếu HP/MP ≤ 0 thì hồi đầy.
            if (player.Hp <= 0)
            {
                player.Hp = player.HpMax;
            }

            if (player.Mp <= 0)
            {
                player.Mp = player.MpMax;
            }

            return player;
        }

        private void ApplySect(PlayerEntity player, string sectId)
        {
            player.Speed = _data.SpeedForSect(sectId);
            if (_data.TryGetSect(sectId, out SectDef sect))
            {
                player.Element = sect.Element;
                player.AttackRange = sect.Ranged ? PlayerEntity.RangedRange : PlayerEntity.MeleeRange;
                player.NormalAttackBp = sect.NormalAttackBp;
            }
            else
            {
                player.Element = Element.None;
                player.AttackRange = PlayerEntity.MeleeRange;
                player.NormalAttackBp = StatBlock.BaseBp;
            }
        }

        private MapInstance GetOrCreateMap(MapDef def)
        {
            if (!_maps.TryGetValue(def.Id, out MapInstance map))
            {
                map = new MapInstance(def, DefaultChannel, _data, Rng.StreamFor(CombatRngSystem));
                _maps[def.Id] = map;
                ServerLog.Info(Tag, $"mở map {def.Id} {def.Name} {def.Width}×{def.Height}");
            }

            return map;
        }

        private EnterOk BuildEnterOk(PlayerEntity player, MapInstance map)
        {
            PlayerRecord r = player.Record;
            return new EnterOk
            {
                Player = new PlayerInfo
                {
                    Id = r.PlayerId,
                    Name = r.Name,
                    Gender = r.Gender == "F" ? Gender.F : Gender.M,
                    HairColor = (byte)r.HairColor,
                    Sect = r.SectId,
                    Level = (byte)r.Level,
                    TuVi = r.TuVi,
                    SpeedTilesPerSec = player.Speed,
                    Mp = player.Mp,
                    MpMax = player.MpMax,
                    Skills = PlayerSkills.BuildSlots(_data, player, ClientSession.NowMs())
                },
                Map = new MapEnter { MapId = map.Def.Id, Channel = map.Channel, X = player.X, Y = player.Y }
            };
        }

        private void DrainInbox()
        {
            while (_inbox.TryDequeue(out Action action))
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    ServerLog.Error(Tag, "lỗi xử lý lệnh trên luồng game", ex);
                }
            }
        }

        private void SaveDirtyPositions()
        {
            var saves = new List<PlayerSave>();
            foreach (PlayerEntity player in _players.Values)
            {
                if (player.SaveDirty || player.SkillsDirty || player.ItemsDirty)
                {
                    saves.Add(player.ToSave());
                    player.SaveDirty = false;
                    player.SkillsDirty = false;
                    player.ItemsDirty = false;
                }
            }

            SaveAsync(saves);
        }

        private void ForgetSaved(List<PlayerSave> saves)
        {
            foreach (PlayerSave save in saves)
            {
                if (_recentLeaves.TryGetValue(save.PlayerId, out PlayerSave pending) && pending.Equals(save))
                {
                    _recentLeaves.Remove(save.PlayerId);
                }
            }
        }

        private void SaveAllNow()
        {
            if (_store == null)
            {
                return;
            }

            var saves = new List<PlayerSave>(_recentLeaves.Values);
            foreach (PlayerEntity player in _players.Values)
            {
                saves.Add(player.ToSave());
                player.SaveDirty = false;
                player.SkillsDirty = false;
                player.ItemsDirty = false;
            }

            try
            {
                _store.SavePlayersAsync(saves).GetAwaiter().GetResult();
                ServerLog.Info(Tag, $"tắt server: đã lưu {saves.Count} nhân vật");
            }
            catch (Exception ex)
            {
                ServerLog.Error(Tag, "lưu khi tắt server lỗi", ex);
            }
        }

        private void SaveAsync(List<PlayerSave> saves)
        {
            if (_store == null || saves.Count == 0)
            {
                return;
            }

            Task.Run(async () =>
            {
                try
                {
                    await _store.SavePlayersAsync(saves);
                    Post(() => ForgetSaved(saves));
                }
                catch (Exception ex)
                {
                    ServerLog.Error(Tag, $"lưu vị trí {saves.Count} nhân vật lỗi", ex);
                }
            });
        }

        private void UpsertShopLimitAsync(long playerId, string shopId, string itemId, long ky, int daMua)
        {
            Task.Run(async () =>
            {
                try
                {
                    await _store.UpsertShopLimitAsync(playerId, shopId, itemId, ky, daMua);
                }
                catch (Exception ex)
                {
                    ServerLog.Error(Tag, $"lưu giới hạn shop {shopId}/{itemId} của #{playerId} lỗi", ex);
                }
            });
        }
    }
}
