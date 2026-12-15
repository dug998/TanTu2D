using System.Collections.Generic;
using Game.Shared.Cultivation;
using Game.Server.World;
using Game.Shared.Item;

namespace Game.Server.Db
{
    /// <summary>Các cột bảng player server dùng. Cấp, tu vi, tích trữ nằm trong <see cref="Cultivation"/>.</summary>
    public sealed class PlayerRecord
    {
        public const int DefaultBagCapacity = 30;
        public long PlayerId { get; set; }
        public long AccountId { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public int HairColor { get; set; }
        public string SectId { get; set; }
        public CultivationState Cultivation { get; } = new CultivationState();

        public int Level
        {
            get => Cultivation.Level;
            set => Cultivation.Level = value;
        }

        public long TuVi
        {
            get => Cultivation.TuVi;
            set => Cultivation.TuVi = value;
        }

        public string MapId { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public long Hp { get; set; }
        public long Mp { get; set; }
        public long LastLoginUnixMs { get; set; }

        /// <summary>Các chiêu đã học từ bảng player_skill (skill_id → cấp).</summary>
        public PlayerQuests Quests { get; set; } = new();
        public Dictionary<string, int> Skills { get; } = new Dictionary<string, int>();

        /// <summary>Số ô hành trang (cột player.tui_o).</summary>
        public int BagCapacity { get; set; } = DefaultBagCapacity;

        public long Lt { get; set; }
        public long LtKhoa { get; set; }

        /// <summary>Danh sách vật phẩm trong túi và đang mặc đọc từ bảng player_item.</summary>
        public List<ItemInstance> Items { get; } = new List<ItemInstance>();

        /// <summary>Lịch sử mua giới hạn shop đọc từ bảng player_shop_limit (khóa shopId|itemId).</summary>
        public Dictionary<string, (long ky, int daMua)> ShopBought { get; } = new Dictionary<string, (long ky, int daMua)>();
    }
}
