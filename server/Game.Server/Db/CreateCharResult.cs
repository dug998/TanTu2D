namespace Game.Server.Db
{
    /// <summary>Kết quả tạo nhân vật: thành công kèm bản ghi, hoặc mã lỗi error_code.csv.</summary>
    public sealed class CreateCharResult
    {
        public PlayerRecord Player { get; set; }
        public string ErrorCode { get; set; }

        public bool Ok => ErrorCode == null;
    }
}
