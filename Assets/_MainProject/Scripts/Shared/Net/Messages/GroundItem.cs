namespace Game.Shared.Net.Messages
{
    /// <summary>Thông tin một vật phẩm rơi trên mặt đất.</summary>
    public struct GroundItem
    {
        public long GroundId;
        public string ItemId;
        public int Qty;
        public byte Pham;
        public byte Quality;
        public float X;
        public float Y;
        public long OwnerId;
        /// <summary>Thời gian còn khóa quyền nhặt cho chủ (ms), 0 = ai cũng nhặt được.</summary>
        public int OwnerRemainMs;
    }
}
