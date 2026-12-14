using System.Collections.Generic;
using System.Globalization;
using Game.Shared.Net.Messages;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Combat
{
    /// <summary>
    /// Quản lý số bay chiến đấu (A4) qua <see cref="GUPool"/>, luân phiên lệch ngang để không chồng chữ.
    /// Giới hạn tối đa 40 số đồng thời theo feel.csv (sobay_toida).
    /// </summary>
    public sealed class FloatingNumberPool : MonoBehaviour
    {
        private const int PrewarmCount = 16;
        private const int MaxActiveCount = 40;
        private const float SpawnHeightOffset = 1.15f;

        private static readonly float[] HorizontalStagger = { -0.25f, 0f, 0.25f };
        private static readonly NumberFormatInfo DotSeparatorFormat = new NumberFormatInfo { NumberGroupSeparator = "." };

        private static readonly Color NormalColor = Color.white;
        private static readonly Color CritColor = new Color(1f, 0.86f, 0.22f, 1f);
        private static readonly Color SelfDamageColor = new Color(0.96f, 0.26f, 0.24f, 1f);
        private static readonly Color SelfCritColor = new Color(1f, 0.34f, 0.24f, 1f);
        private static readonly Color DodgeColor = new Color(0.76f, 0.76f, 0.80f, 1f);
        private static readonly Color HealColor = new Color(0.32f, 0.92f, 0.42f, 1f);

        private readonly List<FloatingNumber> _active = new List<FloatingNumber>(MaxActiveCount);
        private bool _quitting;
        private FloatingNumber _template;
        private int _staggerIndex;

        /// <summary>Khởi tạo bản mẫu và làm ấm bể GUPool một lần.</summary>
        public void Init()
        {
            if (_template != null)
            {
                return;
            }

            _template = FloatingNumber.CreateTemplate(transform);
            GUPool.Prewarm(_template, PrewarmCount);
        }

        /// <summary>Hiện số sát thương / né / hồi máu trên đầu mục tiêu.</summary>
        public void ShowDamage(Vector2 entityPos, long value, DamageKind kind, bool isSelfTarget)
        {
            if (_template == null)
            {
                Init();
            }

            if (_active.Count >= MaxActiveCount)
            {
                RecycleOldest();
            }

            float offsetX = HorizontalStagger[_staggerIndex];
            _staggerIndex = (_staggerIndex + 1) % HorizontalStagger.Length;
            Vector3 spawnPos = new Vector3(entityPos.x + offsetX, entityPos.y + SpawnHeightOffset, 0f);

            string text;
            Color color;
            bool isCrit = false;

            switch (kind)
            {
                case DamageKind.Ne:
                    text = "Né";
                    color = DodgeColor;
                    break;
                case DamageKind.Hoi:
                    text = $"+{FormatNumber(value)}";
                    color = HealColor;
                    break;
                case DamageKind.Bao:
                    text = FormatNumber(value);
                    color = isSelfTarget ? SelfCritColor : CritColor;
                    isCrit = true;
                    break;
                default:
                    text = FormatNumber(value);
                    color = isSelfTarget ? SelfDamageColor : NormalColor;
                    break;
            }

            FloatingNumber instance = GUPool.Spawn(_template, spawnPos, Quaternion.identity, transform);
            if (instance == null)
            {
                return;
            }

            _active.Add(instance);
            instance.Play(spawnPos, text, color, isCrit, OnNumberCompleted);
        }

        /// <summary>Hiện chữ bay tùy chỉnh (nhận đồ, linh thạch, kết quả cường hóa) trên đầu thực thể.</summary>
        public void ShowText(Vector2 entityPos, string text, Color color, float scale = 0.65f, float duration = 1.0f)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            if (_template == null)
            {
                Init();
            }

            if (_active.Count >= MaxActiveCount)
            {
                RecycleOldest();
            }

            float offsetX = HorizontalStagger[_staggerIndex];
            _staggerIndex = (_staggerIndex + 1) % HorizontalStagger.Length;
            Vector3 spawnPos = new Vector3(entityPos.x + offsetX, entityPos.y + SpawnHeightOffset, 0f);

            FloatingNumber instance = GUPool.Spawn(_template, spawnPos, Quaternion.identity, transform);
            if (instance == null)
            {
                return;
            }

            _active.Add(instance);
            instance.Play(spawnPos, text, color, false, OnNumberCompleted, scale, duration);
        }

        /// <summary>Trả toàn bộ số đang bay về pool (khi đổi map hoặc dọn cảnh).</summary>
        public void ClearAll()
        {
            _active.Clear();
            if (_template != null && GUPoolers.IsInitialized)
            {
                GUPool.DeSpawnAll(_template);
            }
        }

        private void OnApplicationQuit()
        {
            _quitting = true;
        }

        private void OnDestroy()
        {
            // Khi thoát game GUPoolers đã bị hủy, không trả về pool nữa (tránh NullReference lúc dừng Play Mode).
            if (!_quitting)
            {
                ClearAll();
            }
        }

        private void OnNumberCompleted(FloatingNumber number)
        {
            _active.Remove(number);
        }

        private void RecycleOldest()
        {
            FloatingNumber oldest = _active[0];
            _active.RemoveAt(0);
            if (oldest != null && GUPoolers.IsInitialized)
            {
                GUPool.DeSpawn(oldest);
            }
        }

        private static string FormatNumber(long value)
        {
            return value.ToString("#,0", DotSeparatorFormat);
        }
    }
}
