# Việc M4-G3: server nhiệm vụ lớp 1 (26 nhiệm vụ), nói chuyện NPC, tân thủ + kỳ ngộ 3 phút, tọa kỵ Lừa xám + test

Đã có (dùng, không đổi logic): từ M4-G2 `NPC_TELEPORT`, `CanEnterInstance`, `LeaveInstance`, cổng; `World/PlayerItems.cs` (`GiveItem`, `TakeItem`, `GiveLinhThach`, sinh trang bị), `World/PlayerProgress.cs` (tu vi, phá chướng), `World/PlayerSkills.cs`, `World/MapInstance.cs` (chết quái), `World/LootFlow.cs` (nhặt), `World/GameWorld.cs` (chọn phái `SectChoose`, `ItemEquip`, `ItemUse`), `Db/PlayerStore.cs` + `PlayerSave.cs` (lưu), `server/sql/04_player_vat_pham.sql` (mẫu file SQL bổ sung).
Thiết kế: `docs/gdd/07_npc_nhiem_vu.md` (§3b.2 ngày đầu, bảng nhiệm vụ chính), `docs/gdd/27_giao_thuc.md` (Nhiệm vụ: `QUEST_ACCEPT`, `QUEST_SUBMIT`, `QUEST_UPDATE`, `NPC_TALK`), `docs/gdd/so_quyet_dinh.md` Q71 (tàn hồn ngọc bội), Q99.
Dữ liệu `docs/gdd/data/`: `quest.csv`, `quest_objective.csv`, `quest_reward.csv`, `npc.csv`, `npc_dialogue.csv`, `tan_hon_loi.csv`, `level_exp.csv` (`tu_vi_moi_gio_qd`), `toa_ky_v11.csv`, `lop_noi_dung.csv` (lop = 1).
Bảng người chơi có sẵn trong `docs/gdd/sql/player_schema.sql`: `player_quest(trang_thai NHAN|XONG|TRA, tien_do JSON)`, `player_mount(dang_cuoi)`.

**Phạm vi lớp 1 = 26 nhiệm vụ:** `QST_TT_01..12`, `QST_MAIN_101..105`, `QST_MAIN_201`, `QST_L1_01`, `QST_L1_02`, `QST_SECT_KIM_1`, `QST_SECT_HOA_1`, `QST_SECT_THUY_1`, `QST_DAO_1` (+ `QST_SECT_THO_1`, `QST_SECT_MOC_1` nạp nhưng phái đó chưa mở). Nạp mọi dòng `quest*` nhưng chỉ phát nhiệm vụ có `lop_noi_dung.lop = 1`.

## 1. Dữ liệu – `Data/QuestData.cs` (+ các lớp dòng, một public type một file)
- `QuestDef` (id, chuoi, thu_tu, level_yc, quest_truoc, npc_nhan, npc_tra, tu_dong_nhan_tiep, ten), `QuestObjectiveDef` (stt, loai, doi_tuong, so_luong, map_id, x, y, ti_le_roi_bp, mo_ta), `QuestRewardDef` (loai, ma, so_luong, tham_so).
- NPC vai trò: `npc_nhan` / `npc_tra` / `doi_tuong` dạng `NPCR_<VAI_TRO>` = NPC có `vai_tro` đó **trong tông của người chơi** (`npc.sect_id`). `map_id = SECT_HOME` = map tông người chơi (như G2). Viết 1 hàm giải `ResolveNpc(player, code)`.
- Lời NPC: `npc_dialogue` (cau_1..3).

## 2. Trạng thái người chơi – `World/PlayerQuests.cs`
- Mỗi nhiệm vụ: trạng thái (NHAN đang làm / XONG đủ mục tiêu chờ trả / TRA đã trả), bước hiện tại (stt), tiến độ bước.
- Lưu `player_quest` (tien_do JSON `{"buoc":1,"dem":3}`) cùng lúc lưu người chơi có sẵn; nạp khi vào game.
- Tập tính năng đã mở (`UNLOCK`): bảng mới `player_unlock(player_id, feature_id, PRIMARY KEY)` trong `server/sql/05_player_nhiem_vu.sql`. Tọa kỵ dùng `player_mount`.
- Nhận nhiệm vụ: `QUEST_ACCEPT` (đứng trong 3 ô NPC nhận, đủ `level_yc`, đã TRA `quest_truoc`). Nhiệm vụ không có `npc_nhan` hoặc `tu_dong_nhan_tiep = 1` của nhiệm vụ trước → tự nhận ngay khi trả nhiệm vụ trước (chuỗi tân thủ chạy liền). Nhân vật mới tạo tự nhận `QST_TT_01`.
- Trả: `QUEST_SUBMIT` (đứng trong 3 ô NPC trả; không có `npc_tra` → tự trả khi XONG). Phát thưởng rồi TRA.
- Lỗi mới (thêm vào `ErrorCode`, Claude thêm dòng CSV): `NV_CHUA_DU_DIEU_KIEN`, `NV_CHUA_XONG`, `NV_KHONG_CO`; dùng `XA_NPC` có sẵn.

## 3. Mục tiêu – một bộ xử lý mỗi `loai` (bảng `Dictionary<string, IQuestObjectiveHandler>` hoặc switch gọi hàm riêng, không trộn)
Gọi từ các chỗ sự kiện đã có (hook 1 dòng ở mỗi chỗ: `QuestFlow.OnXxx(player, ...)`):
| loai | Khi nào tăng |
| --- | --- |
| TALK | `NPC_TALK` với đúng NPC (giải NPCR_) |
| KILL | quái `doi_tuong` chết, người được tính tu vi |
| COLLECT_DROP | khi bước đang chạy: quái **trên map `map_id`** chết → tung `ti_le_roi_bp` → rơi `doi_tuong` thuộc **riêng** người đó (dùng LootFlow, khóa chủ); tiến độ = số đang có trong túi (đếm lại khi nhặt / mất) |
| EQUIP_ANY | số ô trang bị đang mặc ≥ so_luong |
| USE_ITEM | dùng `doi_tuong` |
| CHOOSE_SECT | đã có phái (xong ngay nếu đã chọn) |
| MEDITATE | đứng yên trong 3 ô quanh điểm (map_id, x, y), mỗi giây +1 tới `so_luong` (giây); `doi_tuong` là tên điểm, bỏ qua |
| BREAKTHROUGH | cảnh giới ≥ `doi_tuong` |
| TELEPORT | `SECT_HOME`: đã vào map tông |
| LEARN_SKILL | có chiêu `doi_tuong` (A03 = chiêu chủ động thứ 3 của phái: tra mã chiêu thật theo phái, ví dụ `SKL_KIM_A03`) |
| JOIN_PARTY | lớp 1 chưa có tổ đội (M6): **tự xong** khi tới bước này, ghi chú |
| CLEAR_DUNGEON | gọi `QuestFlow.OnActivityCleared(player, actId)` (G4 gọi khi thắng boss / xong phó bản) |
| DELIVER_ITEM | `QUEST_SUBMIT` ở NPC trả: đủ đồ trong `doi_tuong` (`MAT_003:10;MAT_004:10`) thì trừ và xong |
| REACH | vào map `doi_tuong` (và tới gần x, y trong 4 ô nếu có) |
Mỗi lần tiến độ đổi → gửi `QUEST_UPDATE`. Bước xong → sang bước kế; hết bước → XONG (tự trả nếu không có NPC trả).

## 4. Thưởng – một bộ xử lý mỗi `loai`
ITEM (GiveItem; túi đầy → lỗi `TUI_DAY`, không trả), EQUIP_GEN (`bac=0;o=AO;pham=1` → sinh trang bị bằng hàm sinh có sẵn), TU_VI (`don_vi=phut_treo`: so_luong × `level_exp.tu_vi_moi_gio_qd` của level hiện tại / 60, cộng qua hàm cộng tu vi có sẵn), SKILL (A01/A02 → chiêu phái tương ứng, học như hàm học chiêu có sẵn), UNLOCK (thêm `player_unlock`), MOUNT (thêm `player_mount`, tự cưỡi nếu chưa cưỡi con nào), CURRENCY (`CUR_CONGHIEN` chưa có ví → log + bỏ qua, ghi chú), OUTFIT_TIER, TITLE: log + bỏ qua (lớp sau).

## 5. Nói chuyện NPC – `NPC_TALK(npc_id)` → `NPC_TALK_OK`
`Shared/Net/Messages/NpcTalkReq { NpcId }`, `NpcTalkOk { NpcId, Line, Quests: NpcQuestOption[] }`, `NpcQuestOption { QuestId, Name, State (0 nhận được, 1 đang làm, 2 trả được) }`. `Line` = một câu ngẫu nhiên `npc_dialogue`. Xa hơn 3 ô → `XA_NPC`.
`QuestAcceptReq { QuestId }`, `QuestSubmitReq { QuestId }`, `QuestUpdate { QuestId, Step, Progress, Target, State }` (State 0 NHAN, 1 XONG, 2 TRA), `QuestList { Items: QuestUpdate[] }` gửi khi vào game (op `QUEST_LIST`). Thêm Op, Write/Read, ca test codec.

## 6. Tân thủ + kỳ ngộ 3 phút (07 §3b.2, Q71, Q99)
- Nhân vật mới: xuất hiện ở bờ suối tầng 0 `MAP_001` (đọc 1 điểm hợp lý từ bố cục G1 – ô đi được tầng 0 gần (14, 24); đặt hằng trong config `NewbieSpawnX/Y` thay `SpawnX/Y` cũ).
- `MAP_001` không có bãi quái trong `spawn.csv`, nhưng kỳ ngộ cần "đánh 1 con quái nhỏ" ở bờ suối: `MapInstance` của `MAP_001` sinh thêm 3 con `MOB_001` bán kính 3 quanh điểm tân thủ, hồi 10 giây (config `NewbieMobId`, `NewbieMobCount`, `NewbieMobRespawnSec`; Claude ghi TU_QUYET).
- Kỳ ngộ: dữ liệu chưa có vật phẩm ngọc bội. Khi người chơi hạ con quái đầu tiên (map bất kỳ), server rơi một **đồ trên đất ảo** chỉ người đó thấy, `ItemId = "KYNGO_NGOCBOI"`, đặt ở bãi đá bờ suối nếu đang ở `MAP_001`, không thì chỗ quái chết. Nhặt (`LOOT_PICK`) không vào túi; thay vào đó gửi `Notice` kiểu `TanHon` (thêm vào **cuối** enum `NoticeKind`) với lời `tan_hon_loi` mốc `VAO_NGUNGKHI` (THL_01). Chỉ một lần mỗi nhân vật (lưu `player_unlock` `KYNGO_NGOCBOI`). Hằng mã đặt trong `QuestFlow`.
- Mỗi lần mở tính năng (UNLOCK) có lời tàn hồn tương ứng (`tan_hon_loi.moc`: MO_KY_NANG khi `FEAT_KYNANG`, MO_TREO_MAY `FEAT_TREO_MAY`, MO_TOA_KY_CHO `FEAT_TOAKY`, MO_TO_DOI `FEAT_NV_TODOI`) → `Notice TanHon`. Bảng ánh xạ moc ↔ feature đặt hằng có tên + chú thích.
- `QST_TT_09` (CHOOSE_SECT) chỉ hiện NPC_006 khi đang làm nhiệm vụ đó: cột `npc.hien_khi_quest` – gửi cho client trong `QuestList` là đủ (client ẩn/hiện ở G6).

## 7. Tọa kỵ Lừa xám
- `MOUNT_RIDE(mount_id | "" để xuống)` → `MOUNT_RIDE_OK`; chỉ cưỡi khi có `player_mount`; không cưỡi khi đang chiến đấu (trúng đòn / đánh trong 5 giây) → `DANG_CHIEN_DAU` (thêm nếu chưa có); bị đánh trúng thì tự xuống.
- Tốc chạy cưỡi: +20% với `loai = DAT` (thẻ tồn tại Lừa xám "+20% tốc chạy"; hằng có tên `MountDatSpeedBp = 2000`, chú thích nguồn). Áp qua hàm tính tốc hiện có.
- `EntityView` đã có `DisplaySet`? Nếu chưa: thêm `string MountId` vào **cuối** `EntityView` (sau phần G2 thêm) để client vẽ.

## 8. Test – `server/Game.Tests/QuestTests.cs` (ít nhất 12 ca)
Nhân vật mới có `QST_TT_01`; TALK đúng NPC xong và tự nhận TT_02; xa NPC → `XA_NPC`; KILL đếm đúng; COLLECT_DROP rơi riêng, tiến độ theo túi; EQUIP_ANY; MEDITATE cộng theo giây và reset khi đi ra; DELIVER_ITEM trừ đồ; thưởng EQUIP_GEN ra đúng ô / bậc; TU_VI phut_treo đúng công thức; UNLOCK lưu và gửi lời tàn hồn; kỳ ngộ chỉ một lần; MOUNT thưởng + cưỡi tăng tốc 20%, bị đánh thì xuống; NPCR_CHUONGMON giải đúng theo phái; lưu → nạp lại giữ tiến độ (dùng store giả / lớp lưu có sẵn trong test nếu có).

Không sửa client Unity (trừ `Shared`). Không tạo `.meta`. Claude chạy test và SQL.
