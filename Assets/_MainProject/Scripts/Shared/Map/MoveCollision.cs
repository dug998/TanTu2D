using System;
using Game.Shared.Model;

namespace Game.Shared.Map
{
    /// <summary>Quét cạnh trước của hộp thân qua từng cột, rồi từng hàng, kể cả khi đi nhiều ô một bước.</summary>
    public static class MoveCollision
    {
        public const float BodyHalfExtent = 0.3f;
        private const float Gap = 0.001f;

        public static bool CanStand(CollisionGrid grid, float x, float y)
        {
            if (grid == null)
            {
                return true;
            }

            int left = grid.WorldToCellX(x - BodyHalfExtent);
            int right = grid.WorldToCellX(x + BodyHalfExtent);
            int bottom = grid.WorldToCellY(y - BodyHalfExtent);
            int top = grid.WorldToCellY(y + BodyHalfExtent);
            return !grid.IsSolid(left, bottom) && !grid.IsSolid(right, bottom)
                && !grid.IsSolid(left, top) && !grid.IsSolid(right, top);
        }

        public static Vec2 Slide(CollisionGrid grid, float x, float y, float dx, float dy)
        {
            // Map không có lưới do MapInstance kẹp theo kích thước MapDef.
            if (grid == null)
            {
                return new Vec2(x + dx, y + dy);
            }

            x = Sweep(grid, x, y, dx, true);
            y = Sweep(grid, y, x, dy, false);
            return new Vec2(x, y);
        }

        private static float Sweep(CollisionGrid grid, float pos, float cross, float delta, bool horizontal)
        {
            if (delta == 0f)
            {
                return pos;
            }

            float origin = horizontal ? grid.MinX : grid.MinY;
            float crossOrigin = horizontal ? grid.MinY : grid.MinX;
            int low = (int)Math.Floor(cross - BodyHalfExtent - crossOrigin);
            int high = (int)Math.Floor(cross + BodyHalfExtent - crossOrigin);
            int sign = delta > 0 ? 1 : -1;
            float front = pos + sign * BodyHalfExtent;
            float target = Math.Max(origin, Math.Min(pos + delta, horizontal ? grid.MaxX : grid.MaxY));
            int last = (int)Math.Floor(target + sign * BodyHalfExtent - origin);
            int first = (int)Math.Floor(front - origin) + sign;
            for (int i = first; (i - last) * sign <= 0; i += sign)
            {
                bool blocked = horizontal
                    ? grid.IsSolid(i, low) || grid.IsSolid(i, high)
                    : grid.IsSolid(low, i) || grid.IsSolid(high, i);
                if (blocked)
                {
                    float edge = origin + i + (sign < 0 ? 1 : 0);
                    float stop = edge - sign * (BodyHalfExtent + Gap);
                    return sign > 0 ? Math.Max(pos, stop) : Math.Min(pos, stop);
                }
            }

            return target;
        }
    }
}
