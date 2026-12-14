using System;

namespace Game.Shared.Skill
{
    /// <summary>Một dòng kỹ năng từ skill.csv (file 03 §2.1–2.7).</summary>
    public sealed class SkillRow
    {
        public string Id { get; set; }
        public string SectId { get; set; }

        /// <summary>Ô kỹ năng (cột o: A01..A08, P01..P04).</summary>
        public string Slot { get; set; }

        /// <summary>True khi loai == "CHU_DONG", false khi là công pháp bị động.</summary>
        public bool Active { get; set; }

        public int MoLevel { get; set; }
        public string ChanTruyen { get; set; }
        public SkillShape Shape { get; set; }

        /// <summary>Kiểu chọn mục tiêu (ENEMY, POINT, SELF, ALLY_OR_SELF, PARTY, DEAD_ALLY).</summary>
        public string Chon { get; set; }

        public int TamX100 { get; set; }
        public int RongX100 { get; set; }
        public int BanKinhX100 { get; set; }
        public int GocDo { get; set; }
        public int SoVung { get; set; }
        public bool Xuyen { get; set; }

        /// <summary>Hướng lướt (TOI, LUI hoặc rỗng).</summary>
        public string HuongLuot { get; set; }

        public int LinhLucBp { get; set; }
        public int CdMs { get; set; }
        public int VanChieuMs { get; set; }
        public int FrameTrung { get; set; }
        public string[] Effects { get; set; } = Array.Empty<string>();
        public string[] EffectsBiDong { get; set; } = Array.Empty<string>();
        public string Vfx { get; set; }
        public string SfxCast { get; set; }
        public string SfxHit { get; set; }
        public string Icon { get; set; }
        public string Ten { get; set; }
    }
}
