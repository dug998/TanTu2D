using System;
using Game.Shared.Random;

namespace Game.Tests.Combat
{
    /// <summary>Nguồn ngẫu nhiên tất định trả lần lượt các giá trị float cho trước để kiểm thử.</summary>
    public sealed class FixedRandom : IRandom
    {
        private readonly float[] _values;
        private int _index;

        public FixedRandom(params float[] values)
        {
            _values = values ?? Array.Empty<float>();
        }

        /// <summary>Số lần đã rút số ngẫu nhiên (dùng kiểm tra AlwaysHit hoặc trượt không rút thừa).</summary>
        public int CallsCount => _index;

        public float NextFloat()
        {
            if (_index >= _values.Length)
            {
                throw new InvalidOperationException("Đã hết giá trị ngẫu nhiên cố định trong FixedRandom.");
            }

            return _values[_index++];
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (minInclusive >= maxExclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), "maxExclusive phải lớn hơn minInclusive.");
            }

            float roll = NextFloat();
            long range = (long)maxExclusive - minInclusive;
            long offset = (long)(roll * range);
            if (offset < 0)
            {
                offset = 0;
            }
            else if (offset >= range)
            {
                offset = range - 1;
            }

            return (int)(minInclusive + offset);
        }
    }
}
