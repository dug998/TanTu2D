using System;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using Xunit;

namespace Game.Tests
{
    /// <summary>Kiểm tra mã hoá và giải mã (round-trip) cho các gói tin chiến đấu.</summary>
    public sealed class CombatMessageTests
    {
        private static ByteBuffer RoundTrip(string op, int seq, long t, IMessage body, out PacketHeader header)
        {
            byte[] frame = PacketCodec.Encode(op, seq, t, body);
            var reader = new FrameReader();
            reader.Append(frame, 0, frame.Length);
            Assert.True(reader.TryRead(out ByteBuffer payload));
            header = PacketHeader.Read(payload);
            return payload;
        }

        private static T DecodeRoundTrip<T>(string op, T sent) where T : IMessage, new()
        {
            ByteBuffer body = RoundTrip(op, 11, 1_765_000_123_456L, sent, out PacketHeader header);
            Assert.Equal(op, header.Op);
            Assert.Equal(11, header.Seq);
            Assert.Equal(1_765_000_123_456L, header.T);
            T got = PacketCodec.ReadBody<T>(body);
            Assert.Equal(0, body.Remaining);
            return got;
        }

        [Fact]
        public void RoundTrip_AttackReq_PreservesAllFields()
        {
            var sent = new AttackReq
            {
                TargetId = 8_000_000_123L
            };

            AttackReq got = DecodeRoundTrip(Op.Attack, sent);

            Assert.Equal(sent.TargetId, got.TargetId);
        }

        [Fact]
        public void RoundTrip_DamageMsg_PreservesAllFields()
        {
            var sent = new DamageMsg
            {
                SrcId = 1_000_000_001L,
                DstId = 8_000_000_123L,
                Value = 125_400L,
                Kind = DamageKind.Bao,
                Elem = 3,
                HpAfter = 980_000L,
                HitIndex = 2
            };

            DamageMsg got = DecodeRoundTrip(Op.Damage, sent);

            Assert.Equal(sent.SrcId, got.SrcId);
            Assert.Equal(sent.DstId, got.DstId);
            Assert.Equal(sent.Value, got.Value);
            Assert.Equal(sent.Kind, got.Kind);
            Assert.Equal(sent.Elem, got.Elem);
            Assert.Equal(sent.HpAfter, got.HpAfter);
            Assert.Equal(sent.HitIndex, got.HitIndex);
        }

        [Fact]
        public void RoundTrip_DamageMsg_PreservesNegativeSByteFields()
        {
            var sent = new DamageMsg
            {
                SrcId = 8_000_000_123L,
                DstId = 1_000_000_001L,
                Value = 0L,
                Kind = DamageKind.Ne,
                Elem = -1,
                HpAfter = 196L,
                HitIndex = -2
            };

            DamageMsg got = DecodeRoundTrip(Op.Damage, sent);

            Assert.Equal(sent.SrcId, got.SrcId);
            Assert.Equal(sent.DstId, got.DstId);
            Assert.Equal(sent.Value, got.Value);
            Assert.Equal(sent.Kind, got.Kind);
            Assert.Equal(sent.Elem, got.Elem);
            Assert.Equal(sent.HpAfter, got.HpAfter);
            Assert.Equal(sent.HitIndex, got.HitIndex);
        }

        [Fact]
        public void RoundTrip_DeathMsg_EmptyReviveOptions_PreservesAllFields()
        {
            var sent = new DeathMsg
            {
                EntityId = 8_000_000_123L,
                KillerId = 1_000_000_001L,
                ReviveOptions = Array.Empty<ReviveMode>()
            };

            DeathMsg got = DecodeRoundTrip(Op.Death, sent);

            Assert.Equal(sent.EntityId, got.EntityId);
            Assert.Equal(sent.KillerId, got.KillerId);
            Assert.NotNull(got.ReviveOptions);
            Assert.Empty(got.ReviveOptions);
        }

        [Fact]
        public void RoundTrip_DeathMsg_TwoReviveOptions_PreservesAllFields()
        {
            var sent = new DeathMsg
            {
                EntityId = 1_000_000_001L,
                KillerId = 8_000_000_123L,
                ReviveOptions = new[] { ReviveMode.DiemHoiSinh, ReviveMode.TaiCho }
            };

            DeathMsg got = DecodeRoundTrip(Op.Death, sent);

            Assert.Equal(sent.EntityId, got.EntityId);
            Assert.Equal(sent.KillerId, got.KillerId);
            Assert.Equal(sent.ReviveOptions, got.ReviveOptions);
        }

        [Theory]
        [InlineData(ReviveMode.DiemHoiSinh)]
        [InlineData(ReviveMode.TaiCho)]
        public void RoundTrip_ReviveReq_PreservesAllFields(ReviveMode mode)
        {
            var sent = new ReviveReq
            {
                Mode = mode
            };

            ReviveReq got = DecodeRoundTrip(Op.Revive, sent);

            Assert.Equal(sent.Mode, got.Mode);
        }
    }
}
