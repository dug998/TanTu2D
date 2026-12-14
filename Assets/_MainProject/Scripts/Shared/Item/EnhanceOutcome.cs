namespace Game.Shared.Item
{
    /// <summary>Kết quả sau một lần quay cường hóa trang bị.</summary>
    public struct EnhanceOutcome
    {
        public bool Success { get; set; }
        public int NewLevel { get; set; }
        public int NewAccumBp { get; set; }
        public int RateBp { get; set; }

        public EnhanceOutcome(bool success, int newLevel, int newAccumBp, int rateBp)
        {
            Success = success;
            NewLevel = newLevel;
            NewAccumBp = newAccumBp;
            RateBp = rateBp;
        }
    }
}
