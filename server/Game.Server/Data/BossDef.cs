using System.Collections.Generic;

namespace Game.Server.Data
{
    public sealed record BossDef(MobDef Template, BossSpotDef Spot, BossMechanicDef Mechanic,
        int EnrageMs, int EnrageBp, int ResetMs)
    {
        public string Id => Template.Id;
        public List<BossPhaseDef> Phases { get; } = new();
    }
}
