using UnityEngine;

namespace Game.Client.Data
{
    /// <summary>Một dòng cấu hình hiệu ứng chiêu thức đọc từ vfx_spec.csv.</summary>
    public sealed class VfxSpecRow
    {
        public string Id;
        public string Hinh;
        public string KichThuoc;
        public Color MauChinh;
        public Color MauPhu;
        public int HitStopMs;
        public int RungManPx;
    }
}
