using System;
using System.Collections.Generic;
using Game.Server.Data;
using Game.Server.Logging;
using Game.Server.Net;
using Game.Shared.Combat;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;

namespace Game.Server.World
{
    /// <summary>
    /// Một map (một khu). Đơn vị xử lý độc lập (file 21 §9b): không dùng biến toàn cục giữa các map.
    /// M0: tầm nhìn = cả map; va chạm chỉ giới hạn biên map (lưới va chạm thêm ở M4).
    /// M1: quái theo spawn.csv, đánh thường, chết/hồi sinh, hồi máu mỗi 5 giây (file 01 §4–5).
    /// </summary>
    public sealed class MapInstance
    {
        public const int RegenIntervalMs = 5000;
        private const string Tag = "MAP";

        // Hồi máu mỗi 5 giây theo % HP tối đa (file 01 §5), đơn vị bp.
        private const int RegenOutOfCombatBp = 200;
        private const int RegenInCombatBp = 50;

        // Chết vì quái: mất 1% tu vi tầng hiện tại, hồi sinh tại điểm hồi sinh với 50% HP (file 01 §4).
        private const int DeathTuViLossBp = 100;
        private const int ReviveHpBp = 5000;

        private static readonly ReviveMode[] PlayerReviveOptions = { ReviveMode.DiemHoiSinh };

        private readonly List<PlayerEntity> _players = new List<PlayerEntity>();
        private readonly Dictionary<long, PlayerEntity> _playersById = new Dictionary<long, PlayerEntity>();
        private readonly List<MobEntity> _mobs = new List<MobEntity>();
        private readonly Dictionary<long, MobEntity> _mobsById = new Dictionary<long, MobEntity>();
        private readonly StaticData _data;
        private long[] _idBuffer = new long[16];
        private long _nextRegenMs;

        public MapInstance(MapDef def, byte channel, StaticData data, IRandom random)
        {
            Def = def;
            Channel = channel;
            _data = data;
            Random = random;
            SpawnMobs();
        }

        public MapDef Def { get; }
        public byte Channel { get; }
        public IRandom Random { get; }
        public IReadOnlyList<PlayerEntity> Players => _players;
        public IReadOnlyList<MobEntity> Mobs => _mobs;

        public void Add(PlayerEntity player)
        {
            player.Map = this;
            player.X = ClampX(player.X);
            player.Y = ClampY(player.Y);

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
                }
            }

            // Gửi cả hình của chính mình để client biết HP / HP tối đa (ENTER_OK không có).
            player.Session.Send(spawnOfNew);
            _players.Add(player);
            _playersById[player.Id] = player;
        }

        public void Remove(PlayerEntity player, DespawnReason reason)
        {
            if (!_players.Remove(player))
            {
                return;
            }

            _playersById.Remove(player.Id);
            player.Map = null;
            Broadcast(PacketCodec.Encode(Op.EntityDespawn, 0, ClientSession.NowMs(), new EntityDespawn { EntityId = player.Id, Reason = reason }));
        }

        public bool TryGetPlayer(long id, out PlayerEntity player) => _playersById.TryGetValue(id, out player);

        /// <summary>Đặt hướng chạy; trả false nếu hướng không hợp lệ.</summary>
        public static bool SetInput(PlayerEntity player, byte dir)
        {
            if (!MoveDir.IsValid(dir))
            {
                return false;
            }

            if ((player.IsDead || player.Kiep != null) && dir != MoveDir.Stop)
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
            player.X = ClampX(x);
            player.Y = ClampY(y);
            player.MoveDirty = true;
            player.SaveDirty = true;
        }

        public void Tick(float dt, long nowMs)
        {
            foreach (PlayerEntity player in _players)
            {
                if (player.Dir == MoveDir.Stop || player.IsDead)
                {
                    continue;
                }

                Vec2 step = MoveDir.ToVector(player.Dir) * (player.Speed * dt);
                float x = ClampX(player.X + step.X);
                float y = ClampY(player.Y + step.Y);
                if (Math.Abs(x - player.X) > float.Epsilon || Math.Abs(y - player.Y) > float.Epsilon)
                {
                    player.X = x;
                    player.Y = y;
                    player.MoveDirty = true;
                    player.SaveDirty = true;
                }
            }

            foreach (MobEntity mob in _mobs)
            {
                MobBrain.Tick(mob, this, nowMs, dt);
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

        /// <summary>Một đòn đánh thường: tính sát thương (file 01 §2), trừ máu, phát DAMAGE, xử lý chết.</summary>
        public void ResolveAttack(Combatant src, Combatant dst, int coefBp, long nowMs)
        {
            src.LastCombatMs = nowMs;
            if (dst.Immune)
            {
                BroadcastDamage(src, dst, 0, DamageKind.Mien);
                return;
            }

            var input = new DamageInput
            {
                Attacker = src.Stats,
                Defender = dst.Stats,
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

            long amount = Math.Min(result.Amount, dst.Hp);
            dst.Hp -= amount;
            BroadcastDamage(src, dst, result.Amount, KindOf(result));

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

        /// <summary>Hồi sinh người chơi tại điểm hồi sinh của map (gói REVIVE). Trả mã lỗi, null = được.</summary>
        public string Revive(PlayerEntity player, ReviveMode mode)
        {
            if (!player.IsDead)
            {
                return ErrorCode.KhongHopLe;
            }

            // Hồi sinh tại chỗ cần Hoàn Hồn Phù (ITM_HOISINH) – mở khi có túi đồ (M3).
            if (mode != ReviveMode.DiemHoiSinh)
            {
                return ErrorCode.KhongHopLe;
            }

            if (_data.TryGetRespawnPoint(Def.Id, out int csvX, out int csvY))
            {
                Teleport(player, Def.CsvToWorldX(csvX), Def.CsvToWorldY(csvY));
            }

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
            mob.StateUntilMs = nowMs + mob.Spawn.HoiSinhGiay * 1000L;
            Broadcast(PacketCodec.Encode(Op.EntityDespawn, 0, nowMs, new EntityDespawn { EntityId = mob.Id, Reason = DespawnReason.Dead }));
        }

        /// <summary>Hồi sinh quái tại điểm ngẫu nhiên trong khu, đầy HP.</summary>
        public void RespawnMob(MobEntity mob, long nowMs)
        {
            PlaceInZone(mob);
            mob.Hp = mob.HpMax;
            mob.Aggro.Clear();
            mob.TargetId = 0;
            mob.Speed = mob.BaseSpeed;
            mob.Dir = MoveDir.Stop;
            mob.MoveDirty = false;
            MobBrain.StartIdle(mob, Random, nowMs);
            Broadcast(PacketCodec.Encode(Op.EntitySpawn, 0, nowMs, new EntitySpawn { Entity = mob.ToView() }));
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
            if (dead is MobEntity mob)
            {
                mob.State = MobState.Dead;
                mob.StateUntilMs = nowMs + MobBrain.CorpseMs;
                mob.Aggro.Clear();
                mob.TargetId = 0;
                Broadcast(PacketCodec.Encode(Op.Death, 0, nowMs, new DeathMsg { EntityId = mob.Id, KillerId = killer.Id }));
                if (killer is PlayerEntity hunter)
                {
                    // Người ra đòn cuối nhận đủ tu vi của quái (chia tổ đội theo file 19 làm ở lớp sau).
                    PlayerProgress.GainTuVi(_data, hunter, mob.Def.TuVi, mob.Def.Id);
                }

                return;
            }

            if (dead is PlayerEntity player)
            {
                player.MoveDirty = true;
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
                    new DeathMsg { EntityId = player.Id, KillerId = killer.Id, ReviveOptions = PlayerReviveOptions }));
            }
        }

        /// <summary>Bị sét đánh chết khi độ kiếp thất bại (file 02 §3.7): không mất tu vi theo luật chết thường.</summary>
        public void KillByKiep(PlayerEntity player, long nowMs)
        {
            player.Hp = 0;
            player.Dir = MoveDir.Stop;
            player.MoveDirty = true;
            ServerLog.Info(Tag, $"{player.Name} (#{player.Id}) bị Thiên Kiếp đánh chết ở {Def.Id}");
            Broadcast(PacketCodec.Encode(Op.Death, 0, nowMs,
                new DeathMsg { EntityId = player.Id, KillerId = player.Id, ReviveOptions = PlayerReviveOptions }));
        }

        private void Heal(Combatant target, long amount)
        {
            long healed = Math.Min(amount, target.HpMax - target.Hp);
            if (healed <= 0)
            {
                return;
            }

            target.Hp += healed;
            BroadcastDamage(target, target, healed, DamageKind.Hoi);
        }

        private void RegenPlayers(long nowMs)
        {
            foreach (PlayerEntity player in _players)
            {
                // Trong kiếp không hồi máu tự nhiên (file 02 §3.3).
                if (player.Untargetable || player.Hp >= player.HpMax)
                {
                    continue;
                }

                int rateBp = player.InCombat(nowMs) ? RegenInCombatBp : RegenOutOfCombatBp;
                Heal(player, Math.Max(1L, player.HpMax * rateBp / StatBlock.BaseBp));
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

        private void SpawnMobs()
        {
            IReadOnlyList<SpawnDef> spawns = _data.SpawnsOf(Def.Id);
            foreach (SpawnDef spawn in spawns)
            {
                if (!_data.TryGetMob(spawn.MobId, out MobDef def) || !_data.TryGetAiProfile(def.AiProfile, out AiProfileDef profile))
                {
                    ServerLog.Warn(Tag, $"{Def.Id} khu {spawn.Khu}: thiếu quái {spawn.MobId} hoặc AI của nó, bỏ qua");
                    continue;
                }

                int realm = _data.TryGetLevel(def.Level, out LevelStats stats) ? stats.RealmIndex : 0;
                float homeX = Def.CsvToWorldX(spawn.TamX);
                float homeY = Def.CsvToWorldY(spawn.TamY);
                for (int i = 0; i < spawn.SoCon; i++)
                {
                    var mob = new MobEntity(def, profile, spawn, homeX, homeY) { Map = this, RealmIndex = realm };
                    PlaceInZone(mob);
                    MobBrain.StartIdle(mob, Random, 0);
                    _mobs.Add(mob);
                    _mobsById[mob.Id] = mob;
                }
            }

            if (_mobs.Count > 0)
            {
                ServerLog.Info(Tag, $"{Def.Id}: sinh {_mobs.Count} quái từ {spawns.Count} khu");
            }
        }

        private void PlaceInZone(MobEntity mob)
        {
            double angle = Random.NextFloat() * Math.PI * 2.0;
            float radius = mob.Spawn.BanKinh * MathF.Sqrt(Random.NextFloat());
            mob.X = ClampX(mob.HomeX + radius * (float)Math.Cos(angle));
            mob.Y = ClampY(mob.HomeY + radius * (float)Math.Sin(angle));
            mob.FacingDir = (byte)Random.NextInt(0, MoveDir.Count);
        }

        private float ClampX(float x) => Math.Clamp(x, 0f, Def.Width);

        private float ClampY(float y) => Math.Clamp(y, 0f, Def.Height);
    }
}
