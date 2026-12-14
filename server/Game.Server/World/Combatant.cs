using Game.Shared.Combat;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Skill;

namespace Game.Server.World
{
    /// <summary>
    /// Thực thể đánh được và bị đánh (người chơi, quái). Chỉ luồng game đọc/ghi.
    /// Trạng thái chiến đấu theo file 01 §5: vào khi gây/nhận sát thương, thoát sau 6 giây yên.
    /// </summary>
    public abstract class Combatant
    {
        public const int CombatTimeoutMs = 6000;

        protected Combatant(long id)
        {
            Id = id;
            Dir = MoveDir.Stop;
            LastCombatMs = long.MinValue / 2;
        }

        public long Id { get; }
        public abstract EntityKind Kind { get; }
        public abstract string Name { get; }
        public MapInstance Map { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public byte Dir { get; set; }

        /// <summary>Hướng nhìn cuối cùng (giữ khi dừng để client quay mặt đúng).</summary>
        public byte FacingDir { get; set; }

        /// <summary>Tốc chạy hiện tại (ô/giây), gửi trong ENTITY_MOVE.</summary>
        public float Speed { get; set; }

        public long Hp { get; set; }
        public long HpMax { get; set; }
        public long Mp { get; set; }
        public long MpMax { get; set; }
        public BuffSet Buffs { get; } = new BuffSet();
        public StatBlock Stats { get; set; }
        public int Level { get; set; }

        /// <summary>Số thứ tự cảnh giới R (0–7) cho áp chế bước 5.</summary>
        public int RealmIndex { get; set; }

        public Element Element { get; set; }
        public bool IsDead => Hp <= 0;
        public long LastCombatMs { get; set; }

        /// <summary>Có đổi vị trí/hướng từ lần phát ENTITY_MOVE trước.</summary>
        public bool MoveDirty { get; set; }

        /// <summary>Đang miễn mọi sát thương (quái đang quay về – file 20 §2.1).</summary>
        public virtual bool Immune => false;

        public bool InCombat(long nowMs) => nowMs - LastCombatMs < CombatTimeoutMs;

        public abstract EntityView ToView();

        public EntityMove ToMove(long nowMs)
        {
            return new EntityMove { EntityId = Id, X = X, Y = Y, Dir = Dir, Speed = Speed, T = nowMs };
        }

        public float DistanceTo(Combatant other) => DistanceTo(other.X, other.Y);

        public float DistanceTo(float x, float y)
        {
            float dx = x - X;
            float dy = y - Y;
            return System.MathF.Sqrt(dx * dx + dy * dy);
        }
    }
}
