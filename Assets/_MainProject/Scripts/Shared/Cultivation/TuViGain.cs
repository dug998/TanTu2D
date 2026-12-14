namespace Game.Shared.Cultivation
{
    /// <summary>Kết quả một lần nhận tu vi.</summary>
    public readonly struct TuViGain
    {
        public TuViGain(int levelsGained, long overflow)
        {
            LevelsGained = levelsGained;
            Overflow = overflow;
        }

        public int LevelsGained { get; }

        /// <summary>Phần tu vi mất vì kho tích trữ đã đầy ("Tu vi tràn").</summary>
        public long Overflow { get; }
    }
}
