namespace Game.Shared.Kiep
{
    /// <summary>Khoảng sát thương dự báo (min–max) của đợt sét hiện tại sau mọi giảm trừ.</summary>
    public readonly struct KiepDamageRange
    {
        public KiepDamageRange(long min, long max)
        {
            Min = min;
            Max = max;
        }

        public long Min { get; }
        public long Max { get; }
    }
}
