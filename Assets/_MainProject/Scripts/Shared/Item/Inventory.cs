using System;
using System.Collections.Generic;

namespace Game.Shared.Item
{
    /// <summary>Túi đồ và 10 ô trang bị đang mặc của một nhân vật (thuần logic, không phụ thuộc DB hay mạng).</summary>
    public class Inventory
    {
        private readonly List<ItemInstance> _items = new List<ItemInstance>();

        public Inventory(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Sức chứa túi không được âm.");
            }

            Capacity = capacity;
        }

        /// <summary>Số ô tối đa của hành trang.</summary>
        public int Capacity { get; }

        /// <summary>Toàn bộ vật phẩm của nhân vật (cả trong túi lẫn đang mặc).</summary>
        public IReadOnlyList<ItemInstance> Items => _items;

        /// <summary>Số ô trống còn lại trong túi.</summary>
        public int FreeSlots
        {
            get
            {
                int used = 0;
                for (int i = 0; i < _items.Count; i++)
                {
                    if (_items[i].Loc == ItemLocation.Tui)
                    {
                        used++;
                    }
                }

                int free = Capacity - used;
                return free > 0 ? free : 0;
            }
        }

        /// <summary>Tìm vật phẩm theo Uid trong cả túi lẫn đang mặc; trả null nếu không thấy.</summary>
        public ItemInstance Find(long uid)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Uid == uid)
                {
                    return _items[i];
                }
            }

            return null;
        }

        /// <summary>Lấy trang bị đang mặc tại ô <paramref name="eqSlot"/>; trả null nếu ô trống.</summary>
        public ItemInstance EquippedAt(string eqSlot)
        {
            if (string.IsNullOrEmpty(eqSlot))
            {
                return null;
            }

            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item.Loc == ItemLocation.Mac && string.Equals(item.EqSlot, eqSlot, StringComparison.Ordinal))
                {
                    return item;
                }
            }

            return null;
        }

        /// <summary>Đếm tổng số lượng vật phẩm có mã <paramref name="itemId"/> đang nằm trong túi.</summary>
        public int CountOf(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item.Loc == ItemLocation.Tui && string.Equals(item.ItemId, itemId, StringComparison.Ordinal))
                {
                    total += item.Qty;
                }
            }

            return total;
        }

        /// <summary>Tìm chỉ số ô túi trống nhỏ nhất trong [0, Capacity - 1]; trả -1 nếu túi đầy.</summary>
        public int FirstFreeSlot()
        {
            for (int slot = 0; slot < Capacity; slot++)
            {
                if (!IsBagSlotOccupied(slot))
                {
                    return slot;
                }
            }

            return -1;
        }

        /// <summary>
        /// Kiểm tra túi có đủ chỗ thêm <paramref name="qty"/> món <paramref name="itemId"/> hay không,
        /// tính cả phần chồng vào các ô cùng mã chưa đầy (không phải trang bị) và các ô trống.
        /// </summary>
        public bool CanAdd(string itemId, int qty, int stackMax)
        {
            if (string.IsNullOrEmpty(itemId) || qty < 0 || stackMax <= 0)
            {
                return false;
            }

            if (qty == 0)
            {
                return true;
            }

            long space = 0L;
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item.Loc == ItemLocation.Tui
                    && !item.IsEquip
                    && string.Equals(item.ItemId, itemId, StringComparison.Ordinal)
                    && item.Qty < stackMax)
                {
                    space += stackMax - item.Qty;
                }
            }

            space += (long)FreeSlots * stackMax;
            return space >= qty;
        }

        /// <summary>
        /// Thêm <paramref name="qty"/> vật phẩm chồng được vào túi: chồng vào ô cũ trước, sau đó tạo ô mới bằng <paramref name="nextUid"/>.
        /// Mọi món được tạo mới hoặc đổi số lượng được ghi vào <paramref name="changed"/>. Gọi sau khi đã kiểm tra <see cref="CanAdd"/>.
        /// </summary>
        public void AddStack(string itemId, int qty, int stackMax, Func<long> nextUid, List<ItemInstance> changed)
        {
            if (nextUid == null)
            {
                throw new ArgumentNullException(nameof(nextUid));
            }

            if (string.IsNullOrEmpty(itemId) || qty <= 0 || stackMax <= 0)
            {
                return;
            }

            int remaining = qty;

            // Chồng vào các ô hiện có theo thứ tự ô tăng dần.
            var existing = new List<ItemInstance>();
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item.Loc == ItemLocation.Tui
                    && !item.IsEquip
                    && string.Equals(item.ItemId, itemId, StringComparison.Ordinal)
                    && item.Qty < stackMax)
                {
                    existing.Add(item);
                }
            }

            SortBySlotAscending(existing);

            for (int i = 0; i < existing.Count && remaining > 0; i++)
            {
                ItemInstance item = existing[i];
                int room = stackMax - item.Qty;
                int add = remaining < room ? remaining : room;
                item.Qty += add;
                remaining -= add;
                if (changed != null)
                {
                    changed.Add(item);
                }
            }

            while (remaining > 0)
            {
                int slot = FirstFreeSlot();
                if (slot < 0)
                {
                    throw new InvalidOperationException("Túi đã đầy, không thể thêm thêm vật phẩm.");
                }

                int add = remaining < stackMax ? remaining : stackMax;
                var created = new ItemInstance
                {
                    Uid = nextUid(),
                    ItemId = itemId,
                    Qty = add,
                    Loc = ItemLocation.Tui,
                    Slot = slot
                };
                _items.Add(created);
                if (changed != null)
                {
                    changed.Add(created);
                }

                remaining -= add;
            }
        }

        /// <summary>Đặt trực tiếp một thể hiện vật phẩm vào ô trống đầu tiên trong túi; trả false nếu túi đầy.</summary>
        public bool AddInstance(ItemInstance item, List<ItemInstance> changed)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            int slot = FirstFreeSlot();
            if (slot < 0)
            {
                return false;
            }

            item.Loc = ItemLocation.Tui;
            item.Slot = slot;
            _items.Add(item);
            if (changed != null)
            {
                changed.Add(item);
            }

            return true;
        }

        /// <summary>
        /// Tiêu hao <paramref name="qty"/> vật phẩm mã <paramref name="itemId"/> trong túi nếu đủ số lượng.
        /// Trừ từ ô có số lượng nhỏ nhất trước (hòa thì lấy ô nhỏ hơn); ô về 0 thì gỡ khỏi túi và ghi Uid vào <paramref name="removed"/>.
        /// </summary>
        public bool Consume(string itemId, int qty, List<ItemInstance> changed, List<long> removed)
        {
            if (string.IsNullOrEmpty(itemId) || qty < 0)
            {
                return false;
            }

            if (qty == 0)
            {
                return true;
            }

            if (CountOf(itemId) < qty)
            {
                return false;
            }

            var candidates = new List<ItemInstance>();
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item.Loc == ItemLocation.Tui
                    && string.Equals(item.ItemId, itemId, StringComparison.Ordinal)
                    && item.Qty > 0)
                {
                    candidates.Add(item);
                }
            }

            SortByQtyThenSlotAscending(candidates);

            int remaining = qty;
            for (int i = 0; i < candidates.Count && remaining > 0; i++)
            {
                ItemInstance item = candidates[i];
                int take = remaining < item.Qty ? remaining : item.Qty;
                item.Qty -= take;
                remaining -= take;

                if (item.Qty <= 0)
                {
                    _items.Remove(item);
                    if (removed != null)
                    {
                        removed.Add(item.Uid);
                    }
                }
                else if (changed != null)
                {
                    changed.Add(item);
                }
            }

            return true;
        }

        /// <summary>Trừ <paramref name="qty"/> từ một thể hiện cụ thể theo Uid; gỡ khỏi danh sách nếu số lượng về 0.</summary>
        public bool RemoveQty(long uid, int qty, List<ItemInstance> changed, List<long> removed)
        {
            if (qty <= 0)
            {
                return false;
            }

            int index = FindIndexByUid(uid);
            if (index < 0)
            {
                return false;
            }

            ItemInstance item = _items[index];
            if (item.Qty < qty)
            {
                return false;
            }

            item.Qty -= qty;
            if (item.Qty == 0)
            {
                _items.RemoveAt(index);
                if (removed != null)
                {
                    removed.Add(item.Uid);
                }
            }
            else if (changed != null)
            {
                changed.Add(item);
            }

            return true;
        }

        /// <summary>
        /// Mặc một món trang bị đang ở trong túi. Nếu ô trang bị tương ứng đang có đồ thì hoán đổi:
        /// món cũ về đúng ô túi của món mới và trả ra qua <paramref name="unequipped"/>.
        /// </summary>
        public bool Equip(long uid, out ItemInstance unequipped)
        {
            unequipped = null;

            ItemInstance item = Find(uid);
            if (item == null || item.Loc != ItemLocation.Tui || !item.IsEquip)
            {
                return false;
            }

            int equipSlotIndex = EquipSlots.IndexOf(item.EqSlot);
            if (equipSlotIndex < 0)
            {
                return false;
            }

            int bagSlot = item.Slot;
            ItemInstance previous = EquippedAt(item.EqSlot);
            if (previous != null)
            {
                previous.Loc = ItemLocation.Tui;
                previous.Slot = bagSlot;
                unequipped = previous;
            }

            item.Loc = ItemLocation.Mac;
            item.Slot = equipSlotIndex;
            return true;
        }

        /// <summary>Tháo trang bị ở ô <paramref name="eqSlot"/> về ô túi trống đầu tiên; trả false nếu ô trống hoặc túi đầy.</summary>
        public bool Unequip(string eqSlot, out ItemInstance item)
        {
            item = null;

            ItemInstance equipped = EquippedAt(eqSlot);
            if (equipped == null)
            {
                return false;
            }

            int freeSlot = FirstFreeSlot();
            if (freeSlot < 0)
            {
                return false;
            }

            equipped.Loc = ItemLocation.Tui;
            equipped.Slot = freeSlot;
            item = equipped;
            return true;
        }

        /// <summary>Duyệt mọi trang bị hiện đang mặc trên nhân vật.</summary>
        public IEnumerable<ItemInstance> Equipped()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Loc == ItemLocation.Mac)
                {
                    yield return _items[i];
                }
            }
        }

        private bool IsBagSlotOccupied(int slot)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item.Loc == ItemLocation.Tui && item.Slot == slot)
                {
                    return true;
                }
            }

            return false;
        }

        private int FindIndexByUid(long uid)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Uid == uid)
                {
                    return i;
                }
            }

            return -1;
        }

        private static void SortBySlotAscending(List<ItemInstance> list)
        {
            for (int i = 1; i < list.Count; i++)
            {
                ItemInstance key = list[i];
                int j = i - 1;
                while (j >= 0 && list[j].Slot > key.Slot)
                {
                    list[j + 1] = list[j];
                    j--;
                }

                list[j + 1] = key;
            }
        }

        private static void SortByQtyThenSlotAscending(List<ItemInstance> list)
        {
            for (int i = 1; i < list.Count; i++)
            {
                ItemInstance key = list[i];
                int j = i - 1;
                while (j >= 0 && (list[j].Qty > key.Qty || (list[j].Qty == key.Qty && list[j].Slot > key.Slot)))
                {
                    list[j + 1] = list[j];
                    j--;
                }

                list[j + 1] = key;
            }
        }
    }
}
