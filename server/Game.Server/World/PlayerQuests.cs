using System.Collections.Generic;

namespace Game.Server.World
{
    public sealed class PlayerQuests
    {
        public Dictionary<string, QuestProgress> Entries { get; } = new();
        public HashSet<string> Unlocks { get; } = new();
        public HashSet<string> Mounts { get; } = new();
        public string Riding { get; set; } = "";
        internal Dictionary<string, long> Meditation { get; } = new();
        internal List<string> Pending { get; } = new();
        internal bool Dirty { get; set; }
        internal bool Refresh { get; set; } = true;

        public PlayerQuests Snapshot()
        {
            var result = new PlayerQuests { Riding = Riding, Dirty = Dirty };
            foreach (var pair in Entries)
            {
                result.Entries.Add(pair.Key, pair.Value);
            }
            result.Unlocks.UnionWith(Unlocks);
            result.Mounts.UnionWith(Mounts);
            return result;
        }
    }
}
