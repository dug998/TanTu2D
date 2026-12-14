using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.Ui
{
    /// <summary>
    /// Hàng đợi thông báo ngắn (gói NOTICE): tối đa 3 dòng xếp chồng 2,5 giây
    /// và băng chữ vàng kênh Thế giới (NoticeKind.TheGioi) trên đầu màn hình 5 giây (D7).
    /// </summary>
    public sealed class NoticeQueue
    {
        public const int MaxVisible = 3;
        private const float DefaultDurationSeconds = 2.5f;
        private const float WorldBannerDurationSeconds = 5f;
        private const string WorldPrefix = "[Thế giới]";

        private struct Entry
        {
            public string Text;
            public float ExpireAt;
        }

        private readonly List<Entry> _entries = new List<Entry>(MaxVisible);
        private string _worldText = "";
        private float _worldExpireAt;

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

        /// <summary>Hiện băng chữ vàng trên đầu màn hình 5 giây với tiền tố "[Thế giới]" (D7).</summary>
        public void PushWorld(string text, float durationSeconds = WorldBannerDurationSeconds)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            string trimmed = text.Trim();
            _worldText = trimmed.StartsWith(WorldPrefix, StringComparison.Ordinal)
                ? trimmed
                : $"{WorldPrefix} {trimmed}";
            _worldExpireAt = Time.unscaledTime + Mathf.Max(0.1f, durationSeconds);
        }

        /// <summary>Lấy nội dung băng Thế giới đang hoạt động; trả chuỗi rỗng nếu đã hết hạn.</summary>
        public string GetActiveWorldBanner()
        {
            if (_worldText.Length == 0)
            {
                return "";
            }

            if (Time.unscaledTime >= _worldExpireAt)
            {
                _worldText = "";
                return "";
            }

            return _worldText;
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
            _worldText = "";
            _worldExpireAt = 0f;
        }
    }
}
