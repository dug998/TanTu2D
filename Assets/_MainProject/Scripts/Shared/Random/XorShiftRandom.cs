using System;

namespace Game.Shared.Random
{
    /// <summary>Xorshift32: nhanh, không alloc, cùng seed → cùng dãy trên mọi nền tảng.</summary>
    public sealed class XorShiftRandom : IRandom
    {
        private const uint FallbackSeed = 0x9E3779B9u;
        private const float FloatScale = 1f / 16777216f;

        private uint _state;

        public XorShiftRandom(uint seed)
        {
            _state = seed == 0 ? FallbackSeed : seed;
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive),
                    $"maxExclusive ({maxExclusive}) phải lớn hơn minInclusive ({minInclusive}).");
            }

            uint range = (uint)(maxExclusive - minInclusive);
            return minInclusive + (int)(NextUInt() % range);
        }

        public float NextFloat()
        {
            return (NextUInt() >> 8) * FloatScale;
        }

        private uint NextUInt()
        {
            uint x = _state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            _state = x;
            return x;
        }
    }
}
