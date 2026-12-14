using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Server.Logging;
using Game.Shared.Item;
using MySqlConnector;

namespace Game.Server.Data
{
    /// <summary>Dữ liệu tĩnh vật phẩm, trang bị, rơi đồ, shop NPC, tiền tệ và danh sách NPC đọc từ MySQL.</summary>
    public sealed class ItemData
    {
        // Nguyên liệu map (ton_tai.csv: "viền phẩm Pháp", "bán NPC 2 LT"); item.csv chưa có dòng, stack theo nguyên liệu khác.
        private const string MaterialLoai = "NGUYEN_LIEU";
        private const int MaterialPham = 1;
        private const int MaterialStackMax = 999;
        private const long MaterialBanNpc = 2;

        private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>(StringComparer.Ordinal);
        private readonly Dictionary<string, ItemEffectRow> _itemEffects = new Dictionary<string, ItemEffectRow>(StringComparer.Ordinal);
        private readonly Dictionary<string, List<ShopRow>> _shops = new Dictionary<string, List<ShopRow>>(StringComparer.Ordinal);
        private readonly Dictionary<string, List<DropRow>> _dropPools = new Dictionary<string, List<DropRow>>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _dropMaps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<NpcDef>> _npcsByMap = new Dictionary<string, List<NpcDef>>(StringComparer.Ordinal);

        private readonly List<EquipBaseRow> _equipBases = new List<EquipBaseRow>();
        private readonly List<SubStatRow> _subStats = new List<SubStatRow>();
        private readonly List<QualityWeightRow> _qualityWeights = new List<QualityWeightRow>();
        private readonly List<EnhanceRow> _enhances = new List<EnhanceRow>();
        private readonly List<EnhanceTierRow> _enhanceTiers = new List<EnhanceTierRow>();
        private string _soDongTheoPham = "";
        private EquipTables _tables = new EquipTables(null, null, null, null, null, "");
        private bool _tablesDirty;

        public int ItemCount => _items.Count;
        public long LtMax { get; private set; }
        public long LtKhoaMax { get; private set; }

        public EquipTables Tables
        {
            get
            {
                if (_tablesDirty)
                {
                    RebuildTables();
                }

                return _tables;
            }
        }

        public void AddItem(ItemRow item)
        {
            if (item != null && !string.IsNullOrEmpty(item.Id))
            {
                _items[item.Id] = item;
            }
        }

        public void AddItemEffect(ItemEffectRow effect)
        {
            if (effect != null && !string.IsNullOrEmpty(effect.ItemId))
            {
                _itemEffects[effect.ItemId] = effect;
            }
        }

        public void AddEquipBase(EquipBaseRow row)
        {
            if (row != null)
            {
                _equipBases.Add(row);
                _tablesDirty = true;
            }
        }

        public void AddSubStat(SubStatRow row)
        {
            if (row != null)
            {
                _subStats.Add(row);
                _tablesDirty = true;
            }
        }

        public void AddQualityWeight(QualityWeightRow row)
        {
            if (row != null)
            {
                _qualityWeights.Add(row);
                _tablesDirty = true;
            }
        }

        public void AddEnhance(EnhanceRow row)
        {
            if (row != null)
            {
                _enhances.Add(row);
                _tablesDirty = true;
            }
        }

        public void AddEnhanceTier(EnhanceTierRow row)
        {
            if (row != null)
            {
                _enhanceTiers.Add(row);
                _tablesDirty = true;
            }
        }

        public void SetSoDongTheoPham(string value)
        {
            _soDongTheoPham = value ?? "";
            _tablesDirty = true;
        }

        public void RebuildTables()
        {
            _tables = new EquipTables(_equipBases, _subStats, _qualityWeights, _enhances, _enhanceTiers, _soDongTheoPham);
            _tablesDirty = false;
        }

        public void AddDropRow(DropRow row)
        {
            if (row == null || string.IsNullOrEmpty(row.PoolId))
            {
                return;
            }

            if (!_dropPools.TryGetValue(row.PoolId, out List<DropRow> list))
            {
                list = new List<DropRow>();
                _dropPools[row.PoolId] = list;
            }

            list.Add(row);
        }

        public void AddDropMap(string mapId, string loaiQuai, string poolId)
        {
            if (!string.IsNullOrEmpty(mapId) && !string.IsNullOrEmpty(loaiQuai) && !string.IsNullOrEmpty(poolId))
            {
                _dropMaps[MakeDropMapKey(mapId, loaiQuai)] = poolId;
            }
        }

        public void AddShopRow(ShopRow row)
        {
            if (row == null || string.IsNullOrEmpty(row.ShopId))
            {
                return;
            }

            if (!_shops.TryGetValue(row.ShopId, out List<ShopRow> list))
            {
                list = new List<ShopRow>();
                _shops[row.ShopId] = list;
            }

            list.Add(row);
        }

        public void SetCurrencyMax(long ltMax, long ltKhoaMax)
        {
            LtMax = ltMax;
            LtKhoaMax = ltKhoaMax;
        }

        public void AddNpc(NpcDef npc)
        {
            if (npc == null || string.IsNullOrEmpty(npc.MapId))
            {
                return;
            }

            if (!_npcsByMap.TryGetValue(npc.MapId, out List<NpcDef> list))
            {
                list = new List<NpcDef>();
                _npcsByMap[npc.MapId] = list;
            }

            list.Add(npc);
        }

        public bool TryGetItem(string itemId, out ItemRow item)
            => _items.TryGetValue(itemId ?? "", out item);

        public bool TryGetItemEffect(string itemId, out ItemEffectRow effect)
            => _itemEffects.TryGetValue(itemId ?? "", out effect);

        public IReadOnlyList<ShopRow> ShopRows(string shopId)
            => _shops.TryGetValue(shopId ?? "", out List<ShopRow> list) ? list : Array.Empty<ShopRow>();

        public IReadOnlyList<DropRow> DropRows(string poolId)
            => _dropPools.TryGetValue(poolId ?? "", out List<DropRow> list) ? list : Array.Empty<DropRow>();

        public bool TryGetDropPool(string mapId, string loaiQuai, out string poolId)
            => _dropMaps.TryGetValue(MakeDropMapKey(mapId ?? "", loaiQuai ?? ""), out poolId);

        public IReadOnlyList<NpcDef> NpcsOf(string mapId)
            => _npcsByMap.TryGetValue(mapId ?? "", out List<NpcDef> list) ? list : Array.Empty<NpcDef>();

        public async Task LoadAsync(MySqlConnection connection)
        {
            const string itemSql =
                "SELECT item_id, ten, loai, pham, canh_gioi_yc, phai_yc, stack_max, khoa, ban_npc, vut_duoc, kieu_han, icon FROM item";
            await using (var cmd = new MySqlCommand(itemSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddItem(new ItemRow
                    {
                        Id = ReadString(reader, 0),
                        Ten = ReadString(reader, 1),
                        Loai = ReadString(reader, 2),
                        Pham = ReadInt(reader, 3),
                        CanhGioiYc = ReadInt(reader, 4),
                        PhaiYc = ReadString(reader, 5),
                        StackMax = ReadInt(reader, 6),
                        Khoa = ReadString(reader, 7),
                        BanNpc = ReadLong(reader, 8),
                        VutDuoc = ReadInt(reader, 9) != 0,
                        KieuHan = ReadString(reader, 10),
                        Icon = ReadString(reader, 11)
                    });
                }
            }

            // Nguyên liệu map MAT_001–025 chỉ có ở material.csv, chưa có dòng item.csv (TU_QUYET 14/12 M4).
            const string materialSql = "SELECT mat_id, ten FROM material";
            await using (var cmd = new MySqlCommand(materialSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    string matId = ReadString(reader, 0);
                    if (!_items.ContainsKey(matId))
                    {
                        AddItem(MaterialItem(matId, ReadString(reader, 1)));
                    }
                }
            }

            const string equipBaseSql =
                "SELECT bac_do, level_tham_chieu, o, ten_o, chi_so, gia_tri_pham_trang FROM equip_base ORDER BY _row";
            await using (var cmd = new MySqlCommand(equipBaseSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddEquipBase(new EquipBaseRow
                    {
                        Bac = ReadInt(reader, 0),
                        LevelThamChieu = ReadInt(reader, 1),
                        O = ReadString(reader, 2),
                        TenO = ReadString(reader, 3),
                        ChiSo = ReadString(reader, 4),
                        GiaTriPhamTrang = ReadLong(reader, 5)
                    });
                }
            }

            const string subStatSql =
                "SELECT dong_id, ten, o_ra, max_bac1, max_bac7, don_vi, chi_pve FROM dong_phu";
            await using (var cmd = new MySqlCommand(subStatSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddSubStat(new SubStatRow
                    {
                        Id = ReadString(reader, 0),
                        Ten = ReadString(reader, 1),
                        ORa = SplitList(ReadString(reader, 2)),
                        MaxBac1 = ReadInt(reader, 3),
                        MaxBac7 = ReadInt(reader, 4),
                        DonVi = ReadString(reader, 5),
                        ChiPve = ReadInt(reader, 6) != 0
                    });
                }
            }

            const string subRuleSql = "SELECT gia_tri FROM dong_phu_luat WHERE khoa = 'so_dong_theo_pham'";
            await using (var cmd = new MySqlCommand(subRuleSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    SetSoDongTheoPham(ReadString(reader, 0));
                }
            }

            const string qualitySql = "SELECT do_tinh, trong_so, nhan FROM do_tinh_luat ORDER BY do_tinh";
            await using (var cmd = new MySqlCommand(qualitySql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddQualityWeight(new QualityWeightRow
                    {
                        DoTinh = ReadInt(reader, 0),
                        TrongSo = ReadInt(reader, 1),
                        Nhan = ReadString(reader, 2)
                    });
                }
            }

            const string enhanceSql =
                "SELECT muc, ti_le_bp, da_cap, cuc_pham_linh_thach, phi_x_bac_cong_1, that_bai, tong_tang_chi_so_pct " +
                "FROM cuong_hoa ORDER BY muc";
            await using (var cmd = new MySqlCommand(enhanceSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddEnhance(new EnhanceRow
                    {
                        Muc = ReadInt(reader, 0),
                        TiLeBp = ReadInt(reader, 1),
                        DaCap = ReadInt(reader, 2),
                        CucPhamLinhThach = ReadInt(reader, 3),
                        PhiXBacCong1 = ReadLong(reader, 4),
                        ThatBai = ReadString(reader, 5),
                        TongTangChiSoPct = ReadInt(reader, 6)
                    });
                }
            }

            const string enhanceTierSql = "SELECT bac, he_so_phi_x10 FROM cuong_hoa_bac ORDER BY bac";
            await using (var cmd = new MySqlCommand(enhanceTierSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddEnhanceTier(new EnhanceTierRow
                    {
                        Bac = ReadInt(reader, 0),
                        HeSoPhiX10 = ReadInt(reader, 1)
                    });
                }
            }

            RebuildTables();

            const string dropPoolSql =
                "SELECT pool_id, item_id, ti_le_bp, sl_min, sl_max, dieu_kien FROM drop_pool ORDER BY _row";
            var unknownDropItems = new SortedSet<string>(StringComparer.Ordinal);
            await using (var cmd = new MySqlCommand(dropPoolSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    string dropItemId = ReadString(reader, 1);
                    if (!dropItemId.StartsWith("EQ_", StringComparison.Ordinal) && !dropItemId.StartsWith("CUR_", StringComparison.Ordinal)
                        && !_items.ContainsKey(dropItemId))
                    {
                        // Mã chưa có trong item hoặc material: bỏ qua để không rơi đồ không nhặt được (TU_QUYET 14/12 M3).
                        unknownDropItems.Add(dropItemId);
                        continue;
                    }

                    AddDropRow(new DropRow
                    {
                        PoolId = ReadString(reader, 0),
                        ItemId = dropItemId,
                        TiLeBp = ReadInt(reader, 2),
                        SlMin = ReadInt(reader, 3),
                        SlMax = ReadInt(reader, 4),
                        DieuKien = ReadString(reader, 5)
                    });
                }
            }

            if (unknownDropItems.Count > 0)
            {
                ServerLog.Warn("DU_LIEU", $"drop_pool bỏ qua {unknownDropItems.Count} mã không có trong item: {string.Join(", ", unknownDropItems)}");
            }

            const string dropMapSql = "SELECT map_id, loai_quai, pool_id FROM drop_map";
            await using (var cmd = new MySqlCommand(dropMapSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddDropMap(ReadString(reader, 0), ReadString(reader, 1), ReadString(reader, 2));
                }
            }

            const string shopSql =
                "SELECT shop_id, item_id, gia, tien_te, canh_gioi_yc, gioi_han, so_luong_gioi_han FROM shop ORDER BY _row";
            await using (var cmd = new MySqlCommand(shopSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddShopRow(new ShopRow
                    {
                        ShopId = ReadString(reader, 0),
                        ItemId = ReadString(reader, 1),
                        Gia = ReadLong(reader, 2),
                        TienTe = ReadString(reader, 3),
                        CanhGioiYc = ReadInt(reader, 4),
                        GioiHan = ReadString(reader, 5),
                        SoLuongGioiHan = ReadInt(reader, 6)
                    });
                }
            }

            const string itemEffectSql = "SELECT item_id, effects, hoi_chieu_ms, nhom_hoi_chieu FROM item_effect";
            await using (var cmd = new MySqlCommand(itemEffectSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddItemEffect(new ItemEffectRow
                    {
                        ItemId = ReadString(reader, 0),
                        Effects = SplitList(ReadString(reader, 1)),
                        HoiChieuMs = ReadInt(reader, 2),
                        NhomHoiChieu = ReadString(reader, 3)
                    });
                }
            }

            const string currencySql = "SELECT cur_id, toi_da FROM currency WHERE cur_id IN ('CUR_LT', 'CUR_LT_KHOA')";
            await using (var cmd = new MySqlCommand(currencySql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                long ltMax = LtMax;
                long ltKhoaMax = LtKhoaMax;
                while (await reader.ReadAsync())
                {
                    string curId = ReadString(reader, 0);
                    long cap = ReadLong(reader, 1);
                    if (string.Equals(curId, "CUR_LT", StringComparison.Ordinal))
                    {
                        ltMax = cap;
                    }
                    else if (string.Equals(curId, "CUR_LT_KHOA", StringComparison.Ordinal))
                    {
                        ltKhoaMax = cap;
                    }
                }

                SetCurrencyMax(ltMax, ltKhoaMax);
            }

            const string npcSql = "SELECT npc_id, map_id, x, y, chuc_nang, tham_chieu, _ten FROM npc ORDER BY npc_id";
            await using (var cmd = new MySqlCommand(npcSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddNpc(new NpcDef
                    {
                        Id = ReadString(reader, 0),
                        MapId = ReadString(reader, 1),
                        X = ReadInt(reader, 2),
                        Y = ReadInt(reader, 3),
                        ChucNang = ReadString(reader, 4),
                        ShopId = ReadString(reader, 5),
                        Ten = ReadString(reader, 6)
                    });
                }
            }
        }

        private static string MakeDropMapKey(string mapId, string loaiQuai)
            => $"{mapId}|{loaiQuai}";

        /// <summary>Dòng item cho nguyên liệu map: phẩm Pháp, bán NPC 2 LT, cộng dồn, giao dịch được (ton_tai.csv mục MAT_*).</summary>
        public static ItemRow MaterialItem(string matId, string ten)
        {
            return new ItemRow
            {
                Id = matId,
                Ten = ten,
                Loai = MaterialLoai,
                Pham = MaterialPham,
                CanhGioiYc = 0,
                PhaiYc = "",
                StackMax = MaterialStackMax,
                Khoa = "KHONG",
                BanNpc = MaterialBanNpc,
                VutDuoc = true,
                KieuHan = "VINH_VIEN",
                Icon = $"ICO_{matId}"
            };
        }

        private static string ReadString(MySqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? "" : Convert.ToString(reader.GetValue(ordinal)) ?? "";

        private static int ReadInt(MySqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader.GetValue(ordinal));

        private static long ReadLong(MySqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? 0L : Convert.ToInt64(reader.GetValue(ordinal));

        private static string[] SplitList(string text)
            => string.IsNullOrEmpty(text)
                ? Array.Empty<string>()
                : text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
