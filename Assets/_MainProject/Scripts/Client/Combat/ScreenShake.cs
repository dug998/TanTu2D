using Game.Client.World;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Combat
{
    /// <summary>
    /// Rung màn hình bước theo pixel (A5): chỉ kích hoạt khi mình gây hoặc nhận bạo kích.
    /// Biên độ 2 px trong 0,12 giây, làm tròn 1/64 ô để không vỡ Pixel Perfect; tắt được bằng <see cref="Enabled"/>.
    /// </summary>
    public sealed class ScreenShake
    {
        public const string SettingKey = "cai_dat_rung_man";

        private const float CritDurationSeconds = 0.12f;
        private const float CritAmplitudePixels = 2f;
        private const float StepIntervalSeconds = 0.025f;

        /// <summary>Cài đặt bật/tắt rung màn hình lưu cục bộ, mặc định bật.</summary>
        public static readonly BooleanVar Enabled = new BooleanVar(SettingKey, true);

        private float _duration;
        private float _remaining;
        private float _amplitudePixels;
        private float _stepTimer;
        private float _lastAngle;
        private Vector2 _currentOffset;

        /// <summary>Kích hoạt rung màn hình cho đòn bạo kích (2 px, 0,12 giây).</summary>
        public void TriggerCrit()
        {
            if (!Enabled.Value)
            {
                return;
            }

            _duration = CritDurationSeconds;
            _remaining = CritDurationSeconds;
            _amplitudePixels = CritAmplitudePixels;
            _stepTimer = 0f;
            SamplePixelOffset(1f);
        }

        /// <summary>Dừng rung ngay (khi đổi map hoặc dọn cảnh).</summary>
        public void ResetShake()
        {
            _remaining = 0f;
            _currentOffset = Vector2.zero;
        }

        /// <summary>Tính độ lệch camera ở khung hiện tại, đã làm tròn theo lưới pixel 1/64 ô.</summary>
        public Vector2 EvaluateOffset(float dt)
        {
            if (_remaining <= 0f || !Enabled.Value)
            {
                _remaining = 0f;
                _currentOffset = Vector2.zero;
                return Vector2.zero;
            }

            _remaining -= dt;
            if (_remaining <= 0f)
            {
                _remaining = 0f;
                _currentOffset = Vector2.zero;
                return Vector2.zero;
            }

            _stepTimer += dt;
            if (_stepTimer >= StepIntervalSeconds)
            {
                _stepTimer -= StepIntervalSeconds;
                float decay = Mathf.Clamp01(_remaining / _duration);
                SamplePixelOffset(decay);
            }

            return _currentOffset;
        }

        private void SamplePixelOffset(float decay)
        {
            // Đảo góc ít nhất 90° so với bước trước để rung dứt khoát thay vì lệch về một phía.
            float angle = _lastAngle + Random.Range(Mathf.PI * 0.6f, Mathf.PI * 1.4f);
            _lastAngle = angle;

            float pixels = Mathf.Max(1f, Mathf.Round(_amplitudePixels * decay));
            float rawX = Mathf.Cos(angle) * pixels;
            float rawY = Mathf.Sin(angle) * pixels;

            float unitPerPixel = 1f / PlaceholderSprites.PixelsPerUnit;
            float snappedX = Mathf.Round(rawX) * unitPerPixel;
            float snappedY = Mathf.Round(rawY) * unitPerPixel;
            _currentOffset = new Vector2(snappedX, snappedY);
        }
    }
}
