namespace Game.Shared.Item
{
    /// <summary>Một dòng rơi vật phẩm từ drop_pool.csv (file 25 §2.1).</summary>
    public class DropRow
    {
        public string PoolId { get; set; }
        public string ItemId { get; set; }
        public int TiLeBp { get; set; }
        public int SlMin { get; set; }
        public int SlMax { get; set; }
        public string DieuKien { get; set; }
    }
}
