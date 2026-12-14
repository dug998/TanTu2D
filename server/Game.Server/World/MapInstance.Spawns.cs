using System;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Logging;
using Game.Shared.Map;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    public sealed partial class MapInstance
    {
        private bool _announced;
        private readonly Dictionary<string, List<SpawnDef>> _zonesByMob = new Dictionary<string, List<SpawnDef>>();

        private void SpawnMobs()
        {
            IReadOnlyList<SpawnDef> spawns = _data.SpawnsOf(Def.Id);
            var types = new List<string>();
            SpawnDef leader = null;
            _data.Ranks.TryGetValue("THUONG", out MobRankDef normal);
            foreach (SpawnDef spawn in spawns)
            {
                if (!_data.TryGetMob(spawn.MobId, out MobDef def) || !_data.TryGetAiProfile(def.AiProfile, out _))
                {
                    ServerLog.Warn(Tag, $"{Def.Id} khu {spawn.Khu}: thiếu quái {spawn.MobId} hoặc AI, bỏ qua");
                    continue;
                }

                if (!_zonesByMob.TryGetValue(def.Id, out List<SpawnDef> zones))
                {
                    zones = new List<SpawnDef>();
                    _zonesByMob.Add(def.Id, zones);
                    types.Add(def.Id);
                }
                zones.Add(spawn);
                if (leader == null || leader.Tang != Def.LeaderTier || spawn.Tang == Def.LeaderTier)
                {
                    leader = spawn;
                }

                for (int i = 0; i < spawn.SoCon; i++)
                {
                    SpawnOne(spawn, normal);
                }
            }

            if (types.Count == 0)
            {
                return;
            }

            if (Def.Loai == "BAI" && _data.Ranks.TryGetValue("TINH_ANH", out MobRankDef elite))
            {
                for (int i = 0; i < elite.Count; i++)
                {
                    string id = types[i < types.Count ? i : Random.NextInt(0, types.Count)];
                    SpawnOne(RandomZone(id), elite);
                }
            }

            if (!string.IsNullOrWhiteSpace(Def.LeaderName) && _data.Ranks.TryGetValue("THU_LINH", out MobRankDef chief))
            {
                SpawnOne(leader, chief, Def.LeaderName);
            }

            ServerLog.Info(Tag, $"{Def.Id}: sinh {_mobs.Count} quái từ {spawns.Count} khu");
        }

        private SpawnDef RandomZone(string id)
        {
            List<SpawnDef> zones = _zonesByMob[id];
            return zones[Random.NextInt(0, zones.Count)];
        }

        private void SpawnOne(SpawnDef spawn, MobRankDef rank, string name = null)
        {
            _data.TryGetMob(spawn.MobId, out MobDef def);
            _data.TryGetAiProfile(def.AiProfile, out AiProfileDef profile);
            var mob = new MobEntity(def, profile, spawn, 0, 0, rank, name)
            {
                Map = this,
                RealmIndex = _data.TryGetLevel(def.Level, out LevelStats stats) ? stats.RealmIndex : 0
            };
            SetHome(mob, spawn);
            PlaceInZone(mob);
            MobBrain.StartIdle(mob, Random, 0);
            _mobs.Add(mob);
            _mobsById[mob.Id] = mob;
        }

        private void SetHome(MobEntity mob, SpawnDef spawn)
        {
            Vec2 home = Standable(Def.CsvToWorldX(spawn.TamX), Def.CsvToWorldY(spawn.TamY));
            mob.Spawn = spawn;
            mob.HomeX = home.X;
            mob.HomeY = home.Y;
        }

        private void PlaceInZone(MobEntity mob)
        {
            Vec2 pos = ChoosePosition(mob.HomeX, mob.HomeY, mob.Spawn.BanKinh);
            mob.X = pos.X;
            mob.Y = pos.Y;
            mob.FacingDir = (byte)Random.NextInt(0, MoveDir.Count);
        }

        internal Vec2 ChoosePosition(float homeX, float homeY, float radius)
        {
            for (int i = 0; i < 8; i++)
            {
                double angle = Random.NextFloat() * Math.PI * 2.0;
                float distance = radius * MathF.Sqrt(Random.NextFloat());
                float x = ClampX(homeX + distance * (float)Math.Cos(angle));
                float y = ClampY(homeY + distance * (float)Math.Sin(angle));
                if (MoveCollision.CanStand(Grid, x, y))
                {
                    return new Vec2(x, y);
                }
            }

            return new Vec2(homeX, homeY);
        }

        private static NoticeMsg SpawnNotice(MobEntity mob)
            => new NoticeMsg { Kind = NoticeKind.HeThong, TextId = $"{mob.Name} đã xuất hiện!" };
    }
}
