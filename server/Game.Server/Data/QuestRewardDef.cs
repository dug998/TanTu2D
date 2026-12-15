
namespace Game.Server.Data
{
    public sealed record QuestRewardDef(string Kind, string Code, long Count, string Parameters = "");
}
