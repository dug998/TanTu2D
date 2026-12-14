namespace Game.Shared.Skill
{
    /// <summary>Một thể hiện buff/debuff đang gắn trên thực thể.</summary>
    public sealed class BuffInstance
    {
        public BuffRow Row { get; set; }
        public long SourceId { get; set; }
        public int ValueBp { get; set; }
        public int Stacks { get; set; }
        public long ExpireMs { get; set; }
        public long NextTickMs { get; set; }

        /// <summary>Công của người gắn tại thời điểm thi triển (dùng cho DOT/HOT).</summary>
        public long SourceAtk { get; set; }

        public int SourceLevel { get; set; }
    }
}
