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
    }
}
