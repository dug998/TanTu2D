namespace Game.Shared.Cultivation
{
    /// <summary>Luật tu vi, lên tầng, kho tích trữ, phá bình cảnh (file 02 §2, §2.1, §2.2). Không giữ trạng thái.</summary>
    public static class CultivationRules
    {
        public const int FullBp = 10000;

        /// <summary>kiep_fail_penalty = BAR_70 (server_config.json, file 02 §3.7): thất bại thì thanh tầng 9 còn 70%.</summary>
        public const int KiepFailKeepBp = 7000;

        /// <summary>Kinh nghiệm độ kiếp: mỗi lần thất bại kháng lôi +4%, tối đa 5 lần (file 33 §4.2).</summary>
        public const int KiepKinhNghiemBp = 400;

        public const int KiepKinhNghiemMaxLan = 5;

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

        /// <summary>Đầy thanh tầng 9 và cảnh giới kế cần độ kiếp.</summary>
        public static bool CanDoKiep(CultivationTable table, CultivationState state)
        {
            return table.BlockAt(state.Level) == CultivationBlock.DoKiep && state.TuVi >= table.NeedToNext(state.Level);
        }

        /// <summary>Kháng lôi từ kinh nghiệm độ kiếp (bp).</summary>
        public static int GetKiepKinhNghiemBp(CultivationState state)
        {
            return System.Math.Min(state.KiepThatBai, KiepKinhNghiemMaxLan) * KiepKinhNghiemBp;
        }

        /// <summary>
        /// Áp kết quả độ kiếp (file 02 §3.7). Thành công: lên tầng 1 cảnh giới mới, kinh nghiệm về 0, kho tích trữ đổ vào.
        /// Thất bại: thanh còn 70%, kinh nghiệm +1 lần. Trả số tầng lên được.
        /// </summary>
        public static int ResolveDoKiep(CultivationTable table, CultivationState state, bool success)
        {
            if (!success)
            {
                state.TuVi = table.NeedToNext(state.Level) * KiepFailKeepBp / FullBp;
                state.KiepThatBai = System.Math.Min(KiepKinhNghiemMaxLan, state.KiepThatBai + 1);
                return 0;
            }

            state.Level++;
            state.TuVi = 0;
            state.KiepThatBai = 0;
            long stored = state.TichTru;
            state.TichTru = 0;
            return 1 + AddTuVi(table, state, stored).LevelsGained;
        }

    }
}
