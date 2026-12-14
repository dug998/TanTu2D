using System.Collections.Generic;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Channels;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Gm;
using Game.Server.Net;
using Game.Server.Rng;
using Game.Server.World;
using Game.Shared.Combat;
using Game.Shared.Cultivation;
using Game.Shared.Item;
using Game.Shared.Kiep;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;
using Game.Shared.Serialization;
using Xunit;

namespace Game.Tests
{
    /// <summary>M3-G4: đồ rơi + nhặt, cường hóa, đan phá chướng/độ kiếp, Hoàn Hồn Phù và thông báo Hoàn Mỹ.</summary>
    public class LootEnhanceTests
    {
        private const string MapId = "MAP_101";
        private const string SecondMapId = "MAP_002";
        private const int UpgradeNpcCsvX = 8;
        private const int UpgradeNpcCsvY = 24;

        private static readonly FieldInfo _outboxField =
            typeof(ClientSession).GetField("_outbox", BindingFlags.Instance | BindingFlags.NonPublic);

        [Fact]
        public void MobDeath_WithGuaranteedDropPool_BroadcastsLootSpawnAndAddsGroundDrop()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            data.Items.AddDropMap(MapId, "THUONG", "POOL_TEST");
            data.Items.AddDropRow(new DropRow { PoolId = "POOL_TEST", ItemId = "STN_CH_01", TiLeBp = 10000, SlMin = 2, SlMax = 2 });

            MapInstance map = CreateMap(data, MapId);
            MobEntity mob = map.Mobs[0];
            PlayerEntity killer = AddPlayer(data, map, playerId: 10, name: "KiếmKhách", level: 5);
            killer.X = mob.X + 1f;
            killer.Y = mob.Y;
            mob.Hp = 1;
            DrainOutbox(killer.Session);

            long now = ClientSession.NowMs();
            Assert.Null(map.PlayerAttack(killer, mob.Id, now));

            Assert.True(mob.IsDead);
            Assert.Single(map.Loots);
            LootDrop drop = map.Loots[0];
            Assert.Equal("STN_CH_01", drop.ItemId);
            Assert.Equal(2, drop.Qty);
            Assert.Equal(killer.Id, drop.OwnerId);
            Assert.Equal(now + LootFlow.OwnerLockMs, drop.OwnerUntilMs);
            Assert.Equal(now + LootFlow.GroundExpireMs, drop.ExpireMs);

            List<LootSpawn> spawns = ReadMessages<LootSpawn>(killer.Session, Op.LootSpawn);
            Assert.Single(spawns);
            Assert.Equal(mob.Id, spawns[0].SourceId);
            Assert.Single(spawns[0].Items);
            Assert.Equal(drop.GroundId, spawns[0].Items[0].GroundId);
            Assert.Equal("STN_CH_01", spawns[0].Items[0].ItemId);
            Assert.Equal(2, spawns[0].Items[0].Qty);

            // Người chơi vào map sau nhận được LOOT_SPAWN với SourceId = 0 cho đồ đang nằm trên đất.
            PlayerEntity lateJoiner = AddPlayer(data, map, playerId: 11, name: "NgườiSau", level: 5);
            List<LootSpawn> lateSpawns = ReadMessages<LootSpawn>(lateJoiner.Session, Op.LootSpawn);
            Assert.Single(lateSpawns);
            Assert.Equal(0L, lateSpawns[0].SourceId);
            Assert.Single(lateSpawns[0].Items);
            Assert.Equal(drop.GroundId, lateSpawns[0].Items[0].GroundId);
        }

        [Fact]
        public void LootPick_OtherPlayerBlockedDuring15Seconds_ThenCanPickAfter()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            data.Items.AddDropMap(MapId, "THUONG", "POOL_LOCK");
            data.Items.AddDropRow(new DropRow { PoolId = "POOL_LOCK", ItemId = "STN_CH_01", TiLeBp = 10000, SlMin = 1, SlMax = 1 });

            MapInstance map = CreateMap(data, MapId);
            MobEntity mob = map.Mobs[0];
            PlayerEntity killer = AddPlayer(data, map, playerId: 10, name: "ChủĐồ", level: 5);
            PlayerEntity other = AddPlayer(data, map, playerId: 20, name: "NgườiKhác", level: 5);
            killer.X = mob.X + 1f;
            killer.Y = mob.Y;
            mob.Hp = 1;

            long killTime = 10_000L;
            Assert.Null(map.PlayerAttack(killer, mob.Id, killTime));
            Assert.Single(map.Loots);
            LootDrop drop = map.Loots[0];

            // Xa quá 2 ô → XA_VAT_PHAM.
            other.X = drop.X + 3f;
            other.Y = drop.Y;
            Assert.Equal(ErrorCode.XaVatPham, LootFlow.Pick(map, data, other, drop.GroundId, killTime + 5000));

            // Đứng gần trong 15 giây đầu → CHUA_DUOC_NHAT.
            other.X = drop.X + 0.5f;
            other.Y = drop.Y;
            Assert.Equal(ErrorCode.ChuaDuocNhat, LootFlow.Pick(map, data, other, drop.GroundId, killTime + LootFlow.OwnerLockMs - 1));
            Assert.Single(map.Loots);

            // Hết 15 giây → người khác nhặt được, broadcast LOOT_DESPAWN với PickerId = other.Id.
            DrainOutbox(killer.Session);
            Assert.Null(LootFlow.Pick(map, data, other, drop.GroundId, killTime + LootFlow.OwnerLockMs, new ItemUidSource(100)));
            Assert.Empty(map.Loots);
            Assert.Equal(1, other.Bag.CountOf("STN_CH_01"));

            List<LootDespawn> despawns = ReadMessages<LootDespawn>(killer.Session, Op.LootDespawn);
            Assert.Single(despawns);
            Assert.Equal(other.Id, despawns[0].PickerId);
            Assert.Contains(drop.GroundId, despawns[0].GroundIds);

            // Nhặt lại món đã mất → KHONG_CO_VAT_PHAM.
            Assert.Equal(ErrorCode.KhongCoVatPham, LootFlow.Pick(map, data, other, drop.GroundId, killTime + LootFlow.OwnerLockMs + 10));
        }

        [Fact]
        public void Loot_ExpiresAfter60Seconds_RemovedAndBroadcastsLootDespawn()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            data.Items.AddDropMap(MapId, "THUONG", "POOL_EXP");
            data.Items.AddDropRow(new DropRow { PoolId = "POOL_EXP", ItemId = "STN_CH_01", TiLeBp = 10000, SlMin = 1, SlMax = 1 });

            MapInstance map = CreateMap(data, MapId);
            MobEntity mob = map.Mobs[0];
            PlayerEntity killer = AddPlayer(data, map, playerId: 10, name: "ChủĐồ", level: 5);
            killer.X = mob.X + 1f;
            killer.Y = mob.Y;
            mob.Hp = 1;

            long now = 5_000L;
            Assert.Null(map.PlayerAttack(killer, mob.Id, now));
            Assert.Single(map.Loots);
            long groundId = map.Loots[0].GroundId;
            DrainOutbox(killer.Session);

            // Chưa đủ 60 giây → vẫn còn.
            map.Tick(0.05f, now + LootFlow.GroundExpireMs - 1);
            Assert.Single(map.Loots);

            // Đủ 60 giây → biến mất và phát LOOT_DESPAWN (PickerId = 0).
            map.Tick(0.05f, now + LootFlow.GroundExpireMs);
            Assert.Empty(map.Loots);

            List<LootDespawn> despawns = ReadMessages<LootDespawn>(killer.Session, Op.LootDespawn);
            Assert.Single(despawns);
            Assert.Equal(0L, despawns[0].PickerId);
            Assert.Contains(groundId, despawns[0].GroundIds);
        }

        [Fact]
        public void LootPick_BagFull_ReturnsTuiDayAndKeepsItemOnGround()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            data.Items.AddDropMap(MapId, "THUONG", "POOL_FULL");
            data.Items.AddDropRow(new DropRow { PoolId = "POOL_FULL", ItemId = "EQ_T1_PHAM1", TiLeBp = 10000, SlMin = 1, SlMax = 1 });

            MapInstance map = CreateMap(data, MapId);
            MobEntity mob = map.Mobs[0];
            PlayerEntity killer = AddPlayer(data, map, playerId: 10, name: "TúiĐầy", level: 5);
            killer.Bag = new Inventory(1);
            Assert.True(PlayerItems.GiveItem(data, killer, "STN_CH_01", 1, "TEST"));
            Assert.Equal(0, killer.Bag.FreeSlots);

            killer.X = mob.X + 1f;
            killer.Y = mob.Y;
            mob.Hp = 1;

            long now = 1_000L;
            Assert.Null(map.PlayerAttack(killer, mob.Id, now));
            Assert.Single(map.Loots);
            LootDrop drop = map.Loots[0];
            Assert.NotNull(drop.EquipInstance);

            killer.X = drop.X;
            killer.Y = drop.Y;
            string err = LootFlow.Pick(map, data, killer, drop.GroundId, now + 100, new ItemUidSource(200));

            Assert.Equal(ErrorCode.TuiDay, err);
            Assert.Single(map.Loots);
            Assert.Single(killer.Bag.Items);
        }

        [Fact]
        public void MobDeath_LinhThach_Splits40FreeAnd60Locked()
        {
            // FixedRandom trả 100 khi RollLinhThach rút trong [70, 131) → tổng linh thạch = đúng lt_tb (100).
            StaticData data = CreateFullData(mobLtTb: 100);
            data.TryGetMap(MapId, out MapDef mapDef);
            var map = new MapInstance(mapDef, 1, data, new FixedRandom(100));
            MobEntity mob = map.Mobs[0];
            PlayerEntity killer = AddPlayer(data, map, playerId: 10, name: "SănTiền", level: 5);
            killer.X = mob.X + 1f;
            killer.Y = mob.Y;
            mob.Hp = 1;

            Assert.Null(map.PlayerAttack(killer, mob.Id, 1000));

            Assert.Equal(40L, killer.Lt);
            Assert.Equal(60L, killer.LtKhoa);
            Assert.Empty(map.Loots);
        }

        [Fact]
        public void Enhance_Level1_DeductsStoneAndFeeAndEnforcesCooldown()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            MapInstance map = CreateMap(data, MapId);
            PlayerEntity player = AddPlayer(data, map, playerId: 10, name: "ThợRèn", level: 5);
            MoveNextToUpgradeNpc(player);

            ItemInstance weapon = CreateWeapon(uid: 301, bac: 1, pham: 1, quality: 95, enhance: 0);
            Assert.True(player.Bag.AddInstance(weapon, null));
            Assert.Null(PlayerItems.Equip(data, player, weapon.Uid, nowMs: 100));
            Assert.True(PlayerItems.GiveItem(data, player, "STN_CH_01", 2, "TEST"));

            // Mức +1, bậc 1: PhiXBacCong1 = 50, HeSoPhiX10(1) = 20 → phí = 100 LT (trừ 60 LT khóa + 40 LT thường).
            player.LtKhoa = 60L;
            player.Lt = 200L;
            long atkBefore = player.Stats.Atk;

            string err = EnhanceFlow.Enhance(data, player, weapon.Uid, new[] { "IGNORED_CHARM" }, new FixedRandom(0), nowMs: 1000, out EnhanceOk ok);

            Assert.Null(err);
            Assert.NotNull(ok);
            Assert.True(ok.Success);
            Assert.Equal((byte)1, ok.Level);
            Assert.Equal(0, ok.AccumBp);
            Assert.Equal(10000, ok.RateBp);
            Assert.Equal(100L, ok.FeePaid);
            Assert.Equal(1, weapon.Enhance);
            Assert.Equal(1, player.Bag.CountOf("STN_CH_01"));
            Assert.Equal(0L, player.LtKhoa);
            Assert.Equal(160L, player.Lt);
            Assert.True(player.Stats.Atk > atkBefore);
            Assert.Equal((byte)1, player.ToView().WeaponEnhance);

            // Bấm lại trước 500 ms → DANG_HOI_CHIEU.
            string spamErr = EnhanceFlow.Enhance(data, player, weapon.Uid, null, new FixedRandom(0), nowMs: 1499, out _);
            Assert.Equal(ErrorCode.DangHoiChieu, spamErr);
        }

        [Fact]
        public void Enhance_MissingStone_DoesNotDeductMoney()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            MapInstance map = CreateMap(data, MapId);
            PlayerEntity player = AddPlayer(data, map, playerId: 10, name: "ThiếuĐá", level: 5);

            ItemInstance weapon = CreateWeapon(uid: 302, bac: 1, pham: 0, quality: 92, enhance: 0);
            Assert.True(player.Bag.AddInstance(weapon, null));
            player.Lt = 500L;
            player.LtKhoa = 300L;

            // Đứng xa NPC UPGRADE → XA_NPC.
            player.X = 35f;
            player.Y = 25f;
            Assert.Equal(ErrorCode.XaNpc, EnhanceFlow.Enhance(data, player, weapon.Uid, null, new FixedRandom(0), nowMs: 1000, out _));

            // Đứng cạnh NPC UPGRADE nhưng thiếu đá → THIEU_DA, không trừ tiền.
            MoveNextToUpgradeNpc(player);
            string err = EnhanceFlow.Enhance(data, player, weapon.Uid, null, new FixedRandom(0), nowMs: 2000, out _);

            Assert.Equal(ErrorCode.ThieuDa, err);
            Assert.Equal(500L, player.Lt);
            Assert.Equal(300L, player.LtKhoa);
            Assert.Equal(0, weapon.Enhance);
        }

        [Fact]
        public void Enhance_Level8To9_AtTrucCo4_ReturnsChuaMo_AndUnlocksAtTrucCo5()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            MapInstance map = CreateMap(data, MapId);
            // Cấp 13 = Trúc Cơ 4 (REALM_02, tầng 4).
            PlayerEntity player = AddPlayer(data, map, playerId: 10, name: "TrúcCơ4", level: 13);
            MoveNextToUpgradeNpc(player);

            ItemInstance weapon = CreateWeapon(uid: 303, bac: 2, pham: 1, quality: 95, enhance: 8);
            Assert.True(player.Bag.AddInstance(weapon, null));
            Assert.True(PlayerItems.GiveItem(data, player, "STN_CH_06", 1, "TEST"));
            player.Lt = 100_000L;

            string lockedErr = EnhanceFlow.Enhance(data, player, weapon.Uid, null, new FixedRandom(0), nowMs: 1000, out _);
            Assert.Equal(ErrorCode.ChuaMo, lockedErr);
            Assert.Equal(8, weapon.Enhance);
            Assert.Equal(1, player.Bag.CountOf("STN_CH_06"));
            Assert.Equal(100_000L, player.Lt);

            // Lên cấp 14 = Trúc Cơ 5 (REALM_02, tầng 5) → mở khóa +9.
            player.Record.Level = 14;
            PlayerProgress.ApplyLevelStats(data, player);
            string unlockedErr = EnhanceFlow.Enhance(data, player, weapon.Uid, null, new FixedRandom(0), nowMs: 2000, out EnhanceOk ok);
            Assert.Null(unlockedErr);
            Assert.True(ok.Success);
            Assert.Equal(9, weapon.Enhance);
        }

        [Fact]
        public void Enhance_FailAtLevel6_KeepsLevelAndAdds200AccumBp()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            MapInstance map = CreateMap(data, MapId);
            PlayerEntity player = AddPlayer(data, map, playerId: 10, name: "TrượtSáu", level: 10);
            MoveNextToUpgradeNpc(player);

            ItemInstance weapon = CreateWeapon(uid: 304, bac: 1, pham: 1, quality: 95, enhance: 5);
            Assert.True(player.Bag.AddInstance(weapon, null));
            Assert.True(PlayerItems.GiveItem(data, player, "STN_CH_04", 1, "TEST"));
            player.Lt = 10_000L;

            // Bảng cường hóa mức 6 có tỉ lệ 7000bp và ThatBai = GIU; FixedRandom trả 9999 → thất bại.
            string err = EnhanceFlow.Enhance(data, player, weapon.Uid, null, new FixedRandom(9999), nowMs: 1000, out EnhanceOk ok);

            Assert.Null(err);
            Assert.NotNull(ok);
            Assert.False(ok.Success);
            Assert.Equal((byte)5, ok.Level);
            Assert.Equal(EnhanceRules.AccumStepBp, ok.AccumBp);
            Assert.Equal(7000, ok.RateBp);
            Assert.Equal(5, weapon.Enhance);
            Assert.Equal(200, weapon.EnhanceAccumBp);
            Assert.Equal(0, player.Bag.CountOf("STN_CH_04"));
        }

        [Fact]
        public void HoanHonPhu_RevivesInPlaceFullHpMpAndConsumesOne_ViaReviveAndItemUse()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            MapInstance map = CreateMap(data, MapId);
            PlayerEntity player = AddPlayer(data, map, playerId: 10, name: "HồiSinh", level: 5);
            player.X = 18.5f;
            player.Y = 12.25f;
            player.Hp = 0;
            player.Mp = 0;

            // Không có Hoàn Hồn Phù → REVIVE tại chỗ trả KHONG_CO_VAT_PHAM.
            Assert.Equal(ErrorCode.KhongCoVatPham, map.Revive(player, ReviveMode.TaiCho));

            // Cấp 2 lá Hoàn Hồn Phù → REVIVE tại chỗ trừ 1, giữ nguyên vị trí, đầy HP/MP.
            Assert.True(PlayerItems.GiveItem(data, player, PlayerItems.ReviveTalismanId, 2, "TEST"));
            Assert.Null(map.Revive(player, ReviveMode.TaiCho));
            Assert.Equal(1, player.Bag.CountOf(PlayerItems.ReviveTalismanId));
            Assert.Equal(player.HpMax, player.Hp);
            Assert.Equal(player.MpMax, player.Mp);
            Assert.Equal(18.5f, player.X);
            Assert.Equal(12.25f, player.Y);

            // Chết lần 2 và dùng trực tiếp từ túi (ITEM_USE) → hồi sinh tại chỗ đầy HP/MP và trừ lá còn lại.
            long talismanUid = player.Bag.Items[0].Uid;
            player.Hp = 0;
            player.Mp = 10;
            string useErr = PlayerItems.UseItem(data, player, talismanUid, qty: 1, nowMs: 3000, out ItemUseOk ok);

            Assert.Null(useErr);
            Assert.NotNull(ok);
            Assert.Equal(0, player.Bag.CountOf(PlayerItems.ReviveTalismanId));
            Assert.Equal(player.HpMax, player.Hp);
            Assert.Equal(player.MpMax, player.Mp);
            Assert.Equal(18.5f, player.X);
            Assert.Equal(12.25f, player.Y);
        }

        [Fact]
        public void PhaChuongAndDoKiep_MissingPillReturnsThieuDan_AndConsumesWhenPresent()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            data.TryGetMap(SecondMapId, out MapDef townDef);
            townDef.Loai = "THANH";
            var map = new MapInstance(townDef, 1, data, new XorShiftRandom(7));
            var rng = new RngService(5);

            // Phá chướng cấp 3 → 4: thiếu PIL_PHACHUONG_1 → THIEU_DAN.
            PlayerEntity player = AddPlayer(data, map, playerId: 10, name: "ĐộtPhá", level: 3);
            player.Record.TuVi = data.Cultivation.NeedToNext(3);
            player.Record.Cultivation.PhaChuongTichLuyBp = 4000;

            Assert.Equal(ErrorCode.ThieuDan, PlayerProgress.DoPhaChuong(data, player, rng, out _));
            Assert.Equal(3, player.Record.Level);

            // Cấp 1 viên PIL_PHACHUONG_1 → phá chướng thành công và trừ 1 viên.
            Assert.True(PlayerItems.GiveItem(data, player, "PIL_PHACHUONG_1", 1, "TEST"));
            Assert.Null(PlayerProgress.DoPhaChuong(data, player, rng, out PhaChuongDoOk phaOk));
            Assert.True(phaOk.ThanhCong);
            Assert.Equal(0, player.Bag.CountOf("PIL_PHACHUONG_1"));

            // Độ kiếp cấp 9 → Trúc Cơ: thiếu PIL_TRUCCO → Preview DuDan = false, Start trả THIEU_DAN.
            player.Record.Level = 9;
            PlayerProgress.ApplyLevelStats(data, player);
            player.Hp = player.HpMax;
            player.Record.Cultivation.TuVi = data.Cultivation.NeedToNext(9);

            Assert.Null(KiepFlow.Preview(data, player, rng, out KiepPreviewOk previewNoPill));
            Assert.False(previewNoPill.DuDan);
            Assert.Equal("PIL_TRUCCO", previewNoPill.DanId);
            Assert.Equal(ErrorCode.ThieuDan, KiepFlow.Start(data, player, rng, nowMs: 1000));
            Assert.Null(player.Kiep);

            // Cấp 1 viên PIL_TRUCCO → Preview DuDan = true, Start trừ 1 viên và mở phiên kiếp.
            Assert.True(PlayerItems.GiveItem(data, player, "PIL_TRUCCO", 1, "TEST"));
            Assert.Null(KiepFlow.Preview(data, player, rng, out KiepPreviewOk previewWithPill));
            Assert.True(previewWithPill.DuDan);
            Assert.Null(KiepFlow.Start(data, player, rng, nowMs: 2000));
            Assert.NotNull(player.Kiep);
            Assert.Equal(0, player.Bag.CountOf("PIL_TRUCCO"));
        }

        [Fact]
        public void MaterialItem_UsesMapNameAndNpcSalePrice()
        {
            ItemRow item = ItemData.MaterialItem("MAT_001", "Cỏ Thỏ Tai");
            Assert.Equal("MAT_001", item.Id);
            Assert.Equal("Cỏ Thỏ Tai", item.Ten);
            Assert.Equal("NGUYEN_LIEU", item.Loai);
            Assert.Equal(2L, item.BanNpc);
            Assert.Equal(999, item.StackMax);
        }

        [Fact]
        public void Kiep_FirstStrike_UpdatesSpectatorWithoutChangingTheirHealth()
        {
            StaticData data = CreateFullData(mobLtTb: 0);
            MapInstance map = CreateMap(data, SecondMapId);
            PlayerEntity actor = AddPlayer(data, map, 10, "Lam", 9);
            PlayerEntity spectator = AddPlayer(data, map, 11, "An", 9);
            long spectatorHp = spectator.Hp;
            long actorHp = actor.Hp;
            actor.Record.TuVi = data.Cultivation.NeedToNext(9);
            Assert.True(PlayerItems.GiveItem(data, actor, "PIL_TRUCCO", 1, "TEST"));
            DrainOutbox(spectator.Session);

            Assert.Null(KiepFlow.Start(data, actor, new RngService(5), 1000));
            Assert.True(KiepFlow.Pick(actor, 1, 0, 1500));

            DamageMsg hit = Assert.Single(ReadMessages<DamageMsg>(spectator.Session, Op.Damage));
            Assert.Equal(actor.Id, hit.SrcId);
            Assert.Equal(actor.Id, hit.DstId);
            Assert.Equal(actor.Hp, hit.HpAfter);
            Assert.Equal(actorHp - actor.Hp, hit.Value);
            Assert.True(hit.Value > 0);
            Assert.Equal(spectatorHp, spectator.Hp);
            Assert.Null(spectator.Kiep);
        }

        [Fact]
        public void PerfectQualityEquip_BroadcastsWorldNoticeToAllOnlinePlayers()
        {
            Assert.Equal("Thanh Đồng Kiếm khí", EquipNames.Display(1, "VK"));
            Assert.Equal("Thái Cổ Ngọc bội", EquipNames.Display(7, "NB"));

            StaticData data = CreateFullData(mobLtTb: 0, perfectQualityOnly: true);
            var world = new GameWorld(data, null, new RngService(7), 30, new ItemUidSource(500));

            var sessionA = new ClientSession(new TcpClient(), null);
            var sessionB = new ClientSession(new TcpClient(), null);
            var recordA = new PlayerRecord { PlayerId = 101, Name = "LýTiên", Gender = "M", Level = 5, MapId = MapId, X = 10, Y = 10 };
            var recordB = new PlayerRecord { PlayerId = 102, Name = "TrầnĐạo", Gender = "M", Level = 5, MapId = SecondMapId, X = 10, Y = 10 };
            world.Join(sessionA, recordA, 1, MapId, 10, 10);
            world.Join(sessionB, recordB, 1, SecondMapId, 10, 10);
            Assert.True(world.TryGetPlayer(101, out PlayerEntity playerA));
            DrainOutbox(sessionA);
            DrainOutbox(sessionB);

            // Nguồn 1: GM /give trang bị Hoàn Mỹ → người ở map khác cũng nhận NoticeKind.TheGioi.
            var gm = new GmCommandHandler(world);
            gm.Run(null, "/give LýTiên EQ_T1_PHAM2_VK");

            List<NoticeMsg> noticesOnB = ReadMessages<NoticeMsg>(sessionB, Op.Notice);
            Assert.Single(noticesOnB);
            Assert.Equal(NoticeKind.TheGioi, noticesOnB[0].Kind);
            Assert.Equal("[Thế giới] LýTiên nhận được Thanh Đồng Kiếm khí Hoàn Mỹ!", noticesOnB[0].TextId);

            // Nguồn 2: Nhặt trang bị Hoàn Mỹ từ mặt đất → phát NoticeKind.TheGioi tới toàn bộ người online.
            DrainOutbox(sessionA);
            DrainOutbox(sessionB);
            var droppedEquip = CreateWeapon(uid: 0, bac: 2, pham: 3, quality: ItemQuality.HoanMy, enhance: 0);
            droppedEquip.EqSlot = "AO";
            var lootDrop = new LootDrop
            {
                GroundId = playerA.Map.NextGroundId(),
                ItemId = droppedEquip.ItemId,
                Qty = 1,
                Pham = (byte)droppedEquip.Pham,
                Quality = (byte)droppedEquip.Quality,
                EquipInstance = droppedEquip,
                X = playerA.X,
                Y = playerA.Y,
                OwnerId = playerA.Id,
                OwnerUntilMs = 100_000L,
                ExpireMs = 200_000L
            };
            playerA.Map.AddLoot(lootDrop);

            Assert.Null(LootFlow.Pick(playerA.Map, data, playerA, lootDrop.GroundId, nowMs: 1_000L, world.ItemUids));
            List<NoticeMsg> pickNoticesOnB = ReadMessages<NoticeMsg>(sessionB, Op.Notice);
            Assert.Single(pickNoticesOnB);
            Assert.Equal(NoticeKind.TheGioi, pickNoticesOnB[0].Kind);
            Assert.Equal("[Thế giới] LýTiên nhận được Hàn Thiết Áo Hoàn Mỹ!", pickNoticesOnB[0].TextId);
        }

        private static StaticData CreateFullData(long mobLtTb, bool perfectQualityOnly = false)
        {
            var data = new StaticData();
            data.AddMap(new MapDef(MapId, "Ngoại Ô", 40, 30) { Loai = "BAI" });
            data.AddMap(new MapDef(SecondMapId, "Hằng Nhạc Trấn", 48, 32) { Loai = "THANH" });

            var levels = new (int Level, string Realm, int Tang, long Can)[]
            {
                (0, "REALM_00", 0, 0),
                (1, "REALM_01", 1, 3860), (2, "REALM_01", 2, 4440), (3, "REALM_01", 3, 5110),
                (4, "REALM_01", 4, 5870), (5, "REALM_01", 5, 6750), (6, "REALM_01", 6, 7760),
                (7, "REALM_01", 7, 8930), (8, "REALM_01", 8, 10300), (9, "REALM_01", 9, 11800),
                (10, "REALM_02", 1, 27000), (11, "REALM_02", 2, 31100), (12, "REALM_02", 3, 35700),
                (13, "REALM_02", 4, 41100), (14, "REALM_02", 5, 47200)
            };
            for (int i = 0; i < levels.Length; i++)
            {
                (int lv, string realm, int tang, long can) = levels[i];
                StatBlock stats = StatCalculator.CalculateBaseStats(lv);
                data.AddLevel(new LevelStats(lv, stats.Hp, stats.Mp, realm));
                data.Cultivation.AddLevel(new LevelRow(lv, realm, tang, can));
            }

            data.Cultivation.AddKiepRealm("REALM_02");
            data.AddRealmDanDotPha("REALM_02", "PIL_TRUCCO");
            data.Cultivation.AddPhaChuong(new PhaChuongRow("REALM_01", "PIL_PHACHUONG_1", 9500, 9000, 800, 4000, 9000));
            data.Cultivation.AddPhaChuong(new PhaChuongRow("REALM_02", "PIL_PHACHUONG_2", 9000, 8500, 800, 4000, 9000));

            data.Kiep.AddRow(new KiepRow { DenRealm = "REALM_02", DanId = "PIL_TRUCCO", KBp = 1794, GBp = 1000, SoDot = 6, GiayChonThe = 15 });
            data.Kiep.AddEffect(new KiepEffectRow { Id = "EF_TK_01_1", Loai = "HEAL_MAXHP", MucTieu = "SELF", GiaTri = 800, MoTa = "Hồi 8% HP tối đa" });
            data.Kiep.AddCard(new KiepCardRow { Id = "TK_01", Kind = KiepCardKind.AnToan, TrongSo = 20, Effects = new[] { "EF_TK_01_1" }, Ten = "Hồi Nguyên" });

            data.AddAiProfile(new AiProfileDef
            {
                Id = "AI_T",
                Aggressive = false,
                DetectRange = 4f,
                AttackRange = 1.5f,
                SpeedBp = 9000,
                AttackCycleMs = 1500,
                PatrolRadius = 4f,
                IdleMinMs = 3000,
                IdleMaxMs = 8000,
                Leash = 10f,
                GiveUpMs = 8000,
                SwitchTargetBp = 11000,
                ReturnSpeedBp = 15000
            });
            data.AddMob(new MobDef("MOB_T", MapId, 1, "", "AI_T", 120, 10, 5, 10, 10000, "Quái thử", mobLtTb, "THUONG"));
            data.AddSpawn(new SpawnDef(MapId, "A", 15, 15, 2, "MOB_T", 1, 10, 0));

            data.Items.SetCurrencyMax(9_000_000_000L, 9_000_000_000L);
            data.Items.AddItem(new ItemRow { Id = "STN_CH_01", Ten = "Đá cường hóa cấp 1", Loai = "DA", StackMax = 999, Khoa = "KHONG" });
            data.Items.AddItem(new ItemRow { Id = "STN_CH_04", Ten = "Đá cường hóa cấp 4", Loai = "DA", StackMax = 999, Khoa = "KHONG" });
            data.Items.AddItem(new ItemRow { Id = "STN_CH_06", Ten = "Đá cường hóa cấp 6", Loai = "DA", StackMax = 999, Khoa = "KHONG" });
            data.Items.AddItem(new ItemRow { Id = "MAT_CUCPHAM_LT", Ten = "Cực phẩm linh thạch", Loai = "NGUYEN_LIEU", StackMax = 999, Khoa = "KHONG" });
            data.Items.AddItem(new ItemRow { Id = PlayerItems.ReviveTalismanId, Ten = "Hoàn Hồn Phù", Loai = "CHUC_NANG", StackMax = 99, Khoa = "KHONG" });
            data.Items.AddItem(new ItemRow { Id = "PIL_PHACHUONG_1", Ten = "Phá Chướng Đan cấp 1", Loai = "DAN", StackMax = 99, Khoa = "KHONG" });
            data.Items.AddItem(new ItemRow { Id = "PIL_TRUCCO", Ten = "Trúc Cơ Đan", Loai = "DAN", StackMax = 99, Khoa = "KHONG" });

            data.Items.AddEquipBase(new EquipBaseRow { Bac = 1, LevelThamChieu = 5, O = "VK", TenO = "Vũ khí", ChiSo = "atk", GiaTriPhamTrang = 40 });
            data.Items.AddEquipBase(new EquipBaseRow { Bac = 2, LevelThamChieu = 14, O = "VK", TenO = "Vũ khí", ChiSo = "atk", GiaTriPhamTrang = 110 });
            data.Items.AddEquipBase(new EquipBaseRow { Bac = 2, LevelThamChieu = 14, O = "AO", TenO = "Áo", ChiSo = "hp", GiaTriPhamTrang = 550 });
            data.Items.AddSubStat(new SubStatRow { Id = "ATK_PCT", Ten = "Công %", ORa = new[] { "VK" }, MaxBac1 = 300, MaxBac7 = 800, DonVi = "PCT_BP" });
            data.Items.SetSoDongTheoPham("PHAM:0;PHAP:1;LINH:2;BAO:3;TIEN:4");
            if (perfectQualityOnly)
            {
                data.Items.AddQualityWeight(new QualityWeightRow { DoTinh = ItemQuality.HoanMy, TrongSo = 100, Nhan = "HOAN_MY" });
            }
            else
            {
                data.Items.AddQualityWeight(new QualityWeightRow { DoTinh = 95, TrongSo = 100, Nhan = "" });
            }

            data.Items.AddEnhance(new EnhanceRow { Muc = 1, TiLeBp = 10000, DaCap = 1, CucPhamLinhThach = 0, PhiXBacCong1 = 50, ThatBai = "", TongTangChiSoPct = 4 });
            data.Items.AddEnhance(new EnhanceRow { Muc = 6, TiLeBp = 7000, DaCap = 4, CucPhamLinhThach = 0, PhiXBacCong1 = 800, ThatBai = "GIU", TongTangChiSoPct = 25 });
            data.Items.AddEnhance(new EnhanceRow { Muc = 9, TiLeBp = 4000, DaCap = 6, CucPhamLinhThach = 0, PhiXBacCong1 = 2000, ThatBai = "TUT_1", TongTangChiSoPct = 43 });
            data.Items.AddEnhanceTier(new EnhanceTierRow { Bac = 1, HeSoPhiX10 = 20 });
            data.Items.AddEnhanceTier(new EnhanceTierRow { Bac = 2, HeSoPhiX10 = 30 });
            data.Items.RebuildTables();

            data.Items.AddNpc(new NpcDef
            {
                Id = "NPC_012",
                MapId = MapId,
                X = UpgradeNpcCsvX,
                Y = UpgradeNpcCsvY,
                ChucNang = "UPGRADE",
                ShopId = "SHOP_LUYENKHI",
                Ten = "Âu Lão"
            });

            return data;
        }

        private static MapInstance CreateMap(StaticData data, string mapId)
        {
            data.TryGetMap(mapId, out MapDef def);
            return new MapInstance(def, 1, data, new XorShiftRandom(42));
        }

        private static PlayerEntity AddPlayer(StaticData data, MapInstance map, long playerId, string name, int level)
        {
            var record = new PlayerRecord { PlayerId = playerId, Name = name, Gender = "M", Level = level, MapId = map.Def.Id };
            var player = new PlayerEntity(new ClientSession(new TcpClient(), null), record) { Speed = 4f };
            PlayerProgress.ApplyLevelStats(data, player);
            player.Hp = player.HpMax;
            player.Mp = player.MpMax;
            map.Add(player);
            return player;
        }

        private static void MoveNextToUpgradeNpc(PlayerEntity player)
        {
            player.X = player.Map.Def.CsvToWorldX(UpgradeNpcCsvX) + 1f;
            player.Y = player.Map.Def.CsvToWorldY(UpgradeNpcCsvY);
        }

        private static ItemInstance CreateWeapon(long uid, int bac, int pham, int quality, int enhance)
        {
            return new ItemInstance
            {
                Uid = uid,
                ItemId = EquipCode.Make(bac, pham),
                Qty = 1,
                Loc = ItemLocation.Tui,
                EqSlot = "VK",
                Bac = bac,
                Pham = pham,
                Quality = quality,
                Enhance = enhance
            };
        }

        private static void DrainOutbox(ClientSession session)
        {
            var outbox = (Channel<byte[]>)_outboxField.GetValue(session);
            while (outbox.Reader.TryRead(out _))
            {
            }
        }

        private static List<T> ReadMessages<T>(ClientSession session, string expectedOp) where T : IMessage, new()
        {
            var result = new List<T>();
            var outbox = (Channel<byte[]>)_outboxField.GetValue(session);
            var reader = new FrameReader();
            while (outbox.Reader.TryRead(out byte[] raw))
            {
                reader.Append(raw, 0, raw.Length);
                while (reader.TryRead(out ByteBuffer frame))
                {
                    PacketHeader header = PacketHeader.Read(frame);
                    if (header.Op == expectedOp)
                    {
                        result.Add(PacketCodec.ReadBody<T>(frame));
                    }
                }
            }

            return result;
        }

        private sealed class FixedRandom : IRandom
        {
            private readonly int _fixedValue;

            public FixedRandom(int fixedValue)
            {
                _fixedValue = fixedValue;
            }

            public int NextInt(int minInclusive, int maxExclusive)
            {
                if (_fixedValue < minInclusive)
                {
                    return minInclusive;
                }

                return _fixedValue >= maxExclusive ? maxExclusive - 1 : _fixedValue;
            }

            public float NextFloat() => 0f;
        }
    }
}
