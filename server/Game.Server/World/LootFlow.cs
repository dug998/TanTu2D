using System;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Logging;
using Game.Shared.Item;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    /// <summary>
    /// Luồng rơi đồ từ quái, hết hạn trên mặt đất và nhặt đồ (file 06 §6.1, §6.4).
    /// Chỉ gọi trên luồng game; không giữ trạng thái dùng chung giữa các bản đồ.
    /// </summary>
    public static class LootFlow
    {
        /// <summary>Thời gian đầu chỉ người hạ quái được nhặt (ms).</summary>
        public const long OwnerLockMs = 15000; // file 06 §6.4

        /// <summary>Thời gian vật phẩm tồn tại trên mặt đất trước khi biến mất (ms).</summary>
        public const long GroundExpireMs = 60000; // file 06 §6.4

        /// <summary>Khoảng cách nhặt vật phẩm tối đa (ô).</summary>
        public const float PickRange = 2f;

        /// <summary>Bán kính lệch vị trí rơi quanh điểm quái chết (ô).</summary>
        public const float DropScatterRadius = 0.8f;

        private const string Tag = "ROI_DO";

        // Mã tiền tệ trong drop_pool (CUR_LT_KHOA, CUR_LN_KHOA): cộng thẳng cho người hạ, không nằm đất.
        private const string CurrencyPrefix = "CUR_";
        private const string LockedLinhThachId = "CUR_LT_KHOA";

        /// <summary>Chuẩn hóa hạng quái sang khóa cột loai_quai của bảng drop_map.</summary>
        public static string NormalizeRank(string rank)
        {
            if (string.IsNullOrWhiteSpace(rank))
            {
                return "THUONG";
            }

            string normalized = rank.Trim().ToUpperInvariant();
            switch (normalized)
            {
                case "TINH_ANH":
                    return "TINHANH";
                case "THU_LINH":
                    return "THULINH";
                default:
                    return normalized;
            }
        }

        /// <summary>Xử lý linh thạch và bảng rơi đồ khi người chơi <paramref name="killer"/> hạ gục <paramref name="mob"/>.</summary>
        public static void DropOnMobKilled(MapInstance map, StaticData data, MobEntity mob, PlayerEntity killer, long nowMs)
        {
            if (map == null || data == null || mob == null || killer == null)
            {
                return;
            }

            if (mob.Def.LtTb > 0L)
            {
                long totalLt = DropRoller.RollLinhThach(map.Random, mob.Def.LtTb);
                if (totalLt > 0L)
                {
                    DropRoller.SplitLocked(totalLt, out long free, out long locked);
                    PlayerItems.GiveLinhThach(data, killer, free, locked, mob.Def.Id);
                }
            }

            string loaiQuai = NormalizeRank(mob.Rank);
            if (!data.Items.TryGetDropPool(map.Def.Id, loaiQuai, out string poolId))
            {
                return;
            }

            IReadOnlyList<DropRow> poolRows = data.Items.DropRows(poolId);
            if (poolRows == null || poolRows.Count == 0)
            {
                return;
            }

            IList<DropRow> rowsList = poolRows as IList<DropRow> ?? new List<DropRow>(poolRows);
            var rolled = new List<KeyValuePair<string, int>>();
            int dropBonusBp = killer.Equip != null ? killer.Equip.Drop : 0;
            DropRoller.Roll(map.Random, rowsList, dropBonusBp, rolled);
            if (rolled.Count == 0)
            {
                return;
            }

            var spawned = new List<GroundItem>(rolled.Count);
            for (int i = 0; i < rolled.Count; i++)
            {
                string itemId = rolled[i].Key;
                int qty = rolled[i].Value;
                if (string.IsNullOrEmpty(itemId) || qty <= 0)
                {
                    continue;
                }

                if (itemId.StartsWith(CurrencyPrefix, StringComparison.Ordinal))
                {
                    GiveDroppedCurrency(data, killer, itemId, qty, mob.Def.Id);
                    continue;
                }

                if (PlayerItems.TryParseEquipSpec(itemId, out int bac, out int pham, out string fixedSlot))
                {
                    for (int k = 0; k < qty; k++)
                    {
                        ItemInstance equip = EquipGenerator.Generate(data.Items.Tables, map.Random, bac, pham, fixedSlot);
                        PickDropPosition(map, mob.X, mob.Y, out float dropX, out float dropY);
                        var drop = new LootDrop
                        {
                            GroundId = map.NextGroundId(),
                            ItemId = equip.ItemId,
                            Qty = 1,
                            Pham = (byte)Math.Clamp(equip.Pham, 0, byte.MaxValue),
                            Quality = (byte)Math.Clamp(equip.Quality, 0, byte.MaxValue),
                            EquipInstance = equip,
                            X = dropX,
                            Y = dropY,
                            OwnerId = killer.Id,
                            OwnerUntilMs = nowMs + OwnerLockMs,
                            ExpireMs = nowMs + GroundExpireMs
                        };
                        map.AddLoot(drop);
                        spawned.Add(drop.ToGroundItem(nowMs));
                    }
                }
                else
                {
                    byte itemPham = data.Items.TryGetItem(itemId, out ItemRow itemRow)
                        ? (byte)Math.Clamp(itemRow.Pham, 0, byte.MaxValue)
                        : (byte)0;
                    PickDropPosition(map, mob.X, mob.Y, out float dropX, out float dropY);
                    var drop = new LootDrop
                    {
                        GroundId = map.NextGroundId(),
                        ItemId = itemId,
                        Qty = qty,
                        Pham = itemPham,
                        Quality = 0,
                        EquipInstance = null,
                        X = dropX,
                        Y = dropY,
                        OwnerId = killer.Id,
                        OwnerUntilMs = nowMs + OwnerLockMs,
                        ExpireMs = nowMs + GroundExpireMs
                    };
                    map.AddLoot(drop);
                    spawned.Add(drop.ToGroundItem(nowMs));
                }
            }

            if (spawned.Count == 0)
            {
                return;
            }

            var msg = new LootSpawn
            {
                SourceId = mob.Id,
                FromX = mob.X,
                FromY = mob.Y,
                Items = spawned.ToArray()
            };
            map.Broadcast(PacketCodec.Encode(Op.LootSpawn, 0, nowMs, msg));
            ServerLog.Info(Tag, $"{mob.Def.Id} ở {map.Def.Id} rơi {spawned.Count} món cho {killer.Name} (#{killer.Id})");
        }

        // Bãi đá phía tây chân cầu, tọa độ CSV của bố cục MAP_001.
        private const int PendantX = 10;
        private const int PendantY = 27;

        public static void DropPrivate(PlayerEntity owner, MobEntity mob, string item, long now, int quantity = 1)
        {
            MapInstance map = owner.Map;
            var zone = map.Data.NewbieZone;
            float x = mob.X, y = mob.Y;
            if (item == QuestFlow.Pendant && zone?.MapId == map.Def.Id)
            {
                var point = map.Standable(map.Def.CsvToWorldX(PendantX), map.Def.CsvToWorldY(PendantY));
                x = point.X;
                y = point.Y;
            }
            var drop = new LootDrop
            {
                GroundId = map.NextGroundId(), ItemId = item, Qty = quantity, X = x, Y = y, OwnerId = owner.Id,
                Private = true, OwnerUntilMs = now + GroundExpireMs, ExpireMs = now + GroundExpireMs
            };
            map.AddLoot(drop);
            owner.Session.Send(Op.LootSpawn, 0, new LootSpawn
            {
                SourceId = mob.Id, FromX = mob.X, FromY = mob.Y, Items = new[] { drop.ToGroundItem(now) }
            });
        }

        private static void Despawn(MapInstance map, LootDrop drop, long picker, long now)
        {
            map.RemoveLoot(drop.GroundId);
            var msg = new LootDespawn { GroundIds = new[] { drop.GroundId }, PickerId = picker };
            if (!drop.Private)
            {
                map.Broadcast(PacketCodec.Encode(Op.LootDespawn, 0, now, msg));
            }
            else if (map.TryGetPlayer(drop.OwnerId, out var owner))
            {
                owner.Session.Send(Op.LootDespawn, 0, msg);
            }
        }

        /// <summary>Gửi toàn bộ vật phẩm đang nằm trên đất (SourceId = 0) cho người chơi vừa vào bản đồ.</summary>
        public static void SendExistingLoots(MapInstance map, PlayerEntity player, long nowMs)
        {
            if (map == null || player == null || player.Session == null || map.Loots.Count == 0)
            {
                return;
            }

            var items = new List<GroundItem>(map.Loots.Count);
            for (int i = 0; i < map.Loots.Count; i++)
            {
                LootDrop drop = map.Loots[i];
                if (drop.ExpireMs > nowMs && (!drop.Private || drop.OwnerId == player.Id))
                {
                    items.Add(drop.ToGroundItem(nowMs));
                }
            }

            if (items.Count == 0)
            {
                return;
            }

            player.Session.Send(Op.LootSpawn, 0, new LootSpawn
            {
                SourceId = 0L,
                FromX = 0f,
                FromY = 0f,
                Items = items.ToArray()
            });
        }

        /// <summary>Gỡ các vật phẩm đã hết hạn trên mặt đất và phát LOOT_DESPAWN (PickerId = 0).</summary>
        public static void TickLoots(MapInstance map, long nowMs)
        {
            if (map == null || map.Loots.Count == 0)
            {
                return;
            }

            List<long> expiredIds = null;
            for (int i = map.Loots.Count - 1; i >= 0; i--)
            {
                LootDrop drop = map.Loots[i];
                if (nowMs >= drop.ExpireMs)
                {
                    if (drop.Private)
                    {
                        Despawn(map, drop, 0, nowMs);
                        continue;
                    }
                    if (expiredIds == null)
                    {
                        expiredIds = new List<long>();
                    }

                    expiredIds.Add(drop.GroundId);
                    map.RemoveLoot(drop.GroundId);
                }
            }

            if (expiredIds != null && expiredIds.Count > 0)
            {
                var despawn = new LootDespawn
                {
                    GroundIds = expiredIds.ToArray(),
                    PickerId = 0L
                };
                map.Broadcast(PacketCodec.Encode(Op.LootDespawn, 0, nowMs, despawn));
            }
        }

        /// <summary>LOOT_PICK: kiểm khoảng cách, quyền chủ và ô túi rồi đưa vật phẩm vào hành trang. Trả mã lỗi, null = được.</summary>
        public static string Pick(
            MapInstance map,
            StaticData data,
            PlayerEntity player,
            long groundId,
            long nowMs,
            ItemUidSource uidSource = null)
        {
            if (map == null || data == null || player == null)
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

            if (!map.TryGetLoot(groundId, out LootDrop drop) || drop.Private && drop.OwnerId != player.Id)
            {
                return ErrorCode.KhongCoVatPham;
            }

            if (nowMs >= drop.ExpireMs)
            {
                Despawn(map, drop, 0L, nowMs);
                return ErrorCode.KhongCoVatPham;
            }

            if (player.DistanceTo(drop.X, drop.Y) > PickRange)
            {
                return ErrorCode.XaVatPham;
            }

            if (drop.OwnerId != 0L && drop.OwnerId != player.Id && nowMs < drop.OwnerUntilMs)
            {
                return ErrorCode.ChuaDuocNhat;
            }

            bool added;
            if (drop.Private && drop.ItemId == QuestFlow.Pendant)
            {
                QuestFlow.Unlock(player, QuestFlow.Pendant);
                Despawn(map, drop, player.Id, nowMs);
                return null;
            }
            if (drop.EquipInstance != null)
            {
                added = PlayerItems.GiveItemInstance(player, drop.EquipInstance, "NHAT", uidSource);
            }
            else
            {
                added = PlayerItems.GiveItem(data, player, drop.ItemId, drop.Qty, "NHAT", map.Random, uidSource);
            }

            if (!added)
            {
                return ErrorCode.TuiDay;
            }

            Despawn(map, drop, player.Id, nowMs);
            return null;
        }

        internal static List<KeyValuePair<string, int>> RollBoss(MobEntity mob, int bonus)
        {
            var rolled = new List<KeyValuePair<string, int>>();
            var data = mob.Map.Data;
            if (!data.Items.BossPools.TryGetValue(mob.Def.Id, out string pool))
            {
                return rolled;
            }

            var rows = new List<DropRow>();
            foreach (var row in data.Items.DropRows(pool))
            {
                if (row.DieuKien == $"BOSS={mob.Def.Id}")
                {
                    // Đã kiểm điều kiện ở đây. DropRoller chỉ nhận các dòng vô điều kiện.
                    rows.Add(new DropRow { ItemId = row.ItemId, TiLeBp = row.TiLeBp, SlMin = row.SlMin, SlMax = row.SlMax });
                }
            }
            DropRoller.Roll(mob.Map.Random, rows, bonus, rolled);
            return rolled;
        }

        internal static void DropBoss(MobEntity mob, PlayerEntity owner, long now, List<KeyValuePair<string, int>> rolled)
        {
            foreach (var (item, count) in rolled)
            {
                if (item.StartsWith(CurrencyPrefix, StringComparison.Ordinal))
                {
                    GiveDroppedCurrency(mob.Map.Data, owner, item, count, mob.Def.Id);
                }
                else
                {
                    DropPrivate(owner, mob, item, now, count);
                }
            }
        }

        private static void GiveDroppedCurrency(StaticData data, PlayerEntity killer, string currencyId, int qty, string sourceId)
        {
            if (currencyId == LockedLinhThachId)
            {
                PlayerItems.GiveLinhThach(data, killer, 0L, qty, sourceId);
                return;
            }

            // Linh ngọc khóa chưa có ví ở lớp 1 (TU_QUYET 14/12 M4).
            ServerLog.Info(Tag, $"{killer.Name} rơi {currencyId} x{qty} từ {sourceId}: chưa có ví, bỏ qua");
        }

        private static void PickDropPosition(MapInstance map, float originX, float originY, out float dropX, out float dropY)
        {
            double angle = map.Random.NextFloat() * Math.PI * 2.0;
            float radius = DropScatterRadius * MathF.Sqrt(map.Random.NextFloat());
            float rawX = originX + radius * (float)Math.Cos(angle);
            float rawY = originY + radius * (float)Math.Sin(angle);
            map.ClampToMap(rawX, rawY, out dropX, out dropY);
            if (!Game.Shared.Map.MoveCollision.CanStand(map.Grid, dropX, dropY))
            {
                dropX = originX;
                dropY = originY;
            }
        }
    }
}
