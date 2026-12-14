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
        public void RoundTrip_SkillMessages_PreserveAllFields()
        {
            var castReq = new CastReq
            {
                SkillId = "SKL_KIEM_01",
                TargetId = 8_000_000_042L,
                X = 15.5f,
                Y = 27.25f,
                Seq = 42
            };
            CastReq gotCastReq = DecodeRoundTrip(Op.Cast, castReq);
            Assert.Equal(castReq.SkillId, gotCastReq.SkillId);
            Assert.Equal(castReq.TargetId, gotCastReq.TargetId);
            Assert.Equal(castReq.X, gotCastReq.X);
            Assert.Equal(castReq.Y, gotCastReq.Y);
            Assert.Equal(castReq.Seq, gotCastReq.Seq);

            var castOk = new CastOk
            {
                Seq = 42,
                SkillId = "SKL_KIEM_01",
                CdMs = 3500,
                Mp = 1_250_000_000L,
                MpMax = 2_000_000_000L
            };
            CastOk gotCastOk = DecodeRoundTrip(Op.Ok(Op.Cast), castOk);
            Assert.Equal(castOk.Seq, gotCastOk.Seq);
            Assert.Equal(castOk.SkillId, gotCastOk.SkillId);
            Assert.Equal(castOk.CdMs, gotCastOk.CdMs);
            Assert.Equal(castOk.Mp, gotCastOk.Mp);
            Assert.Equal(castOk.MpMax, gotCastOk.MpMax);

            var castStart = new CastStart
            {
                CasterId = 1_000_000_001L,
                SkillId = "SKL_KIEM_03",
                TargetId = 8_000_000_042L,
                FromX = 10.25f,
                FromY = 20.5f,
                ToX = 18.75f,
                ToY = 24.125f,
                DirX = 0.8f,
                DirY = 0.6f,
                CastMs = 600,
                HitDelayMs = 250
            };
            CastStart gotCastStart = DecodeRoundTrip(Op.CastStart, castStart);
            Assert.Equal(castStart.CasterId, gotCastStart.CasterId);
            Assert.Equal(castStart.SkillId, gotCastStart.SkillId);
            Assert.Equal(castStart.TargetId, gotCastStart.TargetId);
            Assert.Equal(castStart.FromX, gotCastStart.FromX);
            Assert.Equal(castStart.FromY, gotCastStart.FromY);
            Assert.Equal(castStart.ToX, gotCastStart.ToX);
            Assert.Equal(castStart.ToY, gotCastStart.ToY);
            Assert.Equal(castStart.DirX, gotCastStart.DirX);
            Assert.Equal(castStart.DirY, gotCastStart.DirY);
            Assert.Equal(castStart.CastMs, gotCastStart.CastMs);
            Assert.Equal(castStart.HitDelayMs, gotCastStart.HitDelayMs);

            var buffCases = new[]
            {
                new BuffUpdate
                {
                    EntityId = 8_000_000_042L,
                    BuffId = "BUF_CHOANG",
                    Stack = 1,
                    RemainMs = 2000,
                    Op = BuffOp.Add
                },
                new BuffUpdate
                {
                    EntityId = 8_000_000_042L,
                    BuffId = "BUF_TRUNG_DOC",
                    Stack = 3,
                    RemainMs = 5000,
                    Op = BuffOp.Refresh
                },
                new BuffUpdate
                {
                    EntityId = 8_000_000_042L,
                    BuffId = "BUF_CHOANG",
                    Stack = 0,
                    RemainMs = 0,
                    Op = BuffOp.Remove
                }
            };
            for (int i = 0; i < buffCases.Length; i++)
            {
                BuffUpdate sentBuff = buffCases[i];
                BuffUpdate gotBuff = DecodeRoundTrip(Op.BuffUpdate, sentBuff);
                Assert.Equal(sentBuff.EntityId, gotBuff.EntityId);
                Assert.Equal(sentBuff.BuffId, gotBuff.BuffId);
                Assert.Equal(sentBuff.Stack, gotBuff.Stack);
                Assert.Equal(sentBuff.RemainMs, gotBuff.RemainMs);
                Assert.Equal(sentBuff.Op, gotBuff.Op);
            }

            var mpUpdate = new MpUpdate
            {
                Mp = 3_400_000_000L,
                MpMax = 5_000_000_000L
            };
            MpUpdate gotMp = DecodeRoundTrip(Op.MpUpdate, mpUpdate);
            Assert.Equal(mpUpdate.Mp, gotMp.Mp);
            Assert.Equal(mpUpdate.MpMax, gotMp.MpMax);

            var sectReq = new SectChooseReq
            {
                SectId = "SECT_KIEM"
            };
            SectChooseReq gotSectReq = DecodeRoundTrip(Op.SectChoose, sectReq);
            Assert.Equal(sectReq.SectId, gotSectReq.SectId);

            var sectOk = new SectChooseOk
            {
                SectId = "SECT_KIEM",
                Skills = new[]
                {
                    new SkillSlot { SkillId = "SKL_KIEM_01", Level = 1, CdRemainMs = 0 },
                    new SkillSlot { SkillId = "SKL_KIEM_02", Level = 3, CdRemainMs = 1800 }
                },
                Mp = 500L,
                MpMax = 500L
            };
            SectChooseOk gotSectOk = DecodeRoundTrip(Op.Ok(Op.SectChoose), sectOk);
            Assert.Equal(sectOk.SectId, gotSectOk.SectId);
            Assert.Equal(2, gotSectOk.Skills.Length);
            Assert.Equal("SKL_KIEM_01", gotSectOk.Skills[0].SkillId);
            Assert.Equal((byte)1, gotSectOk.Skills[0].Level);
            Assert.Equal(0, gotSectOk.Skills[0].CdRemainMs);
            Assert.Equal("SKL_KIEM_02", gotSectOk.Skills[1].SkillId);
            Assert.Equal((byte)3, gotSectOk.Skills[1].Level);
            Assert.Equal(1800, gotSectOk.Skills[1].CdRemainMs);
            Assert.Equal(sectOk.Mp, gotSectOk.Mp);
            Assert.Equal(sectOk.MpMax, gotSectOk.MpMax);

            SectChooseOk gotEmptySectOk = DecodeRoundTrip(Op.Ok(Op.SectChoose), new SectChooseOk
            {
                SectId = "SECT_DAO",
                Skills = null,
                Mp = 100L,
                MpMax = 200L
            });
            Assert.Equal("SECT_DAO", gotEmptySectOk.SectId);
            Assert.Empty(gotEmptySectOk.Skills);
            Assert.Equal(100L, gotEmptySectOk.Mp);
            Assert.Equal(200L, gotEmptySectOk.MpMax);

            var player = new PlayerInfo
            {
                Id = 9_000_000_007L,
                Name = "Hàn Lập",
                Gender = Gender.M,
                HairColor = 2,
                Sect = "SECT_KIEM",
                Level = 15,
                TuVi = 123_456_789L,
                SpeedTilesPerSec = 5.25f,
                Mp = 850L,
                MpMax = 1200L,
                Skills = new[]
                {
                    new SkillSlot { SkillId = "SKL_KIEM_01", Level = 5, CdRemainMs = 0 },
                    new SkillSlot { SkillId = "SKL_KIEM_04", Level = 2, CdRemainMs = 4200 }
                }
            };
            PlayerInfo gotPlayer = DecodeRoundTrip(Op.EnterOk, player);
            Assert.Equal(player.Id, gotPlayer.Id);
            Assert.Equal(player.Name, gotPlayer.Name);
            Assert.Equal(player.Gender, gotPlayer.Gender);
            Assert.Equal(player.HairColor, gotPlayer.HairColor);
            Assert.Equal(player.Sect, gotPlayer.Sect);
            Assert.Equal(player.Level, gotPlayer.Level);
            Assert.Equal(player.TuVi, gotPlayer.TuVi);
            Assert.Equal(player.SpeedTilesPerSec, gotPlayer.SpeedTilesPerSec);
            Assert.Equal(player.Mp, gotPlayer.Mp);
            Assert.Equal(player.MpMax, gotPlayer.MpMax);
            Assert.Equal(2, gotPlayer.Skills.Length);
            Assert.Equal("SKL_KIEM_01", gotPlayer.Skills[0].SkillId);
            Assert.Equal((byte)5, gotPlayer.Skills[0].Level);
            Assert.Equal(0, gotPlayer.Skills[0].CdRemainMs);
            Assert.Equal("SKL_KIEM_04", gotPlayer.Skills[1].SkillId);
            Assert.Equal((byte)2, gotPlayer.Skills[1].Level);
            Assert.Equal(4200, gotPlayer.Skills[1].CdRemainMs);

            var playerNullSkills = new PlayerInfo
            {
                Id = 9_000_000_008L,
                Name = "Tán Tu",
                Gender = Gender.F,
                HairColor = 0,
                Sect = "",
                Level = 1,
                TuVi = 0L,
                SpeedTilesPerSec = 4.0f,
                Mp = 100L,
                MpMax = 100L,
                Skills = null
            };
            PlayerInfo gotNullSkills = DecodeRoundTrip(Op.EnterOk, playerNullSkills);
            Assert.Equal(playerNullSkills.Id, gotNullSkills.Id);
            Assert.Equal(playerNullSkills.Name, gotNullSkills.Name);
            Assert.Equal(playerNullSkills.Gender, gotNullSkills.Gender);
            Assert.Equal(playerNullSkills.HairColor, gotNullSkills.HairColor);
            Assert.Equal(playerNullSkills.Sect, gotNullSkills.Sect);
            Assert.Equal(playerNullSkills.Level, gotNullSkills.Level);
            Assert.Equal(playerNullSkills.TuVi, gotNullSkills.TuVi);
            Assert.Equal(playerNullSkills.SpeedTilesPerSec, gotNullSkills.SpeedTilesPerSec);
            Assert.Equal(playerNullSkills.Mp, gotNullSkills.Mp);
            Assert.Equal(playerNullSkills.MpMax, gotNullSkills.MpMax);
            Assert.NotNull(gotNullSkills.Skills);
            Assert.Empty(gotNullSkills.Skills);
        }

        [Fact]
        public void RoundTrip_ItemMessages_PreserveAllFields()
        {
            var weapon = new ItemView
            {
                Uid = 5_000_000_001L,
                ItemId = "EQ_T2_PHAM3",
                Qty = 1,
                Loc = 1,
                Slot = 0,
                Locked = true,
                EqSlot = "VK",
                Bac = 2,
                Pham = 3,
                Quality = 100,
                Enhance = 9,
                EnhanceAccumBp = 600,
                Subs = new[]
                {
                    new SubStatView { Id = "ATK_PCT", Value = 450, Elem = 1 },
                    new SubStatView { Id = "CRIT_BP", Value = 210, Elem = 0 }
                }
            };
            var pill = new ItemView
            {
                Uid = 5_000_000_002L,
                ItemId = "PIL_HP_1",
                Qty = 45,
                Loc = 0,
                Slot = 4,
                Locked = false,
                EqSlot = "",
                Bac = 0,
                Pham = 0,
                Quality = 0,
                Enhance = 0,
                EnhanceAccumBp = 0,
                Subs = null
            };
            var invFull = new InvFull
            {
                Capacity = 36,
                Lt = 250_000L,
                LtKhoa = 125_500L,
                Items = new[] { weapon, pill }
            };
            InvFull gotInvFull = DecodeRoundTrip(Op.InvFull, invFull);
            Assert.Equal(invFull.Capacity, gotInvFull.Capacity);
            Assert.Equal(invFull.Lt, gotInvFull.Lt);
            Assert.Equal(invFull.LtKhoa, gotInvFull.LtKhoa);
            Assert.Equal(2, gotInvFull.Items.Length);

            ItemView gotWeapon = gotInvFull.Items[0];
            Assert.Equal(weapon.Uid, gotWeapon.Uid);
            Assert.Equal(weapon.ItemId, gotWeapon.ItemId);
            Assert.Equal(weapon.Qty, gotWeapon.Qty);
            Assert.Equal(weapon.Loc, gotWeapon.Loc);
            Assert.Equal(weapon.Slot, gotWeapon.Slot);
            Assert.Equal(weapon.Locked, gotWeapon.Locked);
            Assert.Equal(weapon.EqSlot, gotWeapon.EqSlot);
            Assert.Equal(weapon.Bac, gotWeapon.Bac);
            Assert.Equal(weapon.Pham, gotWeapon.Pham);
            Assert.Equal(weapon.Quality, gotWeapon.Quality);
            Assert.Equal(weapon.Enhance, gotWeapon.Enhance);
            Assert.Equal(weapon.EnhanceAccumBp, gotWeapon.EnhanceAccumBp);
            Assert.Equal(2, gotWeapon.Subs.Length);
            Assert.Equal(weapon.Subs[0].Id, gotWeapon.Subs[0].Id);
            Assert.Equal(weapon.Subs[0].Value, gotWeapon.Subs[0].Value);
            Assert.Equal(weapon.Subs[0].Elem, gotWeapon.Subs[0].Elem);
            Assert.Equal(weapon.Subs[1].Id, gotWeapon.Subs[1].Id);
            Assert.Equal(weapon.Subs[1].Value, gotWeapon.Subs[1].Value);
            Assert.Equal(weapon.Subs[1].Elem, gotWeapon.Subs[1].Elem);

            ItemView gotPill = gotInvFull.Items[1];
            Assert.Equal(pill.Uid, gotPill.Uid);
            Assert.Equal(pill.ItemId, gotPill.ItemId);
            Assert.Equal(pill.Qty, gotPill.Qty);
            Assert.Equal(pill.Loc, gotPill.Loc);
            Assert.Equal(pill.Slot, gotPill.Slot);
            Assert.Equal(pill.Locked, gotPill.Locked);
            Assert.Equal(pill.EqSlot, gotPill.EqSlot);
            Assert.Equal(pill.Bac, gotPill.Bac);
            Assert.Equal(pill.Pham, gotPill.Pham);
            Assert.Equal(pill.Quality, gotPill.Quality);
            Assert.Equal(pill.Enhance, gotPill.Enhance);
            Assert.Equal(pill.EnhanceAccumBp, gotPill.EnhanceAccumBp);
            Assert.NotNull(gotPill.Subs);
            Assert.Empty(gotPill.Subs);

            var invDelta = new InvDelta
            {
                Changes = new[]
                {
                    new InvChange
                    {
                        Uid = weapon.Uid,
                        Removed = false,
                        Item = weapon
                    },
                    new InvChange
                    {
                        Uid = pill.Uid,
                        Removed = true,
                        Item = null
                    }
                }
            };
            InvDelta gotDelta = DecodeRoundTrip(Op.InvDelta, invDelta);
            Assert.Equal(2, gotDelta.Changes.Length);
            Assert.Equal(weapon.Uid, gotDelta.Changes[0].Uid);
            Assert.False(gotDelta.Changes[0].Removed);
            Assert.NotNull(gotDelta.Changes[0].Item);
            Assert.Equal(weapon.Uid, gotDelta.Changes[0].Item.Uid);
            Assert.Equal(weapon.ItemId, gotDelta.Changes[0].Item.ItemId);
            Assert.Equal(weapon.Qty, gotDelta.Changes[0].Item.Qty);
            Assert.Equal(weapon.Loc, gotDelta.Changes[0].Item.Loc);
            Assert.Equal(weapon.Slot, gotDelta.Changes[0].Item.Slot);
            Assert.Equal(weapon.Locked, gotDelta.Changes[0].Item.Locked);
            Assert.Equal(weapon.EqSlot, gotDelta.Changes[0].Item.EqSlot);
            Assert.Equal(weapon.Bac, gotDelta.Changes[0].Item.Bac);
            Assert.Equal(weapon.Pham, gotDelta.Changes[0].Item.Pham);
            Assert.Equal(weapon.Quality, gotDelta.Changes[0].Item.Quality);
            Assert.Equal(weapon.Enhance, gotDelta.Changes[0].Item.Enhance);
            Assert.Equal(weapon.EnhanceAccumBp, gotDelta.Changes[0].Item.EnhanceAccumBp);
            Assert.Equal(2, gotDelta.Changes[0].Item.Subs.Length);
            Assert.Equal(pill.Uid, gotDelta.Changes[1].Uid);
            Assert.True(gotDelta.Changes[1].Removed);
            Assert.NotNull(gotDelta.Changes[1].Item);
            Assert.Equal(0L, gotDelta.Changes[1].Item.Uid);
            Assert.Null(gotDelta.Changes[1].Item.ItemId);
            Assert.Equal(0, gotDelta.Changes[1].Item.Qty);
            Assert.Empty(gotDelta.Changes[1].Item.Subs);

            var useReq = new ItemUseReq
            {
                Uid = 5_000_000_002L,
                Qty = 3
            };
            ItemUseReq gotUseReq = DecodeRoundTrip(Op.ItemUse, useReq);
            Assert.Equal(useReq.Uid, gotUseReq.Uid);
            Assert.Equal(useReq.Qty, gotUseReq.Qty);

            var useOk = new ItemUseOk
            {
                Uid = 5_000_000_002L,
                ItemId = "PIL_HP_1",
                CdMs = 10_000,
                Text = "Hồi 300 HP"
            };
            ItemUseOk gotUseOk = DecodeRoundTrip(Op.Ok(Op.ItemUse), useOk);
            Assert.Equal(useOk.Uid, gotUseOk.Uid);
            Assert.Equal(useOk.ItemId, gotUseOk.ItemId);
            Assert.Equal(useOk.CdMs, gotUseOk.CdMs);
            Assert.Equal(useOk.Text, gotUseOk.Text);

            var equipReq = new ItemEquipReq
            {
                Uid = 5_000_000_001L
            };
            ItemEquipReq gotEquipReq = DecodeRoundTrip(Op.ItemEquip, equipReq);
            Assert.Equal(equipReq.Uid, gotEquipReq.Uid);

            var unequipReq = new ItemUnequipReq
            {
                Slot = "VK"
            };
            ItemUnequipReq gotUnequipReq = DecodeRoundTrip(Op.ItemUnequip, unequipReq);
            Assert.Equal(unequipReq.Slot, gotUnequipReq.Slot);

            var enhanceReq = new EnhanceReq
            {
                Uid = 5_000_000_001L,
                Charms = new[] { "ITM_BUA_MAYMAN", "ITM_BUA_BAOHO" }
            };
            EnhanceReq gotEnhanceReq = DecodeRoundTrip(Op.Enhance, enhanceReq);
            Assert.Equal(enhanceReq.Uid, gotEnhanceReq.Uid);
            Assert.Equal(2, gotEnhanceReq.Charms.Length);
            Assert.Equal(enhanceReq.Charms[0], gotEnhanceReq.Charms[0]);
            Assert.Equal(enhanceReq.Charms[1], gotEnhanceReq.Charms[1]);

            var enhanceNullCharms = new EnhanceReq
            {
                Uid = 5_000_000_001L,
                Charms = null
            };
            EnhanceReq gotEnhanceNull = DecodeRoundTrip(Op.Enhance, enhanceNullCharms);
            Assert.Equal(enhanceNullCharms.Uid, gotEnhanceNull.Uid);
            Assert.NotNull(gotEnhanceNull.Charms);
            Assert.Empty(gotEnhanceNull.Charms);

            var enhanceOk = new EnhanceOk
            {
                Uid = 5_000_000_001L,
                Success = true,
                Level = 10,
                AccumBp = 0,
                RateBp = 4300,
                FeePaid = 9_000L
            };
            EnhanceOk gotEnhanceOk = DecodeRoundTrip(Op.Ok(Op.Enhance), enhanceOk);
            Assert.Equal(enhanceOk.Uid, gotEnhanceOk.Uid);
            Assert.Equal(enhanceOk.Success, gotEnhanceOk.Success);
            Assert.Equal(enhanceOk.Level, gotEnhanceOk.Level);
            Assert.Equal(enhanceOk.AccumBp, gotEnhanceOk.AccumBp);
            Assert.Equal(enhanceOk.RateBp, gotEnhanceOk.RateBp);
            Assert.Equal(enhanceOk.FeePaid, gotEnhanceOk.FeePaid);

            var lootSpawn = new LootSpawn
            {
                SourceId = 8_000_000_099L,
                FromX = 14.5f,
                FromY = 22.25f,
                Items = new[]
                {
                    new GroundItem
                    {
                        GroundId = 6_000_000_001L,
                        ItemId = "STN_CH_02",
                        Qty = 2,
                        Pham = 1,
                        Quality = 0,
                        X = 15.0f,
                        Y = 22.75f,
                        OwnerId = 9_000_000_007L,
                        OwnerRemainMs = 15_000
                    },
                    new GroundItem
                    {
                        GroundId = 6_000_000_002L,
                        ItemId = "EQ_T2_PHAM4",
                        Qty = 1,
                        Pham = 4,
                        Quality = 100,
                        X = 14.25f,
                        Y = 21.5f,
                        OwnerId = 0L,
                        OwnerRemainMs = 0
                    }
                }
            };
            LootSpawn gotLootSpawn = DecodeRoundTrip(Op.LootSpawn, lootSpawn);
            Assert.Equal(lootSpawn.SourceId, gotLootSpawn.SourceId);
            Assert.Equal(lootSpawn.FromX, gotLootSpawn.FromX);
            Assert.Equal(lootSpawn.FromY, gotLootSpawn.FromY);
            Assert.Equal(2, gotLootSpawn.Items.Length);
            Assert.Equal(lootSpawn.Items[0].GroundId, gotLootSpawn.Items[0].GroundId);
            Assert.Equal(lootSpawn.Items[0].ItemId, gotLootSpawn.Items[0].ItemId);
            Assert.Equal(lootSpawn.Items[0].Qty, gotLootSpawn.Items[0].Qty);
            Assert.Equal(lootSpawn.Items[0].Pham, gotLootSpawn.Items[0].Pham);
            Assert.Equal(lootSpawn.Items[0].Quality, gotLootSpawn.Items[0].Quality);
            Assert.Equal(lootSpawn.Items[0].X, gotLootSpawn.Items[0].X);
            Assert.Equal(lootSpawn.Items[0].Y, gotLootSpawn.Items[0].Y);
            Assert.Equal(lootSpawn.Items[0].OwnerId, gotLootSpawn.Items[0].OwnerId);
            Assert.Equal(lootSpawn.Items[0].OwnerRemainMs, gotLootSpawn.Items[0].OwnerRemainMs);
            Assert.Equal(lootSpawn.Items[1].GroundId, gotLootSpawn.Items[1].GroundId);
            Assert.Equal(lootSpawn.Items[1].ItemId, gotLootSpawn.Items[1].ItemId);
            Assert.Equal(lootSpawn.Items[1].Qty, gotLootSpawn.Items[1].Qty);
            Assert.Equal(lootSpawn.Items[1].Pham, gotLootSpawn.Items[1].Pham);
            Assert.Equal(lootSpawn.Items[1].Quality, gotLootSpawn.Items[1].Quality);
            Assert.Equal(lootSpawn.Items[1].X, gotLootSpawn.Items[1].X);
            Assert.Equal(lootSpawn.Items[1].Y, gotLootSpawn.Items[1].Y);
            Assert.Equal(lootSpawn.Items[1].OwnerId, gotLootSpawn.Items[1].OwnerId);
            Assert.Equal(lootSpawn.Items[1].OwnerRemainMs, gotLootSpawn.Items[1].OwnerRemainMs);

            var lootDespawn = new LootDespawn
            {
                GroundIds = new[] { 6_000_000_001L, 6_000_000_002L },
                PickerId = 9_000_000_007L
            };
            LootDespawn gotLootDespawn = DecodeRoundTrip(Op.LootDespawn, lootDespawn);
            Assert.Equal(2, gotLootDespawn.GroundIds.Length);
            Assert.Equal(lootDespawn.GroundIds[0], gotLootDespawn.GroundIds[0]);
            Assert.Equal(lootDespawn.GroundIds[1], gotLootDespawn.GroundIds[1]);
            Assert.Equal(lootDespawn.PickerId, gotLootDespawn.PickerId);

            var lootPickReq = new LootPickReq
            {
                GroundId = 6_000_000_001L
            };
            LootPickReq gotLootPick = DecodeRoundTrip(Op.LootPick, lootPickReq);
            Assert.Equal(lootPickReq.GroundId, gotLootPick.GroundId);

            var shopOpenReq = new ShopOpenReq
            {
                ShopId = "SHOP_TAPHOA"
            };
            ShopOpenReq gotShopOpen = DecodeRoundTrip(Op.ShopOpen, shopOpenReq);
            Assert.Equal(shopOpenReq.ShopId, gotShopOpen.ShopId);

            var shopList = new ShopList
            {
                ShopId = "SHOP_TAPHOA",
                Entries = new[]
                {
                    new ShopEntry
                    {
                        ItemId = "PIL_HP_1",
                        Price = 20L,
                        Currency = "CUR_LT",
                        RealmReq = 0,
                        Remain = -1
                    },
                    new ShopEntry
                    {
                        ItemId = "STN_CH_01",
                        Price = 150L,
                        Currency = "CUR_LT",
                        RealmReq = 1,
                        Remain = 18
                    }
                }
            };
            ShopList gotShopList = DecodeRoundTrip(Op.Ok(Op.ShopOpen), shopList);
            Assert.Equal(shopList.ShopId, gotShopList.ShopId);
            Assert.Equal(2, gotShopList.Entries.Length);
            Assert.Equal(shopList.Entries[0].ItemId, gotShopList.Entries[0].ItemId);
            Assert.Equal(shopList.Entries[0].Price, gotShopList.Entries[0].Price);
            Assert.Equal(shopList.Entries[0].Currency, gotShopList.Entries[0].Currency);
            Assert.Equal(shopList.Entries[0].RealmReq, gotShopList.Entries[0].RealmReq);
            Assert.Equal(shopList.Entries[0].Remain, gotShopList.Entries[0].Remain);
            Assert.Equal(shopList.Entries[1].ItemId, gotShopList.Entries[1].ItemId);
            Assert.Equal(shopList.Entries[1].Price, gotShopList.Entries[1].Price);
            Assert.Equal(shopList.Entries[1].Currency, gotShopList.Entries[1].Currency);
            Assert.Equal(shopList.Entries[1].RealmReq, gotShopList.Entries[1].RealmReq);
            Assert.Equal(shopList.Entries[1].Remain, gotShopList.Entries[1].Remain);

            var shopBuyReq = new ShopBuyReq
            {
                ShopId = "SHOP_TAPHOA",
                ItemId = "STN_CH_01",
                Qty = 5,
                ExpectedPrice = 150L
            };
            ShopBuyReq gotShopBuyReq = DecodeRoundTrip(Op.ShopBuy, shopBuyReq);
            Assert.Equal(shopBuyReq.ShopId, gotShopBuyReq.ShopId);
            Assert.Equal(shopBuyReq.ItemId, gotShopBuyReq.ItemId);
            Assert.Equal(shopBuyReq.Qty, gotShopBuyReq.Qty);
            Assert.Equal(shopBuyReq.ExpectedPrice, gotShopBuyReq.ExpectedPrice);

            var shopBuyOk = new ShopBuyOk
            {
                ItemId = "STN_CH_01",
                Qty = 5,
                Paid = 750L,
                Remain = 13
            };
            ShopBuyOk gotShopBuyOk = DecodeRoundTrip(Op.Ok(Op.ShopBuy), shopBuyOk);
            Assert.Equal(shopBuyOk.ItemId, gotShopBuyOk.ItemId);
            Assert.Equal(shopBuyOk.Qty, gotShopBuyOk.Qty);
            Assert.Equal(shopBuyOk.Paid, gotShopBuyOk.Paid);
            Assert.Equal(shopBuyOk.Remain, gotShopBuyOk.Remain);

            var npcSellReq = new NpcSellReq
            {
                Uids = new[] { 5_000_000_010L, 5_000_000_011L, 5_000_000_012L }
            };
            NpcSellReq gotNpcSellReq = DecodeRoundTrip(Op.NpcSell, npcSellReq);
            Assert.Equal(3, gotNpcSellReq.Uids.Length);
            Assert.Equal(npcSellReq.Uids[0], gotNpcSellReq.Uids[0]);
            Assert.Equal(npcSellReq.Uids[1], gotNpcSellReq.Uids[1]);
            Assert.Equal(npcSellReq.Uids[2], gotNpcSellReq.Uids[2]);

            var npcSellOk = new NpcSellOk
            {
                Count = 3,
                Gained = 1_850L
            };
            NpcSellOk gotNpcSellOk = DecodeRoundTrip(Op.Ok(Op.NpcSell), npcSellOk);
            Assert.Equal(npcSellOk.Count, gotNpcSellOk.Count);
            Assert.Equal(npcSellOk.Gained, gotNpcSellOk.Gained);

            var currencyUpdate = new CurrencyUpdate
            {
                Lt = 1_234_567_890L,
                LtKhoa = 987_654_321L
            };
            CurrencyUpdate gotCurrency = DecodeRoundTrip(Op.CurrencyUpdate, currencyUpdate);
            Assert.Equal(currencyUpdate.Lt, gotCurrency.Lt);
            Assert.Equal(currencyUpdate.LtKhoa, gotCurrency.LtKhoa);

            var entityView = new EntityView
            {
                Id = 9_000_000_007L,
                Kind = EntityKind.Player,
                TemplateId = "SECT_KIEM",
                Name = "Hàn Lập",
                X = 18.25f,
                Y = 30.5f,
                Dir = 2,
                Hp = 4_800L,
                HpMax = 5_000L,
                Level = 23,
                Elem = 1,
                Flags = 0x001F,
                WeaponEnhance = 12,
                WeaponPham = 4
            };
            EntityView gotEntity = DecodeRoundTrip(Op.EntitySpawn, entityView);
            Assert.Equal(entityView.Id, gotEntity.Id);
            Assert.Equal(entityView.Kind, gotEntity.Kind);
            Assert.Equal(entityView.TemplateId, gotEntity.TemplateId);
            Assert.Equal(entityView.Name, gotEntity.Name);
            Assert.Equal(entityView.X, gotEntity.X);
            Assert.Equal(entityView.Y, gotEntity.Y);
            Assert.Equal(entityView.Dir, gotEntity.Dir);
            Assert.Equal(entityView.Hp, gotEntity.Hp);
            Assert.Equal(entityView.HpMax, gotEntity.HpMax);
            Assert.Equal(entityView.Level, gotEntity.Level);
            Assert.Equal(entityView.Elem, gotEntity.Elem);
            Assert.Equal(entityView.Flags, gotEntity.Flags);
            Assert.Equal(entityView.WeaponEnhance, gotEntity.WeaponEnhance);
            Assert.Equal(entityView.WeaponPham, gotEntity.WeaponPham);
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
