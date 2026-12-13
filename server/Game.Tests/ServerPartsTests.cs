using Game.Server.Auth;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Net;
using Game.Server.Rng;
using Game.Server.World;
using Game.Shared.Net;
using Game.Shared.Random;
using Xunit;

namespace Game.Tests
{
    public class ServerPartsTests
    {
        [Fact]
        public void SeqGuard_IgnoresDuplicateWithinWindow_AcceptsAfter()
        {
            var guard = new SeqGuard();
            Assert.True(guard.TryAccept(1, 0));
            Assert.False(guard.TryAccept(1, 1000));
            Assert.True(guard.TryAccept(2, 1000));
            Assert.True(guard.TryAccept(1, ProtocolInfo.DuplicateSeqWindowMs + 1));
        }

        [Fact]
        public void RateLimiter_BlocksOverLimit_ResetsNextSecond()
        {
            var limiter = new RateLimiter();
            for (int i = 0; i < 4; i++)
            {
                Assert.True(limiter.Allow(Op.Ping, 0));
            }

            Assert.False(limiter.Allow(Op.Ping, 500));
            Assert.True(limiter.Allow(Op.Ping, 1000));
        }

        [Fact]
        public void Rng_SameSeedSameSequence_DifferentSystemsIndependent()
        {
            var a = new RngService(1234);
            var b = new RngService(1234);
            for (int i = 0; i < 50; i++)
            {
                Assert.Equal(a.Range("drop", 0, 10000), b.Range("drop", 0, 10000));
            }

            Assert.NotEqual(a.SeedFor("drop"), a.SeedFor("cuong_hoa"));
        }

        [Fact]
        public void Rng_RollRespectsBounds()
        {
            var rng = new RngService(99);
            for (int i = 0; i < 200; i++)
            {
                Assert.False(rng.Roll("test", 0, "luôn trượt"));
                Assert.True(rng.Roll("test", 10000, "luôn trúng"));
            }
        }

        [Fact]
        public void PasswordHasher_VerifiesOnlyCorrectPassword()
        {
            string stored = PasswordHasher.Hash("mật-khẩu");
            Assert.StartsWith("pbkdf2$", stored);
            Assert.True(PasswordHasher.Verify("mật-khẩu", stored));
            Assert.False(PasswordHasher.Verify("mat-khau", stored));
            Assert.False(PasswordHasher.Verify("x", "rác"));
            Assert.NotEqual(stored, PasswordHasher.Hash("mật-khẩu"));
        }

        [Fact]
        public void MapInstance_MovesAtSpeed_ClampsToBounds()
        {
            var map = new MapInstance(new MapDef("MAP_T", "thử", 40, 30), 1, new StaticData(), new XorShiftRandom(1));
            var session = new ClientSession(new System.Net.Sockets.TcpClient(), null);
            var player = new PlayerEntity(session, new PlayerRecord { PlayerId = 1, X = 20, Y = 8 }) { Speed = 4f, HpMax = 100, Hp = 100 };
            map.Add(player);
            Assert.True(MapInstance.SetInput(player, 0));
            for (int i = 0; i < 20; i++)
            {
                map.Tick(0.05f, 0);
            }

            Assert.Equal(24f, player.X, 3);
            Assert.True(player.MoveDirty);
            Assert.True(player.SaveDirty);

            MapInstance.SetInput(player, 4);
            for (int i = 0; i < 400; i++)
            {
                map.Tick(0.05f, 0);
            }

            Assert.Equal(0f, player.X);
            Assert.False(MapInstance.SetInput(player, 9));
        }
    }
}
