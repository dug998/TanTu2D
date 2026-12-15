using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Game.Shared.Item;
using Game.Shared.Net;
using MySqlConnector;

namespace Game.Server.Db
{
    /// <summary>
    /// Đọc/ghi bảng account, player (docs/gdd/sql/player_schema.sql). Server là nơi duy nhất ghi.
    /// Mỗi lệnh mở kết nối từ pool; gọi được từ mọi luồng.
    /// </summary>
    public sealed partial class PlayerStore
    {
        private const int DuplicateKeyError = 1062;
        private const string PlayerColumns = "player_id, account_id, ten, gioi, sect_id, level, tu_vi, map_id, x, y, hp, mp, online_cuoi, toc_mau, tich_tru, pha_chuong_tich_luy_bp, kiep_that_bai, tui_o";
        private const string CurrencyLt = "CUR_LT";
        private const string CurrencyLtKhoa = "CUR_LT_KHOA";

        private readonly string _connectionString;

        public PlayerStore(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>Đọc item_uid lớn nhất hiện có trong bảng player_item để khởi tạo <see cref="ItemUidSource"/>.</summary>
        public async Task<long> LoadMaxItemUidAsync()
        {
            await using MySqlConnection connection = await OpenAsync();
            await using var cmd = new MySqlCommand("SELECT COALESCE(MAX(item_uid), 0) FROM player_item", connection);
            return Convert.ToInt64(await cmd.ExecuteScalarAsync());
        }

        /// <summary>Cập nhật số lượng đã mua theo kỳ cho một mặt hàng shop có giới hạn.</summary>
        public async Task UpsertShopLimitAsync(long playerId, string shopId, string itemId, long ky, int daMua)
        {
            await using MySqlConnection connection = await OpenAsync();
            await using var cmd = new MySqlCommand(
                "INSERT INTO player_shop_limit (player_id, shop_id, item_id, ky, da_mua) VALUES (@p, @sh, @it, @ky, @dm) " +
                "ON DUPLICATE KEY UPDATE ky = VALUES(ky), da_mua = VALUES(da_mua)", connection);
            cmd.Parameters.AddWithValue("@p", playerId);
            cmd.Parameters.AddWithValue("@sh", shopId);
            cmd.Parameters.AddWithValue("@it", itemId);
            cmd.Parameters.AddWithValue("@ky", ky);
            cmd.Parameters.AddWithValue("@dm", daMua);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<AccountRecord> FindAccountAsync(string userName)
        {
            await using MySqlConnection connection = await OpenAsync();
            await using var cmd = new MySqlCommand(
                "SELECT account_id, ten_dang_nhap, mat_khau_hash, khoa_den FROM account WHERE ten_dang_nhap = @u", connection);
            cmd.Parameters.AddWithValue("@u", userName);
            await using MySqlDataReader reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new AccountRecord
            {
                AccountId = reader.GetInt64(0),
                UserName = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                LockedUntil = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3)
            };
        }

        /// <summary>Tạo tài khoản; trùng tên (hai máy tạo cùng lúc) trả null.</summary>
        public async Task<AccountRecord> CreateAccountAsync(string userName, string passwordHash)
        {
            await using MySqlConnection connection = await OpenAsync();
            await using var cmd = new MySqlCommand(
                "INSERT INTO account (ten_dang_nhap, mat_khau_hash, tao_luc) VALUES (@u, @h, UTC_TIMESTAMP(3))", connection);
            cmd.Parameters.AddWithValue("@u", userName);
            cmd.Parameters.AddWithValue("@h", passwordHash);
            try
            {
                await cmd.ExecuteNonQueryAsync();
            }
            catch (MySqlException ex) when (ex.Number == DuplicateKeyError)
            {
                return null;
            }

            return new AccountRecord { AccountId = cmd.LastInsertedId, UserName = userName, PasswordHash = passwordHash };
        }

        public async Task<List<PlayerRecord>> ListPlayersAsync(long accountId)
        {
            await using MySqlConnection connection = await OpenAsync();
            await using var cmd = new MySqlCommand(
                $"SELECT {PlayerColumns} FROM player WHERE account_id = @a ORDER BY player_id", connection);
            cmd.Parameters.AddWithValue("@a", accountId);
            var list = new List<PlayerRecord>();
            await using MySqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(ReadPlayer(reader));
            }

            return list;
        }

        public async Task<PlayerRecord> LoadPlayerAsync(long playerId)
        {
            await using MySqlConnection connection = await OpenAsync();
            await using var cmd = new MySqlCommand($"SELECT {PlayerColumns} FROM player WHERE player_id = @p", connection);
            cmd.Parameters.AddWithValue("@p", playerId);
            PlayerRecord record;
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                record = await reader.ReadAsync() ? ReadPlayer(reader) : null;
            }

            if (record == null)
            {
                return null;
            }

            await using var skillCmd = new MySqlCommand(
                "SELECT skill_id, cap FROM player_skill WHERE player_id = @p ORDER BY skill_id", connection);
            skillCmd.Parameters.AddWithValue("@p", playerId);
            await using (MySqlDataReader skillReader = await skillCmd.ExecuteReaderAsync())
            {
                while (await skillReader.ReadAsync())
                {
                    record.Skills[skillReader.GetString(0)] = skillReader.GetInt32(1);
                }
            }

            await using var itemCmd = new MySqlCommand(
                "SELECT item_uid, item_id, eq_o, bac, pham, so_luong, vi_tri, o, cuong_hoa, tich_luy_bp, do_tinh, dong_phu, khoa " +
                "FROM player_item WHERE player_id = @p AND vi_tri IN ('TUI', 'MAC') ORDER BY vi_tri, o", connection);
            itemCmd.Parameters.AddWithValue("@p", playerId);
            await using (MySqlDataReader itemReader = await itemCmd.ExecuteReaderAsync())
            {
                while (await itemReader.ReadAsync())
                {
                    record.Items.Add(new ItemInstance
                    {
                        Uid = itemReader.GetInt64(0),
                        ItemId = itemReader.GetString(1),
                        EqSlot = itemReader.IsDBNull(2) ? "" : itemReader.GetString(2),
                        Bac = itemReader.IsDBNull(3) ? 0 : Convert.ToInt32(itemReader.GetValue(3)),
                        Pham = itemReader.IsDBNull(4) ? 0 : Convert.ToInt32(itemReader.GetValue(4)),
                        Qty = itemReader.GetInt32(5),
                        Loc = string.Equals(itemReader.GetString(6), "MAC", StringComparison.OrdinalIgnoreCase)
                            ? ItemLocation.Mac
                            : ItemLocation.Tui,
                        Slot = itemReader.GetInt32(7),
                        Enhance = itemReader.GetInt32(8),
                        EnhanceAccumBp = itemReader.GetInt32(9),
                        Quality = itemReader.IsDBNull(10) ? 0 : itemReader.GetInt32(10),
                        Subs = DeserializeSubStats(itemReader.IsDBNull(11) ? null : itemReader.GetString(11)),
                        Locked = !itemReader.IsDBNull(12) && Convert.ToInt32(itemReader.GetValue(12)) != 0
                    });
                }
            }

            await using var curCmd = new MySqlCommand(
                "SELECT cur_id, so_du FROM player_currency WHERE player_id = @p AND cur_id IN ('CUR_LT', 'CUR_LT_KHOA')", connection);
            curCmd.Parameters.AddWithValue("@p", playerId);
            await using (MySqlDataReader curReader = await curCmd.ExecuteReaderAsync())
            {
                while (await curReader.ReadAsync())
                {
                    string curId = curReader.GetString(0);
                    long balance = curReader.GetInt64(1);
                    if (string.Equals(curId, CurrencyLt, StringComparison.Ordinal))
                    {
                        record.Lt = balance;
                    }
                    else if (string.Equals(curId, CurrencyLtKhoa, StringComparison.Ordinal))
                    {
                        record.LtKhoa = balance;
                    }
                }
            }

            await using var limitCmd = new MySqlCommand(
                "SELECT shop_id, item_id, ky, da_mua FROM player_shop_limit WHERE player_id = @p", connection);
            limitCmd.Parameters.AddWithValue("@p", playerId);
            await using (MySqlDataReader limitReader = await limitCmd.ExecuteReaderAsync())
            {
                while (await limitReader.ReadAsync())
                {
                    string key = MakeShopLimitKey(limitReader.GetString(0), limitReader.GetString(1));
                    record.ShopBought[key] = (limitReader.GetInt64(2), limitReader.GetInt32(3));
                }
            }

            await LoadQuests(connection, playerId, record.Quests);
            return record;
        }

        /// <summary>Tạo nhân vật trong một giao dịch: đếm số nhân vật của tài khoản rồi chèn. Tên trùng → TEN_TRUNG.</summary>
        public async Task<CreateCharResult> CreatePlayerAsync(PlayerRecord player, string realmId, int maxChars)
        {
            await using MySqlConnection connection = await OpenAsync();
            await using MySqlTransaction tx = await connection.BeginTransactionAsync();

            await using (var count = new MySqlCommand("SELECT COUNT(*) FROM player WHERE account_id = @a FOR UPDATE", connection, tx))
            {
                count.Parameters.AddWithValue("@a", player.AccountId);
                if (Convert.ToInt32(await count.ExecuteScalarAsync()) >= maxChars)
                {
                    return new CreateCharResult { ErrorCode = ErrorCode.DuNhanVat };
                }
            }

            await using var insert = new MySqlCommand(
                "INSERT INTO player (account_id, ten, gioi, toc_mau, level, realm_id, tu_vi, map_id, x, y, hp, mp, tao_luc) " +
                "VALUES (@a, @n, @g, @t, @l, @r, 0, @m, @x, @y, @hp, @mp, UTC_TIMESTAMP(3))", connection, tx);
            insert.Parameters.AddWithValue("@a", player.AccountId);
            insert.Parameters.AddWithValue("@n", player.Name);
            insert.Parameters.AddWithValue("@g", player.Gender);
            insert.Parameters.AddWithValue("@t", player.HairColor);
            insert.Parameters.AddWithValue("@l", player.Level);
            insert.Parameters.AddWithValue("@r", realmId);
            insert.Parameters.AddWithValue("@m", player.MapId);
            insert.Parameters.AddWithValue("@x", player.X);
            insert.Parameters.AddWithValue("@y", player.Y);
            insert.Parameters.AddWithValue("@hp", player.Hp);
            insert.Parameters.AddWithValue("@mp", player.Mp);
            try
            {
                await insert.ExecuteNonQueryAsync();
            }
            catch (MySqlException ex) when (ex.Number == DuplicateKeyError)
            {
                return new CreateCharResult { ErrorCode = ErrorCode.TenTrung };
            }

            await tx.CommitAsync();
            player.PlayerId = insert.LastInsertedId;
            return new CreateCharResult { Player = player };
        }

        /// <summary>Lưu vị trí, HP/MP, tông phái, cấp, tu vi, tích trữ, kỹ năng, túi đồ và tiền tệ trong một giao dịch.</summary>
        public async Task SavePlayersAsync(IReadOnlyList<PlayerSave> saves)
        {
            if (saves.Count == 0)
            {
                return;
            }

            await using MySqlConnection connection = await OpenAsync();
            await using MySqlTransaction tx = await connection.BeginTransactionAsync();
            await using var cmd = new MySqlCommand(
                "UPDATE player SET sect_id = @s, map_id = @m, x = @x, y = @y, level = @l, realm_id = @r, tu_vi = @tv, tich_tru = @tt, " +
                "pha_chuong_tich_luy_bp = @pc, kiep_that_bai = @kt, hp = @hp, mp = @mp, tui_o = @to, online_cuoi = UTC_TIMESTAMP(3) " +
                "WHERE player_id = @p", connection, tx);
            MySqlParameter sect = cmd.Parameters.Add("@s", MySqlDbType.VarChar);
            MySqlParameter map = cmd.Parameters.Add("@m", MySqlDbType.VarChar);
            MySqlParameter x = cmd.Parameters.Add("@x", MySqlDbType.Int32);
            MySqlParameter y = cmd.Parameters.Add("@y", MySqlDbType.Int32);
            MySqlParameter level = cmd.Parameters.Add("@l", MySqlDbType.Int32);
            MySqlParameter realm = cmd.Parameters.Add("@r", MySqlDbType.VarChar);
            MySqlParameter tuVi = cmd.Parameters.Add("@tv", MySqlDbType.Int64);
            MySqlParameter tichTru = cmd.Parameters.Add("@tt", MySqlDbType.Int64);
            MySqlParameter tichLuy = cmd.Parameters.Add("@pc", MySqlDbType.Int32);
            MySqlParameter kiep = cmd.Parameters.Add("@kt", MySqlDbType.Int32);
            MySqlParameter hp = cmd.Parameters.Add("@hp", MySqlDbType.Int32);
            MySqlParameter mp = cmd.Parameters.Add("@mp", MySqlDbType.Int32);
            MySqlParameter tuiO = cmd.Parameters.Add("@to", MySqlDbType.Int32);
            MySqlParameter id = cmd.Parameters.Add("@p", MySqlDbType.Int64);

            await using var deleteSkillCmd = new MySqlCommand(
                "DELETE FROM player_skill WHERE player_id = @p", connection, tx);
            MySqlParameter deleteSkillPlayer = deleteSkillCmd.Parameters.Add("@p", MySqlDbType.Int64);

            await using var upsertSkillCmd = new MySqlCommand(
                "INSERT INTO player_skill (player_id, skill_id, cap) VALUES (@p, @sk, @c) " +
                "ON DUPLICATE KEY UPDATE cap = VALUES(cap)", connection, tx);
            MySqlParameter skillPlayer = upsertSkillCmd.Parameters.Add("@p", MySqlDbType.Int64);
            MySqlParameter skillId = upsertSkillCmd.Parameters.Add("@sk", MySqlDbType.VarChar);
            MySqlParameter skillCap = upsertSkillCmd.Parameters.Add("@c", MySqlDbType.Int32);

            await using var deleteItemCmd = new MySqlCommand(
                "DELETE FROM player_item WHERE player_id = @p AND vi_tri IN ('TUI', 'MAC')", connection, tx);
            MySqlParameter deleteItemPlayer = deleteItemCmd.Parameters.Add("@p", MySqlDbType.Int64);

            await using var insertItemCmd = new MySqlCommand(
                "INSERT INTO player_item (item_uid, player_id, item_id, eq_o, bac, pham, so_luong, vi_tri, o, cuong_hoa, tich_luy_bp, do_tinh, dong_phu, khoa) " +
                "VALUES (@uid, @p, @it, @eqo, @bac, @pham, @sl, @vt, @o, @ch, @tl, @dt, @dp, @kh)", connection, tx);
            MySqlParameter itemUid = insertItemCmd.Parameters.Add("@uid", MySqlDbType.Int64);
            MySqlParameter itemPlayer = insertItemCmd.Parameters.Add("@p", MySqlDbType.Int64);
            MySqlParameter itemId = insertItemCmd.Parameters.Add("@it", MySqlDbType.VarChar);
            MySqlParameter itemEqO = insertItemCmd.Parameters.Add("@eqo", MySqlDbType.VarChar);
            MySqlParameter itemBac = insertItemCmd.Parameters.Add("@bac", MySqlDbType.Int32);
            MySqlParameter itemPham = insertItemCmd.Parameters.Add("@pham", MySqlDbType.Int32);
            MySqlParameter itemQty = insertItemCmd.Parameters.Add("@sl", MySqlDbType.Int32);
            MySqlParameter itemLoc = insertItemCmd.Parameters.Add("@vt", MySqlDbType.VarChar);
            MySqlParameter itemSlot = insertItemCmd.Parameters.Add("@o", MySqlDbType.Int32);
            MySqlParameter itemEnh = insertItemCmd.Parameters.Add("@ch", MySqlDbType.Int32);
            MySqlParameter itemAccum = insertItemCmd.Parameters.Add("@tl", MySqlDbType.Int32);
            MySqlParameter itemQual = insertItemCmd.Parameters.Add("@dt", MySqlDbType.Int32);
            MySqlParameter itemSubs = insertItemCmd.Parameters.Add("@dp", MySqlDbType.Text);
            MySqlParameter itemLock = insertItemCmd.Parameters.Add("@kh", MySqlDbType.Int32);

            await using var upsertCurCmd = new MySqlCommand(
                "INSERT INTO player_currency (player_id, cur_id, so_du) VALUES (@p, @cur, @sd) " +
                "ON DUPLICATE KEY UPDATE so_du = VALUES(so_du)", connection, tx);
            MySqlParameter curPlayer = upsertCurCmd.Parameters.Add("@p", MySqlDbType.Int64);
            MySqlParameter curIdParam = upsertCurCmd.Parameters.Add("@cur", MySqlDbType.VarChar);
            MySqlParameter curVal = upsertCurCmd.Parameters.Add("@sd", MySqlDbType.Int64);

            await using var upsertLimitCmd = new MySqlCommand(
                "INSERT INTO player_shop_limit (player_id, shop_id, item_id, ky, da_mua) VALUES (@p, @sh, @it, @ky, @dm) " +
                "ON DUPLICATE KEY UPDATE ky = VALUES(ky), da_mua = VALUES(da_mua)", connection, tx);
            MySqlParameter limitPlayer = upsertLimitCmd.Parameters.Add("@p", MySqlDbType.Int64);
            MySqlParameter limitShop = upsertLimitCmd.Parameters.Add("@sh", MySqlDbType.VarChar);
            MySqlParameter limitItem = upsertLimitCmd.Parameters.Add("@it", MySqlDbType.VarChar);
            MySqlParameter limitKy = upsertLimitCmd.Parameters.Add("@ky", MySqlDbType.Int64);
            MySqlParameter limitBought = upsertLimitCmd.Parameters.Add("@dm", MySqlDbType.Int32);

            foreach (PlayerSave save in saves)
            {
                if (save.Quests?.Dirty == true)
                {
                    await SaveQuests(connection, tx, save);
                }
                sect.Value = string.IsNullOrEmpty(save.SectId) ? (object)DBNull.Value : save.SectId;
                map.Value = save.MapId;
                x.Value = save.X;
                y.Value = save.Y;
                level.Value = save.Level;
                realm.Value = save.RealmId;
                tuVi.Value = save.TuVi;
                tichTru.Value = save.TichTru;
                tichLuy.Value = save.PhaChuongTichLuyBp;
                kiep.Value = save.KiepThatBai;
                hp.Value = (int)Math.Clamp(save.Hp, 0L, int.MaxValue);
                mp.Value = (int)Math.Clamp(save.Mp, 0L, int.MaxValue);
                tuiO.Value = save.BagCapacity > 0 ? save.BagCapacity : PlayerRecord.DefaultBagCapacity;
                id.Value = save.PlayerId;
                await cmd.ExecuteNonQueryAsync();

                if (save.ClearSkills)
                {
                    deleteSkillPlayer.Value = save.PlayerId;
                    await deleteSkillCmd.ExecuteNonQueryAsync();
                }

                if (save.Skills != null && save.Skills.Count > 0)
                {
                    skillPlayer.Value = save.PlayerId;
                    foreach (KeyValuePair<string, int> pair in save.Skills)
                    {
                        skillId.Value = pair.Key;
                        skillCap.Value = pair.Value;
                        await upsertSkillCmd.ExecuteNonQueryAsync();
                    }
                }

                if (save.SaveItems)
                {
                    deleteItemPlayer.Value = save.PlayerId;
                    await deleteItemCmd.ExecuteNonQueryAsync();

                    if (save.Items != null)
                    {
                        itemPlayer.Value = save.PlayerId;
                        for (int i = 0; i < save.Items.Count; i++)
                        {
                            ItemInstance item = save.Items[i];
                            itemUid.Value = item.Uid;
                            itemId.Value = item.ItemId;
                            itemEqO.Value = string.IsNullOrEmpty(item.EqSlot) ? (object)DBNull.Value : item.EqSlot;
                            itemBac.Value = item.Bac;
                            itemPham.Value = item.Pham;
                            itemQty.Value = item.Qty;
                            itemLoc.Value = item.Loc == ItemLocation.Mac ? "MAC" : "TUI";
                            itemSlot.Value = item.Slot;
                            itemEnh.Value = item.Enhance;
                            itemAccum.Value = item.EnhanceAccumBp;
                            itemQual.Value = item.IsEquip ? (object)item.Quality : DBNull.Value;
                            string subsJson = SerializeSubStats(item.Subs);
                            itemSubs.Value = subsJson != null ? (object)subsJson : DBNull.Value;
                            itemLock.Value = item.Locked ? 1 : 0;
                            await insertItemCmd.ExecuteNonQueryAsync();
                        }
                    }

                    curPlayer.Value = save.PlayerId;
                    curIdParam.Value = CurrencyLt;
                    curVal.Value = save.Lt;
                    await upsertCurCmd.ExecuteNonQueryAsync();

                    curIdParam.Value = CurrencyLtKhoa;
                    curVal.Value = save.LtKhoa;
                    await upsertCurCmd.ExecuteNonQueryAsync();

                    if (save.ShopBought != null && save.ShopBought.Count > 0)
                    {
                        limitPlayer.Value = save.PlayerId;
                        foreach (KeyValuePair<string, (long ky, int daMua)> pair in save.ShopBought)
                        {
                            int sep = pair.Key.IndexOf('|');
                            if (sep <= 0 || sep >= pair.Key.Length - 1)
                            {
                                continue;
                            }

                            limitShop.Value = pair.Key.Substring(0, sep);
                            limitItem.Value = pair.Key.Substring(sep + 1);
                            limitKy.Value = pair.Value.ky;
                            limitBought.Value = pair.Value.daMua;
                            await upsertLimitCmd.ExecuteNonQueryAsync();
                        }
                    }
                }
            }

            await tx.CommitAsync();
        }

        private async Task<MySqlConnection> OpenAsync()
        {
            var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            return connection;
        }

        private static PlayerRecord ReadPlayer(MySqlDataReader reader)
        {
            var record = new PlayerRecord
            {
                PlayerId = reader.GetInt64(0),
                AccountId = reader.GetInt64(1),
                Name = reader.GetString(2),
                Gender = reader.GetString(3),
                SectId = reader.IsDBNull(4) ? null : reader.GetString(4),
                Level = reader.GetInt32(5),
                TuVi = reader.GetInt64(6),
                MapId = reader.GetString(7),
                X = reader.GetInt32(8),
                Y = reader.GetInt32(9),
                Hp = reader.GetInt32(10),
                Mp = reader.GetInt32(11),
                LastLoginUnixMs = reader.IsDBNull(12) ? 0 : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(12), DateTimeKind.Utc)).ToUnixTimeMilliseconds(),
                HairColor = reader.GetInt32(13)
            };
            record.Cultivation.TichTru = reader.GetInt64(14);
            record.Cultivation.PhaChuongTichLuyBp = reader.GetInt32(15);
            record.Cultivation.KiepThatBai = reader.GetInt32(16);
            record.BagCapacity = reader.IsDBNull(17) ? PlayerRecord.DefaultBagCapacity : reader.GetInt32(17);
            return record;
        }

        private static string MakeShopLimitKey(string shopId, string itemId)
            => $"{shopId}|{itemId}";

        private static string SerializeSubStats(List<SubStat> subs)
        {
            if (subs == null || subs.Count == 0)
            {
                return null;
            }

            using var buffer = new MemoryStream();
            using (var writer = new Utf8JsonWriter(buffer))
            {
                writer.WriteStartArray();
                for (int i = 0; i < subs.Count; i++)
                {
                    SubStat sub = subs[i];
                    writer.WriteStartObject();
                    writer.WriteString("id", sub.Id ?? "");
                    writer.WriteNumber("v", sub.Value);
                    writer.WriteNumber("e", sub.Elem);
                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
            }

            return Encoding.UTF8.GetString(buffer.ToArray());
        }

        private static List<SubStat> DeserializeSubStats(string json)
        {
            var list = new List<SubStat>();
            if (string.IsNullOrWhiteSpace(json))
            {
                return list;
            }

            using JsonDocument doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
            {
                return list;
            }

            foreach (JsonElement elem in doc.RootElement.EnumerateArray())
            {
                string id = elem.TryGetProperty("id", out JsonElement idProp) ? (idProp.GetString() ?? "") : "";
                int val = elem.TryGetProperty("v", out JsonElement vProp) ? vProp.GetInt32() : 0;
                byte element = elem.TryGetProperty("e", out JsonElement eProp) ? (byte)eProp.GetInt32() : (byte)0;
                if (id.Length > 0)
                {
                    list.Add(new SubStat(id, val, element));
                }
            }

            return list;
        }
    }
}
