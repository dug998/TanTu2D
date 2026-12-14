using System.Net.Sockets;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Net;
using Game.Server.World;
using Game.Shared.Combat;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;
using Xunit;

namespace Game.Tests
{
    /// <summary>M1b: quái sinh theo spawn, AI file 20, đánh thường, chết, hồi sinh, hồi máu (file 01 §3–5).</summary>
    public class MobCombatTests
    {
        private const string MapId = "MAP_T";
        private const int MapW = 40;
        private const int MapH = 30;

        [Fact]
        public void CsvToWorld_FlipsYAndCentersTile()
        {
            var def = new MapDef(MapId, "Thử", MapW, MapH);

            Assert.Equal(11.5f, def.CsvToWorldX(11));
            Assert.Equal(7.5f, def.CsvToWorldY(22));
            Assert.Equal(MapH - 0.5f, def.CsvToWorldY(0));
        }

        [Fact]
        public void Map_SpawnsMobsInsideZone()
        {
            MapInstance map = CreateMap(aggressive: false, soCon: 6);

            Assert.Equal(6, map.Mobs.Count);
            foreach (MobEntity mob in map.Mobs)
            {
                Assert.Equal(MobState.Idle, mob.State);
                Assert.True(mob.DistanceTo(mob.HomeX, mob.HomeY) <= 5.01f);
                Assert.Equal(mob.HpMax, mob.Hp);
            }
        }

        [Fact]
        public void PlayerAttack_ChecksRangeCooldownAndTarget()
        {
            MapInstance map = CreateMap(aggressive: false, soCon: 1);
            MobEntity mob = map.Mobs[0];
            PlayerEntity player = AddPlayer(map, mob.X + 3f, mob.Y);

            Assert.Equal(ErrorCode.NgoaiTam, map.PlayerAttack(player, mob.Id, 1000));
            Assert.Equal(ErrorCode.MucTieuSai, map.PlayerAttack(player, 999, 1000));

            player.X = mob.X + 1f;
            Assert.Null(map.PlayerAttack(player, mob.Id, 1000));
            Assert.True(mob.Hp < mob.HpMax);
            Assert.Equal(ErrorCode.DangHoiChieu, map.PlayerAttack(player, mob.Id, 1000 + PlayerEntity.NormalAttackCooldownMs - 1));
            Assert.Null(map.PlayerAttack(player, mob.Id, 1000 + PlayerEntity.NormalAttackCooldownMs));
        }

        [Fact]
        public void PassiveMob_IgnoresPlayerUntilHit_ThenChasesAndAttacks()
        {
            MapInstance map = CreateMap(aggressive: false, soCon: 1);
            MobEntity mob = map.Mobs[0];
            PlayerEntity player = AddPlayer(map, mob.X + 1f, mob.Y);
            long now = 0;

            Run(map, ref now, 1000);
            Assert.NotEqual(MobState.Engaged, mob.State);
            Assert.Equal(player.HpMax, player.Hp);

            player.X = mob.X + 1f;
            player.Y = mob.Y;
            Assert.Null(map.PlayerAttack(player, mob.Id, now));
            Assert.Equal(MobState.Engaged, mob.State);

            Run(map, ref now, 3000);
            Assert.True(player.Hp < player.HpMax, "quái bị đánh phải đánh trả");
        }

        [Fact]
        public void AggressiveMob_EngagesPlayerInDetectRange()
        {
            MapInstance map = CreateMap(aggressive: true, soCon: 1);
            MobEntity mob = map.Mobs[0];
            AddPlayer(map, mob.X + 3f, mob.Y);
            long now = 0;

            Run(map, ref now, 100);

            Assert.Equal(MobState.Engaged, mob.State);
        }

        [Fact]
        public void Mob_ReturnsWhenPulledBeyondLeash_ImmuneThenFullHp()
        {
            MapInstance map = CreateMap(aggressive: false, soCon: 1);
            MobEntity mob = map.Mobs[0];
            PlayerEntity player = AddPlayer(map, mob.X + 1f, mob.Y);
            long now = 0;
            Assert.Null(map.PlayerAttack(player, mob.Id, now));
            long hurtHp = mob.Hp;
            Assert.True(hurtHp < mob.HpMax);

            mob.X = mob.HomeX + 10.5f;
            mob.Y = mob.HomeY;
            player.X = mob.X + 1f;
            player.Y = mob.Y;
            Run(map, ref now, 50);
            Assert.Equal(MobState.Return, mob.State);
            Assert.True(mob.Immune);

            Run(map, ref now, 5000);
            Assert.Equal(MobState.Idle, mob.State);
            Assert.Equal(mob.HpMax, mob.Hp);
            Assert.Empty(mob.Aggro);
        }

        [Fact]
        public void MobDeath_CorpseThenGoneThenRespawnFullHp()
        {
            MapInstance map = CreateMap(aggressive: false, soCon: 1);
            MobEntity mob = map.Mobs[0];
            PlayerEntity player = AddPlayer(map, mob.X + 1f, mob.Y);
            mob.Hp = 1;
            long now = 0;

            Assert.Null(map.PlayerAttack(player, mob.Id, now));
            Assert.True(mob.IsDead);
            Assert.Equal(MobState.Dead, mob.State);
            Assert.Equal(ErrorCode.MucTieuSai, map.PlayerAttack(player, mob.Id, now + 1000));

            Run(map, ref now, MobBrain.CorpseMs + 100);
            Assert.Equal(MobState.Gone, mob.State);
            Assert.False(mob.Visible);

            Run(map, ref now, RespawnSeconds * 1000);
            Assert.True(mob.Visible);
            Assert.Equal(mob.HpMax, mob.Hp);
        }

        [Fact]
        public void PlayerKilledByMob_LosesOnePercentTuVi_RevivesAtPointWithHalfHp()
        {
            MapInstance map = CreateMap(aggressive: true, soCon: 1);
            MobEntity mob = map.Mobs[0];
            PlayerEntity player = AddPlayer(map, mob.X + 1f, mob.Y);
            player.Record.TuVi = 10_000;
            player.Hp = 1;
            long now = 0;

            Run(map, ref now, 2000);
            Assert.True(player.IsDead);
            Assert.Equal(9_900, player.Record.TuVi);
            Assert.False(MapInstance.SetInput(player, 0));
            Assert.Equal(ErrorCode.DangChet, map.PlayerAttack(player, mob.Id, now));

            Assert.Equal(ErrorCode.KhongCoVatPham, map.Revive(player, ReviveMode.TaiCho));
            Assert.Null(map.Revive(player, ReviveMode.DiemHoiSinh));
            Assert.Equal(player.HpMax / 2, player.Hp);
            Assert.Equal(3.5f, player.X);
            Assert.Equal(MapH - 17 - 0.5f, player.Y);
            Assert.Equal(ErrorCode.KhongHopLe, map.Revive(player, ReviveMode.DiemHoiSinh));
        }

        [Fact]
        public void Regen_OutOfCombatTwoPercentEveryFiveSeconds()
        {
            MapInstance map = CreateMap(aggressive: false, soCon: 0);
            PlayerEntity player = AddPlayer(map, 5f, 5f);
            player.Hp = player.HpMax / 2;
            long start = player.Hp;
            long now = 0;

            Run(map, ref now, MapInstance.RegenIntervalMs + 50);

            long expectedPerTick = player.HpMax * 200 / 10000;
            Assert.Equal(start + 2 * expectedPerTick, player.Hp);
        }

        private const int RespawnSeconds = 6;

        private static void Run(MapInstance map, ref long now, int ms)
        {
            const int step = 50;
            for (int t = 0; t < ms; t += step)
            {
                now += step;
                map.Tick(step / 1000f, now);
            }
        }

        private static MapInstance CreateMap(bool aggressive, int soCon)
        {
            var data = new StaticData();
            var def = new MapDef(MapId, "Thử", MapW, MapH);
            data.AddMap(def);
            data.AddLevel(new LevelStats(0, 200, 100, "REALM_00"));
            data.AddLevel(new LevelStats(1, 263, 121, "REALM_01"));
            data.AddAiProfile(new AiProfileDef
            {
                Id = "AI_T",
                Aggressive = aggressive,
                DetectRange = 4f,
                AttackRange = 1.5f,
                SpeedBp = 9000,
                AttackCycleMs = 1500,
                PatrolRadius = 6f,
                IdleMinMs = 3000,
                IdleMaxMs = 8000,
                Leash = 10f,
                GiveUpMs = 8000,
                SwitchTargetBp = 11000,
                ReturnSpeedBp = 15000
            });
            data.AddMob(new MobDef("MOB_T", MapId, 0, "", "AI_T", 120, 30, 5, 10, 10000, "Quái thử"));
            data.AddSpawn(new SpawnDef(MapId, "A", 20, 15, 5, "MOB_T", soCon, RespawnSeconds, 0));
            data.AddRespawnPoint(MapId, 3, 17);
            return new MapInstance(def, 1, data, new XorShiftRandom(42));
        }

        private static PlayerEntity AddPlayer(MapInstance map, float x, float y)
        {
            var record = new PlayerRecord { PlayerId = 7, Name = "Thử", Gender = "M", Level = 1, MapId = MapId };
            var session = new ClientSession(new TcpClient(), null);
            StatBlock stats = StatCalculator.CalculateBaseStats(1);
            var player = new PlayerEntity(session, record)
            {
                Speed = 4f,
                Stats = stats,
                Level = 1,
                RealmIndex = 1,
                HpMax = stats.Hp,
                Hp = stats.Hp
            };
            map.Add(player);
            player.X = x;
            player.Y = y;
            return player;
        }
    }
}
