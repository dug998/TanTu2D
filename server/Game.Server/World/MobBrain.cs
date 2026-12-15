using System;
using Game.Shared.Combat;
using Game.Shared.Map;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Random;

namespace Game.Server.World
{
    /// <summary>
    /// AI quái thường (file 20 §2): đứng yên → đi tuần → đuổi/đánh → quay về; chết → nằm 2 giây → biến mất → hồi sinh.
    /// Số liệu lấy từ ai_profile.csv. Đi vòng vách bằng A* khi đường thẳng bị chặn.
    /// </summary>
    public static class MobBrain
    {
        public const int CorpseMs = 2000;
        private const float ArriveDistance = 0.15f;
        private const double AggroDecayPerSecond = 0.05;
        private const float AggroKeepRange = 10f;

        public static void Tick(MobEntity mob, MapInstance map, long nowMs, float dt)
        {
            if (mob.Warning != null)
            {
                MobSkillFlow.Tick(mob, nowMs);
                return;
            }

            switch (mob.State)
            {
                case MobState.Gone:
                    if (mob.Boss == null && nowMs >= mob.StateUntilMs)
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
                        StartPatrol(mob);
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
                            if (MoveToward(mob, nowMs, mob.PatrolX, mob.PatrolY, patrolSpeed, dt, 0f))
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
                        if (MoveToward(mob, nowMs, mob.HomeX, mob.HomeY, returnSpeed, dt, 0f))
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
            if (attacker is not PlayerEntity source || mob.State == MobState.Return || amount <= 0)
            {
                return;
            }
            mob.Boss?.OnDamage(source, amount, nowMs);
            if (mob.Warning != null && nowMs < mob.ImpactMs)
            {
                mob.HitsDuringCast++;
            }
            if (mob.IsDead)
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
            mob.Path.Clear();
            mob.State = MobState.Idle;
            mob.StateUntilMs = nowMs + random.NextInt(mob.Profile.IdleMinMs, mob.Profile.IdleMaxMs + 1);
            Stop(mob);
        }

        private static void StartPatrol(MobEntity mob)
        {
            if (mob.Profile.PatrolRadius <= 0f)
            {
                mob.StateUntilMs = long.MaxValue;
                return;
            }

            Vec2 patrol = mob.Map.ChoosePosition(mob.HomeX, mob.HomeY, mob.Profile.PatrolRadius);
            mob.PatrolX = patrol.X;
            mob.PatrolY = patrol.Y;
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
            mob.Path.Clear();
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
                if (mob.Boss != null)
                {
                    StartIdle(mob, map.Random, nowMs);
                }
                else
                {
                    StartReturn(mob);
                }
                return;
            }

            if (mob.TargetId != target.Id)
            {
                mob.Path.Clear();
                mob.TargetId = target.Id;
            }
            float distance = mob.DistanceTo(target);
            string[] skills = mob.Boss?.Phase.Skills ?? mob.RankDef?.ExtraSkills;
            if (skills != null)
            {
                foreach (string id in skills)
                {
                    if (MobSkillFlow.TryCast(mob, target, id, nowMs))
                    {
                        Face(mob, target.X - mob.X, target.Y - mob.Y);
                        return;
                    }
                }
            }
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
                MoveToward(mob, nowMs, target.X, target.Y, chaseSpeed, dt, range * 0.9f);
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
            mob.Path.Clear();
            mob.State = MobState.Return;
            mob.TargetId = 0;
            mob.Speed = mob.BaseSpeed * mob.Profile.ReturnSpeedBp / 10000f;
        }

        /// <summary>Đi về điểm (x, y), dừng khi còn cách stopDistance. Trả true khi đã tới.</summary>
        private static bool MoveToward(MobEntity mob, long nowMs, float x, float y, float speed, float dt, float stopDistance)
        {
            var from = new Vec2(mob.X, mob.Y);
            var target = new Vec2(x, y);
            Vec2 delta = target - from;
            float distance = delta.Length;
            if (distance - stopDistance <= ArriveDistance)
            {
                Stop(mob);
                return true;
            }

            float step = Math.Min(speed * dt, distance - stopDistance);
            Vec2 desired = delta * (step / distance);
            Vec2 next = mob.Map.Slide(from.X, from.Y, desired.X, desired.Y);
            if (mob.Map.Grid != null)
            {
                if (mob.PathIndex < mob.Path.Count && (mob.Path[mob.PathIndex] - from).Length <= 0.01f)
                {
                    mob.PathIndex++;
                }

                bool blocked = (next - (from + desired)).LengthSquared > 0.000001f;
                bool stale = mob.PathIndex < mob.Path.Count && (mob.Path[^1] - target).LengthSquared > 1f;
                if ((blocked && mob.PathIndex >= mob.Path.Count || stale) && nowMs >= mob.NextPathMs)
                {
                    mob.NextPathMs = nowMs + 500;
                    mob.PathIndex = 0;
                    if (!GridPathFinder.TryFindPath(mob.Map.Grid, from, target, MoveCollision.BodyHalfExtent, mob.Path))
                    {
                        Stop(mob);
                        if (mob.State == MobState.Engaged && mob.Boss == null)
                        {
                            StartReturn(mob);
                        }
                        return mob.State == MobState.Patrol;
                    }
                }

                if (mob.PathIndex < mob.Path.Count)
                {
                    delta = mob.Path[mob.PathIndex] - from;
                    float length = delta.Length;
                    Vec2 travel = length <= step ? delta : delta * (step / length);
                    next = mob.Map.Slide(from.X, from.Y, travel.X, travel.Y);
                    if (next == from)
                    {
                        mob.Path.Clear();
                    }
                }
            }

            mob.X = next.X;
            mob.Y = next.Y;
            SetDir(mob, MoveDir.FromVector(delta.X, delta.Y));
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

            Vec2 next = mob.Map.Slide(mob.X, mob.Y, dx / distance * speed * dt, dy / distance * speed * dt);
            mob.X = next.X;
            mob.Y = next.Y;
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
