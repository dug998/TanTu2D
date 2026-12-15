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
using Xunit;

namespace Game.Tests
{
    public sealed class QuestTests
    {
        private const string First = QuestFlow.FirstQuest;
        private const string Map = LevelUpTests.MapId;
        private const string Herb = "PIL_TRUCCO";
        private readonly StaticData _data = LevelUpTests.CreateData();
        private readonly GameWorld _world;

        public QuestTests()
        {
            _world = new GameWorld(_data, null, new RngService(77), 30);
            _data.Items.AddNpc(new NpcDef { Id = "N", MapId = Map, X = 2, Y = 2 });
            _data.Quests.Dialogue["N"] = new[] { "Xin chào" };
        }

        private QuestDef Add(string kind = "TALK", string target = "N", int count = 1, string end = "N")
        {
            var q = new QuestDef(First, "TT", 1, 0, "", "", end, true, "Tỉnh giấc");
            q.Steps.Add(new QuestObjectiveDef(1, kind, target, count, Map, 2, 2, 10000));
            _data.Quests.All.Add(q.Id, q);
            return q;
        }

        private PlayerEntity Join(long id = 1)
        {
            var record = new PlayerRecord { PlayerId = id, Level = 1, Name = $"An{id}", MapId = Map, X = 2, Y = 27 };
            _world.Join(new ClientSession(new TcpClient(), null), record, 1, Map, 2, 27);
            Assert.True(_world.TryGetPlayer(id, out PlayerEntity p));
            return p;
        }

        [Fact]
        public void Join_Talk_Submit_StartsNext_NoDuplicateReward()
        {
            Add();
            var next = new QuestDef("B", "TT", 2, 1, First, "N", "N", false, "Hai");
            next.Steps.Add(new QuestObjectiveDef(1, "TALK", "N", 1));
            _data.Quests.All.Add(next.Id, next);
            var p = Join();
            Assert.Equal(new QuestProgress(1, 0, 0), p.Quests.Entries[First]);
            Assert.Equal(ErrorCode.NvChuaXong, QuestFlow.Submit(p, First));
            Assert.Equal(ErrorCode.NvChuaDuDieuKien, QuestFlow.Accept(p, "B"));
            Assert.Null(QuestFlow.Talk(p, "N", out var talk));
            Assert.Equal("Xin chào", talk.Line);
            Assert.Equal(2, Assert.Single(talk.Quests).State);
            Assert.Null(QuestFlow.Submit(p, First));
            Assert.Equal(QuestProgress.Paid, p.Quests.Entries[First].State);
            Assert.Equal(0, p.Quests.Entries["B"].Count);
            Assert.Equal(ErrorCode.NvKhongCo, QuestFlow.Submit(p, First));
        }

        [Fact]
        public void DistantNpc_CannotTalkOrSubmit()
        {
            Add();
            var p = Join();
            p.X = 8;
            Assert.Equal(ErrorCode.XaNpc, QuestFlow.Talk(p, "N", out _));
            Assert.Equal(ErrorCode.XaNpc, QuestFlow.Submit(p, First));
            Assert.Equal(0, p.Quests.Entries[First].Count);
        }

        [Fact]
        public void Kill_CountAndSnapshotStayIndependent()
        {
            Add("KILL", "MOB_T", 2);
            var p = Join();
            QuestFlow.OnKill(p, p.Map.Mobs[0], 1);
            var save = p.ToSave();
            QuestFlow.OnKill(p, p.Map.Mobs[0], 2);
            Assert.Equal(new QuestProgress(1, 1, 0), save.Quests.Entries[First]);
            Assert.Equal(new QuestProgress(1, 2, 1), p.Quests.Entries[First]);
        }

        [Fact]
        public void Collect_PrivateUntilExpiry_FollowsBagEvenAfterCompletion()
        {
            Add("COLLECT_DROP", Herb);
            var p = Join();
            QuestFlow.OnKill(p, p.Map.Mobs[0], 1);
            var drop = Assert.Single(p.Map.Loots);
            var other = Join(2);
            Assert.DoesNotContain(Read(other), m => m.Op == Op.LootSpawn);
            Assert.Equal(ErrorCode.KhongCoVatPham, LootFlow.Pick(p.Map, _data, other, drop.GroundId, 20000));
            p.Map.Teleport(p, drop.X, drop.Y);
            Assert.Null(LootFlow.Pick(p.Map, _data, p, drop.GroundId, 20000));
            QuestFlow.Tick(p, 20000);
            Assert.Equal(QuestProgress.Complete, p.Quests.Entries[First].State);
            Assert.True(PlayerItems.TakeItem(_data, p, Herb, 1, "TEST"));
            QuestFlow.Tick(p, 20100);
            Assert.Equal(new QuestProgress(1, 0, 0), p.Quests.Entries[First]);
        }

        [Fact]
        public void Equipment_GiayUsesGiSlot_AndEquipAdvances()
        {
            var q = Add();
            q.Rewards.Add(new("EQUIP_GEN", "", 1, "bac=0;o=GIAY;pham=1"));
            var next = new QuestDef("B", "", 2, 0, First, "", "", false, "Mặc");
            next.Steps.Add(new(1, "EQUIP_ANY", "", 1));
            _data.Quests.All.Add(next.Id, next);
            var p = Join();
            QuestFlow.Talk(p, "N", out _);
            Assert.Null(QuestFlow.Submit(p, First));
            var shoes = Assert.Single(p.Bag.Items);
            Assert.Equal(("GI", 0, 1), (shoes.EqSlot, shoes.Bac, shoes.Pham));
            Assert.Null(PlayerItems.Equip(_data, p, shoes.Uid, 1));
            QuestFlow.Tick(p, 2);
            Assert.Equal(QuestProgress.Paid, p.Quests.Entries["B"].State);
        }

        [Fact]
        public void Meditation_OnlyWholeSeconds_LeavingResets()
        {
            Add("MEDITATE", "ANY", 3);
            var p = Join();
            QuestFlow.Tick(p, 100);
            QuestFlow.Tick(p, 2099);
            Assert.Equal(1, p.Quests.Entries[First].Count);
            p.X = 9;
            QuestFlow.Tick(p, 2100);
            Assert.Equal(0, p.Quests.Entries[First].Count);
            p.X = 2;
            QuestFlow.Tick(p, 3000);
            QuestFlow.Tick(p, 6000);
            Assert.Equal(QuestProgress.Complete, p.Quests.Entries[First].State);
        }

        [Fact]
        public void Delivery_ChecksBothStacksBeforeTaking()
        {
            Add("DELIVER_ITEM", $"{Herb}:2;PIL_PHACHUONG_1:1");
            var p = Join();
            PlayerItems.GiveItem(_data, p, Herb, 2, "TEST");
            Assert.Equal(ErrorCode.NvChuaXong, QuestFlow.Submit(p, First));
            Assert.Equal(2, p.Bag.CountOf(Herb));
            PlayerItems.GiveItem(_data, p, "PIL_PHACHUONG_1", 1, "TEST");
            Assert.Null(QuestFlow.Submit(p, First));
            Assert.Empty(p.Bag.Items);
        }

        [Fact]
        public void FullBag_NoPartialPaymentOrLostDelivery()
        {
            var q = Add("DELIVER_ITEM", $"{Herb}:1");
            q.Rewards.Add(new("ITEM", Herb, 1));
            q.Rewards.Add(new("EQUIP_GEN", "", 1, "bac=0;o=AO;pham=1"));
            var p = Join();
            p.Bag = new Inventory(1);
            PlayerItems.GiveItem(_data, p, Herb, 2, "TEST");
            Assert.Equal(ErrorCode.TuiDay, QuestFlow.Submit(p, First));
            Assert.Equal(2, Assert.Single(p.Bag.Items).Qty);
            Assert.Equal(QuestProgress.Active, p.Quests.Entries[First].State);
        }

        [Fact]
        public void Minutes_UseHourlyRate_UnlockSendsSpirit()
        {
            var q = Add();
            q.Rewards.Add(new("TU_VI", "", 5, "don_vi=phut_treo"));
            q.Rewards.Add(new("UNLOCK", "FEAT_KYNANG", 1));
            _data.Quests.Hourly[1] = 2000;
            _data.Quests.Spirit["MO_KY_NANG"] = "Chiêu";
            var p = Join();
            QuestFlow.Talk(p, "N", out _);
            Assert.Null(QuestFlow.Submit(p, First));
            Assert.Equal(166, p.Record.TuVi);
            Assert.Contains("FEAT_KYNANG", p.ToSave().Quests.Unlocks);
            var msg = Assert.Single(Read(p), m => m.Op == Op.Notice);
            Assert.Equal(NoticeKind.TanHon, PacketCodec.ReadBody<NoticeMsg>(msg.Body).Kind);
        }

        [Fact]
        public void Pendant_OneTimeNoBagSpace()
        {
            Add();
            _data.Quests.Spirit["VAO_NGUNGKHI"] = "Thức dậy";
            var p = Join();
            var mob = p.Map.Mobs[0];
            QuestFlow.OnKill(p, mob, 10);
            QuestFlow.OnKill(p, mob, 20);
            var drop = Assert.Single(p.Map.Loots);
            p.Map.Teleport(p, drop.X, drop.Y);
            Assert.Null(LootFlow.Pick(p.Map, _data, p, drop.GroundId, 30));
            QuestFlow.OnKill(p, mob, 40);
            Assert.Empty(p.Bag.Items);
            Assert.Empty(p.Map.Loots);
            Assert.Contains(QuestFlow.Pendant, p.ToSave().Quests.Unlocks);
        }

        [Fact]
        public void Mount_RewardSpeedHitAndCooldown()
        {
            Add().Rewards.Add(new("MOUNT", "M", 1));
            _data.Quests.Mounts.Add("M", "DAT");
            var p = Join();
            Assert.Equal(ErrorCode.KhongHopLe, MountFlow.Ride(p, "M", 1));
            QuestFlow.Talk(p, "N", out _);
            Assert.Null(QuestFlow.Submit(p, First));
            Assert.Equal("M", p.ToView().MountId);
            Assert.Equal(p.Speed * 1.2f, MountFlow.Speed(p), 4);
            p.Map.ResolveAttack(p.Map.Mobs[0], p, 10000, 1000);
            Assert.Empty(p.Quests.Riding);
            Assert.Equal(ErrorCode.DangChienDau, MountFlow.Ride(p, "M", 5999));
            Assert.Null(MountFlow.Ride(p, "M", 6000));
            Assert.Equal("M", p.ToSave().Quests.Riding);
        }

        [Fact]
        public void SectRole_UsesOwnSect()
        {
            _data.Items.AddNpc(new NpcDef { Id = "A", MapId = Map, SectId = "A", VaiTro = "CHUONGMON" });
            _data.Items.AddNpc(new NpcDef { Id = "B", MapId = Map, SectId = "B", VaiTro = "CHUONGMON" });
            var p = Join();
            p.Record.SectId = "B";
            Assert.Equal("B", QuestFlow.ResolveNpc(p, "NPCR_CHUONGMON"));
        }

        [Fact]
        public void Activity_JoinPartySkipped_RequiresCorrectActivity()
        {
            var q = Add("JOIN_PARTY", "");
            q.Steps.Add(new(2, "CLEAR_DUNGEON", "ACT", 1));
            var p = Join();
            QuestFlow.OnActivityCleared(p, "OTHER");
            Assert.Equal(new QuestProgress(2, 0, 0), p.Quests.Entries[First]);
            QuestFlow.OnActivityCleared(p, "ACT");
            Assert.Equal(new QuestProgress(2, 1, 1), p.Quests.Entries[First]);
        }

        [Fact]
        public void Reach_RequiresCoordinatesThenRealUse()
        {
            var q = Add("REACH", Map);
            q.Steps[0] = q.Steps[0] with { X = 20 };
            q.Steps.Add(new(2, "USE_ITEM", Herb, 1));
            var p = Join();
            Assert.Equal(1, p.Quests.Entries[First].Step);
            p.X = 20;
            QuestFlow.Tick(p, 1000);
            Assert.Equal(2, p.Quests.Entries[First].Step);
            QuestFlow.OnUse(p, "OTHER");
            Assert.Equal(0, p.Quests.Entries[First].Count);
            QuestFlow.OnUse(p, Herb);
            Assert.Equal(QuestProgress.Complete, p.Quests.Entries[First].State);
        }

        [Fact]
        public void Accept_RespectsLayerLevelAndNpc()
        {
            var q = new QuestDef("A", "", 1, 2, "", "N", "N", false, "Nhận");
            q.Steps.Add(new(1, "KILL", "MOB_T", 1));
            _data.Quests.All[q.Id] = q;
            _data.Quests.All["B"] = q with { Id = "B", LayerOne = false };
            var p = Join();
            Assert.Equal(ErrorCode.NvKhongCo, QuestFlow.Accept(p, "B"));
            Assert.Equal(ErrorCode.NvChuaDuDieuKien, QuestFlow.Accept(p, "A"));
            p.Level = 2;
            p.X = 9;
            Assert.Equal(ErrorCode.XaNpc, QuestFlow.Accept(p, "A"));
            p.X = 2;
            Assert.Null(QuestFlow.Accept(p, "A"));
        }

        [Fact]
        public void SectGuide_OnlyVisibleDuringSelection()
        {
            Add("CHOOSE_SECT", "", 1, "");
            _data.Items.AddNpc(new NpcDef { Id = "NPC_006", MapId = Map, X = 2, Y = 2, VisibleQuest = First });
            var p = Join();
            Assert.Null(QuestFlow.Talk(p, "NPC_006", out _));
            p.Record.SectId = "SECT_KIM";
            QuestFlow.Refresh(p);
            Assert.Equal(ErrorCode.XaNpc, QuestFlow.Talk(p, "NPC_006", out _));
            Assert.Equal(QuestProgress.Paid, p.Quests.Entries[First].State);
        }

        [Fact]
        public void Codec_QuestsDialogueMount()
        {
            var q = new QuestUpdate { QuestId = First, Step = 2, Progress = 3, Target = 9, State = 1 };
            var result = Assert.Single(RoundTrip(new QuestList { Items = new[] { q } }).Items);
            Assert.Equal((First, 2, 3, 9, 1), (result.QuestId, (int)result.Step, result.Progress, result.Target, (int)result.State));
            var reply = RoundTrip(new NpcTalkOk
            {
                NpcId = "N", Line = "Lời", Quests = new[] { new NpcQuestOption { QuestId = First, Name = "Tên", State = 2 } }
            });
            Assert.Equal(2, Assert.Single(reply.Quests).State);
            Assert.Equal("N", RoundTrip(new NpcTalkReq { NpcId = "N" }).NpcId);
            Assert.Equal(First, RoundTrip(new QuestAcceptReq { QuestId = First }).QuestId);
            Assert.Equal(First, RoundTrip(new QuestSubmitReq { QuestId = First }).QuestId);
            Assert.Equal("M", RoundTrip(new MountRideReq { MountId = "M" }).MountId);
            Assert.Equal("M", RoundTrip(new EntityView { MountId = "M" }).MountId);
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
