using System;

namespace Game.Client.Rig
{
    /// <summary>Dữ liệu một xương trong file khuôn JSON (docs/A0_KY_THUAT.md §3).</summary>
    [Serializable]
    public sealed class RigBoneDef
    {
        public string ten;
        public string cha;
        public float x;
        public float y;
    }
}
