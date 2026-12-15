
namespace Game.Server.World
{
    public readonly record struct QuestProgress(int Step, int Count, byte State)
    {
        public const byte Active = 0;
        public const byte Complete = 1;
        public const byte Paid = 2;
    }
}
