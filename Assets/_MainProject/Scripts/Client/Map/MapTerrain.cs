using System.Collections.Generic;
using Game.Shared.Map;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.Client.Map
{
    internal sealed class MapTerrain
    {
        private readonly Dictionary<int, Tile> _tiles = new Dictionary<int, Tile>();
        private Tilemap _water;
        private float _elapsed;
        private bool _bright;

        internal void Build(Transform parent, MapLayout map, MapSprites sprites, Color[] palette)
        {
            var grid = new GameObject("Luoi").AddComponent<Grid>();
            grid.transform.SetParent(parent, false);
            var bounds = new BoundsInt(0, 0, 0, map.Width, map.Height, 1);
            var ground = new TileBase[map.Width * map.Height];
            var skyline = new TileBase[ground.Length];
            var water = new TileBase[ground.Length];
            var shadows = new TileBase[ground.Length];
            Tile shadow = MakeTile(-1, sprites.Make("Bong", 1, 1, new[] { MapPixels.Rgb(0x1B1B24, 89) }, true, 1));
            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    int i = (map.Height - 1 - y) * map.Width + x;
                    MapCellKind kind = map.GetKind(x, y);
                    int tier = map.GetTier(x, y);
                    bool village = map.MapId == "MAP_001";
                    int variant = village ? MapPixels.VillageVariant(x, y) : MapPixels.Variant(x, y);
                    int border = village ? MapPixels.Border(map, x, y) : 0;
                    int key = border * 4096 + ((tier * 16 + (int)kind) * 16) + variant;
                    if (!_tiles.TryGetValue(key, out Tile tile))
                    {
                        var canvas = new MapPixels(64, 64);
                        Color32[] pixels = village
                            ? canvas.VillageTile(kind, tier, variant, border, palette)
                            : canvas.Terrain(kind, tier, variant, palette);
                        tile = MakeTile(key, sprites.Make($"{kind}_{tier}_{variant}", 64, 64, pixels, true));
                    }

                    if (kind == MapCellKind.Nuoc) water[i] = tile;
                    else if (y < 2 && kind == MapCellKind.Nen) skyline[i] = tile;
                    else ground[i] = tile;
                    if (kind == MapCellKind.Vach && y + 1 < map.Height && map.GetKind(x, y + 1) != kind)
                        shadows[i - map.Width] = shadow;
                }
            }
            Layer(grid, "DiaHinh", -31000, bounds, ground);
            Layer(grid, "ChanTroi", -30999, bounds, skyline).color = new Color(1, 1, 1, 0.55f);
            _water = Layer(grid, "Nuoc", -30998, bounds, water);
            Layer(grid, "BongVach", -30997, bounds, shadows);
        }

        private Tile MakeTile(int key, Sprite sprite)
        {
            Tile tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprite;
            tile.colliderType = Tile.ColliderType.None;
            _tiles.Add(key, tile);
            return tile;
        }

        private static Tilemap Layer(Grid grid, string name, int order, BoundsInt bounds, TileBase[] cells)
        {
            var layer = new GameObject(name).AddComponent<Tilemap>();
            layer.transform.SetParent(grid.transform, false);
            layer.gameObject.AddComponent<TilemapRenderer>().sortingOrder = order;
            layer.SetTilesBlock(bounds, cells);
            return layer;
        }

        internal void Tick(float dt)
        {
            if (_water == null) return;
            _elapsed += dt;
            if (_elapsed < 0.5f) return;
            _elapsed %= 0.5f;
            _bright = !_bright;
            _water.color = _bright ? new Color(0.85f, 0.91f, 1f) : Color.white;
        }

        internal void Clear()
        {
            _water = null;
            _elapsed = 0f;
            _bright = false;
            foreach (Tile tile in _tiles.Values) Object.Destroy(tile);
            _tiles.Clear();
        }
    }
}
