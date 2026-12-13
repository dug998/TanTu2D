using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Shared.Net;
using MySqlConnector;

namespace Game.Server.Data
{
    /// <summary>
    /// Dữ liệu tĩnh server cần, đọc từ MySQL (đã nạp bằng schema.sql + load_sql.py từ docs/gdd/data).
    /// Nạp một lần lúc khởi động; chỉ đọc sau đó nên dùng được từ mọi luồng.
    /// </summary>
    public sealed class StaticData
    {
        private readonly Dictionary<string, MapDef> _maps = new Dictionary<string, MapDef>();
        private readonly Dictionary<string, int> _sectSpeedBp = new Dictionary<string, int>();
        private readonly Dictionary<int, LevelStats> _levels = new Dictionary<int, LevelStats>();
        private readonly Dictionary<string, MobDef> _mobs = new Dictionary<string, MobDef>();
        private readonly Dictionary<string, List<SpawnDef>> _spawnsByMap = new Dictionary<string, List<SpawnDef>>();

        public int MapCount => _maps.Count;
        public int MobCount => _mobs.Count;

        public static async Task<StaticData> LoadAsync(string connectionString)
        {
            var data = new StaticData();
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            await using (var cmd = new MySqlCommand("SELECT map_id, _ten, rong, cao FROM map", connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var def = new MapDef(reader.GetString(0), reader.IsDBNull(1) ? "" : reader.GetString(1),
                        Convert.ToInt32(reader.GetValue(2)), Convert.ToInt32(reader.GetValue(3)));
                    data._maps[def.Id] = def;
                }
            }

            await using (var cmd = new MySqlCommand("SELECT sect_id, toc_chay_bp FROM sect", connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    data._sectSpeedBp[reader.GetString(0)] = reader.IsDBNull(1) ? MoveRules.BasisPoints : Convert.ToInt32(reader.GetValue(1));
                }
            }

            const string levelSql = "SELECT b.level, b.hp, b.linh_luc, e.realm_id FROM base_stats b JOIN level_exp e ON e.level = b.level";
            await using (var cmd = new MySqlCommand(levelSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    int level = Convert.ToInt32(reader.GetValue(0));
                    data._levels[level] = new LevelStats(level, Convert.ToInt64(reader.GetValue(1)),
                        Convert.ToInt64(reader.GetValue(2)), reader.GetString(3));
                }
            }

            const string mobSql = "SELECT mob_id, map_id, level, he, ai_profile, hp, cong, thu, tu_vi, kich_thuoc_bp, _ten FROM mob";
            await using (var cmd = new MySqlCommand(mobSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var def = new MobDef(
                        ReadStringOrEmpty(reader, 0),
                        ReadStringOrEmpty(reader, 1),
                        ReadIntOrZero(reader, 2),
                        ReadStringOrEmpty(reader, 3),
                        ReadStringOrEmpty(reader, 4),
                        ReadLongOrZero(reader, 5),
                        ReadIntOrZero(reader, 6),
                        ReadIntOrZero(reader, 7),
                        ReadLongOrZero(reader, 8),
                        ReadIntOrZero(reader, 9),
                        ReadStringOrEmpty(reader, 10));
                    data._mobs[def.Id] = def;
                }
            }

            const string spawnSql = "SELECT map_id, khu, tam_x, tam_y, ban_kinh, mob_id, so_con, hoi_sinh_giay, tang FROM spawn";
            await using (var cmd = new MySqlCommand(spawnSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var def = new SpawnDef(
                        ReadStringOrEmpty(reader, 0),
                        ReadStringOrEmpty(reader, 1),
                        ReadIntOrZero(reader, 2),
                        ReadIntOrZero(reader, 3),
                        ReadIntOrZero(reader, 4),
                        ReadStringOrEmpty(reader, 5),
                        ReadIntOrZero(reader, 6),
                        ReadIntOrZero(reader, 7),
                        ReadIntOrZero(reader, 8));
                    if (!data._spawnsByMap.TryGetValue(def.MapId, out List<SpawnDef> list))
                    {
                        list = new List<SpawnDef>();
                        data._spawnsByMap[def.MapId] = list;
                    }

                    list.Add(def);
                }
            }

            return data;
        }

        public bool TryGetMap(string mapId, out MapDef map) => _maps.TryGetValue(mapId ?? "", out map);

        public bool TryGetLevel(int level, out LevelStats stats) => _levels.TryGetValue(level, out stats);

        public bool TryGetMob(string id, out MobDef mob) => _mobs.TryGetValue(id ?? "", out mob);

        /// <summary>Danh sách điểm sinh quái của bản đồ; trả danh sách rỗng nếu không có.</summary>
        public IReadOnlyList<SpawnDef> SpawnsOf(string mapId)
        {
            if (_spawnsByMap.TryGetValue(mapId ?? "", out List<SpawnDef> list))
            {
                return list;
            }

            return Array.Empty<SpawnDef>();
        }

        /// <summary>Tốc chạy (ô/giây) theo phái; chưa có phái dùng tốc gốc.</summary>
        public float SpeedForSect(string sectId)
        {
            int bp = sectId != null && _sectSpeedBp.TryGetValue(sectId, out int value) ? value : MoveRules.BasisPoints;
            return MoveRules.SpeedFromBp(bp);
        }

        private static string ReadStringOrEmpty(MySqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? "" : reader.GetString(ordinal);

        private static int ReadIntOrZero(MySqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader.GetValue(ordinal));

        private static long ReadLongOrZero(MySqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? 0L : Convert.ToInt64(reader.GetValue(ordinal));
    }
}
