using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Game.Shared.Model;

namespace Game.Shared.Map
{
    /// <summary>
    /// Bố cục ô dùng chung giữa server (va chạm) và client (vẽ nền, vách, vật thể).
    /// Tọa độ trong lớp này theo CSV: gốc (0, 0) ở góc trên-trái, y tăng xuống.
    /// </summary>
    public sealed class MapLayout
    {
        private const int MaxTier = 3;

        private readonly byte[] _tiers;
        private readonly MapCellKind[] _cells;
        private readonly IReadOnlyList<MapObjectPlacement> _objects;

        private MapLayout(
            string mapId,
            int width,
            int height,
            string tileset,
            byte[] tiers,
            MapCellKind[] cells,
            MapObjectPlacement[] objects)
        {
            MapId = mapId;
            Width = width;
            Height = height;
            Tileset = tileset;
            _tiers = tiers;
            _cells = cells;
            _objects = Array.AsReadOnly(objects);
        }

        public string MapId { get; }

        public int Width { get; }

        public int Height { get; }

        public string Tileset { get; }

        public IReadOnlyList<MapObjectPlacement> Objects => _objects;

        /// <summary>Đọc bố cục map từ chuỗi UTF-8 định dạng chuẩn; ném <see cref="FormatException"/> kèm số dòng khi sai.</summary>
        public static MapLayout Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new FormatException("Nội dung bố cục map rỗng (dòng 1).");
            }

            string[] rawLines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            int index = 0;

            if (!TryReadDirectiveLine(rawLines, ref index, out string headerLine, out int headerLineNumber))
            {
                throw new FormatException("Thiếu dòng tiêu đề MAP (dòng 1).");
            }

            string[] headerParts = headerLine.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (headerParts.Length != 5 || !string.Equals(headerParts[0], "MAP", StringComparison.Ordinal))
            {
                throw new FormatException($"Dòng tiêu đề phải có dạng 'MAP <map_id> <rong> <cao> <tileset>' (dòng {headerLineNumber}).");
            }

            string mapId = headerParts[1];
            if (!TryParsePositiveInt(headerParts[2], out int width) || !TryParsePositiveInt(headerParts[3], out int height))
            {
                throw new FormatException($"Kích thước map không hợp lệ (dòng {headerLineNumber}).");
            }

            string tileset = headerParts[4];

            if (!TryReadDirectiveLine(rawLines, ref index, out string tierHeader, out int tierHeaderLine)
                || !string.Equals(tierHeader, "TANG", StringComparison.Ordinal))
            {
                int reportLine = tierHeaderLine > 0 ? tierHeaderLine : rawLines.Length;
                throw new FormatException($"Thiếu mục 'TANG' (dòng {reportLine}).");
            }

            byte[] tiers = new byte[width * height];
            for (int y = 0; y < height; y++)
            {
                if (!TryReadGridRow(rawLines, ref index, out string row, out int rowLine))
                {
                    throw new FormatException($"Thiếu dòng tầng cao thứ {y + 1}/{height} (dòng {rawLines.Length}).");
                }

                if (row.Length != width)
                {
                    throw new FormatException($"Dòng tầng cao thứ {y + 1} có độ dài {row.Length}, cần {width} (dòng {rowLine}).");
                }

                int rowOffset = y * width;
                for (int x = 0; x < width; x++)
                {
                    char c = row[x];
                    int tier = c - '0';
                    if (tier < 0 || tier > MaxTier)
                    {
                        throw new FormatException($"Giá trị tầng '{c}' không thuộc 0–{MaxTier} ở cột {x} (dòng {rowLine}).");
                    }

                    tiers[rowOffset + x] = (byte)tier;
                }
            }

            if (!TryReadDirectiveLine(rawLines, ref index, out string cellHeader, out int cellHeaderLine)
                || !string.Equals(cellHeader, "O", StringComparison.Ordinal))
            {
                int reportLine = cellHeaderLine > 0 ? cellHeaderLine : rawLines.Length;
                throw new FormatException($"Thiếu mục 'O' (dòng {reportLine}).");
            }

            MapCellKind[] cells = new MapCellKind[width * height];
            for (int y = 0; y < height; y++)
            {
                if (!TryReadGridRow(rawLines, ref index, out string row, out int rowLine))
                {
                    throw new FormatException($"Thiếu dòng loại ô thứ {y + 1}/{height} (dòng {rawLines.Length}).");
                }

                if (row.Length != width)
                {
                    throw new FormatException($"Dòng loại ô thứ {y + 1} có độ dài {row.Length}, cần {width} (dòng {rowLine}).");
                }

                int rowOffset = y * width;
                for (int x = 0; x < width; x++)
                {
                    char c = row[x];
                    if (!MapCellKinds.TryParse(c, out MapCellKind kind))
                    {
                        throw new FormatException($"Ký tự loại ô '{c}' không hợp lệ ở cột {x} (dòng {rowLine}).");
                    }

                    cells[rowOffset + x] = kind;
                }
            }

            var objects = new List<MapObjectPlacement>();
            while (TryReadDirectiveLine(rawLines, ref index, out string objLine, out int objLineNumber))
            {
                string[] parts = objLine.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 7 || !string.Equals(parts[0], "OBJ", StringComparison.Ordinal))
                {
                    throw new FormatException($"Dòng vật thể phải có dạng 'OBJ <asset_id> <x> <y> <rong_o> <cao_o> <loai>' (dòng {objLineNumber}).");
                }

                if (!TryParseInt(parts[2], out int objX)
                    || !TryParseInt(parts[3], out int objY)
                    || !TryParsePositiveInt(parts[4], out int objW)
                    || !TryParsePositiveInt(parts[5], out int objH)
                    || !TryParseObjectKind(parts[6], out MapObjectKind objKind))
                {
                    throw new FormatException($"Thông số vật thể không hợp lệ (dòng {objLineNumber}).");
                }

                objects.Add(new MapObjectPlacement(parts[1], objX, objY, objW, objH, objKind));
            }

            return new MapLayout(mapId, width, height, tileset, tiers, cells, objects.ToArray());
        }

        public MapCellKind GetKind(int csvX, int csvY)
        {
            if (csvX < 0 || csvX >= Width || csvY < 0 || csvY >= Height)
            {
                return MapCellKind.Vach;
            }

            return _cells[csvY * Width + csvX];
        }

        public int GetTier(int csvX, int csvY)
        {
            if (csvX < 0 || csvX >= Width || csvY < 0 || csvY >= Height)
            {
                return 0;
            }

            return _tiers[csvY * Width + csvX];
        }

        public bool IsWalkableCsv(int csvX, int csvY)
        {
            return MapCellKinds.IsWalkable(GetKind(csvX, csvY));
        }

        /// <summary>Chuyển sang lưới va chạm thế giới (gốc (0, 0) dưới-trái, đổi trục y: csvY → H − 1 − csvY).</summary>
        public CollisionGrid ToCollisionGrid()
        {
            var grid = new CollisionGrid(Width, Height, Vec2.Zero);
            for (int csvY = 0; csvY < Height; csvY++)
            {
                int gridY = Height - 1 - csvY;
                int rowOffset = csvY * Width;
                for (int csvX = 0; csvX < Width; csvX++)
                {
                    if (!MapCellKinds.IsWalkable(_cells[rowOffset + csvX]))
                    {
                        grid.SetCell(csvX, gridY, CellType.Solid);
                    }
                }
            }

            return grid;
        }

        /// <summary>Ghi bố cục ra chuỗi đúng định dạng chuẩn để lưu file hoặc kiểm thử vòng tròn.</summary>
        public string Serialize()
        {
            var sb = new StringBuilder(Width * Height * 2 + _objects.Count * 40 + 64);
            sb.Append("MAP ")
                .Append(MapId).Append(' ')
                .Append(Width.ToString(CultureInfo.InvariantCulture)).Append(' ')
                .Append(Height.ToString(CultureInfo.InvariantCulture)).Append(' ')
                .Append(Tileset).Append('\n');

            sb.Append("TANG\n");
            for (int y = 0; y < Height; y++)
            {
                int rowOffset = y * Width;
                for (int x = 0; x < Width; x++)
                {
                    sb.Append((char)('0' + _tiers[rowOffset + x]));
                }

                sb.Append('\n');
            }

            sb.Append("O\n");
            for (int y = 0; y < Height; y++)
            {
                int rowOffset = y * Width;
                for (int x = 0; x < Width; x++)
                {
                    sb.Append(MapCellKinds.ToChar(_cells[rowOffset + x]));
                }

                sb.Append('\n');
            }

            for (int i = 0; i < _objects.Count; i++)
            {
                MapObjectPlacement obj = _objects[i];
                sb.Append("OBJ ")
                    .Append(obj.AssetId).Append(' ')
                    .Append(obj.X.ToString(CultureInfo.InvariantCulture)).Append(' ')
                    .Append(obj.Y.ToString(CultureInfo.InvariantCulture)).Append(' ')
                    .Append(obj.WidthCells.ToString(CultureInfo.InvariantCulture)).Append(' ')
                    .Append(obj.HeightCells.ToString(CultureInfo.InvariantCulture)).Append(' ')
                    .Append(FormatObjectKind(obj.Kind)).Append('\n');
            }

            return sb.ToString();
        }

        private static bool TryReadDirectiveLine(string[] lines, ref int index, out string line, out int lineNumber)
        {
            while (index < lines.Length)
            {
                string trimmed = lines[index].Trim();
                int currentLineNumber = index + 1;
                index++;
                if (trimmed.Length == 0 || trimmed[0] == '#')
                {
                    continue;
                }

                line = trimmed;
                lineNumber = currentLineNumber;
                return true;
            }

            line = string.Empty;
            lineNumber = 0;
            return false;
        }

        private static bool TryReadGridRow(string[] lines, ref int index, out string line, out int lineNumber)
        {
            if (index >= lines.Length)
            {
                line = string.Empty;
                lineNumber = 0;
                return false;
            }

            line = lines[index].Trim();
            lineNumber = index + 1;
            index++;
            return true;
        }

        private static bool TryParseInt(string token, out int value)
        {
            return int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryParsePositiveInt(string token, out int value)
        {
            return TryParseInt(token, out value) && value > 0;
        }

        private static bool TryParseObjectKind(string token, out MapObjectKind kind)
        {
            switch (token)
            {
                case "LANDMARK": kind = MapObjectKind.Landmark; return true;
                case "CAO": kind = MapObjectKind.Cao; return true;
                case "THAP": kind = MapObjectKind.Thap; return true;
                case "BIMAT": kind = MapObjectKind.BiMat; return true;
                case "NEN_XA": kind = MapObjectKind.NenXa; return true;
                case "TIEN_CANH": kind = MapObjectKind.TienCanh; return true;
                default:
                    kind = MapObjectKind.Landmark;
                    return false;
            }
        }

        private static string FormatObjectKind(MapObjectKind kind)
        {
            switch (kind)
            {
                case MapObjectKind.Landmark: return "LANDMARK";
                case MapObjectKind.Cao: return "CAO";
                case MapObjectKind.Thap: return "THAP";
                case MapObjectKind.BiMat: return "BIMAT";
                case MapObjectKind.NenXa: return "NEN_XA";
                case MapObjectKind.TienCanh: return "TIEN_CANH";
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, "Phân loại vật thể không hợp lệ.");
            }
        }
    }
}
