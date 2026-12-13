using UnityEngine;

namespace Game.Client.World
{
    /// <summary>
    /// Ảnh tạm sinh bằng code cho tới khi có asset thật (M4 tileset). Kích thước theo art bible:
    /// nhân vật cao 64 px (60–68), PPU 64 → 1 unit; pivot ở giữa chân.
    /// </summary>
    public static class PlaceholderSprites
    {
        public const int PixelsPerUnit = 64;

        private static Sprite _tile;
        private static Sprite _shadow;
        private static Sprite _whitePixelCenter;
        private static Sprite _whitePixelLeft;
        private static Sprite _targetRing;

        /// <summary>Ô 64×64 px trắng có viền mờ để thấy lưới ô.</summary>
        public static Sprite Tile => _tile ? _tile : _tile = MakeTile();

        public static Sprite Shadow => _shadow ? _shadow : _shadow = MakeEllipse(40, 14);

        /// <summary>Ô 1×1 trắng (PPU 1, tâm giữa) để kéo thành nền thanh máu.</summary>
        public static Sprite WhitePixelCenter => _whitePixelCenter ? _whitePixelCenter : _whitePixelCenter = MakeWhitePixel(new Vector2(0.5f, 0.5f));

        /// <summary>Ô 1×1 trắng (PPU 1, tâm mép trái) để kéo thanh máu từ trái sang phải.</summary>
        public static Sprite WhitePixelLeft => _whitePixelLeft ? _whitePixelLeft : _whitePixelLeft = MakeWhitePixel(new Vector2(0f, 0.5f));

        /// <summary>Vòng tròn elip màu đỏ nhạt dưới chân quái đang nhắm làm mục tiêu.</summary>
        public static Sprite TargetRing => _targetRing ? _targetRing : _targetRing = MakeTargetRing(48, 20);

        private static Sprite MakeTile()
        {
            const int size = PixelsPerUnit;
            var texture = NewTexture(size, size);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool edge = x == 0 || y == 0;
                    pixels[y * size + x] = edge ? new Color32(220, 220, 220, 255) : new Color32(255, 255, 255, 255);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            // FullRect: bắt buộc cho SpriteDrawMode.Tiled (nền ghép ô).
            return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.zero, PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        private static Sprite MakeEllipse(int width, int height)
        {
            var texture = NewTexture(width, height);
            var pixels = new Color32[width * height];
            float rx = width / 2f;
            float ry = height / 2f;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = (x + 0.5f - rx) / rx;
                    float dy = (y + 0.5f - ry) / ry;
                    byte alpha = dx * dx + dy * dy <= 1f ? (byte)90 : (byte)0;
                    pixels[y * width + x] = new Color32(0, 0, 0, alpha);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), PixelsPerUnit);
        }

        private static Sprite MakeWhitePixel(Vector2 pivot)
        {
            var texture = NewTexture(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 1, 1), pivot, 1f, 0, SpriteMeshType.FullRect);
        }

        private static Sprite MakeTargetRing(int width, int height)
        {
            var texture = NewTexture(width, height);
            var pixels = new Color32[width * height];
            float rx = width / 2f;
            float ry = height / 2f;
            var ringColor = new Color32(255, 105, 95, 225);
            var clear = new Color32(0, 0, 0, 0);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = (x + 0.5f - rx) / rx;
                    float dy = (y + 0.5f - ry) / ry;
                    float distSq = dx * dx + dy * dy;
                    bool onRing = distSq <= 1f && distSq >= 0.62f;
                    pixels[y * width + x] = onRing ? ringColor : clear;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), PixelsPerUnit);
        }

        private static Texture2D NewTexture(int width, int height)
        {
            return new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
        }
    }
}
