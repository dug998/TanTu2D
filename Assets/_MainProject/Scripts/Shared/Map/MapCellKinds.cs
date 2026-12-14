using System;

namespace Game.Shared.Map
{
    /// <summary>Chuyển đổi ký tự và kiểm tra đi được cho <see cref="MapCellKind"/>.</summary>
    public static class MapCellKinds
    {
        public static char ToChar(MapCellKind kind)
        {
            switch (kind)
            {
                case MapCellKind.Nen: return '.';
                case MapCellKind.Duong: return '=';
                case MapCellKind.San: return ':';
                case MapCellKind.LoiNoi: return '/';
                case MapCellKind.Cau: return 'H';
                case MapCellKind.Vach: return '#';
                case MapCellKind.Nuoc: return '~';
                case MapCellKind.Vuc: return 'v';
                case MapCellKind.VatCan: return 'x';
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, "Loại ô địa hình không hợp lệ.");
            }
        }

        public static bool TryParse(char symbol, out MapCellKind kind)
        {
            switch (symbol)
            {
                case '.': kind = MapCellKind.Nen; return true;
                case '=': kind = MapCellKind.Duong; return true;
                case ':': kind = MapCellKind.San; return true;
                case '/': kind = MapCellKind.LoiNoi; return true;
                case 'H': kind = MapCellKind.Cau; return true;
                case '#': kind = MapCellKind.Vach; return true;
                case '~': kind = MapCellKind.Nuoc; return true;
                case 'v': kind = MapCellKind.Vuc; return true;
                case 'x': kind = MapCellKind.VatCan; return true;
                default:
                    kind = MapCellKind.Vach;
                    return false;
            }
        }

        public static bool IsWalkable(MapCellKind kind)
        {
            switch (kind)
            {
                case MapCellKind.Nen:
                case MapCellKind.Duong:
                case MapCellKind.San:
                case MapCellKind.LoiNoi:
                case MapCellKind.Cau:
                    return true;
                default:
                    return false;
            }
        }
    }
}
