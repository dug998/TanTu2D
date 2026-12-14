using System.Collections.Generic;

namespace Game.Server.Data
{
    /// <summary>Một dòng map.csv cần cho server: kích thước theo ô.</summary>
    public sealed class MapDef
    {
        public MapDef(string id, string name, int width, int height)
        {
            Id = id;
            Name = name;
            Width = width;
            Height = height;
        }

        public string Id { get; }
        public string Name { get; }
        public int Width { get; }
        public int Height { get; }
        public int LevelMin { get; set; }
        public string LeaderName { get; set; } = "";
        public int LeaderTier { get; set; }
        public List<GateDef> Gates { get; } = new List<GateDef>();

        /// <summary>Cột map.loai (THON, THANH, TONG, BAI…).</summary>
        public string Loai { get; set; } = "";

        /// <summary>Tâm ô theo trục X từ tọa độ CSV (ô nguyên, gốc trên-trái).</summary>
        public float CsvToWorldX(int csvX) => csvX + 0.5f;

        /// <summary>
        /// Tâm ô theo trục Y: CSV đặt gốc trên-trái, y tăng xuống (thiet_ke_map_lop1.md);
        /// thế giới đặt gốc dưới-trái, y tăng lên (TU_QUYET M0). Chỉ quy đổi ở đây.
        /// </summary>
        public float CsvToWorldY(int csvY) => Height - csvY - 0.5f;
    }
}
