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
        private static Sprite _lootBox;
        private static Sprite _lightPillar;
        private static Sprite _sparkle;
        private static Sprite _weaponGlow;

        /// <summary>Ô 64×64 px trắng có viền mờ để thấy lưới ô.</summary>
        public static Sprite Tile => _tile ? _tile : _tile = MakeTile();

        public static Sprite Shadow => _shadow ? _shadow : _shadow = MakeEllipse(40, 14);

        /// <summary>Ô 1×1 trắng (PPU 1, tâm giữa) để kéo thành nền thanh máu.</summary>
        public static Sprite WhitePixelCenter => _whitePixelCenter ? _whitePixelCenter : _whitePixelCenter = MakeWhitePixel(new Vector2(0.5f, 0.5f));

        /// <summary>Ô 1×1 trắng (PPU 1, tâm mép trái) để kéo thanh máu từ trái sang phải.</summary>
        public static Sprite WhitePixelLeft => _whitePixelLeft ? _whitePixelLeft : _whitePixelLeft = MakeWhitePixel(new Vector2(0f, 0.5f));

        /// <summary>Vòng tròn elip màu đỏ nhạt dưới chân quái đang nhắm làm mục tiêu.</summary>
        public static Sprite TargetRing => _targetRing ? _targetRing : _targetRing = MakeTargetRing(48, 20);

        /// <summary>Ô vuông 0,4 ô (26×26 px) màu trắng có viền tối cho vật phẩm rơi trên đất.</summary>
        public static Sprite LootBox => _lootBox ? _lootBox : _lootBox = MakeLootBox(26);

        /// <summary>Cột sáng dọc cao ~2 ô (16×128 px) mờ dần lên trên cho đồ phẩm cao.</summary>
        public static Sprite LightPillar => _lightPillar ? _lightPillar : _lightPillar = MakeLightPillar(16, 128);

        /// <summary>Ngôi sao pixel 8×8 trắng cho hiệu ứng lấp lánh đồ Pháp+.</summary>
        public static Sprite Sparkle => _sparkle ? _sparkle : _sparkle = MakeSparkle(8);

        /// <summary>Quầng sáng mảnh quanh vũ khí cường hóa +8..+16.</summary>
        public static Sprite WeaponGlow => _weaponGlow ? _weaponGlow : _weaponGlow = MakeWeaponGlow(12, 36);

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

        private static Sprite MakeLootBox(int size)
        {
            var texture = NewTexture(size, size);
            var pixels = new Color32[size * size];
            var border = new Color32(28, 28, 34, 255);
            var innerEdge = new Color32(235, 235, 235, 255);
            var fill = new Color32(255, 255, 255, 255);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool isBorder = x < 2 || y < 2 || x >= size - 2 || y >= size - 2;
                    bool isInner = x == 2 || y == 2 || x == size - 3 || y == size - 3;
                    pixels[y * size + x] = isBorder ? border : (isInner ? innerEdge : fill);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), PixelsPerUnit);
        }

        private static Sprite MakeLightPillar(int width, int height)
        {
            var texture = NewTexture(width, height);
            var pixels = new Color32[width * height];
            float halfW = width * 0.5f;

            for (int y = 0; y < height; y++)
            {
                float vy = 1f - (float)y / (height - 1);
                float vFade = vy * vy;
                for (int x = 0; x < width; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f) - halfW) / halfW;
                    float hFade = Mathf.Clamp01(1f - dx);
                    hFade *= hFade;
                    byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(vFade * hFade) * 230f);
                    pixels[y * width + x] = new Color32(255, 255, 255, alpha);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0f), PixelsPerUnit);
        }

        private static Sprite MakeSparkle(int size)
        {
            var texture = NewTexture(size, size);
            var pixels = new Color32[size * size];
            int mid = size / 2;
            var clear = new Color32(0, 0, 0, 0);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int dx = Mathf.Abs(x - mid);
                    int dy = Mathf.Abs(y - mid);
                    if (dx == 0 && dy == 0)
                    {
                        pixels[y * size + x] = new Color32(255, 255, 255, 255);
                    }
                    else if ((dx == 0 && dy <= 3) || (dy == 0 && dx <= 3))
                    {
                        byte a = (byte)(255 - Mathf.Max(dx, dy) * 55);
                        pixels[y * size + x] = new Color32(255, 255, 255, a);
                    }
                    else if (dx == 1 && dy == 1)
                    {
                        pixels[y * size + x] = new Color32(255, 255, 255, 160);
                    }
                    else
                    {
                        pixels[y * size + x] = clear;
                    }
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), PixelsPerUnit);
        }

        private static Sprite MakeWeaponGlow(int width, int height)
        {
            var texture = NewTexture(width, height);
            var pixels = new Color32[width * height];
            float rx = width * 0.5f;
            float ry = height * 0.5f;

            for (int y = 0; y < height; y++)
            {
                float dy = (y + 0.5f - ry) / ry;
                for (int x = 0; x < width; x++)
                {
                    float dx = (x + 0.5f - rx) / rx;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float intensity = Mathf.Clamp01(1f - dist);
                    byte alpha = (byte)Mathf.RoundToInt(intensity * intensity * 235f);
                    pixels[y * width + x] = new Color32(255, 255, 255, alpha);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.25f), PixelsPerUnit);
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
