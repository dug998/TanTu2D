using System.Collections.Generic;
using Game.Server.Data;
using Game.Shared.Combat;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    /// <summary>Một con quái sinh từ một dòng spawn.csv. Chỉ luồng game đọc/ghi; AI ở <see cref="MobBrain"/>.</summary>
    public sealed class MobEntity : Combatant
    {
        // Id quái tách khỏi id nhân vật (AUTO_INCREMENT trong DB) để client không lẫn.
        private const long FirstMobId = 1L << 40;
        private static long _nextId = FirstMobId;

        public MobEntity(MobDef def, AiProfileDef profile, SpawnDef spawn, float homeX, float homeY, MobRankDef rank = null, string name = null) : base(_nextId++)
        {
            Def = def;
            Profile = profile;
            Spawn = spawn;
            HomeX = homeX;
            HomeY = homeY;
            Level = def.Level;
            Element = ElementRules.Parse(def.He);
            RankDef = rank;
            Name = string.IsNullOrEmpty(name) ? def.Ten : name;
            Stats = BuildStats(def);
            if (rank != null)
            {
                Stats.Hp = Stats.Hp * rank.HpBp / StatBlock.BaseBp;
                Stats.Atk = Stats.Atk * rank.AtkBp / StatBlock.BaseBp;
                Stats.Def = Stats.Def * rank.DefBp / StatBlock.BaseBp;
            }
            TuVi = def.TuVi * (rank?.TuViBp ?? StatBlock.BaseBp) / StatBlock.BaseBp;
            HpMax = Stats.Hp;
            Hp = HpMax;
            BaseSpeed = MoveRules.SpeedFromBp(profile.SpeedBp);
            Speed = BaseSpeed;
            Rank = rank?.Id ?? def.Rank;
        }

        public BossFlow Boss { get; internal set; }
        public MobSkillWarn Warning { get; internal set; }
        internal long ImpactMs { get; set; }
        internal int HitsDuringCast { get; set; }
        internal Dictionary<string, long> Cooldowns { get; set; }
        public long Shield { get; internal set; }
        internal string ShieldBuff { get; set; }
        public MobDef Def { get; }
        public AiProfileDef Profile { get; }
        public SpawnDef Spawn { get; internal set; }
        public MobRankDef RankDef { get; }
        public long TuVi { get; }
        internal List<Vec2> Path { get; } = new List<Vec2>();
        internal int PathIndex { get; set; }
        internal long NextPathMs { get; set; }

        /// <summary>Hạng quái tra bảng drop_map (mặc định "THUONG").</summary>
        public string Rank { get; set; }

        /// <summary>Tâm khu (tọa độ thế giới) – chỗ quay về và tâm đi tuần.</summary>
        public float HomeX { get; internal set; }

        public float HomeY { get; internal set; }
        public float BaseSpeed { get; }
        public override EntityKind Kind => EntityKind.Mob;
        public override string Name { get; }
        public override bool Immune => State == MobState.Return;

        public MobState State { get; set; }

        /// <summary>Hết đứng yên (Idle), hết nằm xác (Dead), hoặc tới giờ hồi sinh (Gone).</summary>
        public long StateUntilMs { get; set; }

        public float PatrolX { get; set; }
        public float PatrolY { get; set; }
        public long TargetId { get; set; }
        public long NextAttackMs { get; set; }

        /// <summary>Lần cuối gây được sát thương (hoặc lúc bắt đầu đuổi) – quá bo_cuoc_ms thì bỏ cuộc.</summary>
        public long LastDealtMs { get; set; }

        /// <summary>Bảng thù: id người chơi → điểm (file 20 §2.2).</summary>
        public Dictionary<long, double> Aggro { get; } = new Dictionary<long, double>();

        public bool Visible => State != MobState.Gone;

        public override EntityView ToView()
        {
            return new EntityView
            {
                Id = Id,
                Kind = EntityKind.Mob,
                TemplateId = Def.Id,
                Name = Name,
                X = X,
                Y = Y,
                Dir = FacingDir,
                Hp = Hp,
                HpMax = HpMax,
                Level = (byte)Def.Level,
                Elem = (byte)Element,
                Rank = Rank switch { "TINH_ANH" => 1, "THU_LINH" => 2, "BOSS" => 3, _ => 0 },
                SizeBp = RankDef?.SizeBp ?? 10000
            };
        }

        /// <summary>
        /// Chỉ số quái: HP/Công/Thủ lấy từ mob.csv; Chính xác/Né tránh lấy chỉ số gốc cùng cấp (file 01 §1.3),
        /// bạo kích mặc định (TU_QUYET 13/12 M1b).
        /// </summary>
        private static StatBlock BuildStats(MobDef def)
        {
            StatBlock stats = StatCalculator.CalculateBaseStats(def.Level);
            stats.Hp = def.Hp;
            stats.Atk = def.Cong;
            stats.Def = def.Thu;
            return stats;
        }
    }
}
