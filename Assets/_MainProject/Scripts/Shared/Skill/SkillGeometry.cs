using System;
using Game.Shared.Map;
using Game.Shared.Model;

namespace Game.Shared.Skill
{
    /// <summary>Hình học vùng trúng và đường lướt của kỹ năng theo đơn vị ô (1 ô = 1 unit).</summary>
    public static class SkillGeometry
    {
        private const float Epsilon = 1e-5f;
        private const float EpsilonSq = Epsilon * Epsilon;
        private const float DashStep = 0.25f;

        /// <summary>Chuẩn hoá vector hướng; nếu độ dài gần bằng 0 thì trả (1, 0).</summary>
        public static Vec2 Normalize(Vec2 v)
        {
            float lenSq = v.LengthSquared;
            if (lenSq <= EpsilonSq)
            {
                return new Vec2(1f, 0f);
            }

            float invLen = 1f / (float)Math.Sqrt(lenSq);
            return new Vec2(v.X * invLen, v.Y * invLen);
        }

        /// <summary>Kiểm tra điểm p (bán kính thân targetRadius) có nằm trong hình tròn tâm center, bán kính radius không.</summary>
        public static bool InCircle(Vec2 center, float radius, Vec2 p, float targetRadius)
        {
            float tr = targetRadius > 0f ? targetRadius : 0f;
            float effectiveRadius = radius + tr;
            if (effectiveRadius < 0f)
            {
                return false;
            }

            float dx = p.X - center.X;
            float dy = p.Y - center.Y;
            return dx * dx + dy * dy <= effectiveRadius * effectiveRadius;
        }

        /// <summary>Kiểm tra điểm p có nằm trong vùng thẳng từ origin theo hướng dir, dài length, rộng width không.</summary>
        public static bool InLine(Vec2 origin, Vec2 dir, float length, float width, Vec2 p, float targetRadius)
        {
            if (length < 0f || width < 0f)
            {
                return false;
            }

            Vec2 unitDir = Normalize(dir);
            float tr = targetRadius > 0f ? targetRadius : 0f;
            float rx = p.X - origin.X;
            float ry = p.Y - origin.Y;

            float t = rx * unitDir.X + ry * unitDir.Y;
            if (t < 0f || t > length + tr)
            {
                return false;
            }

            float perp = Math.Abs(rx * (-unitDir.Y) + ry * unitDir.X);
            float halfWidth = width * 0.5f + tr;
            return perp <= halfWidth + 1e-6f;
        }

        /// <summary>Kiểm tra điểm p có nằm trong hình nón từ origin theo hướng dir, dài length, góc mở angleDeg độ không.</summary>
        public static bool InCone(Vec2 origin, Vec2 dir, float length, float angleDeg, Vec2 p, float targetRadius)
        {
            if (length < 0f || angleDeg <= 0f)
            {
                return false;
            }

            float tr = targetRadius > 0f ? targetRadius : 0f;
            float rx = p.X - origin.X;
            float ry = p.Y - origin.Y;
            float distSq = rx * rx + ry * ry;
            float maxRange = length + tr;
            if (distSq > maxRange * maxRange)
            {
                return false;
            }

            if (distSq <= EpsilonSq)
            {
                return true;
            }

            if (angleDeg >= 360f)
            {
                return true;
            }

            Vec2 unitDir = Normalize(dir);
            double dist = Math.Sqrt(distSq);
            double cosAngle = (rx * unitDir.X + ry * unitDir.Y) / dist;
            double minCos = Math.Cos((double)angleDeg * 0.5 * (Math.PI / 180.0));
            return cosAngle >= minCos - 1e-6;
        }

        /// <summary>
        /// Tính điểm dừng khi lướt từ <paramref name="from"/> theo hướng <paramref name="dir"/> với quãng đường <paramref name="distance"/>.
        /// Đi từng bước 0,25 ô và dừng ở điểm trống cuối cùng trong biên trước khi gặp ô Solid (file 03 §2.6).
        /// </summary>
        public static Vec2 ResolveDash(CollisionGrid grid, Vec2 from, Vec2 dir, float distance)
        {
            if (distance <= 0f)
            {
                return from;
            }

            Vec2 unitDir = Normalize(dir);
            if (grid == null)
            {
                return from + unitDir * distance;
            }

            Vec2 lastSafe = from;
            int fullSteps = (int)(distance / DashStep);
            for (int i = 1; i <= fullSteps; i++)
            {
                Vec2 next = from + unitDir * (i * DashStep);
                if (!IsWalkable(grid, next))
                {
                    return lastSafe;
                }

                lastSafe = next;
            }

            float covered = fullSteps * DashStep;
            if (distance - covered > Epsilon)
            {
                Vec2 finalPos = from + unitDir * distance;
                if (IsWalkable(grid, finalPos))
                {
                    lastSafe = finalPos;
                }
            }

            return lastSafe;
        }

        private static bool IsWalkable(CollisionGrid grid, Vec2 pos)
        {
            if (pos.X < grid.MinX || pos.X >= grid.MaxX || pos.Y < grid.MinY || pos.Y >= grid.MaxY)
            {
                return false;
            }

            int cx = grid.WorldToCellX(pos.X);
            int cy = grid.WorldToCellY(pos.Y);
            return !grid.IsSolid(cx, cy) && MoveCollision.CanStand(grid, pos.X, pos.Y);
        }
    }
}
