using System;

namespace Game.Shared.Skill
{
    /// <summary>Chuyển đổi chuỗi cột hinh_dang trong skill.csv sang <see cref="SkillShape"/>.</summary>
    public static class SkillShapes
    {
        /// <summary>Phân tích mã dạng kỹ năng; ném <see cref="FormatException"/> nếu không hợp lệ.</summary>
        public static SkillShape Parse(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                throw new FormatException("Mã dạng kỹ năng không được để trống.");
            }

            switch (raw.Trim().ToUpperInvariant())
            {
                case "DON":
                    return SkillShape.Don;
                case "THANG":
                    return SkillShape.Thang;
                case "NON":
                    return SkillShape.Non;
                case "TRON_QUANH":
                    return SkillShape.TronQuanh;
                case "TRON_DIEM":
                    return SkillShape.TronDiem;
                case "LUOT":
                    return SkillShape.Luot;
                case "BUFF":
                    return SkillShape.Buff;
                case "HOI":
                    return SkillShape.Hoi;
                case "TRIEU_HOI":
                    return SkillShape.TrieuHoi;
                case "BI_DONG":
                    return SkillShape.BiDong;
                default:
                    throw new FormatException($"Mã dạng kỹ năng không hợp lệ: '{raw}'.");
            }
        }
    }
}
