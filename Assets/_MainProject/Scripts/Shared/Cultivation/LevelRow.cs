namespace Game.Shared.Cultivation
{
    /// <summary>Một dòng level_exp.csv: <see cref="TuViCan"/> là tu vi cần để LÊN tới cấp này từ cấp trước.</summary>
    public sealed class LevelRow
    {
        public LevelRow(int level, string realmId, int tang, long tuViCan)
        {
            Level = level;
            RealmId = realmId;
            Tang = tang;
            TuViCan = tuViCan;
        }

        public int Level { get; }
        public string RealmId { get; }
        public int Tang { get; }
        public long TuViCan { get; }
    }
}
