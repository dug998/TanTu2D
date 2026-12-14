using System;
using System.Collections.Generic;
using Game.Client.Data;
using Game.Shared.Item;
using Game.Shared.Net.Messages;
using UnityEngine;

namespace Game.Client.Item
{
    /// <summary>
    /// Trạng thái hành trang, 10 ô trang bị đang mặc và linh thạch phía client (từ INV_FULL / INV_DELTA / CURRENCY_UPDATE).
    /// Bắn thông báo chữ nổi ngắn khi nhận đồ mới hoặc tăng linh thạch sau lần đồng bộ đầu tiên.
    /// </summary>
    public sealed class InventoryState
    {
        private readonly Dictionary<long, ItemView> _items = new Dictionary<long, ItemView>(64);
        private bool _hasFull;

        public int Capacity { get; private set; }
        public long Lt { get; private set; }
        public long LtKhoa { get; private set; }
        public int Version { get; private set; }
        public bool HasFull => _hasFull;

        /// <summary>Phát ra mỗi khi hành trang, trang bị hoặc linh thạch thay đổi.</summary>
        public event Action Changed;

        /// <summary>Áp dụng gói INV_FULL khi vào game hoặc mở rộng túi.</summary>
        public void ApplyFull(InvFull msg)
        {
            if (msg == null)
            {
                return;
            }

            _items.Clear();
            Capacity = msg.Capacity;
            Lt = msg.Lt;
            LtKhoa = msg.LtKhoa;

            if (msg.Items != null)
            {
                for (int i = 0; i < msg.Items.Length; i++)
                {
                    ItemView item = msg.Items[i];
                    if (item != null && item.Uid != 0L)
                    {
                        _items[item.Uid] = item;
                    }
                }
            }

            _hasFull = true;
            Version++;
            Changed?.Invoke();
        }

        /// <summary>Áp dụng gói INV_DELTA; nếu là món mới hoặc tăng số lượng sau INV_FULL thì gọi callback chữ nổi.</summary>
        public void ApplyDelta(InvDelta msg, Action<string, Color> onGainPopup = null)
        {
            if (msg == null || msg.Changes == null || msg.Changes.Length == 0)
            {
                return;
            }

            for (int i = 0; i < msg.Changes.Length; i++)
            {
                InvChange change = msg.Changes[i];
                if (change.Removed)
                {
                    _items.Remove(change.Uid);
                    continue;
                }

                if (change.Item == null || change.Uid == 0L)
                {
                    continue;
                }

                int gained = 0;
                if (_items.TryGetValue(change.Uid, out ItemView existing))
                {
                    if (change.Item.Qty > existing.Qty)
                    {
                        gained = change.Item.Qty - existing.Qty;
                    }
                }
                else
                {
                    gained = change.Item.Qty;
                }

                _items[change.Uid] = change.Item;

                if (_hasFull && gained > 0 && onGainPopup != null)
                {
                    string displayName = ClientData.GetItemDisplayName(change.Item);
                    int pham = ResolveItemPham(change.Item);
                    onGainPopup($"+{displayName} ×{gained}", ItemColors.GetPhamColor(pham));
                }
            }

            Version++;
            Changed?.Invoke();
        }

        /// <summary>Áp dụng gói CURRENCY_UPDATE; khi tổng linh thạch tăng thì gọi callback chữ nổi vàng.</summary>
        public void ApplyCurrency(CurrencyUpdate msg, Action<string, Color> onGainPopup = null)
        {
            if (msg == null)
            {
                return;
            }

            long prevTotal = Lt + LtKhoa;
            Lt = msg.Lt;
            LtKhoa = msg.LtKhoa;
            long diff = (Lt + LtKhoa) - prevTotal;

            if (_hasFull && diff > 0L && onGainPopup != null)
            {
                onGainPopup($"+{ItemColors.FormatNumber(diff)} linh thạch", ItemColors.HoanMyGold);
            }

            Version++;
            Changed?.Invoke();
        }

        /// <summary>Xóa toàn bộ trạng thái khi vào nhân vật mới hoặc ngắt kết nối.</summary>
        public void Reset()
        {
            _items.Clear();
            Capacity = 0;
            Lt = 0L;
            LtKhoa = 0L;
            _hasFull = false;
            Version++;
            Changed?.Invoke();
        }

        /// <summary>Tra một vật phẩm theo uid.</summary>
        public bool TryGet(long uid, out ItemView item)
        {
            return _items.TryGetValue(uid, out item);
        }

        /// <summary>Đếm tổng số lượng một mã vật phẩm nằm trong hành trang (không tính đồ đang mặc).</summary>
        public int CountOf(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
            {
                return 0;
            }

            int total = 0;
            foreach (ItemView item in _items.Values)
            {
                if (item.Loc == (byte)ItemLocation.Tui
                    && string.Equals(item.ItemId, itemId, StringComparison.Ordinal))
                {
                    total += item.Qty;
                }
            }

            return total;
        }

        /// <summary>Đếm tổng số lượng các vật phẩm trong túi có mã bắt đầu bằng <paramref name="prefix"/>.</summary>
        public int CountByPrefix(string prefix)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                return 0;
            }

            int total = 0;
            foreach (ItemView item in _items.Values)
            {
                if (item.Loc == (byte)ItemLocation.Tui
                    && !string.IsNullOrEmpty(item.ItemId)
                    && item.ItemId.StartsWith(prefix, StringComparison.Ordinal))
                {
                    total += item.Qty;
                }
            }

            return total;
        }

        /// <summary>Điền 10 ô trang bị đang mặc theo đúng thứ tự <see cref="EquipSlots.All"/>.</summary>
        public void FillEquipped(ItemView[] slots)
        {
            if (slots == null)
            {
                return;
            }

            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = null;
            }

            foreach (ItemView item in _items.Values)
            {
                if (item.Loc != (byte)ItemLocation.Mac)
                {
                    continue;
                }

                int idx = EquipSlots.IndexOf(item.EqSlot);
                if (idx >= 0 && idx < slots.Length)
                {
                    slots[idx] = item;
                }
            }
        }

        /// <summary>Điền lưới hành trang theo chỉ số ô Slot (0..capacity-1); ô vượt hoặc trùng được xếp vào ô trống.</summary>
        public void FillBagGrid(ItemView[] grid)
        {
            if (grid == null)
            {
                return;
            }

            for (int i = 0; i < grid.Length; i++)
            {
                grid[i] = null;
            }

            foreach (ItemView item in _items.Values)
            {
                if (item.Loc != (byte)ItemLocation.Tui)
                {
                    continue;
                }

                if (item.Slot >= 0 && item.Slot < grid.Length && grid[item.Slot] == null)
                {
                    grid[item.Slot] = item;
                }
                else
                {
                    for (int s = 0; s < grid.Length; s++)
                    {
                        if (grid[s] == null)
                        {
                            grid[s] = item;
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>Điền danh sách mọi trang bị (đang mặc trước, trong túi sau) vào <paramref name="output"/>.</summary>
        public void FillAllEquips(List<ItemView> output)
        {
            if (output == null)
            {
                return;
            }

            output.Clear();
            foreach (ItemView item in _items.Values)
            {
                if (item.Loc == (byte)ItemLocation.Mac && !string.IsNullOrEmpty(item.EqSlot))
                {
                    output.Add(item);
                }
            }

            foreach (ItemView item in _items.Values)
            {
                if (item.Loc == (byte)ItemLocation.Tui && !string.IsNullOrEmpty(item.EqSlot))
                {
                    output.Add(item);
                }
            }
        }

        /// <summary>Tìm đan dược cấp cao nhất trong túi có mã bắt đầu bằng <paramref name="prefix"/> (ví dụ PIL_HP_ hoặc PIL_MP_).</summary>
        public ItemView FindHighestTierItem(string prefix)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                return null;
            }

            ItemView best = null;
            int bestTier = -1;
            foreach (ItemView item in _items.Values)
            {
                if (item.Loc != (byte)ItemLocation.Tui
                    || item.Qty <= 0
                    || string.IsNullOrEmpty(item.ItemId)
                    || !item.ItemId.StartsWith(prefix, StringComparison.Ordinal))
                {
                    continue;
                }

                int tier = ParseTrailingInt(item.ItemId, prefix.Length);
                if (best == null || tier > bestTier)
                {
                    best = item;
                    bestTier = tier;
                }
            }

            return best;
        }

        /// <summary>Lấy phẩm hiển thị của món đồ (ưu tiên trường Pham, bổ sung từ item.csv nếu là vật phẩm thường).</summary>
        public static int ResolveItemPham(ItemView item)
        {
            if (item == null)
            {
                return 0;
            }

            if (item.Pham > 0 || !string.IsNullOrEmpty(item.EqSlot))
            {
                return item.Pham;
            }

            return ClientData.TryGetItem(item.ItemId, out ClientItemRow row) ? row.Pham : 0;
        }

        private static int ParseTrailingInt(string text, int startIndex)
        {
            int val = 0;
            for (int i = startIndex; i < text.Length; i++)
            {
                char c = text[i];
                if (c < '0' || c > '9')
                {
                    break;
                }

                val = val * 10 + (c - '0');
            }

            return val;
        }
    }
}
