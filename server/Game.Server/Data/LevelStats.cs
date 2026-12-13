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
            RealmIndex = ParseRealmIndex(realmId);
        }

        public int Level { get; }
        public long Hp { get; }
        public long LinhLuc { get; }
        public string RealmId { get; }

        /// <summary>Số thứ tự cảnh giới R (REALM_00 = 0 … REALM_07 = 7) cho áp chế ở bước 5.</summary>
        public int RealmIndex { get; }

        public static int ParseRealmIndex(string realmId)
        {
            const string prefix = "REALM_";
            if (realmId != null && realmId.StartsWith(prefix, System.StringComparison.Ordinal)
                && int.TryParse(realmId.Substring(prefix.Length), out int index) && index >= 0)
            {
                return index;
            }

            return 0;
        }
    }
}
