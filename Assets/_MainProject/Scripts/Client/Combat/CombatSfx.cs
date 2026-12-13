// Âm thanh chiến đấu tạm sinh bằng code (A9). Thay bằng AudioManager + AudioIdentity khi có âm thật (M5).

using GameUp.Core;
using UnityEngine;

namespace Game.Client.Combat
{
    /// <summary>
    /// Phát hiệu ứng âm thanh tạm bằng sóng tổng hợp (≤ 0,15 giây) cho vung tay, trúng, bạo kích và chết.
    /// </summary>
    public sealed class CombatSfx : MonoBehaviour
    {
        private const int SampleRate = 22050;
        private const float SwingVolume = 0.35f;
        private const float HitVolume = 0.50f;
        private const float CritVolume = 0.65f;
        private const float DeathVolume = 0.55f;

        private AudioSource _source;
        private AudioClip _swingClip;
        private AudioClip _hitClip;
        private AudioClip _critClip;
        private AudioClip _deathClip;

        private void Awake()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.loop = false;
            _source.spatialBlend = 0f;

            _swingClip = CreateSwingClip();
            _hitClip = CreateHitClip();
            _critClip = CreateCritClip();
            _deathClip = CreateDeathClip();
        }

        private void OnDestroy()
        {
            DestroyClip(ref _swingClip);
            DestroyClip(ref _hitClip);
            DestroyClip(ref _critClip);
            DestroyClip(ref _deathClip);
        }

        /// <summary>Phát tiếng vung tay khi bấm đánh.</summary>
        public void PlaySwing(float volumeScale = 1f)
        {
            PlayClip(_swingClip, SwingVolume * volumeScale);
        }

        /// <summary>Phát tiếng trúng đòn thường.</summary>
        public void PlayHit(float volumeScale = 1f)
        {
            PlayClip(_hitClip, HitVolume * volumeScale);
        }

        /// <summary>Phát tiếng bạo kích.</summary>
        public void PlayCrit(float volumeScale = 1f)
        {
            PlayClip(_critClip, CritVolume * volumeScale);
        }

        /// <summary>Phát tiếng thực thể tử vong.</summary>
        public void PlayDeath(float volumeScale = 1f)
        {
            PlayClip(_deathClip, DeathVolume * volumeScale);
        }

        private void PlayClip(AudioClip clip, float volume)
        {
            if (_source == null || clip == null)
            {
                return;
            }

            float master = AudioSetting.Instance.GetVolume(AudioCategory.Sfx);
            float finalVolume = Mathf.Clamp01(volume * master);
            if (finalVolume <= 0.001f)
            {
                return;
            }

            _source.PlayOneShot(clip, finalVolume);
        }

        private static AudioClip CreateSwingClip()
        {
            const float duration = 0.09f;
            int samples = Mathf.RoundToInt(SampleRate * duration);
            var data = new float[samples];
            uint seed = 0x13579BDFu;
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float env = Mathf.Sin(t * Mathf.PI) * (1f - t * 0.4f);
                float freq = Mathf.Lerp(540f, 180f, t);
                phase += 2f * Mathf.PI * freq / SampleRate;
                float noise = NextNoise(ref seed);
                data[i] = (Mathf.Sin(phase) * 0.45f + noise * 0.35f) * env;
            }

            return BuildClip("SfxVungTay", data);
        }

        private static AudioClip CreateHitClip()
        {
            const float duration = 0.08f;
            int samples = Mathf.RoundToInt(SampleRate * duration);
            var data = new float[samples];
            uint seed = 0x2468ACE1u;
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float env = Mathf.Pow(1f - t, 2.2f);
                float freq = Mathf.Lerp(200f, 65f, t);
                phase += 2f * Mathf.PI * freq / SampleRate;
                float punchNoise = t < 0.25f ? NextNoise(ref seed) * (1f - t * 4f) * 0.55f : 0f;
                data[i] = Mathf.Clamp((Mathf.Sin(phase) * 0.75f + punchNoise) * env, -1f, 1f);
            }

            return BuildClip("SfxTrung", data);
        }

        private static AudioClip CreateCritClip()
        {
            const float duration = 0.14f;
            int samples = Mathf.RoundToInt(SampleRate * duration);
            var data = new float[samples];
            uint seed = 0x55AA33CCu;
            float lowPhase = 0f;
            float highPhase = 0f;
            float overtonePhase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float lowEnv = Mathf.Pow(1f - t, 2.5f);
                float ringEnv = Mathf.Pow(1f - t, 1.4f);

                lowPhase += 2f * Mathf.PI * Mathf.Lerp(170f, 55f, t) / SampleRate;
                highPhase += 2f * Mathf.PI * 880f / SampleRate;
                overtonePhase += 2f * Mathf.PI * 1320f / SampleRate;

                float impact = t < 0.18f ? NextNoise(ref seed) * (1f - t / 0.18f) * 0.5f : 0f;
                float sample = Mathf.Sin(lowPhase) * 0.65f * lowEnv
                    + (Mathf.Sin(highPhase) * 0.30f + Mathf.Sin(overtonePhase) * 0.20f) * ringEnv
                    + impact;
                data[i] = Mathf.Clamp(sample, -1f, 1f);
            }

            return BuildClip("SfxBaoKich", data);
        }

        private static AudioClip CreateDeathClip()
        {
            const float duration = 0.15f;
            int samples = Mathf.RoundToInt(SampleRate * duration);
            var data = new float[samples];
            uint seed = 0x9E3779B9u;
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float env = (1f - t) * (1f - t * 0.5f);
                float freq = Mathf.Lerp(260f, 70f, t * t);
                phase += 2f * Mathf.PI * freq / SampleRate;
                float noise = NextNoise(ref seed) * 0.22f * (1f - t);
                data[i] = Mathf.Clamp((Mathf.Sin(phase) * 0.65f + noise) * env, -1f, 1f);
            }

            return BuildClip("SfxChet", data);
        }

        private static AudioClip BuildClip(string clipName, float[] data)
        {
            AudioClip clip = AudioClip.Create(clipName, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float NextNoise(ref uint state)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return (state & 0xFFFFu) / 32767.5f - 1f;
        }

        private static void DestroyClip(ref AudioClip clip)
        {
            if (clip != null)
            {
                Destroy(clip);
                clip = null;
            }
        }
    }
}
