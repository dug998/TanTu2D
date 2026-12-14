namespace Game.Shared.Skill
{
    /// <summary>Một dòng trạng thái buff/debuff từ buff.csv.</summary>
    public sealed class BuffRow
    {
        public string Id { get; set; }
        public string Nhom { get; set; }

        /// <summary>True khi tot_xau == "TOT" (buff có lợi), false khi là trạng thái xấu.</summary>
        public bool Tot { get; set; }

        public int TangToiDa { get; set; }

        /// <summary>Luật gắn lại (LAM_MOI, LAY_LON, CONG_TANG).</summary>
        public string LuatGanLai { get; set; }

        public bool GiaiTruDuoc { get; set; }
        public bool ChanDiChuyen { get; set; }
        public bool ChanDanhThuong { get; set; }
        public bool ChanThanThong { get; set; }
        public bool NgatVanChieu { get; set; }

        /// <summary>Xử lý khi gắn lên boss (BINH_THUONG, DOI_THANH_CHAM_50, MIEN).</summary>
        public string LenBoss { get; set; }

        public string ChiSo { get; set; }
        public int GioiHanTongBp { get; set; }
        public int TickMs { get; set; }
        public string TickLoai { get; set; }
        public string KieuSt { get; set; }
        public string Icon { get; set; }
        public string Vfx { get; set; }
        public string Ten { get; set; }
    }
}
