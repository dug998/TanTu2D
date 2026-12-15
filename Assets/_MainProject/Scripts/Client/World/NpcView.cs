using Game.Client.Data;
using Game.Client.Map;
using Game.Client.Rig;
using UnityEngine;

namespace Game.Client.World
{
    public sealed class NpcView : MonoBehaviour
    {
        private Transform _body;
        private SpriteRenderer _image;
        private CharacterRig _rig;
        private float _faceUntil;
        internal Sprite Portrait => _image.sprite;

        internal void FacePlayer(float x)
        {
            if (Row.Id == "NPC_005") return;
            if (_rig != null) _rig.SetFacingRight(x >= Row.WorldX);
            else _image.flipX = x < Row.WorldX;
            _faceUntil = Time.time + 5;
        }
        private TextMesh _mark;
        public ClientNpcRow Row { get; private set; }
        public Vector2 Position => new Vector2(Row.WorldX, Row.WorldY);

        internal void Init(ClientNpcRow row, MapSprites sprites)
        {
            Row = row;
            transform.localPosition = Position;
            var body = new GameObject("Than").AddComponent<SpriteRenderer>();
            _image = body;
            _body = body.transform;
            _body.SetParent(transform, false);
            bool village = row.MapId == "MAP_001";
            body.sprite = village ? sprites.VillagePortrait(row.Id) : sprites.Person(row.HasFunction("SHOP"));
            if (village && row.Id != "NPC_005")
            {
                var animator = RigBuilder.CreateCharacter(transform, "DanLang", RigBuilder.RigHuman,
                    RigBuilder.AnimHuman, RigBuilder.SheetGrayHuman);
                if (animator != null)
                {
                    _rig = animator.GetComponent<CharacterRig>();
                    _rig.SetSheet(PartSheet.Village(row.Id, 0));
                    _rig.SetSortingBase(EntityAvatar.SortOrder(row.WorldY));
                    _rig.SetFacingRight(row.Huong != "TRAI");
                    if (row.Id == "NPC_004") _rig.transform.localScale *= 0.82f;
                    body.enabled = false;
                }
            }
            body.flipX = row.Huong == "TRAI";
            body.sortingOrder = EntityAvatar.SortOrder(row.WorldY);
            MapView.Label(transform, row.Ten, Vector2.up * (village ? 1.71f : 2f), 0.057f, MapPixels.Rgb(0xFFF2B3));
            MapView.Label(transform, Caption(row.ChucNang), Vector2.up * (village ? 1.41f : 1.7f), 0.045f, MapPixels.Rgb(0xD8DEE6));
            _mark = MapView.Label(transform, "", Vector2.up * (village ? 2.05f : 2.4f), 0.09f, Color.white);
            gameObject.SetActive(string.IsNullOrEmpty(row.VisibleQuest));
        }

        private static string Caption(string functions)
        {
            string[] list = functions.Split(';');
            for (int i = 0; i < list.Length; i++)
            {
                list[i] = list[i].Trim() switch
                {
                    "SHOP" => "Cửa hàng", "QUEST" => "Nhiệm vụ", "TELEPORT" => "Truyền tống",
                    "SECT_GUIDE" => "Dẫn đường", "SECT_SELECT" => "Chọn phái", "TUTORIAL" => "Hướng dẫn",
                    "STORAGE" => "Kho đồ", "UPGRADE" => "Cường hóa", "ALCHEMY" => "Luyện đan",
                    "GUILD" => "Bang hội", "ARENA" => "Đấu trường", "DUNGEON_ENTRY" => "Phó bản",
                    "BOUNTY" => "Treo thưởng", "MARKET" => "Chợ", "AUCTION" => "Đấu giá",
                    "PARTY_FINDER" => "Tìm đội", "RANKING" => "Xếp hạng", "EVENT" => "Sự kiện",
                    "FERRY" => "Đò", "RESPAWN_POINT" => "Hồi sinh", "STATE" => "Quốc gia",
                    "SECT_WAR" => "Tông chiến", "WARZONE_ENTRY" => "Chiến trường",
                    "TOWER_ENTRY" => "Tháp", "ANCIENT_ARRAY" => "Cổ trận", "VIP_MAP_ENTRY" => "Khu VIP",
                    _ => "Trò chuyện"
                };
            }
            return string.Join(" · ", list);
        }

        internal void SetMark(byte mark)
        {
            _mark.text = mark == 1 ? "!" : mark == 2 || mark == 3 ? "?" : "";
            _mark.color = mark == 3 ? MapPixels.Rgb(0x9A948A) : MapPixels.Rgb(0xE8C547);
        }

        private void Update()
        {
            if (_faceUntil > 0 && Time.time >= _faceUntil)
            {
                _faceUntil = 0;
                if (_rig != null) _rig.SetFacingRight(Row.Huong != "TRAI");
                else _image.flipX = Row.Huong == "TRAI";
            }
            if (_rig != null || Row.Id == "NPC_005") return;
            _body.localScale = new Vector3(1, 1 + 0.02f * Mathf.Sin(Time.time * 2 + Row.WorldX), 1);
        }
    }
}
