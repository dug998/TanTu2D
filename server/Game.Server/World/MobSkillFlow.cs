using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Logging;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Skill;

namespace Game.Server.World
{
    public static class MobSkillFlow
    {
        private static readonly ConcurrentDictionary<string, byte> Missing = new();

        private static void WarnOnce(string id)
        {
            if (Missing.TryAdd(id, 0))
            {
                ServerLog.Warn("CHIEU_QUAI", $"Bỏ qua chiêu hoặc hiệu ứng chưa hỗ trợ {id}");
            }
        }

        public static bool TryCast(MobEntity mob, PlayerEntity target, string id, long now, bool force = false)
        {
            if (mob.Warning != null || mob.IsDead || mob.Immune || target.Map != mob.Map || target.Untargetable)
            {
                return false;
            }
            if (!mob.Map.Data.MobSkills.TryGetValue(id, out var skill))
            {
                WarnOnce(id);
                return false;
            }
            if (!force && (mob.Buffs.BlocksSkill || mob.Cooldowns != null
                && mob.Cooldowns.TryGetValue(id, out long ready) && now < ready))
            {
                return false;
            }

            var origin = new Vec2(mob.X, mob.Y);
            var delta = new Vec2(target.X, target.Y) - origin;
            Vec2 dir = SkillGeometry.Normalize(delta);
            float[] points = Array.Empty<float>();
            if (skill.Shape == SkillShape.TronDiem)
            {
                points = new float[skill.Points * 2];
                Vec2 center = origin + dir * Math.Min(delta.Length, skill.Length);
                for (int i = 0; i < points.Length; i += 2)
                {
                    Vec2 point = center;
                    if (i > 0)
                    {
                        float angle = mob.Map.Random.NextFloat() * MathF.Tau;
                        point += new Vec2(MathF.Cos(angle), MathF.Sin(angle)) * (1.5f * mob.Map.Random.NextFloat());
                        if ((point - origin).Length > skill.Length)
                        {
                            point = origin + SkillGeometry.Normalize(point - origin) * skill.Length;
                        }
                    }
                    points[i] = point.X;
                    points[i + 1] = point.Y;
                }
            }

            mob.Warning = new MobSkillWarn
            {
                MobId = mob.Id, SkillId = id, Shape = (byte)skill.Shape, X = origin.X, Y = origin.Y,
                DirX = dir.X, DirY = dir.Y, Length = skill.Length, Width = skill.Width,
                Radius = skill.Radius, AngleDeg = skill.Angle, Points = points, WarnMs = skill.WarnMs
            };
            mob.Dir = MoveDir.Stop;
            mob.MoveDirty = true;
            mob.Path.Clear();
            mob.Cooldowns ??= new Dictionary<string, long>();
            mob.Cooldowns[id] = now + skill.CooldownMs;
            mob.ImpactMs = now + skill.WarnMs;
            mob.HitsDuringCast = 0;
            mob.Map.Broadcast(PacketCodec.Encode(Op.MobSkillWarn, 0, now, mob.Warning));
            return true;
        }

        public static bool Contains(MobSkillWarn w, Vec2 p)
        {
            var origin = new Vec2(w.X, w.Y);
            var dir = new Vec2(w.DirX, w.DirY);
            switch ((SkillShape)w.Shape)
            {
                case SkillShape.Thang:
                case SkillShape.Luot:
                    return SkillGeometry.InLine(origin, dir, w.Length, w.Width, p, 0);
                case SkillShape.Non:
                    return SkillGeometry.InCone(origin, dir, w.Radius, w.AngleDeg, p, 0);
                case SkillShape.TronQuanh:
                    return SkillGeometry.InCircle(origin, w.Radius, p, 0);
                case SkillShape.TronDiem:
                    for (int i = 0; i + 1 < w.Points.Length; i += 2)
                    {
                        if (SkillGeometry.InCircle(new Vec2(w.Points[i], w.Points[i + 1]), w.Radius, p, 0))
                        {
                            return true;
                        }
                    }
                    return false;
                default:
                    return false;
            }
        }

        public static void Tick(MobEntity mob, long now)
        {
            var w = mob.Warning;
            if (w == null || now < mob.ImpactMs)
            {
                return;
            }
            var skill = mob.Map.Data.MobSkills[w.SkillId];
            bool interrupted = mob.HitsDuringCast >= 3 && Array.IndexOf(skill.Effects, "EF_B101_HOI") >= 0;
            Finish(mob, interrupted, now);
            if (interrupted)
            {
                return;
            }
            if (skill.Shape == SkillShape.Luot)
            {
                var pos = mob.Map.Slide(w.X, w.Y, w.DirX * w.Length, w.DirY * w.Length);
                mob.X = pos.X;
                mob.Y = pos.Y;
                mob.MoveDirty = true;
            }
            foreach (string id in skill.Effects)
            {
                if (!mob.Map.Data.Skills.TryGetEffect(id, out var effect))
                {
                    WarnOnce(id);
                    continue;
                }
                if (effect.MucTieu == "SELF" || skill.Shape == SkillShape.Buff)
                {
                    Apply(mob, mob, effect, now);
                    continue;
                }
                for (int i = mob.Map.Players.Count - 1; i >= 0; i--)
                {
                    var p = mob.Map.Players[i];
                    if (!p.Untargetable && Contains(w, new Vec2(p.X, p.Y)))
                    {
                        Apply(mob, p, effect, now);
                    }
                }
            }
        }

        internal static void Apply(MobEntity mob, Combatant target, SkillEffectRow effect, long now)
        {
            if (!SkillFlow.ApplyMobEffect(mob, target, effect, now))
            {
                WarnOnce(effect.Id);
            }
        }

        internal static void SendRemaining(MobEntity mob, PlayerEntity player, long now)
        {
            if (mob.Warning is not { } warning || mob.ImpactMs <= now)
            {
                return;
            }

            int original = warning.WarnMs;
            warning.WarnMs = (int)(mob.ImpactMs - now);
            try
            {
                player.Session.Send(Op.MobSkillWarn, 0, warning);
            }
            finally
            {
                warning.WarnMs = original;
            }
        }

        internal static void Finish(MobEntity mob, bool interrupted, long now)
        {
            if (mob.Warning == null)
            {
                return;
            }
            var hit = new MobSkillHit { MobId = mob.Id, SkillId = mob.Warning.SkillId, Interrupted = interrupted };
            mob.Warning = null;
            mob.Map.Broadcast(PacketCodec.Encode(Op.MobSkillHit, 0, now, hit));
        }

        internal static long Absorb(Combatant target, long damage, long now)
        {
            if (target is not MobEntity mob || mob.Shield <= 0)
            {
                return damage;
            }
            if (mob.Buffs.Get(mob.ShieldBuff) is not { } buff || buff.ExpireMs <= now)
            {
                mob.Shield = 0;
                return damage;
            }
            long absorbed = Math.Min(mob.Shield, damage);
            mob.Shield -= absorbed;
            if (mob.Shield == 0)
            {
                mob.Buffs.Remove(mob.ShieldBuff);
                mob.Map.BroadcastBuff(mob.Id, mob.ShieldBuff, 0, 0, BuffOp.Remove, now);
            }
            return damage - absorbed;
        }
    }
}
