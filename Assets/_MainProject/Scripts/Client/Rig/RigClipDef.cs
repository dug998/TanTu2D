using System;

namespace Game.Client.Rig
{
    /// <summary>Định nghĩa một clip hoạt ảnh của bộ xương (docs/A0_KY_THUAT.md §6).</summary>
    [Serializable]
    public sealed class RigClipDef
    {
        public string ten;
        public int soKhung;
        public bool lap;
        public RigChannelDef[] kenh;
        public RigEventDef[] suKien;
    }
}
