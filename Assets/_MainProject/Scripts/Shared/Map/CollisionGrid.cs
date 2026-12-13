using System;
using Game.Shared.Model;

namespace Game.Shared.Map
{
    /// <summary>
    /// Lưới va chạm của map, 1 ô = 1 world-unit. Origin = góc dưới-trái của ô (0, 0).
    /// Ngoài biên (cả 4 phía) coi như Solid.
    /// </summary>
    public sealed class CollisionGrid
    {
        private readonly CellType[] _cells;

        public CollisionGrid(int width, int height, Vec2 origin)
        {
            if (width <= 0 || height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width), $"Kích thước lưới phải > 0 (nhận {width}x{height}).");
            }

            Width = width;
            Height = height;
            Origin = origin;
            _cells = new CellType[width * height];
        }

        public int Width { get; }

        public int Height { get; }

        public Vec2 Origin { get; }

        public float MinX => Origin.X;

        public float MaxX => Origin.X + Width;

        public float MinY => Origin.Y;

        public float MaxY => Origin.Y + Height;

        public CellType GetCell(int x, int y)
        {
            return x < 0 || x >= Width || y < 0 || y >= Height ? CellType.Solid : _cells[y * Width + x];
        }

        public void SetCell(int x, int y, CellType type)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
            {
                throw new ArgumentOutOfRangeException(nameof(x), $"Ô ({x}, {y}) ngoài lưới {Width}x{Height}.");
            }

            _cells[y * Width + x] = type;
        }

        public bool IsSolid(int x, int y) => GetCell(x, y) == CellType.Solid;

        public int WorldToCellX(float worldX) => (int)Math.Floor(worldX - Origin.X);

        public int WorldToCellY(float worldY) => (int)Math.Floor(worldY - Origin.Y);

        public float CellMinX(int cellX) => Origin.X + cellX;

        public float CellMinY(int cellY) => Origin.Y + cellY;
    }
}
