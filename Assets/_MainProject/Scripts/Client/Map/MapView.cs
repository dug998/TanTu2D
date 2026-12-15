using System.Collections.Generic;
using Game.Client.Data;
using Game.Client.World;
using Game.Shared.Map;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Map
{
    public sealed class MapView : MonoBehaviour
    {
        private readonly List<NpcView> _npcs = new List<NpcView>();
        private readonly List<SpriteRenderer> _pool = new List<SpriteRenderer>();
        private readonly List<(SpriteRenderer image, Vector2 foot, Vector2 size)> _trees =
            new List<(SpriteRenderer, Vector2, Vector2)>();
        private readonly List<(Transform part, Vector2 anchor, float factor)> _depth =
            new List<(Transform, Vector2, float)>();
        private readonly List<(ClientGate gate, SpriteRenderer beam, TextMesh text, string open, string locked)> _gates =
            new List<(ClientGate, SpriteRenderer, TextMesh, string, string)>();
        private readonly MapSprites _sprites = new MapSprites();
        private readonly MapTerrain _terrain = new MapTerrain();
        private readonly MapWeather _weather = new MapWeather();
        private int _used;
        private int _level = -1;
        private Transform _root;
        private Vector2 _size;

        public CollisionGrid Grid { get; private set; }
        public IReadOnlyList<NpcView> Npcs => _npcs;

        public void Load(string mapId)
        {
            Clear();
            _root = new GameObject(mapId).transform;
            _root.SetParent(transform, false);
            _size = ClientData.MapSize(mapId);
            TextAsset file = Resources.Load<TextAsset>($"Maps/{mapId}");
            if (file == null)
            {
                GULogger.Warning(nameof(MapView), $"Thiếu Maps/{mapId}, dùng nền tạm");
                SpriteRenderer flat = Place(PlaceholderSprites.Tile, Vector2.zero, short.MinValue);
                flat.drawMode = SpriteDrawMode.Tiled;
                flat.size = _size;
                flat.color = new Color(0.42f, 0.56f, 0.31f);
            }
            else
            {
                MapLayout map = MapLayout.Parse(file.text);
                Grid = map.ToCollisionGrid();
                ClientMapTheme theme = ClientData.MapTheme(mapId);
                _terrain.Build(_root, map, _sprites, theme.Palette);
                _weather.Build(_root, _sprites, theme, mapId == "MAP_103");
                foreach (MapObjectPlacement obj in map.Objects) Decorate(obj, theme.Palette);
            }

            foreach (ClientNpcRow row in ClientData.NpcsOf(mapId))
            {
                var npc = new GameObject(row.Id).AddComponent<NpcView>();
                npc.transform.SetParent(_root, false);
                npc.Init(row, _sprites);
                _npcs.Add(npc);
            }
            foreach (ClientGate gate in ClientData.GatesOf(mapId)) AddGate(gate);
        }

        private SpriteRenderer Place(Sprite sprite, Vector2 position, int order)
        {
            if (_used == _pool.Count)
            {
                var part = new GameObject().AddComponent<SpriteRenderer>();
                part.transform.SetParent(transform, false);
                _pool.Add(part);
            }

            SpriteRenderer image = _pool[_used++];
            image.name = sprite.name;
            image.transform.localPosition = position;
            image.transform.localScale = Vector3.one;
            image.drawMode = SpriteDrawMode.Simple;
            image.color = Color.white;
            image.sprite = sprite;
            image.sortingOrder = order;
            image.gameObject.SetActive(true);
            return image;
        }

        private void Decorate(MapObjectPlacement obj, Color[] palette)
        {
            Vector2 pos = new Vector2(obj.X + 0.5f, _size.y - obj.Y - 0.5f);
            Sprite sprite = _sprites.Get(obj.AssetId, obj.WidthCells, obj.HeightCells, obj.Kind, palette);
            SpriteRenderer image = Place(sprite, pos, EntityAvatar.SortOrder(pos.y));
            switch (obj.Kind)
            {
                case MapObjectKind.Thap:
                    image.sortingOrder = -30000;
                    break;
                case MapObjectKind.Cao:
                    _trees.Add((image, pos, image.sprite.bounds.size));
                    break;
                case MapObjectKind.NenXa:
                    image.sortingOrder = -31500;
                    _depth.Add((image.transform, pos, 0.2f));
                    break;
                case MapObjectKind.TienCanh:
                    image.sortingOrder = 30000;
                    image.color = new Color(1, 1, 1, 0.6f);
                    _depth.Add((image.transform, pos, 1.15f));
                    break;
                default:
                    if (_sprites.IsTemporary(obj.AssetId) && !obj.AssetId.StartsWith("OBJ_001_"))
                        Label(_root, obj.AssetId, pos + Vector2.up * (obj.HeightCells / 2f), 0.033f, Color.white)
                            .GetComponent<MeshRenderer>().sortingOrder = image.sortingOrder + 1;
                    break;
            }
        }

        internal static TextMesh Label(Transform parent, string text, Vector2 position, float size, Color color)
        {
            var label = new GameObject("Chu").AddComponent<TextMesh>();
            label.transform.SetParent(parent, false);
            label.transform.localPosition = position;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 48;
            label.characterSize = size;
            label.color = color;
            label.text = text;
            label.GetComponent<MeshRenderer>().sortingOrder = 32500;
            return label;
        }

        private void AddGate(ClientGate gate)
        {
            SpriteRenderer beam = Place(PlaceholderSprites.WhitePixelCenter, gate.Position, 100);
            beam.transform.localScale = new Vector3(0.55f, 1.8f, 1);
            string arrow = gate.Direction switch { "DONG" => "→", "TAY" => "←", "BAC" => "↑", _ => "↓" };
            string name = arrow + " " + ClientData.MapName(gate.Destination);
            Vector2 at = new Vector2(Mathf.Clamp(gate.Position.x, 2.5f, _size.x - 2.5f),
                gate.Position.y > _size.y - 2 ? gate.Position.y - 1 : gate.Position.y + 1);
            TextMesh label = Label(_root, name, at, 0.05f, Color.white);
            _gates.Add((gate, beam, label, name, $"{name} · Cấp {gate.Level}"));
        }

        public NpcView FindNearest(Vector2 pos, float range)
        {
            NpcView nearest = null;
            float best = range * range;
            foreach (NpcView npc in _npcs)
            {
                if (!npc.gameObject.activeSelf) continue;
                float d = (npc.Position - pos).sqrMagnitude;
                if (d > best) continue;
                best = d;
                nearest = npc;
            }
            return nearest;
        }

        public void SetQuestMark(string npcId, byte mark)
        {
            foreach (NpcView npc in _npcs)
                if (npc.Row.Id == npcId) npc.SetMark(mark);
        }

        public void SetNpcVisible(string npcId, bool visible)
        {
            foreach (NpcView npc in _npcs)
                if (npc.Row.Id == npcId) npc.gameObject.SetActive(visible);
        }

        internal void Tick(Camera camera, Vector2 player, int level, float dt)
        {
            Vector2 center = camera.transform.position;
            _terrain.Tick(dt);
            _weather.Tick(camera, player);
            float halfH = Mathf.Min(camera.orthographicSize, _size.y / 2);
            float halfW = Mathf.Min(camera.orthographicSize * camera.aspect, _size.x / 2);
            foreach (var layer in _depth)
            {
                // Hệ số là quãng đường ảnh trượt trên màn hình so với địa hình.
                Vector2 origin = new Vector2(Mathf.Clamp(layer.anchor.x, halfW, _size.x - halfW),
                    Mathf.Clamp(layer.anchor.y, halfH, _size.y - halfH));
                layer.part.localPosition = layer.anchor + (center - origin) * (1 - layer.factor);
            }
            foreach (var tree in _trees)
            {
                Vector2 delta = player - tree.foot;
                bool behind = delta.y > 0 && delta.y < tree.size.y && Mathf.Abs(delta.x) < tree.size.x / 2;
                float target = behind ? 0.5f : 1f;
                Color tint = tree.image.color;
                if (tint.a == target) continue;
                tint.a = Mathf.MoveTowards(tint.a, target, dt * (0.5f / 0.15f));
                tree.image.color = tint;
            }
            if (_level == level) return;
            _level = level;
            foreach (var entry in _gates)
            {
                bool locked = level < entry.gate.Level;
                entry.text.text = locked ? entry.locked : entry.open;
                Color color = locked ? MapPixels.Rgb(0x9A948A) : MapPixels.Rgb(0xFFF2B3);
                entry.text.color = color;
                color.a = 0.45f;
                entry.beam.color = color;
            }
        }

        public void Clear()
        {
            if (_root != null)
            {
                _root.gameObject.SetActive(false);
                Destroy(_root.gameObject);
                _root = null;
            }
            for (int i = 0; i < _used; i++)
            {
                _pool[i].gameObject.SetActive(false);
                _pool[i].sprite = null;
            }
            _used = 0;
            _level = -1;
            Grid = null;
            _depth.Clear();
            _gates.Clear();
            _trees.Clear();
            _npcs.Clear();
            _terrain.Clear();
            _weather.Clear();
            _sprites.Clear();
        }

        private void OnDestroy()
        {
            _terrain.Clear();
            _weather.Clear();
            _sprites.Clear();
        }
    }
}
