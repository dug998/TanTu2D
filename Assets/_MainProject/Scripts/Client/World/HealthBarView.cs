using UnityEngine;

namespace Game.Client.World
{
    /// <summary>
    /// Thanh máu đơn giản trên đầu thực thể (2 SpriteRenderer: nền tối + phần máu), rộng 0,8 ô.
    /// </summary>
    public sealed class HealthBarView : MonoBehaviour
    {
        private const float BarWidth = 0.8f;
        private const float BarHeight = 6f / PlaceholderSprites.PixelsPerUnit;
        private const float BorderPixels = 1f / PlaceholderSprites.PixelsPerUnit;
        private const int BackgroundOrder = short.MaxValue - 4;
        private const int FillOrder = short.MaxValue - 3;

        private static readonly Color BackgroundColor = new Color(0.10f, 0.10f, 0.12f, 0.88f);

        private SpriteRenderer _background;
        private SpriteRenderer _fill;
        private Color _fillBaseColor;
        private float _ratio = 1f;
        private float _alpha = 1f;

        /// <summary>Tạo thanh máu gắn trên đầu thực thể với vị trí cục bộ và màu phần máu.</summary>
        public static HealthBarView Create(Transform parent, float localY, Color fillColor)
        {
            var go = new GameObject("thanh_mau");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, localY, 0f);

            HealthBarView bar = go.AddComponent<HealthBarView>();
            bar.Build(fillColor);
            return bar;
        }

        /// <summary>Cập nhật tỉ lệ máu hiển thị từ HP hiện tại và HP tối đa.</summary>
        public void SetHealth(long hp, long hpMax)
        {
            _ratio = hpMax > 0 ? Mathf.Clamp01((float)hp / hpMax) : 1f;
            ApplyFillWidth();
        }

        /// <summary>Đặt độ mờ cho cả nền và phần máu (dùng khi quái chết mờ dần).</summary>
        public void SetAlpha(float alpha)
        {
            _alpha = Mathf.Clamp01(alpha);
            ApplyColors();
        }

        private void Build(Color fillColor)
        {
            _fillBaseColor = fillColor;

            var bgGo = new GameObject("nen");
            bgGo.transform.SetParent(transform, false);
            bgGo.transform.localScale = new Vector3(BarWidth + BorderPixels * 2f, BarHeight + BorderPixels * 2f, 1f);
            _background = bgGo.AddComponent<SpriteRenderer>();
            _background.sprite = PlaceholderSprites.WhitePixelCenter;
            _background.sortingOrder = BackgroundOrder;

            var fillGo = new GameObject("mau");
            fillGo.transform.SetParent(transform, false);
            fillGo.transform.localPosition = new Vector3(-BarWidth * 0.5f, 0f, 0f);
            _fill = fillGo.AddComponent<SpriteRenderer>();
            _fill.sprite = PlaceholderSprites.WhitePixelLeft;
            _fill.sortingOrder = FillOrder;

            ApplyFillWidth();
            ApplyColors();
        }

        private void ApplyFillWidth()
        {
            if (_fill == null)
            {
                return;
            }

            _fill.transform.localScale = new Vector3(BarWidth * _ratio, BarHeight, 1f);
        }

        private void ApplyColors()
        {
            if (_background != null)
            {
                Color bg = BackgroundColor;
                bg.a *= _alpha;
                _background.color = bg;
            }

            if (_fill != null)
            {
                Color fg = _fillBaseColor;
                fg.a *= _alpha;
                _fill.color = fg;
            }
        }
    }
}
