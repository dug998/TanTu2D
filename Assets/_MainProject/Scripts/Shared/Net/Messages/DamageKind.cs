namespace Game.Shared.Net.Messages
{
    /// <summary>Loại sát thương hiển thị trong gói DAMAGE (file 27 §3).</summary>
    public enum DamageKind : byte
    {
        Thuong = 0,
        Bao = 1,
        Khac = 2,
        BiKhac = 3,
        Dot = 4,
        Ne = 5,
        Mien = 6,
        Chan = 7,
        Hoi = 8
    }
}
