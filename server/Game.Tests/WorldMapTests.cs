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
using Game.Shared.Map;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;
using Game.Shared.Serialization;
using Xunit;

namespace Game.Tests
{
    public sealed class WorldMapTests
    {
        private const string A = "MAP_TEST_A";
        private const string B = "MAP_TEST_B";
        private const string Dungeon = "MAP_910";
        private const string Wall = "MAP MAP_TEST_A 7 5 TS_DQ\nTANG\n0000000\n0000000\n0000000\n0000000\n0000000\nO\n.......\n...#...\n...#...\n...#...\n.......\n";

        private readonly StaticData _data = LevelUpTests.CreateData();
        private readonly MapDef _a = new MapDef(A, "Thôn", 7, 5) { Loai = "THON" };
        private readonly MapDef _b = new MapDef(B, "Trấn", 7, 5) { Loai = "THANH" };
        private readonly MapDef _instance = new MapDef(Dungeon, "Phó bản", 7, 5) { Loai = "INSTANCE", LevelMin = 5 };
        private readonly GameWorld _world;

        public WorldMapTests()
        {
            _data.AddMap(_a);
            _data.AddMap(_b);
            _data.AddMap(_instance);
            _data.Layouts.Add(MapLayout.Parse(Wall));
            _world = new GameWorld(_data, null, new RngService(73), 30);
        }

        [Theory]
        [InlineData(1.5f, 9f, 2.699f)]
        [InlineData(5.5f, -9f, 4.301f)]
        public void Slide_CannotSkipThinWall(float x, float dx, float expected)
        {
            CollisionGrid grid = MapLayout.Parse(Wall).ToCollisionGrid();
            Vec2 result = MoveCollision.Slide(grid, x, 2.5f, dx, 0.7f);
            Assert.Equal(expected, result.X, 3);
            Assert.Equal(3.2f, result.Y, 3);
            Assert.True(MoveCollision.CanStand(grid, result.X, result.Y));
        }

        [Fact]
        public void Tick_StopsAtWall_AndTeleportFindsFreeCell()
        {
            PlayerEntity player = Join();
            Assert.True(MapInstance.SetInput(player, 0));
            player.Map.Tick(1, 100);
            Assert.Equal(2.699f, player.X, 3);
            player.Map.Teleport(player, 3.5f, 2.5f);
            Assert.True(MoveCollision.CanStand(player.Map.Grid, player.X, player.Y));
            Assert.NotEqual(3.5f, player.X);
        }

        [Fact]
        public void NearestStandable_FindsExitBeyondFourBlockedCells()
        {
            var grid = new CollisionGrid(9, 1, new Vec2(0, 0));
            for (int x = 0; x < 8; x++)
            {
                grid.SetCell(x, 0, CellType.Solid);
            }

            Vec2 result = GridPathFinder.NearestStandable(grid, new Vec2(0.5f, 0.5f), MoveCollision.BodyHalfExtent);
            Assert.Equal(8.5f, result.X);
        }

        [Fact]
        public void Chase_GoesAroundWall()
        {
            AddZone("A", 1, 0);
            PlayerEntity player = Join();
            MapInstance map = player.Map;
            map.Teleport(player, 5.5f, 2.5f);
            MobEntity mob = Assert.Single(map.Mobs);
            MobBrain.OnDamaged(mob, player, 10, 1);
            bool detour = false;
            for (int i = 1; i <= 120 && mob.DistanceTo(player) > 0.85f; i++)
            {
                MobBrain.Tick(mob, map, i * 50, 0.05f);
                Assert.True(MoveCollision.CanStand(map.Grid, mob.X, mob.Y));
                detour |= mob.Y < 0.71f || mob.Y > 4.29f;
            }
            Assert.True(detour);
            Assert.True(mob.DistanceTo(player) < 1f);
        }

        [Fact]
        public void Gate_LevelNoticeIsThrottled()
        {
            _a.Gates.Add(new GateDef(1, 2, _b, 0, 2, "TAY", 7));
            PlayerEntity player = Join();
            Read(player);
            _world.TickMaps(0, 100);
            _world.TickMaps(0, 300);
            Assert.Same(_a, player.Map.Def);
            var packet = Assert.Single(Read(player), p => p.Op == Op.Notice);
            Assert.Contains("cấp 7", PacketCodec.ReadBody<NoticeMsg>(packet.Body).TextId);
            _world.TickMaps(0, 3100);
            Assert.Contains(Read(player), p => p.Op == Op.Notice);
        }

        [Theory]
        [InlineData("TAY", 0, 2, 2.5f, 2.5f)]
        [InlineData("DONG", 6, 2, 4.5f, 2.5f)]
        [InlineData("BAC", 2, 0, 2.5f, 2.5f)]
        [InlineData("NAM", 2, 4, 2.5f, 2.5f)]
        public void Gate_UsesInset_AndMovesBothPlayersOnce(string direction, int x, int y, float endX, float endY)
        {
            _a.Gates.Add(new GateDef(1, 2, _b, x, y, direction, 5));
            _b.Gates.Add(new GateDef((int)endX, 2, _a, 0, 2, "TAY", 0));
            PlayerEntity first = Join();
            PlayerEntity second = Join(2);
            _world.TickMaps(0, 1000);
            _world.TickMaps(0, 2499);
            Assert.Same(_b, first.Map.Def);
            Assert.Same(first.Map, second.Map);
            Assert.Equal(endX, first.X);
            Assert.Equal(endY, first.Y);
            _world.TickMaps(0, 2500);
            Assert.Same(_a, first.Map.Def);
        }

        [Fact]
        public void Teleport_GuideChecksRangeAndSect_ThenSendsAckBeforeChange()
        {
            AddNpc("SECT_GUIDE;TELEPORT");
            _data.Items.AddNpc(new NpcDef { Id = "MASTER", MapId = B, VaiTro = "CHUONGMON", SectId = "SECT_KIM" });
            PlayerEntity p = Join();
            var req = new NpcTeleportReq { NpcId = "N", MapId = "SECT_HOME" };
            p.Map.Teleport(p, 6, 2);
            Assert.Equal(ErrorCode.XaNpc, GateFlow.ResolveNpc(_world, p, req, out _));
            p.Map.Teleport(p, 1, 2);
            Assert.Equal(ErrorCode.ChuaCoPhai, GateFlow.ResolveNpc(_world, p, req, out _));
            p.Record.SectId = "SECT_KIM";
            req.MapId = B;
            Assert.Equal(ErrorCode.KhongHopLe, GateFlow.ResolveNpc(_world, p, req, out _));
            req.MapId = "SECT_HOME";
            Read(p);
            _world.NpcTeleport(p.Session, 9, req);
            var packets = Read(p);
            Assert.Equal(Op.Ok(Op.NpcTeleport), packets[0].Op);
            Assert.Equal(Op.MapChange, packets[1].Op);
            Assert.Same(_b, p.Map.Def);
        }

        [Fact]
        public void Teleport_NormalNpcCannotBypassLevelOrDungeon()
        {
            AddNpc("TELEPORT");
            PlayerEntity p = Join();
            _b.LevelMin = 6;
            var req = new NpcTeleportReq { NpcId = "N", MapId = B };
            Assert.Equal(ErrorCode.KhongHopLe, GateFlow.ResolveNpc(_world, p, req, out _));
            req.MapId = Dungeon;
            Assert.Equal(ErrorCode.KhongHopLe, GateFlow.ResolveNpc(_world, p, req, out _));
            req.MapId = B;
            _b.LevelMin = 5;
            Assert.Null(GateFlow.ResolveNpc(_world, p, req, out MapDef dest));
            Assert.Same(_b, dest);
        }

        [Fact]
        public void Instance_IsPrivate_SavesReturnPoint_AndExpiresWhenEmpty()
        {
            AddNpc("DUNGEON_ENTRY", Dungeon);
            PlayerEntity p = Join();
            PlayerEntity q = Join(2);
            var req = new NpcTeleportReq { NpcId = "N", MapId = Dungeon };
            _world.NpcTeleport(p.Session, 2, req);
            _world.NpcTeleport(q.Session, 3, req);
            MapInstance first = p.Map;
            Assert.Same(_instance, first.Def);
            Assert.Same(_instance, q.Map.Def);
            Assert.NotSame(first, q.Map);
            Assert.Equal(A, p.ToSave().MapId);
            Assert.True(_world.LeaveInstance(p));
            Assert.Equal((1f, 2f), (p.X, p.Y));
            _world.TickMaps(0, 1);
            _world.TickMaps(0, 60001);
            _world.NpcTeleport(p.Session, 4, req);
            Assert.NotSame(first, p.Map);
            Assert.Same(_instance, p.Map.Def);
            _world.Leave(q.Session);
            PlayerEntity reconnect = Join(2);
            Assert.Same(_a, reconnect.Map.Def);
        }

        [Fact]
        public void RankedSpawns_ScaleStatsAndNotifyOnRespawn()
        {
            _a.Loai = "BAI";
            _a.LeaderName = "Vua Thỏ";
            _a.LeaderTier = 1;
            AddZone("A", 1, 1);
            AddZone("B", 5, 0);
            _data.Ranks["TINH_ANH"] = new MobRankDef { Id = "TINH_ANH", HpBp = 80000, Count = 3, SizeBp = 13000 };
            _data.Ranks["THU_LINH"] = new MobRankDef { Id = "THU_LINH", AtkBp = 60000, TuViBp = 400000, RespawnMs = 7200000, Announce = true };
            PlayerEntity p = Join();
            MapInstance map = p.Map;
            var elites = map.Mobs.Where(m => m.Rank == "TINH_ANH").ToList();
            Assert.Equal(3, elites.Count);
            Assert.All(elites, m => Assert.Equal(800, m.HpMax));
            Assert.Equal(13000, elites[0].ToView().SizeBp);
            MobEntity leader = Assert.Single(map.Mobs, m => m.Rank == "THU_LINH");
            Assert.Equal("Vua Thỏ", leader.Name);
            Assert.Equal(1, leader.Spawn.Tang);
            Assert.Equal(60, leader.Stats.Atk);
            Assert.Equal(200, leader.TuVi);
            Assert.Contains(Read(p), m => m.Op == Op.Notice);
            map.HideDeadMob(leader, 10);
            Assert.Equal(7200010, leader.StateUntilMs);
            map.RespawnMob(leader, leader.StateUntilMs);
            Assert.Contains(Read(p), m => m.Op == Op.Notice);
        }

        [Fact]
        public void Codec_PreservesRankSizeAndTeleportRequest()
        {
            var frame = new FrameReader();
            byte[] bytes = PacketCodec.Encode(Op.EntitySpawn, 0, 1, new EntitySpawn
            {
                Entity = new EntityView { Rank = 2, SizeBp = 16000, WeaponEnhance = 8 }
            });
            frame.Append(bytes, 0, bytes.Length);
            Assert.True(frame.TryRead(out ByteBuffer body));
            PacketHeader.Read(body);
            EntityView view = PacketCodec.ReadBody<EntitySpawn>(body).Entity;
            Assert.Equal((2, 16000, 8), ((int)view.Rank, (int)view.SizeBp, (int)view.WeaponEnhance));
            bytes = PacketCodec.Encode(Op.NpcTeleport, 1, 2, new NpcTeleportReq { NpcId = "N", MapId = Dungeon });
            frame.Append(bytes, 0, bytes.Length);
            Assert.True(frame.TryRead(out body));
            Assert.Equal(Op.NpcTeleport, PacketHeader.Read(body).Op);
            NpcTeleportReq req = PacketCodec.ReadBody<NpcTeleportReq>(body);
            Assert.Equal(("N", Dungeon), (req.NpcId, req.MapId));
        }

        private PlayerEntity Join(long id = 1)
        {
            var record = new PlayerRecord { PlayerId = id, Name = $"Lam{id}", Gender = "M", Level = 5, MapId = A, X = 1, Y = 2 };
            _world.Join(new ClientSession(new TcpClient(), null), record, 1, A, 1, 2);
            Assert.True(_world.TryGetPlayer(id, out PlayerEntity p));
            return p;
        }

        private void AddNpc(string function, string reference = "")
            => _data.Items.AddNpc(new NpcDef { Id = "N", MapId = A, X = 1, Y = 2, ChucNang = function, ShopId = reference });

        private void AddZone(string zone, int x, int tier)
        {
            _data.AddAiProfile(new AiProfileDef { Id = "AI", AttackRange = 0.6f, SpeedBp = 10000, ReturnSpeedBp = 10000 });
            _data.AddMob(new MobDef("M", A, 1, "KIM", "AI", 100, 10, 1, 5, 10000, "Thỏ"));
            _data.AddSpawn(new SpawnDef(A, zone, x, 2, 0, "M", 1, 5, tier));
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
