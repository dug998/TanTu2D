using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Shared.Combat;
using Game.Shared.Cultivation;
using Game.Shared.Net;
using MySqlConnector;

namespace Game.Server.Data
{
    /// <summary>
    /// Dữ liệu tĩnh server cần, đọc từ MySQL (đã nạp bằng schema.sql + load_sql.py từ docs/gdd/data).
    /// Nạp một lần lúc khởi động; chỉ đọc sau đó nên dùng được từ mọi luồng.
    /// </summary>
    public sealed partial class StaticData
    {
        private readonly Dictionary<string, MapDef> _maps = new Dictionary<string, MapDef>();
        private readonly Dictionary<string, SectDef> _sects = new Dictionary<string, SectDef>();
        private readonly Dictionary<string, AiProfileDef> _aiProfiles = new Dictionary<string, AiProfileDef>();

        // Điểm hồi sinh của map: NPC có chức năng RESPAWN_POINT (tọa độ CSV).
        private readonly Dictionary<string, (int X, int Y)> _respawnPoints = new Dictionary<string, (int X, int Y)>();
        private readonly Dictionary<int, LevelStats> _levels = new Dictionary<int, LevelStats>();
        private readonly Dictionary<string, string> _realmDanDotPha = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly Dictionary<string, MobDef> _mobs = new Dictionary<string, MobDef>();
        private readonly Dictionary<string, List<SpawnDef>> _spawnsByMap = new Dictionary<string, List<SpawnDef>>();

        /// <summary>Bảng cảnh giới: level_exp + realm.kiep + pha_chuong.</summary>
        public CultivationTable Cultivation { get; } = new CultivationTable();

        /// <summary>Thiên Kiếp: thien_kiep + thien_kiep_the + effect EF_TK_*.</summary>
        public KiepData Kiep { get; } = new KiepData();

        /// <summary>Kỹ năng, hiệu ứng, buff và tập nội dung lớp 1.</summary>
        public SkillData Skills { get; } = new SkillData();

        /// <summary>Bãi quái mở đầu ở bờ suối, nằm ngoài bảng spawn.</summary>
        public SpawnDef NewbieZone { get; private set; }

        public void ConfigureNewbies(Game.Server.Config.ServerConfig config)
        {
            if (TryGetMap(config.SpawnMap, out MapDef map))
            {
                NewbieZone = new SpawnDef(map.Id, "TAN_THU", config.NewbieSpawnX, map.Height - config.NewbieSpawnY,
                    3, config.NewbieMobId, config.NewbieMobCount, config.NewbieMobRespawnSec, 0);
                AddSpawn(NewbieZone);
            }
        }

        public QuestData Quests { get; } = new();

        /// <summary>Vật phẩm, bảng trang bị, rơi đồ, shop NPC, trần linh thạch và danh sách NPC.</summary>
        public ItemData Items { get; } = new ItemData();

        public int MapCount => _maps.Count;
        public int MobCount => _mobs.Count;

        public static async Task<StaticData> LoadAsync(string connectionString)
        {
            var data = new StaticData();
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            await using (var cmd = new MySqlCommand("SELECT map_id, _ten, rong, cao, loai, level_min FROM map", connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var def = new MapDef(reader.GetString(0), reader.IsDBNull(1) ? "" : reader.GetString(1),
                        Convert.ToInt32(reader.GetValue(2)), Convert.ToInt32(reader.GetValue(3))) { Loai = ReadStringOrEmpty(reader, 4), LevelMin = ReadIntOrZero(reader, 5) };
                    data.AddMap(def);
                }
            }

            const string sectSql = "SELECT sect_id, he, kieu_danh, danh_thuong_bp, toc_chay_bp FROM sect";
            await using (var cmd = new MySqlCommand(sectSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    int attackBp = ReadIntOrZero(reader, 3);
                    int speedBp = ReadIntOrZero(reader, 4);
                    var def = new SectDef(
                        reader.GetString(0),
                        ElementRules.Parse(ReadStringOrEmpty(reader, 1)),
                        ReadStringOrEmpty(reader, 2) == "XA",
                        attackBp > 0 ? attackBp : StatBlock.BaseBp,
                        speedBp > 0 ? speedBp : MoveRules.BasisPoints);
                    data.AddSect(def);
                }
            }

            await using (var cmd = new MySqlCommand("SELECT * FROM ai_profile", connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var def = new AiProfileDef
                    {
                        Id = Convert.ToString(reader["ai_id"]),
                        Aggressive = ReadIntOrZero(reader, reader.GetOrdinal("chu_dong")) == 1,
                        DetectRange = ReadIntOrZero(reader, reader.GetOrdinal("tam_phat_hien_x100")) / 100f,
                        AttackRange = ReadIntOrZero(reader, reader.GetOrdinal("tam_danh_x100")) / 100f,
                        KeepDistance = ReadIntOrZero(reader, reader.GetOrdinal("giu_khoang_cach_x100")) / 100f,
                        SpeedBp = ReadIntOrZero(reader, reader.GetOrdinal("toc_chay_bp")),
                        AttackCycleMs = ReadIntOrZero(reader, reader.GetOrdinal("chu_ky_danh_ms")),
                        PatrolRadius = ReadIntOrZero(reader, reader.GetOrdinal("ban_kinh_tuan_x100")) / 100f,
                        IdleMinMs = ReadIntOrZero(reader, reader.GetOrdinal("nghi_min_ms")),
                        IdleMaxMs = ReadIntOrZero(reader, reader.GetOrdinal("nghi_max_ms")),
                        Leash = ReadIntOrZero(reader, reader.GetOrdinal("leash_x100")) / 100f,
                        GiveUpMs = ReadIntOrZero(reader, reader.GetOrdinal("bo_cuoc_ms")),
                        SwitchTargetBp = ReadIntOrZero(reader, reader.GetOrdinal("doi_muc_tieu_bp")),
                        ReturnSpeedBp = ReadIntOrZero(reader, reader.GetOrdinal("quay_ve_toc_bp"))
                    };
                    data.AddAiProfile(def);
                }
            }

            const string respawnSql = "SELECT map_id, x, y FROM npc WHERE chuc_nang LIKE '%RESPAWN_POINT%' ORDER BY npc_id";
            await using (var cmd = new MySqlCommand(respawnSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    data.AddRespawnPoint(ReadStringOrEmpty(reader, 0), ReadIntOrZero(reader, 1), ReadIntOrZero(reader, 2));
                }
            }

            // Cấp 0 (Phàm nhân) có ở base_stats nhưng không có ở level_exp → LEFT JOIN, cảnh giới mặc định REALM_00.
            const string levelSql = "SELECT b.level, b.hp, b.linh_luc, COALESCE(e.realm_id, 'REALM_00'), COALESCE(e.tang, 0), COALESCE(e.tu_vi_can, 0) " +
                                    "FROM base_stats b LEFT JOIN level_exp e ON e.level = b.level";
            await using (var cmd = new MySqlCommand(levelSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    int level = Convert.ToInt32(reader.GetValue(0));
                    string realmId = reader.GetString(3);
                    data.AddLevel(new LevelStats(level, Convert.ToInt64(reader.GetValue(1)),
                        Convert.ToInt64(reader.GetValue(2)), realmId));
                    data.Cultivation.AddLevel(new LevelRow(level, realmId, Convert.ToInt32(reader.GetValue(4)), Convert.ToInt64(reader.GetValue(5))));
                }
            }

            const string realmSql = "SELECT realm_id, kiep, dan_dot_pha FROM realm";
            await using (var cmd = new MySqlCommand(realmSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    string realmId = ReadStringOrEmpty(reader, 0);
                    string kiep = ReadStringOrEmpty(reader, 1);
                    string danDotPha = ReadStringOrEmpty(reader, 2);
                    if (!string.IsNullOrEmpty(kiep))
                    {
                        data.Cultivation.AddKiepRealm(realmId);
                    }

                    if (!string.IsNullOrEmpty(danDotPha))
                    {
                        data.AddRealmDanDotPha(realmId, danDotPha);
                    }
                }
            }

            const string phaChuongSql = "SELECT realm_id, dan, ti_le_3_4_bp, ti_le_6_7_bp, tich_luy_moi_lan_bp, tich_luy_max_bp, giu_thanh_khi_that_bai_bp FROM pha_chuong";
            await using (var cmd = new MySqlCommand(phaChuongSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    data.Cultivation.AddPhaChuong(new PhaChuongRow(ReadStringOrEmpty(reader, 0), ReadStringOrEmpty(reader, 1),
                        ReadIntOrZero(reader, 2), ReadIntOrZero(reader, 3), ReadIntOrZero(reader, 4), ReadIntOrZero(reader, 5), ReadIntOrZero(reader, 6)));
                }
            }

            await data.Kiep.LoadAsync(connection);
            await data.Skills.LoadAsync(connection);
            await data.Items.LoadAsync(connection);
            await data.LoadWorldAsync(connection);
            await data.Quests.LoadAsync(connection);

            const string mobSql = "SELECT mob_id, map_id, level, he, ai_profile, hp, cong, thu, tu_vi, kich_thuoc_bp, _ten, lt_tb FROM mob ORDER BY mob_id";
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
                        ReadStringOrEmpty(reader, 10),
                        ReadLongOrZero(reader, 11));
                    data.AddMob(def);
                }
            }

            const string spawnSql = "SELECT map_id, khu, tam_x, tam_y, ban_kinh, mob_id, so_con, hoi_sinh_giay, tang FROM spawn ORDER BY map_id, khu";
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
                    data.AddSpawn(def);
                }
            }

            await data.LoadBossesAsync(connection);
            return data;
        }

        // Các hàm Add… dùng khi nạp từ MySQL và khi dựng dữ liệu nhỏ trong test.
        public void AddMap(MapDef def) => _maps[def.Id] = def;

        public void AddSect(SectDef def) => _sects[def.Id] = def;

        public void AddAiProfile(AiProfileDef def) => _aiProfiles[def.Id] = def;

        public void AddLevel(LevelStats stats) => _levels[stats.Level] = stats;

        public void AddRealmDanDotPha(string realmId, string danId)
        {
            if (!string.IsNullOrEmpty(realmId) && !string.IsNullOrEmpty(danId))
            {
                _realmDanDotPha[realmId] = danId;
            }
        }

        public void AddMob(MobDef def) => _mobs[def.Id] = def;

        /// <summary>Map có nhiều NPC hồi sinh thì lấy NPC đầu tiên.</summary>
        public void AddRespawnPoint(string mapId, int csvX, int csvY)
        {
            if (!_respawnPoints.ContainsKey(mapId))
            {
                _respawnPoints[mapId] = (csvX, csvY);
            }
        }

        public void AddSpawn(SpawnDef def)
        {
            if (!_spawnsByMap.TryGetValue(def.MapId, out List<SpawnDef> list))
            {
                list = new List<SpawnDef>();
                _spawnsByMap[def.MapId] = list;
            }

            list.Add(def);
        }

        public bool TryGetMap(string mapId, out MapDef map) => _maps.TryGetValue(mapId ?? "", out map);

        public bool TryGetLevel(int level, out LevelStats stats) => _levels.TryGetValue(level, out stats);

        public bool TryGetRealmDanDotPha(string realmId, out string danId)
            => _realmDanDotPha.TryGetValue(realmId ?? "", out danId);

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

        /// <summary>Phái của nhân vật; chưa vào phái (Phàm nhân) trả false.</summary>
        public bool TryGetSect(string sectId, out SectDef sect) => _sects.TryGetValue(sectId ?? "", out sect);

        public bool TryGetAiProfile(string id, out AiProfileDef profile) => _aiProfiles.TryGetValue(id ?? "", out profile);

        /// <summary>Điểm hồi sinh của map (tọa độ CSV, gốc trên-trái); map không có thì trả false.</summary>
        public bool TryGetRespawnPoint(string mapId, out int csvX, out int csvY)
        {
            if (_respawnPoints.TryGetValue(mapId ?? "", out (int X, int Y) point))
            {
                csvX = point.X;
                csvY = point.Y;
                return true;
            }

            csvX = 0;
            csvY = 0;
            return false;
        }

        /// <summary>Tốc chạy (ô/giây) theo phái; chưa có phái dùng tốc gốc.</summary>
        public float SpeedForSect(string sectId)
        {
            int bp = TryGetSect(sectId, out SectDef sect) ? sect.SpeedBp : MoveRules.BasisPoints;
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
