namespace Game.Shared.Item
{
    /// <summary>Một dòng chỉ số phụ hoặc dòng đặc biệt trên trang bị.</summary>
    public struct SubStat
    {
        /// <summary>Mã dòng phụ (dong_id trong dong_phu.csv hoặc mã TIEN_*).</summary>
        public string Id { get; set; }

        /// <summary>Giá trị dòng (bp hoặc điểm tùy loại; 0 với dòng đặc biệt TIEN_*).</summary>
        public int Value { get; set; }

        /// <summary>Hệ ngũ hành (1..5 theo Element) khi Id là ELEM_RES; các dòng khác bằng 0.</summary>
        public byte Elem { get; set; }

        public SubStat(string id, int value, byte elem = 0)
        {
            Id = id;
            Value = value;
            Elem = elem;
        }
    }
}
