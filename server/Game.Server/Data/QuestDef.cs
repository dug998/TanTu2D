using System.Collections.Generic;

namespace Game.Server.Data
{
    public sealed record QuestDef(string Id, string Chain, int Order, int Level, string Previous, string StartNpc,
        string EndNpc, bool AutoNext, string Name, bool LayerOne = true)
    {
        public List<QuestObjectiveDef> Steps { get; } = new();
        public List<QuestRewardDef> Rewards { get; } = new();
    }
}
