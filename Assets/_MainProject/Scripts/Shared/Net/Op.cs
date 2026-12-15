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
        public const string MobSkillWarn = "MOB_SKILL_WARN";
        public const string MobSkillHit = "MOB_SKILL_HIT";
        public const string BossWarn = "BOSS_WARN";
        public const string BossState = "BOSS_STATE";
        public const string NpcTalk = "NPC_TALK";
        public const string QuestAccept = "QUEST_ACCEPT";
        public const string QuestSubmit = "QUEST_SUBMIT";
        public const string QuestUpdate = "QUEST_UPDATE";
        public const string QuestList = "QUEST_LIST";
        public const string MountRide = "MOUNT_RIDE";
        public const string NpcTeleport = "NPC_TELEPORT";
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

        public const string InvFull = "INV_FULL";
        public const string InvDelta = "INV_DELTA";
        public const string ItemUse = "ITEM_USE";
        public const string ItemEquip = "ITEM_EQUIP";
        public const string ItemUnequip = "ITEM_UNEQUIP";
        public const string Enhance = "ENHANCE";
        public const string LootSpawn = "LOOT_SPAWN";
        public const string LootDespawn = "LOOT_DESPAWN";
        public const string LootPick = "LOOT_PICK";
        public const string ShopOpen = "SHOP_OPEN";
        public const string ShopBuy = "SHOP_BUY";
        public const string NpcSell = "NPC_SELL";
        public const string CurrencyUpdate = "CURRENCY_UPDATE";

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
