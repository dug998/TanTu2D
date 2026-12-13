namespace Game.Shared.Combat
{
    /// <summary>Kết quả sau khi tính sát thương một đòn đánh.</summary>
    public struct DamageResult
    {
        public bool Hit { get; set; }
        public bool Crit { get; set; }
        public long Amount { get; set; }
        public int ElementBp { get; set; }
        public long Lifesteal { get; set; }

        public DamageResult(bool hit, bool crit, long amount, int elementBp, long lifesteal)
        {
            Hit = hit;
            Crit = crit;
            Amount = amount;
            ElementBp = elementBp;
            Lifesteal = lifesteal;
        }
    }
}
