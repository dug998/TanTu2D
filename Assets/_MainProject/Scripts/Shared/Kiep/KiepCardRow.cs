using System;

namespace Game.Shared.Kiep
{
    /// <summary>Một dòng thien_kiep_the.csv (file 02 §3.5).</summary>
    public sealed class KiepCardRow
    {
        public string Id { get; set; }
        public KiepCardKind Kind { get; set; }
        public bool Hiem { get; set; }
        public int TrongSo { get; set; }
        public KiepLimit Limit { get; set; }
        public int LimitCount { get; set; }
        public bool CanHoPhap { get; set; }

        /// <summary>Số đợt bị cấm xuất hiện; 0 là không cấm.</summary>
        public int CamODot { get; set; }

        public string[] Effects { get; set; } = Array.Empty<string>();
        public string Icon { get; set; }
        public string Ten { get; set; }
    }
}
