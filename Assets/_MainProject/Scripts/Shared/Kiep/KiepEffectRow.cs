namespace Game.Shared.Kiep
{
    /// <summary>Một dòng hiệu ứng thẻ Thiên Kiếp (EF_TK_*) từ effect.csv.</summary>
    public sealed class KiepEffectRow
    {
        public string Id { get; set; }
        public string Loai { get; set; }
        public string MucTieu { get; set; }

        /// <summary>Giá trị hiệu ứng (gia_tri_lv1 trong effect.csv).</summary>
        public int GiaTri { get; set; }

        public int TiLeBp { get; set; }
        public int SoLan { get; set; }
        public string ChiSo { get; set; }
        public string DieuKien { get; set; }
        public int DieuKienThamSo { get; set; }
        public int SoDot { get; set; }
        public int TreDot { get; set; }
        public string MoTa { get; set; }
    }
}
