namespace Game.Shared.Net.Messages
{
    /// <summary>Thao tác cập nhật hiệu ứng (buff/debuff) trên thực thể.</summary>
    public enum BuffOp : byte
    {
        Add = 0,
        Refresh = 1,
        Remove = 2
    }
}
