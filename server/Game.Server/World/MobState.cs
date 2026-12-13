namespace Game.Server.World
{
    /// <summary>Trạng thái AI quái (file 20 §2.1).</summary>
    public enum MobState : byte
    {
        Idle = 0,
        Patrol = 1,

        /// <summary>Đuổi theo và đánh mục tiêu đứng đầu bảng thù.</summary>
        Engaged = 2,

        /// <summary>Chạy về tâm khu ×1,5 tốc, miễn sát thương; tới nơi hồi đầy HP, xóa bảng thù.</summary>
        Return = 3,

        /// <summary>Vừa chết, nằm 2 giây cho client phát hoạt ảnh chết.</summary>
        Dead = 4,

        /// <summary>Đã biến mất, chờ hồi sinh theo spawn.hoi_sinh_giay.</summary>
        Gone = 5
    }
}
