using Game.Client.Data;
using Game.Client.World;
using UnityEngine;

namespace Game.Client.Map
{
    internal sealed class MapWeather
    {
        private Transform _screen;
        private Transform _fog;
        private Material _material;
        private Transform _particles;

        internal void Build(Transform parent, MapSprites sprites, ClientMapTheme theme, bool mist)
        {
            _screen = new GameObject("KhongKhi").transform;
            _screen.SetParent(parent, false);
            Color last = theme.Palette[theme.Palette.Length - 1];
            Panel(_screen, sprites.Make("Troi", 1, 64, new MapPixels(1, 64).Sky(last), true, 1),
                -32000, Color.white).localScale = new Vector3(1, 1f / 64, 1);
            Color tint = theme.OverlayColor;
            tint.a = theme.OverlayAlpha;
            if (tint.a > 0) Panel(_screen, PlaceholderSprites.WhitePixelCenter, 31000, tint);
            if (mist)
                _fog = Panel(parent, sprites.Make("MeVu", 1024, 1024, new MapPixels(1024, 1024).Mist(), true, 8),
                    32600, Color.white);

            string text = theme.Ambient.ToLowerInvariant();
            bool smoke = text.Contains("khói") || text.Contains("sương");
            bool snow = text.Contains("tuyết");
            bool leaf = text.Contains("lá") || text.Contains("bồ công anh") || text.Contains("tro") || text.Contains("cát");
            bool glow = text.Contains("đom đóm") || text.Contains("hồn quang") ||
                text.Contains("tinh thể") || theme.OverlayText.Contains("mạch linh khí");
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) return;
            _material = new Material(shader);
            _material.mainTexture = sprites.Make("Hat", 32, 32, new MapPixels(32, 32).Particle(), true).texture;
            _particles = new GameObject("HatNen").transform;
            _particles.SetParent(parent, false);
            if (smoke) Emit(true, false, MapPixels.Rgb(0xD8DEE6, 22), 0.08f);
            if (snow || leaf) Emit(false, false, snow ? Color.white : MapPixels.Rgb(0xFFE08A), -0.8f);
            if (glow) Emit(false, true, MapPixels.Rgb(0xFFF2B3), 0.25f);
        }

        private void Emit(bool smoke, bool glow, Color color, float rise)
        {
            var ps = new GameObject("Hat").AddComponent<ParticleSystem>();
            ps.transform.SetParent(_particles, false);
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.maxParticles = 20;
            main.startLifetime = 6;
            main.startSpeed = 0;
            main.startSize = smoke ? 1.4f : 0.065f;
            main.startColor = color;
            main.loop = true;
            main.prewarm = true;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(23, 14, 0.01f);
            var emission = ps.emission;
            emission.rateOverTime = 3;
            var velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.x = smoke ? 0.24f : 0.4f;
            velocity.y = rise;
            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.25f),
                    new GradientAlphaKey(glow ? 0 : 1, 0.5f), new GradientAlphaKey(1, 0.75f), new GradientAlphaKey(0, 1) });
            fade.color = gradient;
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = _material;
            renderer.sortingOrder = 30500;
            ps.Play();
        }

        private static Transform Panel(Transform parent, Sprite sprite, int order, Color color)
        {
            SpriteRenderer panel = new GameObject(sprite.name).AddComponent<SpriteRenderer>();
            panel.transform.SetParent(parent, false);
            panel.sprite = sprite;
            panel.color = color;
            panel.sortingOrder = order;
            return panel.transform;
        }

        internal void Tick(Camera camera, Vector2 player)
        {
            if (_screen == null) return;
            Vector2 center = camera.transform.position;
            float h = camera.orthographicSize * 2;
            _screen.localPosition = center;
            _screen.localScale = new Vector3(h * camera.aspect, h, 1);
            if (_fog != null) _fog.localPosition = player;
            if (_particles != null) _particles.localPosition = center;
        }

        internal void Clear()
        {
            if (_material != null) Object.Destroy(_material);
            _material = null;
            _screen = _fog = _particles = null;
        }
    }
}
