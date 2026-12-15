using System;
using UnityEngine;
using Game.Shared.Map;

namespace Game.Client.Map
{
    // Bộ vẽ ảnh thay thế. Tọa độ pixel tính từ góc dưới trái như Texture2D.
    internal sealed partial class MapPixels
    {
        private readonly int _w;
        private readonly int _h;
        private readonly Color32[] _pixels;
        private static readonly Color32 Ink = Rgb(0x1B1B24);
        private static readonly Color32 Light = Rgb(0xFFF2B3);
        private static readonly Color32 Wood = Rgb(0x6B4423);
        private static readonly Color32 Gold = Rgb(0xD9B26F);

        internal static Color32 Rgb(int value, byte alpha = 255) =>
            new Color32((byte)(value >> 16), (byte)(value >> 8), (byte)value, alpha);

        internal MapPixels(int width, int height)
        {
            _w = width;
            _h = height;
            _pixels = new Color32[width * height];
        }

        private void Box(int x, int y, int width, int height, Color32 c)
        {
            for (int j = Math.Max(0, y); j < Math.Min(_h, y + height); j++)
                for (int i = Math.Max(0, x); i < Math.Min(_w, x + width); i++)
                    _pixels[j * _w + i] = c;
        }

        private void Oval(int x, int y, int rx, int ry, Color32 c)
        {
            for (int j = -ry; j <= ry; j++)
            {
                int span = (int)(rx * Math.Sqrt(1 - (double)j * j / (ry * ry)));
                Box(x - span, y + j, span * 2 + 1, 1, c);
            }
        }

        internal static int Variant(int x, int y)
        {
            uint seed = unchecked((uint)(x * 73856093 ^ y * 19349663));
            return (int)((seed ^ (seed >> 7) ^ (seed >> 13)) & 3);
        }

        private static Color32 Brighter(Color32 c)
        {
            int sum = c.r + c.g + c.b;
            if (sum < 441) return Rgb(0x9A948A);
            if (sum < 580) return Rgb(0xC9C3B8);
            if (sum < 690) return Rgb(0xE6E6E6);
            if (sum < 694) return Rgb(0xF2EBD9);
            return Rgb(0xFFFFFF);
        }

        internal Color32[] Terrain(MapCellKind kind, int tier, int variant, Color[] palette)
        {
            Color32 floor = palette[0], fleck = palette[1];
            int baseLight = floor.r + floor.g + floor.b;
            if (baseLight > fleck.r + fleck.g + fleck.b)
            {
                fleck = floor;
                floor = palette[1];
            }
            if (tier >= 1) floor = fleck;
            for (int level = 1; level < tier; level++)
                floor = Brighter(floor);
            if (tier > 0) fleck = tier == 1 ? palette[2] : Rgb(0x9A948A);

            switch (kind)
            {
                case MapCellKind.Duong:
                case MapCellKind.San:
                case MapCellKind.LoiNoi:
                    floor = palette[2];
                    for (int level = 0; level < tier; level++)
                        floor = Brighter(floor);
                    fleck = tier >= 2 ? Rgb(0x6E6A63) : Rgb(0xC9C3B8);
                    break;
                case MapCellKind.Cau:
                    floor = Rgb(0x8B5E34);
                    fleck = Gold;
                    break;
                case MapCellKind.Vach:
                    floor = Rgb(0x4A4741);
                    fleck = Rgb(0x6E6A63);
                    break;
                case MapCellKind.Nuoc:
                    floor = Rgb(0x3FA9F5);
                    fleck = Rgb(0xBFE3F2);
                    break;
                case MapCellKind.Vuc:
                    floor = Ink;
                    fleck = Rgb(0x3A3A4A);
                    break;
            }

            // Một số tầng trùng màu sỏi sau khi nâng độ sáng.
            if (floor.r == fleck.r && floor.g == fleck.g && floor.b == fleck.b)
                fleck = Rgb(0x4A4741);
            Box(0, 0, 64, 64, floor);
            if (kind == MapCellKind.Vach)
            {
                for (int x = 0; x < 64; x += 8)
                {
                    int length = 9 + (x * 7 + 13 * variant) % 42;
                    Box(x, 63 - length, 7, length, fleck);
                    Box(x + 7, 47 - length, 1, length, Ink);
                }
                Box(0, 63, 64, 1, Rgb(0xC9C3B8));
            }
            if (kind == MapCellKind.Cau || kind == MapCellKind.LoiNoi || kind == MapCellKind.San)
            {
                int step = kind == MapCellKind.San ? 16 : 8;
                for (int y = 0; y < 64; y += step)
                {
                    Box(0, y, 64, 1, kind == MapCellKind.Cau ? Wood : Rgb(0x4A4741));
                    Box(0, y + 1, 64, 1, fleck);
                    if (kind == MapCellKind.San)
                        for (int x = y % 32; x < 64; x += 32) Box(x, y, 1, 16, Rgb(0x4A4741));
                }
            }
            for (int i = 0; i < 19; i++)
            {
                int x = 3 + (variant * 37 + i * i * 7 + i * 13) % 55;
                int y = 3 + (variant * 17 + i * 23 + i * i * 3) % 56;
                if (kind == MapCellKind.Nuoc && i > 5) break;
                Box(x, y, kind == MapCellKind.Nuoc ? 6 + i : i % 4 + 1, 1, fleck);
                if (kind == MapCellKind.Nen && i % 5 == 0)
                {
                    Box(x - 1, y + 1, 1, 2, fleck);
                    Box(x + 1, y + 1, 1, 4, fleck);
                    Box(x + 3, y + 1, 1, 2, fleck);
                }
            }
            return _pixels;
        }

        private void Crown(int x, int y, int r, bool autumn)
        {
            Oval(x, y, r, r * 2 / 3, Ink);
            Oval(x, y, r - 1, r * 2 / 3 - 1, autumn ? Wood : Rgb(0x2E473B));
            Oval(x - 1, y + r / 6, r - 3, r * 2 / 5, autumn ? Rgb(0xA0703C) : Rgb(0x6B8E4E));
            for (int i = 0; i < r; i++)
            {
                int dx = (i * 17 % r) - r * 2 / 3;
                Box(x + dx, y + r / 4 + i * 11 % (r / 3) - Math.Abs(dx) / 3, 3, 2,
                    autumn ? Gold : Rgb(0x9BD45A));
            }
        }

        private void Tree(bool autumn)
        {
            int x = _w / 2;
            int r = Math.Min(_w / 4, _h / 4);
            for (int j = 0; j < _h * 2 / 3; j++)
            {
                int center = x + (int)(Math.Sin(j * 0.06) * r / 7);
                int b = r / 5 + Math.Max(0, r / 3 - j);
                Box(center - b, j, 2 * b, 1, Ink);
                Box(center - b + 1, j, b + 1, 1, Wood);
                Box(center - b + 2, j, 2, 1, Gold);
            }
            Crown(x + r - 1, _h / 2, r, autumn);
            Crown(x, _h * 3 / 5, r, autumn);
            Crown(x - r, _h * 2 / 3, r, autumn);
            Crown(x + r / 2, _h - r, r, autumn);
        }

        private void Hall(bool gate)
        {
            int eaves = _h / 2;
            Box(3, 0, _w - 6, 10, Ink);
            Box(4, 6, _w - 8, 4, Rgb(0xC9C3B8));
            if (!gate)
            {
                Box(_w / 6, 10, _w * 2 / 3, eaves, Wood);
                Box(_w / 3, 10, _w / 3, eaves, Ink);
                for (int x = _w / 5; x < _w * 4 / 5; x += 7)
                    if (x < _w / 3 || x > _w * 2 / 3)
                        Box(x, eaves / 2, 5, eaves / 3, Gold);
            }
            for (int i = 0; i < 2; i++)
            {
                int x = i == 0 ? _w / 6 : _w * 5 / 6;
                Box(x - 7, 10, 14, eaves, Ink);
                Box(x - 6, 10, 12, eaves, Rgb(0x7A2E2E));
                Box(x - 5, 10, 2, eaves, Rgb(0xC8372D));
                Box(x - 7, 12, 14, 3, Gold);
                int lamp = i == 0 ? x - 15 : x + 15;
                Box(lamp, eaves - 23, 1, 30, Gold);
                Oval(lamp, eaves - 11, 6, 8, Rgb(0xC8372D));
                Box(lamp - 3, eaves - 15, 3, 10, Rgb(0xFF9A2E));
            }
            for (int x = 1; x < _w - 1; x++)
            {
                double d = Math.Abs(2.0 * x / _w - 1);
                int y = eaves + (int)(Math.Pow(d, 8) * eaves / 4);
                int h = 8 + (int)((eaves - 12) * Math.Pow(1 - d, 2));
                Box(x, y, 1, h, Ink);
                Box(x, y + 4, 1, h - 5, x % 7 == 0 ? Rgb(0x5A6B7A) : Rgb(0x2F4858));
                Box(x, y + 2, 1, 1, Gold);
                Box(x, y + h - 2, 1, 1, Rgb(0x9AB8CC));
            }
        }

        internal Color32[] Decoration(string id, MapObjectKind kind, Color[] palette)
        {
            int x = _w / 2;
            if (id == "OBJ_001_CO_THU" || id.StartsWith("DEC_TS_DQ_CAO_"))
                return Grove(id.EndsWith("_1"), id[id.Length - 1]);
            if (id == "OBJ_001_NHA_DAN" || id == "OBJ_001_XUONG_MOC" || id == "OBJ_001_CONG_LANG")
                return Cottage(id == "OBJ_001_XUONG_MOC", id == "OBJ_001_CONG_LANG");
            if (kind == MapObjectKind.NenXa)
            {
                for (int i = 0; i < _w; i++)
                {
                    double t = (double)i / _w;
                    int top = (int)(_h * (0.51 + 0.19 * Math.Sin(t * 21) + 0.1 * Math.Sin(t * 45) + 0.03 * Math.Sin(t * 120)));
                    Box(i, 0, 1, top, Rgb(0x5A6B7A));
                    Box(i, top, 1, 3, palette[palette.Length - 1]);
                    Box(i, 0, 1, (int)(_h * (0.24 + 0.12 * Math.Cos(t * 25))), Rgb(0x2F4858));
                }
            }
            else if (kind == MapObjectKind.TienCanh || kind == MapObjectKind.Thap)
            {
                int r = kind == MapObjectKind.Thap ? 11 : 32;
                for (int i = -2; i <= 2; i++)
                    Crown(x + i * (r - 1), r + (2 - Math.Abs(i)) * r / 2, r, id.EndsWith("_2"));
                if (id.EndsWith("_3"))
                    for (int i = 0; i < 7; i++) Oval(x - 20 + i * 7, 22 + i * 17 % 13, 2, 2, Light);
            }
            else if (kind == MapObjectKind.Cao || id.Contains("CO_THU") || id.Contains("CAY"))
                Tree(id.EndsWith("_1"));
            else if (id.Contains("QUANGTRUONG") || id.Contains("DAODIA") || id.Contains("THACH_GIAI") || id.Contains("DAI_"))
            {
                for (int j = 0; j < 4; j++)
                {
                    int inset = 1 + j * _w / 24;
                    Box(inset, j * 8, _w - inset * 2, 8, Rgb(0x4A4741));
                    Box(inset, j * 8 + 4, _w - inset * 2, 4, Rgb(0xC9C3B8));
                }
                Oval(x, _h / 2, x * 3 / 4, _h / 3, Rgb(0x5A6B7A));
                Oval(x, _h / 2, x * 3 / 4 - 3, _h / 3 - 3, Gold);
                Oval(x, _h / 2, x * 3 / 4 - 6, _h / 3 - 6, Rgb(0x2F4858));
                for (int j = -_h / 5; j <= _h / 5; j++)
                {
                    int span = (int)((1f - Math.Abs(j) * 5f / _h) * x / 2);
                    Box(x - span, _h / 2 + j, span * 2 + 1, 1, Gold);
                }
            }
            else if (id.Contains("LO_DAN"))
            {
                Oval(x, _h / 3, x - 1, _h / 3, Ink);
                Oval(x, _h / 3, x - 5, _h / 3 - 4, Rgb(0x2F4858));
                Oval(x, _h / 3, x / 2, _h / 5, Rgb(0xC8372D));
                Oval(x, _h / 4, x / 3, _h / 8, Rgb(0xFF9A2E));
                Box(_w / 6, _h * 3 / 5, _w * 2 / 3, 7, Gold);
                Oval(x, _h * 2 / 3, x / 2, _h / 6, Wood);
                Oval(x, _h * 5 / 6, 8, 8, Gold);
            }
            else if (id.StartsWith("BLD_") || id.Contains("MIEU") || id.Contains("NHA") || id.Contains("DIEN") || id.Contains("CONG") ||
                     id.Contains("LAU") || id.Contains("XUONG") || id.Contains("CAC") || id.Contains("DINH"))
                Hall(id.Contains("CONG_") || id.EndsWith("MON"));
            else if (id.Contains("GIA_THUOC"))
            {
                Box(0, 0, _w, _h, Wood);
                for (int j = 5; j < _h; j += 30)
                {
                    Box(4, j, _w - 8, 26, Ink);
                    for (int i = 7; i < _w - 20; i += 22)
                    {
                        Box(i, j + 1, 20, 23, Rgb(0x8B5E34));
                        Box(i + 4, j + 13, 12, 6, Light);
                        Box(i + 8, j + 6, 4, 3, Gold);
                    }
                }
            }
            else if (id.Contains("CAU"))
            {
                for (int i = 0; i < _w; i += 12)
                {
                    int y = (int)(Math.Sin(i * Math.PI / _w) * _h / 4);
                    Box(i, y, 12, _h / 2, Wood);
                    Box(i, y + 3, 11, _h / 2 - 4, Rgb(0x8B5E34));
                    Box(i, y + _h / 2, 12, 2, Gold);
                }
            }
            else
            {
                for (int j = 0; j < _h; j++)
                {
                    int b = Math.Max(2, x - j * x / _h * 2 / 3 - j / 12 % 5);
                    Box(x - b, j, 2 * b, 1, Ink);
                    if (j == 0 || j == _h - 1) continue;
                    Box(x - b + 1, j, b, 1, Rgb(0x9A948A));
                    Box(x, j, b - 1, 1, Rgb(0x4A4741));
                    Box(x - b + 1, j, 1, 1, Rgb(0xC9C3B8));
                }
            }
            return _pixels;
        }

        internal Color32[] Person(bool merchant)
        {
            Color32 robe = merchant ? Rgb(0xC8372D) : Rgb(0x5A6B7A);
            Box(17, 0, 12, 10, Ink);
            Box(35, 0, 12, 10, Ink);
            for (int y = 6; y < 57; y++)
            {
                int b = 21 - y / 6;
                Box(32 - b, y, 2 * b, 1, Ink);
                Box(33 - b, y, b + 5, 1, robe);
                Box(34 - b, y, 2, 1, Gold);
            }
            Box(14, 28, 36, 5, Wood);
            Box(27, 28, 8, 5, Gold);
            for (int i = 0; i < 17; i++)
            {
                Box(19 + i, 53 - i, 4, 1, Light);
                Box(42 - i, 53 - i, 4, 1, Gold);
            }
            Oval(27, 87, 10, 8, Ink);
            Box(17, 82, 22, 3, Gold);
            Oval(32, 67, 21, 18, Ink);
            Oval(36, 63, 15, 12, Rgb(0xF6D3B3));
            Oval(29, 75, 17, 8, Rgb(0x3A3A4A));
            Box(19, 59, 5, 14, Ink);
            Box(33, 61, 3, 5, Ink);
            Box(45, 61, 3, 5, Ink);
            Box(37, 55, 5, 1, Wood);
            return _pixels;
        }

        internal Color32[] Particle()
        {
            for (int r = 15; r > 0; r--)
                Oval(16, 16, r, r, Rgb(0xFFFFFF, (byte)((16 - r) * 17)));
            return _pixels;
        }

        internal Color32[] Mist()
        {
            float center = _w * 0.5f;
            for (int y = 0; y < _h; y++)
                for (int x = 0; x < _w; x++)
                {
                    double dx = x - center, dy = y - center;
                    double distance = Math.Sqrt(dx * dx + dy * dy) / 8;
                    double t = Math.Max(0, Math.Min(1, (distance - 5) / 2));
                    _pixels[y * _w + x] = Rgb(0x1B1B24, (byte)(235 * t * t * (3 - 2 * t)));
                }
            return _pixels;
        }

        internal Color32[] Sky(Color last)
        {
            for (int y = 0; y < _h; y++)
                Box(0, y, 1, 1, Color.Lerp(Rgb(0xBFE3F2), last, (float)y / (_h - 1)));
            return _pixels;
        }
    }
}
