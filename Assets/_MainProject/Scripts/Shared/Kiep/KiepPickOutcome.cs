namespace Game.Shared.Kiep
{
    /// <summary>Kết quả chọn một thẻ Thiên Kiếp.</summary>
    public readonly struct KiepPickOutcome
    {
        public KiepPickOutcome(string log, bool rerolled)
        {
            Log = log;
            Rerolled = rerolled;
        }

        public string Log { get; }
        public bool Rerolled { get; }
    }
}
