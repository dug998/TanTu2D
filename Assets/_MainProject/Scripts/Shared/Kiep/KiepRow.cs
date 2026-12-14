namespace Game.Shared.Kiep
{
    /// <summary>Một dòng thien_kiep.csv (file 02 §3.2, file 47 §1).</summary>
    public sealed class KiepRow
    {
        public string DenRealm { get; set; }
        public string DanId { get; set; }
        public int KBp { get; set; }
        public int GBp { get; set; }
        public int SoDot { get; set; }
        public int GiayChonThe { get; set; }
        public bool TamMa { get; set; }
    }
}
