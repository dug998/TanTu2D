using Game.Shared.Kiep;

namespace Game.Server.World
{
    /// <summary>Một phiên độ Thiên Kiếp của người chơi trên server (file 33 §4.1). Chỉ dùng trên luồng game.</summary>
    public sealed class KiepSession
    {
        public KiepSession(KiepRun run, KiepRow row, uint seed)
        {
            Run = run;
            Row = row;
            Seed = seed;
        }

        public KiepRun Run { get; }
        public KiepRow Row { get; }

        /// <summary>Seed bộ ngẫu nhiên của phiên, ghi log để tái hiện.</summary>
        public uint Seed { get; }

        /// <summary>Đang chờ người chơi chọn thẻ cho đợt <see cref="KiepRun.Wave"/>.</summary>
        public bool WaitingPick { get; set; }

        /// <summary>Hết hạn chọn thẻ (ms server); quá hạn thì chọn thẻ Gợi ý.</summary>
        public long DeadlineMs { get; set; }

        /// <summary>Lúc gửi đợt kế (hoặc chốt kết quả khi đã xong), để client kịp diễn sét.</summary>
        public long NextStepMs { get; set; }

        /// <summary>Log thẻ Chuyển Vận chưa gửi (gộp vào KIEP_RESULT của đợt).</summary>
        public string PendingLog { get; set; } = "";
    }
}
