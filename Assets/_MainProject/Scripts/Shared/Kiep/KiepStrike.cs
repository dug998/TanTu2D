namespace Game.Shared.Kiep
{
    /// <summary>Kết quả một đợt sét giáng xuống trong Thiên Kiếp.</summary>
    public sealed class KiepStrike
    {
        public long[] Hits { get; set; }
        public int Blocked { get; set; }
        public long HpAfter { get; set; }
        public bool Finished { get; set; }
        public bool Success { get; set; }
        public int Wave { get; set; }
    }
}
