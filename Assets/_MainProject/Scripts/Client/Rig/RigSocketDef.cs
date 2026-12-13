using System;

namespace Game.Client.Rig
{
    /// <summary>Dữ liệu một ổ gắn trang bị hoặc hiệu ứng trong file khuôn JSON (docs/A0_KY_THUAT.md §3).</summary>
    [Serializable]
    public sealed class RigSocketDef
    {
        public string ten;
        public string xuong;
        public float x;
        public float y;
    }
}
