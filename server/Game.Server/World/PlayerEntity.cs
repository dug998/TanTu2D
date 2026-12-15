using System.Collections.Generic;
using Game.Server.Db;
using Game.Server.Net;
using Game.Shared.Combat;
using Game.Shared.Cultivation;
using Game.Shared.Item;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    /// <summary>Nhân vật đang trong thế giới. Chỉ luồng game đọc/ghi.</summary>
    public sealed class PlayerEntity : Combatant
    {
        /// <summary>Đánh thường 1 đòn mỗi 0,8 giây (file 01 §3).</summary>
        public const int NormalAttackCooldownMs = 800;

        public const float MeleeRange = 1.5f;
        public const float RangedRange = 5f;

        public PlayerEntity(ClientSession session, PlayerRecord record) : base(record.PlayerId)
        {
            Session = session;
            Record = record;
            X = record.X;
            Y = record.Y;
            foreach (KeyValuePair<string, int> pair in record.Skills)
            {
                SkillLevels[pair.Key] = pair.Value;
            }

            Bag = PlayerItems.BuildInventory(record.BagCapacity, record.Items);
            Lt = record.Lt;
            LtKhoa = record.LtKhoa;
            foreach (KeyValuePair<string, (long ky, int daMua)> pair in record.ShopBought)
            {
                ShopBought[pair.Key] = pair.Value;
            }
        }

        public ClientSession Session { get; }
        public PlayerQuests Quests => Record.Quests;
        public PlayerRecord Record { get; }

        /// <summary>Thế giới đang chứa người chơi (dùng để phát thông báo kênh Thế giới).</summary>
        public long NextGateMs { get; set; }
        public long NextGateNoticeMs { get; set; }
        public string ReturnMapId { get; set; }
        public float ReturnX { get; set; }
        public float ReturnY { get; set; }

        public GameWorld World { get; set; }
        public override EntityKind Kind => EntityKind.Player;
        public override string Name => Record.Name;

        /// <summary>Tầm đánh thường theo kiểu đánh của phái (chưa vào phái: cận chiến).</summary>
        public float AttackRange { get; set; } = MeleeRange;

        /// <summary>Hệ số đánh thường của phái (sect.danh_thuong_bp).</summary>
        public int NormalAttackBp { get; set; } = StatBlock.BaseBp;

        public long NextAttackMs { get; set; }

        /// <summary>Mốc sớm nhất được cường hóa lần tiếp theo (khóa 500 ms, file 04 §3.7).</summary>
        public long NextEnhanceMs { get; set; } = long.MinValue;

        /// <summary>Cảnh giới của cấp hiện tại (level_exp.realm_id), đặt ở <see cref="PlayerProgress.ApplyLevelStats"/>.</summary>
        public string RealmId { get; set; } = "REALM_00";

        /// <summary>Có đổi vị trí / tu vi từ lần lưu DB trước.</summary>
        public bool SaveDirty { get; set; }

        /// <summary>Các chiêu đã học: skill_id → cấp (1–10).</summary>
        public Dictionary<string, int> SkillLevels { get; } = new Dictionary<string, int>();

        /// <summary>Mốc hết hồi chiêu (ms Unix) theo skill_id.</summary>
        public Dictionary<string, long> SkillReadyMs { get; } = new Dictionary<string, long>();

        /// <summary>Có chiêu mới hoặc lên cấp chiêu cần lưu DB.</summary>
        public bool SkillsDirty { get; set; }

        /// <summary>Tỉ lệ hồi linh lực cộng thêm từ công pháp bị động (bp mỗi 5 giây).</summary>
        public int MpRegenBonusBp { get; set; }

        /// <summary>Phiên độ Thiên Kiếp đang chạy, null = không độ kiếp.</summary>
        public KiepSession Kiep { get; set; }

        /// <summary>Hành trang và 10 ô trang bị đang mặc.</summary>
        public Inventory Bag { get; set; }

        public long Lt { get; set; }
        public long LtKhoa { get; set; }

        /// <summary>Có đổi túi đồ, tiền tệ hoặc giới hạn mua shop cần lưu DB.</summary>
        public bool ItemsDirty { get; set; }

        /// <summary>Mốc hết hồi chiêu nhóm vật phẩm (ms Unix), ví dụ THUOC_HP / THUOC_MP.</summary>
        public Dictionary<string, long> ItemGroupReadyMs { get; } = new Dictionary<string, long>();

        /// <summary>Số lượng đã mua theo kỳ cho mặt hàng có giới hạn (khóa shopId|itemId).</summary>
        public Dictionary<string, (long ky, int daMua)> ShopBought { get; } = new Dictionary<string, (long ky, int daMua)>();

        /// <summary>Tổng chỉ số cộng thêm từ toàn bộ trang bị đang mặc.</summary>
        public EquipBonus Equip { get; set; } = new EquipBonus();

        /// <summary>Quái không nhắm tới: đã chết hoặc đang độ kiếp (miễn mọi sát thương ngoài sét, file 33 §4.4).</summary>
        public bool Untargetable => IsDead || Kiep != null;

        public override EntityView ToView()
        {
            ItemInstance weapon = Bag.EquippedAt("VK");
            return new EntityView
            {
                Id = Id,
                MountId = Quests.Riding,
                Kind = EntityKind.Player,
                TemplateId = Record.Gender == "F" ? "CHR_ALL_F_T0" : "CHR_ALL_M_T0",
                Name = Name,
                X = X,
                Y = Y,
                Dir = FacingDir,
                Hp = Hp,
                HpMax = HpMax,
                Level = (byte)Record.Level,
                Elem = (byte)Element,
                WeaponEnhance = weapon != null ? (byte)weapon.Enhance : (byte)0,
                WeaponPham = weapon != null ? (byte)weapon.Pham : (byte)0
            };
        }

        internal void ClearSaveFlags()
        {
            SaveDirty = false;
            SkillsDirty = false;
            ItemsDirty = false;
            Quests.Dirty = false;
        }

        public PlayerSave ToSave(bool clearSkills = false)
        {
            CultivationState c = Record.Cultivation;
            IReadOnlyDictionary<string, int> skills = SkillsDirty
                ? new Dictionary<string, int>(SkillLevels)
                : null;
            List<ItemInstance> itemsSnapshot = null;
            Dictionary<string, (long ky, int daMua)> shopSnapshot = null;
            if (ItemsDirty)
            {
                itemsSnapshot = new List<ItemInstance>(Bag.Items.Count);
                for (int i = 0; i < Bag.Items.Count; i++)
                {
                    itemsSnapshot.Add(Bag.Items[i].Clone());
                }

                if (ShopBought.Count > 0)
                {
                    shopSnapshot = new Dictionary<string, (long ky, int daMua)>(ShopBought);
                }
            }

            return new PlayerSave(
                Id,
                ReturnMapId ?? Map?.Def.Id ?? Record.MapId,
                (int)System.MathF.Round(ReturnMapId == null ? X : ReturnX),
                (int)System.MathF.Round(ReturnMapId == null ? Y : ReturnY),
                c.Level,
                RealmId,
                c.TuVi,
                c.TichTru,
                c.PhaChuongTichLuyBp,
                c.KiepThatBai,
                Record.SectId,
                skills,
                clearSkills,
                Hp,
                Mp,
                ItemsDirty,
                Bag.Capacity,
                Lt,
                LtKhoa,
                itemsSnapshot,
                shopSnapshot,
                Quests.Snapshot());
        }
    }
}
