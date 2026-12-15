using Game.Server.Data;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Skill;

namespace Game.Server.World
{
    internal sealed class DanhDu : BossFlow
    {
        private const float Radius = 8f;
        public DanhDu(MapInstance map, BossDef def) : base(map, def) { }

        internal override void OnEnter(PlayerEntity p, long now)
        {
            if (Map.IsDuel)
            {
                Spawn(now);
            }
        }

        internal override bool CheckPlayer(PlayerEntity p, long now)
        {
            if (Map.IsDuel)
            {
                Limit(p);
                return true;
            }
            if (!p.Untargetable && p.DistanceTo(Center.X, Center.Y) <= 3
                && p.Quests.Entries.TryGetValue("QST_L1_02", out var q) && q.State == QuestProgress.Active && q.Step == 2)
            {
                p.World.ChangeMap(p, Map.Def, p.X, p.Y, reload: true, duel: true);
                return true;
            }
            return false;
        }

        internal void Limit(Combatant actor)
        {
            var delta = new Vec2(actor.X, actor.Y) - Center;
            if (delta.LengthSquared <= Radius * Radius)
            {
                return;
            }
            Vec2 edge = SkillGeometry.Normalize(delta) * (Radius - 0.001f);
            Vec2 next = Map.Slide(Center.X, Center.Y, edge.X, edge.Y);
            actor.X = next.X;
            actor.Y = next.Y;
            actor.MoveDirty = true;
        }

        protected override void OnPhase(long now)
        {
            if (Phase.Phase == 2)
            {
                Notice("Sư huynh cố lên!", now);
            }
        }

        internal override bool OnLoss(PlayerEntity p, long now)
        {
            if (!Map.IsDuel)
            {
                return false;
            }
            p.Hp = 1;
            p.SaveDirty = true;
            Reset(now);
            Map.Broadcast(PacketCodec.Encode(Op.EntitySpawn, 0, now, new EntitySpawn { Entity = p.ToView() }));
            return true;
        }

        protected override void OnVictory(long now)
        {
            if (Map.IsDuel && Map.Players.Count > 0)
            {
                Reward(Map.Players[0], now);
                ExitAt = now + 10000;
            }
        }
    }
}
