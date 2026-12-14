using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.Ui
{
    /// <summary>
    /// Hàng đợi thông báo ngắn (gói NOTICE), hiển thị tối đa 3 dòng xếp chồng trong 2,5 giây.
    /// </summary>
    public sealed class NoticeQueue
    {
        public const int MaxVisible = 3;
        private const float DefaultDurationSeconds = 2.5f;

        private struct Entry
        {
            public string Text;
            public float ExpireAt;
        }

        private readonly List<Entry> _entries = new List<Entry>(MaxVisible);

        public int Count => _entries.Count;

        /// <summary>Thêm một dòng thông báo mới; vượt quá 3 dòng thì bỏ dòng cũ nhất.</summary>
        public void Push(string text, float durationSeconds = DefaultDurationSeconds)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            PruneExpired();
            while (_entries.Count >= MaxVisible)
            {
                _entries.RemoveAt(0);
            }

            _entries.Add(new Entry
            {
                Text = text.Trim(),
                ExpireAt = Time.unscaledTime + Mathf.Max(0.1f, durationSeconds)
            });
        }

        /// <summary>Gỡ các dòng đã hết hạn hiển thị.</summary>
        public void PruneExpired()
        {
            float now = Time.unscaledTime;
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                if (now >= _entries[i].ExpireAt)
                {
                    _entries.RemoveAt(i);
                }
            }
        }

        /// <summary>Lấy nội dung dòng theo chỉ số 0..Count-1.</summary>
        public string GetText(int index)
        {
            return index >= 0 && index < _entries.Count ? _entries[index].Text : "";
        }

        /// <summary>Xóa toàn bộ thông báo đang chờ (khi vào thế giới mới).</summary>
        public void Clear()
        {
            _entries.Clear();
        }
    }
}
