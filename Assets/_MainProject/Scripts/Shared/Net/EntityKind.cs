namespace Game.Shared.Net
{
    /// <summary>Loại thực thể trong EntityView (file 27 §2).</summary>
    public enum EntityKind : byte
    {
        Player = 0,
        Mob = 1,
        Npc = 2,
        Pet = 3,
        Summon = 4,
        GroundItem = 5
    }
}
