namespace Game.Shared.Cultivation
{
    /// <summary>Tu vi của một nhân vật: cấp, thanh tu vi tầng hiện tại, kho tích trữ, tích lũy phá chướng.</summary>
    public sealed class CultivationState
    {
        public int Level;

        /// <summary>Tu vi đã có trên thanh của tầng hiện tại (0 … tu vi cần lên cấp kế).</summary>
        public long TuVi;

        /// <summary>Tu vi tích trữ khi bị chặn (file 02 §2), đổ vào tầng mới khi qua điểm chặn.</summary>
        public long TichTru;

        /// <summary>Tích lũy phá chướng ở bình cảnh đang đứng, về 0 khi thành công.</summary>
        public int PhaChuongTichLuyBp;

        /// <summary>Số lần độ kiếp thất bại ở cảnh giới đang chờ (kinh nghiệm độ kiếp, file 02 §3.4), về 0 khi thành công.</summary>
        public int KiepThatBai;
    }
}
