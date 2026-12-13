using System;

namespace Game.Client.Rig
{
    /// <summary>Một khung khóa (frame và giá trị) của kênh hoạt ảnh (docs/A0_KY_THUAT.md §6).</summary>
    [Serializable]
    public sealed class RigKeyDef
    {
        public int k;
        public float v;
    }
}
