using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.Data
{
    public static partial class ClientData
    {
        private static Dictionary<string, ClientMapTheme> _themes;
        private static Dictionary<string, List<ClientGate>> _gates;
        private static readonly ClientMapTheme DefaultTheme = ClientMapTheme.Parse(
            "", "#6B8E4E #9BD45A #A0703C #9AB8CC", "", "");

        public static string ItemName(string itemId) => GetItemDisplayName(itemId);

        public static ClientMapTheme MapTheme(string mapId)
        {
            if (_themes == null)
            {
                _themes = new Dictionary<string, ClientMapTheme>();
                LoadThemes("map_thong_so_lop1");
                LoadThemes("map_thong_so_lop2");
            }

            return _themes.TryGetValue(mapId, out ClientMapTheme theme) ? theme : DefaultTheme;
        }

        private static void LoadThemes(string file)
        {
            List<List<string>> rows = ReadRows(file);
            if (rows.Count == 0) return;
            int map = rows[0].IndexOf("map_id");
            int colors = rows[0].IndexOf("mau_chu_dao");
            int overlay = rows[0].IndexOf("lop_phu");
            int ambient = rows[0].IndexOf("khong_khi");
            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                foreach (string id in ReadCell(row, map).Split(';'))
                {
                    if (_themes.ContainsKey(id)) continue;
                    ClientMapTheme theme = ClientMapTheme.Parse(id, ReadCell(row, colors),
                        ReadCell(row, overlay), ReadCell(row, ambient));
                    if (theme.Palette.Length >= 3) _themes.Add(id, theme);
                }
            }
        }

        public static IReadOnlyList<ClientGate> GatesOf(string mapId)
        {
            if (_gates == null)
            {
                _gates = new Dictionary<string, List<ClientGate>>();
                List<List<string>> rows = ReadRows("map_gate");
                for (int i = 1; i < rows.Count; i++)
                {
                    AddGate(rows[0], rows[i], "a", "b");
                    if (ReadCell(rows[i], rows[0].IndexOf("hai_chieu")) == "1")
                        AddGate(rows[0], rows[i], "b", "a");
                }
            }

            if (_gates.TryGetValue(mapId, out List<ClientGate> list)) return list;
            return System.Array.Empty<ClientGate>();
        }

        private static void AddGate(List<string> header, List<string> row, string from, string to)
        {
            string id = ReadCell(row, header.IndexOf("map_" + from));
            int x = ParseIntOrDefault(ReadCell(row, header.IndexOf("x_" + from)), 0);
            int y = ParseIntOrDefault(ReadCell(row, header.IndexOf("y_" + from)), 0);
            if (!_gates.TryGetValue(id, out List<ClientGate> list))
                _gates[id] = list = new List<ClientGate>();
            list.Add(new ClientGate
            {
                Position = new Vector2(x + 0.5f, MapSize(id).y - y - 0.5f),
                Direction = ReadCell(row, header.IndexOf("huong_" + from)),
                Destination = ReadCell(row, header.IndexOf("map_" + to)),
                Level = ParseIntOrDefault(ReadCell(row, header.IndexOf("level_mo")), 0)
            });
        }
    }
}
