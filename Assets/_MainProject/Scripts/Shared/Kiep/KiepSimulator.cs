using System;
using Game.Shared.Random;

namespace Game.Shared.Kiep
{
    /// <summary>Mô phỏng nhiều lần độ Thiên Kiếp theo chiến lược chọn thẻ Gợi ý để dự báo tỉ lệ vượt kiếp (file 02 §3.6).</summary>
    public static class KiepSimulator
    {
        private const int MaxRerollsPerWave = 16;

        /// <summary>Chạy <paramref name="runs"/> lần độ kiếp, trả tỉ lệ thành công đơn vị bp (0..10000).</summary>
        public static int EstimateSuccessBp(KiepSetup setup, int runs, IRandom rng)
        {
            if (setup == null)
            {
                throw new ArgumentNullException(nameof(setup));
            }

            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            if (runs <= 0)
            {
                return 0;
            }

            int wins = 0;
            for (int r = 0; r < runs; r++)
            {
                var run = new KiepRun(setup, rng);
                while (!run.Finished)
                {
                    int rerolls = 0;
                    while (run.Offer.Count > 0 && run.RecommendedIndex >= 0)
                    {
                        KiepPickOutcome outcome = run.Pick(run.RecommendedIndex);
                        if (!outcome.Rerolled || rerolls >= MaxRerollsPerWave)
                        {
                            break;
                        }

                        rerolls++;
                    }

                    run.Strike();
                }

                if (run.Success)
                {
                    wins++;
                }
            }

            return (int)((long)wins * KiepRun.FullBp / runs);
        }
    }
}
