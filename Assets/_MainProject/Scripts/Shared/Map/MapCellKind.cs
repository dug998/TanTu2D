namespace Game.Shared.Map
{
    /// <summary>Loại ô địa hình trong bố cục map. Không đổi giá trị số đã chốt.</summary>
    public enum MapCellKind : byte
    {
        Nen = 0,
        Duong = 1,
        San = 2,
        LoiNoi = 3,
        Cau = 4,
        Vach = 5,
        Nuoc = 6,
        Vuc = 7,
        VatCan = 8
    }
}
