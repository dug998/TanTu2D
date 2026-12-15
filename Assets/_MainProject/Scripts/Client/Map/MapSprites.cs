using System.Collections.Generic;
using Game.Client.Rig;
using Game.Shared.Map;
using UnityEngine;

namespace Game.Client.Map
{
    // Cache theo map. Chỉ hủy ảnh tự sinh, không hủy tài nguyên Resources.
    internal sealed class MapSprites
    {
        private readonly Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();
        private readonly HashSet<string> _temporary = new HashSet<string>();
        private readonly List<Object> _owned = new List<Object>();

        internal bool IsTemporary(string assetId) => _temporary.Contains(assetId);

        public Sprite Get(string assetId, int wCells, int hCells, MapObjectKind kind, Color[] palette)
        {
            if (_sprites.TryGetValue(assetId, out Sprite sprite)) return sprite;
            sprite = Resources.Load<Sprite>($"Art/Map/{assetId}");
            if (sprite != null) return _sprites[assetId] = sprite;
            _temporary.Add(assetId);
            int w = wCells * 64, h = hCells * 64;
            return Make(assetId, w, h, new MapPixels(w, h).Decoration(assetId, kind, palette));
        }

        internal Sprite VillagePortrait(string id)
        {
            if (_sprites.TryGetValue(id, out var saved)) return saved;
            var canvas = new MapPixels(96, 96);
            Color32[] pixels = id == "NPC_005" ? canvas.Well() :
                canvas.Costume(RigBuilder.GetRigDef(RigBuilder.RigHuman), id, 0, true);
            return Make(id, 96, 96, pixels);
        }

        internal Sprite Person(bool merchant)
        {
            string key = merchant ? "Shop" : "NPC";
            return _sprites.TryGetValue(key, out Sprite sprite) ? sprite :
                Make(key, 64, 96, new MapPixels(64, 96).Person(merchant));
        }

        internal Sprite Make(string id, int width, int height, Color32[] pixels, bool center = false, int ppu = 64)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = id, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height),
                new Vector2(0.5f, center ? 0.5f : 0f), ppu, 0, SpriteMeshType.FullRect);
            sprite.name = id;
            _owned.Add(sprite);
            _owned.Add(texture);
            return _sprites[id] = sprite;
        }

        internal void Clear()
        {
            foreach (Object obj in _owned) Object.Destroy(obj);
            _owned.Clear();
            _sprites.Clear();
            _temporary.Clear();
        }
    }
}
