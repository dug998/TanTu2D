using System;
using System.Collections.Generic;
using System.Text;
using Game.Shared.Net.Messages;
using Game.Shared.Random;

namespace Game.Shared.Kiep
{
    /// <summary>
    /// Trạng thái và bộ máy xử lý một lần độ Thiên Kiếp (file 02 §3.3–3.5, file 47 §1, TU_QUYET soát #9–#11).
    /// Sát thương sét theo công thức v10: dựa trên máu gốc, xuyên thủ, ngẫu nhiên ×0,6–1,8.
    /// </summary>
    public sealed class KiepRun
    {
        public const int FullBp = 10000;

        /// <summary>Trần kháng lôi 50% (file 02 §3.3).</summary>
        public const int KhangLoiMaxBp = 5000;

        /// <summary>Hệ số ngẫu nhiên sát thương sét tối thiểu ×0,6 (file 47 §1).</summary>
        public const int RollMinBp = 6000;

        /// <summary>Hệ số ngẫu nhiên sát thương sét tối đa ×1,8 (file 47 §1).</summary>
        public const int RollMaxBp = 18000;

        /// <summary>Hệ số cố định dùng cho mô phỏng gợi ý tất định (giữa 6000–18000).</summary>
        public const int SimRollBp = 12000;

        /// <summary>Trần giảm sát thương sét từ thẻ kiếp 90%.</summary>
        public const int MaxReductionBp = 9000;

        /// <summary>Ngưỡng nguy hiểm: max dưới 50% HP hiện tại là AnToan (file 02 §3.3).</summary>
        public const int DangerSafeBp = 5000;

        /// <summary>Số thẻ rút mỗi đợt (file 02 §3.5).</summary>
        public const int OfferSize = 4;

        private readonly KiepRow _row;
        private readonly IReadOnlyList<KiepCardRow> _cards;
        private readonly IReadOnlyDictionary<string, KiepEffectRow> _effects;
        private readonly long _hpGoc;
        private readonly int _khangLoiBp;
        private readonly int _hoPhap;
        private readonly IRandom _rng;

        private readonly int[] _waveModBp;
        private readonly int[] _waveReduceBp;
        private readonly int[] _waveBlocks;
        private readonly int[] _runCounts;
        private readonly int[] _turnCounts;

        private KiepCardRow[] _offer;
        private int[] _offerCardIndices;
        private int _chargeBp;
        private bool _lastStandActive;
        private int _lastStandThresholdBp;
        private int _lastStandHealBp;

        public KiepRun(KiepSetup setup, IRandom rng)
        {
            if (setup == null)
            {
                throw new ArgumentNullException(nameof(setup));
            }

            if (setup.Row == null)
            {
                throw new ArgumentNullException(nameof(setup.Row));
            }

            if (setup.Cards == null)
            {
                throw new ArgumentNullException(nameof(setup.Cards));
            }

            if (setup.Effects == null)
            {
                throw new ArgumentNullException(nameof(setup.Effects));
            }

            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            if (setup.Row.SoDot <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(setup), "Số đợt Thiên Kiếp phải lớn hơn 0.");
            }

            _row = setup.Row;
            _cards = setup.Cards;
            _effects = setup.Effects;
            _hpGoc = setup.HpGoc;
            _khangLoiBp = Math.Min(KhangLoiMaxBp, setup.KhangLoiBp);
            _hoPhap = Math.Max(0, setup.HoPhap);
            _rng = rng;

            TotalWaves = _row.SoDot;
            Wave = 1;
            HpMax = setup.HpMax;
            Hp = setup.Hp;

            int arraySize = TotalWaves + 2;
            _waveModBp = new int[arraySize];
            _waveReduceBp = new int[arraySize];
            _waveBlocks = new int[arraySize];
            _runCounts = new int[_cards.Count];
            _turnCounts = new int[_cards.Count];
            _offer = Array.Empty<KiepCardRow>();
            _offerCardIndices = Array.Empty<int>();
            RecommendedIndex = -1;

            DrawOffer();
        }

        private KiepRun(KiepRun source)
        {
            _row = source._row;
            _cards = source._cards;
            _effects = source._effects;
            _hpGoc = source._hpGoc;
            _khangLoiBp = source._khangLoiBp;
            _hoPhap = source._hoPhap;
            _rng = source._rng;

            TotalWaves = source.TotalWaves;
            Wave = source.Wave;
            Hp = source.Hp;
            HpMax = source.HpMax;
            Finished = source.Finished;
            Success = source.Success;
            RecommendedIndex = source.RecommendedIndex;
            PermaHpMaxBp = source.PermaHpMaxBp;

            _waveModBp = (int[])source._waveModBp.Clone();
            _waveReduceBp = (int[])source._waveReduceBp.Clone();
            _waveBlocks = (int[])source._waveBlocks.Clone();
            _runCounts = (int[])source._runCounts.Clone();
            _turnCounts = (int[])source._turnCounts.Clone();
            _offer = (KiepCardRow[])source._offer.Clone();
            _offerCardIndices = (int[])source._offerCardIndices.Clone();

            _chargeBp = source._chargeBp;
            _lastStandActive = source._lastStandActive;
            _lastStandThresholdBp = source._lastStandThresholdBp;
            _lastStandHealBp = source._lastStandHealBp;
        }

        /// <summary>Đợt sét sắp giáng (1..SoDot).</summary>
        public int Wave { get; private set; }

        public int TotalWaves { get; }
        public long Hp { get; private set; }
        public long HpMax { get; private set; }
        public bool Finished { get; private set; }
        public bool Success { get; private set; }

        /// <summary>Danh sách thẻ đang mở để chọn (tối đa 4 thẻ).</summary>
        public IReadOnlyList<KiepCardRow> Offer => _offer;

        /// <summary>Chỉ số thẻ được gợi ý trong <see cref="Offer"/> (-1 nếu không có thẻ).</summary>
        public int RecommendedIndex { get; private set; }

        /// <summary>Tổng % HP tối đa vĩnh viễn tích lũy từ KIEP_PERMA_HPMAX (chỉ áp khi Success).</summary>
        public int PermaHpMaxBp { get; private set; }

        /// <summary>Số tia sét của đợt hiện tại (đợt 1–2: 1 tia, 3–4: 2 tia, 5–6: 3 tia).</summary>
        public int BoltsThisWave => GetBoltsForWave(Wave);

        /// <summary>Sát thương sét gốc của đợt <paramref name="wave"/> theo công thức v10 (file 47 §1).</summary>
        public long BaseDamage(int wave)
        {
            if (wave < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(wave), "Số đợt phải từ 1 trở lên.");
            }

            double baseVal = (double)_hpGoc * _row.KBp / FullBp;
            double growth = Math.Pow((double)(FullBp + _row.GBp) / FullBp, wave - 1);
            return (long)Math.Floor(baseVal * growth);
        }

        /// <summary>Khoảng sát thương dự báo (min–max) của đợt hiện tại sau mọi giảm trừ và chặn tia.</summary>
        public KiepDamageRange GetDamageRange()
        {
            if (Finished || Wave > TotalWaves)
            {
                return new KiepDamageRange(0, 0);
            }

            int bolts = GetBoltsForWave(Wave);
            int blocked = Math.Min(_waveBlocks[Wave], bolts);
            int unblocked = bolts - blocked;
            if (unblocked <= 0)
            {
                return new KiepDamageRange(0, 0);
            }

            long minTotal = CalculateWaveTotal(Wave, RollMinBp);
            long maxTotal = CalculateWaveTotal(Wave, RollMaxBp);
            return new KiepDamageRange(minTotal * unblocked / bolts, maxTotal * unblocked / bolts);
        }

        /// <summary>Mức độ nguy hiểm của đợt hiện tại so với HP hiện có (file 02 §3.3).</summary>
        public KiepDanger GetDanger()
        {
            KiepDamageRange range = GetDamageRange();
            if (range.Max * FullBp < Hp * DangerSafeBp)
            {
                return KiepDanger.AnToan;
            }

            if (range.Max < Hp)
            {
                return KiepDanger.NguyHiem;
            }

            return KiepDanger.RatNguyHiem;
        }

        /// <summary>Chọn một thẻ trong <see cref="Offer"/> trước khi đợt sét hiện tại giáng xuống.</summary>
        public KiepPickOutcome Pick(int index)
        {
            if (Finished)
            {
                throw new InvalidOperationException("Thiên Kiếp đã kết thúc.");
            }

            if (index < 0 || index >= _offer.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Chỉ số thẻ không hợp lệ.");
            }

            KiepCardRow card = _offer[index];
            string log = BuildPickLog(card);
            bool rerolled = ApplyCard(index, deterministic: false);
            if (rerolled)
            {
                DrawOffer();
            }

            return new KiepPickOutcome(log, rerolled);
        }

        /// <summary>Giáng đợt sét hiện tại, áp từng tia và chuyển sang đợt kế tiếp nếu sống sót.</summary>
        public KiepStrike Strike()
        {
            if (Finished)
            {
                throw new InvalidOperationException("Thiên Kiếp đã kết thúc.");
            }

            int roll = _rng.NextInt(RollMinBp, RollMaxBp + 1);
            return ResolveStrike(roll, drawNextOffer: true);
        }

        /// <summary>Sao chép sâu toàn bộ trạng thái để mô phỏng gợi ý (dùng chung rng).</summary>
        public KiepRun Clone()
        {
            return new KiepRun(this);
        }

        /// <summary>Mô tả ngắn gọn các hiệu ứng đang còn hiệu lực để hiển thị trên HUD.</summary>
        public IReadOnlyList<string> DescribeActive()
        {
            var result = new List<string>();
            if (!Finished && Wave <= TotalWaves)
            {
                int reduce = Math.Max(0, Math.Min(MaxReductionBp, _waveReduceBp[Wave]));
                if (reduce > 0)
                {
                    result.Add($"Giảm sét {FormatBpPercent(reduce)}");
                }

                if (_waveBlocks[Wave] > 0)
                {
                    result.Add($"Chặn {_waveBlocks[Wave]} tia");
                }

                for (int w = Wave; w <= TotalWaves; w++)
                {
                    int mod = _waveModBp[w];
                    if (mod != 0)
                    {
                        string sign = mod > 0 ? "+" : "-";
                        result.Add($"Đợt {w} {sign}{FormatBpPercent(Math.Abs(mod))}");
                    }
                }

                for (int w = Wave + 1; w <= TotalWaves; w++)
                {
                    if (_waveBlocks[w] > 0)
                    {
                        result.Add($"Đợt {w} chặn {_waveBlocks[w]} tia");
                    }
                }
            }

            if (_chargeBp > 0)
            {
                result.Add("Tụ Khí");
            }

            if (_lastStandActive)
            {
                result.Add("Tử Chiến");
            }

            if (PermaHpMaxBp > 0)
            {
                result.Add($"Vượt kiếp +{FormatBpPercent(PermaHpMaxBp)} HP");
            }

            return result;
        }

        private static int GetBoltsForWave(int wave)
        {
            return (wave + 1) / 2;
        }

        private long CalculateWaveTotal(int wave, int rollBp)
        {
            long dmg = BaseDamage(wave);
            int mod = Math.Max(0, FullBp + _waveModBp[wave]);
            int reduce = Math.Max(0, Math.Min(MaxReductionBp, _waveReduceBp[wave]));
            int khang = FullBp - _khangLoiBp;

            dmg = dmg * rollBp / FullBp;
            dmg = dmg * mod / FullBp;
            dmg = dmg * (FullBp - reduce) / FullBp;
            dmg = dmg * khang / FullBp;
            return dmg < 0 ? 0 : dmg;
        }

        private KiepStrike ResolveStrike(int rollBp, bool drawNextOffer)
        {
            int struckWave = Wave;
            long total = CalculateWaveTotal(struckWave, rollBp);
            int bolts = GetBoltsForWave(struckWave);
            int blocked = Math.Min(_waveBlocks[struckWave], bolts);

            long[] hits = new long[bolts];
            long perBolt = total / bolts;
            long remainder = total - perBolt * bolts;
            for (int i = 0; i < bolts; i++)
            {
                if (i < blocked)
                {
                    hits[i] = 0;
                }
                else
                {
                    hits[i] = perBolt + (i == bolts - 1 ? remainder : 0);
                }
            }

            for (int i = 0; i < bolts; i++)
            {
                Hp -= hits[i];
                if (_lastStandActive && Hp * FullBp < HpMax * _lastStandThresholdBp)
                {
                    long heal = HpMax * _lastStandHealBp / FullBp;
                    Hp = Math.Min(HpMax, Math.Max(Hp, 0L) + heal);
                    _lastStandActive = false;
                }

                if (Hp <= 0)
                {
                    Hp = 0;
                    Finished = true;
                    Success = false;
                    break;
                }
            }

            if (!Finished)
            {
                Wave++;
                if (Wave > TotalWaves)
                {
                    Finished = true;
                    Success = true;
                }
                else if (drawNextOffer)
                {
                    Array.Clear(_turnCounts, 0, _turnCounts.Length);
                    DrawOffer();
                }
            }

            if (Finished && drawNextOffer)
            {
                _offer = Array.Empty<KiepCardRow>();
                _offerCardIndices = Array.Empty<int>();
                RecommendedIndex = -1;
            }

            return new KiepStrike
            {
                Hits = hits,
                Blocked = blocked,
                HpAfter = Hp,
                Finished = Finished,
                Success = Success,
                Wave = struckWave
            };
        }

        private void DrawOffer()
        {
            int cardCount = _cards.Count;
            int[] pool = new int[cardCount];
            int poolCount = 0;
            for (int i = 0; i < cardCount; i++)
            {
                if (IsCardEligible(i))
                {
                    pool[poolCount] = i;
                    poolCount++;
                }
            }

            int drawCount = Math.Min(OfferSize, poolCount);
            if (drawCount == 0)
            {
                _offer = Array.Empty<KiepCardRow>();
                _offerCardIndices = Array.Empty<int>();
                RecommendedIndex = -1;
                return;
            }

            int[] drawnIndices = new int[drawCount];
            bool hasSafe = false;
            for (int k = 0; k < drawCount; k++)
            {
                int pos = PickWeightedPoolPosition(pool, poolCount, onlySafe: false);
                int cardIdx = pool[pos];
                drawnIndices[k] = cardIdx;
                if (_cards[cardIdx].Kind == KiepCardKind.AnToan)
                {
                    hasSafe = true;
                }

                poolCount--;
                for (int j = pos; j < poolCount; j++)
                {
                    pool[j] = pool[j + 1];
                }
            }

            if (!hasSafe && poolCount > 0)
            {
                int safePos = PickWeightedPoolPosition(pool, poolCount, onlySafe: true);
                if (safePos >= 0)
                {
                    drawnIndices[drawCount - 1] = pool[safePos];
                }
            }

            _offer = new KiepCardRow[drawCount];
            _offerCardIndices = drawnIndices;
            for (int i = 0; i < drawCount; i++)
            {
                _offer[i] = _cards[drawnIndices[i]];
            }

            RecommendedIndex = ComputeRecommendedIndex();
        }

        private bool IsCardEligible(int cardIndex)
        {
            KiepCardRow card = _cards[cardIndex];
            if (card == null || card.TrongSo <= 0)
            {
                return false;
            }

            if (card.CanHoPhap && _hoPhap <= 0)
            {
                return false;
            }

            if (card.CamODot > 0 && card.CamODot == Wave)
            {
                return false;
            }

            switch (card.Limit)
            {
                case KiepLimit.MoiKiep:
                case KiepLimit.MoiCanhGioi:
                    if (_runCounts[cardIndex] >= card.LimitCount)
                    {
                        return false;
                    }

                    break;
                case KiepLimit.MoiLuot:
                    if (_turnCounts[cardIndex] >= card.LimitCount)
                    {
                        return false;
                    }

                    break;
            }

            if (card.Effects != null)
            {
                for (int i = 0; i < card.Effects.Length; i++)
                {
                    if (!_effects.TryGetValue(card.Effects[i], out KiepEffectRow ef))
                    {
                        continue;
                    }

                    if (Wave >= TotalWaves &&
                        string.Equals(ef.Loai, "KIEP_CHARGE_NEXT", StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }

                    if (!_row.TamMa &&
                        string.Equals(ef.MucTieu, "TAM_MA", StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private int PickWeightedPoolPosition(int[] pool, int poolCount, bool onlySafe)
        {
            int totalWeight = 0;
            for (int i = 0; i < poolCount; i++)
            {
                KiepCardRow card = _cards[pool[i]];
                if (onlySafe && card.Kind != KiepCardKind.AnToan)
                {
                    continue;
                }

                totalWeight += card.TrongSo;
            }

            if (totalWeight <= 0)
            {
                return -1;
            }

            int roll = _rng.NextInt(0, totalWeight);
            int acc = 0;
            for (int i = 0; i < poolCount; i++)
            {
                KiepCardRow card = _cards[pool[i]];
                if (onlySafe && card.Kind != KiepCardKind.AnToan)
                {
                    continue;
                }

                acc += card.TrongSo;
                if (roll < acc)
                {
                    return i;
                }
            }

            return -1;
        }

        private int ComputeRecommendedIndex()
        {
            if (_offer.Length == 0)
            {
                return -1;
            }

            // Gợi ý (TU_QUYET 14/12): thẻ cho máu dự tính cuối kiếp cao nhất, sét lấy giá trị giữa, không chọn thêm thẻ.
            // Máu dự tính được phép âm để khi thẻ nào cũng chết thì thẻ thiếu ít máu nhất vẫn thắng. Hòa lấy thẻ đứng trước.
            int bestIndex = 0;
            long bestHp = long.MinValue;
            for (int i = 0; i < _offer.Length; i++)
            {
                KiepRun sim = Clone();
                sim.ApplyCard(i, deterministic: true);
                long projected = sim.ProjectFinalHp();
                if (projected > bestHp)
                {
                    bestIndex = i;
                    bestHp = projected;
                }
            }

            return bestIndex;
        }

        /// <summary>Máu cuối kiếp nếu các đợt còn lại giáng với roll giữa, không dừng khi máu âm. Không đổi trạng thái.</summary>
        private long ProjectFinalHp()
        {
            long hp = Hp;
            bool lastStand = _lastStandActive;
            for (int wave = Wave; wave <= TotalWaves; wave++)
            {
                int bolts = GetBoltsForWave(wave);
                int unblocked = bolts - Math.Min(_waveBlocks[wave], bolts);
                long total = CalculateWaveTotal(wave, SimRollBp);
                long perBolt = total / bolts;
                for (int b = 0; b < unblocked; b++)
                {
                    hp -= perBolt;
                    if (lastStand && hp * FullBp < HpMax * _lastStandThresholdBp)
                    {
                        hp = Math.Min(HpMax, Math.Max(hp, 0L) + HpMax * _lastStandHealBp / FullBp);
                        lastStand = false;
                    }
                }
            }

            return hp;
        }

        private bool ApplyCard(int offerIndex, bool deterministic)
        {
            int cardIdx = _offerCardIndices[offerIndex];
            KiepCardRow card = _offer[offerIndex];
            _runCounts[cardIdx]++;
            _turnCounts[cardIdx]++;

            int activeChargeBp = _chargeBp;
            _chargeBp = 0;
            long hpBeforePick = Hp;
            bool rerolled = false;

            if (card.Effects != null)
            {
                for (int i = 0; i < card.Effects.Length; i++)
                {
                    if (!_effects.TryGetValue(card.Effects[i], out KiepEffectRow ef))
                    {
                        continue;
                    }

                    if (ApplyEffect(ef, activeChargeBp, hpBeforePick, deterministic))
                    {
                        rerolled = true;
                    }
                }
            }

            return rerolled;
        }

        private bool ApplyEffect(KiepEffectRow ef, int chargeBp, long hpBeforePick, bool deterministic)
        {
            if (string.IsNullOrEmpty(ef.Loai))
            {
                return false;
            }

            int value = ScaleByCharge(ef.GiaTri, chargeBp);
            switch (ef.Loai.ToUpperInvariant())
            {
                case "HEAL_MAXHP":
                    ApplyHealMaxHp(ef, value, hpBeforePick);
                    return false;
                case "KIEP_BLOCK_BOLT":
                    ApplyBlockBolt(ef, value);
                    return false;
                case "STAT_MOD":
                    ApplyStatMod(ef, value);
                    return false;
                case "KIEP_HOPHAP_DMG_DOWN":
                    ApplyHoPhapDmgDown(ef, value);
                    return false;
                case "KIEP_CHARGE_NEXT":
                    ApplyChargeNext(value);
                    return false;
                case "KIEP_HP_COST_MAX":
                    ApplyHpCostMax(value);
                    return false;
                case "KIEP_HP_COST_CUR":
                    ApplyHpCostCur(value);
                    return false;
                case "KIEP_REROLL":
                    return true;
                case "KIEP_WAVE_DMG_MOD":
                    ApplyWaveDmgMod(ef, value);
                    return false;
                case "KIEP_PERMA_HPMAX":
                    ApplyPermaHpMax(value);
                    return false;
                case "KIEP_LAST_STAND":
                    ApplyLastStand(ef, value);
                    return false;
                case "KIEP_GAMBLE":
                    ApplyGamble(ef, value, deterministic);
                    return false;
                default:
                    return false;
            }
        }

        private void ApplyHealMaxHp(KiepEffectRow ef, int value, long hpBeforePick)
        {
            if (!CheckHpCondition(ef.DieuKien, ef.DieuKienThamSo, hpBeforePick))
            {
                return;
            }

            long heal = HpMax * value / FullBp;
            Hp = Math.Min(HpMax, Hp + heal);
        }

        private bool CheckHpCondition(string condition, int paramBp, long hpSnapshot)
        {
            if (string.IsNullOrEmpty(condition))
            {
                return true;
            }

            if (string.Equals(condition, "HP_BELOW", StringComparison.OrdinalIgnoreCase))
            {
                return hpSnapshot * FullBp < HpMax * paramBp;
            }

            if (string.Equals(condition, "HP_NOT_BELOW", StringComparison.OrdinalIgnoreCase))
            {
                return hpSnapshot * FullBp >= HpMax * paramBp;
            }

            return true;
        }

        private void ApplyBlockBolt(KiepEffectRow ef, int value)
        {
            GetTargetWaveRange(ef, out int startWave, out int endWave);
            for (int w = startWave; w <= endWave; w++)
            {
                if (w >= 1)
                {
                    _waveBlocks[w] += value;
                }
            }
        }

        private void ApplyStatMod(KiepEffectRow ef, int value)
        {
            // Soát #9: thẻ +DEF đổi sang giảm % sát thương sét; mục tiêu TAM_MA bỏ qua tới khi có đợt Tâm Ma.
            if (!string.Equals(ef.MucTieu, "SELF", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (!string.Equals(ef.ChiSo, "DEF", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            GetTargetWaveRange(ef, out int startWave, out int endWave);
            for (int w = startWave; w <= endWave; w++)
            {
                if (w >= 1)
                {
                    _waveReduceBp[w] += value;
                }
            }
        }

        private void ApplyHoPhapDmgDown(KiepEffectRow ef, int value)
        {
            int count = ef.SoLan > 0 ? Math.Min(_hoPhap, ef.SoLan) : _hoPhap;
            int reduce = value * count;
            if (reduce <= 0)
            {
                return;
            }

            GetTargetWaveRange(ef, out int startWave, out int endWave);
            for (int w = startWave; w <= endWave; w++)
            {
                if (w >= 1)
                {
                    _waveReduceBp[w] += reduce;
                }
            }
        }

        private void ApplyChargeNext(int value)
        {
            _chargeBp = value;
        }

        private void ApplyHpCostMax(int value)
        {
            long cost = HpMax * value / FullBp;
            Hp = Math.Max(1L, Hp - cost);
        }

        private void ApplyHpCostCur(int value)
        {
            long cost = Hp * value / FullBp;
            Hp = Math.Max(1L, Hp - cost);
        }

        private void ApplyWaveDmgMod(KiepEffectRow ef, int value)
        {
            GetTargetWaveRange(ef, out int startWave, out int endWave);
            for (int w = startWave; w <= endWave; w++)
            {
                if (w >= 1)
                {
                    _waveModBp[w] += value;
                }
            }
        }

        private void ApplyPermaHpMax(int value)
        {
            PermaHpMaxBp += value;
        }

        private void ApplyLastStand(KiepEffectRow ef, int value)
        {
            _lastStandActive = true;
            _lastStandThresholdBp = ef.DieuKienThamSo;
            _lastStandHealBp = value;
        }

        private void ApplyGamble(KiepEffectRow ef, int value, bool deterministic)
        {
            if (deterministic)
            {
                return;
            }

            int delta = _rng.NextInt(0, FullBp) < ef.TiLeBp ? -value : value;
            GetTargetWaveRange(ef, out int startWave, out int endWave);
            for (int w = startWave; w <= endWave; w++)
            {
                if (w >= 1)
                {
                    _waveModBp[w] += delta;
                }
            }
        }

        private void GetTargetWaveRange(KiepEffectRow ef, out int startWave, out int endWave)
        {
            startWave = Wave + ef.TreDot;
            endWave = ef.SoDot <= 0 ? TotalWaves : Math.Min(TotalWaves, startWave + ef.SoDot - 1);
        }

        private static int ScaleByCharge(int value, int chargeBp)
        {
            return chargeBp > 0 ? (int)((long)value * chargeBp / FullBp) : value;
        }

        private string BuildPickLog(KiepCardRow card)
        {
            var sb = new StringBuilder();
            sb.Append("Chọn ").Append(card.Ten).Append(" trước đợt sét ").Append(Wave).Append(": ");
            bool first = true;
            if (card.Effects != null)
            {
                for (int i = 0; i < card.Effects.Length; i++)
                {
                    if (!_effects.TryGetValue(card.Effects[i], out KiepEffectRow ef) || string.IsNullOrEmpty(ef.MoTa))
                    {
                        continue;
                    }

                    if (!first)
                    {
                        sb.Append("; ");
                    }

                    sb.Append(ef.MoTa);
                    first = false;
                }
            }

            return sb.ToString();
        }

        private static string FormatBpPercent(int bp)
        {
            int whole = bp / 100;
            int frac = bp % 100;
            if (frac == 0)
            {
                return $"{whole}%";
            }

            if (frac % 10 == 0)
            {
                return $"{whole},{frac / 10}%";
            }

            return $"{whole},{frac:00}%";
        }
    }
}
