namespace Game.Shared.Combat
{
    /// <summary>Dữ liệu đầu vào cho một lần tính sát thương.</summary>
    public class DamageInput
    {
        public StatBlock Attacker { get; set; }
        public StatBlock Defender { get; set; }

        /// <summary>Level nội bộ của người đánh (0–63).</summary>
        public int AttackerLevel { get; set; }

        /// <summary>Chỉ số đại cảnh giới của người đánh (0 = Phàm nhân … 7 = Vấn Đỉnh).</summary>
        public int AttackerRealm { get; set; }

        /// <summary>Chỉ số đại cảnh giới của mục tiêu (0 = Phàm nhân … 7 = Vấn Đỉnh).</summary>
        public int DefenderRealm { get; set; }

        public Element AttackerElement { get; set; }
        public Element DefenderElement { get; set; }

        /// <summary>Hệ số kỹ năng theo bp (mặc định 10000 = 100%).</summary>
        public int SkillCoefBp { get; set; } = StatBlock.BaseBp;

        /// <summary>Sát thương phẳng cộng thêm của kỹ năng.</summary>
        public long SkillFlat { get; set; }

        /// <summary>Kỹ năng luôn trúng (bỏ qua bước 1 và không rút số ngẫu nhiên cho trúng).</summary>
        public bool AlwaysHit { get; set; }

        /// <summary>True khi người đánh người (PvP).</summary>
        public bool Pvp { get; set; }

        /// <summary>Hệ số sát thương PvP của phái người đánh theo bp (mặc định 10000, nội suy từ pvp_he_so.csv).</summary>
        public int PvpSectBp { get; set; } = StatBlock.BaseBp;
    }
}
