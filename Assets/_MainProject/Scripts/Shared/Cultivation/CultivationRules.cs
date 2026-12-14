namespace Game.Shared.Cultivation
{
    /// <summary>Luật tu vi, lên tầng, kho tích trữ, phá bình cảnh (file 02 §2, §2.1, §2.2). Không giữ trạng thái.</summary>
    public static class CultivationRules
    {
        public const int FullBp = 10000;

        /// <summary>
        /// Cộng tu vi: lên lần lượt từng tầng, dừng ở điểm chặn đầu tiên. Bị chặn thì đầy thanh rồi vào kho tích trữ
        /// (tối đa <see cref="CultivationTable.StoreCap"/>); dư nữa là tràn.
        /// </summary>
        public static TuViGain AddTuVi(CultivationTable table, CultivationState state, long amount)
        {
            int gained = 0;
            while (amount > 0)
            {
                long need = table.NeedToNext(state.Level);
                if (need < 0)
                {
                    return new TuViGain(gained, amount);
                }

                long room = need - state.TuVi;
                if (table.BlockAt(state.Level) == CultivationBlock.None)
                {
                    if (amount < room)
                    {
                        state.TuVi += amount;
                        return new TuViGain(gained, 0);
                    }

                    amount -= room;
                    state.Level++;
                    state.TuVi = 0;
                    gained++;
                    continue;
                }

                long toBar = System.Math.Max(0, System.Math.Min(room, amount));
                state.TuVi += toBar;
                amount -= toBar;
                long toStore = System.Math.Max(0, System.Math.Min(table.StoreCap(state.Level) - state.TichTru, amount));
                state.TichTru += toStore;
                amount -= toStore;
                return new TuViGain(gained, amount);
            }

            return new TuViGain(gained, 0);
        }

        /// <summary>Đầy thanh và đang chặn ở bình cảnh (được phá chướng).</summary>
        public static bool CanPhaChuong(CultivationTable table, CultivationState state)
        {
            return table.BlockAt(state.Level) == CultivationBlock.PhaChuong && state.TuVi >= table.NeedToNext(state.Level);
        }

        public static PhaChuongChance GetPhaChuongChance(CultivationTable table, CultivationState state, int bonusBp)
        {
            table.TryGetPhaChuong(state.Level, out _, out int baseBp);
            return new PhaChuongChance(baseBp, state.PhaChuongTichLuyBp, bonusBp);
        }

        /// <summary>
        /// Áp kết quả phá chướng. Thành công: lên tầng, tích lũy về 0, kho tích trữ đổ vào tầng mới.
        /// Thất bại: thanh còn giu_thanh, tích lũy +moi_lan (tối đa tich_luy_max). Trả số tầng lên được.
        /// </summary>
        public static int ResolvePhaChuong(CultivationTable table, CultivationState state, bool success)
        {
            if (!table.TryGetPhaChuong(state.Level, out PhaChuongRow row, out _))
            {
                return 0;
            }

            if (!success)
            {
                state.TuVi = table.NeedToNext(state.Level) * row.GiuThanhBp / FullBp;
                state.PhaChuongTichLuyBp = System.Math.Min(row.TichLuyMaxBp, state.PhaChuongTichLuyBp + row.TichLuyMoiLanBp);
                return 0;
            }

            state.Level++;
            state.TuVi = 0;
            state.PhaChuongTichLuyBp = 0;
            long stored = state.TichTru;
            state.TichTru = 0;
            return 1 + AddTuVi(table, state, stored).LevelsGained;
        }
    }
}
