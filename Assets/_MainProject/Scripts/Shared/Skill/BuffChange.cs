namespace Game.Shared.Skill
{
    /// <summary>Kết quả thay đổi khi áp dụng hoặc gỡ bỏ buff trong <see cref="BuffSet"/>.</summary>
    public enum BuffChange : byte
    {
        Added = 0,
        Refreshed = 1,
        Ignored = 2,
        Removed = 3
    }
}
