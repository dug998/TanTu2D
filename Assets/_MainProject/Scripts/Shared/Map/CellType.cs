namespace Game.Shared.Map
{
    /// <summary>Loại ô va chạm. Serialize dạng byte — không đổi số của mục đã có.</summary>
    public enum CellType : byte
    {
        Empty = 0,
        Solid = 1
    }
}
