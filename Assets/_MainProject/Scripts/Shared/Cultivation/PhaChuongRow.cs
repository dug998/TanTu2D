namespace Game.Shared.Cultivation
{
    /// <summary>Một dòng pha_chuong.csv (file 02 §2.1). Tỉ lệ đơn vị bp (1/100%).</summary>
    public sealed class PhaChuongRow
    {
        public PhaChuongRow(string realmId, string dan, int tiLe34Bp, int tiLe67Bp, int tichLuyMoiLanBp, int tichLuyMaxBp, int giuThanhBp)
        {
            RealmId = realmId;
            Dan = dan;
            TiLe34Bp = tiLe34Bp;
            TiLe67Bp = tiLe67Bp;
            TichLuyMoiLanBp = tichLuyMoiLanBp;
            TichLuyMaxBp = tichLuyMaxBp;
            GiuThanhBp = giuThanhBp;
        }

        public string RealmId { get; }
        public string Dan { get; }
        public int TiLe34Bp { get; }
        public int TiLe67Bp { get; }
        public int TichLuyMoiLanBp { get; }
        public int TichLuyMaxBp { get; }

        /// <summary>Thất bại: thanh tu vi tầng hiện tại còn lại bao nhiêu bp.</summary>
        public int GiuThanhBp { get; }
    }
}
