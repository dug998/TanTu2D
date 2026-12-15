using System.Collections.Generic;
using Game.Client.Map;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Rig
{
    /// <summary>
    /// Tờ bộ phận đã cắt sẵn thành Sprite theo ô và điểm khớp của <see cref="RigDef"/> (docs/A0_KY_THUAT.md §3, §7).
    /// Dùng để đổi trang phục nhanh bằng Sprite Swap mà không tạo lại bộ xương.
    /// </summary>
    public sealed class PartSheet
    {
        public const float PixelsPerUnit = 64f;

        private const string Tag = "Rig";
        private static readonly Dictionary<string, PartSheet> _cache = new Dictionary<string, PartSheet>();

        private readonly Texture2D _texture;
        private readonly Dictionary<string, Sprite> _sprites;

        public string Code { get; }

        private PartSheet(string code, Texture2D texture, Dictionary<string, Sprite> sprites)
        {
            Code = code;
            _texture = texture;
            _sprites = sprites;
        }

        /// <summary>Lấy tờ bộ phận từ cache hoặc nạp mới từ Resources/Rig/BoPhan/&lt;maTo&gt;.</summary>
        public static PartSheet Get(string maTo, RigDef rig)
        {
            if (string.IsNullOrEmpty(maTo))
            {
                GULogger.Error(Tag, "Mã tờ bộ phận bị rỗng");
                return null;
            }

            if (rig == null)
            {
                GULogger.Error(Tag, $"Thiếu RigDef khi nạp tờ bộ phận '{maTo}'");
                return null;
            }

            if (_cache.TryGetValue(maTo, out PartSheet cached) && cached._texture != null)
            {
                return cached;
            }

            string path = $"Rig/BoPhan/{maTo}";
            Texture2D texture = Resources.Load<Texture2D>(path);
            if (texture == null)
            {
                GULogger.Error(Tag, $"Không tìm thấy Resources/{path}");
                return null;
            }

            return Slice(maTo, rig, texture);
        }

        internal static PartSheet Village(string role, int gear)
        {
            string key = $"Village_{role}_{gear}";
            if (_cache.TryGetValue(key, out var cached) && cached._texture != null) return cached;
            RigDef rig = RigBuilder.GetRigDef(RigBuilder.RigHuman);
            int width = rig.oW * rig.cot;
            int height = rig.oH * rig.hang;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { name = key };
            texture.SetPixels32(new MapPixels(width, height).Costume(rig, role, gear, false));
            texture.Apply(false, true);
            return Slice(key, rig, texture);
        }

        private static PartSheet Slice(string maTo, RigDef rig, Texture2D texture)
        {
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;

            if (rig.oW <= 0 || rig.oH <= 0)
            {
                GULogger.Error(Tag, $"Kích thước ô không hợp lệ ({rig.oW}×{rig.oH}) trong khuôn '{rig.ma}'");
                return null;
            }

            int partCount = rig.boPhan != null ? rig.boPhan.Length : 0;
            var sprites = new Dictionary<string, Sprite>(partCount);
            int texW = texture.width;
            int texH = texture.height;

            if (rig.boPhan != null)
            {
                for (int i = 0; i < rig.boPhan.Length; i++)
                {
                    RigPartDef part = rig.boPhan[i];
                    if (part == null || string.IsNullOrEmpty(part.ten))
                    {
                        continue;
                    }

                    // Đổi trục y từ ảnh gốc trên-trái (PIL) sang Texture2D gốc dưới-trái của Unity.
                    int unityY = texH - part.oY - rig.oH;
                    if (part.oX < 0 || unityY < 0 || part.oX + rig.oW > texW || unityY + rig.oH > texH)
                    {
                        GULogger.Error(Tag, $"Ô bộ phận '{part.ten}' vượt kích thước ảnh {texW}×{texH} trong '{maTo}'");
                        continue;
                    }

                    var rect = new Rect(part.oX, unityY, rig.oW, rig.oH);
                    var pivot = new Vector2(part.khopX / rig.oW, (rig.oH - part.khopY) / rig.oH);
                    Sprite sprite = Sprite.Create(texture, rect, pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
                    sprite.name = $"{maTo}_{part.ten}";
                    sprites[part.ten] = sprite;
                }
            }

            var sheet = new PartSheet(maTo, texture, sprites);
            _cache[maTo] = sheet;
            return sheet;
        }

        /// <summary>Lấy Sprite của một bộ phận theo tên; trả null nếu không có.</summary>
        public Sprite GetSprite(string boPhan)
        {
            if (string.IsNullOrEmpty(boPhan))
            {
                return null;
            }

            return _sprites.TryGetValue(boPhan, out Sprite sprite) ? sprite : null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache()
        {
            _cache.Clear();
        }
    }
}
