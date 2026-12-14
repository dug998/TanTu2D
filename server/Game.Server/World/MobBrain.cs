using System;
using Game.Shared.Combat;
using Game.Shared.Net;
using Game.Shared.Random;

namespace Game.Server.World
{
    /// <summary>
    /// AI quái thường (file 20 §2): đứng yên → đi tuần → đuổi/đánh → quay về; chết → nằm 2 giây → biến mất → hồi sinh.
    /// Số liệu lấy từ ai_profile.csv. Chưa có lưới va chạm (M4) nên đi thẳng, chưa tìm đường A*.
    /// </summary>
    public static class MobBrain
    {
        public const int CorpseMs = 2000;
        private const float ArriveDistance = 0.15f;
        private const double AggroDecayPerSecond = 0.05;
        private const float AggroKeepRange = 10f;

        public static void Tick(MobEntity mob, MapInstance map, long nowMs, float dt)
        {
            switch (mob.State)
            {
                case MobState.Gone:
                    if (nowMs >= mob.StateUntilMs)
                    {
                        map.RespawnMob(mob, nowMs);
                    }

                    break;
                case MobState.Dead:
                    if (nowMs >= mob.StateUntilMs)
                    {
                        map.HideDeadMob(mob, nowMs);
                    }

                    break;
                case MobState.Idle:
                    if (!TryAggroOnSight(mob, map, nowMs) && !mob.Buffs.BlocksMove && nowMs >= mob.StateUntilMs)
                    {
                        StartPatrol(mob, map.Random);
                    }

                    break;
                case MobState.Patrol:
                    if (!TryAggroOnSight(mob, map, nowMs))
                    {
                        if (mob.Buffs.BlocksMove)
                        {
                            Stop(mob);
                        }
                        else
                        {
                            float patrolSpeed = MapInstance.ComputeEffectiveSpeed(mob.BaseSpeed, mob.Buffs);
                            mob.Speed = patrolSpeed;
                            if (MoveToward(mob, mob.PatrolX, mob.PatrolY, patrolSpeed, dt, 0f))
                            {
                                StartIdle(mob, map.Random, nowMs);
                            }
                        }
                    }

                    break;
                case MobState.Engaged:
                    TickEngaged(mob, map, nowMs, dt);
                    break;
                case MobState.Return:
                    if (mob.Buffs.BlocksMove)
                    {
                        Stop(mob);
                    }
                    else
                    {
                        float returnSpeed = MapInstance.ComputeEffectiveSpeed(mob.BaseSpeed * mob.Profile.ReturnSpeedBp / 10000f, mob.Buffs);
                        mob.Speed = returnSpeed;
                        if (MoveToward(mob, mob.HomeX, mob.HomeY, returnSpeed, dt, 0f))
                        {
                            mob.Speed = mob.BaseSpeed;
                            mob.Aggro.Clear();
                            mob.TargetId = 0;
                            map.HealFull(mob, nowMs);
                            StartIdle(mob, map.Random, nowMs);
                        }
                    }

                    break;
            }
        }

        /// <summary>Quái bị đánh: cộng thù 1 điểm / 1 sát thương, chưa đánh nhau thì vào trạng thái đuổi.</summary>
        public static void OnDamaged(MobEntity mob, Combatant attacker, long amount, long nowMs)
        {
            if (!(attacker is PlayerEntity) || mob.State == MobState.Return || mob.IsDead)
            {
                return;
            }

            mob.Aggro.TryGetValue(attacker.Id, out double points);
            mob.Aggro[attacker.Id] = points + amount;
            if (mob.State != MobState.Engaged)
            {
                Engage(mob, nowMs);
            }
        }

        public static void StartIdle(MobEntity mob, IRandom random, long nowMs)
        {
            mob.State = MobState.Idle;
            mob.StateUntilMs = nowMs + random.NextInt(mob.Profile.IdleMinMs, mob.Profile.IdleMaxMs + 1);
            Stop(mob);
        }

        private static void StartPatrol(MobEntity mob, IRandom random)
        {
            if (mob.Profile.PatrolRadius <= 0f)
            {
                mob.StateUntilMs = long.MaxValue;
                return;
            }

            double angle = random.NextFloat() * Math.PI * 2.0;
            float radius = mob.Profile.PatrolRadius * MathF.Sqrt(random.NextFloat());
            mob.PatrolX = mob.HomeX + radius * (float)Math.Cos(angle);
            mob.PatrolY = mob.HomeY + radius * (float)Math.Sin(angle);
            mob.Map.ClampToMap(mob.PatrolX, mob.PatrolY, out float x, out float y);
            mob.PatrolX = x;
            mob.PatrolY = y;
            mob.State = MobState.Patrol;
        }

        private static bool TryAggroOnSight(MobEntity mob, MapInstance map, long nowMs)
        {
            if (!mob.Profile.Aggressive)
            {
                return false;
            }

            PlayerEntity nearest = null;
            float best = mob.Profile.DetectRange;
            foreach (PlayerEntity player in map.Players)
            {
                if (player.Untargetable)
                {
                    continue;
                }

                float distance = mob.DistanceTo(player);
                if (distance <= best)
                {
                    best = distance;
                    nearest = player;
                }
            }

            if (nearest == null)
            {
                return false;
            }

            mob.Aggro[nearest.Id] = 1.0;
            Engage(mob, nowMs);
            return true;
        }

        private static void Engage(MobEntity mob, long nowMs)
        {
            mob.State = MobState.Engaged;
            mob.LastDealtMs = nowMs;
            mob.Speed = mob.BaseSpeed;
        }

        private static void TickEngaged(MobEntity mob, MapInstance map, long nowMs, float dt)
        {
            DecayAggro(mob, map, dt);
            PlayerEntity target = SelectTarget(mob, map);
            bool tooFar = mob.Profile.Leash > 0f && Distance(mob.X, mob.Y, mob.HomeX, mob.HomeY) > mob.Profile.Leash;
            bool gaveUp = mob.Profile.GiveUpMs > 0 && nowMs - mob.LastDealtMs > mob.Profile.GiveUpMs;
            if (target == null || tooFar || gaveUp)
            {
                StartReturn(mob);
                return;
            }

            mob.TargetId = target.Id;
            float distance = mob.DistanceTo(target);
            float range = mob.Profile.AttackRange;
            if (mob.Buffs.BlocksMove)
            {
                Stop(mob);
            }
            else if (distance > range)
            {
                // Dừng hơi trong tầm để lần tick sau không lọt ra ngoài vì mục tiêu nhích.
                float chaseSpeed = MapInstance.ComputeEffectiveSpeed(mob.BaseSpeed, mob.Buffs);
                mob.Speed = chaseSpeed;
                MoveToward(mob, target.X, target.Y, chaseSpeed, dt, range * 0.9f);
            }
            else if (mob.Profile.KeepDistance > 0f && distance < mob.Profile.KeepDistance)
            {
                float kiteSpeed = MapInstance.ComputeEffectiveSpeed(mob.BaseSpeed, mob.Buffs);
                mob.Speed = kiteSpeed;
                MoveAway(mob, target.X, target.Y, kiteSpeed, dt);
            }
            else
            {
                Stop(mob);
                Face(mob, target.X - mob.X, target.Y - mob.Y);
            }

            if (!mob.Buffs.BlocksAttack && distance <= range && nowMs >= mob.NextAttackMs)
            {
                mob.NextAttackMs = nowMs + mob.Profile.AttackCycleMs;
                map.ResolveAttack(mob, target, StatBlock.BaseBp, nowMs);
            }
        }

        /// <summary>Người có điểm thù cao nhất; chỉ đổi khi vượt điểm người hiện tại theo doi_muc_tieu_bp.</summary>
        private static PlayerEntity SelectTarget(MobEntity mob, MapInstance map)
        {
            PlayerEntity current = null;
            double currentPoints = 0;
            if (mob.TargetId != 0 && mob.Aggro.TryGetValue(mob.TargetId, out double points)
                && map.TryGetPlayer(mob.TargetId, out PlayerEntity player) && !player.Untargetable)
            {
                current = player;
                currentPoints = points;
            }

            PlayerEntity best = null;
            double bestPoints = 0;
            foreach (var pair in mob.Aggro)
            {
                if (pair.Key == mob.TargetId || !map.TryGetPlayer(pair.Key, out PlayerEntity candidate) || candidate.Untargetable)
                {
                    continue;
                }

                if (best == null || pair.Value > bestPoints)
                {
                    best = candidate;
                    bestPoints = pair.Value;
                }
            }

            if (current == null)
            {
                return best;
            }

            if (best != null && bestPoints > currentPoints * mob.Profile.SwitchTargetBp / 10000.0)
            {
                return best;
            }

            return current;
        }

        /// <summary>Điểm thù giảm 5% mỗi giây với người đã ra khỏi 10 ô hoặc đã rời map.</summary>
        private static void DecayAggro(MobEntity mob, MapInstance map, float dt)
        {
            if (mob.Aggro.Count == 0)
            {
                return;
            }

            double factor = 1.0 - AggroDecayPerSecond * dt;
            long[] ids = map.TakeIdBuffer(mob.Aggro.Count);
            int count = 0;
            foreach (long id in mob.Aggro.Keys)
            {
                ids[count++] = id;
            }

            for (int i = 0; i < count; i++)
            {
                long id = ids[i];
                if (!map.TryGetPlayer(id, out PlayerEntity player) || player.Untargetable)
                {
                    mob.Aggro.Remove(id);
                }
                else if (mob.DistanceTo(player) > AggroKeepRange)
                {
                    mob.Aggro[id] *= factor;
                }
            }
        }

        private static void StartReturn(MobEntity mob)
        {
            mob.State = MobState.Return;
            mob.TargetId = 0;
            mob.Speed = mob.BaseSpeed * mob.Profile.ReturnSpeedBp / 10000f;
        }

        /// <summary>Đi về điểm (x, y), dừng khi còn cách stopDistance. Trả true khi đã tới.</summary>
        private static bool MoveToward(MobEntity mob, float x, float y, float speed, float dt, float stopDistance)
        {
            float dx = x - mob.X;
            float dy = y - mob.Y;
            float distance = MathF.Sqrt(dx * dx + dy * dy);
            float remaining = distance - stopDistance;
            if (remaining <= ArriveDistance)
            {
                Stop(mob);
                return true;
            }

            float step = Math.Min(speed * dt, remaining);
            mob.Map.ClampToMap(mob.X + dx / distance * step, mob.Y + dy / distance * step, out float nx, out float ny);
            mob.X = nx;
            mob.Y = ny;
            SetDir(mob, MoveDir.FromVector(dx, dy));
            return false;
        }

        private static void MoveAway(MobEntity mob, float x, float y, float speed, float dt)
        {
            float dx = mob.X - x;
            float dy = mob.Y - y;
            float distance = MathF.Sqrt(dx * dx + dy * dy);
            if (distance < 0.01f)
            {
                dx = 1f;
                distance = 1f;
            }

            mob.Map.ClampToMap(mob.X + dx / distance * speed * dt, mob.Y + dy / distance * speed * dt, out float nx, out float ny);
            mob.X = nx;
            mob.Y = ny;
            SetDir(mob, MoveDir.FromVector(dx, dy));
        }

        private static void Stop(MobEntity mob) => SetDir(mob, MoveDir.Stop);

        private static void Face(MobEntity mob, float dx, float dy)
        {
            byte dir = MoveDir.FromVector(dx, dy);
            if (dir != MoveDir.Stop && dir != mob.FacingDir)
            {
                mob.FacingDir = dir;
                mob.MoveDirty = true;
            }
        }

        private static void SetDir(MobEntity mob, byte dir)
        {
            if (dir != MoveDir.Stop)
            {
                mob.FacingDir = dir;
                mob.MoveDirty = true;
            }
            else if (mob.Dir != MoveDir.Stop)
            {
                mob.MoveDirty = true;
            }

            mob.Dir = dir;
        }

        private static float Distance(float x1, float y1, float x2, float y2)
        {
            float dx = x2 - x1;
            float dy = y2 - y1;
            return MathF.Sqrt(dx * dx + dy * dy);
        }
    }
}
