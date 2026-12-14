using System;

namespace Game.Shared.Item
{
    /// <summary>Một dòng chỉ số phụ trang bị từ dong_phu.csv (file 04 §2.4).</summary>
    public class SubStatRow
    {
        public string Id { get; set; }
        public string Ten { get; set; }

        /// <summary>Danh sách mã ô trang bị có thể ra dòng phụ này.</summary>
        public string[] ORa { get; set; } = Array.Empty<string>();

        public int MaxBac1 { get; set; }
        public int MaxBac7 { get; set; }

        /// <summary>Đơn vị giá trị (PCT_BP hoặc DIEM).</summary>
        public string DonVi { get; set; }

        public bool ChiPve { get; set; }
    }
}
