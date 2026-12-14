using System.Collections.Generic;
using Game.Server.Db;
using Game.Server.Net;
using Game.Shared.Combat;
using Game.Shared.Cultivation;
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
        }

        public ClientSession Session { get; }
        public PlayerRecord Record { get; }
        public override EntityKind Kind => EntityKind.Player;
        public override string Name => Record.Name;

        /// <summary>Tầm đánh thường theo kiểu đánh của phái (chưa vào phái: cận chiến).</summary>
        public float AttackRange { get; set; } = MeleeRange;

        /// <summary>Hệ số đánh thường của phái (sect.danh_thuong_bp).</summary>
        public int NormalAttackBp { get; set; } = StatBlock.BaseBp;

        public long NextAttackMs { get; set; }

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

        /// <summary>Quái không nhắm tới: đã chết hoặc đang độ kiếp (miễn mọi sát thương ngoài sét, file 33 §4.4).</summary>
        public bool Untargetable => IsDead || Kiep != null;

        public override EntityView ToView()
        {
            return new EntityView
            {
                Id = Id,
                Kind = EntityKind.Player,
                TemplateId = Record.Gender == "F" ? "CHR_ALL_F_T0" : "CHR_ALL_M_T0",
                Name = Name,
                X = X,
                Y = Y,
                Dir = FacingDir,
                Hp = Hp,
                HpMax = HpMax,
                Level = (byte)Record.Level,
                Elem = (byte)Element
            };
        }

        public PlayerSave ToSave(bool clearSkills = false)
        {
            CultivationState c = Record.Cultivation;
            IReadOnlyDictionary<string, int> skills = SkillsDirty
                ? new Dictionary<string, int>(SkillLevels)
                : null;
            return new PlayerSave(Id, Map?.Def.Id ?? Record.MapId, (int)System.MathF.Round(X), (int)System.MathF.Round(Y),
                c.Level, RealmId, c.TuVi, c.TichTru, c.PhaChuongTichLuyBp, c.KiepThatBai, Record.SectId, skills, clearSkills);
        }
    }
}
