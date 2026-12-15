using Game.Shared.Item;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    /// <summary>Một vật phẩm đang nằm trên mặt đất trong bản đồ (file 06 §6.4).</summary>
    public sealed class LootDrop
    {
        public long GroundId { get; set; }
        public string ItemId { get; set; } = "";
        public int Qty { get; set; }
        public byte Pham { get; set; }
        public byte Quality { get; set; }

        /// <summary>Thể hiện trang bị đã sinh sẵn lúc rơi để giữ nguyên phẩm, độ tinh và dòng phụ; null với vật phẩm thường.</summary>
        public ItemInstance EquipInstance { get; set; }

        public float X { get; set; }
        public float Y { get; set; }
        public bool Private { get; set; }
        public long OwnerId { get; set; }
        public long OwnerUntilMs { get; set; }
        public long ExpireMs { get; set; }

        /// <summary>Chuyển sang cấu trúc gửi trong gói LOOT_SPAWN tại thời điểm <paramref name="nowMs"/>.</summary>
        public GroundItem ToGroundItem(long nowMs)
        {
            int ownerRemainMs = 0;
            if (OwnerId != 0 && OwnerUntilMs > nowMs)
            {
                long remain = OwnerUntilMs - nowMs;
                ownerRemainMs = remain > int.MaxValue ? int.MaxValue : (int)remain;
            }

            return new GroundItem
            {
                GroundId = GroundId,
                ItemId = ItemId ?? "",
                Qty = Qty,
                Pham = Pham,
                Quality = Quality,
                X = X,
                Y = Y,
                OwnerId = OwnerId,
                OwnerRemainMs = ownerRemainMs
            };
        }
    }
}
