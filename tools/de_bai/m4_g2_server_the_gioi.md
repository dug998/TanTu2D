# Việc M4-G2: server thế giới – va chạm theo bố cục, cổng nối map, truyền tống NPC, phó bản riêng, tinh anh / thủ lĩnh + test

Đã có (từ G1, dùng, không đổi định dạng): `Shared/Map/MapLayout.cs` (`Parse`, `GetKind`, `GetTier`, `IsWalkableCsv`, `ToCollisionGrid`), `MapCellKind`, `MapObjectPlacement`; 12 file `Assets/_MainProject/Resources/Maps/MAP_*.txt`. Có sẵn từ trước: `Shared/Map/CollisionGrid.cs`, `GridPathFinder.cs` (`TryFindPath`, `NearestStandable`).
Đọc: `server/Game.Server/World/MapInstance.cs` (Tick di chuyển người chơi, `ClampX/Y`, `Teleport`, `SpawnMobs`, `PlaceInZone`, `ClampToMap`), `World/MobBrain.cs` (`MoveToward`, `MoveAway`, patrol), `World/LootFlow.cs` (vị trí đồ rơi), `World/GameWorld.cs` (`ChangeMap`, `GetOrCreateMap`, Revive, GM `/tp`), `Data/StaticData.cs` (nạp từ MySQL; mọi CSV đã thành bảng cùng tên qua `tools/gen_sql.py`), `Data/MapDef.cs` (`CsvToWorldX/Y`), `Data/NpcDef.cs`, `Config/ServerConfig.cs`, `Net/SessionHandler.cs`.
Thiết kế: `docs/gdd/thiet_ke_map_lop1.md` §0 (M2 va chạm chặn mép vách), `docs/gdd/06_map_quai.md` (tinh anh, thủ lĩnh), `docs/gdd/data/mob_rank.csv`, `map_gate.csv`, `map_brief.csv` (cột `thu_linh`, `thu_linh_tang`), `docs/gdd/27_giao_thuc.md` (`MAP_CHANGE`).
Luật code như các việc trước (C# .NET 8 thuần ở server, `ServerLog`, không hard-code số có trong CSV, một public type một file).

## 1. Va chạm dùng chung (Shared, client sẽ dùng để dự đoán)
`Assets/_MainProject/Scripts/Shared/Map/MoveCollision.cs` (static, C# thuần):
- `public const float BodyHalfExtent = 0.3f;` (nửa cạnh hộp thân, ô).
- `Vec2 Slide(CollisionGrid grid, float x, float y, float dx, float dy)`: đi trục X trước, đụng ô Solid thì dừng sát mép (trừ 0.001); rồi trục Y tương tự (trượt dọc tường). `grid == null` → chỉ cộng và kẹp biên.
- `bool CanStand(CollisionGrid grid, float x, float y)`: hộp thân không chạm ô Solid.
Không cấp phát trong hàm.

## 2. Nạp bố cục ở server
- `Data/MapLayoutStore.cs`: `Load(string dir)` đọc mọi `MAP_*.txt` bằng `MapLayout.Parse`; lỗi một file → `ServerLog.Error` có tên file và bỏ file đó. `bool TryGet(string mapId, out MapLayout layout)`.
- Thư mục: thêm `ServerConfig.MapsDir` (chuỗi, mặc định rỗng). Rỗng → đi ngược từ `AppContext.BaseDirectory` tới thư mục có `Assets/_MainProject/Resources/Maps`. Không thấy → cảnh báo, mọi map không va chạm (như cũ).
- Nạp lúc khởi động cùng `StaticData` (cho `StaticData` một thuộc tính `Layouts` hoặc truyền vào `GameWorld` – chọn cách ít sửa nhất). In 1 dòng log: số map có bố cục.

## 3. MapInstance dùng lưới
- `public CollisionGrid Grid { get; }` (null nếu map không có bố cục) và `public MapLayout Layout`.
- Di chuyển người chơi trong `Tick`: thay `ClampX/Y` bằng `MoveCollision.Slide`.
- `Add`, `Teleport`, hồi sinh, `/tp`: nếu điểm đích không đứng được → `GridPathFinder.NearestStandable`.
- Quái (`MobBrain`):
  - `PlaceInZone` và điểm tuần tra chỉ chọn điểm đứng được (thử tối đa 8 lần, không được thì giữ tâm bãi).
  - `MoveToward`: đường thẳng bị chặn (bước kế tiếp không đứng được) → tìm đường `GridPathFinder.TryFindPath` (tái dùng một `List<Vec2>` đường đi lưu trong `MobEntity`, tính lại tối đa 2 lần/giây mỗi con), đi theo điểm kế tiếp. Không tìm được → đứng yên và quay về nhà như khi mất mục tiêu.
  - `MoveAway` dùng `Slide`.
- Đồ rơi (`LootFlow`): vị trí lệch chỉ nhận điểm đứng được, không được thì đặt đúng chỗ quái chết.
- Xóa ghi chú "va chạm thêm ở M4" trong chú thích lớp.

## 4. Cổng nối map – `Data/GateDef.cs` + `World/GateFlow.cs`
- Nạp `map_gate`: mỗi dòng tạo một chiều A→B; `hai_chieu = 1` thêm chiều B→A. Bỏ dòng có map chưa có trong `map` (log 1 dòng tổng).
- Mỗi tick (đặt trong `MapInstance.Tick` sau di chuyển, mỗi người tối đa 5 lần/giây): người còn sống, không trong độ kiếp, đứng cách tâm ô cổng ≤ 1,2 ô → qua cổng:
  - `player.Level < level_mo` → `Notice` (kiểu thường có sẵn) `"Cần đạt cấp {level_mo} để qua"`; không nhắc lại trong 3 giây.
  - Đủ cấp → `GameWorld.ChangeMap(player, mapB, x, y)` với (x, y) = tâm ô phía map B **lùi vào trong 2 ô** theo `huong_b` (TAY → x+2, DONG → x−2, BAC → y+2, NAM → y−2, tọa độ CSV rồi đổi sang thế giới bằng `MapDef`) rồi `NearestStandable`.
  - Sau khi đổi map 1,5 giây không xét cổng cho người đó (tránh qua lại liên tục).
- `kieu` (DI_BO, PHI_KIEM, CAU_TREO, AN) lớp 1 xử lý như nhau; ghi chú cho lớp sau.
- Hằng số 1,2 ô / 2 ô / 1,5 giây / 3 giây đặt hằng có tên trong `GateFlow` với chú thích "tự quyết M4".

## 5. Truyền tống ở NPC – gói `NPC_TELEPORT`
- Thêm `Op.NpcTeleport = "NPC_TELEPORT"`; `Shared/Net/Messages/NpcTeleportReq.cs { string NpcId; string MapId; }` (Write/Read như các gói khác, thêm ca vào test codec nếu có bảng kiểm mọi gói). Trả `NPC_TELEPORT_OK` (EmptyMessage) rồi `MAP_CHANGE` như cổng.
- Luật (NPC có `chuc_nang` chứa `TELEPORT`, đứng trong 3 ô như cường hóa, sai → `XA_NPC`):
  - NPC không thuộc tông (`sect_id` rỗng, ví dụ `NPC_010`): đích được phép = map có `map.loai` ∈ {THON, THANH, BAI} và `level_min ≤ player.Level` (map chưa có bố cục vẫn cho nếu có trong `map`). Thêm `MapId = "SECT_HOME"` = tông của người chơi.
  - NPC có `SECT_GUIDE` (`NPC_020`): chỉ `SECT_HOME`.
  - NPC trong tông (vai_tro `TRUYENTONG_TONG`): về `MAP_002`.
  - `SECT_HOME`: map của NPC `vai_tro = CHUONGMON` cùng `sect_id` với người chơi (tra `npc`). Chưa có phái → lỗi `CHUA_CO_PHAI` (thêm mã vào `ErrorCode` nếu chưa có; Claude sẽ thêm dòng `error_code.csv`).
  - Điểm đến: NPC `RESPAWN_POINT` hoặc `TELEPORT` đầu tiên của map đích, lệch 1 ô xuống dưới; không có → tâm map; luôn `NearestStandable`.
  - Miễn phí ở lớp 1 (Claude ghi TU_QUYET). Sai đích → `KHONG_HOP_LE` (mã có sẵn gần nghĩa nhất nếu đã có).
- Nạp thêm cột `sect_id`, `vai_tro` vào `NpcDef` nếu chưa có.

## 6. Phó bản riêng (map.loai = INSTANCE: `MAP_903`, `MAP_910`)
- `GetOrCreateMap` cho map INSTANCE: khóa theo `mapId + "#" + player.Id` (một bản mỗi người ở lớp 1; ghép đội ở M6). Bản trống người quá 60 giây → gỡ khỏi `_maps` trong tick thế giới.
- Khi vào phó bản lưu `ReturnMapId/ReturnX/ReturnY` (vị trí trước khi vào) trên `PlayerEntity`; ra (cổng ra hoặc hàm `LeaveInstance(player)` public để G4 dùng khi xong trận) → về đó. Đăng xuất trong phó bản → lưu vị trí là chỗ Return (không lưu vị trí trong phó bản).
- Lối vào: NPC `DUNGEON_ENTRY` có `tham_chieu` là một `MAP_*` (ví dụ `NPC_PB_910` → `MAP_910`) dùng gói `NPC_TELEPORT` với `MapId` = map đó, kiểm `level_min`. Điều kiện nhiệm vụ do G3/G4 thêm sau (để một hàm `bool CanEnterInstance(player, mapId, out string error)` dễ mở rộng).

## 7. Tinh anh và thủ lĩnh (`mob_rank.csv`)
- `Data/MobRankDef.cs` nạp `mob_rank` (hp_bp, cong_bp, thu_bp, tu_vi_bp, kich_thuoc_bp, so_con_moi_map, hoi_sinh_ms, ky_nang_them, bao_ca_map, vien_mau).
- Tạo quái theo hạng: `MobEntity` nhận `MobRankDef`; HP/công/thủ/tu vi nhân theo bp; `Rank` dùng cho bảng rơi (đã có map TINH_ANH→TINHANH, THU_LINH→THULINH).
- `EntityView`: thêm `byte Rank` (0 thường, 1 tinh anh, 2 thủ lĩnh, 3 boss) và `ushort SizeBp` (`kich_thuoc_bp / 1`, 10000 = 1×) ở **cuối** Write/Read; client cũ không cần chạy được (cùng sửa).
- Map BAI có spawn: sinh `so_con_moi_map` tinh anh (mỗi loại quái của map 1 con, còn lại chọn ngẫu nhiên), tại một bãi ngẫu nhiên của đúng loại quái; chết → hồi sau `hoi_sinh_ms` ở một bãi ngẫu nhiên.
- Thủ lĩnh: map có `map_brief.thu_linh` khác rỗng → 1 con, loại quái của bãi có `tang` = `thu_linh_tang` (nhiều bãi thì bãi cuối theo thứ tự CSV; không có thì bãi cuối), tên hiển thị = `thu_linh`. Hồi `hoi_sinh_ms`. `bao_ca_map = 1` → khi xuất hiện gửi `Notice` cho cả map: `"{tên} đã xuất hiện!"`.
- `ky_nang_them` (MSK_*): chỉ nạp nếu kỹ năng có trong dữ liệu chiêu quái hiện có; không có thì bỏ qua và log 1 dòng (chiêu riêng thủ lĩnh làm ở G4).
- Thời gian hồi dài lưu trong bộ nhớ (khởi động lại server thì xuất hiện ngay) – ghi chú.

## 8. Test – `server/Game.Tests/WorldMapTests.cs` (ít nhất 10 ca)
Dùng bố cục viết tay nhỏ (Parse chuỗi), không cần file thật:
- `Slide` vào tường dừng sát mép; trượt dọc tường khi đi chéo.
- Người chơi chạy vào vách trong `MapInstance.Tick` không xuyên qua.
- Teleport vào ô vách → được đẩy ra ô đứng được gần nhất.
- Quái đuổi người phía sau tường đi vòng được (sau N tick tới gần hơn khoảng cách thẳng ban đầu không thể đi).
- Qua cổng đủ cấp → người ở map B đúng ô lùi 2 ô; thiếu cấp → ở lại + Notice; vừa qua xong đứng trên cổng bên kia không bị đẩy về ngay.
- `NPC_TELEPORT`: xa NPC → `XA_NPC`; `SECT_HOME` chưa phái → lỗi; có phái → tới map tông.
- Phó bản: 2 người vào `MAP_910` ở 2 bản khác nhau; rời → về chỗ cũ.
- Tinh anh có HP = HP gốc × 8; thủ lĩnh có tên theo `map_brief` và gửi Notice khi sinh.
Sửa test cũ nếu cần do đổi chữ ký (giữ ý nghĩa).

Không sửa client Unity (trừ `Shared`). Không tạo `.meta`. Kiểm: `D:/dotnet8/dotnet.exe test server/Game.Tests --artifacts-path C:/Users/Admin/AppData/Local/Temp/claude/s/693936199066/scratchpad/art` pass hết (Claude chạy).
