using System;
using Game.Server.Data;
using Game.Server.Logging;
using Game.Server.Net;
using Game.Server.Rng;
using Game.Shared.Combat;
using Game.Shared.Cultivation;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    /// <summary>
    /// Tu vi, lên tầng, phá bình cảnh của người chơi trên server (file 02 §2). Luật thuần ở <see cref="CultivationRules"/>;
    /// lớp này áp chỉ số, hồi đầy, gửi gói, ghi log. Chỉ gọi trên luồng game.
    /// </summary>
    public static class PlayerProgress
    {
        private const string Tag = "CANH_GIOI";
        private const string RngSystem = "PHA_CHUONG";

        /// <summary>Đặt lại chỉ số theo cấp (vào game, lên tầng, GM đổi cấp). HP không quá HP tối đa.</summary>
        public static void ApplyLevelStats(StaticData data, PlayerEntity player)
        {
            int level = player.Record.Level;
            StatBlock stats = StatCalculator.CalculateBaseStats(level);
            player.Stats = stats;
            player.Level = level;
            player.HpMax = stats.Hp;
            if (data.TryGetLevel(level, out LevelStats row))
            {
                player.RealmIndex = row.RealmIndex;
                player.RealmId = row.RealmId;
            }

            if (player.Hp > player.HpMax)
            {
                player.Hp = player.HpMax;
            }
        }

        /// <summary>Cộng tu vi (giết quái, nhiệm vụ, GM). Lên tầng thì hồi đầy và báo cho người chơi.</summary>
        public static void GainTuVi(StaticData data, PlayerEntity player, long amount, string source)
        {
            if (amount <= 0)
            {
                return;
            }

            int before = player.Record.Level;
            TuViGain gain = CultivationRules.AddTuVi(data.Cultivation, player.Record.Cultivation, amount);
            player.SaveDirty = true;
            if (gain.LevelsGained > 0)
            {
                OnLevelUp(data, player, before);
            }

            if (gain.Overflow > 0)
            {
                ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) tràn {gain.Overflow} tu vi từ {source}");
            }

            SendCultivation(data, player, gain.Overflow);
        }

        public static void SendCultivation(StaticData data, PlayerEntity player, long overflow)
        {
            CultivationState state = player.Record.Cultivation;
            player.Session.Send(Op.CultivationUpdate, 0, new CultivationUpdate
            {
                Level = (byte)state.Level,
                TuVi = state.TuVi,
                TichTru = state.TichTru,
                Block = data.Cultivation.BlockAt(state.Level),
                TuViCan = Math.Max(0, data.Cultivation.NeedToNext(state.Level)),
                RealmId = player.RealmId,
                TichLuyBp = state.PhaChuongTichLuyBp,
                Tran = overflow
            });
        }

        /// <summary>PHACHUONG_PREVIEW. Trả mã lỗi, null = được.</summary>
        public static string PreviewPhaChuong(StaticData data, PlayerEntity player, out PhaChuongPreviewOk preview)
        {
            preview = null;
            if (!CultivationRules.CanPhaChuong(data.Cultivation, player.Record.Cultivation))
            {
                return ErrorCode.KhongHopLe;
            }

            PhaChuongChance chance = CultivationRules.GetPhaChuongChance(data.Cultivation, player.Record.Cultivation, 0);
            preview = new PhaChuongPreviewOk
            {
                TiLeGocBp = chance.BaseBp,
                CacDong = chance.TichLuyBp > 0
                    ? new[] { new PhaChuongLine { Ten = PhaChuongLine.TichLuy, Bp = chance.TichLuyBp } }
                    : Array.Empty<PhaChuongLine>(),
                TiLeCuoiBp = chance.FinalBp
            };
            return null;
        }

        /// <summary>PHACHUONG_DO: quay tỉ lệ, áp kết quả, ghi log. Trả mã lỗi, null = được.</summary>
        public static string DoPhaChuong(StaticData data, PlayerEntity player, RngService rng, out PhaChuongDoOk result)
        {
            result = null;
            CultivationState state = player.Record.Cultivation;
            if (player.IsDead || !CultivationRules.CanPhaChuong(data.Cultivation, state))
            {
                return player.IsDead ? ErrorCode.DangChet : ErrorCode.KhongHopLe;
            }

            // Chưa có túi đồ (M3): chưa trừ Phá Chướng Đan, chưa cộng Ngưng Khí Đan / linh mạch (TU_QUYET 14/12).
            PhaChuongChance chance = CultivationRules.GetPhaChuongChance(data.Cultivation, state, 0);
            int before = state.Level;
            bool success = rng.Roll(RngSystem, chance.FinalBp, $"{player.Id}:{before}");
            int gained = CultivationRules.ResolvePhaChuong(data.Cultivation, state, success);
            player.SaveDirty = true;
            ServerLog.Info(Tag, $"phá chướng {player.Name} (#{player.Id}) cấp {before} {player.RealmId}: tỉ lệ {chance.FinalBp}bp " +
                                $"(gốc {chance.BaseBp}, tích lũy {chance.TichLuyBp}) → {(success ? "THÀNH CÔNG" : "thất bại")}, cấp {state.Level}");
            if (gained > 0)
            {
                OnLevelUp(data, player, before);
            }

            SendCultivation(data, player, 0);
            result = new PhaChuongDoOk { ThanhCong = success, Level = (byte)state.Level, TichLuyBp = state.PhaChuongTichLuyBp };
            return null;
        }

        /// <summary>Áp kết quả độ kiếp lên tu vi (file 02 §3.7): thành công lên cảnh giới mới + hồi đầy, thất bại thanh còn 70%.</summary>
        public static void ResolveDoKiep(StaticData data, PlayerEntity player, bool success)
        {
            CultivationState state = player.Record.Cultivation;
            int before = state.Level;
            int gained = CultivationRules.ResolveDoKiep(data.Cultivation, state, success);
            player.SaveDirty = true;
            ServerLog.Info(Tag, $"độ kiếp {player.Name} (#{player.Id}) cấp {before}: {(success ? "THÀNH CÔNG" : "thất bại")}, " +
                                $"cấp {state.Level}, kinh nghiệm độ kiếp {state.KiepThatBai} lần");
            if (gained > 0)
            {
                OnLevelUp(data, player, before);
            }

            SendCultivation(data, player, 0);
        }

        /// <summary>Lên tầng: chỉ số mới, hồi đầy HP (file 02 §2). Gửi lại hình của mình để client có HP tối đa mới.</summary>
        private static void OnLevelUp(StaticData data, PlayerEntity player, int fromLevel)
        {
            ApplyLevelStats(data, player);
            long healed = player.HpMax - player.Hp;
            player.Hp = player.HpMax;
            ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) lên cấp {fromLevel} → {player.Level} ({player.RealmId})");
            player.Session.Send(Op.EntitySpawn, 0, new EntitySpawn { Entity = player.ToView() });
            if (healed > 0 && player.Map != null)
            {
                player.Map.Broadcast(PacketCodec.Encode(Op.Damage, 0, ClientSession.NowMs(), new DamageMsg
                {
                    SrcId = player.Id,
                    DstId = player.Id,
                    Value = healed,
                    Kind = DamageKind.Hoi,
                    HpAfter = player.Hp
                }));
            }
        }
    }
}
