namespace Game.Shared.Net.Messages
{
    /// <summary>Một mặt hàng bày bán trong cửa hàng NPC.</summary>
    public struct ShopEntry
    {
        public string ItemId;
        public long Price;
        public string Currency;
        public byte RealmReq;
        /// <summary>Số lượng còn được mua (-1 = không giới hạn).</summary>
        public short Remain;
    }
}
