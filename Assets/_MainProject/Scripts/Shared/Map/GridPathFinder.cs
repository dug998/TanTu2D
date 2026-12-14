using System;
using System.Collections.Generic;
using Game.Shared.Model;

namespace Game.Shared.Map
{
    /// <summary>
    /// Tìm đường A* 8 hướng trên <see cref="CollisionGrid"/> (cho "Tự đi tới"): không cắt góc vách, ô đích đặc thì lấy ô trống gần nhất, rồi nắn thẳng các đoạn
    /// nhìn thấy nhau để nhân vật không đi zích zắc. Thuần C#, không Unity.
    /// </summary>
    public static class GridPathFinder
    {
        private const float DiagonalCost = 1.41421356f;
        private const int NearestSearchRadius = 4;
        private const float SampleStep = 0.2f;
        private static readonly int[] StepX = { 1, -1, 0, 0, 1, 1, -1, -1 };
        private static readonly int[] StepY = { 0, 0, 1, -1, 1, -1, 1, -1 };

        /// <summary>Đường đi từ <paramref name="from"/> tới <paramref name="to"/> (điểm cuối là chính <paramref name="to"/> nếu đứng được, không thì ô trống gần nhất); false nếu không có đường.</summary>
        /// <param name="halfExtent">Nửa kích thước thân nhân vật dùng khi nắn thẳng (đoạn thẳng không được chạm vách).</param>
        public static bool TryFindPath(CollisionGrid grid, Vec2 from, Vec2 to, float halfExtent, List<Vec2> path)
        {
            path.Clear();
            if (!TryFindFreeCell(grid, grid.WorldToCellX(from.X), grid.WorldToCellY(from.Y), out int startX, out int startY)
                || !TryFindFreeCell(grid, grid.WorldToCellX(to.X), grid.WorldToCellY(to.Y), out int goalX, out int goalY))
            {
                return false;
            }

            var cells = new List<int>();
            if (!Search(grid, startX, startY, goalX, goalY, cells))
            {
                return false;
            }

            var points = new List<Vec2> { from };
            for (int i = 1; i < cells.Count - 1; i++)
            {
                points.Add(CellCenter(grid, cells[i]));
            }

            bool exact = grid.WorldToCellX(to.X) == goalX && grid.WorldToCellY(to.Y) == goalY;
            points.Add(exact ? to : CellCenter(grid, cells[cells.Count - 1]));
            Smooth(grid, points, halfExtent, path);
            return true;
        }

        /// <summary>
        /// Chỗ đứng được gần <paramref name="position"/> nhất: giữ nguyên nếu thân (nửa cạnh <paramref name="halfExtent"/>) không chạm ô đặc, không thì tâm ô trống
        /// gần nhất trên toàn bản đồ; không có ô trống thì giữ nguyên. Dùng khi vào map từ bản lưu mà bố cục map đã đổi (vị trí cũ nằm trong vách/cây).
        /// </summary>
        public static Vec2 NearestStandable(CollisionGrid grid, Vec2 position, float halfExtent)
        {
            if (!IsBodyBlocked(grid, position, halfExtent))
            {
                return position;
            }

            // Điểm dịch chuyển có thể nằm sâu trong vách. Chỉ quét khi đích bị chặn,
            // giữ giới hạn tìm ô gần cho các lần tính đường A* thường xuyên.
            Vec2 nearest = position;
            float best = float.PositiveInfinity;
            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    if (grid.IsSolid(x, y))
                    {
                        continue;
                    }

                    var center = new Vec2(grid.CellMinX(x) + 0.5f, grid.CellMinY(y) + 0.5f);
                    float dx = center.X - position.X, dy = center.Y - position.Y;
                    float distance = dx * dx + dy * dy;
                    if (distance < best && !IsBodyBlocked(grid, center, halfExtent))
                    {
                        best = distance;
                        nearest = center;
                    }
                }
            }

            return nearest;
        }

        private static bool TryFindFreeCell(CollisionGrid grid, int cellX, int cellY, out int freeX, out int freeY)
        {
            for (int radius = 0; radius <= NearestSearchRadius; radius++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        if ((Math.Abs(dx) == radius || Math.Abs(dy) == radius) && !grid.IsSolid(cellX + dx, cellY + dy))
                        {
                            freeX = cellX + dx;
                            freeY = cellY + dy;
                            return true;
                        }
                    }
                }
            }

            freeX = 0;
            freeY = 0;
            return false;
        }

        private static bool Search(CollisionGrid grid, int startX, int startY, int goalX, int goalY, List<int> cells)
        {
            int width = grid.Width;
            int total = width * grid.Height;
            var cost = new float[total];
            var parent = new int[total];
            var closed = new bool[total];
            for (int i = 0; i < total; i++)
            {
                cost[i] = float.MaxValue;
                parent[i] = -1;
            }

            var open = new List<KeyValuePair<float, int>>();
            int start = startY * width + startX;
            int goal = goalY * width + goalX;
            cost[start] = 0f;
            Push(open, Heuristic(startX, startY, goalX, goalY), start);
            while (open.Count > 0)
            {
                int current = Pop(open);
                if (closed[current])
                {
                    continue;
                }

                closed[current] = true;
                if (current == goal)
                {
                    Rebuild(parent, goal, cells);
                    return true;
                }

                int cx = current % width;
                int cy = current / width;
                for (int d = 0; d < StepX.Length; d++)
                {
                    int nx = cx + StepX[d];
                    int ny = cy + StepY[d];
                    bool diagonal = StepX[d] != 0 && StepY[d] != 0;
                    if (grid.IsSolid(nx, ny) || diagonal && (grid.IsSolid(cx + StepX[d], cy) || grid.IsSolid(cx, cy + StepY[d])))
                    {
                        continue;
                    }

                    int next = ny * width + nx;
                    float nextCost = cost[current] + (diagonal ? DiagonalCost : 1f);
                    if (!closed[next] && nextCost < cost[next])
                    {
                        cost[next] = nextCost;
                        parent[next] = current;
                        Push(open, nextCost + Heuristic(nx, ny, goalX, goalY), next);
                    }
                }
            }

            return false;
        }

        private static float Heuristic(int x, int y, int goalX, int goalY)
        {
            int dx = Math.Abs(x - goalX);
            int dy = Math.Abs(y - goalY);
            return Math.Max(dx, dy) + (DiagonalCost - 1f) * Math.Min(dx, dy);
        }

        private static void Rebuild(int[] parent, int goal, List<int> cells)
        {
            for (int at = goal; at >= 0; at = parent[at])
            {
                cells.Add(at);
            }

            cells.Reverse();
        }

        private static Vec2 CellCenter(CollisionGrid grid, int cell) =>
            new Vec2(grid.CellMinX(cell % grid.Width) + 0.5f, grid.CellMinY(cell / grid.Width) + 0.5f);

        /// <summary>Kéo căng đường: từ mỗi điểm đi thẳng tới điểm xa nhất mà đoạn thẳng không chạm vách.</summary>
        private static void Smooth(CollisionGrid grid, List<Vec2> points, float halfExtent, List<Vec2> path)
        {
            int at = 0;
            while (at < points.Count - 1)
            {
                int far = at + 1;
                for (int i = points.Count - 1; i > at + 1; i--)
                {
                    if (CanWalkStraight(grid, points[at], points[i], halfExtent))
                    {
                        far = i;
                        break;
                    }
                }

                path.Add(points[far]);
                at = far;
            }
        }

        private static bool CanWalkStraight(CollisionGrid grid, Vec2 a, Vec2 b, float halfExtent)
        {
            Vec2 delta = b - a;
            int steps = (int)Math.Ceiling(delta.Length / SampleStep);
            for (int i = 0; i <= steps; i++)
            {
                Vec2 p = steps == 0 ? a : a + delta * ((float)i / steps);
                if (IsBodyBlocked(grid, p, halfExtent))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsBodyBlocked(CollisionGrid grid, Vec2 p, float halfExtent) =>
            grid.IsSolid(grid.WorldToCellX(p.X - halfExtent), grid.WorldToCellY(p.Y - halfExtent))
            || grid.IsSolid(grid.WorldToCellX(p.X + halfExtent), grid.WorldToCellY(p.Y - halfExtent))
            || grid.IsSolid(grid.WorldToCellX(p.X - halfExtent), grid.WorldToCellY(p.Y + halfExtent))
            || grid.IsSolid(grid.WorldToCellX(p.X + halfExtent), grid.WorldToCellY(p.Y + halfExtent));

        private static void Push(List<KeyValuePair<float, int>> heap, float priority, int cell)
        {
            heap.Add(new KeyValuePair<float, int>(priority, cell));
            int i = heap.Count - 1;
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (heap[parent].Key <= heap[i].Key)
                {
                    break;
                }

                (heap[parent], heap[i]) = (heap[i], heap[parent]);
                i = parent;
            }
        }

        private static int Pop(List<KeyValuePair<float, int>> heap)
        {
            int top = heap[0].Value;
            int last = heap.Count - 1;
            heap[0] = heap[last];
            heap.RemoveAt(last);
            int i = 0;
            while (true)
            {
                int left = i * 2 + 1;
                int smallest = i;
                if (left < heap.Count && heap[left].Key < heap[smallest].Key)
                {
                    smallest = left;
                }

                if (left + 1 < heap.Count && heap[left + 1].Key < heap[smallest].Key)
                {
                    smallest = left + 1;
                }

                if (smallest == i)
                {
                    break;
                }

                (heap[smallest], heap[i]) = (heap[i], heap[smallest]);
                i = smallest;
            }

            return top;
        }
    }
}
