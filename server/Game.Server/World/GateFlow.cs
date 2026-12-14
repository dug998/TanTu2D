using Game.Server.Data;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    public static class GateFlow
    {
        // Tự quyết M4: bán kính cổng, khoảng lùi, nhịp kiểm và thời gian chặn lặp.
        private const float TriggerRadius = 1.2f;
        private const int Inset = 2;
        private const int CheckMs = 200;
        public const int CooldownMs = 1500;
        private const int NoticeMs = 3000;
        private const float NpcRange = 3f;
        private const string Home = "SECT_HOME";

        public static void Tick(PlayerEntity player, long nowMs)
        {
            if (player.IsDead || player.Kiep != null || player.World == null || nowMs < player.NextGateMs)
            {
                return;
            }

            player.NextGateMs = nowMs + CheckMs;
            MapDef source = player.Map.Def;
            foreach (GateDef gate in source.Gates)
            {
                if (player.DistanceTo(source.CsvToWorldX(gate.X), source.CsvToWorldY(gate.Y)) > TriggerRadius)
                {
                    continue;
                }

                if (player.Level < gate.LevelMin)
                {
                    if (nowMs >= player.NextGateNoticeMs)
                    {
                        player.NextGateNoticeMs = nowMs + NoticeMs;
                        player.Session.Send(Op.Notice, 0, new NoticeMsg
                        {
                            Kind = NoticeKind.Toast, TextId = $"Cần đạt cấp {gate.LevelMin} để qua"
                        });
                    }
                    return;
                }

                // Lớp 1 dùng chung cách qua cổng cho DI_BO, PHI_KIEM, CAU_TREO và AN.
                MapDef dest = gate.Destination;
                if (source.Loai == "INSTANCE")
                {
                    player.World.LeaveInstance(player);
                }
                else
                {
                    if (dest.Loai == "INSTANCE" && !player.World.CanEnterInstance(player, dest.Id, out _))
                    {
                        return;
                    }

                    int x = gate.DestX + (gate.Direction == "TAY" ? Inset : gate.Direction == "DONG" ? -Inset : 0);
                    int y = gate.DestY + (gate.Direction == "BAC" ? Inset : gate.Direction == "NAM" ? -Inset : 0);
                    player.World.ChangeMap(player, dest, dest.CsvToWorldX(x), dest.CsvToWorldY(y));
                }

                player.NextGateMs = nowMs + CooldownMs;
                return;
            }
        }

        public static string ResolveNpc(GameWorld world, PlayerEntity player, NpcTeleportReq req, out MapDef dest)
        {
            dest = null;
            if (player.IsDead || player.Kiep != null || player.Map == null)
            {
                return ErrorCode.KhongHopLe;
            }

            MapDef source = player.Map.Def;
            foreach (NpcDef npc in world.Data.Items.NpcsOf(source.Id))
            {
                if (npc.Id != req.NpcId)
                {
                    continue;
                }

                if (player.DistanceTo(source.CsvToWorldX(npc.X), source.CsvToWorldY(npc.Y)) > NpcRange)
                {
                    return ErrorCode.XaNpc;
                }

                if (npc.HasFunction("DUNGEON_ENTRY"))
                {
                    if (!npc.HasReference(req.MapId) || !req.MapId.StartsWith("MAP_", System.StringComparison.Ordinal))
                    {
                        return ErrorCode.KhongHopLe;
                    }

                    if (!world.CanEnterInstance(player, req.MapId, out string error))
                    {
                        return error;
                    }

                    world.Data.TryGetMap(req.MapId, out dest);
                    return null;
                }

                if (!npc.HasFunction("TELEPORT"))
                {
                    return ErrorCode.KhongHopLe;
                }

                if (npc.VaiTro == "TRUYENTONG_TONG")
                {
                    return req.MapId == "MAP_002" && world.Data.TryGetMap(req.MapId, out dest)
                        ? null : ErrorCode.KhongHopLe;
                }

                if (!string.IsNullOrEmpty(npc.SectId))
                {
                    return ErrorCode.KhongHopLe;
                }

                if (req.MapId == Home)
                {
                    if (string.IsNullOrEmpty(player.Record.SectId))
                    {
                        return ErrorCode.ChuaCoPhai;
                    }

                    dest = world.Data.SectHome(player.Record.SectId);
                    return dest == null ? ErrorCode.KhongHopLe : null;
                }

                if (npc.HasFunction("SECT_GUIDE") || !world.Data.TryGetMap(req.MapId, out dest)
                    || dest.Loai is not ("THON" or "THANH" or "BAI") || player.Level < dest.LevelMin)
                {
                    return ErrorCode.KhongHopLe;
                }

                return null;
            }

            return ErrorCode.XaNpc;
        }
    }
}
