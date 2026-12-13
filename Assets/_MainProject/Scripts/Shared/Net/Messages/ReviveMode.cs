namespace Game.Shared.Net.Messages
{
    /// <summary>Hình thức hồi sinh trong gói DEATH và REVIVE (file 27 §3).</summary>
    public enum ReviveMode : byte
    {
        DiemHoiSinh = 0,
        TaiCho = 1
    }
}
