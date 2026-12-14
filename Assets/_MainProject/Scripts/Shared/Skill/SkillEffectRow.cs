namespace Game.Shared.Skill
{
    /// <summary>Một dòng hiệu ứng kỹ năng từ effect.csv (ô trống trong CSV bằng 0 hoặc null/rỗng).</summary>
    public sealed class SkillEffectRow
    {
        public string Id { get; set; }
        public string Loai { get; set; }
        public string MucTieu { get; set; }
        public int GiaTriLv1 { get; set; }
        public int GiaTriLv10 { get; set; }
        public int ThoiGianLv1Ms { get; set; }

        /// <summary>Thời gian hiệu lực cấp 10 (ms); bằng 0 nghĩa là không đổi theo cấp (dùng ThoiGianLv1Ms).</summary>
        public int ThoiGianLv10Ms { get; set; }

        public int TiLeBp { get; set; }
        public int SoLan { get; set; }
        public int ChuKyMs { get; set; }
        public int BanKinhX100 { get; set; }
        public int KhoangCachX100 { get; set; }
        public string ChiSo { get; set; }
        public string BuffId { get; set; }
        public string KieuSt { get; set; }
        public int BoQuaThuBp { get; set; }
        public string ZoneHinh { get; set; }

        /// <summary>Danh sách mã effect con của hiệu ứng ZONE.</summary>
        public string Con { get; set; }

        public string DieuKien { get; set; }
        public string DieuKienThamSo { get; set; }
        public string MoTa { get; set; }
    }
}
