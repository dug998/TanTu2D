using System.Collections.Generic;
using GameUp.Core;
using Game.Shared.Text;
using UnityEngine;

namespace Game.Client.Data
{
    /// <summary>
    /// Dữ liệu client cần để hiển thị, đọc từ Resources/Data/*.csv (chép từ docs/gdd/data bằng tools/chep_du_lieu_client.py).
    /// Client không quyết định kết quả nên chỉ cần phần hiển thị (file 21 §3.1).
    /// </summary>
    public static class ClientData
    {
        private const string Tag = "Data";
        private const string Folder = "Data/";

        private static TextTable _texts;
        private static TextTable _errors;
        private static Dictionary<string, Vector2Int> _mapSizes;
        private static Dictionary<string, string> _mapNames;
        private static TextTable _realmNames;

        /// <summary>Chữ theo text ID (text.csv).</summary>
        public static string Text(string textId)
        {
            EnsureLoaded();
            return _texts.Get(textId);
        }

        /// <summary>Câu hiển thị cho mã lỗi (error_code.csv cột vi); mã chưa có câu thì trả chính mã.</summary>
        public static string Error(string code)
        {
            EnsureLoaded();
            return _errors.Contains(code) ? _errors.Get(code) : code;
        }

        public static Vector2Int MapSize(string mapId)
        {
            EnsureLoaded();
            return _mapSizes.TryGetValue(mapId ?? "", out Vector2Int size) ? size : new Vector2Int(40, 30);
        }

        /// <summary>Tên cảnh giới (realm.csv cột ten); thiếu thì trả mã.</summary>
        public static string RealmName(string realmId)
        {
            EnsureLoaded();
            return _realmNames.Contains(realmId) ? _realmNames.Get(realmId) : realmId;
        }

        public static string MapName(string mapId)
        {
            EnsureLoaded();
            return _mapNames.TryGetValue(mapId ?? "", out string name) ? name : mapId;
        }

        private static void EnsureLoaded()
        {
            if (_texts != null)
            {
                return;
            }

            _texts = new TextTable(ReadPairs("text", "key", "vi"));
            _errors = new TextTable(ReadPairs("error_code", "code", "vi"));
            _realmNames = new TextTable(ReadPairs("realm", "realm_id", "ten"));
            _mapSizes = new Dictionary<string, Vector2Int>();
            _mapNames = new Dictionary<string, string>();
            List<List<string>> rows = ReadRows("map");
            if (rows.Count == 0)
            {
                return;
            }

            int id = rows[0].IndexOf("map_id");
            int width = rows[0].IndexOf("rong");
            int height = rows[0].IndexOf("cao");
            int name = rows[0].IndexOf("_ten");
            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                if (int.TryParse(row[width], out int w) && int.TryParse(row[height], out int h))
                {
                    _mapSizes[row[id]] = new Vector2Int(w, h);
                }

                _mapNames[row[id]] = name >= 0 ? row[name] : row[id];
            }
        }

        private static IEnumerable<KeyValuePair<string, string>> ReadPairs(string file, string keyColumn, string valueColumn)
        {
            var pairs = new Dictionary<string, string>();
            List<List<string>> rows = ReadRows(file);
            if (rows.Count == 0)
            {
                return pairs;
            }

            int key = rows[0].IndexOf(keyColumn);
            int value = rows[0].IndexOf(valueColumn);
            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                if (key < row.Count && !string.IsNullOrEmpty(row[key]))
                {
                    pairs[row[key]] = value < row.Count ? row[value] : "";
                }
            }

            return pairs;
        }

        private static List<List<string>> ReadRows(string file)
        {
            var asset = Resources.Load<TextAsset>(Folder + file);
            if (asset == null)
            {
                GULogger.Error(Tag, $"thiếu Resources/{Folder}{file}.csv – chạy tools/chep_du_lieu_client.py");
                return new List<List<string>>();
            }

            return CsvReader.Parse(asset.text);
        }
    }
}
