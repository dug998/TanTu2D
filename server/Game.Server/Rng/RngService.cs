using System.Collections.Generic;
using Game.Server.Logging;
using Game.Shared.Random;

namespace Game.Server.Rng
{
    /// <summary>
    /// Số ngẫu nhiên chỉ server sinh (file 21 §4): mỗi hệ thống (rơi đồ, cường hóa, Thiên Kiếp, dòng phụ…) một bộ sinh có seed riêng,
    /// seed suy từ seed gốc + tên hệ thống nên tái hiện được. Mọi lần quay tỉ lệ ghi log.
    /// Chỉ dùng trên luồng game.
    /// </summary>
    public sealed class RngService
    {
        private const string Tag = "RNG";
        private const int BasisPoints = 10000;

        private readonly uint _masterSeed;
        private readonly Dictionary<string, XorShiftRandom> _streams = new Dictionary<string, XorShiftRandom>();

        public RngService(uint masterSeed)
        {
            _masterSeed = masterSeed;
            ServerLog.Info(Tag, $"seed gốc = {masterSeed}");
        }

        public uint MasterSeed => _masterSeed;

        public uint SeedFor(string system) => Fnv1a(system) ^ _masterSeed;

        /// <summary>Quay tỉ lệ (đơn vị 1/100%, 2500 = 25%). Ghi log: hệ thống, tỉ lệ, số ra, kết quả, ngữ cảnh.</summary>
        public bool Roll(string system, int rateBp, string context)
        {
            int value = Stream(system).NextInt(0, BasisPoints);
            bool success = value < rateBp;
            ServerLog.Info(Tag, $"{system} tỉ lệ={rateBp} ra={value} {(success ? "TRÚNG" : "TRƯỢT")} {context}");
            return success;
        }

        /// <summary>Số nguyên trong [min, maxExclusive) từ luồng của hệ thống.</summary>
        public int Range(string system, int min, int maxExclusive) => Stream(system).NextInt(min, maxExclusive);

        /// <summary>
        /// Luồng số ngẫu nhiên riêng của một hệ thống, cho công thức cần nhiều lần rút liền nhau (chiến đấu: trúng, bạo, dao động).
        /// Không ghi log từng lần rút (quá nhiều); hệ thống tự ghi kết quả nếu cần.
        /// </summary>
        public IRandom StreamFor(string system) => Stream(system);

        private XorShiftRandom Stream(string system)
        {
            if (!_streams.TryGetValue(system, out XorShiftRandom stream))
            {
                stream = new XorShiftRandom(SeedFor(system));
                _streams[system] = stream;
            }

            return stream;
        }

        private static uint Fnv1a(string text)
        {
            uint hash = 2166136261u;
            foreach (char c in text)
            {
                hash ^= c;
                hash *= 16777619u;
            }

            return hash;
        }
    }
}
