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
        private const float BuffLabelOffsetY = -0.07f;
        private const float BuffLabelCharSize = 0.036f;
        private const int BuffLabelFontSize = 36;
        private const int BackgroundOrder = short.MaxValue - 4;
        private const int FillOrder = short.MaxValue - 3;
        private const int BuffLabelOrder = short.MaxValue - 2;

        private static readonly Color BackgroundColor = new Color(0.10f, 0.10f, 0.12f, 0.88f);
        private static readonly Color BuffLabelColor = new Color(1f, 0.92f, 0.62f, 1f);

        private SpriteRenderer _background;
        private SpriteRenderer _fill;
        private TextMesh _buffLabel;
        private Color _fillBaseColor;
        private string _cachedBuffText = "";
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

        /// <summary>Cập nhật chữ trạng thái nhỏ dưới thanh máu (chỉ đổi khi chuỗi thật sự khác).</summary>
        public void SetBuffText(string text)
        {
            string normalized = text ?? "";
            if (string.Equals(_cachedBuffText, normalized, System.StringComparison.Ordinal))
            {
                return;
            }

            _cachedBuffText = normalized;
            if (_buffLabel == null)
            {
                return;
            }

            bool hasText = normalized.Length > 0;
            _buffLabel.gameObject.SetActive(hasText);
            if (hasText)
            {
                _buffLabel.text = normalized;
            }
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

            var buffGo = new GameObject("trang_thai");
            buffGo.transform.SetParent(transform, false);
            buffGo.transform.localPosition = new Vector3(0f, BuffLabelOffsetY, 0f);
            _buffLabel = buffGo.AddComponent<TextMesh>();
            _buffLabel.anchor = TextAnchor.UpperCenter;
            _buffLabel.alignment = TextAlignment.Center;
            _buffLabel.characterSize = BuffLabelCharSize;
            _buffLabel.fontSize = BuffLabelFontSize;
            _buffLabel.color = BuffLabelColor;
            MeshRenderer buffRenderer = _buffLabel.GetComponent<MeshRenderer>();
            if (buffRenderer != null)
            {
                buffRenderer.sortingOrder = BuffLabelOrder;
            }

            buffGo.SetActive(false);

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

            if (_buffLabel != null)
            {
                Color bc = BuffLabelColor;
                bc.a *= _alpha;
                _buffLabel.color = bc;
            }
        }
    }
}
