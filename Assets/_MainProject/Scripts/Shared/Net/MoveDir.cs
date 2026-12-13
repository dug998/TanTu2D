using System;
using Game.Shared.Model;

namespace Game.Shared.Net
{
    /// <summary>
    /// 8 hướng của MOVE_INPUT (file 27): 0 = phải, tăng ngược chiều kim đồng hồ mỗi 45°
    /// (1 phải-lên, 2 lên, 3 trái-lên, 4 trái, 5 trái-xuống, 6 xuống, 7 phải-xuống); 255 = dừng.
    /// Trục y hướng lên, gốc (0,0) ở góc dưới trái map, đơn vị ô.
    /// </summary>
    public static class MoveDir
    {
        public const byte Stop = 255;
        public const int Count = 8;

        private static readonly float Diagonal = (float)(1.0 / Math.Sqrt(2.0));

        public static bool IsValid(byte dir) => dir == Stop || dir < Count;

        /// <summary>Vector đơn vị của hướng; Stop trả Zero.</summary>
        public static Vec2 ToVector(byte dir)
        {
            switch (dir)
            {
                case 0: return new Vec2(1f, 0f);
                case 1: return new Vec2(Diagonal, Diagonal);
                case 2: return new Vec2(0f, 1f);
                case 3: return new Vec2(-Diagonal, Diagonal);
                case 4: return new Vec2(-1f, 0f);
                case 5: return new Vec2(-Diagonal, -Diagonal);
                case 6: return new Vec2(0f, -1f);
                case 7: return new Vec2(Diagonal, -Diagonal);
                default: return Vec2.Zero;
            }
        }

        /// <summary>Hướng gần nhất với vector (x, y); vector gần 0 trả Stop.</summary>
        public static byte FromVector(float x, float y)
        {
            if (x * x + y * y < 0.01f)
            {
                return Stop;
            }

            double angle = Math.Atan2(y, x);
            int sector = (int)Math.Round(angle / (Math.PI / 4.0));
            return (byte)((sector + Count) % Count);
        }
    }
}
