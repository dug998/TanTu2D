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
        private static Dictionary<string, string> _kiepCardNames;
        private static Dictionary<string, string> _kiepCardKinds;
        private static HashSet<string> _kiepCardRares;
        private static Dictionary<string, string> _kiepCardTexts;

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

        /// <summary>Tên thẻ Thiên Kiếp (thien_kiep_the.csv cột _ten); thiếu thì trả mã thẻ.</summary>
        public static string KiepCardName(string cardId)
        {
            EnsureLoaded();
            return _kiepCardNames.TryGetValue(cardId ?? "", out string name) ? name : cardId;
        }

        /// <summary>Nhãn loại thẻ Thiên Kiếp (An toàn / Chiến lược / Mạo hiểm); thiếu thì trả rỗng.</summary>
        public static string KiepCardKind(string cardId)
        {
            EnsureLoaded();
            return _kiepCardKinds.TryGetValue(cardId ?? "", out string kind) ? kind : "";
        }

        /// <summary>Thẻ Thiên Kiếp có phải thẻ hiếm (cột hiem == 1) hay không.</summary>
        public static bool KiepCardRare(string cardId)
        {
            EnsureLoaded();
            return !string.IsNullOrEmpty(cardId) && _kiepCardRares.Contains(cardId);
        }

        /// <summary>Mô tả thẻ Thiên Kiếp (nối _mo_ta các effect bằng ". "); thiếu thì trả rỗng.</summary>
        public static string KiepCardText(string cardId)
        {
            EnsureLoaded();
            return _kiepCardTexts.TryGetValue(cardId ?? "", out string text) ? text : "";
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
            LoadMaps();
            LoadKiepCards();
        }

        private static void LoadMaps()
        {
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

        private static void LoadKiepCards()
        {
            _kiepCardNames = new Dictionary<string, string>();
            _kiepCardKinds = new Dictionary<string, string>();
            _kiepCardRares = new HashSet<string>();
            _kiepCardTexts = new Dictionary<string, string>();

            var effectDescriptions = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> pair in ReadPairs("effect", "effect_id", "_mo_ta"))
            {
                effectDescriptions[pair.Key] = pair.Value;
            }

            List<List<string>> rows = ReadRows("thien_kiep_the");
            if (rows.Count == 0)
            {
                return;
            }

            List<string> header = rows[0];
            int idCol = header.IndexOf("the_id");
            int kindCol = header.IndexOf("loai");
            int rareCol = header.IndexOf("hiem");
            int effectsCol = header.IndexOf("effects");
            int nameCol = header.IndexOf("_ten");
            if (idCol < 0)
            {
                return;
            }

            var parts = new List<string>();
            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                if (idCol >= row.Count || string.IsNullOrEmpty(row[idCol]))
                {
                    continue;
                }

                string cardId = row[idCol];
                string cardName = nameCol >= 0 && nameCol < row.Count && !string.IsNullOrEmpty(row[nameCol]) ? row[nameCol] : cardId;
                _kiepCardNames[cardId] = cardName;

                string rawKind = kindCol >= 0 && kindCol < row.Count ? row[kindCol] : "";
                _kiepCardKinds[cardId] = FormatKiepCardKind(rawKind);

                if (rareCol >= 0 && rareCol < row.Count && row[rareCol] == "1")
                {
                    _kiepCardRares.Add(cardId);
                }

                parts.Clear();
                if (effectsCol >= 0 && effectsCol < row.Count && !string.IsNullOrEmpty(row[effectsCol]))
                {
                    string[] effectIds = row[effectsCol].Split(';');
                    for (int j = 0; j < effectIds.Length; j++)
                    {
                        string effectId = effectIds[j].Trim();
                        if (effectId.Length > 0 && effectDescriptions.TryGetValue(effectId, out string desc) && !string.IsNullOrEmpty(desc))
                        {
                            parts.Add(desc);
                        }
                    }
                }

                _kiepCardTexts[cardId] = parts.Count > 0 ? string.Join(". ", parts) : "";
            }
        }

        private static string FormatKiepCardKind(string rawKind)
        {
            switch (rawKind)
            {
                case "AN_TOAN":
                    return "An toàn";
                case "CHIEN_LUOC":
                    return "Chiến lược";
                case "MAO_HIEM":
                    return "Mạo hiểm";
                default:
                    return "";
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
