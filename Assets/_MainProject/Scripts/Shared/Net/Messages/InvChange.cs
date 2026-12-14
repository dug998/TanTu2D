namespace Game.Shared.Net.Messages
{
    /// <summary>Một thay đổi vật phẩm trong gói INV_DELTA.</summary>
    public struct InvChange
    {
        public long Uid;
        public bool Removed;
        /// <summary>Dữ liệu vật phẩm mới; khi Removed là true sẽ ghi như ItemView rỗng mặc định.</summary>
        public ItemView Item;
    }
}
