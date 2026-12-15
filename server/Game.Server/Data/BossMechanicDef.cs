using System.Collections.Generic;

namespace Game.Server.Data
{
    public sealed record BossMechanicDef(string Code, Dictionary<string, int> Parameters);
}
