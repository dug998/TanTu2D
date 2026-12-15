
namespace Game.Server.Data
{
    public sealed record QuestObjectiveDef(int Step, string Kind, string Target, int Count,
        string MapId = "", int? X = null, int? Y = null, int DropBp = 0, string Description = "");
}
