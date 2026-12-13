namespace Game.Server.Data
{
    /// <summary>Một dòng spawn.csv cần cho server: điểm sinh quái trên bản đồ.</summary>
    public sealed class SpawnDef
    {
        public SpawnDef(string mapId, string khu, int tamX, int tamY, int banKinh,
            string mobId, int soCon, int hoiSinhGiay, int tang)
        {
            MapId = mapId;
            Khu = khu;
            TamX = tamX;
            TamY = tamY;
            BanKinh = banKinh;
            MobId = mobId;
            SoCon = soCon;
            HoiSinhGiay = hoiSinhGiay;
            Tang = tang;
        }

        public string MapId { get; }
        public string Khu { get; }
        public int TamX { get; }
        public int TamY { get; }
        public int BanKinh { get; }
        public string MobId { get; }
        public int SoCon { get; }
        public int HoiSinhGiay { get; }
        public int Tang { get; }
    }
}
