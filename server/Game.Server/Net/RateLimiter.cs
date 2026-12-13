using System.Collections.Generic;
using Game.Shared.Net;

namespace Game.Server.Net
{
    /// <summary>
    /// Giới hạn số lệnh mỗi giây theo loại (file 21 §5, file 27 §1). Cửa sổ 1 giây cố định, đủ cho chống spam.
    /// Mỗi phiên một instance, chỉ luồng đọc dùng.
    /// </summary>
    public sealed class RateLimiter
    {
        private const int DefaultPerSecond = 10;
        private const long WindowMs = 1000;

        private static readonly Dictionary<string, int> Limits = new Dictionary<string, int>
        {
            { Op.MoveInput, 30 },
            { Op.Ping, 4 },
            { Op.GmCommand, 5 }
        };

        private readonly Dictionary<string, int> _counts = new Dictionary<string, int>();
        private long _windowStart;

        public bool Allow(string op, long nowMs)
        {
            if (nowMs - _windowStart >= WindowMs)
            {
                _windowStart = nowMs;
                _counts.Clear();
            }

            _counts.TryGetValue(op, out int used);
            int limit = Limits.TryGetValue(op, out int custom) ? custom : DefaultPerSecond;
            if (used >= limit)
            {
                return false;
            }

            _counts[op] = used + 1;
            return true;
        }
    }
}
