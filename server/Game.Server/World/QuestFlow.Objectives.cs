using System;
using System.Linq;
using Game.Server.Data;
using Game.Shared.Net;
using Game.Shared.Skill;

namespace Game.Server.World
{
    public static partial class QuestFlow
    {
        // Duyệt các bước đã nhận trước sự kiện. Bước mới không nhận lại cùng một lần giết/nhặt.
        private static void CollectPending(PlayerEntity p)
        {
            var pending = p.Quests.Pending;
            pending.Clear();
            foreach (var (id, state) in p.Quests.Entries)
            {
                if (state.State != QuestProgress.Paid && p.World.Data.Quests.All.TryGetValue(id, out var q) && q.LayerOne)
                {
                    pending.Add(id);
                }
            }
        }

        public static void Refresh(PlayerEntity p)
        {
            if (p.World == null || p.Map == null)
            {
                return;
            }

            var all = p.World.Data.Quests.All;
            do
            {
                p.Quests.Refresh = false;
                foreach (QuestDef q in all.Values)
                {
                    if (Eligible(p, q) && (q.Id == FirstQuest || q.Previous.Length > 0
                        && (q.StartNpc.Length == 0 || all.TryGetValue(q.Previous, out var prior) && prior.AutoNext)))
                    {
                        Start(p, q);
                    }
                }

                CollectPending(p);
                foreach (string id in p.Quests.Pending)
                {
                    var q = all[id];
                    var state = p.Quests.Entries[id];
                    var step = Current(q, state);
                    int count = step.Kind switch
                    {
                        "COLLECT_DROP" => p.Bag.CountOf(step.Target),
                        "EQUIP_ANY" => p.Bag.Equipped().Count(),
                        "CHOOSE_SECT" => string.IsNullOrEmpty(p.Record.SectId) ? 0 : 1,
                        "BREAKTHROUGH" => string.CompareOrdinal(p.RealmId, step.Target) >= 0 ? 1 : 0,
                        "TELEPORT" => IsMap(p, step.Target) ? 1 : 0,
                        "LEARN_SKILL" => Skill(p, step.Target) is SkillRow skill && p.SkillLevels.ContainsKey(skill.Id) ? 1 : 0,
                        "JOIN_PARTY" => step.Count, // Tổ đội mở ở M6.
                        "REACH" => Reached(p, step) ? 1 : 0,
                        _ => state.Count
                    };
                    Advance(p, q, state, count);
                }
            } while (p.Quests.Refresh);
        }

        private static bool StillComplete(PlayerEntity p, QuestObjectiveDef step) => step.Kind switch
        {
            "COLLECT_DROP" => p.Bag.CountOf(step.Target) >= step.Count,
            "EQUIP_ANY" => p.Bag.Equipped().Count() >= step.Count,
            _ => true
        };

        private static bool IsMap(PlayerEntity p, string id)
            => p.Map.Def.Id == (id == "SECT_HOME" ? p.World.Data.SectHome(p.Record.SectId)?.Id : id);

        private static bool Close(PlayerEntity p, QuestObjectiveDef s, float range)
            => s.X == null || s.Y == null || p.DistanceTo(p.Map.Def.CsvToWorldX(s.X.Value), p.Map.Def.CsvToWorldY(s.Y.Value)) <= range;

        private static bool Reached(PlayerEntity p, QuestObjectiveDef s) => IsMap(p, s.Target) && Close(p, s, 4);

        private static SkillRow Skill(PlayerEntity p, string code)
        {
            foreach (SkillRow skill in p.World.Data.Skills.SkillsOfSect(p.Record.SectId))
            {
                if (skill.Slot == code)
                {
                    return skill;
                }
            }
            return null;
        }

        public static void Tick(PlayerEntity p, long now)
        {
            if (p.World == null)
            {
                return;
            }
            if (p.Quests.Refresh)
            {
                Refresh(p);
            }
            foreach (string id in p.Quests.Pending)
            {
                var q = p.World.Data.Quests.All[id];
                var state = p.Quests.Entries[id];
                if (state.State != QuestProgress.Active)
                {
                    continue;
                }

                var s = Current(q, state);
                if (s.Kind == "REACH" && Reached(p, s))
                {
                    Advance(p, q, state, 1);
                }
                if (s.Kind == "MEDITATE")
                {
                    if (p.Dir != MoveDir.Stop || p.IsDead || !IsMap(p, s.MapId) || !Close(p, s, 3))
                    {
                        p.Quests.Meditation.Remove(id);
                        Advance(p, q, state, 0);
                    }
                    else if (!p.Quests.Meditation.TryGetValue(id, out long start))
                    {
                        p.Quests.Meditation[id] = now;
                    }
                    else if (now - start >= 1000)
                    {
                        int seconds = (int)((now - start) / 1000);
                        p.Quests.Meditation[id] = start + seconds * 1000L;
                        Advance(p, q, state, state.Count + seconds);
                    }
                }
            }
        }

        public static void OnActivityCleared(PlayerEntity p, string actId) => Event(p, "CLEAR_DUNGEON", actId);
        public static void OnUse(PlayerEntity p, string item) => Event(p, "USE_ITEM", item);

        private static void Event(PlayerEntity p, string kind, string target)
        {
            CollectPending(p);
            foreach (string id in p.Quests.Pending)
            {
                QuestDef q = p.World.Data.Quests.All[id];
                var state = p.Quests.Entries[id];
                var s = Current(q, state);
                if (state.State == QuestProgress.Active && s.Kind == kind
                    && (kind == "TALK" ? ResolveNpc(p, s.Target) : s.Target) == target)
                {
                    Advance(p, q, state, state.Count + 1);
                }
            }
            Refresh(p);
        }

        public static void OnKill(PlayerEntity p, MobEntity mob, long now)
        {
            if (p.World == null || p.Map != mob.Map)
            {
                return;
            }
            if (p.World.Data.Quests.Spirit.ContainsKey("VAO_NGUNGKHI") && !p.Quests.Unlocks.Contains(Pendant)
                && !p.Map.Loots.Any(d => d.OwnerId == p.Id && d.ItemId == Pendant && d.ExpireMs > now))
            {
                LootFlow.DropPrivate(p, mob, Pendant, now);
            }
            CollectPending(p);
            foreach (string id in p.Quests.Pending)
            {
                var q = p.World.Data.Quests.All[id];
                var state = p.Quests.Entries[id];
                var s = Current(q, state);
                if (state.State == QuestProgress.Active && s.Kind == "COLLECT_DROP" && IsMap(p, s.MapId)
                    && p.Map.Random.NextInt(0, 10000) < s.DropBp)
                {
                    LootFlow.DropPrivate(p, mob, s.Target, now);
                }
            }
            Event(p, "KILL", mob.Def.Id);
        }
    }
}
