using System;

namespace Game.Client.Rig
{
    /// <summary>Sự kiện gắn tại một khung cụ thể trong clip hoạt ảnh (docs/A0_KY_THUAT.md §6).</summary>
    [Serializable]
    public sealed class RigEventDef
    {
        public int k;
        public string ten;
    }
}
