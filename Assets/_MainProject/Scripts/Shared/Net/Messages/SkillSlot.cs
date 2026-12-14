namespace Game.Shared.Net.Messages
{
    /// <summary>Thông tin một chiêu thức của nhân vật và thời gian hồi chiêu còn lại.</summary>
    public struct SkillSlot
    {
        public string SkillId;
        public byte Level;
        public int CdRemainMs;
    }
}
