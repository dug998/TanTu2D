using UnityEngine;

namespace Game.Client.World
{
    /// <summary>
    /// Vòng sáng vàng nở ra quanh chân nhân vật 1 giây khi lên tầng (file 02 §2). Tạm, thay bằng Particle System
    /// từ bộ hạt VFX_HAT_* khi làm VFX (Q108).
    /// </summary>
    public sealed class LevelUpGlow : MonoBehaviour
    {
        private const float DurationSeconds = 1f;
        private const float StartScale = 1f;
        private const float EndScale = 3f;
        private const int SortingOffset = 50;
        private static readonly Color GlowColor = new Color(1f, 0.85f, 0.3f, 0.9f);

        private SpriteRenderer _renderer;
        private float _elapsed;

        public static void Play(Transform target, int sortingOrder)
        {
            var go = new GameObject("LevelUpGlow");
            go.transform.SetParent(target, false);
            LevelUpGlow glow = go.AddComponent<LevelUpGlow>();
            glow._renderer = go.AddComponent<SpriteRenderer>();
            glow._renderer.sprite = PlaceholderSprites.TargetRing;
            glow._renderer.color = GlowColor;
            glow._renderer.sortingOrder = sortingOrder + SortingOffset;
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / DurationSeconds);
            transform.localScale = Vector3.one * Mathf.Lerp(StartScale, EndScale, t);
            Color color = GlowColor;
            color.a *= 1f - t;
            _renderer.color = color;
            if (t >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }
}
