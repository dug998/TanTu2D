using System;
using System.Collections.Generic;
using Game.Shared.Cultivation;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using Xunit;

namespace Game.Tests
{
    /// <summary>Kiểm tra mã hoá và giải mã (round-trip) cho các gói tin mạng.</summary>
    public sealed class MessageRoundTripTests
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
            ByteBuffer body = RoundTrip(op, 7, 1_765_000_000_500L, sent, out PacketHeader header);
            Assert.Equal(op, header.Op);
            Assert.Equal(7, header.Seq);
            Assert.Equal(1_765_000_000_500L, header.T);
            T got = PacketCodec.ReadBody<T>(body);
            Assert.Equal(0, body.Remaining);
            return got;
        }

        [Fact]
        public void RoundTrip_CultivationMessages_PreserveAllFields()
        {
            var update = new CultivationUpdate
            {
                Level = 3, TuVi = 5870, TichTru = 6_000_000_000L, Tuoi = 18, Block = CultivationBlock.PhaChuong,
                TuViCan = 5870, RealmId = "REALM_01", TichLuyBp = 800, Tran = 12
            };
            CultivationUpdate u = DecodeRoundTrip(Op.CultivationUpdate, update);
            Assert.Equal((3, 5870L, 6_000_000_000L, 18, CultivationBlock.PhaChuong), (u.Level, u.TuVi, u.TichTru, u.Tuoi, u.Block));
            Assert.Equal((5870L, "REALM_01", 800, 12L), (u.TuViCan, u.RealmId, u.TichLuyBp, u.Tran));

            var preview = new PhaChuongPreviewOk
            {
                TiLeGocBp = 9500,
                CacDong = new[] { new PhaChuongLine { Ten = PhaChuongLine.TichLuy, Bp = 800 } },
                TiLeCuoiBp = 10000
            };
            PhaChuongPreviewOk p = DecodeRoundTrip(Op.Ok(Op.PhaChuongPreview), preview);
            Assert.Equal(9500, p.TiLeGocBp);
            Assert.Equal(PhaChuongLine.TichLuy, Assert.Single(p.CacDong).Ten);
            Assert.Equal(800, p.CacDong[0].Bp);
            Assert.Equal(10000, p.TiLeCuoiBp);

            Assert.True(DecodeRoundTrip(Op.PhaChuongDo, new PhaChuongDoReq { UseNgungKhi = true }).UseNgungKhi);
            PhaChuongDoOk d = DecodeRoundTrip(Op.Ok(Op.PhaChuongDo), new PhaChuongDoOk { ThanhCong = true, Level = 4, TichLuyBp = 0 });
            Assert.Equal((true, (byte)4, 0), (d.ThanhCong, d.Level, d.TichLuyBp));
        }

        [Fact]
        public void RoundTrip_KiepMessages_PreserveAllFields()
        {
            var req = new KiepSupportReq { SupportItems = new[] { "ITEM_DAN_TRUC_CO", "ITEM_PHU_LOI" } };
            KiepSupportReq gotReq = DecodeRoundTrip(Op.KiepPreview, req);
            Assert.Equal(req.SupportItems, gotReq.SupportItems);

            KiepSupportReq emptyReq = DecodeRoundTrip(Op.KiepStart, new KiepSupportReq { SupportItems = null });
            Assert.Empty(emptyReq.SupportItems);

            var preview = new KiepPreviewOk
            {
                DuDan = true,
                KhaNangBp = 7850,
                HoTro = new[] { "PHU_LOI", "TRAN_PHAP" },
                DanId = "ITEM_DAN_TRUC_CO",
                SoDot = 3,
                KhangLoiBp = 1500
            };
            KiepPreviewOk gotPreview = DecodeRoundTrip(Op.Ok(Op.KiepPreview), preview);
            Assert.Equal(preview.DuDan, gotPreview.DuDan);
            Assert.Equal(preview.KhaNangBp, gotPreview.KhaNangBp);
            Assert.Equal(preview.HoTro, gotPreview.HoTro);
            Assert.Equal(preview.DanId, gotPreview.DanId);
            Assert.Equal(preview.SoDot, gotPreview.SoDot);
            Assert.Equal(preview.KhangLoiBp, gotPreview.KhangLoiBp);

            var wave = new KiepWave
            {
                Wave = 2,
                Hp = 4_500_000_000L,
                HpMax = 6_000_000_000L,
                DmgMin = 800_000_000L,
                DmgMax = 1_250_000_000L,
                Danger = KiepDanger.RatNguyHiem,
                Cards = new[]
                {
                    new KiepCardOffer { CardId = "CARD_HO_THAN", Recommended = true },
                    new KiepCardOffer { CardId = "CARD_DAN_LOI", Recommended = false }
                },
                DeadlineMs = 8000,
                Effects = new[] { "EFF_KHIEN_LOI", "EFF_HOI_PHUC" },
                TotalWaves = 9,
                Bolts = 3
            };
            KiepWave gotWave = DecodeRoundTrip(Op.KiepWave, wave);
            Assert.Equal(wave.Wave, gotWave.Wave);
            Assert.Equal(wave.Hp, gotWave.Hp);
            Assert.Equal(wave.HpMax, gotWave.HpMax);
            Assert.Equal(wave.DmgMin, gotWave.DmgMin);
            Assert.Equal(wave.DmgMax, gotWave.DmgMax);
            Assert.Equal(wave.Danger, gotWave.Danger);
            Assert.Equal(2, gotWave.Cards.Length);
            Assert.Equal("CARD_HO_THAN", gotWave.Cards[0].CardId);
            Assert.True(gotWave.Cards[0].Recommended);
            Assert.Equal("CARD_DAN_LOI", gotWave.Cards[1].CardId);
            Assert.False(gotWave.Cards[1].Recommended);
            Assert.Equal(wave.DeadlineMs, gotWave.DeadlineMs);
            Assert.Equal(wave.Effects, gotWave.Effects);
            Assert.Equal(wave.TotalWaves, gotWave.TotalWaves);
            Assert.Equal(wave.Bolts, gotWave.Bolts);

            var pick = new KiepPick { Wave = 2, CardIndex = 1 };
            KiepPick gotPick = DecodeRoundTrip(Op.KiepPick, pick);
            Assert.Equal(pick.Wave, gotPick.Wave);
            Assert.Equal(pick.CardIndex, gotPick.CardIndex);

            var result = new KiepResult
            {
                Wave = 2,
                Hits = new[] { 900_000_000L, 1_100_000_000L, 0L },
                HpAfter = 2_500_000_000L,
                Log = "Đỡ trọn tia sét thứ ba nhờ Hộ Thân Phù",
                Finished = false,
                Success = false,
                Blocked = 1
            };
            KiepResult gotResult = DecodeRoundTrip(Op.KiepResult, result);
            Assert.Equal(result.Wave, gotResult.Wave);
            Assert.Equal(result.Hits, gotResult.Hits);
            Assert.Equal(result.HpAfter, gotResult.HpAfter);
            Assert.Equal(result.Log, gotResult.Log);
            Assert.Equal(result.Finished, gotResult.Finished);
            Assert.Equal(result.Success, gotResult.Success);
            Assert.Equal(result.Blocked, gotResult.Blocked);

            var emptyHitsResult = new KiepResult
            {
                Wave = 9,
                Hits = Array.Empty<long>(),
                HpAfter = 2_500_000_000L,
                Log = "Độ kiếp thành công",
                Finished = true,
                Success = true,
                Blocked = 3
            };
            KiepResult gotEmpty = DecodeRoundTrip(Op.KiepResult, emptyHitsResult);
            Assert.Equal(emptyHitsResult.Wave, gotEmpty.Wave);
            Assert.Empty(gotEmpty.Hits);
            Assert.Equal(emptyHitsResult.HpAfter, gotEmpty.HpAfter);
            Assert.Equal(emptyHitsResult.Log, gotEmpty.Log);
            Assert.Equal(emptyHitsResult.Finished, gotEmpty.Finished);
            Assert.Equal(emptyHitsResult.Success, gotEmpty.Success);
            Assert.Equal(emptyHitsResult.Blocked, gotEmpty.Blocked);
        }

        [Fact]
        public void RoundTrip_HelloReq_PreservesAllFields()
        {
            var sent = new HelloReq
            {
                ClientVersion = "1.2.3",
                DeviceId = "thiet-bi-tan-tu-01",
                Lang = "vi-VN"
            };

            HelloReq got = DecodeRoundTrip(Op.Hello, sent);

            Assert.Equal(sent.ClientVersion, got.ClientVersion);
            Assert.Equal(sent.DeviceId, got.DeviceId);
            Assert.Equal(sent.Lang, got.Lang);
        }

        [Fact]
        public void RoundTrip_HelloOk_PreservesAllFields()
        {
            var sent = new HelloOk
            {
                ServerTime = 1_765_432_109_876L,
                ConfigHash = "bam-cau-hinh-phiên-bản-01"
            };

            HelloOk got = DecodeRoundTrip(Op.Ok(Op.Hello), sent);

            Assert.Equal(sent.ServerTime, got.ServerTime);
            Assert.Equal(sent.ConfigHash, got.ConfigHash);
        }

        [Fact]
        public void RoundTrip_LoginReq_PreservesAllFields()
        {
            var sent = new LoginReq
            {
                AccountToken = "đạo_hữu:mật_khẩu_123"
            };

            LoginReq got = DecodeRoundTrip(Op.Login, sent);

            Assert.Equal(sent.AccountToken, got.AccountToken);
        }

        [Fact]
        public void RoundTrip_CharCreateReq_PreservesAllFields()
        {
            var sent = new CharCreateReq
            {
                Name = "Hàn Lập",
                Gender = Gender.F,
                HairColor = 3
            };

            CharCreateReq got = DecodeRoundTrip(Op.CharCreate, sent);

            Assert.Equal(sent.Name, got.Name);
            Assert.Equal(sent.Gender, got.Gender);
            Assert.Equal(sent.HairColor, got.HairColor);
        }

        [Fact]
        public void RoundTrip_CharEnterReq_PreservesAllFields()
        {
            var sent = new CharEnterReq
            {
                CharId = 9_876_543_210L
            };

            CharEnterReq got = DecodeRoundTrip(Op.CharEnter, sent);

            Assert.Equal(sent.CharId, got.CharId);
        }

        [Fact]
        public void RoundTrip_MapEnter_PreservesAllFields()
        {
            var sent = new MapEnter
            {
                MapId = "MAP_THIEN_NAM_02",
                Channel = 4,
                X = 123.75f,
                Y = 45.25f
            };

            MapEnter got = DecodeRoundTrip(Op.MapChange, sent);

            Assert.Equal(sent.MapId, got.MapId);
            Assert.Equal(sent.Channel, got.Channel);
            Assert.Equal(sent.X, got.X);
            Assert.Equal(sent.Y, got.Y);
        }

        [Fact]
        public void RoundTrip_PingMsg_PreservesAllFields()
        {
            var sent = new PingMsg
            {
                ClientTime = 1_765_000_987_654L
            };

            PingMsg got = DecodeRoundTrip(Op.Ping, sent);

            Assert.Equal(sent.ClientTime, got.ClientTime);
        }

        [Fact]
        public void RoundTrip_MoveInputReq_PreservesAllFields()
        {
            var sent = new MoveInputReq
            {
                Dir = 5
            };

            MoveInputReq got = DecodeRoundTrip(Op.MoveInput, sent);

            Assert.Equal(sent.Dir, got.Dir);
        }

        [Fact]
        public void RoundTrip_EntitySpawn_PreservesAllFields()
        {
            var sent = new EntitySpawn
            {
                Entity = new EntityView
                {
                    Id = 8_000_000_123L,
                    Kind = EntityKind.Mob,
                    TemplateId = "MOB_YEU_THU_07",
                    Name = "Huyết Lang Vương",
                    X = 32.5f,
                    Y = 64.125f,
                    Dir = 6,
                    Hp = 12_500_000_000L,
                    HpMax = 15_000_000_000L,
                    Level = 42,
                    Elem = 3,
                    Flags = 0x05A3
                }
            };

            EntitySpawn got = DecodeRoundTrip(Op.EntitySpawn, sent);

            Assert.NotNull(got.Entity);
            Assert.Equal(sent.Entity.Id, got.Entity.Id);
            Assert.Equal(sent.Entity.Kind, got.Entity.Kind);
            Assert.Equal(sent.Entity.TemplateId, got.Entity.TemplateId);
            Assert.Equal(sent.Entity.Name, got.Entity.Name);
            Assert.Equal(sent.Entity.X, got.Entity.X);
            Assert.Equal(sent.Entity.Y, got.Entity.Y);
            Assert.Equal(sent.Entity.Dir, got.Entity.Dir);
            Assert.Equal(sent.Entity.Hp, got.Entity.Hp);
            Assert.Equal(sent.Entity.HpMax, got.Entity.HpMax);
            Assert.Equal(sent.Entity.Level, got.Entity.Level);
            Assert.Equal(sent.Entity.Elem, got.Entity.Elem);
            Assert.Equal(sent.Entity.Flags, got.Entity.Flags);
        }

        [Fact]
        public void RoundTrip_EntityDespawn_PreservesAllFields()
        {
            var sent = new EntityDespawn
            {
                EntityId = 7_654_321_098L,
                Reason = DespawnReason.Dead
            };

            EntityDespawn got = DecodeRoundTrip(Op.EntityDespawn, sent);

            Assert.Equal(sent.EntityId, got.EntityId);
            Assert.Equal(sent.Reason, got.Reason);
        }

        [Fact]
        public void RoundTrip_NoticeMsg_PreservesAllFields()
        {
            var sent = new NoticeMsg
            {
                Kind = NoticeKind.HeThong,
                TextId = "TXT_DOT_PHA_THANH_CONG",
                Args = new Dictionary<string, string>
                {
                    { "ten", "Lý Mộ Uyển" },
                    { "canh_gioi", "Trúc Cơ" }
                }
            };

            NoticeMsg got = DecodeRoundTrip(Op.Notice, sent);

            Assert.Equal(sent.Kind, got.Kind);
            Assert.Equal(sent.TextId, got.TextId);
            Assert.Equal(sent.Args.Count, got.Args.Count);
            Assert.Equal("Lý Mộ Uyển", got.Args["ten"]);
            Assert.Equal("Trúc Cơ", got.Args["canh_gioi"]);
        }

        [Fact]
        public void RoundTrip_GmCommandReq_PreservesAllFields()
        {
            var sent = new GmCommandReq
            {
                Line = "/thongbao Chào mừng đạo hữu đến Tán Tu"
            };

            GmCommandReq got = DecodeRoundTrip(Op.GmCommand, sent);

            Assert.Equal(sent.Line, got.Line);
        }

        [Fact]
        public void RoundTrip_GmCommandOk_PreservesAllFields()
        {
            var sent = new GmCommandOk
            {
                Output = "Đã dịch chuyển tới bản đồ Thanh Vân Môn (20, 10)"
            };

            GmCommandOk got = DecodeRoundTrip(Op.Ok(Op.GmCommand), sent);

            Assert.Equal(sent.Output, got.Output);
        }

        [Fact]
        public void CreateLoginReq_FromCredentials_FormatsAccountToken()
        {
            LoginReq req = LoginReq.FromCredentials("user", "password");

            Assert.Equal("user:password", req.AccountToken);
        }
    }
}
