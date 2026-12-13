using Game.Server.Db;
using Game.Server.Net;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    /// <summary>Nhân vật đang trong thế giới. Chỉ luồng game đọc/ghi.</summary>
    public sealed class PlayerEntity
    {
        public PlayerEntity(ClientSession session, PlayerRecord record, float speed, long hpMax)
        {
            Session = session;
            Record = record;
            Speed = speed;
            HpMax = hpMax;
            X = record.X;
            Y = record.Y;
            Dir = MoveDir.Stop;
        }

        public ClientSession Session { get; }
        public PlayerRecord Record { get; }
        public long Id => Record.PlayerId;
        public string Name => Record.Name;
        public MapInstance Map { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public byte Dir { get; set; }

        /// <summary>Hướng nhìn cuối cùng (giữ khi dừng để client quay mặt đúng).</summary>
        public byte FacingDir { get; set; }

        public float Speed { get; }
        public long HpMax { get; }

        /// <summary>Có đổi vị trí/hướng từ lần phát ENTITY_MOVE trước.</summary>
        public bool MoveDirty { get; set; }

        /// <summary>Có đổi vị trí từ lần lưu DB trước.</summary>
        public bool SaveDirty { get; set; }

        public EntityView ToView()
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
                Hp = Record.Hp,
                HpMax = HpMax,
                Level = (byte)Record.Level
            };
        }

        public EntityMove ToMove(long nowMs)
        {
            return new EntityMove { EntityId = Id, X = X, Y = Y, Dir = Dir, Speed = Speed, T = nowMs };
        }

        public PositionSave ToSave()
        {
            return new PositionSave(Id, Map?.Def.Id ?? Record.MapId, (int)System.MathF.Round(X), (int)System.MathF.Round(Y));
        }
    }
}
