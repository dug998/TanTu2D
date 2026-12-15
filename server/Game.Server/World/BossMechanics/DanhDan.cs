using Game.Server.Data;
using Game.Shared.Item;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    internal sealed class DanhDan : BossFlow
    {
        private const string Pill = "PIL_HP_1";
        private const string Quest = "QST_L1_01";
        private bool _lost;

        public DanhDan(MapInstance map, BossDef def) : base(map, def) { }

        internal static bool CanEnter(PlayerEntity p, long now)
        {
            return p.Quests.Entries.TryGetValue(Quest, out var q) &&
                (q.State == QuestProgress.Active && q.Step == 2 || q.State == QuestProgress.Paid
                && (!p.World.ReplayDays.TryGetValue(p.Id, out long day) || day != CurrencyRules.DayKey(now)));
        }

        internal override void OnEnter(PlayerEntity p, long now)
        {
            _lost = false;
            if (p.Quests.Entries.TryGetValue(Quest, out var q) && q.State == QuestProgress.Paid)
            {
                p.World.ReplayDays[p.Id] = CurrencyRules.DayKey(now);
            }
            if (!Spawn(now))
            {
                Reset(now);
            }
        }

        internal override bool OnLoss(PlayerEntity p, long now)
        {
            int loss = (int)(p.Bag.CountOf(Pill) * (long)Def.Mechanic.Parameters["thua_mat_bp"] / 10000);
            if (loss > 0 && PlayerItems.TakeItem(Map.Data, p, Pill, loss, Def.Id))
            {
                p.World.HeldPills.TryGetValue(p.Id, out int previous);
                p.World.HeldPills[p.Id] = previous + loss;
            }
            _lost = true;
            return false;
        }

        protected override void Schedule(long now)
        {
            if (_lost && Map.Players.Count > 0)
            {
                _lost = false;
                var p = Map.Players[0];
                if (p.IsDead)
                {
                    Map.Revive(p, ReviveMode.DiemHoiSinh);
                }
                p.World.LeaveInstance(p);
            }
        }

        protected override void OnVictory(long now)
        {
            if (_lost || Map.Players.Count == 0)
            {
                return;
            }
            var p = Map.Players[0];
            if (p.World.HeldPills.Remove(p.Id, out int pills)
                && !PlayerItems.GiveItem(Map.Data, p, Pill, pills, Def.Id, Map.Random, p.World.ItemUids))
            {
                LootFlow.DropPrivate(p, Mob, Pill, now, pills);
            }
            Reward(p, now);
            ExitAt = now + 10000;
        }
    }
}
