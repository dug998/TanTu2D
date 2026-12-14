namespace Game.Shared.Net
{
    /// <summary>Hằng số giao thức dùng chung client/server.</summary>
    public static class ProtocolInfo
    {
        /// <summary>Phiên bản giao thức. Client khác số này nhận PHIEN_BAN_CU.</summary>
        public const string Version = "0.2.0";

        public const int DefaultPort = 7777;

        /// <summary>Gói lớn nhất (byte, không tính 4 byte độ dài). Lớn hơn coi như hỏng và ngắt kết nối.</summary>
        public const int MaxFrameBytes = 64 * 1024;

        public const int PingIntervalMs = 5000;

        /// <summary>Không nhận được gì trong khoảng này thì coi như mất kết nối.</summary>
        public const int TimeoutMs = 20000;

        /// <summary>Số lần ENTITY_MOVE mỗi giây gửi cho người trong tầm nhìn (file 27).</summary>
        public const int MoveBroadcastHz = 10;

        /// <summary>Lệnh trùng seq trong khoảng này bị bỏ qua (file 27 §1).</summary>
        public const int DuplicateSeqWindowMs = 30000;
    }
}
