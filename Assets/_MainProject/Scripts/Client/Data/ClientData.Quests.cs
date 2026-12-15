using System.Collections.Generic;

namespace Game.Client.Data
{
    public static partial class ClientData
    {
        internal static readonly List<(string id, int level)> Destinations = new List<(string, int)>();
        internal static readonly Dictionary<string, (string name, int level, string prior, string start, string end)> Quests =
            new Dictionary<string, (string, int, string, string, string)>();
        internal static readonly Dictionary<(string, int), (string kind, string target, string map, int x, int y, string text)> Objectives =
            new Dictionary<(string, int), (string, string, string, int, int, string)>();

        internal static void LoadQuests()
        {
            if (Quests.Count > 0) return;
            var layer = new HashSet<string>();
            foreach (var row in ReadRows("lop_noi_dung"))
                if (ReadCell(row, 3) == "1") layer.Add(ReadCell(row, 0));

            foreach (var row in ReadRows("map"))
            {
                string id = ReadCell(row, 0);
                string kind = ReadCell(row, 1);
                if (layer.Contains(id) && (kind == "BAI" || kind == "THANH" || kind == "THON"))
                    Destinations.Add((id, ParseIntOrDefault(ReadCell(row, 3), 0)));
            }
            foreach (var row in ReadRows("quest"))
            {
                string id = ReadCell(row, 0);
                if (layer.Contains(id))
                    Quests[id] = (ReadCell(row, 8), ParseIntOrDefault(ReadCell(row, 3), 0),
                        ReadCell(row, 4), ReadCell(row, 5), ReadCell(row, 6));
            }
            foreach (var row in ReadRows("quest_objective"))
            {
                string id = ReadCell(row, 0);
                if (!Quests.ContainsKey(id)) continue;
                int step = ParseIntOrDefault(ReadCell(row, 1), 0);
                string text = ReadCell(row, 9);
                int count = text.IndexOf("(0/", System.StringComparison.Ordinal);
                Objectives[(id, step)] = (ReadCell(row, 2), ReadCell(row, 3), ReadCell(row, 5),
                    ParseIntOrDefault(ReadCell(row, 6), -1), ParseIntOrDefault(ReadCell(row, 7), -1),
                    count < 0 ? text : text.Substring(0, count).TrimEnd());
            }
        }
    }
}
