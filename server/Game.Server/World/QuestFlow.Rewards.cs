using System;
using System.Collections.Generic;
using System.Linq;
using Game.Server.Data;
using Game.Server.Logging;
using Game.Server.Net;
using Game.Shared.Item;
using Game.Shared.Net;
using Game.Shared.Net.Messages;

namespace Game.Server.World
{
    public static partial class QuestFlow
    {
        // Mốc lời tàn hồn ngọc bội trong tan_hon_loi, chỉ phát lúc mở lần đầu.
        private static readonly Dictionary<string, string> SpiritMilestones = new()
        {
            [Pendant] = "VAO_NGUNGKHI", ["FEAT_KYNANG"] = "MO_KY_NANG",
            ["FEAT_TREO_MAY"] = "MO_TREO_MAY", ["FEAT_TOAKY"] = "MO_TOA_KY_CHO",
            ["FEAT_NV_TODOI"] = "MO_TO_DOI"
        };

        internal static void Unlock(PlayerEntity p, string code)
        {
            if (!p.Quests.Unlocks.Add(code))
            {
                return;
            }
            p.SaveDirty = p.Quests.Dirty = true;
            if (SpiritMilestones.TryGetValue(code, out string key) && p.World.Data.Quests.Spirit.TryGetValue(key, out string line))
            {
                p.Session.Send(Op.Notice, 0, new NoticeMsg { Kind = NoticeKind.TanHon, TextId = line });
            }
        }

        private static IEnumerable<(string Item, int Count)> Materials(string text)
        {
            foreach (string entry in text.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                string[] parts = entry.Split(':');
                yield return (parts[0], int.Parse(parts[1]));
            }
        }

        private static bool CanDeliver(PlayerEntity p, string text)
            => Materials(text).All(m => p.Bag.CountOf(m.Item) >= m.Count);

        private static string Pay(PlayerEntity p, QuestDef q, string delivery)
        {
            StaticData data = p.World.Data;
            // Mô phỏng cả giao và nhận trên bản sao để không mất nguyên liệu hoặc nhận thưởng lặp khi túi đầy.
            var items = new List<(string Code, int Qty)>();
            if (delivery.Length > 0 || q.Rewards.Any(r => r.Kind is "ITEM" or "EQUIP_GEN"))
            {
                var bag = PlayerItems.BuildInventory(p.Bag.Capacity, p.Bag.Items);
                foreach (var (item, count) in Materials(delivery))
                {
                    if (!bag.Consume(item, count, new(), new()))
                    {
                        return ErrorCode.NvChuaXong;
                    }
                }

                int equipment = 0;
                long fakeUid = 0;
                foreach (QuestRewardDef r in q.Rewards)
                {
                    if (r.Kind == "EQUIP_GEN")
                    {
                        var spec = r.Parameters.Split(';').Select(part => part.Split('=')).ToDictionary(a => a[0], a => a[1]);
                        string code = EquipCode.Make(int.Parse(spec["bac"]), int.Parse(spec["pham"]));
                        // quest_reward ghi GIAY, mã ô trong equip_base là GI.
                        string slot = spec["o"] == "GIAY" ? "GI" : spec["o"];
                        if (!EquipSlots.IsValid(slot) || !EquipCode.TryParse(code, out _, out _))
                        {
                            return ErrorCode.KhongHopLe;
                        }
                        items.Add(($"{code}_{slot}", (int)r.Count));
                        equipment += (int)r.Count;
                    }
                    if (r.Kind == "ITEM")
                    {
                        if (!data.Items.TryGetItem(r.Code, out var row))
                        {
                            return ErrorCode.KhongCoVatPham;
                        }
                        int max = Math.Max(1, row.StackMax);
                        if (!bag.CanAdd(r.Code, (int)r.Count, max))
                        {
                            return ErrorCode.TuiDay;
                        }
                        bag.AddStack(r.Code, (int)r.Count, max, () => --fakeUid, new());
                        items.Add((r.Code, (int)r.Count));
                    }
                }
                if (bag.FreeSlots < equipment)
                {
                    return ErrorCode.TuiDay;
                }
            }

            foreach (var (item, count) in Materials(delivery))
            {
                PlayerItems.TakeItem(data, p, item, count, q.Id);
            }
            foreach (var (item, count) in items)
            {
                PlayerItems.GiveItem(data, p, item, count, q.Id, p.Map.Random, p.World.ItemUids);
            }
            foreach (QuestRewardDef r in q.Rewards)
            {
                switch (r.Kind)
                {
                    case "TU_VI":
                        // level_exp bắt đầu từ cấp 1, dùng mức này cả ở cấp 0.
                        long rate = data.Quests.Hourly.GetValueOrDefault(Math.Max(1, p.Level));
                        long amount = r.Parameters == "don_vi=phut_treo" ? r.Count * rate / 60 : r.Count;
                        PlayerProgress.GainTuVi(data, p, amount, q.Id);
                        break;
                    case "SKILL":
                        var skill = Skill(p, r.Code);
                        if (skill != null && p.SkillLevels.TryAdd(skill.Id, 1))
                        {
                            p.SkillsDirty = true;
                            PlayerSkills.NotifyNewSkills(data, p, new[] { skill }, ClientSession.NowMs());
                        }
                        break;
                    case "UNLOCK":
                        Unlock(p, r.Code);
                        break;
                    case "MOUNT":
                        p.Quests.Mounts.Add(r.Code);
                        if (p.Quests.Riding.Length == 0)
                        {
                            MountFlow.Ride(p, r.Code, ClientSession.NowMs());
                        }
                        break;
                    case "CURRENCY":
                    case "OUTFIT_TIER":
                    case "TITLE":
                        ServerLog.Info("NHIEM_VU", $"{q.Id} bỏ qua thưởng lớp sau {r.Kind} {r.Code} x{r.Count}");
                        break;
                }
            }
            var final = q.Steps[^1];
            Set(p, q, new QuestProgress(final.Step, final.Count, QuestProgress.Paid));
            p.Quests.Refresh = true;
            return null;
        }
    }
}
