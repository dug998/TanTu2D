using System.Collections.Generic;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using Xunit;

namespace Game.Tests
{
    public class PacketCodecTests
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

        [Fact]
        public void Header_RoundTrips_WithInt64Time()
        {
            RoundTrip(Op.Ping, 123456, 1_765_000_000_123L, new PingMsg { ClientTime = 7 }, out PacketHeader header);
            Assert.Equal(Op.Ping, header.Op);
            Assert.Equal(123456, header.Seq);
            Assert.Equal(1_765_000_000_123L, header.T);
        }

        [Fact]
        public void EnterOk_RoundTrips_AllFields()
        {
            var sent = new EnterOk
            {
                Player = new PlayerInfo { Id = 9_000_000_000L, Name = "Vương Lâm", Gender = Gender.F, HairColor = 5, Sect = null, Level = 10, TuVi = 5_000_000_000L, SpeedTilesPerSec = 4.4f },
                Map = new MapEnter { MapId = "MAP_001", Channel = 2, X = 20.5f, Y = 8.25f }
            };
            ByteBuffer body = RoundTrip(Op.EnterOk, 1, 0, sent, out _);
            EnterOk got = PacketCodec.ReadBody<EnterOk>(body);
            Assert.Equal(9_000_000_000L, got.Player.Id);
            Assert.Equal("Vương Lâm", got.Player.Name);
            Assert.Equal(Gender.F, got.Player.Gender);
            Assert.Equal(5, got.Player.HairColor);
            Assert.Null(got.Player.Sect);
            Assert.Equal(5_000_000_000L, got.Player.TuVi);
            Assert.Equal(4.4f, got.Player.SpeedTilesPerSec);
            Assert.Equal("MAP_001", got.Map.MapId);
            Assert.Equal(2, got.Map.Channel);
            Assert.Equal(8.25f, got.Map.Y);
            Assert.Equal(0, body.Remaining);
        }

        [Fact]
        public void CharListOk_RoundTrips_MultipleChars()
        {
            var sent = new CharListOk();
            sent.Chars.Add(new CharBrief { Id = 1, Name = "A1", Sect = "SECT_KIM", Level = 3, LastLogin = 99 });
            sent.Chars.Add(new CharBrief { Id = 2, Name = "Đạo", Level = 1 });
            CharListOk got = PacketCodec.ReadBody<CharListOk>(RoundTrip(Op.Ok(Op.CharList), 2, 0, sent, out _));
            Assert.Equal(2, got.Chars.Count);
            Assert.Equal("SECT_KIM", got.Chars[0].Sect);
            Assert.Equal(99, got.Chars[0].LastLogin);
            Assert.Equal("Đạo", got.Chars[1].Name);
        }

        [Fact]
        public void ErrorMsg_RoundTrips_Args()
        {
            var sent = new ErrorMsg { RequestSeq = 5, Code = ErrorCode.TenTrung, Args = new Dictionary<string, string> { { "ten", "Lâm" } } };
            ErrorMsg got = PacketCodec.ReadBody<ErrorMsg>(RoundTrip(Op.Error, 5, 0, sent, out _));
            Assert.Equal(5, got.RequestSeq);
            Assert.Equal(ErrorCode.TenTrung, got.Code);
            Assert.Equal("Lâm", got.Args["ten"]);
        }

        [Fact]
        public void ErrorMsg_CanBeReadTwice_FromBodyStart()
        {
            // Hai nơi nghe cùng gói ERROR (GameSession + WorldView): mỗi nơi đọc lại từ đầu phần thân, không phải từ byte 0.
            var sent = new ErrorMsg { RequestSeq = 9, Code = ErrorCode.TuiDay };
            ByteBuffer body = RoundTrip(Op.Error, 9, 0, sent, out _);
            int bodyStart = body.Position;
            Assert.True(bodyStart > 0);

            ErrorMsg first = PacketCodec.ReadBody<ErrorMsg>(body);
            body.SeekRead(bodyStart);
            ErrorMsg second = PacketCodec.ReadBody<ErrorMsg>(body);

            Assert.Equal(first.Code, second.Code);
            Assert.Equal(9, second.RequestSeq);
        }

        [Fact]
        public void EntityViewAndMove_RoundTrip()
        {
            var view = new EntityView { Id = 3, Kind = EntityKind.Player, TemplateId = "CHR_ALL_M_T0", Name = "B", X = 1.5f, Y = 2.5f, Dir = 4, Hp = 263, HpMax = 300, Level = 1, Flags = -1 };
            EntityView gotView = PacketCodec.ReadBody<EntitySpawn>(RoundTrip(Op.EntitySpawn, 0, 0, new EntitySpawn { Entity = view }, out _)).Entity;
            Assert.Equal(EntityKind.Player, gotView.Kind);
            Assert.Equal(300, gotView.HpMax);
            Assert.Equal(-1, gotView.Flags);

            var move = new EntityMove { EntityId = 3, X = 10f, Y = 11f, Dir = MoveDir.Stop, Speed = 4f, T = 55 };
            EntityMove gotMove = PacketCodec.ReadBody<EntityMove>(RoundTrip(Op.EntityMove, 0, 0, move, out _));
            Assert.Equal(MoveDir.Stop, gotMove.Dir);
            Assert.Equal(55, gotMove.T);
        }
    }
}
