namespace Game.Client.Rig
{
    /// <summary>Tên 8 hoạt ảnh bắt buộc của bộ xương nhân vật (docs/A0_KY_THUAT.md §6).</summary>
    public static class RigClipNames
    {
        public const string Idle = "idle";
        public const string Run = "run";
        public const string Attack = "attack";
        public const string Cast = "cast";
        public const string Hurt = "hurt";
        public const string Die = "die";
        public const string Meditate = "meditate";
        public const string Ride = "ride";

        /// <summary>Danh sách 8 hoạt ảnh theo thứ tự phím 1–8.</summary>
        public static readonly string[] All =
        {
            Idle,
            Run,
            Attack,
            Cast,
            Hurt,
            Die,
            Meditate,
            Ride
        };
    }
}
