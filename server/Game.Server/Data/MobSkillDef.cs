using Game.Shared.Skill;

namespace Game.Server.Data
{
    public sealed record MobSkillDef(string Id, SkillShape Shape, float Length, float Width, float Radius,
        float Angle, int Points, int WarnMs, int CooldownMs, string[] Effects, string Vfx = "");
}
