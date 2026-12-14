using System;
using System.Collections.Generic;
using System.IO;
using Game.Server.Logging;
using Game.Shared.Map;

namespace Game.Server.Data
{
    public sealed class MapLayoutStore
    {
        private readonly Dictionary<string, MapLayout> _layouts = new Dictionary<string, MapLayout>();

        public bool TryGet(string mapId, out MapLayout layout) => _layouts.TryGetValue(mapId, out layout);

        public void Add(MapLayout layout) => _layouts.Add(layout.MapId, layout);

        public void Load(string dir)
        {
            _layouts.Clear();
            if (string.IsNullOrWhiteSpace(dir))
            {
                for (var parent = new DirectoryInfo(AppContext.BaseDirectory); parent != null; parent = parent.Parent)
                {
                    dir = Path.Combine(parent.FullName, "Assets", "_MainProject", "Resources", "Maps");
                    if (Directory.Exists(dir))
                    {
                        break;
                    }
                }
            }

            if (!Directory.Exists(dir))
            {
                ServerLog.Warn("MAP", "Không thấy thư mục bố cục, chỉ giới hạn biên map.");
                return;
            }

            foreach (string path in Directory.EnumerateFiles(dir, "MAP_*.txt"))
            {
                try
                {
                    MapLayout layout = MapLayout.Parse(File.ReadAllText(path));
                    if (layout.MapId != Path.GetFileNameWithoutExtension(path))
                    {
                        throw new FormatException("Mã map không trùng tên tệp");
                    }

                    Add(layout);
                }
                catch (Exception ex) when (ex is IOException or FormatException or ArgumentException or UnauthorizedAccessException or OverflowException)
                {
                    ServerLog.Error("MAP", $"{path}: {ex.Message}");
                }
            }

            ServerLog.Info("MAP", $"Đã nạp {_layouts.Count} bố cục map");
        }
    }
}
