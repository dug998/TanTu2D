namespace Game.Shared.Cultivation
{
    /// <summary>Tỉ lệ phá bình cảnh: gốc + tích lũy + cộng thêm, tối đa 100% (file 02 §2.1).</summary>
    public readonly struct PhaChuongChance
    {
        public PhaChuongChance(int baseBp, int tichLuyBp, int bonusBp)
        {
            BaseBp = baseBp;
            TichLuyBp = tichLuyBp;
            BonusBp = bonusBp;
        }

        public int BaseBp { get; }
        public int TichLuyBp { get; }
        public int BonusBp { get; }
        public int FinalBp => System.Math.Min(CultivationRules.FullBp, BaseBp + TichLuyBp + BonusBp);
    }
}
