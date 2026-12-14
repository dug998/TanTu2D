using System;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Skill;

namespace Game.Server.World
{
    /// <summary>Học chiêu tự động theo cấp/tông phái (lớp 1) và dựng danh sách ô chiêu gửi client.</summary>
    public static class PlayerSkills
    {
        /// <summary>
        /// Đồng bộ các chiêu lớp 1 mở theo cấp của phái hiện tại (bỏ chiêu Chân Truyền).
        /// Chiêu mới mở được thêm ở cấp 1 và đánh dấu <see cref="PlayerEntity.SkillsDirty"/>. Trả số chiêu mới học.
        /// </summary>
        public static int SyncLearned(StaticData data, PlayerEntity player)
            => SyncLearned(data, player, null);

        /// <summary>Đồng bộ chiêu và ghi danh sách chiêu mới học vào <paramref name="added"/> nếu truyền vào.</summary>
        public static int SyncLearned(StaticData data, PlayerEntity player, List<SkillRow> added)
        {
            string sectId = player.Record.SectId;
            if (string.IsNullOrEmpty(sectId))
            {
                return 0;
            }

            int count = 0;
            IReadOnlyList<SkillRow> sectSkills = data.Skills.SkillsOfSect(sectId);
            for (int i = 0; i < sectSkills.Count; i++)
            {
                SkillRow skill = sectSkills[i];
                if (!data.Skills.IsLayer1(skill.Id)
                    || skill.MoLevel > player.Record.Level
                    || !string.IsNullOrEmpty(skill.ChanTruyen)
                    || player.SkillLevels.ContainsKey(skill.Id))
                {
                    continue;
                }

                player.SkillLevels[skill.Id] = 1;
                player.SkillsDirty = true;
                count++;
                added?.Add(skill);
            }

            return count;
        }

        /// <summary>Gửi NOTICE "Lĩnh ngộ &lt;Ten&gt;" cho từng chiêu mới học và gửi lại toàn bộ thanh chiêu qua SECT_CHOOSE_OK.</summary>
        public static void NotifyNewSkills(StaticData data, PlayerEntity player, IReadOnlyList<SkillRow> learned, long nowMs)
        {
            if (learned == null || learned.Count == 0 || player.Session == null)
            {
                return;
            }

            for (int i = 0; i < learned.Count; i++)
            {
                SkillRow skill = learned[i];
                string skillName = string.IsNullOrEmpty(skill.Ten) ? skill.Id : skill.Ten;
                player.Session.Send(Op.Notice, 0, new NoticeMsg
                {
                    Kind = NoticeKind.Toast,
                    TextId = $"Lĩnh ngộ {skillName}"
                });
            }

            player.Session.SendOk(Op.SectChoose, 0, new SectChooseOk
            {
                SectId = player.Record.SectId ?? "",
                Skills = BuildSlots(data, player, nowMs),
                Mp = player.Mp,
                MpMax = player.MpMax
            });
        }

        /// <summary>Dựng mảng <see cref="SkillSlot"/> theo đúng thứ tự CSV của tông phái.</summary>
        public static SkillSlot[] BuildSlots(StaticData data, PlayerEntity player, long nowMs)
        {
            if (player.SkillLevels.Count == 0)
            {
                return Array.Empty<SkillSlot>();
            }

            var slots = new List<SkillSlot>(player.SkillLevels.Count);
            IReadOnlyList<SkillRow> sectSkills = data.Skills.SkillsOfSect(player.Record.SectId);
            for (int i = 0; i < sectSkills.Count; i++)
            {
                string skillId = sectSkills[i].Id;
                if (player.SkillLevels.TryGetValue(skillId, out int level))
                {
                    slots.Add(CreateSlot(player, skillId, level, nowMs));
                }
            }

            if (slots.Count < player.SkillLevels.Count)
            {
                var included = new HashSet<string>();
                for (int i = 0; i < slots.Count; i++)
                {
                    included.Add(slots[i].SkillId);
                }

                var extras = new List<KeyValuePair<string, int>>();
                foreach (KeyValuePair<string, int> pair in player.SkillLevels)
                {
                    if (!included.Contains(pair.Key))
                    {
                        extras.Add(pair);
                    }
                }

                extras.Sort(CompareSkillPairs);
                for (int i = 0; i < extras.Count; i++)
                {
                    slots.Add(CreateSlot(player, extras[i].Key, extras[i].Value, nowMs));
                }
            }

            return slots.ToArray();
        }

        private static SkillSlot CreateSlot(PlayerEntity player, string skillId, int level, long nowMs)
        {
            int cdRemain = 0;
            if (player.SkillReadyMs.TryGetValue(skillId, out long readyMs) && readyMs > nowMs)
            {
                long remain = readyMs - nowMs;
                cdRemain = remain > int.MaxValue ? int.MaxValue : (int)remain;
            }

            return new SkillSlot
            {
                SkillId = skillId,
                Level = (byte)Math.Clamp(level, 1, byte.MaxValue),
                CdRemainMs = cdRemain
            };
        }

        private static int CompareSkillPairs(KeyValuePair<string, int> a, KeyValuePair<string, int> b)
            => string.CompareOrdinal(a.Key, b.Key);
    }
}
