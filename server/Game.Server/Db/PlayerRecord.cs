namespace Game.Server.Db
{
    /// <summary>Các cột bảng player server dùng ở M0.</summary>
    public sealed class PlayerRecord
    {
        public long PlayerId { get; set; }
        public long AccountId { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public int HairColor { get; set; }
        public string SectId { get; set; }
        public int Level { get; set; }
        public long TuVi { get; set; }
        public string MapId { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public long Hp { get; set; }
        public long Mp { get; set; }
        public long LastLoginUnixMs { get; set; }
    }
}
