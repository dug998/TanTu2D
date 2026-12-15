using System.Collections.Generic;
using Game.Server.Data;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    internal sealed class QuaDeu : BossFlow
    {
        private readonly long _period;
        private readonly int _warning;
        private readonly int _threshold;
        private long _next;
        private bool _announced;
        private readonly Dictionary<long, int> _bonuses = new();
        private readonly Dictionary<long, List<KeyValuePair<string, int>>> _pending = new();

        protected override void OnContribution(PlayerEntity player)
        {
            _bonuses[player.Id] = player.Equip.Drop;
        }

        internal override void OnEnter(PlayerEntity p, long now)
        {
            base.OnEnter(p, now);
            if (_pending.Remove(p.Id, out var rolled))
            {
                Reward(p, now, rolled);
            }
        }

        public QuaDeu(MapInstance map, BossDef def, long start) : base(map, def)
        {
            var args = def.Mechanic.Parameters;
            _period = args["chu_ky_phut"] * 60000L;
            _threshold = args["nguong_st_bp"];
            _warning = args["bao_truoc_giay"];
            // Lớp 1 tính cả ngày, không giới hạn khung giờ của activity.
            _next = start + (map.Data.BossFirstSpawnSec > 0 ? map.Data.BossFirstSpawnSec * 1000L : _period);
        }

        protected override void Schedule(long now)
        {
            if (Mob is { IsDead: false })
            {
                return;
            }
            if (now >= _next)
            {
                Spawn(now);
            }
            else if (!_announced && now >= _next - _warning * 1000L)
            {
                _announced = true;
                Notice($"{Def.Template.Ten} sắp xuất hiện!", now);
                Map.Broadcast(PacketCodec.Encode(Op.BossWarn, 0, now, new BossWarn
                {
                    BossId = Def.Id, X = Center.X, Y = Center.Y, Sec = (int)((_next - now + 999) / 1000)
                }));
            }
        }

        protected override void OnVictory(long now)
        {
            _announced = false;
            _next = now + _period;
            foreach (var (id, amount) in Damage)
            {
                if (amount * 10000 < Mob.HpMax * _threshold)
                {
                    continue;
                }
                if (Map.TryGetPlayer(id, out var p))
                {
                    Reward(p, now);
                }
                else
                {
                    // Đã đủ sát thương nhưng vừa rời map. Quay đúng một lần, giữ kết quả trong RAM tới khi trở lại.
                    _pending[id] = LootFlow.RollBoss(Mob, _bonuses[id]);
                }
            }
            _bonuses.Clear();
        }
    }
}
