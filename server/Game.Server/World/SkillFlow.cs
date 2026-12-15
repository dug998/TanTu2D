using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Logging;
using Game.Shared.Combat;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Skill;

namespace Game.Server.World
{
    /// <summary>
    /// Luồng tung chiêu và xử lý hiệu ứng kỹ năng trên server (file 03 §2.4–2.7, file 43 §2).
    /// Chỉ gọi trên luồng game; không giữ danh sách dùng chung giữa các map.
    /// </summary>
    public static class SkillFlow
    {
        private const string Tag = "CHIEU";
        private const string SlowBuffId = "BUFF_CHAM";
        private const int BossSlowBp = 5000;
        private const float MobBodyRadius = 0.4f;
        private const float RangeTolerance = 0.5f;
        private const float DashHitWidth = 1f;
        private const float MinZoneLineWidth = 1f;
        private const int MaxAreaTargets = 10;
        private const float DirEpsilonSq = 1e-5f;

        private static readonly ConcurrentDictionary<string, byte> WarnedUnknownTypes =
            new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Thi triển kỹ năng cho người chơi. Trả mã lỗi (<see cref="ErrorCode"/>), null = thành công.</summary>
        public static string Cast(MapInstance map, StaticData data, PlayerEntity p, CastReq req, long nowMs)
            => Cast(map, data, p, req, nowMs, req != null ? req.Seq : 0);

        /// <summary>Thi triển kỹ năng với seq gói tin từ client. Trả mã lỗi, null = thành công.</summary>
        public static string Cast(MapInstance map, StaticData data, PlayerEntity p, CastReq req, long nowMs, int packetSeq)
        {
            if (map == null || data == null || p == null)
            {
                return ErrorCode.KhongHopLe;
            }

            if (p.IsDead)
            {
                return ErrorCode.DangChet;
            }

            if (p.Kiep != null)
            {
                return ErrorCode.KiepDangDien;
            }

            string skillId = req != null ? req.SkillId : null;
            if (string.IsNullOrEmpty(skillId)
                || !p.SkillLevels.TryGetValue(skillId, out int skillLevel)
                || skillLevel <= 0
                || !data.Skills.TryGetSkill(skillId, out SkillRow skill)
                || !skill.Active)
            {
                return ErrorCode.ChuaHocChieu;
            }

            if (p.Buffs.BlocksSkill)
            {
                return ErrorCode.BiKhongChe;
            }

            if (p.SkillReadyMs.TryGetValue(skill.Id, out long readyMs) && nowMs < readyMs)
            {
                return ErrorCode.HoiChieu;
            }

            long mpCost = SkillMath.MpCost(p.MpMax, skill.LinhLucBp);
            if (p.Mp < mpCost)
            {
                return ErrorCode.ThieuLinhLuc;
            }

            string aimError = ResolveAim(map, p, skill, req, out MobEntity mainTarget, out Vec2 aimPoint, out Vec2 dir);
            if (aimError != null)
            {
                return aimError;
            }

            Vec2 origin = new Vec2(p.X, p.Y);
            p.Mp -= mpCost;
            p.SkillReadyMs[skill.Id] = nowMs + skill.CdMs;

            if (!string.Equals(skill.Chon, "SELF", StringComparison.OrdinalIgnoreCase))
            {
                byte facing = MoveDir.FromVector(dir.X, dir.Y);
                if (facing != MoveDir.Stop)
                {
                    p.FacingDir = facing;
                }
            }

            Vec2 castEnd = ComputeCastEndPoint(map, data, p, skill, origin, aimPoint, dir);
            int castSeq = req.Seq != 0 ? req.Seq : packetSeq;
            p.Session?.SendOk(Op.Cast, packetSeq, new CastOk
            {
                Seq = castSeq,
                SkillId = skill.Id,
                CdMs = skill.CdMs,
                Mp = p.Mp,
                MpMax = p.MpMax
            });

            map.Broadcast(PacketCodec.Encode(Op.CastStart, 0, nowMs, new CastStart
            {
                CasterId = p.Id,
                SkillId = skill.Id,
                TargetId = mainTarget != null ? mainTarget.Id : 0L,
                FromX = origin.X,
                FromY = origin.Y,
                ToX = castEnd.X,
                ToY = castEnd.Y,
                DirX = dir.X,
                DirY = dir.Y,
                CastMs = skill.VanChieuMs,
                HitDelayMs = 0
            }));

            List<MobEntity> areaTargets = map.AreaTargetBuffer;
            List<float> distSq = map.AreaDistSqBuffer;
            areaTargets.Clear();
            distSq.Clear();

            if (skill.Shape != SkillShape.Luot)
            {
                CollectSkillAreaTargets(map, skill, origin, aimPoint, dir, mainTarget, areaTargets, distSq);
            }
            else
            {
                // Với LUOT, mục tiêu được xác định sau khi thực hiện DASH.
                mainTarget = null;
            }

            Vec2 dashFrom = origin;
            Vec2 dashEnd = origin;
            bool dashed = false;

            string[] effects = skill.Effects;
            if (effects != null)
            {
                for (int i = 0; i < effects.Length; i++)
                {
                    string effectId = effects[i];
                    if (string.IsNullOrEmpty(effectId) || IsZoneChildEffect(data, skill, effectId))
                    {
                        continue;
                    }

                    if (!data.Skills.TryGetEffect(effectId, out SkillEffectRow effect))
                    {
                        continue;
                    }

                    ExecuteEffect(
                        map,
                        data,
                        p,
                        skill,
                        effect,
                        skillLevel,
                        nowMs,
                        origin,
                        aimPoint,
                        dir,
                        ref dashFrom,
                        ref dashEnd,
                        ref dashed,
                        ref mainTarget,
                        areaTargets,
                        distSq);
                }
            }

            return null;
        }

        /// <summary>Chạy nhịp cho mọi vùng kỹ năng đang tồn tại trên bản đồ.</summary>
        public static void TickZones(MapInstance map, StaticData data, long nowMs)
        {
            List<SkillZone> zones = map.ActiveZones;
            if (zones.Count == 0)
            {
                return;
            }

            List<MobEntity> targets = map.AreaTargetBuffer;
            List<float> distSq = map.AreaDistSqBuffer;

            for (int i = zones.Count - 1; i >= 0; i--)
            {
                SkillZone zone = zones[i];
                if (!map.TryGetPlayer(zone.OwnerId, out PlayerEntity owner))
                {
                    zones.RemoveAt(i);
                    continue;
                }

                while (nowMs >= zone.NextTickMs && zone.NextTickMs <= zone.ExpireMs)
                {
                    CollectZoneTargets(map, zone, targets, distSq);
                    for (int c = 0; c < zone.ChildEffectIds.Length; c++)
                    {
                        if (data.Skills.TryGetEffect(zone.ChildEffectIds[c], out SkillEffectRow childEffect))
                        {
                            ExecuteZoneChildEffect(map, data, owner, childEffect, zone.SkillLevel, nowMs, targets);
                        }
                    }

                    zone.NextTickMs += zone.IntervalMs;
                }

                if (nowMs >= zone.ExpireMs)
                {
                    zones.RemoveAt(i);
                }
            }
        }

        private static string ResolveAim(
            MapInstance map,
            PlayerEntity p,
            SkillRow skill,
            CastReq req,
            out MobEntity mainTarget,
            out Vec2 aimPoint,
            out Vec2 dir)
        {
            Vec2 origin = new Vec2(p.X, p.Y);
            float range = SkillMath.Tiles(skill.TamX100);
            mainTarget = null;

            string chon = skill.Chon ?? "";
            if (string.Equals(chon, "ENEMY", StringComparison.OrdinalIgnoreCase))
            {
                float maxRange = range + RangeTolerance;
                if (req.TargetId != 0
                    && map.TryGetMob(req.TargetId, out MobEntity explicitMob)
                    && !explicitMob.IsDead
                    && explicitMob.Visible)
                {
                    if (p.DistanceTo(explicitMob) > maxRange)
                    {
                        aimPoint = origin;
                        dir = GetFacingVector(p.FacingDir);
                        return ErrorCode.NgoaiTam;
                    }

                    mainTarget = explicitMob;
                }
                else
                {
                    mainTarget = FindNearestMobInRange(map, p, maxRange);
                    if (mainTarget == null)
                    {
                        aimPoint = origin;
                        dir = GetFacingVector(p.FacingDir);
                        return ErrorCode.MucTieuSai;
                    }
                }

                aimPoint = new Vec2(mainTarget.X, mainTarget.Y);
                Vec2 delta = aimPoint - origin;
                dir = delta.LengthSquared > DirEpsilonSq ? SkillGeometry.Normalize(delta) : GetFacingVector(p.FacingDir);
                return null;
            }

            if (string.Equals(chon, "POINT", StringComparison.OrdinalIgnoreCase))
            {
                Vec2 rawPoint;
                if (req.TargetId != 0
                    && map.TryGetMob(req.TargetId, out MobEntity targetMob)
                    && !targetMob.IsDead
                    && targetMob.Visible)
                {
                    mainTarget = targetMob;
                    rawPoint = new Vec2(targetMob.X, targetMob.Y);
                }
                else
                {
                    rawPoint = new Vec2(req.X, req.Y);
                }

                Vec2 delta = rawPoint - origin;
                float distSq = delta.LengthSquared;
                if (distSq > DirEpsilonSq)
                {
                    dir = SkillGeometry.Normalize(delta);
                    float dist = (float)Math.Sqrt(distSq);
                    Vec2 clamped = range > 0f && dist > range ? origin + dir * range : rawPoint;
                    map.ClampToMap(clamped.X, clamped.Y, out float cx, out float cy);
                    aimPoint = new Vec2(cx, cy);
                }
                else
                {
                    dir = GetFacingVector(p.FacingDir);
                    aimPoint = origin;
                }

                return null;
            }

            // SELF hoặc kiểu mặc định: tại vị trí bản thân theo hướng nhìn hiện tại.
            aimPoint = origin;
            dir = GetFacingVector(p.FacingDir);
            return null;
        }

        private static MobEntity FindNearestMobInRange(MapInstance map, PlayerEntity p, float maxRange)
        {
            MobEntity nearest = null;
            float bestDistSq = maxRange * maxRange;
            IReadOnlyList<MobEntity> mobs = map.Mobs;
            for (int i = 0; i < mobs.Count; i++)
            {
                MobEntity mob = mobs[i];
                if (!IsValidEnemy(mob))
                {
                    continue;
                }

                float dx = mob.X - p.X;
                float dy = mob.Y - p.Y;
                float dSq = dx * dx + dy * dy;
                if (dSq <= bestDistSq)
                {
                    bestDistSq = dSq;
                    nearest = mob;
                }
            }

            return nearest;
        }

        private static Vec2 ComputeCastEndPoint(
            MapInstance map,
            StaticData data,
            PlayerEntity p,
            SkillRow skill,
            Vec2 origin,
            Vec2 aimPoint,
            Vec2 dir)
        {
            string[] effects = skill.Effects;
            if (effects != null)
            {
                for (int i = 0; i < effects.Length; i++)
                {
                    if (data.Skills.TryGetEffect(effects[i], out SkillEffectRow ef)
                        && string.Equals(ef.Loai, "DASH", StringComparison.OrdinalIgnoreCase))
                    {
                        Vec2 dashDir = ComputeDashDirection(p, skill, dir);
                        float distance = SkillMath.Tiles(ef.KhoangCachX100);
                        Vec2 rawEnd = SkillGeometry.ResolveDash(map.Grid, origin, dashDir, distance);
                        map.ClampToMap(rawEnd.X, rawEnd.Y, out float endX, out float endY);
                        return new Vec2(endX, endY);
                    }
                }
            }

            return aimPoint;
        }

        private static Vec2 ComputeDashDirection(PlayerEntity p, SkillRow skill, Vec2 castDir)
        {
            if (string.Equals(skill.HuongLuot, "LUI", StringComparison.OrdinalIgnoreCase))
            {
                Vec2 facing = GetFacingVector(p.FacingDir);
                return new Vec2(-facing.X, -facing.Y);
            }

            return castDir.LengthSquared > DirEpsilonSq ? SkillGeometry.Normalize(castDir) : GetFacingVector(p.FacingDir);
        }

        private static Vec2 GetFacingVector(byte facingDir)
        {
            Vec2 v = MoveDir.ToVector(facingDir);
            return v.LengthSquared > DirEpsilonSq ? v : new Vec2(1f, 0f);
        }

        private static void CollectSkillAreaTargets(
            MapInstance map,
            SkillRow skill,
            Vec2 origin,
            Vec2 aimPoint,
            Vec2 dir,
            MobEntity mainTarget,
            List<MobEntity> targets,
            List<float> distSq)
        {
            targets.Clear();
            distSq.Clear();

            switch (skill.Shape)
            {
                case SkillShape.Don:
                    if (mainTarget != null && IsValidEnemy(mainTarget))
                    {
                        targets.Add(mainTarget);
                    }

                    break;
                case SkillShape.Thang:
                {
                    int limit = skill.Xuyen ? MaxAreaTargets : 1;
                    CollectLineTargets(
                        map,
                        origin,
                        dir,
                        SkillMath.Tiles(skill.TamX100),
                        SkillMath.Tiles(skill.RongX100),
                        limit,
                        targets,
                        distSq);
                    break;
                }
                case SkillShape.Non:
                    CollectConeTargets(
                        map,
                        origin,
                        dir,
                        SkillMath.Tiles(skill.TamX100),
                        skill.GocDo,
                        targets,
                        distSq);
                    break;
                case SkillShape.TronQuanh:
                    CollectCircleTargets(
                        map,
                        origin,
                        SkillMath.Tiles(skill.BanKinhX100),
                        targets,
                        distSq);
                    break;
                case SkillShape.TronDiem:
                    CollectCircleTargets(
                        map,
                        aimPoint,
                        SkillMath.Tiles(skill.BanKinhX100),
                        targets,
                        distSq);
                    break;
                case SkillShape.Buff:
                default:
                    break;
            }
        }

        private static void CollectLineTargets(
            MapInstance map,
            Vec2 origin,
            Vec2 dir,
            float length,
            float width,
            int maxCount,
            List<MobEntity> targets,
            List<float> distSq)
        {
            targets.Clear();
            distSq.Clear();

            IReadOnlyList<MobEntity> mobs = map.Mobs;
            for (int i = 0; i < mobs.Count; i++)
            {
                MobEntity mob = mobs[i];
                if (!IsValidEnemy(mob))
                {
                    continue;
                }

                Vec2 pos = new Vec2(mob.X, mob.Y);
                if (!SkillGeometry.InLine(origin, dir, length, width, pos, MobBodyRadius))
                {
                    continue;
                }

                float dx = pos.X - origin.X;
                float dy = pos.Y - origin.Y;
                InsertTargetSorted(mob, dx * dx + dy * dy, maxCount, targets, distSq);
            }
        }

        private static void CollectConeTargets(
            MapInstance map,
            Vec2 origin,
            Vec2 dir,
            float length,
            float angleDeg,
            List<MobEntity> targets,
            List<float> distSq)
        {
            targets.Clear();
            distSq.Clear();

            IReadOnlyList<MobEntity> mobs = map.Mobs;
            for (int i = 0; i < mobs.Count; i++)
            {
                MobEntity mob = mobs[i];
                if (!IsValidEnemy(mob))
                {
                    continue;
                }

                Vec2 pos = new Vec2(mob.X, mob.Y);
                if (!SkillGeometry.InCone(origin, dir, length, angleDeg, pos, MobBodyRadius))
                {
                    continue;
                }

                float dx = pos.X - origin.X;
                float dy = pos.Y - origin.Y;
                InsertTargetSorted(mob, dx * dx + dy * dy, MaxAreaTargets, targets, distSq);
            }
        }

        private static void CollectCircleTargets(
            MapInstance map,
            Vec2 center,
            float radius,
            List<MobEntity> targets,
            List<float> distSq)
        {
            targets.Clear();
            distSq.Clear();

            IReadOnlyList<MobEntity> mobs = map.Mobs;
            for (int i = 0; i < mobs.Count; i++)
            {
                MobEntity mob = mobs[i];
                if (!IsValidEnemy(mob))
                {
                    continue;
                }

                Vec2 pos = new Vec2(mob.X, mob.Y);
                if (!SkillGeometry.InCircle(center, radius, pos, MobBodyRadius))
                {
                    continue;
                }

                float dx = pos.X - center.X;
                float dy = pos.Y - center.Y;
                InsertTargetSorted(mob, dx * dx + dy * dy, MaxAreaTargets, targets, distSq);
            }
        }

        private static void InsertTargetSorted(
            MobEntity mob,
            float dSq,
            int maxCount,
            List<MobEntity> targets,
            List<float> distSq)
        {
            if (maxCount <= 0)
            {
                return;
            }

            if (targets.Count >= maxCount && dSq >= distSq[maxCount - 1])
            {
                return;
            }

            int pos = targets.Count;
            for (int i = 0; i < targets.Count; i++)
            {
                if (dSq < distSq[i])
                {
                    pos = i;
                    break;
                }
            }

            if (targets.Count < maxCount)
            {
                targets.Add(null);
                distSq.Add(0f);
            }

            for (int i = targets.Count - 1; i > pos; i--)
            {
                targets[i] = targets[i - 1];
                distSq[i] = distSq[i - 1];
            }

            targets[pos] = mob;
            distSq[pos] = dSq;
        }

        private static bool IsValidEnemy(MobEntity mob)
            => !mob.IsDead && mob.Visible && !mob.Immune;

        private static bool IsZoneChildEffect(StaticData data, SkillRow skill, string effectId)
        {
            string[] effects = skill.Effects;
            if (effects == null)
            {
                return false;
            }

            for (int i = 0; i < effects.Length; i++)
            {
                if (data.Skills.TryGetEffect(effects[i], out SkillEffectRow candidate)
                    && string.Equals(candidate.Loai, "ZONE", StringComparison.OrdinalIgnoreCase)
                    && ContainsToken(candidate.Con, effectId))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ContainsToken(string semicolonList, string token)
        {
            if (string.IsNullOrWhiteSpace(semicolonList) || string.IsNullOrEmpty(token))
            {
                return false;
            }

            int start = 0;
            int length = semicolonList.Length;
            while (start < length)
            {
                int sep = semicolonList.IndexOf(';', start);
                if (sep < 0)
                {
                    sep = length;
                }

                int itemStart = start;
                int itemEnd = sep;
                while (itemStart < itemEnd && char.IsWhiteSpace(semicolonList[itemStart]))
                {
                    itemStart++;
                }

                while (itemEnd > itemStart && char.IsWhiteSpace(semicolonList[itemEnd - 1]))
                {
                    itemEnd--;
                }

                int itemLen = itemEnd - itemStart;
                if (itemLen == token.Length
                    && string.Compare(semicolonList, itemStart, token, 0, itemLen, StringComparison.Ordinal) == 0)
                {
                    return true;
                }

                start = sep + 1;
            }

            return false;
        }

        private static void ExecuteEffect(
            MapInstance map,
            StaticData data,
            PlayerEntity caster,
            SkillRow skill,
            SkillEffectRow effect,
            int skillLevel,
            long nowMs,
            Vec2 origin,
            Vec2 aimPoint,
            Vec2 dir,
            ref Vec2 dashFrom,
            ref Vec2 dashEnd,
            ref bool dashed,
            ref MobEntity mainTarget,
            List<MobEntity> areaTargets,
            List<float> distSq)
        {
            string loai = (effect.Loai ?? "").ToUpperInvariant();
            switch (loai)
            {
                case "DAMAGE":
                    ApplyDamageEffect(map, data, caster, effect, skillLevel, nowMs, mainTarget, areaTargets);
                    break;
                case "APPLY_BUFF":
                    ApplyBuffEffect(map, data, caster, effect, skillLevel, nowMs, mainTarget, areaTargets);
                    break;
                case "CONSUME_BUFF":
                    ApplyConsumeBuffEffect(map, effect, nowMs, caster, mainTarget, areaTargets);
                    break;
                case "DASH":
                    ApplyDashEffect(
                        map,
                        caster,
                        skill,
                        effect,
                        nowMs,
                        dir,
                        ref dashFrom,
                        ref dashEnd,
                        ref dashed,
                        ref mainTarget,
                        areaTargets,
                        distSq);
                    break;
                case "ZONE":
                    ApplyZoneEffect(map, caster, effect, skillLevel, nowMs, origin, aimPoint, dir, dashFrom, dashEnd, dashed);
                    break;
                case "STAT_MOD":
                case "BONUS_VS_BUFF":
                    break;
                default:
                    if (WarnedUnknownTypes.TryAdd(loai, 0))
                    {
                        ServerLog.Warn(Tag, $"chưa hỗ trợ loại hiệu ứng '{loai}' (effect={effect.Id})");
                    }

                    break;
            }
        }

        private static void ApplyDamageEffect(
            MapInstance map,
            StaticData data,
            PlayerEntity caster,
            SkillEffectRow effect,
            int skillLevel,
            long nowMs,
            MobEntity mainTarget,
            List<MobEntity> areaTargets)
        {
            int coefBp = InterpolateValue(effect.GiaTriLv1, effect.GiaTriLv10, skillLevel);
            bool ignoreDef = string.Equals(effect.KieuSt, "TRUE", StringComparison.OrdinalIgnoreCase);

            List<SkillEffectRow> passives = map.PassiveEffectBuffer;
            List<int> passiveLevels = map.PassiveLevelBuffer;
            CollectPassives(data, caster, passives, passiveLevels);

            string mucTieu = (effect.MucTieu ?? "").ToUpperInvariant();
            if (mucTieu == "SELF")
            {
                ApplyDamageToTarget(map, caster, caster, effect, coefBp, true, ignoreDef, passives, passiveLevels, nowMs);
                return;
            }

            if (mucTieu == "TARGET")
            {
                if (mainTarget != null)
                {
                    ApplyDamageToTarget(map, caster, mainTarget, effect, coefBp, true, ignoreDef, passives, passiveLevels, nowMs);
                }

                return;
            }

            for (int i = 0; i < areaTargets.Count; i++)
            {
                ApplyDamageToTarget(map, caster, areaTargets[i], effect, coefBp, i == 0, ignoreDef, passives, passiveLevels, nowMs);
            }
        }

        private static void ApplyDamageToTarget(
            MapInstance map,
            Combatant caster,
            Combatant target,
            SkillEffectRow effect,
            int coefBp,
            bool firstHit,
            bool ignoreDef,
            IReadOnlyList<SkillEffectRow> passives,
            IReadOnlyList<int> passiveLevels,
            long nowMs)
        {
            if (target == null || target.IsDead)
            {
                return;
            }

            if (!SkillConditions.Check(effect, target.Buffs, firstHit))
            {
                return;
            }

            int bonusBp = SkillConditions.BonusVsBuffBp(passives, passiveLevels, target.Buffs);
            map.ResolveAttack(caster, target, coefBp, nowMs, bonusBp, ignoreDef, effect.BoQuaThuBp);
        }

        private static void ApplyBuffEffect(
            MapInstance map,
            StaticData data,
            PlayerEntity caster,
            SkillEffectRow effect,
            int skillLevel,
            long nowMs,
            MobEntity mainTarget,
            List<MobEntity> areaTargets)
        {
            if (string.IsNullOrEmpty(effect.BuffId) || !data.Skills.TryGetBuff(effect.BuffId, out BuffRow baseRow))
            {
                return;
            }

            int valueBp = InterpolateValue(effect.GiaTriLv1, effect.GiaTriLv10, skillLevel);
            int durationMs = SkillMath.DurationMs(effect, skillLevel);
            if (durationMs <= 0)
            {
                return;
            }

            string mucTieu = (effect.MucTieu ?? "").ToUpperInvariant();
            if (mucTieu == "SELF")
            {
                ApplyBuffToTarget(map, data, caster, caster, effect, baseRow, valueBp, durationMs, true, nowMs);
                return;
            }

            if (mucTieu == "TARGET")
            {
                if (mainTarget != null)
                {
                    ApplyBuffToTarget(map, data, caster, mainTarget, effect, baseRow, valueBp, durationMs, true, nowMs);
                }

                return;
            }

            for (int i = 0; i < areaTargets.Count; i++)
            {
                ApplyBuffToTarget(map, data, caster, areaTargets[i], effect, baseRow, valueBp, durationMs, i == 0, nowMs);
            }
        }

        private static void ApplyBuffToTarget(
            MapInstance map,
            StaticData data,
            Combatant caster,
            Combatant target,
            SkillEffectRow effect,
            BuffRow baseRow,
            int baseValueBp,
            int durationMs,
            bool firstHit,
            long nowMs)
        {
            if (target == null || target.IsDead)
            {
                return;
            }

            if (target != caster && target.Immune)
            {
                return;
            }

            if (!SkillConditions.Check(effect, target.Buffs, firstHit))
            {
                return;
            }

            BuffRow row = baseRow;
            int valueBp = baseValueBp;
            if (CheckIsBoss(target))
            {
                data.Skills.TryGetBuff(SlowBuffId, out BuffRow chamRow);
                row = BuffRules.ResolveForBoss(baseRow, chamRow, out bool skip);
                if (skip || row == null)
                {
                    return;
                }

                if (row != baseRow && string.Equals(row.Id, SlowBuffId, StringComparison.OrdinalIgnoreCase))
                {
                    valueBp = BossSlowBp;
                }
            }

            if (target.Buffs.ImmuneToControl && BuffRules.IsControl(row))
            {
                return;
            }

            long sourceAtk = ComputeEffectiveAtk(caster);
            BuffChange change = target.Buffs.Apply(row, caster.Id, valueBp, durationMs, nowMs, sourceAtk, caster.Level);
            if (change == BuffChange.Added || change == BuffChange.Refreshed)
            {
                BuffInstance inst = target.Buffs.Get(row.Id);
                int remainMs = inst != null ? (int)Math.Clamp(inst.ExpireMs - nowMs, 0L, int.MaxValue) : durationMs;
                byte stack = inst != null ? (byte)Math.Clamp(inst.Stacks, 1, byte.MaxValue) : (byte)1;
                BuffOp op = change == BuffChange.Added ? BuffOp.Add : BuffOp.Refresh;
                map.BroadcastBuff(target.Id, row.Id, stack, remainMs, op, nowMs);
            }
        }

        private static void ApplyConsumeBuffEffect(
            MapInstance map,
            SkillEffectRow effect,
            long nowMs,
            PlayerEntity caster,
            MobEntity mainTarget,
            List<MobEntity> areaTargets)
        {
            if (string.IsNullOrEmpty(effect.BuffId))
            {
                return;
            }

            string mucTieu = (effect.MucTieu ?? "").ToUpperInvariant();
            if (mucTieu == "SELF")
            {
                ConsumeBuffOnTarget(map, caster, effect, true, nowMs);
                return;
            }

            if (mucTieu == "TARGET")
            {
                if (mainTarget != null)
                {
                    ConsumeBuffOnTarget(map, mainTarget, effect, true, nowMs);
                }

                return;
            }

            for (int i = 0; i < areaTargets.Count; i++)
            {
                ConsumeBuffOnTarget(map, areaTargets[i], effect, i == 0, nowMs);
            }
        }

        private static void ConsumeBuffOnTarget(
            MapInstance map,
            Combatant target,
            SkillEffectRow effect,
            bool firstHit,
            long nowMs)
        {
            if (target == null || target.IsDead)
            {
                return;
            }

            if (!SkillConditions.Check(effect, target.Buffs, firstHit))
            {
                return;
            }

            if (target.Buffs.Remove(effect.BuffId))
            {
                map.BroadcastBuff(target.Id, effect.BuffId, 0, 0, BuffOp.Remove, nowMs);
            }
        }

        private static void ApplyDashEffect(
            MapInstance map,
            PlayerEntity caster,
            SkillRow skill,
            SkillEffectRow effect,
            long nowMs,
            Vec2 castDir,
            ref Vec2 dashFrom,
            ref Vec2 dashEnd,
            ref bool dashed,
            ref MobEntity mainTarget,
            List<MobEntity> areaTargets,
            List<float> distSq)
        {
            dashFrom = new Vec2(caster.X, caster.Y);
            Vec2 dashDir = ComputeDashDirection(caster, skill, castDir);
            float distance = SkillMath.Tiles(effect.KhoangCachX100);
            Vec2 rawEnd = SkillGeometry.ResolveDash(map.Grid, dashFrom, dashDir, distance);
            map.ClampToMap(rawEnd.X, rawEnd.Y, out float endX, out float endY);
            dashEnd = new Vec2(endX, endY);
            dashed = true;

            map.Teleport(caster, endX, endY);
            map.Broadcast(PacketCodec.Encode(Op.EntityMove, 0, nowMs, caster.ToMove(nowMs)));

            if (skill.Shape == SkillShape.Luot)
            {
                Vec2 swept = dashEnd - dashFrom;
                float sweptLen = swept.Length;
                Vec2 sweptDir = sweptLen > 1e-5f ? SkillGeometry.Normalize(swept) : dashDir;
                CollectLineTargets(map, dashFrom, sweptDir, sweptLen, DashHitWidth, MaxAreaTargets, areaTargets, distSq);
                mainTarget = areaTargets.Count > 0 ? areaTargets[0] : null;
            }
        }

        private static void ApplyZoneEffect(
            MapInstance map,
            PlayerEntity caster,
            SkillEffectRow effect,
            int skillLevel,
            long nowMs,
            Vec2 origin,
            Vec2 aimPoint,
            Vec2 dir,
            Vec2 dashFrom,
            Vec2 dashEnd,
            bool dashed)
        {
            int durationMs = SkillMath.DurationMs(effect, skillLevel);
            if (durationMs <= 0 || string.IsNullOrWhiteSpace(effect.Con))
            {
                return;
            }

            string[] childIds = effect.Con.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (childIds.Length == 0)
            {
                return;
            }

            int intervalMs = effect.ChuKyMs > 0 ? effect.ChuKyMs : 1000;
            float radius = SkillMath.Tiles(effect.BanKinhX100);
            string zoneHinh = (effect.ZoneHinh ?? "").ToUpperInvariant();

            var zone = new SkillZone
            {
                OwnerId = caster.Id,
                ZoneHinh = zoneHinh,
                Radius = radius,
                ExpireMs = nowMs + durationMs,
                NextTickMs = nowMs + intervalMs,
                IntervalMs = intervalMs,
                ChildEffectIds = childIds,
                SkillLevel = skillLevel
            };

            if (zoneHinh == "DIEM_BAT_DAU")
            {
                zone.Origin = dashed ? dashFrom : origin;
            }
            else if (zoneHinh == "DUONG_LUOT")
            {
                Vec2 start = dashed ? dashFrom : origin;
                Vec2 end = dashed ? dashEnd : aimPoint;
                Vec2 seg = end - start;
                float segLen = seg.Length;
                zone.Origin = start;
                zone.Length = segLen;
                zone.Dir = segLen > 1e-5f ? SkillGeometry.Normalize(seg) : dir;
                zone.Width = Math.Max(MinZoneLineWidth, radius * 2f);
            }
            else
            {
                zone.Origin = new Vec2(caster.X, caster.Y);
            }

            map.AddZone(zone);
        }

        private static void CollectZoneTargets(MapInstance map, SkillZone zone, List<MobEntity> targets, List<float> distSq)
        {
            if (zone.ZoneHinh == "DUONG_LUOT")
            {
                CollectLineTargets(map, zone.Origin, zone.Dir, zone.Length, zone.Width, MaxAreaTargets, targets, distSq);
                return;
            }

            CollectCircleTargets(map, zone.Origin, zone.Radius, targets, distSq);
        }

        private static void ExecuteZoneChildEffect(
            MapInstance map,
            StaticData data,
            PlayerEntity owner,
            SkillEffectRow effect,
            int skillLevel,
            long nowMs,
            List<MobEntity> targets)
        {
            MobEntity firstTarget = targets.Count > 0 ? targets[0] : null;
            string loai = (effect.Loai ?? "").ToUpperInvariant();
            switch (loai)
            {
                case "DAMAGE":
                    ApplyDamageEffect(map, data, owner, effect, skillLevel, nowMs, firstTarget, targets);
                    break;
                case "APPLY_BUFF":
                    ApplyBuffEffect(map, data, owner, effect, skillLevel, nowMs, firstTarget, targets);
                    break;
                case "CONSUME_BUFF":
                    ApplyConsumeBuffEffect(map, effect, nowMs, owner, firstTarget, targets);
                    break;
                case "STAT_MOD":
                case "BONUS_VS_BUFF":
                    break;
                default:
                    if (WarnedUnknownTypes.TryAdd(loai, 0))
                    {
                        ServerLog.Warn(Tag, $"chưa hỗ trợ loại hiệu ứng '{loai}' (effect={effect.Id})");
                    }

                    break;
            }
        }

        private static void CollectPassives(
            StaticData data,
            PlayerEntity caster,
            List<SkillEffectRow> effects,
            List<int> levels)
        {
            effects.Clear();
            levels.Clear();

            foreach (KeyValuePair<string, int> entry in caster.SkillLevels)
            {
                if (entry.Value <= 0
                    || !data.Skills.TryGetSkill(entry.Key, out SkillRow skill)
                    || skill.EffectsBiDong == null
                    || skill.EffectsBiDong.Length == 0)
                {
                    continue;
                }

                for (int i = 0; i < skill.EffectsBiDong.Length; i++)
                {
                    if (data.Skills.TryGetEffect(skill.EffectsBiDong[i], out SkillEffectRow ef)
                        && string.Equals(ef.Loai, "BONUS_VS_BUFF", StringComparison.OrdinalIgnoreCase))
                    {
                        effects.Add(ef);
                        levels.Add(entry.Value);
                    }
                }
            }
        }

        private static int InterpolateValue(int lv1, int lv10, int level)
            => lv10 == 0 ? lv1 : SkillMath.Lerp(lv1, lv10, level);

        private static long ComputeEffectiveAtk(Combatant combatant)
        {
            if (combatant.Stats == null)
            {
                return 0L;
            }

            int atkModBp = combatant.Buffs.StatModBp("ATK");
            if (atkModBp == 0)
            {
                return combatant.Stats.Atk;
            }

            int factorBp = Math.Max(0, StatBlock.BaseBp + atkModBp);
            return Math.Max(0L, combatant.Stats.Atk * factorBp / StatBlock.BaseBp);
        }

        internal static bool ApplyMobEffect(MobEntity caster, Combatant target, SkillEffectRow effect, long now)
        {
            MapInstance map = caster.Map;
            int value = effect.GiaTriLv1;
            switch (effect.Loai)
            {
                case "DAMAGE":
                    ApplyDamageToTarget(map, caster, target, effect, value, true, effect.KieuSt == "TRUE", null, null, now);
                    return true;
                case "HEAL_MAXHP":
                    map.Heal(target, target.HpMax * value / 10000);
                    return true;
                case "APPLY_BUFF":
                case "SHIELD_MAXHP":
                    if (!map.Data.Skills.TryGetBuff(effect.BuffId, out var row))
                    {
                        return false;
                    }
                    ApplyBuffToTarget(map, map.Data, caster, target, effect, row, value,
                        SkillMath.DurationMs(effect, 1), true, now);
                    if (effect.Loai == "SHIELD_MAXHP" && target is MobEntity mob && mob.Buffs.Has(row.Id))
                    {
                        mob.ShieldBuff = row.Id;
                        mob.Shield = mob.HpMax * value / 10000;
                    }
                    return true;
                default:
                    return false;
            }
        }

        private static bool CheckIsBoss(Combatant target)
        {
            return target is MobEntity { Rank: "BOSS" or "THU_LINH" };
        }
    }
}
