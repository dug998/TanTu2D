using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Game.Shared.Map;
using Xunit;

namespace Game.Tests
{
    public sealed class MapLayoutTests
    {
        private static readonly string[] Layer1MapIds =
        {
            "MAP_001", "MAP_101", "MAP_002", "MAP_003", "MAP_005", "MAP_006",
            "MAP_102", "MAP_103", "MAP_104", "MAP_201", "MAP_903", "MAP_910"
        };

        private const string SampleMapText =
            "# Bố cục mẫu 6x4\n" +
            "MAP MAP_TEST 6 4 TS_DQ\n" +
            "TANG\n" +
            "111111\n" +
            "000000\n" +
            "000000\n" +
            "000000\n" +
            "O\n" +
            "..#==.\n" +
            "###/##\n" +
            ".:~H~.\n" +
            ".xv...\n" +
            "OBJ OBJ_001_CO_THU 4 0 4 5 LANDMARK\n" +
            "OBJ DEC_TS_DQ_THAP_1 0 2 1 1 THAP\n" +
            "OBJ OBJ_001_GIENG 5 3 1 1 BIMAT\n";

        [Fact]
        public void Parse_ValidSmallMap_ReadsDimensionsCellsTiersAndObjects()
        {
            MapLayout layout = MapLayout.Parse(SampleMapText);

            Assert.Equal("MAP_TEST", layout.MapId);
            Assert.Equal(6, layout.Width);
            Assert.Equal(4, layout.Height);
            Assert.Equal("TS_DQ", layout.Tileset);

            Assert.Equal(1, layout.GetTier(0, 0));
            Assert.Equal(0, layout.GetTier(0, 1));
            Assert.Equal(0, layout.GetTier(-1, 0));

            Assert.Equal(MapCellKind.Vach, layout.GetKind(2, 0));
            Assert.Equal(MapCellKind.Duong, layout.GetKind(3, 0));
            Assert.Equal(MapCellKind.Vach, layout.GetKind(0, 1));
            Assert.Equal(MapCellKind.LoiNoi, layout.GetKind(3, 1));
            Assert.Equal(MapCellKind.San, layout.GetKind(1, 2));
            Assert.Equal(MapCellKind.Nuoc, layout.GetKind(2, 2));
            Assert.Equal(MapCellKind.Cau, layout.GetKind(3, 2));
            Assert.Equal(MapCellKind.VatCan, layout.GetKind(1, 3));
            Assert.Equal(MapCellKind.Vuc, layout.GetKind(2, 3));
            Assert.Equal(MapCellKind.Vach, layout.GetKind(99, 99));

            Assert.False(layout.IsWalkableCsv(2, 0));
            Assert.True(layout.IsWalkableCsv(3, 0));
            Assert.True(layout.IsWalkableCsv(3, 1));
            Assert.True(layout.IsWalkableCsv(3, 2));
            Assert.False(layout.IsWalkableCsv(2, 2));
            Assert.False(layout.IsWalkableCsv(1, 3));
            Assert.False(layout.IsWalkableCsv(2, 3));
            Assert.False(layout.IsWalkableCsv(-1, 0));

            Assert.Equal(3, layout.Objects.Count);
            Assert.Equal(new MapObjectPlacement("OBJ_001_CO_THU", 4, 0, 4, 5, MapObjectKind.Landmark), layout.Objects[0]);
            Assert.Equal(new MapObjectPlacement("DEC_TS_DQ_THAP_1", 0, 2, 1, 1, MapObjectKind.Thap), layout.Objects[1]);
            Assert.Equal(new MapObjectPlacement("OBJ_001_GIENG", 5, 3, 1, 1, MapObjectKind.BiMat), layout.Objects[2]);
        }

        [Fact]
        public void Parse_UnknownCellChar_ThrowsFormatExceptionWithLineNumber()
        {
            const string badText =
                "MAP MAP_ERR 3 2 TS_DQ\n" +
                "TANG\n" +
                "000\n" +
                "000\n" +
                "O\n" +
                "...\n" +
                ".?.\n";

            FormatException ex = Assert.Throws<FormatException>(() => MapLayout.Parse(badText));
            Assert.Contains("7", ex.Message);
        }

        [Fact]
        public void Parse_MissingCellRow_ThrowsFormatException()
        {
            const string missingRowText =
                "MAP MAP_ERR 3 2 TS_DQ\n" +
                "TANG\n" +
                "000\n" +
                "000\n" +
                "O\n" +
                "...\n";

            Assert.Throws<FormatException>(() => MapLayout.Parse(missingRowText));
        }

        [Fact]
        public void Parse_TierOutOfRange_ThrowsFormatExceptionWithLineNumber()
        {
            const string badTierText =
                "MAP MAP_ERR 3 2 TS_DQ\n" +
                "TANG\n" +
                "000\n" +
                "040\n" +
                "O\n" +
                "...\n" +
                "...\n";

            FormatException ex = Assert.Throws<FormatException>(() => MapLayout.Parse(badTierText));
            Assert.Contains("4", ex.Message);
        }

        [Fact]
        public void ToCollisionGrid_ConvertsCsvCoordinatesAndWalkability()
        {
            MapLayout layout = MapLayout.Parse(SampleMapText);
            CollisionGrid grid = layout.ToCollisionGrid();

            Assert.Equal(6, grid.Width);
            Assert.Equal(4, grid.Height);

            // Ô '#' ở CSV (2, 0) -> Solid ở lưới (2, H - 1) = (2, 3)
            Assert.Equal(CellType.Solid, grid.GetCell(2, layout.Height - 1));
            // Ô '=' ở CSV (3, 0) -> Empty ở lưới (3, H - 1) = (3, 3)
            Assert.Equal(CellType.Empty, grid.GetCell(3, layout.Height - 1));
            // Ô 'v' ở CSV (2, 3) -> Solid ở lưới (2, 0)
            Assert.Equal(CellType.Solid, grid.GetCell(2, 0));
            // Ô 'H' ở CSV (3, 2) -> Empty ở lưới (3, 1)
            Assert.Equal(CellType.Empty, grid.GetCell(3, 1));
        }

        [Fact]
        public void Serialize_RoundTripParse_ProducesIdenticalLayout()
        {
            MapLayout first = MapLayout.Parse(SampleMapText);
            string serialized = first.Serialize();
            MapLayout second = MapLayout.Parse(serialized);

            Assert.Equal(first.MapId, second.MapId);
            Assert.Equal(first.Width, second.Width);
            Assert.Equal(first.Height, second.Height);
            Assert.Equal(first.Tileset, second.Tileset);
            Assert.Equal(first.Objects.Count, second.Objects.Count);
            for (int i = 0; i < first.Objects.Count; i++)
            {
                Assert.Equal(first.Objects[i], second.Objects[i]);
            }

            for (int y = 0; y < first.Height; y++)
            {
                for (int x = 0; x < first.Width; x++)
                {
                    Assert.Equal(first.GetTier(x, y), second.GetTier(x, y));
                    Assert.Equal(first.GetKind(x, y), second.GetKind(x, y));
                }
            }

            Assert.Equal(serialized, second.Serialize());
        }

        [Fact]
        public void Parse_RealLayer1MapFiles_MatchMapCsvDimensions()
        {
            string repoRoot = FindRepoRoot();
            Assert.NotNull(repoRoot);
            string mapsDir = Path.Combine(repoRoot, "Assets", "_MainProject", "Resources", "Maps");
            string mapCsvPath = Path.Combine(repoRoot, "docs", "gdd", "data", "map.csv");
            Dictionary<string, (int Width, int Height, string Tileset)> expected = ReadMapCsvSpecs(mapCsvPath);

            for (int i = 0; i < Layer1MapIds.Length; i++)
            {
                string mapId = Layer1MapIds[i];
                string filePath = Path.Combine(mapsDir, mapId + ".txt");
                Assert.True(File.Exists(filePath), $"Thiếu file bố cục map: {filePath}");

                string content = File.ReadAllText(filePath);
                MapLayout layout = MapLayout.Parse(content);

                Assert.True(expected.TryGetValue(mapId, out (int Width, int Height, string Tileset) spec), $"Thiếu {mapId} trong map.csv");
                Assert.Equal(mapId, layout.MapId);
                Assert.Equal(spec.Width, layout.Width);
                Assert.Equal(spec.Height, layout.Height);
                Assert.Equal(spec.Tileset, layout.Tileset);

                CollisionGrid grid = layout.ToCollisionGrid();
                Assert.Equal(spec.Width, grid.Width);
                Assert.Equal(spec.Height, grid.Height);
            }
        }

        private static string FindRepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "Assets")))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }

            return null;
        }

        private static Dictionary<string, (int Width, int Height, string Tileset)> ReadMapCsvSpecs(string csvPath)
        {
            var result = new Dictionary<string, (int Width, int Height, string Tileset)>(StringComparer.Ordinal);
            string[] lines = File.ReadAllLines(csvPath);
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 8)
                {
                    continue;
                }

                string mapId = cols[0].Trim();
                string tileset = cols[5].Trim();
                int width = int.Parse(cols[6].Trim(), CultureInfo.InvariantCulture);
                int height = int.Parse(cols[7].Trim(), CultureInfo.InvariantCulture);
                result[mapId] = (width, height, tileset);
            }

            return result;
        }
    }
}
