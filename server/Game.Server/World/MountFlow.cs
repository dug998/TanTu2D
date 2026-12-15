using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    public static class MountFlow
    {
        // Thẻ tồn tại Lừa xám, +20% tốc chạy cho tọa kỵ mặt đất.
        public const int MountDatSpeedBp = 2000;
        private const long RideLockMs = 5000;

        public static float Speed(PlayerEntity p)
        {
            return p.Quests.Riding.Length > 0 && p.World.Data.Quests.Mounts.TryGetValue(p.Quests.Riding, out var type)
                && type == "DAT" ? p.Speed * (10000 + MountDatSpeedBp) / 10000 : p.Speed;
        }

        public static string Ride(PlayerEntity p, string id, long now)
        {
            if (id.Length > 0)
            {
                if (!p.Quests.Mounts.Contains(id) || p.IsDead || p.Kiep != null)
                {
                    return ErrorCode.KhongHopLe;
                }
                if (now - p.LastCombatMs < RideLockMs)
                {
                    return ErrorCode.DangChienDau;
                }
            }

            if (p.Quests.Riding != id)
            {
                p.Quests.Riding = id;
                p.SaveDirty = p.Quests.Dirty = true;
                p.Map.Broadcast(PacketCodec.Encode(Op.EntitySpawn, 0, now, new EntitySpawn { Entity = p.ToView() }));
            }
            return null;
        }
    }
}
