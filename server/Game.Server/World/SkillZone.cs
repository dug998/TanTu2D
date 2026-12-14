using System;
using Game.Shared.Model;

namespace Game.Server.World
{
    /// <summary>Vùng hiệu ứng kỹ năng tồn tại trên map theo thời gian (vệt lửa, vùng băng…).</summary>
    public sealed class SkillZone
    {
        public long OwnerId { get; set; }
        public string ZoneHinh { get; set; }
        public Vec2 Origin { get; set; }
        public Vec2 Dir { get; set; }
        public float Length { get; set; }
        public float Width { get; set; }
        public float Radius { get; set; }
        public long ExpireMs { get; set; }
        public long NextTickMs { get; set; }
        public int IntervalMs { get; set; }
        public string[] ChildEffectIds { get; set; } = Array.Empty<string>();
        public int SkillLevel { get; set; }
    }
}
