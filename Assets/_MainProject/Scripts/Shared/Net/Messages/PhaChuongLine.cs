namespace Game.Shared.Net.Messages
{
    /// <summary>Một dòng cộng tỉ lệ trong PHACHUONG_PREVIEW: tên (text id) và bp.</summary>
    public struct PhaChuongLine
    {
        /// <summary>Dòng tích lũy phá chướng (file 02 §2.1).</summary>
        public const string TichLuy = "PHACHUONG_TICH_LUY";

        public string Ten;
        public int Bp;
    }
}
