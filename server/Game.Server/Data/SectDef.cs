using Game.Shared.Combat;

namespace Game.Server.Data
{
    /// <summary>Một dòng sect.csv cần cho chiến đấu: hệ, kiểu đánh (cận/xa), hệ số đánh thường, tốc chạy.</summary>
    public sealed class SectDef
    {
        public SectDef(string id, Element element, bool ranged, int normalAttackBp, int speedBp)
        {
            Id = id;
            Element = element;
            Ranged = ranged;
            NormalAttackBp = normalAttackBp;
            SpeedBp = speedBp;
        }

        public string Id { get; }
        public Element Element { get; }

        /// <summary>Phái đánh xa (kieu_danh = XA): tầm đánh thường 5 ô thay vì 1,5 ô (file 01 §3).</summary>
        public bool Ranged { get; }

        public int NormalAttackBp { get; }
        public int SpeedBp { get; }
    }
}
