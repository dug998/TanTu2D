using System;
using Game.Shared.Map;
using UnityEngine;

namespace Game.Client.Map
{
    // Nét vẽ riêng cho Vương Gia Thôn. Chỉ thay bề mặt, giữ nguyên ô vật lý.
    internal sealed partial class MapPixels
    {
        private static readonly Color32 Pine = Rgb(0x2E473B);
        private static readonly Color32 Moss = Rgb(0x6B8E4E);
        private static readonly Color32 Lime = Rgb(0x9BD45A);
        private static readonly Color32 Slate = Rgb(0x2F4858);
        private static readonly Color32 TileBlue = Rgb(0x5A6B7A);
        private static readonly Color32 Clay = Rgb(0xA0703C);

        private void Brick(int x, int y, int w, int h, Color32 face)
        {
            Box(x + 1, y, w - 2, h, Ink);
            Box(x, y + 1, w, h - 2, Ink);
            Box(x + 1, y + 2, w - 2, h - 3, face);
            Box(x + 2, y + h - 2, w - 5, 1, Rgb(0xC9C3B8));
            Box(x + 1, y + 3, 1, h - 6, Rgb(0xC9C3B8));
        }

        private void Grass(int x, int y)
        {
            Box(x, y, 7, 1, Pine);
            for (int i = 0; i < 3; i++)
            {
                int h = 3 + i * 3 % 5;
                Box(x + i * 2, y + 1, 2, h, Rgb(0x2E7D32));
                Box(x + i * 3 - 1, y + h, 2, 2, Lime);
            }
        }

        // 4 × 4 mảng 16 px được ghép trước vào một tile 64 px. Không tạo thêm ô va chạm.
        internal static int VillageVariant(int x, int y) =>
            Variant(x, y) | (Variant(y + 13, x + 31) << 2);

        private void MicroTiles(MapCellKind kind, int variant, int tier)
        {
            const int side = 16;
            var rng = new System.Random(1741 * variant + tier * 631 + 73);
            for (int y = 0; y < 64; y += side)
            {
                for (int x = 0; x < 64; x += side)
                {
                    int u = x + rng.Next(3, 9);
                    int v = y + rng.Next(3, 9);
                    int pick = rng.Next(16);
                    if (kind == MapCellKind.Nuoc)
                    {
                        if (pick < 7)
                        {
                            Box(u - 2, v + 2, 8, 1, Rgb(0x1F6FB2));
                            Box(u + 1, v + 3, 6, 1, Rgb(0xBFE3F2));
                            Box(u - 1, v, 3, 1, Rgb(0xBFE3F2));
                        }
                        if (pick == 15 && variant % 4 == 0)
                        {
                            Oval(x + 8, y + 7, 7, 4, Pine);
                            Oval(x + 8, y + 8, 6, 3, Moss);
                            Box(x + 4, y + 9, 5, 1, Lime);
                            Box(x + 9, y + 7, 6, 1, Rgb(0x3FA9F5));
                            if (variant == 4) Oval(x + 8, y + 11, 2, 3, Light);
                        }
                    }
                    else if (kind == MapCellKind.Duong)
                    {
                        if (pick > 11)
                        {
                            Oval(u + 1, v, 4, 2, Clay);
                            Oval(u + 1, v + 1, 3, 1, Rgb(0xE8B28F));
                            Box(u - 1, v + 2, 3, 1, Light);
                        }
                        if (pick == 0) Box(u, v, 6, 1, Rgb(0xF6D3B3));
                    }
                    else if (kind == MapCellKind.Nen || kind == MapCellKind.VatCan)
                    {
                        if (pick == 1 || pick == 2)
                        {
                            Grass(u, v);
                            if (pick == 1 && variant % 3 == 1)
                            {
                                Oval(u + 4, v + 6, 2, 2, Light);
                                Box(u + 4, v + 6, 1, 1, Rgb(0xF28C28));
                            }
                        }
                        if (pick == 0)
                        {
                            Box(u, v, 5, 1, Pine);
                            Box(u + 1, v + 1, 3, 1, Rgb(0xC9C3B8));
                        }
                    }
                    else if (kind == MapCellKind.Cau)
                    {
                        Box(u, v, 6, 1, Wood);
                        if (x == 0 || x == 48)
                        {
                            int peg = x == 0 ? 4 : 58;
                            Box(peg, y + 3, 3, 3, Ink);
                            Box(peg, y + 5, 2, 1, Gold);
                        }
                    }
                }
            }
        }

        internal Color32[] VillageTile(MapCellKind kind, int tier, int variant, int border, Color[] palette)
        {
            var random = new System.Random(107 + variant * 733 + tier * 31);
            if (kind == MapCellKind.Nen || kind == MapCellKind.VatCan)
            {
                Box(0, 0, 64, 64, Moss);
                for (int i = 0; i < 25; i++)
                {
                    int x = random.Next(64), y = random.Next(64);
                    Box(x, y, random.Next(2, 9), 1, i % 3 == 0 ? Rgb(0x2E7D32) : Lime);
                    if (i < 3) Grass(x, y);
                    if (i < 2 && variant == 2)
                    {
                        Oval(x, y + 4, 2, 2, Light);
                        Box(x, y + 4, 1, 1, Rgb(0xF28C28));
                    }
                }
            }
            else if (kind == MapCellKind.Duong)
            {
                Box(0, 0, 64, 64, Gold);
                for (int i = 0; i < 44; i++)
                {
                    int x = random.Next(64), y = random.Next(64);
                    Box(x, y, random.Next(2, 7), 1, Clay);
                    if (i < 7) Box(x, y + 1, 4, 2, Rgb(0xF6D3B3));
                }
            }
            else if (kind == MapCellKind.San)
            {
                Box(0, 0, 64, 64, Rgb(0x6E6A63));
                for (int y = 0; y < 64; y += 16)
                    for (int x = -(y % 32); x < 64; x += 32)
                    {
                        Box(x, y + 1, 31, 15, Rgb(0x9A948A));
                        Box(x + 1, y + 15, 29, 1, Rgb(0xC9C3B8));
                        Box(x + 1, y + 3, 1, 12, Rgb(0xC9C3B8));
                        Box(x + random.Next(3, 21), y + random.Next(4, 12), 4, 1, Rgb(0x6E6A63));
                    }
            }
            else if (kind == MapCellKind.Vach)
            {
                Box(0, 0, 64, 64, Ink);
                for (int y = 0; y < 64; y += 16)
                    for (int x = -(y % 32); x < 64; x += 32)
                        Brick(x, y, 32, 16, y > 20 ? Rgb(0x6E6A63) : Rgb(0x4A4741));
                if ((border & 4) != 0)
                    for (int x = 0; x < 64; x++)
                    {
                        int h = random.Next(4, 10) + (int)(Math.Sin(x * 0.27 + variant) * 4);
                        Box(x, 63 - h, 1, h, Pine);
                        Box(x, 66 - h, 1, h, Moss);
                        Box(x, 63, 1, 1, Lime);
                    }
            }
            else Terrain(kind, tier, variant, palette);
            MicroTiles(kind, variant, tier);

            if (kind != MapCellKind.Nuoc && kind != MapCellKind.Duong) return _pixels;
            bool water = kind == MapCellKind.Nuoc;
            for (int edge = 0; edge < 4; edge++)
            {
                if ((border & (1 << edge)) == 0) continue;
                for (int i = 0; i < 64; i++)
                {
                    int depth = 5 + (int)(3 * Math.Sin(i * 0.18 + variant)) + random.Next(3);
                    // Hai mép cùng tiếp giáp cỏ: bo góc trong ô, không lấn sang ô bên cạnh.
                    bool low = (border & (edge < 2 ? 8 : 1)) != 0;
                    bool high = (border & (edge < 2 ? 4 : 2)) != 0;
                    int corner = Math.Min(low ? i : 64, high ? 63 - i : 64);
                    if (corner < 16) depth += (16 - corner) * (16 - corner) / 20;
                    for (int d = 0; d <= depth + 1; d++)
                    {
                        int x = edge == 0 ? d : edge == 1 ? 63 - d : i;
                        int y = edge == 2 ? 63 - d : edge == 3 ? d : i;
                        Color32 c = d < depth / 2 ? Moss : d < depth ? (water ? Wood : Clay)
                            : water ? Rgb(0xBFE3F2) : Gold;
                        Box(x, y, 1, 1, c);
                    }
                }
            }
            return _pixels;
        }

        internal static int Border(MapLayout map, int x, int y)
        {
            MapCellKind kind = map.GetKind(x, y);
            if (kind == MapCellKind.Vach) return y == 0 || map.GetKind(x, y - 1) != kind ? 4 : 0;
            if (kind != MapCellKind.Duong && kind != MapCellKind.Nuoc) return 0;
            int result = 0;
            for (int i = 0; i < 4; i++)
            {
                int u = x + (i == 0 ? -1 : i == 1 ? 1 : 0);
                int v = y + (i == 2 ? -1 : i == 3 ? 1 : 0);
                if (u < 0 || v < 0 || u >= map.Width || v >= map.Height) continue;
                MapCellKind next = map.GetKind(u, v);
                if (next == MapCellKind.Nen || next == MapCellKind.VatCan) result |= 1 << i;
            }
            return result;
        }

        private void Eaves(int x, int y, int half, int height)
        {
            for (int i = -half; i <= half; i++)
            {
                double t = Math.Abs(i) / (double)half;
                int curl = (int)(height * 0.23 * Math.Pow(t, 6));
                int h = (int)(height * (1 - 0.85 * Math.Pow(t, 3)));
                Box(x + i, y + curl, 1, h, Ink);
                Box(x + i, y + curl + 2, 1, 3, Wood);
                Box(x + i, y + curl + 5, 1, 1, Gold);
                for (int j = 7; j < h - 1; j++)
                {
                    int rib = (i + half + (int)(j * 0.34 * i / half)) % 8;
                    Box(x + i, y + curl + j, 1, 1, rib == 0 ? Ink : rib == 1 ? Rgb(0x9AB8CC) :
                        rib < 4 || j % 8 == 0 ? TileBlue : Slate);
                }
            }
            Box(x - half / 3, y + height - 2, 2 * half / 3, 3, Gold);
            for (int s = -1; s <= 1; s += 2)
            {
                int end = x + s * (half - 4);
                Oval(end, y + height / 3, 4, 4, Wood);
                Oval(end - 1, y + height / 3 + 1, 2, 2, Gold);
            }
        }

        private void Lantern(int x, int y)
        {
            Box(x - 1, y - 15, 2, 29, Gold);
            Oval(x, y, 7, 10, Ink);
            Oval(x, y, 6, 9, Rgb(0xC8372D));
            Oval(x - 1, y, 4, 8, Rgb(0xF0533A));
            Oval(x - 2, y + 1, 2, 5, Rgb(0xFFE08A));
            Box(x - 4, y - 10, 9, 2, Gold);
            Box(x - 4, y + 9, 9, 2, Gold);
        }

        internal Color32[] Well()
        {
            Oval(48, 10, 47, 10, Rgb(0x1B1B24, 100));
            for (int x = 17; x <= 79; x += 62)
            {
                Box(x - 4, 12, 9, 59, Ink);
                Box(x - 3, 13, 6, 58, Wood);
                Box(x - 2, 14, 2, 58, Clay);
            }
            for (int i = 0; i < 5; i++)
                Brick(10 + 15 * i, 2 + (i - 2) * (i - 2), 16, 21, TileBlue);
            Oval(48, 25, 39, 13, Ink);
            Oval(48, 26, 38, 12, Rgb(0xC9C3B8));
            Oval(48, 26, 30, 8, Slate);
            Oval(48, 24, 26, 5, Rgb(0x488B8F));
            Box(32, 23, 11, 1, Rgb(0xBFE3F2));
            Box(8, 49, 78, 5, Wood);
            Box(8, 53, 78, 1, Gold);
            for (int i = 40; i <= 55; i += 3) Box(i, 47, 2, 9, Gold);
            Box(54, 24, 1, 28, Gold);
            Eaves(48, 61, 46, 32);
            return _pixels;
        }

        private void Leaves(int x, int y, int r, System.Random rng, bool amber)
        {
            Color32 dark = amber ? Wood : Pine;
            Color32 middle = amber ? Clay : Rgb(0x2E7D32);
            Color32 bright = amber ? Gold : Moss;
            Color32 sun = amber ? Light : Lime;
            Oval(x, y, r, r * 3 / 4, Ink);
            Oval(x, y + 1, r - 1, r * 3 / 4 - 1, dark);
            for (int i = 0; i < 16; i++)
            {
                int dx = rng.Next(-r, r);
                int dy = rng.Next(-r / 2, r / 2);
                int b = rng.Next(r / 4, r / 2);
                Oval(x + dx, y + dy, b, b * 3 / 4, dark);
                Oval(x + dx - 1, y + dy + 2, b - 1, b / 2, middle);
                if (dy < 0 && dx > 0) continue;
                Oval(x + dx - 2, y + dy + b / 2, b - 2, b / 3, bright);
                for (int j = 0; j < 6; j++)
                {
                    int u = x + dx + rng.Next(-b, b);
                    int v = y + dy + rng.Next(0, b);
                    Box(u, v, 3, 1, sun);
                    Box(u - 1, v - 1, 2, 1, bright);
                }
            }
        }

        internal Color32[] Grove(bool amber, int seed)
        {
            var rng = new System.Random(seed);
            int mid = _w / 2;
            int radius = _w / 5;
            Oval(mid + 5, 10, mid - 8, 10, Rgb(0x1B1B24, 92));
            for (int j = 2; j < _h * 2 / 3; j++)
            {
                int x = mid + (int)(Math.Sin(j * 0.056) * 5);
                int r = radius / 3 + Math.Max(0, 17 - j);
                Box(x - r, j, 2 * r, 1, Ink);
                Box(x - r + 2, j, r + 3, 1, Wood);
                Box(x - r + 3, j, 2, 1, Clay);
                if (j < _h / 4) continue;
                for (int s = -1; s <= 1; s += 2)
                {
                    int fork = mid + s * (j - _h / 4) / 2;
                    Box(fork - 4, j, 9, 1, Ink);
                    Box(fork - 3, j, 5, 1, Wood);
                }
            }
            for (int row = 0; row < 3; row++)
                for (int k = -1; k <= 1; k++)
                    Leaves(mid + k * radius + rng.Next(-4, 5),
                        _h / 2 + row * radius / 2 + rng.Next(-8, 8), radius, rng, amber);
            Leaves(mid, _h / 2 + radius + radius / 2, radius, rng, amber);
            if (_w > 160)
            {
                Box(mid - 10, 39, 22, 4, Rgb(0xC8372D));
                Lantern(mid - 33, 89);
                Lantern(mid + 27, 93);
            }
            return _pixels;
        }

        internal Color32[] Cottage(bool workshop, bool gate)
        {
            int x = _w / 2;
            Oval(x, 13, x - 3, 13, Rgb(0x1B1B24, 100));
            if (!gate)
            {
                Box(19, 13, _w - 38, 94, Ink);
                Box(22, 16, _w - 44, 88, Rgb(0xE8B28F));
                for (int i = 20; i < _w - 30; i += 19) Brick(i, 10, 19, 14, TileBlue);
                for (int s = -1; s <= 1; s += 2)
                {
                    int left = x + s * (x / 2) - 15;
                    Box(left - 3, 40, 36, 39, Wood);
                    Box(left, 43, 30, 33, Rgb(0xFFE08A));
                    for (int j = 0; j < 30; j += 7) Box(left + j, 42, 2, 35, Wood);
                    for (int j = 0; j < 33; j += 9) Box(left, 42 + j, 31, 2, Wood);
                }
                Box(x - 21, 16, 42, 68, Ink);
                for (int i = -18; i < 19; i += 6) Box(x + i, 18, 5, 63, Wood);
                Box(x - 2, 18, 4, 63, Ink);
                Oval(x - 6, 47, 2, 2, Gold);
                Oval(x + 6, 47, 2, 2, Gold);
                for (int i = 0; i < 3; i++) Brick(x - 32 + i * 3, i * 6, 64 - i * 6, 7, TileBlue);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                int post = x + s * (x - 23);
                Box(post - 6, 13, 13, 95, Ink);
                Box(post - 4, 14, 9, 91, Rgb(0x7A2E2E));
                Box(post - 3, 14, 2, 91, Clay);
                Brick(post - 9, 7, 18, 12, TileBlue);
                Lantern(post - s * 13, 78);
            }
            Box(14, 90, _w - 28, 14, Wood);
            Eaves(x, 98, x - 3, 77);
            if (!gate)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    int u = x + s * (x - 39);
                    for (int j = 0; j < 5; j++)
                    {
                        int p = u - 22 + 11 * j;
                        Box(p, 4, 8, 24, Ink);
                        Box(p + 1, 5, 6, 22, Wood);
                        Box(p + 1, 6, 2, 21, Clay);
                        Box(p + 1, 27, 6, 1, Gold);
                        Grass(p, 2);
                    }
                    Box(u - 24, 17, 56, 5, Wood);
                    Box(u - 24, 21, 56, 1, Gold);
                }
            }
            if (workshop)
                for (int i = 0; i < 3; i++)
                {
                    Box(14, 7 + i * 9, 52 - i * 8, 8, Wood);
                    Oval(65 - i * 8, 10 + i * 9, 5, 4, Gold);
                }
            return _pixels;
        }
    }
}
