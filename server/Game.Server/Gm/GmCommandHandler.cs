using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Game.Server.Data;
using Game.Server.Logging;
using Game.Server.Net;
using Game.Server.World;
using Game.Shared.Cultivation;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Skill;

namespace Game.Server.Gm
{
    /// <summary>
    /// Lệnh GM (file 21 §7), phần có ở M0–M1: /who, /tp, /setlevel, /tuvi, /kick, /seed. Chạy trên luồng game. Mọi lệnh ghi log.
    /// Các lệnh /give, /currency, /mute, /ban, /event, /config, /mail, /rollback thêm khi có hệ thống tương ứng (M3, M6, M7).
    /// </summary>
    public sealed class GmCommandHandler
    {
        private const string Tag = "GM";
        private const string ItemRngSystem = "VAT_PHAM";
        private const string Help = "/who · /tp <map> <x> <y> [tên] · /setlevel <tên> <cấp> · /tuvi <tên> <số> · /hoi <tên> · /mp <tên> · /phai <tên> <KIM|HOA|THUY|NONE> · /give <tên> <item_id> [sl] · /lt <tên> <số> · /kick <tên> · /seed · /boss <id> · /mobskill <id>";

        private readonly GameWorld _world;

        public GmCommandHandler(GameWorld world)
        {
            _world = world;
        }

        public void Execute(ClientSession session, int seq, string line)
        {
            string output = Run(session, line ?? "");
            ServerLog.Info(Tag, $"→ {output}");
            session.SendOk(Op.GmCommand, seq, new GmCommandOk { Output = output });
        }

        /// <summary>Chạy một dòng lệnh, trả chữ kết quả. Tách riêng để test và cho console server dùng (session = null).</summary>
        public string Run(ClientSession session, string line)
        {
            string[] args = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (args.Length == 0)
            {
                return Help;
            }

            switch (args[0].ToLowerInvariant())
            {
                case "/boss":
                case "/mobskill":
                    return TestBoss(session, args);
                case "/who":
                    return Who();
                case "/tp":
                    return Teleport(session, args);
                case "/setlevel":
                    return SetLevel(args);
                case "/tuvi":
                    return GiveTuVi(args);
                case "/hoi":
                    return HealFull(args);
                case "/mp":
                    return HealMp(args);
                case "/phai":
                    return SetSect(args);
                case "/give":
                    return GiveItem(args);
                case "/lt":
                    return GiveLinhThach(args);
                case "/kick":
                    return Kick(args);
                case "/seed":
                    return $"seed gốc = {_world.Rng.MasterSeed}";
                default:
                    return $"Không rõ lệnh. {Help}";
            }
        }

        private string TestBoss(ClientSession session, string[] args)
        {
            if (args.Length != 2 || session == null || !_world.TryGetPlayer(session.PlayerId, out var gm))
            {
                return Help;
            }
            long now = ClientSession.NowMs();
            if (args[0].Equals("/boss", StringComparison.OrdinalIgnoreCase))
            {
                BossFlow encounter = gm.Map.Encounter;
                return encounter?.Def.Id == args[1] && encounter.Spawn(now)
                    ? $"Đã sinh {args[1]}" : "Sai map hoặc boss đang sống";
            }

            MobEntity nearest = null;
            float best = float.MaxValue;
            foreach (var mob in gm.Map.Mobs)
            {
                float distance = gm.DistanceTo(mob);
                if (mob.Visible && !mob.IsDead && distance < best)
                {
                    nearest = mob;
                    best = distance;
                }
            }
            return nearest != null && MobSkillFlow.TryCast(nearest, gm, args[1], now, true)
                ? $"{nearest.Name} dùng {args[1]}" : "Không có quái sẵn sàng hoặc sai mã chiêu";
        }

        private string Who()
        {
            var text = new StringBuilder($"online {_world.OnlineCount}:");
            foreach (PlayerEntity player in _world.Players)
            {
                text.Append($" {player.Name}@{player.Map?.Def.Id}({player.X:0.#},{player.Y:0.#})");
            }

            return text.ToString();
        }

        private string Teleport(ClientSession session, string[] args)
        {
            if (args.Length < 4 || !TryParseFloat(args[2], out float x) || !TryParseFloat(args[3], out float y))
            {
                return "Dùng: /tp <map> <x> <y> [tên]";
            }

            if (!_world.Data.TryGetMap(args[1].ToUpperInvariant(), out MapDef def))
            {
                return $"Không có map {args[1]}";
            }

            PlayerEntity target;
            if (args.Length >= 5)
            {
                if (!_world.TryFindPlayer(args[4], out target))
                {
                    return $"Không thấy {args[4]} online";
                }
            }
            else if (session == null || !_world.TryGetPlayer(session.PlayerId, out target))
            {
                return "Thiếu tên người chơi";
            }

            _world.ChangeMap(target, def, x, y);
            return $"{target.Name} → {def.Id} ({target.X:0.#},{target.Y:0.#})";
        }

        private string GiveTuVi(string[] args)
        {
            if (args.Length < 3 || !long.TryParse(args[2], out long amount) || amount <= 0)
            {
                return "Dùng: /tuvi <tên> <số>";
            }

            if (!_world.TryFindPlayer(args[1], out PlayerEntity target))
            {
                return $"Không thấy {args[1]} online";
            }

            PlayerProgress.GainTuVi(_world.Data, target, amount, "GM");
            CultivationState state = target.Record.Cultivation;
            return $"{target.Name} +{amount} tu vi → cấp {state.Level}, thanh {state.TuVi}, tích trữ {state.TichTru}";
        }

        private string HealFull(string[] args)
        {
            if (args.Length < 2 || !_world.TryFindPlayer(args[1], out PlayerEntity target))
            {
                return "Dùng: /hoi <tên online>";
            }

            if (target.IsDead || target.Kiep != null)
            {
                return $"{target.Name} đang chết hoặc đang độ kiếp";
            }

            target.Hp = target.HpMax;
            target.Session.Send(Op.EntitySpawn, 0, new EntitySpawn { Entity = target.ToView() });
            return $"{target.Name} hồi đầy {target.HpMax} HP";
        }

        private string HealMp(string[] args)
        {
            if (args.Length < 2 || !_world.TryFindPlayer(args[1], out PlayerEntity target))
            {
                return "Dùng: /mp <tên online>";
            }

            if (target.IsDead || target.Kiep != null)
            {
                return $"{target.Name} đang chết hoặc đang độ kiếp";
            }

            target.Mp = target.MpMax;
            target.Session.Send(Op.MpUpdate, 0, new MpUpdate { Mp = target.Mp, MpMax = target.MpMax });
            return $"{target.Name} hồi đầy {target.MpMax} MP";
        }

        private string SetSect(string[] args)
        {
            if (args.Length < 3)
            {
                return "Dùng: /phai <tên> <KIM|HOA|THUY|NONE>";
            }

            if (!_world.TryFindPlayer(args[1], out PlayerEntity target))
            {
                return $"Không thấy {args[1]} online";
            }

            string raw = args[2].Trim().ToUpperInvariant();
            string sectId;
            if (raw == "NONE")
            {
                sectId = null;
            }
            else
            {
                sectId = raw.StartsWith("SECT_", StringComparison.Ordinal) ? raw : $"SECT_{raw}";
            }

            string error = _world.ApplySectChoice(target, sectId, enforcePlayerRules: false, ClientSession.NowMs(), out SectChooseOk ok);
            if (error != null)
            {
                return $"Không thể đặt phái {args[2]}: {error}";
            }

            target.Session.SendOk(Op.SectChoose, 0, ok);
            return string.IsNullOrEmpty(sectId)
                ? $"{target.Name} đã bỏ phái"
                : $"{target.Name} → {sectId} ({ok.Skills.Length} chiêu)";
        }

        private string GiveItem(string[] args)
        {
            if (args.Length < 3)
            {
                return "Dùng: /give <tên> <item_id> [sl]";
            }

            int qty = 1;
            if (args.Length >= 4 && (!int.TryParse(args[3], out qty) || qty <= 0))
            {
                return "Dùng: /give <tên> <item_id> [sl]";
            }

            if (!_world.TryFindPlayer(args[1], out PlayerEntity target))
            {
                return $"Không thấy {args[1]} online";
            }

            string itemId = args[2].Trim().ToUpperInvariant();
            if (!PlayerItems.TryParseEquipSpec(itemId, out _, out _, out _)
                && !_world.Data.Items.TryGetItem(itemId, out _))
            {
                return $"Không có vật phẩm {itemId}";
            }

            bool added = PlayerItems.GiveItem(
                _world.Data,
                target,
                itemId,
                qty,
                "GM",
                _world.Rng.StreamFor(ItemRngSystem),
                _world.ItemUids);
            if (!added)
            {
                return $"Túi của {target.Name} đã đầy";
            }

            return $"{target.Name} +{itemId} x{qty}";
        }

        private string GiveLinhThach(string[] args)
        {
            if (args.Length < 3 || !long.TryParse(args[2], out long amount) || amount == 0L)
            {
                return "Dùng: /lt <tên> <số>";
            }

            if (!_world.TryFindPlayer(args[1], out PlayerEntity target))
            {
                return $"Không thấy {args[1]} online";
            }

            PlayerItems.GiveLinhThach(_world.Data, target, amount, 0L, "GM");
            return $"{target.Name} {amount:+#;-#;0} LT → LT={target.Lt}, LT khóa={target.LtKhoa}";
        }

        private string SetLevel(string[] args)
        {
            if (args.Length < 3 || !int.TryParse(args[2], out int level))
            {
                return "Dùng: /setlevel <tên> <cấp>";
            }

            if (!_world.TryFindPlayer(args[1], out PlayerEntity target))
            {
                return $"Không thấy {args[1]} online";
            }

            if (!_world.Data.TryGetLevel(level, out LevelStats stats))
            {
                return $"Cấp {level} không có trong level_exp";
            }

            CultivationState state = target.Record.Cultivation;
            state.Level = level;
            state.TuVi = 0;
            state.TichTru = 0;
            state.PhaChuongTichLuyBp = 0;
            state.KiepThatBai = 0;
            var learned = new List<SkillRow>();
            PlayerSkills.SyncLearned(_world.Data, target, learned);
            PlayerProgress.ApplyLevelStats(_world.Data, target);
            target.SaveDirty = true;
            PlayerProgress.SendCultivation(_world.Data, target, 0);
            target.Session.Send(Op.MpUpdate, 0, new MpUpdate { Mp = target.Mp, MpMax = target.MpMax });
            if (learned.Count > 0)
            {
                PlayerSkills.NotifyNewSkills(_world.Data, target, learned, ClientSession.NowMs());
            }

            return $"{target.Name} → cấp {level} ({stats.RealmId})";
        }

        private string Kick(string[] args)
        {
            if (args.Length < 2 || !_world.TryFindPlayer(args[1], out PlayerEntity target))
            {
                return "Dùng: /kick <tên> (người đang online)";
            }

            target.Session.Close("GM kick");
            return $"Đã đá {target.Name}";
        }

        private static bool TryParseFloat(string text, out float value) =>
            float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}
