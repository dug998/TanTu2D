using System;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Logging;
using Game.Server.Net;
using Game.Shared.Combat;
using Game.Shared.Map;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;
using Game.Shared.Skill;

namespace Game.Server.World
{
    /// <summary>
    /// Một map (một khu). Đơn vị xử lý độc lập (file 21 §9b): không dùng biến toàn cục giữa các map.
    /// Tầm nhìn = cả map. Bố cục ô dùng chung với client khi có.
    /// M1: quái theo spawn.csv, đánh thường, chết/hồi sinh, hồi máu mỗi 5 giây (file 01 §4–5).
    /// </summary>
    public sealed partial class MapInstance
    {
        public const int RegenIntervalMs = 5000;
        private const string Tag = "MAP";

        // Hồi máu và linh lực mỗi 5 giây theo % tối đa (file 01 §5), đơn vị bp.
        private const int RegenOutOfCombatBp = 200;
        private const int RegenInCombatBp = 50;
        private const int MpRegenOutOfCombatBp = 300;
        private const int MpRegenInCombatBp = 100;

        // Chết vì quái: mất 1% tu vi tầng hiện tại, hồi sinh tại điểm hồi sinh với 50% HP (file 01 §4).
        private const int DeathTuViLossBp = 100;
        private const int ReviveHpBp = 5000;

        private static readonly ReviveMode[] PlayerReviveOptions = { ReviveMode.DiemHoiSinh };
        private static readonly ReviveMode[] PlayerReviveOptionsWithInPlace = { ReviveMode.DiemHoiSinh, ReviveMode.TaiCho };

        private readonly List<PlayerEntity> _players = new List<PlayerEntity>();
        private readonly Dictionary<long, PlayerEntity> _playersById = new Dictionary<long, PlayerEntity>();
        private readonly List<MobEntity> _mobs = new List<MobEntity>();
        private readonly Dictionary<long, MobEntity> _mobsById = new Dictionary<long, MobEntity>();
        private readonly List<LootDrop> _loots = new List<LootDrop>();
        private readonly Dictionary<long, LootDrop> _lootsById = new Dictionary<long, LootDrop>();
        private readonly List<BuffInstance> _dueBuffs = new List<BuffInstance>();
        private readonly List<BuffInstance> _expiredBuffs = new List<BuffInstance>();
        private readonly List<SkillZone> _zones = new List<SkillZone>();
        private readonly List<MobEntity> _areaTargets = new List<MobEntity>(16);
        private readonly List<float> _areaDistSq = new List<float>(16);
        private readonly List<SkillEffectRow> _passiveEffects = new List<SkillEffectRow>();
        private readonly List<int> _passiveLevels = new List<int>();
        private readonly StaticData _data;
        private long[] _idBuffer = new long[16];
        private long _nextRegenMs;
        private long _nextGroundId;

        public MapInstance(MapDef def, byte channel, StaticData data, IRandom random, bool duel = false, long? startMs = null)
        {
            Def = def;
            Channel = channel;
            _data = data;
            Random = random;
            if (data.Layouts.TryGet(def.Id, out MapLayout layout))
            {
                if (layout.Width == def.Width && layout.Height == def.Height)
                {
                    Layout = layout;
                    Grid = layout.ToCollisionGrid();
                }
                else
                {
                    ServerLog.Error(Tag, $"{def.Id}: kích thước bố cục khác bảng map");
                }
            }
            IsDuel = duel;
            if (!duel)
            {
                SpawnMobs();
            }
            Encounter = BossFlow.Create(this, startMs ?? ClientSession.NowMs());
        }

        public CollisionGrid Grid { get; }
        public MapLayout Layout { get; }
        internal long? EmptySinceMs { get; set; }
        public bool IsDuel { get; }
        public BossFlow Encounter { get; }

        internal void ReplaceBoss(MobEntity boss, long now)
        {
            for (int i = _mobs.Count - 1; i >= 0; i--)
            {
                var old = _mobs[i];
                if (old.Boss != null)
                {
                    if (old.Visible)
                    {
                        HideDeadMob(old, now);
                    }
                    _mobs.RemoveAt(i);
                    _mobsById.Remove(old.Id);
                }
            }
            _mobs.Add(boss);
            _mobsById.Add(boss.Id, boss);
            Broadcast(PacketCodec.Encode(Op.EntitySpawn, 0, now, new EntitySpawn { Entity = boss.ToView() }));
        }

        internal StaticData Data => _data;
        public MapDef Def { get; }
        public byte Channel { get; }
        public IRandom Random { get; }
        public IReadOnlyList<PlayerEntity> Players => _players;
        public IReadOnlyList<MobEntity> Mobs => _mobs;
        public IReadOnlyList<SkillZone> Zones => _zones;
        public IReadOnlyList<LootDrop> Loots => _loots;

        internal List<MobEntity> AreaTargetBuffer => _areaTargets;
        internal List<float> AreaDistSqBuffer => _areaDistSq;
        internal List<SkillEffectRow> PassiveEffectBuffer => _passiveEffects;
        internal List<int> PassiveLevelBuffer => _passiveLevels;
        internal List<SkillZone> ActiveZones => _zones;

        public void Add(PlayerEntity player)
        {
            player.Map = this;
            EmptySinceMs = null;
            PlacePlayer(player, player.X, player.Y);

            byte[] spawnOfNew = PacketCodec.Encode(Op.EntitySpawn, 0, ClientSession.NowMs(), new EntitySpawn { Entity = player.ToView() });
            foreach (PlayerEntity other in _players)
            {
                other.Session.Send(spawnOfNew);
                player.Session.Send(Op.EntitySpawn, 0, new EntitySpawn { Entity = other.ToView() });
            }

            foreach (MobEntity mob in _mobs)
            {
                if (mob.Visible)
                {
                    player.Session.Send(Op.EntitySpawn, 0, new EntitySpawn { Entity = mob.ToView() });
                    if (mob.Warning != null)
                    {
                        MobSkillFlow.SendRemaining(mob, player, ClientSession.NowMs());
                    }
                }
            }

            // Gửi cả hình của chính mình để client biết HP / HP tối đa (ENTER_OK không có).
            player.Session.Send(spawnOfNew);
            LootFlow.SendExistingLoots(this, player, ClientSession.NowMs());
            if (_players.Count == 0 && !_announced)
            {
                _announced = true;
                foreach (MobEntity mob in _mobs)
                {
                    if (mob.Visible && mob.RankDef?.Announce == true)
                    {
                        player.Session.Send(Op.Notice, 0, SpawnNotice(mob));
                    }
                }
            }
            _players.Add(player);
            _playersById[player.Id] = player;
            Encounter?.OnEnter(player, ClientSession.NowMs());
        }

        public void Remove(PlayerEntity player, DespawnReason reason)
        {
            if (!_players.Remove(player))
            {
                return;
            }

            // Ngọc chưa nhặt có thể rơi lại ở map khác, không để tồn tại hai bản cùng lúc.
            for (int i = _loots.Count - 1; i >= 0; i--)
            {
                LootDrop drop = _loots[i];
                if (drop.Private && drop.OwnerId == player.Id && drop.ItemId == QuestFlow.Pendant)
                {
                    RemoveLoot(drop.GroundId);
                }
            }
            _playersById.Remove(player.Id);
            player.Map = null;
            RemoveZonesOfOwner(player.Id);
            Broadcast(PacketCodec.Encode(Op.EntityDespawn, 0, ClientSession.NowMs(), new EntityDespawn { EntityId = player.Id, Reason = reason }));
        }

        public bool TryGetPlayer(long id, out PlayerEntity player) => _playersById.TryGetValue(id, out player);

        public bool TryGetMob(long id, out MobEntity mob) => _mobsById.TryGetValue(id, out mob);

        /// <summary>Cấp mã ground_id tăng dần trong bản đồ cho một vật phẩm rơi mới.</summary>
        public long NextGroundId() => ++_nextGroundId;

        /// <summary>Thêm một vật phẩm rơi lên mặt đất của bản đồ.</summary>
        public void AddLoot(LootDrop drop)
        {
            if (drop != null)
            {
                _loots.Add(drop);
                _lootsById[drop.GroundId] = drop;
            }
        }

        public bool TryGetLoot(long groundId, out LootDrop drop) => _lootsById.TryGetValue(groundId, out drop);

        /// <summary>Gỡ vật phẩm rơi theo groundId khỏi bản đồ.</summary>
        public bool RemoveLoot(long groundId)
        {
            if (!_lootsById.Remove(groundId, out LootDrop drop))
            {
                return false;
            }

            _loots.Remove(drop);
            return true;
        }

        /// <summary>Thêm vùng kỹ năng mới vào bản đồ để chạy theo nhịp.</summary>
        public void AddZone(SkillZone zone)
        {
            if (zone != null)
            {
                _zones.Add(zone);
            }
        }

        /// <summary>Tốc chạy thực tế sau khi tính buff/debuff MOVE_SPD (Chậm).</summary>
        public static float ComputeEffectiveSpeed(float baseSpeed, BuffSet buffs)
        {
            int modBp = buffs.StatModBp("MOVE_SPD");
            if (modBp == 0)
            {
                return baseSpeed;
            }

            int factorBp = Math.Max(0, StatBlock.BaseBp + modBp);
            return baseSpeed * factorBp / StatBlock.BaseBp;
        }

        /// <summary>Đặt hướng chạy; trả false nếu hướng không hợp lệ.</summary>
        public static bool SetInput(PlayerEntity player, byte dir)
        {
            if (!MoveDir.IsValid(dir))
            {
                return false;
            }

            if ((player.IsDead || player.Kiep != null || player.Buffs.BlocksMove) && dir != MoveDir.Stop)
            {
                return false;
            }

            if (player.Dir != dir)
            {
                player.Dir = dir;
                if (dir != MoveDir.Stop)
                {
                    player.FacingDir = dir;
                }

                player.MoveDirty = true;
            }

            return true;
        }

        /// <summary>Dịch chuyển tức thời (GM /tp, cổng, hồi sinh): kéo vị trí về và báo mọi người.</summary>
        public void Teleport(PlayerEntity player, float x, float y)
        {
            PlacePlayer(player, x, y);
            player.MoveDirty = true;
            player.SaveDirty = true;
        }

        public void Tick(float dt, long nowMs)
        {
            Encounter?.Tick(nowMs);
            for (int i = 0; i < _players.Count; i++)
            {
                TickBuffs(_players[i], nowMs);
            }

            for (int i = 0; i < _mobs.Count; i++)
            {
                TickBuffs(_mobs[i], nowMs);
            }

            SkillFlow.TickZones(this, _data, nowMs);
            LootFlow.TickLoots(this, nowMs);

            foreach (PlayerEntity player in _players)
            {
                if (player.Dir == MoveDir.Stop || player.IsDead || player.Buffs.BlocksMove)
                {
                    continue;
                }

                float speed = ComputeEffectiveSpeed(MountFlow.Speed(player), player.Buffs);
                Vec2 step = MoveDir.ToVector(player.Dir) * (speed * dt);
                Vec2 next = Slide(player.X, player.Y, step.X, step.Y);
                float x = next.X;
                float y = next.Y;
                if (Math.Abs(x - player.X) > float.Epsilon || Math.Abs(y - player.Y) > float.Epsilon)
                {
                    player.X = x;
                    player.Y = y;
                    player.MoveDirty = true;
                    player.SaveDirty = true;
                }
            }

            // Qua cổng xóa người chơi khỏi danh sách hiện tại.
            for (int i = _players.Count - 1; i >= 0; i--)
            {
                QuestFlow.Tick(_players[i], nowMs);
                if (Encounter?.CheckPlayer(_players[i], nowMs) != true)
                {
                    GateFlow.Tick(_players[i], nowMs);
                }
            }

            foreach (MobEntity mob in _mobs)
            {
                MobBrain.Tick(mob, this, nowMs, dt);
                if (IsDuel && Encounter is DanhDu duel)
                {
                    duel.Limit(mob);
                }
            }

            if (nowMs >= _nextRegenMs)
            {
                _nextRegenMs = nowMs + RegenIntervalMs;
                RegenPlayers(nowMs);
            }
        }

        /// <summary>Phát ENTITY_MOVE cho thực thể có thay đổi (gồm chính người chơi để client tự chỉnh).</summary>
        public void BroadcastMoves(long nowMs)
        {
            foreach (PlayerEntity player in _players)
            {
                if (player.MoveDirty)
                {
                    player.MoveDirty = false;
                    Broadcast(PacketCodec.Encode(Op.EntityMove, 0, nowMs, player.ToMove(nowMs)));
                }
            }

            foreach (MobEntity mob in _mobs)
            {
                if (mob.MoveDirty)
                {
                    mob.MoveDirty = false;
                    if (mob.Visible)
                    {
                        Broadcast(PacketCodec.Encode(Op.EntityMove, 0, nowMs, mob.ToMove(nowMs)));
                    }
                }
            }
        }

        /// <summary>Người chơi đánh thường (gói ATTACK). Trả mã lỗi, null = được.</summary>
        public string PlayerAttack(PlayerEntity player, long targetId, long nowMs)
        {
            if (player.IsDead)
            {
                return ErrorCode.DangChet;
            }

            if (player.Kiep != null)
            {
                return ErrorCode.KiepDangDien;
            }

            if (player.Buffs.BlocksAttack)
            {
                return ErrorCode.BiKhongChe;
            }

            // Lớp 1 chưa mở PK (FEAT_PK): chỉ đánh quái.
            if (!_mobsById.TryGetValue(targetId, out MobEntity mob) || mob.IsDead || !mob.Visible)
            {
                return ErrorCode.MucTieuSai;
            }

            if (nowMs < player.NextAttackMs)
            {
                return ErrorCode.DangHoiChieu;
            }

            // Cho lệch 0,5 ô vì vị trí client đi trước server một chút.
            if (player.DistanceTo(mob) > player.AttackRange + 0.5f)
            {
                return ErrorCode.NgoaiTam;
            }

            player.NextAttackMs = nowMs + PlayerEntity.NormalAttackCooldownMs;
            byte facing = MoveDir.FromVector(mob.X - player.X, mob.Y - player.Y);
            if (facing != MoveDir.Stop)
            {
                player.FacingDir = facing;
            }

            ResolveAttack(player, mob, player.NormalAttackBp, nowMs);
            return null;
        }

        /// <summary>Một đòn đánh (thường hoặc kỹ năng): tính sát thương (file 01 §2), trừ máu, phát DAMAGE, xử lý chết.</summary>
        public void ResolveAttack(
            Combatant src,
            Combatant dst,
            int coefBp,
            long nowMs,
            int bonusBp = 0,
            bool ignoreDef = false,
            int boQuaThuBp = 0)
        {
            if (dst.IsDead || src.IsDead)
            {
                return;
            }
            src.LastCombatMs = nowMs;
            if (dst.Immune)
            {
                BroadcastDamage(src, dst, 0, DamageKind.Mien);
                return;
            }

            var input = new DamageInput
            {
                Attacker = BuildEffectiveAttackerStats(src, bonusBp),
                Defender = BuildEffectiveDefenderStats(dst, ignoreDef, boQuaThuBp),
                AttackerLevel = src.Level,
                AttackerRealm = src.RealmIndex,
                DefenderRealm = dst.RealmIndex,
                AttackerElement = src.Element,
                DefenderElement = dst.Element,
                SkillCoefBp = coefBp
            };
            DamageResult result = DamageCalculator.Compute(input, Random);
            dst.LastCombatMs = nowMs;
            if (!result.Hit)
            {
                BroadcastDamage(src, dst, 0, DamageKind.Ne);
                return;
            }

            long dealt = MobSkillFlow.Absorb(dst, result.Amount, nowMs);
            long amount = Math.Min(dealt, dst.Hp);
            dst.Hp -= amount;
            if (dst is PlayerEntity rider && amount > 0)
            {
                MountFlow.Ride(rider, "", nowMs);
            }
            BroadcastDamage(src, dst, dealt, KindOf(result));

            if (src is MobEntity attackerMob)
            {
                attackerMob.LastDealtMs = nowMs;
            }

            if (dst is MobEntity targetMob)
            {
                MobBrain.OnDamaged(targetMob, src, amount, nowMs);
            }

            if (result.Lifesteal > 0 && !src.IsDead)
            {
                Heal(src, result.Lifesteal);
            }

            if (dst.IsDead)
            {
                Kill(dst, src, nowMs);
            }
        }

        /// <summary>Hồi sinh người chơi tại điểm hồi sinh của map hoặc tại chỗ bằng Hoàn Hồn Phù (gói REVIVE). Trả mã lỗi, null = được.</summary>
        public string Revive(PlayerEntity player, ReviveMode mode)
        {
            if (!player.IsDead)
            {
                return ErrorCode.KhongHopLe;
            }

            if (mode == ReviveMode.TaiCho)
            {
                if (!PlayerItems.TakeItem(_data, player, PlayerItems.ReviveTalismanId, 1, "HOI_SINH_TAI_CHO"))
                {
                    return ErrorCode.KhongCoVatPham;
                }

                PlayerItems.RevivePlayerInPlace(player, ClientSession.NowMs());
                return null;
            }

            if (mode != ReviveMode.DiemHoiSinh)
            {
                return ErrorCode.KhongHopLe;
            }

            if (_data.TryGetRespawnPoint(Def.Id, out int csvX, out int csvY))
            {
                Teleport(player, Def.CsvToWorldX(csvX), Def.CsvToWorldY(csvY));
            }

            player.Buffs.Clear();
            player.Hp = Math.Max(1L, player.HpMax * ReviveHpBp / StatBlock.BaseBp);
            player.LastCombatMs = long.MinValue / 2;
            BroadcastDamage(player, player, player.Hp, DamageKind.Hoi);
            return null;
        }

        /// <summary>Quái quay về tới tâm khu: hồi đầy HP.</summary>
        public void HealFull(MobEntity mob, long nowMs)
        {
            if (mob.Hp < mob.HpMax)
            {
                long amount = mob.HpMax - mob.Hp;
                mob.Hp = mob.HpMax;
                BroadcastDamage(mob, mob, amount, DamageKind.Hoi);
            }
        }

        /// <summary>Quái nằm xác đủ 2 giây: biến mất, hẹn giờ hồi sinh theo spawn.hoi_sinh_giay.</summary>
        public void HideDeadMob(MobEntity mob, long nowMs)
        {
            mob.State = MobState.Gone;
            // Đồng hồ hồi sinh hạng đặc biệt chỉ lưu trong RAM.
            mob.StateUntilMs = nowMs + (mob.RankDef?.RespawnMs > 0 ? mob.RankDef.RespawnMs : mob.Spawn.HoiSinhGiay * 1000L);
            Broadcast(PacketCodec.Encode(Op.EntityDespawn, 0, nowMs, new EntityDespawn { EntityId = mob.Id, Reason = DespawnReason.Dead }));
        }

        /// <summary>Hồi sinh quái tại điểm ngẫu nhiên trong khu, đầy HP.</summary>
        public void RespawnMob(MobEntity mob, long nowMs)
        {
            if (mob.Rank == "TINH_ANH")
            {
                SetHome(mob, RandomZone(mob.Def.Id));
            }

            PlaceInZone(mob);
            mob.Buffs.Clear();
            mob.Hp = mob.HpMax;
            mob.Aggro.Clear();
            mob.TargetId = 0;
            mob.Speed = mob.BaseSpeed;
            mob.Dir = MoveDir.Stop;
            mob.MoveDirty = false;
            MobBrain.StartIdle(mob, Random, nowMs);
            Broadcast(PacketCodec.Encode(Op.EntitySpawn, 0, nowMs, new EntitySpawn { Entity = mob.ToView() }));
            if (mob.RankDef?.Announce == true)
            {
                Broadcast(PacketCodec.Encode(Op.Notice, 0, nowMs, SpawnNotice(mob)));
            }
        }

        public void ClampToMap(float x, float y, out float clampedX, out float clampedY)
        {
            clampedX = ClampX(x);
            clampedY = ClampY(y);
        }

        /// <summary>Mảng tạm dùng lại cho AI (tránh cấp phát mỗi tick). Chỉ dùng trong một lời gọi.</summary>
        public long[] TakeIdBuffer(int size)
        {
            if (_idBuffer.Length < size)
            {
                _idBuffer = new long[Math.Max(size, _idBuffer.Length * 2)];
            }

            return _idBuffer;
        }

        public void Broadcast(byte[] frame)
        {
            foreach (PlayerEntity player in _players)
            {
                player.Session.Send(frame);
            }
        }

        /// <summary>Phát cập nhật buff/debuff cho toàn bộ người chơi trong bản đồ.</summary>
        public void BroadcastBuff(long entityId, string buffId, byte stack, int remainMs, BuffOp op, long nowMs)
        {
            var msg = new BuffUpdate
            {
                EntityId = entityId,
                BuffId = buffId,
                Stack = stack,
                RemainMs = remainMs,
                Op = op
            };
            Broadcast(PacketCodec.Encode(Op.BuffUpdate, 0, nowMs, msg));
        }

        private static DamageKind KindOf(DamageResult result)
        {
            if (result.Crit)
            {
                return DamageKind.Bao;
            }

            if (result.ElementBp > ElementRules.NeutralBp)
            {
                return DamageKind.Khac;
            }

            return result.ElementBp < ElementRules.NeutralBp ? DamageKind.BiKhac : DamageKind.Thuong;
        }

        private void Kill(Combatant dead, Combatant killer, long nowMs)
        {
            dead.Hp = 0;
            dead.Dir = MoveDir.Stop;
            dead.Buffs.Clear();
            if (dead is MobEntity mob)
            {
                MobSkillFlow.Finish(mob, true, nowMs);
                mob.Cooldowns?.Clear();
                mob.State = MobState.Dead;
                mob.StateUntilMs = nowMs + MobBrain.CorpseMs;
                mob.Aggro.Clear();
                mob.TargetId = 0;
                Broadcast(PacketCodec.Encode(Op.Death, 0, nowMs, new DeathMsg { EntityId = mob.Id, KillerId = killer.Id }));
                if (mob.Boss != null)
                {
                    mob.Boss.Defeated(nowMs);
                    return;
                }
                if (killer is PlayerEntity hunter)
                {
                    // Người ra đòn cuối nhận đủ tu vi của quái (chia tổ đội theo file 19 làm ở lớp sau).
                    PlayerProgress.GainTuVi(_data, hunter, mob.TuVi, mob.Def.Id);
                    LootFlow.DropOnMobKilled(this, _data, mob, hunter, nowMs);
                    QuestFlow.OnKill(hunter, mob, nowMs);
                }

                return;
            }

            if (dead is PlayerEntity player)
            {
                player.MoveDirty = true;
                if (Encounter?.OnLoss(player, nowMs) == true)
                {
                    return;
                }
                long loss = 0;
                if (killer is MobEntity)
                {
                    loss = player.Record.TuVi * DeathTuViLossBp / StatBlock.BaseBp;
                    player.Record.TuVi -= loss;
                    player.SaveDirty = true;
                    PlayerProgress.SendCultivation(_data, player, 0);
                }

                ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) chết bởi {killer.Name} ở {Def.Id}, mất {loss} tu vi");
                Broadcast(PacketCodec.Encode(Op.Death, 0, nowMs,
                    new DeathMsg { EntityId = player.Id, KillerId = killer.Id, ReviveOptions = GetReviveOptions(player) }));
            }
        }

        /// <summary>Bị sét đánh chết khi độ kiếp thất bại (file 02 §3.7): không mất tu vi theo luật chết thường.</summary>
        public void KillByKiep(PlayerEntity player, long nowMs)
        {
            player.Hp = 0;
            player.Dir = MoveDir.Stop;
            player.Buffs.Clear();
            player.MoveDirty = true;
            ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) bị Thiên Kiếp đánh chết ở {Def.Id}");
            Broadcast(PacketCodec.Encode(Op.Death, 0, nowMs,
                new DeathMsg { EntityId = player.Id, KillerId = player.Id, ReviveOptions = GetReviveOptions(player) }));
        }

        private static ReviveMode[] GetReviveOptions(PlayerEntity player)
            => player.Bag.CountOf(PlayerItems.ReviveTalismanId) > 0
                ? PlayerReviveOptionsWithInPlace
                : PlayerReviveOptions;

        internal void Heal(Combatant target, long amount)
        {
            int healModBp = target.Buffs.StatModBp("HEAL_RECV");
            if (healModBp != 0)
            {
                int factorBp = Math.Max(0, StatBlock.BaseBp + healModBp);
                amount = amount * factorBp / StatBlock.BaseBp;
            }

            long healed = Math.Min(amount, target.HpMax - target.Hp);
            if (healed <= 0)
            {
                return;
            }

            target.Hp += healed;
            BroadcastDamage(target, target, healed, DamageKind.Hoi);
        }

        private void TickBuffs(Combatant target, long nowMs)
        {
            if (target.IsDead || target.Buffs.Active.Count == 0)
            {
                return;
            }

            _dueBuffs.Clear();
            _expiredBuffs.Clear();
            target.Buffs.Tick(nowMs, _dueBuffs, _expiredBuffs);

            for (int i = 0; i < _dueBuffs.Count; i++)
            {
                if (target.IsDead)
                {
                    break;
                }

                BuffInstance inst = _dueBuffs[i];
                if (inst.Row == null
                    || !string.Equals(inst.Row.TickLoai, "DMG_PCT_ATK", StringComparison.OrdinalIgnoreCase)
                    || target.Immune)
                {
                    continue;
                }

                int stacks = Math.Max(1, inst.Stacks);
                long rawDamage = inst.SourceAtk * inst.ValueBp * stacks / StatBlock.BaseBp;
                long damage = Math.Max(1L, rawDamage);
                damage = MobSkillFlow.Absorb(target, damage, nowMs);
                long applied = Math.Min(damage, target.Hp);
                target.Hp -= applied;
                if (target is PlayerEntity rider && applied > 0)
                {
                    MountFlow.Ride(rider, "", nowMs);
                }
                target.LastCombatMs = nowMs;

                Combatant killer = FindCombatant(inst.SourceId) ?? target;
                BroadcastDamage(killer, target, damage, DamageKind.Dot);

                if (target is MobEntity targetMob)
                {
                    MobBrain.OnDamaged(targetMob, killer, applied, nowMs);
                }

                if (target.IsDead)
                {
                    Kill(target, killer, nowMs);
                }
            }

            for (int i = 0; i < _expiredBuffs.Count; i++)
            {
                BuffRow row = _expiredBuffs[i].Row;
                if (row != null)
                {
                    BroadcastBuff(target.Id, row.Id, 0, 0, BuffOp.Remove, nowMs);
                }
            }
        }

        private Combatant FindCombatant(long id)
        {
            if (_playersById.TryGetValue(id, out PlayerEntity player))
            {
                return player;
            }

            if (_mobsById.TryGetValue(id, out MobEntity mob))
            {
                return mob;
            }

            return null;
        }

        private void RemoveZonesOfOwner(long ownerId)
        {
            for (int i = _zones.Count - 1; i >= 0; i--)
            {
                if (_zones[i].OwnerId == ownerId)
                {
                    _zones.RemoveAt(i);
                }
            }
        }

        private static StatBlock BuildEffectiveAttackerStats(Combatant src, int bonusBp)
        {
            int atkModBp = src.Buffs.StatModBp("ATK");
            if (atkModBp == 0 && bonusBp == 0)
            {
                return src.Stats;
            }

            StatBlock clone = src.Stats.Clone();
            if (atkModBp != 0)
            {
                int factorBp = Math.Max(0, StatBlock.BaseBp + atkModBp);
                clone.Atk = Math.Max(0L, clone.Atk * factorBp / StatBlock.BaseBp);
            }

            if (bonusBp != 0)
            {
                clone.DmgUpBp += bonusBp;
            }

            return clone;
        }

        private static StatBlock BuildEffectiveDefenderStats(Combatant dst, bool ignoreDef, int boQuaThuBp)
        {
            int defModBp = dst.Buffs.StatModBp("DEF");
            if (defModBp == 0 && !ignoreDef && boQuaThuBp <= 0)
            {
                return dst.Stats;
            }

            StatBlock clone = dst.Stats.Clone();
            if (defModBp != 0)
            {
                int factorBp = Math.Max(0, StatBlock.BaseBp + defModBp);
                clone.Def = Math.Max(0L, clone.Def * factorBp / StatBlock.BaseBp);
            }

            if (ignoreDef)
            {
                clone.Def = 0L;
            }
            else if (boQuaThuBp > 0)
            {
                int remainBp = Math.Max(0, StatBlock.BaseBp - boQuaThuBp);
                clone.Def = clone.Def * remainBp / StatBlock.BaseBp;
            }

            return clone;
        }

        private void RegenPlayers(long nowMs)
        {
            foreach (PlayerEntity player in _players)
            {
                // Chết hoặc đang độ kiếp không hồi tự nhiên (file 02 §3.3).
                if (player.Untargetable)
                {
                    continue;
                }

                bool inCombat = player.InCombat(nowMs);
                if (player.Hp < player.HpMax)
                {
                    int hpRateBp = inCombat ? RegenInCombatBp : RegenOutOfCombatBp;
                    Heal(player, Math.Max(1L, player.HpMax * hpRateBp / StatBlock.BaseBp));
                }

                if (player.Mp < player.MpMax)
                {
                    int mpRateBp = (inCombat ? MpRegenInCombatBp : MpRegenOutOfCombatBp) + player.MpRegenBonusBp;
                    if (mpRateBp > 0)
                    {
                        long gain = Math.Max(1L, player.MpMax * mpRateBp / StatBlock.BaseBp);
                        long nextMp = Math.Min(player.MpMax, player.Mp + gain);
                        if (nextMp != player.Mp)
                        {
                            player.Mp = nextMp;
                            player.Session.Send(Op.MpUpdate, 0, new MpUpdate { Mp = player.Mp, MpMax = player.MpMax });
                        }
                    }
                }
            }
        }

        private void BroadcastDamage(Combatant src, Combatant dst, long value, DamageKind kind)
        {
            var msg = new DamageMsg
            {
                SrcId = src.Id,
                DstId = dst.Id,
                Value = value,
                Kind = kind,
                Elem = (sbyte)src.Element,
                HpAfter = dst.Hp
            };
            Broadcast(PacketCodec.Encode(Op.Damage, 0, ClientSession.NowMs(), msg));
        }

        internal Vec2 Slide(float x, float y, float dx, float dy)
        {
            return Grid == null
                ? new Vec2(ClampX(x + dx), ClampY(y + dy))
                : MoveCollision.Slide(Grid, x, y, dx, dy);
        }

        internal void PlacePlayer(PlayerEntity player, float x, float y)
        {
            Vec2 position = Standable(x, y);
            player.X = position.X;
            player.Y = position.Y;
        }

        internal Vec2 Standable(float x, float y)
        {
            var p = new Vec2(ClampX(x), ClampY(y));
            return Grid == null ? p : GridPathFinder.NearestStandable(Grid, p, MoveCollision.BodyHalfExtent);
        }

        private float ClampX(float x) => Math.Clamp(x, 0f, Def.Width);

        private float ClampY(float y) => Math.Clamp(y, 0f, Def.Height);
    }
}
