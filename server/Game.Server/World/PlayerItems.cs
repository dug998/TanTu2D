using System;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Logging;
using Game.Server.Net;
using Game.Shared.Item;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;
using Game.Shared.Skill;

namespace Game.Server.World
{
    /// <summary>
    /// Hành trang, trang bị, dùng vật phẩm, cửa hàng NPC, bán NPC và linh thạch của người chơi (file 04, file 05).
    /// Chỉ gọi trên luồng game.
    /// </summary>
    public static class PlayerItems
    {
        public const int BagExpandStep = 6;
        public const int BagMaxCapacity = 120;
        public const float NpcInteractRange = 3f;
        public const string ReviveTalismanId = "ITM_HOISINH";

        private const string Tag = "VAT_PHAM";
        private const string CurrencyLt = "CUR_LT";
        private const string FuncShop = "SHOP";
        private const string FuncUpgrade = "UPGRADE";

        private delegate string SpecialItemHandler(
            StaticData data,
            PlayerEntity player,
            ItemInstance item,
            int qty,
            long nowMs,
            out ItemUseOk ok);

        private static readonly Dictionary<string, SpecialItemHandler> _specialHandlers =
            new Dictionary<string, SpecialItemHandler>(StringComparer.Ordinal)
            {
                { "ITM_MORONG_TUI", UseExpandBag },
                { ReviveTalismanId, UseReviveTalisman }
            };

        private static readonly object _fallbackRngLock = new object();
        private static readonly XorShiftRandom _fallbackRng = new XorShiftRandom(2463534242u);

        /// <summary>Dựng <see cref="Inventory"/> từ danh sách vật phẩm đã tải (mặc trước, túi sau để giữ đúng ô).</summary>
        public static Inventory BuildInventory(int capacity, IReadOnlyList<ItemInstance> items)
        {
            int cap = capacity > 0 ? capacity : PlayerRecord.DefaultBagCapacity;
            var bag = new Inventory(cap);
            if (items == null || items.Count == 0)
            {
                return bag;
            }

            var bagItems = new List<ItemInstance>();
            for (int i = 0; i < items.Count; i++)
            {
                ItemInstance source = items[i];
                if (source == null)
                {
                    continue;
                }

                ItemInstance clone = source.Clone();
                if (clone.Loc == ItemLocation.Mac && clone.IsEquip)
                {
                    if (bag.AddInstance(clone, null))
                    {
                        bag.Equip(clone.Uid, out _);
                    }
                }
                else
                {
                    bagItems.Add(clone);
                }
            }

            var usedBagSlots = new HashSet<int>();
            for (int i = 0; i < bagItems.Count; i++)
            {
                ItemInstance item = bagItems[i];
                int savedSlot = item.Slot;
                if (!bag.AddInstance(item, null))
                {
                    break;
                }

                if (savedSlot >= 0 && savedSlot < bag.Capacity && usedBagSlots.Add(savedSlot))
                {
                    item.Slot = savedSlot;
                }
                else
                {
                    usedBagSlots.Add(item.Slot);
                }
            }

            return bag;
        }

        /// <summary>Chuyển một <see cref="ItemInstance"/> sang gói <see cref="ItemView"/> gửi client.</summary>
        public static ItemView ToView(ItemInstance item)
        {
            SubStatView[] subs;
            if (item.Subs == null || item.Subs.Count == 0)
            {
                subs = Array.Empty<SubStatView>();
            }
            else
            {
                subs = new SubStatView[item.Subs.Count];
                for (int i = 0; i < item.Subs.Count; i++)
                {
                    subs[i] = new SubStatView
                    {
                        Id = item.Subs[i].Id ?? "",
                        Value = item.Subs[i].Value,
                        Elem = item.Subs[i].Elem
                    };
                }
            }

            return new ItemView
            {
                Uid = item.Uid,
                ItemId = item.ItemId ?? "",
                Qty = item.Qty,
                Loc = (byte)item.Loc,
                Slot = (short)item.Slot,
                Locked = item.Locked,
                EqSlot = item.EqSlot ?? "",
                Bac = (byte)item.Bac,
                Pham = (byte)item.Pham,
                Quality = (byte)item.Quality,
                Enhance = (byte)item.Enhance,
                EnhanceAccumBp = item.EnhanceAccumBp,
                Subs = subs
            };
        }

        /// <summary>Dựng gói INV_FULL chứa toàn bộ hành trang, đồ đang mặc và linh thạch.</summary>
        public static InvFull BuildInvFull(PlayerEntity player)
        {
            IReadOnlyList<ItemInstance> items = player.Bag.Items;
            ItemView[] views = items.Count == 0 ? Array.Empty<ItemView>() : new ItemView[items.Count];
            for (int i = 0; i < items.Count; i++)
            {
                views[i] = ToView(items[i]);
            }

            return new InvFull
            {
                Capacity = (short)player.Bag.Capacity,
                Lt = player.Lt,
                LtKhoa = player.LtKhoa,
                Items = views
            };
        }

        public static void SendInvFull(PlayerEntity player)
        {
            player.Session?.Send(Op.InvFull, 0, BuildInvFull(player));
        }

        public static void SendInvDelta(PlayerEntity player, IReadOnlyList<ItemInstance> changed, IReadOnlyList<long> removed)
        {
            player.Quests.Refresh = true;
            if (player.Session == null)
            {
                return;
            }

            int changedCount = changed != null ? changed.Count : 0;
            int removedCount = removed != null ? removed.Count : 0;
            int total = changedCount + removedCount;
            if (total == 0)
            {
                return;
            }

            var changes = new InvChange[total];
            int idx = 0;
            for (int i = 0; i < changedCount; i++)
            {
                ItemInstance inst = changed[i];
                changes[idx++] = new InvChange
                {
                    Uid = inst.Uid,
                    Removed = false,
                    Item = ToView(inst)
                };
            }

            for (int i = 0; i < removedCount; i++)
            {
                changes[idx++] = new InvChange
                {
                    Uid = removed[i],
                    Removed = true,
                    Item = null
                };
            }

            player.Session.Send(Op.InvDelta, 0, new InvDelta { Changes = changes });
        }

        public static void SendCurrency(PlayerEntity player)
        {
            player.Session?.Send(Op.CurrencyUpdate, 0, new CurrencyUpdate
            {
                Lt = player.Lt,
                LtKhoa = player.LtKhoa
            });
        }

        /// <summary>Tính lại chỉ số sau khi mặc / tháo / cường hóa, gửi MP_UPDATE và phát ENTITY_SPAWN.</summary>
        public static void RefreshStatsAfterEquipChange(StaticData data, PlayerEntity player, long nowMs)
        {
            PlayerProgress.ApplyLevelStats(data, player);
            player.Session?.Send(Op.MpUpdate, 0, new MpUpdate { Mp = player.Mp, MpMax = player.MpMax });
            var spawnMsg = new EntitySpawn { Entity = player.ToView() };
            if (player.Map != null)
            {
                player.Map.Broadcast(PacketCodec.Encode(Op.EntitySpawn, 0, nowMs, spawnMsg));
            }
            else
            {
                player.Session?.Send(Op.EntitySpawn, 0, spawnMsg);
            }
        }

        /// <summary>
        /// Phân tích mã trang bị sinh động <c>EQ_T&lt;b&gt;_PHAM&lt;p&gt;</c> hoặc có hậu tố ô <c>EQ_T&lt;b&gt;_PHAM&lt;p&gt;_VK</c>.
        /// </summary>
        public static bool TryParseEquipSpec(string code, out int bac, out int pham, out string fixedSlot)
        {
            fixedSlot = null;
            if (EquipCode.TryParse(code, out bac, out pham))
            {
                return true;
            }

            if (string.IsNullOrEmpty(code))
            {
                return false;
            }

            int lastSep = code.LastIndexOf('_');
            if (lastSep <= 0 || lastSep >= code.Length - 1)
            {
                return false;
            }

            string slotCandidate = code.Substring(lastSep + 1);
            if (!EquipSlots.IsValid(slotCandidate))
            {
                return false;
            }

            string baseCode = code.Substring(0, lastSep);
            if (!EquipCode.TryParse(baseCode, out bac, out pham))
            {
                return false;
            }

            fixedSlot = slotCandidate;
            return true;
        }

        /// <summary>Phát vật phẩm cho người chơi (hỗ trợ <c>EQ_T&lt;b&gt;_PHAM&lt;p&gt;</c> và vật phẩm thường). Túi đầy trả false.</summary>
        public static bool GiveItem(StaticData data, PlayerEntity p, string itemId, int qty, string source)
            => GiveItem(data, p, itemId, qty, source, null, null, null);

        /// <summary>Phát vật phẩm với bộ sinh ngẫu nhiên và nguồn uid chỉ định. Tự gửi INV_DELTA và ghi log.</summary>
        public static bool GiveItem(
            StaticData data,
            PlayerEntity p,
            string itemId,
            int qty,
            string source,
            IRandom rng,
            ItemUidSource uidSource,
            string fixedEqSlot = null)
        {
            if (data == null || p == null || string.IsNullOrEmpty(itemId) || qty <= 0)
            {
                return false;
            }

            ItemUidSource uids = uidSource ?? ItemUidSource.Shared;
            if (TryParseEquipSpec(itemId, out int bac, out int pham, out string parsedSlot))
            {
                if (p.Bag.FreeSlots < qty)
                {
                    return false;
                }

                IRandom random = ResolveRandom(p, rng);
                string slot = EquipSlots.IsValid(fixedEqSlot) ? fixedEqSlot : parsedSlot;
                var changed = new List<ItemInstance>(qty);
                for (int i = 0; i < qty; i++)
                {
                    ItemInstance equip = GenerateEquipSafe(data.Items.Tables, random, bac, pham, slot);
                    equip.Uid = uids.Next();
                    p.Bag.AddInstance(equip, changed);
                }

                p.ItemsDirty = true;
                SendInvDelta(p, changed, null);
                for (int i = 0; i < changed.Count; i++)
                {
                    NotifyIfPerfectEquip(p, changed[i]);
                }

                ServerLog.Info(Tag, $"{p.Name} (#{p.Id}) nhận trang bị {itemId} x{qty} từ {source}");
                return true;
            }

            if (!data.Items.TryGetItem(itemId, out ItemRow row))
            {
                return false;
            }

            int stackMax = row.StackMax > 0 ? row.StackMax : 1;
            if (!p.Bag.CanAdd(row.Id, qty, stackMax))
            {
                return false;
            }

            var changedItems = new List<ItemInstance>();
            p.Bag.AddStack(row.Id, qty, stackMax, uids.Next, changedItems);
            if (string.Equals(row.Khoa, "KHI_NHAN", StringComparison.OrdinalIgnoreCase))
            {
                for (int i = 0; i < changedItems.Count; i++)
                {
                    changedItems[i].Locked = true;
                }
            }

            p.ItemsDirty = true;
            SendInvDelta(p, changedItems, null);
            ServerLog.Info(Tag, $"{p.Name} (#{p.Id}) nhận {row.Id} x{qty} từ {source}");
            return true;
        }

        /// <summary>
        /// Đưa trực tiếp một thể hiện vật phẩm đã sinh (ví dụ trang bị rơi trên đất) vào túi với uid mới.
        /// Tự gửi INV_DELTA, báo Thế giới nếu Hoàn Mỹ và ghi log. Túi đầy trả false.
        /// </summary>
        public static bool GiveItemInstance(
            PlayerEntity p,
            ItemInstance item,
            string source,
            ItemUidSource uidSource = null)
        {
            if (p == null || item == null || p.Bag.FreeSlots <= 0)
            {
                return false;
            }

            ItemUidSource uids = uidSource ?? ItemUidSource.Shared;
            var changed = new List<ItemInstance>(1);
            item.Uid = uids.Next();
            if (!p.Bag.AddInstance(item, changed))
            {
                return false;
            }

            p.ItemsDirty = true;
            SendInvDelta(p, changed, null);
            NotifyIfPerfectEquip(p, item);
            ServerLog.Info(Tag, $"{p.Name} (#{p.Id}) nhận {item.ItemId} (uid={item.Uid}) từ {source}");
            return true;
        }

        /// <summary>Trừ vật phẩm theo mã trong túi người chơi; thiếu số lượng trả false. Tự gửi INV_DELTA và ghi log.</summary>
        public static bool TakeItem(StaticData data, PlayerEntity p, string itemId, int qty, string reason)
        {
            if (data == null || p == null || string.IsNullOrEmpty(itemId) || qty <= 0)
            {
                return false;
            }

            var changed = new List<ItemInstance>();
            var removed = new List<long>();
            if (!p.Bag.Consume(itemId, qty, changed, removed))
            {
                return false;
            }

            p.ItemsDirty = true;
            SendInvDelta(p, changed, removed);
            ServerLog.Info(Tag, $"{p.Name} (#{p.Id}) tiêu hao {itemId} x{qty} ({reason})");
            return true;
        }

        /// <summary>Cộng/trừ linh thạch thường và linh thạch khóa (có chặn tối đa). Tự gửi CURRENCY_UPDATE và ghi log.</summary>
        public static void GiveLinhThach(StaticData data, PlayerEntity p, long free, long locked, string source)
        {
            if (data == null || p == null || (free == 0L && locked == 0L))
            {
                return;
            }

            long beforeFree = p.Lt;
            long beforeLocked = p.LtKhoa;
            p.Lt = CurrencyRules.AddCapped(p.Lt, free, data.Items.LtMax);
            p.LtKhoa = CurrencyRules.AddCapped(p.LtKhoa, locked, data.Items.LtKhoaMax);

            if (p.Lt != beforeFree || p.LtKhoa != beforeLocked)
            {
                p.ItemsDirty = true;
                SendCurrency(p);
                ServerLog.Info(Tag, $"{p.Name} (#{p.Id}) đổi linh thạch (thường {free:+#;-#;0}, khóa {locked:+#;-#;0}) từ {source} → LT={p.Lt}, LT khóa={p.LtKhoa}");
            }
        }

        /// <summary>ITEM_EQUIP: mặc trang bị từ túi. Trả mã lỗi, null = thành công.</summary>
        public static string Equip(StaticData data, PlayerEntity player, long uid, long nowMs)
        {
            if (player.IsDead)
            {
                return ErrorCode.DangChet;
            }

            if (player.Kiep != null)
            {
                return ErrorCode.KiepDangDien;
            }

            ItemInstance item = player.Bag.Find(uid);
            if (item == null)
            {
                return ErrorCode.KhongCoVatPham;
            }

            if (item.Loc != ItemLocation.Tui || !item.IsEquip)
            {
                return ErrorCode.KhongHopLe;
            }

            if (player.RealmIndex < item.Bac)
            {
                return ErrorCode.CanhGioiThap;
            }

            if (data.Items.TryGetItem(item.ItemId, out ItemRow row)
                && !string.IsNullOrEmpty(row.PhaiYc)
                && !string.Equals(row.PhaiYc, player.Record.SectId, StringComparison.OrdinalIgnoreCase))
            {
                return ErrorCode.SaiPhai;
            }

            if (!player.Bag.Equip(uid, out ItemInstance unequipped))
            {
                return ErrorCode.KhongHopLe;
            }

            player.ItemsDirty = true;
            var changed = new List<ItemInstance>(2) { item };
            if (unequipped != null)
            {
                changed.Add(unequipped);
            }

            RefreshStatsAfterEquipChange(data, player, nowMs);
            SendInvDelta(player, changed, null);
            return null;
        }

        /// <summary>ITEM_UNEQUIP: tháo trang bị ở ô <paramref name="eqSlot"/> về túi. Trả mã lỗi, null = thành công.</summary>
        public static string Unequip(StaticData data, PlayerEntity player, string eqSlot, long nowMs)
        {
            if (player.IsDead)
            {
                return ErrorCode.DangChet;
            }

            if (player.Kiep != null)
            {
                return ErrorCode.KiepDangDien;
            }

            if (string.IsNullOrEmpty(eqSlot) || !EquipSlots.IsValid(eqSlot))
            {
                return ErrorCode.KhongHopLe;
            }

            if (player.Bag.EquippedAt(eqSlot) == null)
            {
                return ErrorCode.KhongCoVatPham;
            }

            if (player.Bag.FreeSlots <= 0)
            {
                return ErrorCode.TuiDay;
            }

            if (!player.Bag.Unequip(eqSlot, out ItemInstance item))
            {
                return ErrorCode.TuiDay;
            }

            player.ItemsDirty = true;
            RefreshStatsAfterEquipChange(data, player, nowMs);
            SendInvDelta(player, new[] { item }, null);
            return null;
        }

        /// <summary>ITEM_USE: dùng đan dược theo item_effect hoặc vật phẩm chức năng. Trả mã lỗi, null = thành công.</summary>
        public static string UseItem(StaticData data, PlayerEntity player, long uid, int qty, long nowMs, out ItemUseOk ok)
        {
            ok = null;
            if (player.Kiep != null)
            {
                return ErrorCode.KiepDangDien;
            }

            ItemInstance item = player.Bag.Find(uid);
            if (player.IsDead)
            {
                if (item == null || item.Loc != ItemLocation.Tui || item.Qty <= 0
                    || !string.Equals(item.ItemId, ReviveTalismanId, StringComparison.Ordinal))
                {
                    return ErrorCode.DangChet;
                }
            }
            else if (item == null || item.Loc != ItemLocation.Tui || item.Qty <= 0)
            {
                return ErrorCode.KhongCoVatPham;
            }

            int clampedQty = Math.Clamp(qty, 1, item.Qty);
            if (data.Items.TryGetItem(item.ItemId, out ItemRow itemRow))
            {
                if (player.RealmIndex < itemRow.CanhGioiYc)
                {
                    return ErrorCode.CanhGioiThap;
                }

                if (!string.IsNullOrEmpty(itemRow.PhaiYc)
                    && !string.Equals(itemRow.PhaiYc, player.Record.SectId, StringComparison.OrdinalIgnoreCase))
                {
                    return ErrorCode.SaiPhai;
                }
            }

            if (data.Items.TryGetItemEffect(item.ItemId, out ItemEffectRow itemEffect))
            {
                return UseEffectItem(data, player, item, itemEffect, nowMs, out ok);
            }

            if (_specialHandlers.TryGetValue(item.ItemId, out SpecialItemHandler handler))
            {
                return handler(data, player, item, clampedQty, nowMs, out ok);
            }

            return ErrorCode.KhongDungDuoc;
        }

        /// <summary>SHOP_OPEN: kiểm khoảng cách NPC shop và dựng danh sách mặt hàng bán bằng CUR_LT.</summary>
        public static string OpenShop(StaticData data, PlayerEntity player, string shopId, long nowMs, out ShopList list)
        {
            list = null;
            if (string.IsNullOrEmpty(shopId))
            {
                return ErrorCode.KhongHopLe;
            }

            if (!IsNearShopNpc(data, player, shopId))
            {
                return ErrorCode.XaNpc;
            }

            IReadOnlyList<ShopRow> rows = data.Items.ShopRows(shopId);
            var entries = new List<ShopEntry>(rows.Count);
            for (int i = 0; i < rows.Count; i++)
            {
                ShopRow row = rows[i];
                if (!string.Equals(row.TienTe, CurrencyLt, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                entries.Add(new ShopEntry
                {
                    ItemId = row.ItemId,
                    Price = row.Gia,
                    Currency = row.TienTe,
                    RealmReq = (byte)Math.Clamp(row.CanhGioiYc, 0, byte.MaxValue),
                    Remain = ComputeShopRemain(player, row, nowMs)
                });
            }

            list = new ShopList { ShopId = shopId, Entries = entries.ToArray() };
            return null;
        }

        /// <summary>SHOP_BUY rút gọn cho test.</summary>
        public static string BuyFromShop(StaticData data, PlayerEntity player, ShopBuyReq req, long nowMs, out ShopBuyOk ok)
            => BuyFromShop(data, player, req, nowMs, null, null, out ok, out _, out _, out _);

        /// <summary>SHOP_BUY: kiểm khoảng cách NPC, giá, cảnh giới, giới hạn mua, ô túi và linh thạch (trừ khóa trước).</summary>
        public static string BuyFromShop(
            StaticData data,
            PlayerEntity player,
            ShopBuyReq req,
            long nowMs,
            IRandom rng,
            ItemUidSource uidSource,
            out ShopBuyOk ok,
            out bool limitUpdated,
            out long limitKy,
            out int limitBought)
        {
            ok = null;
            limitUpdated = false;
            limitKy = 0L;
            limitBought = 0;

            if (player.IsDead)
            {
                return ErrorCode.DangChet;
            }

            if (player.Kiep != null)
            {
                return ErrorCode.KiepDangDien;
            }

            if (req == null || string.IsNullOrEmpty(req.ShopId) || string.IsNullOrEmpty(req.ItemId) || req.Qty <= 0)
            {
                return ErrorCode.KhongHopLe;
            }

            if (!IsNearShopNpc(data, player, req.ShopId))
            {
                return ErrorCode.XaNpc;
            }

            ShopRow row = FindShopRow(data, req.ShopId, req.ItemId);
            if (row == null)
            {
                return ErrorCode.KhongHopLe;
            }

            if (req.ExpectedPrice != row.Gia)
            {
                return ErrorCode.GiaDoi;
            }

            if (row.CanhGioiYc > player.RealmIndex)
            {
                return ErrorCode.CanhGioiThap;
            }

            short remain = ComputeShopRemain(player, row, nowMs);
            if (remain >= 0 && req.Qty > remain)
            {
                return ErrorCode.HetGioiHan;
            }

            if (row.Gia < 0L || (row.Gia > 0L && req.Qty > long.MaxValue / row.Gia))
            {
                return ErrorCode.KhongHopLe;
            }

            long totalCost = row.Gia * req.Qty;
            bool isDynamicEquip = TryParseEquipSpec(row.ItemId, out int eqBac, out int eqPham, out string eqSlot);
            ItemRow itemRow = null;
            int stackMax = 1;
            if (isDynamicEquip)
            {
                if (player.Bag.FreeSlots < req.Qty)
                {
                    return ErrorCode.TuiDay;
                }
            }
            else
            {
                data.Items.TryGetItem(row.ItemId, out itemRow);
                stackMax = itemRow != null && itemRow.StackMax > 0 ? itemRow.StackMax : 1;
                if (!player.Bag.CanAdd(row.ItemId, req.Qty, stackMax))
                {
                    return ErrorCode.TuiDay;
                }
            }

            long free = player.Lt;
            long locked = player.LtKhoa;
            if (!CurrencyRules.TrySpendLinhThach(ref free, ref locked, totalCost))
            {
                return ErrorCode.ThieuTien;
            }

            long spentFree = player.Lt - free;
            long spentLocked = player.LtKhoa - locked;
            player.Lt = free;
            player.LtKhoa = locked;

            ItemUidSource uids = uidSource ?? ItemUidSource.Shared;
            var changed = new List<ItemInstance>();
            if (isDynamicEquip)
            {
                IRandom random = ResolveRandom(player, rng);
                for (int i = 0; i < req.Qty; i++)
                {
                    ItemInstance equip = GenerateEquipSafe(data.Items.Tables, random, eqBac, eqPham, eqSlot);
                    equip.Uid = uids.Next();
                    player.Bag.AddInstance(equip, changed);
                }
            }
            else
            {
                player.Bag.AddStack(row.ItemId, req.Qty, stackMax, uids.Next, changed);
                if (itemRow != null && string.Equals(itemRow.Khoa, "KHI_NHAN", StringComparison.OrdinalIgnoreCase))
                {
                    for (int i = 0; i < changed.Count; i++)
                    {
                        changed[i].Locked = true;
                    }
                }
            }

            short newRemain = -1;
            if (remain >= 0)
            {
                limitKy = GetPeriodKey(row.GioiHan, nowMs);
                int alreadyBought = row.SoLuongGioiHan - remain;
                limitBought = alreadyBought + req.Qty;
                player.ShopBought[MakeShopLimitKey(row.ShopId, row.ItemId)] = (limitKy, limitBought);
                newRemain = (short)Math.Max(0, row.SoLuongGioiHan - limitBought);
                limitUpdated = true;
            }

            player.ItemsDirty = true;
            SendInvDelta(player, changed, null);
            SendCurrency(player);
            if (isDynamicEquip)
            {
                for (int i = 0; i < changed.Count; i++)
                {
                    NotifyIfPerfectEquip(player, changed[i]);
                }
            }

            ServerLog.Info(Tag,
                $"{player.Name} (#{player.Id}) mua {row.ItemId} x{req.Qty} tại {row.ShopId} giá {totalCost} LT " +
                $"(khóa -{spentLocked}, thường -{spentFree}; còn LT={player.Lt}, LT khóa={player.LtKhoa})");

            ok = new ShopBuyOk
            {
                ItemId = row.ItemId,
                Qty = req.Qty,
                Paid = totalCost,
                Remain = newRemain
            };
            return null;
        }

        /// <summary>NPC_SELL: bán danh sách món trong túi cho NPC có chức năng SHOP. Lỗi bất kỳ món nào thì hủy cả lệnh.</summary>
        public static string SellToNpc(StaticData data, PlayerEntity player, long[] uids, out NpcSellOk ok)
        {
            ok = null;
            if (player.IsDead)
            {
                return ErrorCode.DangChet;
            }

            if (player.Kiep != null)
            {
                return ErrorCode.KiepDangDien;
            }

            if (uids == null || uids.Length == 0)
            {
                return ErrorCode.KhongHopLe;
            }

            if (!IsNearAnySellNpc(data, player))
            {
                return ErrorCode.XaNpc;
            }

            var seen = new HashSet<long>();
            var toSell = new List<ItemInstance>(uids.Length);
            long totalGain = 0L;

            for (int i = 0; i < uids.Length; i++)
            {
                long uid = uids[i];
                if (!seen.Add(uid))
                {
                    return ErrorCode.KhongHopLe;
                }

                ItemInstance item = player.Bag.Find(uid);
                if (item == null)
                {
                    return ErrorCode.KhongCoVatPham;
                }

                if (item.Loc != ItemLocation.Tui)
                {
                    return ErrorCode.KhongBanDuoc;
                }

                long unitPrice = GetNpcSellUnitPrice(data, item);
                if (unitPrice <= 0L)
                {
                    return ErrorCode.KhongBanDuoc;
                }

                totalGain += unitPrice * item.Qty;
                toSell.Add(item);
            }

            var changed = new List<ItemInstance>();
            var removed = new List<long>(toSell.Count);
            for (int i = 0; i < toSell.Count; i++)
            {
                ItemInstance item = toSell[i];
                player.Bag.RemoveQty(item.Uid, item.Qty, changed, removed);
            }

            long beforeLt = player.Lt;
            player.Lt = CurrencyRules.AddCapped(player.Lt, totalGain, data.Items.LtMax);
            long gained = player.Lt - beforeLt;

            player.ItemsDirty = true;
            SendInvDelta(player, changed, removed);
            SendCurrency(player);
            ServerLog.Info(Tag,
                $"{player.Name} (#{player.Id}) bán {toSell.Count} món cho NPC nhận {gained} LT " +
                $"(giá bán {totalGain}; số dư LT={player.Lt}, LT khóa={player.LtKhoa})");

            ok = new NpcSellOk { Count = toSell.Count, Gained = gained };
            return null;
        }

        /// <summary>Đơn giá bán NPC của một món (vật phẩm thường lấy từ bảng item; trang bị sinh động dùng công thức dự phòng).</summary>
        public static long GetNpcSellUnitPrice(StaticData data, ItemInstance item)
        {
            if (item == null)
            {
                return 0L;
            }

            if (data.Items.TryGetItem(item.ItemId, out ItemRow row))
            {
                return row.BanNpc;
            }

            if (item.IsEquip)
            {
                return 10L * (item.Bac + 1) * (item.Pham + 1) * (100L + item.Enhance * 10L) / 100L;
            }

            return 0L;
        }

        public static string MakeShopLimitKey(string shopId, string itemId)
            => $"{shopId}|{itemId}";

        private static string UseEffectItem(
            StaticData data,
            PlayerEntity player,
            ItemInstance item,
            ItemEffectRow itemEffect,
            long nowMs,
            out ItemUseOk ok)
        {
            ok = null;
            string group = string.IsNullOrEmpty(itemEffect.NhomHoiChieu) ? item.ItemId : itemEffect.NhomHoiChieu;
            if (itemEffect.HoiChieuMs > 0
                && player.ItemGroupReadyMs.TryGetValue(group, out long readyMs)
                && nowMs < readyMs)
            {
                return ErrorCode.DangHoiChieu;
            }

            var changed = new List<ItemInstance>();
            var removed = new List<long>();
            if (!player.Bag.RemoveQty(item.Uid, 1, changed, removed))
            {
                return ErrorCode.KhongCoVatPham;
            }

            if (itemEffect.HoiChieuMs > 0)
            {
                player.ItemGroupReadyMs[group] = nowMs + itemEffect.HoiChieuMs;
            }

            long totalHpHealed = 0L;
            long totalMpHealed = 0L;
            if (itemEffect.Effects != null)
            {
                for (int i = 0; i < itemEffect.Effects.Length; i++)
                {
                    if (!data.Skills.TryGetEffect(itemEffect.Effects[i], out SkillEffectRow effect))
                    {
                        continue;
                    }

                    ApplyItemEffect(player, effect, nowMs, ref totalHpHealed, ref totalMpHealed);
                }
            }

            player.ItemsDirty = true;
            SendInvDelta(player, changed, removed);
            ServerLog.Info(Tag,
                $"{player.Name} (#{player.Id}) dùng {item.ItemId} x1 " +
                $"(hồi +{totalHpHealed} HP, +{totalMpHealed} MP; HP={player.Hp}/{player.HpMax}, MP={player.Mp}/{player.MpMax})");

            string text = totalHpHealed > 0L
                ? $"Hồi {totalHpHealed} HP"
                : (totalMpHealed > 0L ? $"Hồi {totalMpHealed} Linh lực" : "");
            ok = new ItemUseOk
            {
                Uid = item.Uid,
                ItemId = item.ItemId,
                CdMs = itemEffect.HoiChieuMs,
                Text = text
            };
            return null;
        }

        private static void ApplyItemEffect(
            PlayerEntity player,
            SkillEffectRow effect,
            long nowMs,
            ref long totalHpHealed,
            ref long totalMpHealed)
        {
            switch ((effect.Loai ?? "").ToUpperInvariant())
            {
                case "HEAL_FLAT":
                {
                    long amount = effect.GiaTriLv1;
                    long healed = amount > 0L ? Math.Min(amount, player.HpMax - player.Hp) : 0L;
                    if (healed > 0L)
                    {
                        player.Hp += healed;
                        totalHpHealed += healed;
                        var dmg = new DamageMsg
                        {
                            SrcId = player.Id,
                            DstId = player.Id,
                            Value = healed,
                            Kind = DamageKind.Hoi,
                            HpAfter = player.Hp
                        };
                        if (player.Map != null)
                        {
                            player.Map.Broadcast(PacketCodec.Encode(Op.Damage, 0, nowMs, dmg));
                        }
                        else
                        {
                            player.Session?.Send(Op.Damage, 0, dmg);
                        }
                    }

                    break;
                }
                case "HEAL_MP_FLAT":
                {
                    long amount = effect.GiaTriLv1;
                    long gained = amount > 0L ? Math.Min(amount, player.MpMax - player.Mp) : 0L;
                    if (gained > 0L)
                    {
                        player.Mp += gained;
                        totalMpHealed += gained;
                        player.Session?.Send(Op.MpUpdate, 0, new MpUpdate { Mp = player.Mp, MpMax = player.MpMax });
                    }

                    break;
                }
            }
        }

        private static string UseExpandBag(
            StaticData data,
            PlayerEntity player,
            ItemInstance item,
            int qty,
            long nowMs,
            out ItemUseOk ok)
        {
            ok = null;
            if (player.Bag.Capacity >= BagMaxCapacity)
            {
                return ErrorCode.DaToiDa;
            }

            int maxSteps = (BagMaxCapacity - player.Bag.Capacity + BagExpandStep - 1) / BagExpandStep;
            int used = Math.Min(qty, maxSteps);
            int newCapacity = Math.Min(BagMaxCapacity, player.Bag.Capacity + used * BagExpandStep);

            var changed = new List<ItemInstance>();
            var removed = new List<long>();
            if (!player.Bag.RemoveQty(item.Uid, used, changed, removed))
            {
                return ErrorCode.KhongCoVatPham;
            }

            player.Bag = BuildInventory(newCapacity, player.Bag.Items);
            player.ItemsDirty = true;
            SendInvDelta(player, changed, removed);
            SendInvFull(player);
            ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) dùng {item.ItemId} x{used} → hành trang {newCapacity} ô");

            ok = new ItemUseOk
            {
                Uid = item.Uid,
                ItemId = item.ItemId,
                CdMs = 0,
                Text = $"Hành trang mở rộng lên {newCapacity} ô"
            };
            return null;
        }

        /// <summary>Hồi sinh nhân vật tại chỗ đầy HP và Linh lực (dùng chung cho REVIVE tại chỗ và ITEM_USE Hoàn Hồn Phù).</summary>
        public static void RevivePlayerInPlace(PlayerEntity player, long nowMs)
        {
            player.Buffs.Clear();
            player.Hp = player.HpMax;
            player.Mp = player.MpMax;
            player.LastCombatMs = long.MinValue / 2;
            player.SaveDirty = true;

            var healMsg = new DamageMsg
            {
                SrcId = player.Id,
                DstId = player.Id,
                Value = player.Hp,
                Kind = DamageKind.Hoi,
                HpAfter = player.Hp
            };
            if (player.Map != null)
            {
                player.Map.Broadcast(PacketCodec.Encode(Op.Damage, 0, nowMs, healMsg));
            }
            else
            {
                player.Session?.Send(Op.Damage, 0, healMsg);
            }

            player.Session?.Send(Op.MpUpdate, 0, new MpUpdate { Mp = player.Mp, MpMax = player.MpMax });
        }

        private static string UseReviveTalisman(
            StaticData data,
            PlayerEntity player,
            ItemInstance item,
            int qty,
            long nowMs,
            out ItemUseOk ok)
        {
            ok = null;
            if (!player.IsDead)
            {
                return ErrorCode.KhongDungDuoc;
            }

            var changed = new List<ItemInstance>();
            var removed = new List<long>();
            if (!player.Bag.RemoveQty(item.Uid, 1, changed, removed))
            {
                return ErrorCode.KhongCoVatPham;
            }

            player.ItemsDirty = true;
            SendInvDelta(player, changed, removed);
            RevivePlayerInPlace(player, nowMs);
            ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) dùng {item.ItemId} x1 hồi sinh tại chỗ đầy HP/MP");

            ok = new ItemUseOk
            {
                Uid = item.Uid,
                ItemId = item.ItemId,
                CdMs = 0,
                Text = "Hồi sinh tại chỗ đầy HP và Linh lực"
            };
            return null;
        }

        private static void NotifyIfPerfectEquip(PlayerEntity player, ItemInstance equip)
        {
            if (player == null || equip == null || !equip.IsEquip || equip.Quality != ItemQuality.HoanMy)
            {
                return;
            }

            string equipName = EquipNames.Display(equip.Bac, equip.EqSlot);
            var notice = new NoticeMsg
            {
                Kind = NoticeKind.TheGioi,
                TextId = $"[Thế giới] {player.Name} nhận được {equipName} Hoàn Mỹ!"
            };
            if (player.World != null)
            {
                player.World.BroadcastNotice(notice, ClientSession.NowMs());
            }
            else if (player.Map != null)
            {
                player.Map.Broadcast(PacketCodec.Encode(Op.Notice, 0, ClientSession.NowMs(), notice));
            }
            else
            {
                player.Session?.Send(Op.Notice, 0, notice);
            }

            ServerLog.Info(Tag, $"Hoàn Mỹ: {player.Name} (#{player.Id}) nhận được {equipName} ({equip.ItemId}, uid={equip.Uid})");
        }

        private static bool IsNearShopNpc(StaticData data, PlayerEntity player, string shopId)
        {
            if (player.Map == null)
            {
                return false;
            }

            IReadOnlyList<NpcDef> npcs = data.Items.NpcsOf(player.Map.Def.Id);
            for (int i = 0; i < npcs.Count; i++)
            {
                NpcDef npc = npcs[i];
                if (!(npc.HasFunction(FuncShop) || npc.HasFunction(FuncUpgrade)) || !npc.HasShop(shopId))
                {
                    continue;
                }

                float npcX = player.Map.Def.CsvToWorldX(npc.X);
                float npcY = player.Map.Def.CsvToWorldY(npc.Y);
                if (player.DistanceTo(npcX, npcY) <= NpcInteractRange)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsNearAnySellNpc(StaticData data, PlayerEntity player)
        {
            if (player.Map == null)
            {
                return false;
            }

            IReadOnlyList<NpcDef> npcs = data.Items.NpcsOf(player.Map.Def.Id);
            for (int i = 0; i < npcs.Count; i++)
            {
                NpcDef npc = npcs[i];
                if (!npc.HasFunction(FuncShop))
                {
                    continue;
                }

                float npcX = player.Map.Def.CsvToWorldX(npc.X);
                float npcY = player.Map.Def.CsvToWorldY(npc.Y);
                if (player.DistanceTo(npcX, npcY) <= NpcInteractRange)
                {
                    return true;
                }
            }

            return false;
        }

        private static ShopRow FindShopRow(StaticData data, string shopId, string itemId)
        {
            IReadOnlyList<ShopRow> rows = data.Items.ShopRows(shopId);
            for (int i = 0; i < rows.Count; i++)
            {
                ShopRow row = rows[i];
                if (string.Equals(row.ItemId, itemId, StringComparison.Ordinal)
                    && string.Equals(row.TienTe, CurrencyLt, StringComparison.OrdinalIgnoreCase))
                {
                    return row;
                }
            }

            return null;
        }

        private static short ComputeShopRemain(PlayerEntity player, ShopRow row, long nowMs)
        {
            string limitType = (row.GioiHan ?? "").Trim().ToUpperInvariant();
            if (limitType.Length == 0 || limitType == "KHONG" || row.SoLuongGioiHan <= 0)
            {
                return -1;
            }

            long currentKy = GetPeriodKey(limitType, nowMs);
            if (currentKy < 0L)
            {
                return -1;
            }

            string key = MakeShopLimitKey(row.ShopId, row.ItemId);
            int bought = 0;
            if (player.ShopBought.TryGetValue(key, out (long ky, int daMua) entry)
                && (limitType == "TAI_KHOAN" || entry.ky == currentKy))
            {
                bought = entry.daMua;
            }

            int remain = row.SoLuongGioiHan - bought;
            return (short)Math.Clamp(remain, 0, short.MaxValue);
        }

        private static long GetPeriodKey(string gioiHan, long nowMs)
        {
            switch ((gioiHan ?? "").Trim().ToUpperInvariant())
            {
                case "NGAY":
                    return CurrencyRules.DayKey(nowMs);
                case "TUAN":
                    return CurrencyRules.WeekKey(nowMs);
                case "TAI_KHOAN":
                    return 0L;
                default:
                    return -1L;
            }
        }

        private static IRandom ResolveRandom(PlayerEntity player, IRandom rng)
        {
            if (rng != null)
            {
                return rng;
            }

            return player.Map?.Random;
        }

        private static ItemInstance GenerateEquipSafe(EquipTables tables, IRandom rng, int bac, int pham, string fixedSlot)
        {
            if (rng != null)
            {
                return EquipGenerator.Generate(tables, rng, bac, pham, fixedSlot);
            }

            lock (_fallbackRngLock)
            {
                return EquipGenerator.Generate(tables, _fallbackRng, bac, pham, fixedSlot);
            }
        }
    }
}
