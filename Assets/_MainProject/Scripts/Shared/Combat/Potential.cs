namespace Game.Shared.Combat
{
    /// <summary>4 chỉ số tiềm năng do người chơi tự cộng điểm.</summary>
    public class Potential
    {
        public int Luc { get; set; }
        public int Than { get; set; }
        public int ThanPhap { get; set; }
        public int CanCot { get; set; }

        public Potential()
        {
        }

        public Potential(int luc, int than, int thanPhap, int canCot)
        {
            Luc = luc;
            Than = than;
            ThanPhap = thanPhap;
            CanCot = canCot;
        }
    }
}
