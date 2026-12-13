using System;

namespace Game.Client.Rig
{
    /// <summary>Dữ liệu một bộ phận sprite và vị trí ô trên tờ bộ phận (docs/A0_KY_THUAT.md §3).</summary>
    [Serializable]
    public sealed class RigPartDef
    {
        public string ten;
        public string xuong;
        public int z;
        public int oX;
        public int oY;
        public float khopX;
        public float khopY;
        public int khungX;
        public int khungY;
        public int rong;
        public int cao;
    }
}
