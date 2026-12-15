using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Channels;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Net;
using Game.Server.Rng;
using Game.Server.World;
using Game.Shared.Item;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using Game.Shared.Model;
using Game.Shared.Random;
using Game.Shared.Skill;
using Xunit;

namespace Game.Tests
{
    public sealed class BossTests
    {
        private const string Home = LevelUpTests.MapId;
        private const string Pill = "PIL_HP_1";
        private readonly StaticData _data = LevelUpTests.CreateData();
        private readonly GameWorld _world;

        public BossTests()
        {
            _world = new GameWorld(_data, null, new RngService(77), 30);
            _data.Items.AddItem(new ItemRow { Id = Pill, StackMax = 999 });
            _data.AddAiProfile(new AiProfileDef { Id = "AI", SpeedBp = 10000, ReturnSpeedBp = 10000, AttackCycleMs = 2000 });
            _data.Skills.AddEffect(new SkillEffectRow { Id = "D", Loai = "DAMAGE", GiaTriLv1 = 10000 });
            _data.Skills.AddEffect(new SkillEffectRow { Id = "EF_B101_HOI", Loai = "HEAL_MAXHP", GiaTriLv1 = 500, MucTieu = "SELF" });
            _data.MobSkills["LINE"] = new("LINE", SkillShape.Thang, 5, 2, 0, 0, 1, 1000, 6000, new[] { "D" });
            _data.MobSkills["HEAL"] = new("HEAL", SkillShape.Buff, 0, 0, 0, 0, 1, 1000, 9000, new[] { "EF_B101_HOI" });
        }

        private MapDef Setup(string code = "QUA_DEU")
        {
            var map = new MapDef("FIELD", "Thử", 40, 30) { Loai = code == "DANH_DAN" ? "INSTANCE" : "BAI" };
            _data.AddMap(map);
            var template = new MobDef("B", map.Id, 5, "KIM", "AI", 100000, 100, 1, 0, 10000, "Boss", rank: "BOSS");
            var args = new Dictionary<string, int>
            {
                ["chu_ky_phut"] = 15, ["bao_truoc_giay"] = 30, ["nguong_st_bp"] = 50, ["thua_mat_bp"] = 5000
            };
            var boss = new BossDef(template, new BossSpotDef(map.Id, 10, 10, "ACT"), new BossMechanicDef(code, args),
                2000, 1000, 10000);
            boss.Phases.Add(new(1, 10000, new[] { "LINE" }, new string[0]));
            boss.Phases.Add(new(2, 5000, new[] { "HEAL" }, new string[0]));
            _data.Bosses.Add(boss.Id, boss);
            _data.Items.AddDropRow(new DropRow { PoolId = "POOL", ItemId = Pill, SlMin = 5, SlMax = 5, TiLeBp = 10000, DieuKien = "BOSS=B" });
            var quest = new QuestDef(code == "DANH_DU" ? "QST_L1_02" : "QST_L1_01", "", 0, 1, "", "N", "N", false, "Thử");
            quest.Steps.Add(new(1, "TALK", "N", 1));
            quest.Steps.Add(new(2, "CLEAR_DUNGEON", "ACT", 1));
            _data.Quests.All.Add(quest.Id, quest);
            return map;
        }

        private PlayerEntity Join(long id = 1)
        {
            var record = new PlayerRecord { PlayerId = id, Name = $"An{id}", Level = 5, MapId = Home, X = 2, Y = 2 };
            _world.Join(new ClientSession(new TcpClient(), null), record, 1, Home, 2, 2);
            Assert.True(_world.TryGetPlayer(id, out PlayerEntity p));
            return p;
        }

        private PlayerEntity Fight()
        {
            var map = Setup();
            var p = Join();
            _world.ChangeMap(p, map, 12.5f, 19.5f);
            Assert.True(p.Map.Encounter.Spawn(0));
            Read(p);
            return p;
        }

        private static void Lethal(Combatant attacker, Combatant target, long now)
        {
            target.Hp = 1;
            attacker.Stats.Hit = 99999;
            for (int i = 0; i < 10 && !target.IsDead; i++)
            {
                attacker.Map.ResolveAttack(attacker, target, 10000, now);
            }
            Assert.True(target.IsDead);
        }

        [Theory]
        [InlineData(20.5f, true)]
        [InlineData(20.51f, false)]
        public void Warning_FixedLine_UsesPositionAtImpact(float y, bool hit)
        {
            var p = Fight();
            var mob = p.Map.Encounter.Mob;
            mob.Stats.Hit = 99999;
            long hp = p.Hp;
            Assert.True(MobSkillFlow.TryCast(mob, p, "LINE", 0));
            Assert.Equal(Op.MobSkillWarn, Assert.Single(Read(p)).Op);
            p.Y = y;
            MobBrain.Tick(mob, p.Map, 999, 1);
            Assert.Equal(hp, p.Hp);
            Assert.Equal(10.5f, mob.X);
            MobBrain.Tick(mob, p.Map, 1000, 0);
            Assert.Equal(hit, p.Hp < hp);
            Assert.Contains(Read(p), m => m.Op == Op.MobSkillHit);
            Assert.False(MobSkillFlow.TryCast(mob, p, "LINE", 1001));
        }

        [Fact]
        public void MultipleCircles_FixedInsideRange()
        {
            var p = Fight();
            var mob = p.Map.Encounter.Mob;
            _data.MobSkills["POINT"] = new("POINT", SkillShape.TronDiem, 6, 0, 1, 0, 3, 1500, 9000, new[] { "D" });
            p.X = 25;
            Assert.True(MobSkillFlow.TryCast(mob, p, "POINT", 0));
            var warn = RoundTrip(mob.Warning);
            Assert.Equal(6, warn.Points.Length);
            for (int i = 0; i < 6; i += 2)
            {
                var point = new Vec2(warn.Points[i], warn.Points[i + 1]);
                Assert.True((point - new Vec2(mob.X, mob.Y)).Length <= 6.001f);
                Assert.True((point - new Vec2(16.5f, mob.Y)).Length <= 1.501f);
                Assert.True(MobSkillFlow.Contains(warn, point));
            }
        }

        [Theory]
        [InlineData(2, 65000, false)]
        [InlineData(3, 60000, true)]
        public void Heal_InterruptOnThirdHit(int hits, int hp, bool interrupted)
        {
            var p = Fight();
            var mob = p.Map.Encounter.Mob;
            mob.Hp = 60000;
            Assert.True(MobSkillFlow.TryCast(mob, p, "HEAL", 0));
            for (int i = 0; i < hits; i++)
            {
                MobBrain.OnDamaged(mob, p, 1, 997 + i);
            }
            MobSkillFlow.Tick(mob, 1000);
            Assert.Equal(hp, mob.Hp);
            var packet = Assert.Single(Read(p), m => m.Op == Op.MobSkillHit);
            Assert.Equal(interrupted, PacketCodec.ReadBody<MobSkillHit>(packet.Body).Interrupted);
        }

        [Fact]
        public void Phase_AtHalfOnce_EnrageAndReset()
        {
            var p = Fight();
            var flow = p.Map.Encounter;
            var mob = flow.Mob;
            Assert.Equal(3, mob.ToView().Rank);
            mob.Hp = 50000;
            MobBrain.OnDamaged(mob, p, 50000, 100);
            MobBrain.OnDamaged(mob, p, 1, 101);
            Assert.Equal("HEAL", Assert.Single(flow.Phase.Skills));
            Assert.Single(Read(p), m => m.Op == Op.BossState);
            p.Map.Tick(0, 2100);
            Assert.Equal(110, mob.Stats.Atk);
            mob.X += 3;
            p.Map.Tick(0, 10101);
            Assert.Equal(mob.HpMax, mob.Hp);
            Assert.Equal(mob.HomeX, mob.X);
            Assert.Equal(1, flow.Phase.Phase);
            Assert.Equal(100, mob.Stats.Atk);
            Assert.Null(mob.Warning);
        }

        [Fact]
        public void ScheduledBoss_WarnOnce_NoDuplicate_SpawnAgainAfterDeath()
        {
            var def = Setup();
            var map = new MapInstance(def, 1, _data, new XorShiftRandom(5), startMs: 0);
            var p = LevelUpTests.AddPlayer(_data, map, 5);
            map.Tick(0, 869999);
            Assert.DoesNotContain(Read(p), m => m.Op == Op.BossWarn);
            map.Tick(0, 870000);
            map.Tick(0, 899999);
            Assert.Null(map.Encounter.Mob);
            var packet = Assert.Single(Read(p), m => m.Op == Op.BossWarn);
            Assert.Equal(30, PacketCodec.ReadBody<BossWarn>(packet.Body).Sec);
            map.Tick(0, 900000);
            var boss = Assert.Single(map.Mobs);
            map.Tick(0, 1800000);
            Assert.Same(boss, Assert.Single(map.Mobs));
            p.World = _world;
            Lethal(p, boss, 1800001);
            map.Tick(0, 2700000);
            Assert.Same(boss, map.Encounter.Mob);
            map.Tick(0, 2700001);
            Assert.NotSame(boss, Assert.Single(map.Mobs));
        }

        [Fact]
        public void SharedBoss_ExactThresholdAndFinalHit_OnePrivateDropEach()
        {
            var p = Fight();
            var other = Join(2);
            var last = Join(3);
            var map = p.Map;
            _world.ChangeMap(other, map.Def, p.X, p.Y);
            _world.ChangeMap(last, map.Def, p.X, p.Y);
            var boss = map.Encounter.Mob;
            MobBrain.OnDamaged(boss, p, 499, 1);
            MobBrain.OnDamaged(boss, other, 500, 2);
            MobBrain.OnDamaged(boss, last, 499, 3);
            Lethal(last, boss, 4);
            Assert.Equal(2, map.Loots.Count);
            Assert.All(map.Loots, d => Assert.True(d.Private));
            Assert.Single(map.Loots, d => d.OwnerId == other.Id);
            Assert.Single(map.Loots, d => d.OwnerId == last.Id);
            map.ResolveAttack(last, boss, 10000, 5);
            Assert.Equal(2, map.Loots.Count);
        }

        [Fact]
        public void SharedBoss_RejoiningGetsOneRollOnly()
        {
            var p = Fight();
            var other = Join(2);
            var home = other.Map.Def;
            var map = p.Map;
            _world.ChangeMap(other, map.Def, p.X, p.Y);
            MobBrain.OnDamaged(map.Encounter.Mob, other, 500, 1);
            _world.ChangeMap(other, home, 2, 2);
            Lethal(p, map.Encounter.Mob, 2);
            Assert.Empty(map.Loots);
            _world.ChangeMap(other, map.Def, p.X, p.Y);
            _world.ChangeMap(other, home, 2, 2);
            _world.ChangeMap(other, map.Def, p.X, p.Y);
            Assert.Equal(other.Id, Assert.Single(map.Loots).OwnerId);
        }

        [Fact]
        public void ConeAndCircle_IncludeBoundaryOnly()
        {
            var w = new MobSkillWarn { Shape = (byte)SkillShape.Non, DirX = 1, Radius = 5, AngleDeg = 90 };
            Assert.True(MobSkillFlow.Contains(w, new Vec2(3, 3)));
            Assert.False(MobSkillFlow.Contains(w, new Vec2(3, 3.1f)));
            w.Shape = (byte)SkillShape.TronQuanh;
            Assert.True(MobSkillFlow.Contains(w, new Vec2(0, 5)));
            Assert.False(MobSkillFlow.Contains(w, new Vec2(0, 5.01f)));
        }

        [Fact]
        public void Dash_StopsAtWall()
        {
            var p = Fight();
            var mob = p.Map.Encounter.Mob;
            _data.MobSkills["DASH"] = _data.MobSkills["LINE"] with { Id = "DASH", Shape = SkillShape.Luot };
            mob.X = 38;
            p.X = 39;
            Assert.True(MobSkillFlow.TryCast(mob, p, "DASH", 0));
            MobSkillFlow.Tick(mob, 1000);
            Assert.InRange(mob.X, 39, 40);
        }

        [Fact]
        public void Shield_AbsorbsAndExpires()
        {
            var p = Fight();
            var mob = p.Map.Encounter.Mob;
            _data.Skills.AddBuff(new BuffRow { Id = "SH", TangToiDa = 1, LuatGanLai = "LAM_MOI", Tot = true });
            _data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "S", Loai = "SHIELD_MAXHP", BuffId = "SH", GiaTriLv1 = 1500, ThoiGianLv1Ms = 1000, MucTieu = "SELF"
            });
            _data.MobSkills["S"] = _data.MobSkills["HEAL"] with { Id = "S", Effects = new[] { "S" } };
            Assert.True(MobSkillFlow.TryCast(mob, p, "S", 0));
            MobSkillFlow.Tick(mob, 1000);
            Assert.Equal(15000, mob.Shield);
            p.Stats.Hit = 99999;
            p.Map.ResolveAttack(p, mob, 10000, 1999);
            Assert.True(mob.Shield < 15000);
            Assert.Equal(mob.HpMax, mob.Hp);
            p.Map.ResolveAttack(p, mob, 10000, 2000);
            Assert.True(mob.Hp < mob.HpMax);
        }

        [Fact]
        public void Pills_LossReturnQuestAndExit()
        {
            var def = Setup("DANH_DAN");
            var p = Join();
            Assert.False(_world.CanEnterInstance(p, def.Id, out _));
            p.Quests.Entries["QST_L1_01"] = new(2, 0, 0);
            Assert.True(_world.CanEnterInstance(p, def.Id, out _));
            PlayerItems.GiveItem(_data, p, Pill, 5, "TEST");
            _world.ChangeMap(p, def, 5, 5);
            var stage = p.Map;
            Lethal(stage.Encounter.Mob, p, 1);
            stage.Tick(0, 2);
            Assert.Equal(Home, p.Map.Def.Id);
            Assert.False(p.IsDead);
            Assert.Equal(3, p.Bag.CountOf(Pill));
            _world.ChangeMap(p, def, 5, 5);
            Lethal(p, p.Map.Encounter.Mob, 10);
            Assert.Equal(5, p.Bag.CountOf(Pill));
            Assert.Equal(5, Assert.Single(p.Map.Loots).Qty);
            Assert.Equal(QuestProgress.Complete, p.Quests.Entries["QST_L1_01"].State);
            p.Map.Tick(0, 10009);
            Assert.Equal(def.Id, p.Map.Def.Id);
            p.Map.Tick(0, 10010);
            Assert.Equal(Home, p.Map.Def.Id);
        }

        [Fact]
        public void Pills_PaidQuestOnlyOneReplay()
        {
            var def = Setup("DANH_DAN");
            var p = Join();
            p.Quests.Entries["QST_L1_01"] = new(2, 1, QuestProgress.Paid);
            Assert.True(_world.CanEnterInstance(p, def.Id, out _));
            _world.ChangeMap(p, def, 1, 2);
            Assert.True(_world.LeaveInstance(p));
            Assert.False(_world.CanEnterInstance(p, def.Id, out _));
        }

        [Fact]
        public void Duel_PrivateRingNoDeathWinAndReturn()
        {
            var def = Setup("DANH_DU");
            var p = Join();
            p.Quests.Entries["QST_L1_02"] = new(2, 0, 0);
            _world.ChangeMap(p, def, 11, 19);
            var original = p.Map;
            original.Tick(0, 1);
            Assert.True(p.Map.IsDuel);
            var mob = Assert.Single(p.Map.Mobs);
            p.Map.Teleport(p, 32, 19);
            p.Map.Tick(0, 2);
            Assert.True(p.DistanceTo(mob) <= 8);
            p.Hp = 1;
            mob.Hp = 100;
            mob.Stats.Hit = 99999;
            p.Map.ResolveAttack(mob, p, 10000, 3);
            Assert.Equal(1, p.Hp);
            Assert.Equal(mob.HpMax, mob.Hp);
            Assert.DoesNotContain(Read(p), m => m.Op == Op.Death);
            Lethal(p, mob, 4);
            Assert.Equal(QuestProgress.Complete, p.Quests.Entries["QST_L1_02"].State);
            p.Map.Tick(0, 10004);
            Assert.Same(original, p.Map);
            Assert.Equal((11f, 19f), (p.X, p.Y));
        }

        [Fact]
        public void Codec_BossStateAndWarn()
        {
            var state = RoundTrip(new BossState { BossId = "B", EntityId = 8, Phase = 2, HpPctBp = 4000 });
            Assert.Equal(("B", 8L, (byte)2, 4000), (state.BossId, state.EntityId, state.Phase, state.HpPctBp));
            var warn = RoundTrip(new BossWarn { BossId = "B", X = 24, Y = 20, Sec = 30 });
            Assert.Equal(("B", 24f, 20f, 30), (warn.BossId, warn.X, warn.Y, warn.Sec));
            Assert.True(RoundTrip(new MobSkillHit { Interrupted = true }).Interrupted);
        }

        private static T RoundTrip<T>(T msg) where T : IMessage, new()
        {
            byte[] bytes = PacketCodec.Encode("TEST", 1, 1, msg);
            var frame = new FrameReader();
            frame.Append(bytes, 0, bytes.Length);
            Assert.True(frame.TryRead(out ByteBuffer body));
            PacketHeader.Read(body);
            return PacketCodec.ReadBody<T>(body);
        }

        private static List<(string Op, ByteBuffer Body)> Read(PlayerEntity player)
        {
            var field = typeof(ClientSession).GetField("_outbox", BindingFlags.Instance | BindingFlags.NonPublic);
            var queue = (Channel<byte[]>)field.GetValue(player.Session);
            var messages = new List<(string, ByteBuffer)>();
            var frames = new FrameReader();
            while (queue.Reader.TryRead(out byte[] bytes))
            {
                frames.Append(bytes, 0, bytes.Length);
                Assert.True(frames.TryRead(out ByteBuffer body));
                messages.Add((PacketHeader.Read(body).Op, body));
            }

            return messages;
        }
    }
}
