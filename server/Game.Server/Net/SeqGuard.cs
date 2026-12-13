using System.Collections.Generic;
using Game.Shared.Net;

namespace Game.Server.Net
{
    /// <summary>Bỏ qua lệnh trùng seq trong 30 giây (file 27 §1, chống bấm trùng). Mỗi phiên một instance, chỉ luồng đọc dùng.</summary>
    public sealed class SeqGuard
    {
        private readonly Dictionary<int, long> _seenAt = new Dictionary<int, long>();
        private readonly Queue<KeyValuePair<int, long>> _order = new Queue<KeyValuePair<int, long>>();

        /// <summary>true nếu seq mới (và ghi nhận); false nếu đã thấy trong cửa sổ.</summary>
        public bool TryAccept(int seq, long nowMs)
        {
            while (_order.Count > 0 && nowMs - _order.Peek().Value > ProtocolInfo.DuplicateSeqWindowMs)
            {
                KeyValuePair<int, long> old = _order.Dequeue();
                if (_seenAt.TryGetValue(old.Key, out long at) && at == old.Value)
                {
                    _seenAt.Remove(old.Key);
                }
            }

            if (_seenAt.ContainsKey(seq))
            {
                return false;
            }

            _seenAt[seq] = nowMs;
            _order.Enqueue(new KeyValuePair<int, long>(seq, nowMs));
            return true;
        }
    }
}
