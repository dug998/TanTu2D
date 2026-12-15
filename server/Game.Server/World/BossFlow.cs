using System;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    public abstract class BossFlow
    {
        private static readonly Dictionary<string, Func<MapInstance, BossDef, long, BossFlow>> Factories = new()
        {
            ["DANH_DAN"] = (map, def, _) => new DanhDan(map, def),
            ["QUA_DEU"] = (map, def, start) => new QuaDeu(map, def, start),
            ["DANH_DU"] = (map, def, _) => new DanhDu(map, def)
        };

        protected BossFlow(MapInstance map, BossDef def)
        {
            Map = map;
            Def = def;
            Center = map.Standable(map.Def.CsvToWorldX(def.Spot.X), map.Def.CsvToWorldY(def.Spot.Y));
        }

        internal static BossFlow Create(MapInstance map, long start)
        {
            foreach (BossDef def in map.Data.Bosses.Values)
            {
                if (def.Spot.MapId == map.Def.Id && def.Phases.Count > 0
                    && Factories.TryGetValue(def.Mechanic.Code, out var create))
                {
                    return create(map, def, start);
                }
            }
            return null;
        }

        protected MapInstance Map { get; }
        public BossDef Def { get; }
        public Vec2 Center { get; }
        public MobEntity Mob { get; private set; }
        public BossPhaseDef Phase => Def.Phases[_phase];
        protected Dictionary<long, long> Damage { get; } = new();
        protected long ExitAt { get; set; }
        private int _phase;
        private long? _started;
        private long _lastHit;
        private bool _rewarded;

        public bool Spawn(long now)
        {
            if (Mob is { IsDead: false } || !Map.Data.TryGetAiProfile(Def.Template.AiProfile, out var profile))
            {
                return false;
            }
            var spawn = new SpawnDef(Map.Def.Id, Def.Id, Def.Spot.X, Def.Spot.Y, 0, Def.Id, 1, 0, 0);
            Mob = new MobEntity(Def.Template, profile, spawn, Center.X, Center.Y)
            {
                X = Center.X, Y = Center.Y, Map = Map, Boss = this,
                RealmIndex = Map.Data.TryGetLevel(Def.Template.Level, out var stats) ? stats.RealmIndex : 0
            };
            _rewarded = false;
            ExitAt = 0;
            Map.ReplaceBoss(Mob, now);
            Reset(now);
            return true;
        }

        public void Reset(long now)
        {
            MobSkillFlow.Finish(Mob, true, now);
            Damage.Clear();
            _started = null;
            Mob.TargetId = 0;
            Mob.Aggro.Clear();
            Mob.Buffs.Clear();
            Mob.Shield = 0;
            Mob.Cooldowns?.Clear();
            Mob.NextAttackMs = now;
            Mob.Stats.Atk = Def.Template.Cong;
            Mob.X = Center.X;
            Mob.Y = Center.Y;
            Mob.MoveDirty = true;
            Map.HealFull(Mob, now);
            MobBrain.StartIdle(Mob, Map.Random, now);
            EnterPhase(0, now);
        }

        public void OnDamage(PlayerEntity p, long amount, long now)
        {
            if (_rewarded || amount <= 0)
            {
                return;
            }
            if (!_started.HasValue)
            {
                _started = _lastHit = now;
            }
            if (Mob.DistanceTo(p) <= 15)
            {
                _lastHit = now;
            }
            Damage[p.Id] = Damage.GetValueOrDefault(p.Id) + amount;
            OnContribution(p);
            while (!Mob.IsDead && _phase + 1 < Def.Phases.Count
                && Mob.Hp * 10000 <= Mob.HpMax * Def.Phases[_phase + 1].ThresholdBp)
            {
                EnterPhase(_phase + 1, now);
            }
        }

        private void EnterPhase(int index, long now)
        {
            _phase = index;
            foreach (string id in Phase.Effects)
            {
                if (Map.Data.Skills.TryGetEffect(id, out var effect))
                {
                    MobSkillFlow.Apply(Mob, Mob, effect, now);
                }
            }
            SendState(now);
            OnPhase(now);
        }

        internal void SendState(long now, PlayerEntity to = null)
        {
            var msg = new BossState
            {
                BossId = Def.Id, EntityId = Mob.Id, Phase = Phase.Phase, HpPctBp = (int)(Mob.Hp * 10000 / Mob.HpMax)
            };
            if (to == null)
            {
                Map.Broadcast(PacketCodec.Encode(Op.BossState, 0, now, msg));
            }
            else
            {
                to.Session.Send(Op.BossState, 0, msg);
            }
        }

        protected void Notice(string text, long now)
        {
            Map.Broadcast(PacketCodec.Encode(Op.Notice, 0, now, new NoticeMsg { Kind = NoticeKind.HeThong, TextId = text }));
        }

        internal void Tick(long now)
        {
            if (ExitAt > 0 && now >= ExitAt && Map.Players.Count > 0)
            {
                var player = Map.Players[0];
                ExitAt = 0;
                player.World.LeaveInstance(player);
                return;
            }

            Schedule(now);
            if (Mob == null || Mob.IsDead)
            {
                return;
            }
            if (_started == null && Mob.State == MobState.Engaged)
            {
                _started = _lastHit = now;
            }
            if (_started is not long start)
            {
                return;
            }
            if (Def.ResetMs > 0 && now - _lastHit >= Def.ResetMs)
            {
                Reset(now);
                return;
            }
            if (Def.EnrageMs > 0 && now - start >= Def.EnrageMs)
            {
                long stages = 1 + (now - start - Def.EnrageMs) / 60000;
                Mob.Stats.Atk = Def.Template.Cong * (10000 + stages * Def.EnrageBp) / 10000;
            }
        }

        internal void Defeated(long now)
        {
            if (_rewarded)
            {
                return;
            }
            _rewarded = true;
            OnVictory(now);
        }

        protected void Reward(PlayerEntity p, long now, List<KeyValuePair<string, int>> rolled = null)
        {
            LootFlow.DropBoss(Mob, p, now, rolled ?? LootFlow.RollBoss(Mob, p.Equip.Drop));
            if (p.World != null)
            {
                QuestFlow.OnActivityCleared(p, Def.Spot.Activity);
            }
        }

        protected virtual void OnContribution(PlayerEntity player) { }

        internal virtual void OnEnter(PlayerEntity p, long now)
        {
            if (Mob != null && Mob.Visible && !Mob.IsDead)
            {
                SendState(now, p);
            }
        }

        protected virtual void Schedule(long now) { }
        protected virtual void OnPhase(long now) { }
        internal virtual bool OnLoss(PlayerEntity p, long now) => false;
        internal virtual bool CheckPlayer(PlayerEntity p, long now) => false;
        protected abstract void OnVictory(long now);
    }
}
