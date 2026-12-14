using System.Collections.Generic;
using Game.Shared.Net.Messages;
using UnityEngine;

namespace Game.Client.World
{
    /// <summary>
    /// Trạng thái Thiên Kiếp phía client, cập nhật từ hai gói server đẩy KIEP_WAVE và KIEP_RESULT.
    /// Client chỉ giữ dữ liệu để hiển thị HUD và hiệu ứng; mọi tính toán do server quyết định.
    /// </summary>
    public sealed class KiepState
    {
        private const int MaxLogLines = 5;
        private const float BoltSeconds = 0.6f;
        private const float MillisecondsPerSecond = 1000f;

        /// <summary>Gói KIEP_WAVE mới nhất của đợt hiện tại.</summary>
        public KiepWave Wave { get; private set; }

        /// <summary>Mốc Time.unscaledTime hết giờ chọn thẻ cho đợt hiện tại.</summary>
        public float DeadlineAt { get; private set; }

        /// <summary>Đang trong quá trình độ Thiên Kiếp (bao gồm 3 giây hiện kết quả cuối).</summary>
        public bool Active { get; set; }

        /// <summary>Đã gửi KIEP_PICK (hoặc đã có KIEP_RESULT) cho đợt hiện tại.</summary>
        public bool Picked { get; set; }

        /// <summary>Tối đa 5 dòng nhật ký mới nhất nhận từ KIEP_RESULT.Log.</summary>
        public List<string> Log { get; } = new List<string>();

        /// <summary>Kết quả giáng sét mới nhất của đợt hiện tại (null trước khi sét giáng).</summary>
        public KiepResult LastResult { get; private set; }

        /// <summary>Mốc Time.unscaledTime lúc nhận LastResult để diễn hiệu ứng tia sét.</summary>
        public float ResultAt { get; private set; }

        /// <summary>Thiên Kiếp đã kết thúc (thành công hoặc thất bại).</summary>
        public bool Finished { get; private set; }

        /// <summary>Kết quả cuối cùng khi Finished == true.</summary>
        public bool Success { get; private set; }

        /// <summary>Mốc Time.unscaledTime lúc kết thúc để giữ chữ kết quả 3 giây.</summary>
        public float FinishedAt { get; private set; }

        /// <summary>HP hiện tại để vẽ thanh máu trên HUD Thiên Kiếp.</summary>
        public long CurrentHp { get; private set; }

        /// <summary>Số phiên bản tăng mỗi khi trạng thái đổi, giúp UI cache chuỗi không cấp phát mỗi khung.</summary>
        public int Version { get; private set; }

        /// <summary>Áp dụng gói KIEP_WAVE mới (đợt mới hoặc rút lại thẻ cùng đợt).</summary>
        public void ApplyWave(KiepWave wave)
        {
            if (wave == null)
            {
                return;
            }

            if (!Active || Finished)
            {
                Log.Clear();
                Finished = false;
                Success = false;
                FinishedAt = 0f;
            }

            Wave = wave;
            DeadlineAt = Time.unscaledTime + Mathf.Max(0, wave.DeadlineMs) / MillisecondsPerSecond;
            Active = true;
            Picked = false;
            LastResult = null;
            ResultAt = 0f;
            CurrentHp = wave.Hp;
            Version++;
        }

        /// <summary>Áp dụng gói KIEP_RESULT sau khi đợt sét giáng hoặc kết thúc kiếp.</summary>
        public void ApplyResult(KiepResult result)
        {
            if (result == null)
            {
                return;
            }

            LastResult = result;
            ResultAt = Time.unscaledTime;
            CurrentHp = result.HpAfter;
            Picked = true;
            AppendLog(result.Log);

            if (result.Finished)
            {
                Finished = true;
                Success = result.Success;
                // Chữ kết quả hiện sau khi các tia diễn xong (mỗi tia 0,6 s, file 33 §4.1), trùng lúc server báo lên cấp / tử vong.
                FinishedAt = Time.unscaledTime + result.Hits.Length * BoltSeconds;
            }

            Version++;
        }

        /// <summary>Xóa toàn bộ trạng thái Thiên Kiếp (khi vào thế giới mới).</summary>
        public void Reset()
        {
            Wave = null;
            DeadlineAt = 0f;
            Active = false;
            Picked = false;
            Log.Clear();
            LastResult = null;
            ResultAt = 0f;
            Finished = false;
            Success = false;
            FinishedAt = 0f;
            CurrentHp = 0;
            Version++;
        }

        private void AppendLog(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return;
            }

            Log.Add(line.Trim());
            while (Log.Count > MaxLogLines)
            {
                Log.RemoveAt(0);
            }
        }
    }
}
