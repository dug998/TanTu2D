using System.Net.Sockets;
using Game.Server.Data;
using Game.Server.Db;
using Game.Server.Gm;
using Game.Server.Net;
using Game.Server.Rng;
using Game.Server.World;
using Game.Shared.Item;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Random;
using Game.Shared.Skill;
using Xunit;

namespace Game.Tests
{
    /// <summary>M3-G3: hành trang, trang bị, dùng đan, mở rộng túi, shop NPC, bán NPC, linh thạch và GM.</summary>
    public class ItemServerTests
    {
        private const string ShopTapHoa = "SHOP_TAPHOA";
        private const int ShopNpcCsvX = 8;
        private const int ShopNpcCsvY = 18;

        [Fact]
        public void Equip_AddsAtkToStats_AndUpdatesEntityViewWeapon()
        {
            StaticData data = CreateItemData();
            PlayerEntity player = CreatePlayerOnMap(data, level: 5);
            long baseAtk = player.Stats.Atk;

            // Vũ khí bậc 1 (gốc 40), phẩm 2 (Linh = 1,20), độ tinh 100 → +48 Công.
            var weapon = new ItemInstance
            {
                Uid = 101,
                ItemId = EquipCode.Make(1, 2),
                Qty = 1,
                Loc = ItemLocation.Tui,
                EqSlot = "VK",
                Bac = 1,
                Pham = 2,
                Quality = 100,
                Enhance = 0
            };
            Assert.True(player.Bag.AddInstance(weapon, null));

            string err = PlayerItems.Equip(data, player, weapon.Uid, nowMs: 1000);

            Assert.Null(err);
            Assert.Equal(ItemLocation.Mac, weapon.Loc);
            Assert.Equal(48L, player.Equip.Atk);
            Assert.Equal(baseAtk + 48L, player.Stats.Atk);
            Assert.True(player.ItemsDirty);

            EntityView view = player.ToView();
            Assert.Equal((byte)0, view.WeaponEnhance);
            Assert.Equal((byte)2, view.WeaponPham);

            // Cường hóa +5 (+20%): 48 × 120 / 100 = 57 Công.
            weapon.Enhance = 5;
            PlayerItems.RefreshStatsAfterEquipChange(data, player, nowMs: 2000);
            Assert.Equal(baseAtk + 57L, player.Stats.Atk);
            Assert.Equal((byte)5, player.ToView().WeaponEnhance);
        }

        [Fact]
        public void Equip_RejectsHigherTierThanPlayerRealm()
        {
            StaticData data = CreateItemData();
            // Cấp 5 = REALM_01 (RealmIndex = 1); trang bị bậc 2 cần Trúc Cơ (RealmIndex >= 2).
            PlayerEntity player = CreatePlayerOnMap(data, level: 5);
            var tier2Weapon = new ItemInstance
            {
                Uid = 102,
                ItemId = EquipCode.Make(2, 0),
                Qty = 1,
                Loc = ItemLocation.Tui,
                EqSlot = "VK",
                Bac = 2,
                Pham = 0,
                Quality = 95
            };
            Assert.True(player.Bag.AddInstance(tier2Weapon, null));

            string err = PlayerItems.Equip(data, player, tier2Weapon.Uid, nowMs: 1000);

            Assert.Equal(ErrorCode.CanhGioiThap, err);
            Assert.Equal(ItemLocation.Tui, tier2Weapon.Loc);
            Assert.Null(player.Bag.EquippedAt("VK"));
        }

        [Fact]
        public void Unequip_RejectsWhenBagIsFull()
        {
            StaticData data = CreateItemData();
            PlayerEntity player = CreatePlayerOnMap(data, level: 5);
            player.Bag = new Inventory(1);

            var weapon = new ItemInstance
            {
                Uid = 103,
                ItemId = EquipCode.Make(1, 0),
                Qty = 1,
                Loc = ItemLocation.Tui,
                EqSlot = "VK",
                Bac = 1,
                Pham = 0,
                Quality = 92
            };
            Assert.True(player.Bag.AddInstance(weapon, null));
            Assert.Null(PlayerItems.Equip(data, player, weapon.Uid, nowMs: 1000));

            // Lấp đầy ô túi duy nhất.
            Assert.True(PlayerItems.GiveItem(data, player, "PIL_HP_1", 1, "TEST"));
            Assert.Equal(0, player.Bag.FreeSlots);

            string err = PlayerItems.Unequip(data, player, "VK", nowMs: 2000);

            Assert.Equal(ErrorCode.TuiDay, err);
            Assert.Same(weapon, player.Bag.EquippedAt("VK"));
        }

        [Fact]
        public void UseItem_PilHp1_Heals300AndBlocksSecondUseWithin10Seconds()
        {
            StaticData data = CreateItemData();
            PlayerEntity player = CreatePlayerOnMap(data, level: 10);
            Assert.True(PlayerItems.GiveItem(data, player, "PIL_HP_1", 3, "TEST"));
            ItemInstance potion = player.Bag.Items[0];

            player.Hp = 100;
            string firstErr = PlayerItems.UseItem(data, player, potion.Uid, qty: 2, nowMs: 5000, out ItemUseOk ok);

            Assert.Null(firstErr);
            Assert.NotNull(ok);
            Assert.Equal(10000, ok.CdMs);
            Assert.Equal(400L, player.Hp);
            // Thuốc chỉ tiêu hao 1 mỗi lần dù qty truyền lên là 2.
            Assert.Equal(2, player.Bag.CountOf("PIL_HP_1"));

            // Dùng lại sau 5 giây (< 10 giây) → DANG_HOI_CHIEU, không trừ thuốc.
            string secondErr = PlayerItems.UseItem(data, player, potion.Uid, qty: 1, nowMs: 10000, out _);
            Assert.Equal(ErrorCode.DangHoiChieu, secondErr);
            Assert.Equal(400L, player.Hp);
            Assert.Equal(2, player.Bag.CountOf("PIL_HP_1"));

            // Đủ 10 giây (nowMs = 15000) → dùng lại được.
            string thirdErr = PlayerItems.UseItem(data, player, potion.Uid, qty: 1, nowMs: 15000, out _);
            Assert.Null(thirdErr);
            Assert.Equal(700L, player.Hp);
            Assert.Equal(1, player.Bag.CountOf("PIL_HP_1"));
        }

        [Fact]
        public void ShopBuy_SpendsLockedLinhThachFirst()
        {
            StaticData data = CreateItemData();
            PlayerEntity player = CreatePlayerOnMap(data, level: 5);
            MoveNextToShopNpc(player);
            player.Lt = 100L;
            player.LtKhoa = 50L;

            // Mua 4 viên PIL_HP_1 giá 20 LT/viên = 80 LT → trừ hết 50 LT khóa trước, còn lại 30 trừ LT thường.
            var req = new ShopBuyReq { ShopId = ShopTapHoa, ItemId = "PIL_HP_1", Qty = 4, ExpectedPrice = 20 };
            string err = PlayerItems.BuyFromShop(data, player, req, nowMs: 1_700_000_000_000L, out ShopBuyOk ok);

            Assert.Null(err);
            Assert.NotNull(ok);
            Assert.Equal(80L, ok.Paid);
            Assert.Equal((short)-1, ok.Remain);
            Assert.Equal(0L, player.LtKhoa);
            Assert.Equal(70L, player.Lt);
            Assert.Equal(4, player.Bag.CountOf("PIL_HP_1"));
        }

        [Fact]
        public void ShopBuy_ExceedingDailyLimit_ReturnsHetGioiHan_AndResetsNextDay()
        {
            StaticData data = CreateItemData();
            PlayerEntity player = CreatePlayerOnMap(data, level: 5);
            MoveNextToShopNpc(player);
            player.Lt = 100_000L;

            // STN_CH_01 giới hạn 20/ngày, giá 150 LT.
            long day1Ms = 1_700_000_000_000L;
            var buy20 = new ShopBuyReq { ShopId = ShopTapHoa, ItemId = "STN_CH_01", Qty = 20, ExpectedPrice = 150 };
            Assert.Null(PlayerItems.BuyFromShop(data, player, buy20, day1Ms, out ShopBuyOk ok1));
            Assert.Equal((short)0, ok1.Remain);

            var buy1More = new ShopBuyReq { ShopId = ShopTapHoa, ItemId = "STN_CH_01", Qty = 1, ExpectedPrice = 150 };
            Assert.Equal(ErrorCode.HetGioiHan, PlayerItems.BuyFromShop(data, player, buy1More, day1Ms, out _));
            Assert.Equal(20, player.Bag.CountOf("STN_CH_01"));

            // Sang ngày hôm sau (+24 giờ) → giới hạn reset, mua tiếp được.
            long day2Ms = day1Ms + 24L * 3600L * 1000L;
            Assert.Null(PlayerItems.BuyFromShop(data, player, buy1More, day2Ms, out ShopBuyOk ok2));
            Assert.Equal((short)19, ok2.Remain);
            Assert.Equal(21, player.Bag.CountOf("STN_CH_01"));
        }

        [Fact]
        public void ShopBuy_MismatchedExpectedPrice_ReturnsGiaDoi()
        {
            StaticData data = CreateItemData();
            PlayerEntity player = CreatePlayerOnMap(data, level: 5);
            MoveNextToShopNpc(player);
            player.Lt = 1000L;

            var req = new ShopBuyReq { ShopId = ShopTapHoa, ItemId = "PIL_HP_1", Qty = 1, ExpectedPrice = 19 };
            string err = PlayerItems.BuyFromShop(data, player, req, nowMs: 1000, out _);

            Assert.Equal(ErrorCode.GiaDoi, err);
            Assert.Equal(1000L, player.Lt);
            Assert.Equal(0, player.Bag.CountOf("PIL_HP_1"));
        }

        [Fact]
        public void NpcSell_AddsLinhThachAndRemovesItem_AndRejectsUnsellableAtomically()
        {
            StaticData data = CreateItemData();
            PlayerEntity player = CreatePlayerOnMap(data, level: 5);
            MoveNextToShopNpc(player);

            Assert.True(PlayerItems.GiveItem(data, player, "PIL_HP_1", 10, "TEST")); // ban_npc = 5 → 50 LT
            Assert.True(PlayerItems.GiveItem(data, player, "ITM_MORONG_TUI", 1, "TEST")); // ban_npc = 0
            long potionUid = player.Bag.Items[0].Uid;
            long unsellableUid = player.Bag.Items[1].Uid;

            // Kèm 1 món không bán được → hủy cả lệnh, không bán dở.
            string badErr = PlayerItems.SellToNpc(data, player, new[] { potionUid, unsellableUid }, out _);
            Assert.Equal(ErrorCode.KhongBanDuoc, badErr);
            Assert.Equal(10, player.Bag.CountOf("PIL_HP_1"));
            Assert.Equal(0L, player.Lt);

            // Bán riêng thuốc → nhận 50 LT và gỡ món khỏi túi.
            string okErr = PlayerItems.SellToNpc(data, player, new[] { potionUid }, out NpcSellOk ok);
            Assert.Null(okErr);
            Assert.NotNull(ok);
            Assert.Equal(1, ok.Count);
            Assert.Equal(50L, ok.Gained);
            Assert.Equal(50L, player.Lt);
            Assert.Null(player.Bag.Find(potionUid));
            Assert.Equal(0, player.Bag.CountOf("PIL_HP_1"));
        }

        [Fact]
        public void GiveItem_DynamicEquipCode_GeneratesQualityBetween90And100()
        {
            StaticData data = CreateItemData();
            PlayerEntity player = CreatePlayerOnMap(data, level: 5);
            var rng = new XorShiftRandom(12345);
            var uids = new ItemUidSource(500);

            for (int i = 0; i < 20; i++)
            {
                Assert.True(PlayerItems.GiveItem(data, player, "EQ_T1_PHAM3", 1, "DROP", rng, uids));
            }

            Assert.Equal(20, player.Bag.Items.Count);
            for (int i = 0; i < player.Bag.Items.Count; i++)
            {
                ItemInstance eq = player.Bag.Items[i];
                Assert.True(eq.Uid > 500L);
                Assert.True(eq.IsEquip);
                Assert.Equal(1, eq.Bac);
                Assert.Equal(3, eq.Pham);
                Assert.InRange(eq.Quality, 90, 100);
                Assert.True(EquipSlots.IsValid(eq.EqSlot));
            }
        }

        [Fact]
        public void UseItem_ExpandBag_IncreasesBy6UpTo120_ThenReturnsDaToiDa()
        {
            StaticData data = CreateItemData();
            PlayerEntity player = CreatePlayerOnMap(data, level: 5);
            Assert.True(PlayerItems.GiveItem(data, player, "ITM_MORONG_TUI", 2, "TEST"));
            long uid = player.Bag.Items[0].Uid;

            Assert.Equal(30, player.Bag.Capacity);
            Assert.Null(PlayerItems.UseItem(data, player, uid, qty: 1, nowMs: 1000, out _));
            Assert.Equal(36, player.Bag.Capacity);

            // Khi đã đạt tối đa 120 ô → DA_TOI_DA.
            player.Bag = PlayerItems.BuildInventory(PlayerItems.BagMaxCapacity, player.Bag.Items);
            Assert.Equal(ErrorCode.DaToiDa, PlayerItems.UseItem(data, player, uid, qty: 1, nowMs: 2000, out _));
        }

        [Fact]
        public void ShopOpen_ChecksNpcRangeAndFiltersCurLtOnly()
        {
            StaticData data = CreateItemData();
            PlayerEntity player = CreatePlayerOnMap(data, level: 5);

            // Đứng xa NPC → XA_NPC.
            player.X = 35f;
            player.Y = 25f;
            Assert.Equal(ErrorCode.XaNpc, PlayerItems.OpenShop(data, player, ShopTapHoa, nowMs: 1000, out _));

            // Đứng cạnh NPC → chỉ trả các dòng CUR_LT, bỏ dòng CUR_LN.
            MoveNextToShopNpc(player);
            Assert.Null(PlayerItems.OpenShop(data, player, ShopTapHoa, nowMs: 1000, out ShopList list));
            Assert.Equal(ShopTapHoa, list.ShopId);
            Assert.Equal(2, list.Entries.Length);
            Assert.Equal("PIL_HP_1", list.Entries[0].ItemId);
            Assert.Equal((short)-1, list.Entries[0].Remain);
            Assert.Equal("STN_CH_01", list.Entries[1].ItemId);
            Assert.Equal((short)20, list.Entries[1].Remain);
        }

        [Fact]
        public void GmCommands_GiveAndLt_WorkForNormalItemsAndFixedSlotEquips()
        {
            StaticData data = CreateItemData();
            var world = new GameWorld(data, null, new RngService(7), 30, new ItemUidSource(1000));
            var gm = new GmCommandHandler(world);
            var session = new ClientSession(new TcpClient(), null);
            var record = new PlayerRecord { PlayerId = 77, Name = "ThửĐồ", Gender = "M", Level = 5, MapId = LevelUpTests.MapId, X = 5, Y = 5 };
            world.Join(session, record, 1, LevelUpTests.MapId, 5, 5);
            Assert.True(world.TryGetPlayer(77, out PlayerEntity player));

            gm.Run(null, "/give ThửĐồ EQ_T1_PHAM3_VK");
            Assert.Single(player.Bag.Items);
            ItemInstance eq = player.Bag.Items[0];
            Assert.Equal("VK", eq.EqSlot);
            Assert.Equal(1, eq.Bac);
            Assert.Equal(3, eq.Pham);
            Assert.InRange(eq.Quality, 90, 100);

            gm.Run(null, "/lt ThửĐồ 5000");
            Assert.Equal(5000L, player.Lt);
        }

        private static StaticData CreateItemData()
        {
            StaticData data = LevelUpTests.CreateData();
            data.Items.SetCurrencyMax(9_000_000_000L, 9_000_000_000L);

            data.Items.AddItem(new ItemRow
            {
                Id = "PIL_HP_1",
                Ten = "Hồi Huyết Đan cấp 1",
                Loai = "DAN",
                Pham = 0,
                CanhGioiYc = 0,
                StackMax = 999,
                Khoa = "KHONG",
                BanNpc = 5,
                VutDuoc = true
            });
            data.Items.AddItem(new ItemRow
            {
                Id = "STN_CH_01",
                Ten = "Đá cường hóa cấp 1",
                Loai = "DA",
                Pham = 0,
                CanhGioiYc = 0,
                StackMax = 999,
                Khoa = "KHONG",
                BanNpc = 10,
                VutDuoc = true
            });
            data.Items.AddItem(new ItemRow
            {
                Id = "ITM_MORONG_TUI",
                Ten = "Càn Khôn Đại",
                Loai = "CHUC_NANG",
                Pham = 2,
                CanhGioiYc = 0,
                StackMax = 99,
                Khoa = "KHI_DUNG",
                BanNpc = 0,
                VutDuoc = true
            });

            data.Items.AddItemEffect(new ItemEffectRow
            {
                ItemId = "PIL_HP_1",
                Effects = new[] { "EF_PIL_HP_1" },
                HoiChieuMs = 10000,
                NhomHoiChieu = "THUOC_HP"
            });
            data.Skills.AddEffect(new SkillEffectRow
            {
                Id = "EF_PIL_HP_1",
                Loai = "HEAL_FLAT",
                MucTieu = "SELF",
                GiaTriLv1 = 300,
                GiaTriLv10 = 300
            });

            data.Items.AddEquipBase(new EquipBaseRow { Bac = 1, LevelThamChieu = 5, O = "VK", TenO = "Vũ khí", ChiSo = "atk", GiaTriPhamTrang = 40 });
            data.Items.AddEquipBase(new EquipBaseRow { Bac = 2, LevelThamChieu = 14, O = "VK", TenO = "Vũ khí", ChiSo = "atk", GiaTriPhamTrang = 110 });
            data.Items.AddSubStat(new SubStatRow { Id = "ATK_PCT", Ten = "Công %", ORa = new[] { "VK", "HU", "NH", "DC" }, MaxBac1 = 300, MaxBac7 = 800, DonVi = "PCT_BP" });
            data.Items.AddSubStat(new SubStatRow { Id = "CRIT", Ten = "Bạo kích", ORa = new[] { "VK", "DC", "NH", "HU" }, MaxBac1 = 150, MaxBac7 = 400, DonVi = "PCT_BP" });
            data.Items.AddSubStat(new SubStatRow { Id = "PEN", Ten = "Xuyên thủ", ORa = new[] { "VK", "NH" }, MaxBac1 = 150, MaxBac7 = 500, DonVi = "PCT_BP" });
            data.Items.SetSoDongTheoPham("PHAM:0;PHAP:1;LINH:2;BAO:3;TIEN:4");
            for (int q = 90; q <= 100; q++)
            {
                data.Items.AddQualityWeight(new QualityWeightRow { DoTinh = q, TrongSo = 100, Nhan = q == 100 ? "HOAN_MY" : "" });
            }

            data.Items.AddEnhance(new EnhanceRow { Muc = 5, TiLeBp = 10000, DaCap = 3, PhiXBacCong1 = 500, TongTangChiSoPct = 20 });
            data.Items.AddEnhanceTier(new EnhanceTierRow { Bac = 1, HeSoPhiX10 = 10 });
            data.Items.RebuildTables();

            data.Items.AddShopRow(new ShopRow { ShopId = ShopTapHoa, ItemId = "PIL_HP_1", Gia = 20, TienTe = "CUR_LT", CanhGioiYc = 0, GioiHan = "KHONG", SoLuongGioiHan = 0 });
            data.Items.AddShopRow(new ShopRow { ShopId = ShopTapHoa, ItemId = "STN_CH_01", Gia = 150, TienTe = "CUR_LT", CanhGioiYc = 0, GioiHan = "NGAY", SoLuongGioiHan = 20 });
            data.Items.AddShopRow(new ShopRow { ShopId = ShopTapHoa, ItemId = "ITM_MORONG_TUI", Gia = 50, TienTe = "CUR_LN", CanhGioiYc = 0, GioiHan = "KHONG", SoLuongGioiHan = 0 });

            data.Items.AddNpc(new NpcDef
            {
                Id = "NPC_011",
                MapId = LevelUpTests.MapId,
                X = ShopNpcCsvX,
                Y = ShopNpcCsvY,
                ChucNang = "SHOP",
                ShopId = ShopTapHoa,
                Ten = "Chưởng quỹ Hồ"
            });

            return data;
        }

        private static PlayerEntity CreatePlayerOnMap(StaticData data, int level)
        {
            data.TryGetMap(LevelUpTests.MapId, out MapDef mapDef);
            var map = new MapInstance(mapDef, 1, data, new XorShiftRandom(7));
            return LevelUpTests.AddPlayer(data, map, level);
        }

        private static void MoveNextToShopNpc(PlayerEntity player)
        {
            player.X = player.Map.Def.CsvToWorldX(ShopNpcCsvX) + 1f;
            player.Y = player.Map.Def.CsvToWorldY(ShopNpcCsvY);
        }
    }
}
