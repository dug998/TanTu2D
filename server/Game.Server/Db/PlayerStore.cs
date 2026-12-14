using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Shared.Net;
using MySqlConnector;

namespace Game.Server.Db
{
    /// <summary>
    /// Đọc/ghi bảng account, player (docs/gdd/sql/player_schema.sql). Server là nơi duy nhất ghi.
    /// Mỗi lệnh mở kết nối từ pool; gọi được từ mọi luồng.
    /// </summary>
    public sealed class PlayerStore
    {
        private const int DuplicateKeyError = 1062;
        private const string PlayerColumns = "player_id, account_id, ten, gioi, sect_id, level, tu_vi, map_id, x, y, hp, mp, online_cuoi, toc_mau, tich_tru, pha_chuong_tich_luy_bp, kiep_that_bai";

        private readonly string _connectionString;

        public PlayerStore(string connectionString)
        {
            _connectionString = connectionString;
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

        /// <summary>Lưu vị trí, tông phái, cấp, tu vi, tích trữ, tích lũy phá chướng và kỹ năng của nhiều nhân vật trong một giao dịch.</summary>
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
                "pha_chuong_tich_luy_bp = @pc, kiep_that_bai = @kt, online_cuoi = UTC_TIMESTAMP(3) WHERE player_id = @p", connection, tx);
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

            foreach (PlayerSave save in saves)
            {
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
            return record;
        }
    }
}
