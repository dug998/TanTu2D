using UnityEngine;

public sealed class JadeSound : MonoBehaviour
{
    const int Rate = 22050;
    static readonly float[] P = { 261.63f, 293.66f, 329.63f, 392.00f, 440.00f, 523.25f, 587.33f, 659.25f, 783.99f, 880.00f };
    delegate void Fill(float[] d);
    AudioClip[] clips;
    AudioSource src;
    uint seed = 20251114u;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        if (src == null) src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false; src.spatialBlend = 0f; src.volume = 0.55f;
        clips = new AudioClip[7];
        clips[0] = Make("Sword", 0.32f, d => { Swish(d, 0f, 0.22f, 0.5f, 0.05f, 0.6f); Pluck(d, 0.04f, P[8], 0.28f, 0.25f, 14f); Pluck(d, 0.04f, P[9] * 2f, 0.2f, 0.08f, 22f); });
        clips[1] = Make("Lotus", 0.55f, d => { Pluck(d, 0f, P[4], 0.5f, 0.3f, 9f); Pluck(d, 0.07f, P[5], 0.45f, 0.3f, 9f); Pluck(d, 0.14f, P[7], 0.4f, 0.35f, 8f); });
        clips[2] = Make("Shift", 0.9f, d => { for (int k = 0; k < P.Length; k++) Pluck(d, k * 0.045f, P[k], 0.45f, 0.18f, 7f); Gong(d, 0.45f, P[0] * 0.5f, 0.45f, 0.2f, 5f); });
        clips[3] = Make("Roar", 1.6f, d => { Gong(d, 0f, 65.4f, 1.6f, 0.55f, 2.2f); Growl(d, 0f, 1.1f, 0.35f); Gong(d, 0.05f, 98f, 1.4f, 0.25f, 2.8f); });
        clips[4] = Make("Victory", 1.8f, d =>
        {
            int[] m = { 3, 4, 5, 6, 7 };
            for (int k = 0; k < m.Length; k++) Pluck(d, k * 0.13f, P[m[k]], 0.6f, 0.3f, 6f);
            Pluck(d, 0.7f, P[5], 1.1f, 0.22f, 3f); Pluck(d, 0.7f, P[7], 1.1f, 0.22f, 3f); Pluck(d, 0.7f, P[9], 1.1f, 0.18f, 3f);
            Gong(d, 0.7f, P[0] * 0.5f, 1.1f, 0.18f, 3f);
        });
        clips[5] = Make("Hit", 0.3f, d => { Thump(d, 0f, 0.25f, 0.6f); Swish(d, 0f, 0.08f, 0.35f, 0.5f, 0.15f); Pluck(d, 0f, P[1] * 0.5f, 0.25f, 0.15f, 18f); });
        clips[6] = Make("Dash", 0.35f, d => { Swish(d, 0f, 0.3f, 0.55f, 0.03f, 0.4f); Pluck(d, 0.02f, P[6], 0.3f, 0.1f, 12f); });
    }

    public void Play(int id)
    {
        if (clips == null || id < 0 || id >= clips.Length || clips[id] == null) return;
        src.PlayOneShot(clips[id], 0.8f);
    }

    AudioClip Make(string name, float sec, Fill f)
    {
        int n = (int)(sec * Rate);
        float[] d = new float[n];
        f(d);
        float peak = 0f;
        for (int i = 0; i < n; i++) peak = Mathf.Max(peak, Mathf.Abs(d[i]));
        float g = peak > 0f ? 0.42f / peak : 0f;
        int fade = Mathf.Max(1, n / 4), fin = Mathf.Min(64, n);
        for (int i = 0; i < n; i++)
        {
            float e = i < fin ? (float)i / fin : 1f;
            int r = n - 1 - i;
            if (r < fade) e *= 0.5f - 0.5f * (float)System.Math.Cos(System.Math.PI * r / fade);
            d[i] *= g * e;
        }
        AudioClip c = AudioClip.Create("Jade_" + name, n, 1, Rate, false);
        c.SetData(d, 0);
        return c;
    }

    float Noise() { seed = seed * 1664525u + 1013904223u; return (seed >> 8) / 8388608f - 1f; }

    void Pluck(float[] d, float t0, float f, float dur, float amp, float decay)
    {
        int s = (int)(t0 * Rate), len = (int)(dur * Rate);
        for (int i = 0; i < len && s + i < d.Length; i++)
        {
            double t = (double)i / Rate, ph = 2.0 * System.Math.PI * f * t;
            double env = System.Math.Exp(-decay * t) * System.Math.Min(1.0, t * 300.0);
            double v = System.Math.Sin(ph + 0.002 * System.Math.Sin(2.0 * System.Math.PI * 5.5 * t) * f) + 0.35 * System.Math.Sin(2.0 * ph) + 0.12 * System.Math.Sin(3.0 * ph + 0.3);
            d[s + i] += (float)(amp * env * v);
        }
    }

    void Gong(float[] d, float t0, float f, float dur, float amp, float decay)
    {
        double[] r = { 1.0, 1.48, 2.15, 2.9, 4.1 };
        int s = (int)(t0 * Rate), len = (int)(dur * Rate);
        for (int i = 0; i < len && s + i < d.Length; i++)
        {
            double t = (double)i / Rate, v = 0.0;
            for (int k = 0; k < r.Length; k++) v += System.Math.Sin(2.0 * System.Math.PI * f * r[k] * t) * System.Math.Exp(-decay * (1.0 + k * 0.6) * t) / (1.0 + k);
            d[s + i] += (float)(amp * v * System.Math.Min(1.0, t * 150.0));
        }
    }

    void Swish(float[] d, float t0, float dur, float amp, float a0, float a1)
    {
        int s = (int)(t0 * Rate), len = (int)(dur * Rate); float y = 0f;
        for (int i = 0; i < len && s + i < d.Length; i++)
        {
            float p = (float)i / len; y += Mathf.Lerp(a0, a1, p) * (Noise() - y);
            d[s + i] += amp * Mathf.Sin(Mathf.PI * p) * y;
        }
    }

    void Growl(float[] d, float t0, float dur, float amp)
    {
        int s = (int)(t0 * Rate), len = (int)(dur * Rate); float y = 0f;
        for (int i = 0; i < len && s + i < d.Length; i++)
        {
            float p = (float)i / len, t = (float)i / Rate; y += 0.04f * (Noise() - y);
            d[s + i] += amp * Mathf.Sin(Mathf.PI * p) * (0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * 28f * t)) * y * 3f;
        }
    }

    void Thump(float[] d, float t0, float dur, float amp)
    {
        int s = (int)(t0 * Rate), len = (int)(dur * Rate); double ph = 0.0;
        for (int i = 0; i < len && s + i < d.Length; i++)
        {
            double t = (double)i / Rate; ph += 2.0 * System.Math.PI * (140.0 * System.Math.Exp(-18.0 * t) + 55.0) / Rate;
            d[s + i] += (float)(amp * System.Math.Sin(ph) * System.Math.Exp(-14.0 * t));
        }
    }
}
