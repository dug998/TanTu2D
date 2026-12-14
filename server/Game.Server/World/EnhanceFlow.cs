using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Logging;
using Game.Shared.Cultivation;
using Game.Shared.Item;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;

namespace Game.Server.World
{
    /// <summary>
    /// Luồng cường hóa trang bị +1..+16 trên server (file 04 §3.1–3.3, §3.7, §15).
    /// Chỉ gọi trên luồng game.
    /// </summary>
    public static class EnhanceFlow
    {
        /// <summary>Khóa bấm liên tục giữa 2 lần cường hóa (file 04 §3.7).</summary>
        public const int CooldownMs = 500;

        private const string Tag = "CUONG_HOA";
        private const string FuncUpgrade = "UPGRADE";
        private const string CucPhamLtItemId = "MAT_CUCPHAM_LT";

        private static readonly object _fallbackRngLock = new object();
        private static readonly XorShiftRandom _fallbackRng = new XorShiftRandom(1987654321u);

        /// <summary>ENHANCE: kiểm NPC UPGRADE, mốc mở khóa, đá + cực phẩm linh thạch + phí, quay kết quả và gửi cập nhật.</summary>
        public static string Enhance(
            StaticData data,
            PlayerEntity player,
            long uid,
            string[] charms,
            IRandom rng,
            long nowMs,
            out EnhanceOk ok)
        {
            ok = null;
            if (data == null || player == null)
            {
                return ErrorCode.KhongHopLe;
            }

            if (player.IsDead)
            {
                return ErrorCode.DangChet;
            }

            if (player.Kiep != null)
            {
                return ErrorCode.KiepDangDien;
            }

            if (nowMs < player.NextEnhanceMs)
            {
                return ErrorCode.DangHoiChieu;
            }

            if (!IsNearUpgradeNpc(data, player))
            {
                return ErrorCode.XaNpc;
            }

            ItemInstance item = player.Bag.Find(uid);
            if (item == null)
            {
                return ErrorCode.KhongCoVatPham;
            }

            if (!item.IsEquip || (item.Loc != ItemLocation.Tui && item.Loc != ItemLocation.Mac))
            {
                return ErrorCode.KhongHopLe;
            }

            int targetLevel = item.Enhance + 1;
            if (targetLevel > EnhanceRules.MaxLevel)
            {
                return ErrorCode.DaToiDa;
            }

            int tang = data.Cultivation.TryGetLevel(player.Level, out LevelRow levelRow) ? levelRow.Tang : 0;
            if (!EnhanceRules.IsUnlocked(targetLevel, player.RealmIndex, tang))
            {
                return ErrorCode.ChuaMo;
            }

            if (!data.Items.Tables.TryGetEnhance(targetLevel, out EnhanceRow row))
            {
                return ErrorCode.KhongHopLe;
            }

            string stoneId = EnhanceRules.StoneId(row);
            if (player.Bag.CountOf(stoneId) < 1)
            {
                return ErrorCode.ThieuDa;
            }

            if (row.CucPhamLinhThach > 0 && player.Bag.CountOf(CucPhamLtItemId) < row.CucPhamLinhThach)
            {
                return ErrorCode.ThieuDa;
            }

            long fee = EnhanceRules.Fee(data.Items.Tables, row, item.Bac);
            long nextFree = player.Lt;
            long nextLocked = player.LtKhoa;
            if (!CurrencyRules.TrySpendLinhThach(ref nextFree, ref nextLocked, fee))
            {
                return ErrorCode.ThieuTien;
            }

            // Bùa hỗ trợ chưa có trong item.csv: bỏ qua danh sách charms nếu client gửi lên.
            var changed = new List<ItemInstance>(4);
            var removed = new List<long>(2);
            player.Bag.Consume(stoneId, 1, changed, removed);
            if (row.CucPhamLinhThach > 0)
            {
                player.Bag.Consume(CucPhamLtItemId, row.CucPhamLinhThach, changed, removed);
            }

            long spentFree = player.Lt - nextFree;
            long spentLocked = player.LtKhoa - nextLocked;
            player.Lt = nextFree;
            player.LtKhoa = nextLocked;

            int beforeLevel = item.Enhance;
            EnhanceOutcome outcome = RollSafe(rng ?? player.Map?.Random, row, beforeLevel, item.EnhanceAccumBp);
            item.Enhance = outcome.NewLevel;
            item.EnhanceAccumBp = outcome.NewAccumBp;
            player.NextEnhanceMs = nowMs + CooldownMs;
            player.ItemsDirty = true;

            changed.Add(item);
            PlayerItems.SendInvDelta(player, changed, removed);
            if (fee > 0L)
            {
                PlayerItems.SendCurrency(player);
            }

            if (item.Loc == ItemLocation.Mac)
            {
                PlayerItems.RefreshStatsAfterEquipChange(data, player, nowMs);
            }

            string charmLog = charms != null && charms.Length > 0 ? string.Join(",", charms) : "-";
            ServerLog.Info(Tag,
                $"{player.Name} (#{player.Id}) cường hóa {item.ItemId} ({item.EqSlot}, uid={item.Uid}) " +
                $"+{beforeLevel}→+{targetLevel}: tỉ lệ {outcome.RateBp}bp, bùa [{charmLog}] → " +
                $"{(outcome.Success ? "THÀNH CÔNG" : "thất bại")} (mức mới +{outcome.NewLevel}, tích lũy {outcome.NewAccumBp}bp, " +
                $"đá {stoneId} x1{(row.CucPhamLinhThach > 0 ? $"+{CucPhamLtItemId} x{row.CucPhamLinhThach}" : "")}, " +
                $"phí {fee} LT [khóa -{spentLocked}, thường -{spentFree}])");

            ok = new EnhanceOk
            {
                Uid = item.Uid,
                Success = outcome.Success,
                Level = (byte)outcome.NewLevel,
                AccumBp = outcome.NewAccumBp,
                RateBp = outcome.RateBp,
                FeePaid = fee
            };
            return null;
        }

        private static bool IsNearUpgradeNpc(StaticData data, PlayerEntity player)
        {
            if (player.Map == null)
            {
                return false;
            }

            IReadOnlyList<NpcDef> npcs = data.Items.NpcsOf(player.Map.Def.Id);
            for (int i = 0; i < npcs.Count; i++)
            {
                NpcDef npc = npcs[i];
                if (!npc.HasFunction(FuncUpgrade))
                {
                    continue;
                }

                float npcX = player.Map.Def.CsvToWorldX(npc.X);
                float npcY = player.Map.Def.CsvToWorldY(npc.Y);
                if (player.DistanceTo(npcX, npcY) <= PlayerItems.NpcInteractRange)
                {
                    return true;
                }
            }

            return false;
        }

        private static EnhanceOutcome RollSafe(IRandom rng, EnhanceRow row, int currentLevel, int accumBp)
        {
            if (rng != null)
            {
                return EnhanceRules.Roll(rng, row, currentLevel, accumBp, 0);
            }

            lock (_fallbackRngLock)
            {
                return EnhanceRules.Roll(_fallbackRng, row, currentLevel, accumBp, 0);
            }
        }
    }
}
