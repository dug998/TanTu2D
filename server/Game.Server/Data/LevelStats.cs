namespace Game.Server.Data
{
    /// <summary>Chỉ số gốc theo cấp (base_stats.csv) + cảnh giới của cấp (level_exp.csv).</summary>
    public sealed class LevelStats
    {
        public LevelStats(int level, long hp, long linhLuc, string realmId)
        {
            Level = level;
            Hp = hp;
            LinhLuc = linhLuc;
            RealmId = realmId;
        }

        public int Level { get; }
        public long Hp { get; }
        public long LinhLuc { get; }
        public string RealmId { get; }
    }
}
