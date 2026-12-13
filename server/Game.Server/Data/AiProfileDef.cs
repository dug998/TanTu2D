namespace Game.Server.Data
{
    /// <summary>Một dòng ai_profile.csv (file 20 §2). Khoảng cách đã đổi sang ô, thời gian giữ mili giây.</summary>
    public sealed class AiProfileDef
    {
        public string Id { get; set; }

        /// <summary>Chủ động: tự đánh người vào tầm phát hiện.</summary>
        public bool Aggressive { get; set; }

        public float DetectRange { get; set; }
        public float AttackRange { get; set; }

        /// <summary>Quái tầm xa giữ khoảng cách này với mục tiêu; 0 = áp sát.</summary>
        public float KeepDistance { get; set; }

        /// <summary>Tốc chạy so với tốc gốc người chơi (bp).</summary>
        public int SpeedBp { get; set; }

        public int AttackCycleMs { get; set; }
        public float PatrolRadius { get; set; }
        public int IdleMinMs { get; set; }
        public int IdleMaxMs { get; set; }

        /// <summary>Ra quá xa tâm khu này thì quay về; 0 = không quay về.</summary>
        public float Leash { get; set; }

        /// <summary>Bao lâu không gây được sát thương thì bỏ cuộc quay về; 0 = không bỏ.</summary>
        public int GiveUpMs { get; set; }

        /// <summary>Người mới phải vượt bao nhiêu % điểm thù người hiện tại mới đổi mục tiêu (bp).</summary>
        public int SwitchTargetBp { get; set; }

        public int ReturnSpeedBp { get; set; }
    }
}
