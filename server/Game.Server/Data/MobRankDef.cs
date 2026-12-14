namespace Game.Server.Data
{
    public sealed class MobRankDef
    {
        public string Id { get; init; }
        public int HpBp { get; init; } = 10000;
        public int AtkBp { get; init; } = 10000;
        public int DefBp { get; init; } = 10000;
        public int TuViBp { get; init; } = 10000;
        public ushort SizeBp { get; init; } = 10000;
        public int Count { get; init; }
        public int RespawnMs { get; init; }
        public string[] ExtraSkills { get; init; } = System.Array.Empty<string>();
        public bool Announce { get; init; }
        public string BorderColor { get; init; } = "";
    }
}
