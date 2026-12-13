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

        public int MapCount => _maps.Count;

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

            return data;
        }

        public bool TryGetMap(string mapId, out MapDef map) => _maps.TryGetValue(mapId ?? "", out map);

        public bool TryGetLevel(int level, out LevelStats stats) => _levels.TryGetValue(level, out stats);

        /// <summary>Tốc chạy (ô/giây) theo phái; chưa có phái dùng tốc gốc.</summary>
        public float SpeedForSect(string sectId)
        {
            int bp = sectId != null && _sectSpeedBp.TryGetValue(sectId, out int value) ? value : MoveRules.BasisPoints;
            return MoveRules.SpeedFromBp(bp);
        }
    }
}
