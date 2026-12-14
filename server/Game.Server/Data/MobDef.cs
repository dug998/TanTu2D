namespace Game.Server.Data
{
    /// <summary>Một dòng mob.csv cần cho server: thông số quái cơ bản.</summary>
    public sealed class MobDef
    {
        public MobDef(string id, string mapId, int level, string he, string aiProfile,
            long hp, int cong, int thu, long tuVi, int kichThuocBp, string ten,
            long ltTb = 0, string rank = "THUONG")
        {
            Id = id;
            MapId = mapId;
            Level = level;
            He = he;
            AiProfile = aiProfile;
            Hp = hp;
            Cong = cong;
            Thu = thu;
            TuVi = tuVi;
            KichThuocBp = kichThuocBp;
            Ten = ten;
            LtTb = ltTb;
            Rank = string.IsNullOrWhiteSpace(rank) ? "THUONG" : rank;
        }

        public string Id { get; }
        public string MapId { get; }
        public int Level { get; }
        public string He { get; }
        public string AiProfile { get; }
        public long Hp { get; }
        public int Cong { get; }
        public int Thu { get; }
        public long TuVi { get; }
        public int KichThuocBp { get; }
        public string Ten { get; }
        public long LtTb { get; }
        public string Rank { get; }
    }
}
