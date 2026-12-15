using System;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    public static partial class QuestFlow
    {
        public const string FirstQuest = "QST_TT_01";
        public const string Pendant = "KYNGO_NGOCBOI";

        public static string ResolveNpc(PlayerEntity player, string code)
        {
            if (!code.StartsWith("NPCR_", StringComparison.Ordinal))
            {
                return code;
            }

            string sect = player.Record.SectId;
            StaticData data = player.World.Data;
            MapDef home = string.IsNullOrEmpty(sect) ? null : data.SectHome(sect);
            if (home != null)
            {
                foreach (NpcDef npc in data.Items.NpcsOf(home.Id))
                {
                    if (npc.SectId == sect && npc.VaiTro == code[5..])
                    {
                        return npc.Id;
                    }
                }
            }
            return "";
        }

        public static NpcDef Nearby(PlayerEntity player, string id)
        {
            MapDef map = player.Map.Def;
            foreach (NpcDef npc in player.World.Data.Items.NpcsOf(map.Id))
            {
                if (npc.Id != id || player.DistanceTo(map.CsvToWorldX(npc.X), map.CsvToWorldY(npc.Y)) > PlayerItems.NpcInteractRange)
                {
                    continue;
                }
                if (npc.VisibleQuest.Length > 0 && (!player.Quests.Entries.TryGetValue(npc.VisibleQuest, out var progress)
                    || progress.State != QuestProgress.Active))
                {
                    return null;
                }
                return npc;
            }
            return null;
        }

        private static bool Eligible(PlayerEntity p, QuestDef q)
        {
            if (!q.LayerOne || p.Level < q.Level || q.Steps.Count == 0 || p.Quests.Entries.ContainsKey(q.Id))
            {
                return false;
            }
            if (q.Id.StartsWith("QST_SECT_", StringComparison.Ordinal)
                && (!p.World.Data.Skills.IsLayer1Sect(p.Record.SectId)
                    || !q.Id.StartsWith($"QST_{p.Record.SectId}_", StringComparison.Ordinal)))
            {
                return false;
            }
            return q.Previous.Length == 0 || (p.Quests.Entries.TryGetValue(q.Previous, out var prior)
                && prior.State == QuestProgress.Paid);
        }

        public static void Enter(PlayerEntity p)
        {
            Refresh(p);
            var items = new List<QuestUpdate>();
            foreach (var (id, state) in p.Quests.Entries)
            {
                if (p.World.Data.Quests.All.TryGetValue(id, out var q) && q.LayerOne)
                {
                    items.Add(View(q, state));
                }
            }
            p.Session.Send(Op.QuestList, 0, new QuestList { Items = items.ToArray() });
        }

        public static string Accept(PlayerEntity p, string id)
        {
            if (!p.World.Data.Quests.All.TryGetValue(id, out var q) || !q.LayerOne)
            {
                return ErrorCode.NvKhongCo;
            }
            if (!Eligible(p, q))
            {
                return ErrorCode.NvChuaDuDieuKien;
            }
            if (q.StartNpc.Length > 0 && Nearby(p, ResolveNpc(p, q.StartNpc)) == null)
            {
                return ErrorCode.XaNpc;
            }
            Start(p, q);
            Refresh(p);
            return null;
        }

        private static void Start(PlayerEntity p, QuestDef q)
        {
            Set(p, q, new QuestProgress(q.Steps[0].Step, 0, QuestProgress.Active));
        }

        public static string Submit(PlayerEntity p, string id)
        {
            if (!p.World.Data.Quests.All.TryGetValue(id, out var q) || !q.LayerOne
                || !p.Quests.Entries.TryGetValue(id, out var state) || state.State == QuestProgress.Paid)
            {
                return ErrorCode.NvKhongCo;
            }
            if (q.EndNpc.Length > 0 && Nearby(p, ResolveNpc(p, q.EndNpc)) == null)
            {
                return ErrorCode.XaNpc;
            }
            var step = Current(q, state);
            bool delivery = step.Kind == "DELIVER_ITEM";
            if (delivery && !CanDeliver(p, step.Target))
            {
                return ErrorCode.NvChuaXong;
            }
            if (!delivery && (state.State != QuestProgress.Complete || !StillComplete(p, step)))
            {
                return ErrorCode.NvChuaXong;
            }

            string error = Pay(p, q, delivery ? step.Target : "");
            if (error == null)
            {
                Refresh(p);
            }
            return error;
        }

        public static string Talk(PlayerEntity p, string id, out NpcTalkOk reply)
        {
            reply = null;
            if (Nearby(p, id) == null)
            {
                return ErrorCode.XaNpc;
            }
            Event(p, "TALK", id);
            QuestData data = p.World.Data.Quests;
            var options = new List<NpcQuestOption>();
            foreach (QuestDef q in data.All.Values)
            {
                if (!q.LayerOne)
                {
                    continue;
                }
                bool start = ResolveNpc(p, q.StartNpc) == id;
                byte option;
                if (start && Eligible(p, q))
                {
                    option = 0;
                }
                else if (p.Quests.Entries.TryGetValue(q.Id, out var progress) && progress.State != QuestProgress.Paid)
                {
                    var step = Current(q, progress);
                    bool end = ResolveNpc(p, q.EndNpc) == id;
                    if (!end && !start && !(step.Kind == "TALK" && ResolveNpc(p, step.Target) == id))
                    {
                        continue;
                    }
                    option = end && (progress.State == QuestProgress.Complete
                        || step.Kind == "DELIVER_ITEM" && CanDeliver(p, step.Target)) ? (byte)2 : (byte)1;
                }
                else
                {
                    continue;
                }
                options.Add(new NpcQuestOption { QuestId = q.Id, Name = q.Name, State = option });
            }

            string line = data.Dialogue.TryGetValue(id, out var lines) && lines.Length > 0
                ? lines[p.Map.Random.NextInt(0, lines.Length)] : "";
            reply = new NpcTalkOk { NpcId = id, Line = line, Quests = options.ToArray() };
            return null;
        }

        private static QuestObjectiveDef Current(QuestDef q, QuestProgress state) => q.Steps[state.Step - 1];

        private static QuestUpdate View(QuestDef q, QuestProgress state) => new()
        {
            QuestId = q.Id, Step = checked((byte)state.Step), Progress = state.Count,
            Target = Current(q, state).Count, State = state.State
        };

        private static void Set(PlayerEntity p, QuestDef q, QuestProgress progress)
        {
            p.Quests.Entries[q.Id] = progress;
            p.SaveDirty = p.Quests.Dirty = true;
            p.Session.Send(Op.QuestUpdate, 0, View(q, progress));
        }

        private static void Advance(PlayerEntity p, QuestDef q, QuestProgress state, int count)
        {
            var step = Current(q, state);
            count = Math.Min(count, step.Count);
            if (count == state.Count)
            {
                return;
            }
            if (count < step.Count)
            {
                Set(p, q, new QuestProgress(step.Step, count, QuestProgress.Active));
                return;
            }

            p.Quests.Meditation.Remove(q.Id);
            if (step.Step < q.Steps.Count)
            {
                Set(p, q, new QuestProgress(step.Step + 1, 0, QuestProgress.Active));
                p.Quests.Refresh = true;
                return;
            }
            Set(p, q, new QuestProgress(step.Step, count, QuestProgress.Complete));
            if (q.EndNpc.Length == 0)
            {
                string error = Pay(p, q, "");
                if (error != null)
                {
                    p.Session.SendError(0, error);
                }
            }
        }
    }
}
