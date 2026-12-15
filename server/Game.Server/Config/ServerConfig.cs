using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Game.Server.Config
{
    /// <summary>
    /// Cấu hình server: appsettings.json (lên git) rồi appsettings.Local.json (máy riêng, ghi đè từng khóa).
    /// Cả hai tìm ở thư mục server/ (đi ngược từ thư mục chạy) hoặc cạnh file exe.
    /// </summary>
    public sealed class ServerConfig
    {
        private const string BaseFile = "appsettings.json";
        private const string LocalFile = "appsettings.Local.json";

        public int Port { get; set; } = 7777;
        public MySqlConfig MySql { get; set; } = new MySqlConfig();
        public bool AutoRegister { get; set; } = true;
        public List<string> GmAccounts { get; set; } = new List<string>();
        public string SpawnMap { get; set; } = "MAP_001";
        // Tọa độ thế giới, cạnh cầu bờ suối tầng 0 gần ô CSV (14,24).
        public int NewbieSpawnX { get; set; } = 14;
        public int NewbieSpawnY { get; set; } = 6;
        public string NewbieMobId { get; set; } = "MOB_001";
        public int NewbieMobCount { get; set; } = 3;
        public int NewbieMobRespawnSec { get; set; } = 10;
        public int BossFirstSpawnSec { get; set; }
        public int MaxCharsPerAccount { get; set; } = 3;
        public int SavePositionSeconds { get; set; } = 30;
        public string MapsDir { get; set; } = "";
        public string LogDir { get; set; } = "logs";

        /// <summary>0 = lấy theo giờ khởi động (ghi vào log để tái hiện).</summary>
        public uint RngMasterSeed { get; set; }

        public string ConfigDir { get; private set; } = "";

        public static ServerConfig Load()
        {
            string dir = FindConfigDir();
            var merged = new JsonObject();
            MergeFile(merged, Path.Combine(dir, BaseFile));
            MergeFile(merged, Path.Combine(dir, LocalFile));

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            ServerConfig config = merged.Deserialize<ServerConfig>(options) ?? new ServerConfig();
            config.ConfigDir = dir;
            return config;
        }

        private static string FindConfigDir()
        {
            var current = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (current != null)
            {
                if (File.Exists(Path.Combine(current.FullName, BaseFile)) && Directory.Exists(Path.Combine(current.FullName, "Game.Server")))
                {
                    return current.FullName;
                }

                current = current.Parent;
            }

            return AppContext.BaseDirectory;
        }

        private static void MergeFile(JsonObject target, string path)
        {
            if (!File.Exists(path))
            {
                return;
            }

            if (JsonNode.Parse(File.ReadAllText(path)) is JsonObject source)
            {
                MergeObject(target, source);
            }
        }

        private static void MergeObject(JsonObject target, JsonObject source)
        {
            foreach (KeyValuePair<string, JsonNode> pair in source)
            {
                if (pair.Value is JsonObject child && target[pair.Key] is JsonObject existing)
                {
                    MergeObject(existing, child);
                }
                else
                {
                    target[pair.Key] = pair.Value?.DeepClone();
                }
            }
        }
    }
}
