namespace Game.Shared.Net
{
    /// <summary>Tên lệnh theo file 27 §3. Kết quả thành công là "&lt;OP&gt;_OK", thất bại là <see cref="Error"/>.</summary>
    public static class Op
    {
        public const string OkSuffix = "_OK";

        public const string Hello = "HELLO";
        public const string Login = "LOGIN";
        public const string CharList = "CHAR_LIST";
        public const string CharCreate = "CHAR_CREATE";
        public const string CharEnter = "CHAR_ENTER";
        public const string EnterOk = "ENTER_OK";
        public const string Ping = "PING";

        public const string MoveInput = "MOVE_INPUT";
        public const string EntityMove = "ENTITY_MOVE";
        public const string EntitySpawn = "ENTITY_SPAWN";
        public const string EntityDespawn = "ENTITY_DESPAWN";
        public const string MapChange = "MAP_CHANGE";

        public const string Attack = "ATTACK";
        public const string Damage = "DAMAGE";
        public const string Death = "DEATH";
        public const string Revive = "REVIVE";

        public const string Cast = "CAST";
        public const string CastStart = "CAST_START";
        public const string BuffUpdate = "BUFF_UPDATE";
        public const string MpUpdate = "MP_UPDATE";
        public const string SectChoose = "SECT_CHOOSE";

        public const string CultivationUpdate = "CULTIVATION_UPDATE";
        public const string PhaChuongPreview = "PHACHUONG_PREVIEW";
        public const string PhaChuongDo = "PHACHUONG_DO";
        public const string KiepPreview = "KIEP_PREVIEW";
        public const string KiepStart = "KIEP_START";
        public const string KiepWave = "KIEP_WAVE";
        public const string KiepPick = "KIEP_PICK";
        public const string KiepResult = "KIEP_RESULT";

        public const string Notice = "NOTICE";
        public const string Error = "ERROR";
        public const string GmCommand = "GM_COMMAND";

        public static string Ok(string op) => op + OkSuffix;
    }
}
