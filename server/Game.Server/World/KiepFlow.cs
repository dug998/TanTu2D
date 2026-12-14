using System;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Logging;
using Game.Server.Net;
using Game.Server.Rng;
using Game.Shared.Cultivation;
using Game.Shared.Kiep;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;

namespace Game.Server.World
{
    /// <summary>
    /// Độ Thiên Kiếp trên server (file 02 §3, file 33 §4): dự báo, bắt đầu, chọn thẻ, giáng sét theo nhịp, kết quả.
    /// Luật thuần ở <see cref="KiepRun"/>; lớp này lo thời gian, gói tin, log. Chỉ gọi trên luồng game.
    /// </summary>
    public static class KiepFlow
    {
        private const string Tag = "THIEN_KIEP";
        private const string RngSystem = "THIEN_KIEP";

        /// <summary>Số lần mô phỏng cho "Khả năng vượt kiếp" (file 02 §3.6).</summary>
        private const int PreviewRuns = 500;

        /// <summary>Mỗi tia cách nhau 600 ms (file 33 §4.1).</summary>
        private const int BoltIntervalMs = 600;

        /// <summary>Thời gian nghỉ sau tia cuối trước khi phát thẻ đợt kế, để client diễn xong sét.</summary>
        private const int AfterBoltsMs = 1000;

        private const int MsPerSecond = 1000;

        /// <summary>Nơi được độ kiếp (file 02 §3.8): thôn, thành, tông môn. Linh mạch / động phủ làm khi có hệ đó.</summary>
        private static readonly HashSet<string> SafeMapKinds = new HashSet<string> { "THON", "THANH", "TONG" };

        /// <summary>KIEP_PREVIEW. Trả mã lỗi, null = được.</summary>
        public static string Preview(StaticData data, PlayerEntity player, RngService rng, out KiepPreviewOk preview)
        {
            preview = null;
            string error = Validate(data, player, out KiepRow row);
            if (error != null)
            {
                return error;
            }

            var sim = new XorShiftRandom((uint)rng.Range(RngSystem, 1, int.MaxValue));
            string danId = ResolveDanId(data, row);
            bool duDan = string.IsNullOrEmpty(danId) || player.Bag.CountOf(danId) >= 1;
            preview = new KiepPreviewOk
            {
                DuDan = duDan,
                KhaNangBp = KiepSimulator.EstimateSuccessBp(BuildSetup(data, player, row), PreviewRuns, sim),
                HoTro = Array.Empty<string>(),
                DanId = danId,
                SoDot = (byte)row.SoDot,
                KhangLoiBp = CultivationRules.GetKiepKinhNghiemBp(player.Record.Cultivation)
            };
            return null;
        }

        /// <summary>KIEP_START: mở phiên, gửi KIEP_WAVE đợt 1. Trả mã lỗi, null = được.</summary>
        public static string Start(StaticData data, PlayerEntity player, RngService rng, long nowMs)
        {
            string error = Validate(data, player, out KiepRow row);
            if (error != null)
            {
                return error;
            }

            string danId = ResolveDanId(data, row);
            if (!string.IsNullOrEmpty(danId))
            {
                if (player.Bag.CountOf(danId) < 1)
                {
                    return ErrorCode.ThieuDan;
                }

                PlayerItems.TakeItem(data, player, danId, 1, "DO_KIEP");
            }

            player.Dir = MoveDir.Stop;
            player.MoveDirty = true;
            uint seed = (uint)rng.Range(RngSystem, 1, int.MaxValue);
            var run = new KiepRun(BuildSetup(data, player, row), new XorShiftRandom(seed));
            player.Kiep = new KiepSession(run, row, seed);
            ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) bắt đầu độ kiếp → {row.DenRealm} ở {player.Map?.Def.Id}: " +
                                $"đan {(string.IsNullOrEmpty(danId) ? "-" : danId)}, HP {player.Hp}/{player.HpMax}, kháng lôi {CultivationRules.GetKiepKinhNghiemBp(player.Record.Cultivation)}bp, seed {seed}");
            SendWave(player, nowMs);
            return null;
        }

        /// <summary>KIEP_PICK. Sai đợt / sai chỉ số / không chờ chọn thì bỏ qua (file 33 §4.4). Trả true khi nhận.</summary>
        public static bool Pick(PlayerEntity player, int wave, int cardIndex, long nowMs)
        {
            KiepSession session = player.Kiep;
            if (session == null || !session.WaitingPick || session.Run.Wave != wave
                || cardIndex < 0 || cardIndex >= session.Run.Offer.Count)
            {
                return false;
            }

            ApplyPick(player, cardIndex, nowMs);
            return true;
        }

        /// <summary>Nhịp game: hết 15 giây thì chọn Gợi ý; hết giờ diễn sét thì phát đợt kế hoặc chốt kết quả.</summary>
        public static void Tick(StaticData data, PlayerEntity player, long nowMs)
        {
            KiepSession session = player.Kiep;
            if (session == null)
            {
                return;
            }

            if (session.WaitingPick)
            {
                if (nowMs >= session.DeadlineMs)
                {
                    ApplyPick(player, session.Run.RecommendedIndex, nowMs);
                }

                return;
            }

            if (nowMs < session.NextStepMs)
            {
                return;
            }

            if (session.Run.Finished)
            {
                Complete(data, player, nowMs, true);
            }
            else
            {
                SendWave(player, nowMs);
            }
        }

        /// <summary>Rời game giữa kiếp: chạy nốt bằng thẻ Gợi ý tới hết, kết quả tính bình thường (file 02 §3.7, Q102).</summary>
        public static void FinishNow(StaticData data, PlayerEntity player, long nowMs)
        {
            KiepSession session = player.Kiep;
            if (session == null)
            {
                return;
            }

            KiepRun run = session.Run;
            while (!run.Finished)
            {
                if (run.RecommendedIndex >= 0 && run.Pick(run.RecommendedIndex).Rerolled)
                {
                    continue;
                }

                run.Strike();
            }

            player.Hp = run.Hp;
            Complete(data, player, nowMs, false);
        }

        private static string Validate(StaticData data, PlayerEntity player, out KiepRow row)
        {
            row = null;
            CultivationState state = player.Record.Cultivation;
            if (player.Kiep != null)
            {
                return ErrorCode.KiepDangDien;
            }

            if (player.IsDead)
            {
                return ErrorCode.DangChet;
            }

            if (!CultivationRules.CanDoKiep(data.Cultivation, state)
                || !data.Cultivation.TryGetLevel(state.Level + 1, out LevelRow next)
                || !data.Kiep.TryGetRow(next.RealmId, out row))
            {
                return ErrorCode.KhongHopLe;
            }

            // Chưa có mã SAI_NOI trong error_code.csv: dùng KHONG_HOP_LE, client ghi rõ nơi được độ kiếp (TU_QUYET 14/12).
            return player.Map != null && SafeMapKinds.Contains(player.Map.Def.Loai) ? null : ErrorCode.KhongHopLe;
        }

        private static string ResolveDanId(StaticData data, KiepRow row)
        {
            if (data.TryGetRealmDanDotPha(row.DenRealm, out string realmDan) && !string.IsNullOrEmpty(realmDan))
            {
                return realmDan;
            }

            return row.DanId ?? "";
        }

        private static KiepSetup BuildSetup(StaticData data, PlayerEntity player, KiepRow row)
        {
            return new KiepSetup
            {
                Row = row,
                Cards = data.Kiep.Cards,
                Effects = data.Kiep.Effects,
                // v10: sét theo máu gốc của chính người chơi (file 47 §1); chưa có trang bị nên = HP tối đa theo cấp.
                HpGoc = player.Stats.Hp,
                Hp = player.Hp,
                HpMax = player.HpMax,
                KhangLoiBp = CultivationRules.GetKiepKinhNghiemBp(player.Record.Cultivation),
                HoPhap = 0
            };
        }

        private static void SendWave(PlayerEntity player, long nowMs)
        {
            KiepSession session = player.Kiep;
            KiepRun run = session.Run;
            KiepDamageRange range = run.GetDamageRange();
            var cards = new KiepCardOffer[run.Offer.Count];
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i] = new KiepCardOffer { CardId = run.Offer[i].Id, Recommended = i == run.RecommendedIndex };
            }

            int deadlineMs = session.Row.GiayChonThe * MsPerSecond;
            session.WaitingPick = true;
            session.DeadlineMs = nowMs + deadlineMs;
            var effects = new List<string>(run.DescribeActive());
            player.Session.Send(Op.KiepWave, 0, new KiepWave
            {
                Wave = (byte)run.Wave,
                Hp = run.Hp,
                HpMax = run.HpMax,
                DmgMin = range.Min,
                DmgMax = range.Max,
                Danger = run.GetDanger(),
                Cards = cards,
                DeadlineMs = deadlineMs,
                Effects = effects.ToArray(),
                TotalWaves = (byte)run.TotalWaves,
                Bolts = (byte)run.BoltsThisWave
            });
        }

        private static void ApplyPick(PlayerEntity player, int cardIndex, long nowMs)
        {
            KiepSession session = player.Kiep;
            KiepRun run = session.Run;
            string cardId = cardIndex >= 0 ? run.Offer[cardIndex].Id : "-";
            string log = session.PendingLog;
            if (cardIndex >= 0)
            {
                KiepPickOutcome outcome = run.Pick(cardIndex);
                log = log.Length > 0 ? $"{log}\n{outcome.Log}" : outcome.Log;
                if (outcome.Rerolled)
                {
                    session.PendingLog = log;
                    ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) đợt {run.Wave}: {cardId} rút lại thẻ");
                    SendWave(player, nowMs);
                    return;
                }
            }

            session.PendingLog = "";
            KiepStrike strike = run.Strike();
            session.WaitingPick = false;
            session.NextStepMs = nowMs + strike.Hits.Length * BoltIntervalMs + AfterBoltsMs;
            long lost = player.Hp - strike.HpAfter;
            player.Hp = strike.HpAfter;
            ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) đợt {strike.Wave}: thẻ {cardId}, tia [{string.Join(",", strike.Hits)}], " +
                                $"chặn {strike.Blocked}, HP còn {strike.HpAfter}/{run.HpMax}");
            player.Session.Send(Op.KiepResult, 0, new KiepResult
            {
                Wave = (byte)strike.Wave,
                Hits = strike.Hits,
                HpAfter = strike.HpAfter,
                Log = log,
                Finished = strike.Finished,
                Success = strike.Success,
                Blocked = (byte)strike.Blocked
            });

            // Người xung quanh thấy thanh máu tụt theo sét.
            if (lost != 0 && player.Map != null)
            {
                player.Map.Broadcast(PacketCodec.Encode(Op.Damage, 0, nowMs, new DamageMsg
                {
                    SrcId = player.Id,
                    DstId = player.Id,
                    Value = Math.Abs(lost),
                    Kind = lost > 0 ? DamageKind.Thuong : DamageKind.Hoi,
                    HpAfter = player.Hp
                }));
            }
        }

        private static void Complete(StaticData data, PlayerEntity player, long nowMs, bool online)
        {
            KiepRun run = player.Kiep.Run;
            player.Kiep = null;
            bool success = run.Success;
            ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) kết thúc độ kiếp: {(success ? "THÀNH CÔNG" : "thất bại")}, " +
                                $"HP {run.Hp}/{run.HpMax}, HP tối đa vĩnh viễn +{(success ? run.PermaHpMaxBp : 0)}bp (chưa áp – TU_QUYET 14/12)");
            if (!online)
            {
                // Đang rời game: chỉ cập nhật tu vi để lưu, không gửi gói.
                CultivationRules.ResolveDoKiep(data.Cultivation, player.Record.Cultivation, success);
                player.SaveDirty = true;
                return;
            }

            PlayerProgress.ResolveDoKiep(data, player, success);
            if (!success && player.Map != null)
            {
                player.Map.KillByKiep(player, nowMs);
            }
        }
    }
}
