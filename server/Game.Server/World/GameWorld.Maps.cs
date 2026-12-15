using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Net;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    public sealed partial class GameWorld
    {
        private const long InstanceTimeoutMs = 60000;
        private readonly List<MapInstance> _tickMaps = new List<MapInstance>();
        private readonly List<string> _expiredMaps = new List<string>();

        // Cổng có thể mở map mới ngay trong Tick. Chụp danh sách trước, tái dùng bộ nhớ.
        public void TickMaps(float dt, long nowMs)
        {
            _tickMaps.Clear();
            _expiredMaps.Clear();
            foreach (var pair in _maps)
            {
                MapInstance map = pair.Value;
                if ((map.IsDuel || map.Def.Loai == "INSTANCE") && map.Players.Count == 0)
                {
                    map.EmptySinceMs ??= nowMs;
                    if (nowMs - map.EmptySinceMs.Value >= InstanceTimeoutMs)
                    {
                        _expiredMaps.Add(pair.Key);
                    }
                    continue;
                }

                _tickMaps.Add(map);
            }

            foreach (string key in _expiredMaps)
            {
                _maps.Remove(key);
            }

            foreach (MapInstance map in _tickMaps)
            {
                map.Tick(dt, nowMs);
            }
        }

        public void ChangeMap(PlayerEntity player, MapDef def, float x, float y, bool reload = false, bool duel = false)
        {
            MapInstance previous = player.Map;
            if (!duel && !reload && previous?.Def.Id == def.Id)
            {
                previous.Teleport(player, x, y);
                return;
            }

            if ((duel || def.Loai == "INSTANCE") && previous != null && previous.Def.Loai != "INSTANCE" && !previous.IsDuel)
            {
                player.ReturnMapId = previous.Def.Id;
                player.ReturnX = player.X;
                player.ReturnY = player.Y;
            }
            else if (def.Loai != "INSTANCE")
            {
                player.ReturnMapId = null;
            }

            MapInstance map = GetOrCreateMap(def, player.Id, duel);
            previous?.Remove(player, DespawnReason.Leave);
            player.Dir = MoveDir.Stop;
            player.NextGateMs = ClientSession.NowMs() + GateFlow.CooldownMs;
            map.Teleport(player, x, y);
            player.Session.Send(Op.MapChange, 0, new MapEnter
            {
                MapId = def.Id, Channel = map.Channel, X = player.X, Y = player.Y
            });
            map.Add(player);
            QuestFlow.Refresh(player);
        }

        public bool LeaveInstance(PlayerEntity player)
        {
            if (player.Map == null || (!player.Map.IsDuel && player.Map.Def.Loai != "INSTANCE") || !_data.TryGetMap(player.ReturnMapId, out MapDef home))
            {
                return false;
            }

            ChangeMap(player, home, player.ReturnX, player.ReturnY, reload: true);
            return true;
        }

        public bool CanEnterInstance(PlayerEntity player, string mapId, out string error)
        {
            bool allowed = _data.TryGetMap(mapId, out MapDef map) && map.Loai == "INSTANCE"
                && player.Map?.Def.Loai != "INSTANCE" && player.Level >= map.LevelMin;
            if (allowed)
            {
                foreach (var boss in _data.Bosses.Values)
                {
                    if (boss.Spot.MapId == mapId && boss.Mechanic.Code == "DANH_DAN"
                        && !DanhDan.CanEnter(player, ClientSession.NowMs()))
                    {
                        error = ErrorCode.NvChuaDuDieuKien;
                        return false;
                    }
                }
            }
            error = allowed ? null : ErrorCode.KhongHopLe;
            return allowed;
        }

        public void NpcTeleport(ClientSession session, int seq, NpcTeleportReq req)
        {
            if (!_players.TryGetValue(session.PlayerId, out PlayerEntity player) || player.Session != session)
            {
                session.SendError(seq, ErrorCode.KhongHopLe);
                return;
            }

            string error = GateFlow.ResolveNpc(this, player, req, out MapDef dest);
            if (error != null)
            {
                session.SendError(seq, error);
                return;
            }

            float x = dest.Width * 0.5f, y = dest.Height * 0.5f;
            foreach (NpcDef npc in _data.Items.NpcsOf(dest.Id))
            {
                if (npc.HasFunction("RESPAWN_POINT") || npc.HasFunction("TELEPORT"))
                {
                    x = dest.CsvToWorldX(npc.X);
                    y = dest.CsvToWorldY(npc.Y + 1);
                    break;
                }
            }

            session.SendOk(Op.NpcTeleport, seq, null);
            ChangeMap(player, dest, x, y, reload: true);
        }
    }
}
