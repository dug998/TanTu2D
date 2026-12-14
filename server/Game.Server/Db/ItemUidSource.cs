using System.Threading;

namespace Game.Server.Db
{
    /// <summary>
    /// Nguồn cấp item_uid tăng dần an toàn đa luồng (<see cref="Interlocked"/>),
    /// khởi tạo từ <c>SELECT COALESCE(MAX(item_uid), 0) FROM player_item</c> lúc server khởi động.
    /// </summary>
    public sealed class ItemUidSource
    {
        private static ItemUidSource _shared = new ItemUidSource(0);

        private long _lastUid;

        public ItemUidSource(long initialMax = 0)
        {
            _lastUid = initialMax;
        }

        /// <summary>Nguồn uid dùng chung của tiến trình server (được đặt lúc khởi động).</summary>
        public static ItemUidSource Shared => Volatile.Read(ref _shared);

        /// <summary>Đặt nguồn uid dùng chung (gọi lúc server bật sau khi đọc max item_uid từ DB).</summary>
        public static void SetShared(ItemUidSource source)
        {
            if (source != null)
            {
                Volatile.Write(ref _shared, source);
            }
        }

        /// <summary>Cấp một item_uid mới duy nhất.</summary>
        public long Next() => Interlocked.Increment(ref _lastUid);
    }
}
