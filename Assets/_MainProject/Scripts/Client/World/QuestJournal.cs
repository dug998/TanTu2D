using System;
using System.Collections.Generic;
using Game.Client.Data;
using Game.Shared.Net.Messages;

namespace Game.Client.World
{
    // Dấu trên bản đồ chỉ là gợi ý. Nút nhận/trả tại NPC lấy từ NpcTalkOk.
    internal sealed class QuestJournal
    {
        internal const byte Active = 0;
        internal const byte Complete = 1;
        internal const byte Paid = 2;
        private readonly Dictionary<string, QuestUpdate> _states = new Dictionary<string, QuestUpdate>();
        internal readonly List<QuestUpdate> Current = new List<QuestUpdate>();
        internal bool Ready { get; private set; }
        internal int Version { get; private set; }

        internal void Reset()
        {
            ClientData.LoadQuests();
            _states.Clear();
            Current.Clear();
            Ready = false;
            Version++;
        }

        internal void Replace(QuestList list)
        {
            Reset();
            foreach (QuestUpdate item in list.Items) _states[item.QuestId] = item;
            Ready = true;
            Rebuild();
        }

        internal void Apply(QuestUpdate item)
        {
            _states[item.QuestId] = item;
            Rebuild();
        }

        private void Rebuild()
        {
            Current.Clear();
            foreach (var state in _states.Values)
                if (state.State != Paid && ClientData.Quests.ContainsKey(state.QuestId)) Current.Add(state);
            Version++;
        }

        internal bool IsActive(string id) => _states.TryGetValue(id, out var q) && q.State == Active;

        internal static bool Matches(ClientNpcRow npc, string code, string sect)
        {
            return npc.Id == code || (npc.SectId == sect && !string.IsNullOrEmpty(sect)
                && code.StartsWith("NPCR_", System.StringComparison.Ordinal)
                && code.AsSpan(5).SequenceEqual(npc.Role.AsSpan()));
        }

        internal byte Mark(ClientNpcRow npc, string sect, int level)
        {
            if (!Ready) return 0;
            byte mark = 0;
            foreach (var pair in ClientData.Quests)
            {
                var def = pair.Value;
                bool start = Matches(npc, def.start, sect);
                if (!_states.TryGetValue(pair.Key, out var state))
                {
                    if (!start || level < def.level) continue;
                    if (pair.Key.StartsWith("QST_SECT_", StringComparison.Ordinal) && npc.SectId != sect) continue;
                    if (def.prior.Length == 0 || (_states.TryGetValue(def.prior, out var prior) && prior.State == Paid))
                        mark = 1;
                    continue;
                }
                if (state.State == Paid) continue;
                bool end = Matches(npc, def.end, sect);
                if (end && state.State == Complete) return 2;
                if (mark == 0 && (start || end || (ClientData.Objectives.TryGetValue((pair.Key, state.Step), out var step)
                    && step.kind == "TALK" && Matches(npc, step.target, sect)))) mark = 3;
            }
            return mark;
        }
    }
}
