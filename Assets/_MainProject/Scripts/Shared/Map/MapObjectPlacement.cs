using System;

namespace Game.Shared.Map
{
    /// <summary>Vị trí một vật thể đặt trên map theo tọa độ CSV (gốc trên-trái, pivot giữa đáy).</summary>
    public readonly struct MapObjectPlacement : IEquatable<MapObjectPlacement>
    {
        public MapObjectPlacement(string assetId, int x, int y, int widthCells, int heightCells, MapObjectKind kind)
        {
            if (string.IsNullOrWhiteSpace(assetId))
            {
                throw new ArgumentException("Mã asset vật thể không được rỗng.", nameof(assetId));
            }

            if (widthCells <= 0 || heightCells <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(widthCells), $"Kích thước vật thể phải > 0 (nhận {widthCells}x{heightCells}).");
            }

            AssetId = assetId;
            X = x;
            Y = y;
            WidthCells = widthCells;
            HeightCells = heightCells;
            Kind = kind;
        }

        public string AssetId { get; }

        public int X { get; }

        public int Y { get; }

        public int WidthCells { get; }

        public int HeightCells { get; }

        public MapObjectKind Kind { get; }

        public static bool operator ==(MapObjectPlacement a, MapObjectPlacement b) => a.Equals(b);

        public static bool operator !=(MapObjectPlacement a, MapObjectPlacement b) => !a.Equals(b);

        public bool Equals(MapObjectPlacement other)
        {
            return string.Equals(AssetId, other.AssetId, StringComparison.Ordinal)
                && X == other.X
                && Y == other.Y
                && WidthCells == other.WidthCells
                && HeightCells == other.HeightCells
                && Kind == other.Kind;
        }

        public override bool Equals(object obj) => obj is MapObjectPlacement other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(AssetId, X, Y, WidthCells, HeightCells, Kind);

        public override string ToString() => $"{AssetId} ({X}, {Y}) {WidthCells}x{HeightCells} [{Kind}]";
    }
}
