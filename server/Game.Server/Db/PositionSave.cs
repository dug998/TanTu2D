using System;

namespace Game.Server.Db
{
    /// <summary>Ảnh chụp vị trí để lưu DB ngoài luồng game.</summary>
    public readonly struct PositionSave : IEquatable<PositionSave>
    {
        public PositionSave(long playerId, string mapId, int x, int y)
        {
            PlayerId = playerId;
            MapId = mapId;
            X = x;
            Y = y;
        }

        public long PlayerId { get; }
        public string MapId { get; }
        public int X { get; }
        public int Y { get; }

        public bool Equals(PositionSave other) =>
            PlayerId == other.PlayerId && MapId == other.MapId && X == other.X && Y == other.Y;

        public override bool Equals(object obj) => obj is PositionSave other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(PlayerId, MapId, X, Y);
    }
}
