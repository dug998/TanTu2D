using System;

namespace Game.Client.Rig
{
    /// <summary>Một kênh hoạt ảnh (xoay, x hoặc y) tác động lên một xương (docs/A0_KY_THUAT.md §6).</summary>
    [Serializable]
    public sealed class RigChannelDef
    {
        public string xuong;
        public string loai;
        public RigKeyDef[] khoa;
    }
}
