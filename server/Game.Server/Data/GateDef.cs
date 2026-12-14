namespace Game.Server.Data
{
    /// <summary>Một chiều cổng. Tọa độ nguồn và đích đều là ô CSV.</summary>
    public sealed record GateDef(int X, int Y, MapDef Destination, int DestX, int DestY, string Direction, int LevelMin);
}
