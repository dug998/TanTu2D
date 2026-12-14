# Việc M4-G1: định dạng bố cục map dùng chung + công cụ sinh 12 map lớp 1

Mục tiêu: mỗi map lớp 1 có một file bố cục ô (tầng cao, loại ô, vật thể) mà **server dùng làm va chạm** và **client dùng để vẽ**. Hiện map chỉ là nền phẳng, không va chạm (server chỉ kẹp trong biên).

12 map: `MAP_001, MAP_101, MAP_002, MAP_003, MAP_005, MAP_006, MAP_102, MAP_103, MAP_104, MAP_201, MAP_903, MAP_910`.

Đọc trước:
- Thiết kế: `docs/gdd/thiet_ke_map_lop1.md` (§0 luật M1–M9, §2–§10 sơ đồ từng map, §14), `docs/gdd/thiet_ke_map_lop2.md` mục `MAP_910` (dòng ~213).
- Dữ liệu `docs/gdd/data/`: `map.csv` (rong, cao, tileset), `map_brief.csv` (so_tang, mô tả tầng, so_loi_noi_tang), `map_duong.csv` (đường chính), `map_gate.csv`, `spawn.csv` (tâm, bán kính, tầng), `npc.csv` (x, y), `boss_dat.csv`, `quest_objective.csv` (x, y), `map_thong_so_lop1.csv` (landmark), `asset_list.csv` (cột `kich_thuoc` của `OBJ_*`, `BLD_*`: px / 64 = số ô).
- Code có sẵn: `Assets/_MainProject/Scripts/Shared/Map/CollisionGrid.cs`, `CellType.cs`, `GridPathFinder.cs`.

**Tọa độ:** mọi tọa độ trong CSV và trong file bố cục là ô nguyên, gốc (0,0) **góc trên-trái**, y tăng xuống. `CollisionGrid` của thế giới đặt gốc **dưới-trái**, y tăng lên: ô CSV (x, y) ↔ ô lưới (x, H − 1 − y).

## 1. Định dạng file `Assets/_MainProject/Resources/Maps/<MAP_ID>.txt`

UTF-8, mỗi dòng một mục, dòng bắt đầu `#` là chú thích:
```
MAP MAP_001 40 30 TS_DQ
TANG
<H dòng, mỗi dòng W chữ số 0–3: tầng cao của ô>
O
<H dòng, mỗi dòng W ký tự loại ô>
OBJ <asset_id> <x> <y> <rong_o> <cao_o> <loai>
...
```
- `OBJ`: (x, y) là ô **chân giữa** của vật (pivot giữa đáy), `rong_o × cao_o` là kích thước hình theo ô (từ `asset_list.kich_thuoc`; vật trang trí chung tự đặt kích thước). `loai` ∈ `LANDMARK | CAO | THAP | BIMAT | NEN_XA | TIEN_CANH`.
  - `LANDMARK`: điểm nhấn / công trình (`OBJ_*`, `BLD_*`). Chân vật (hàng đáy, rộng `rong_o`, cao tối đa 2 ô) đánh `x` (vật cản) trong lưới `O`, trừ cầu.
  - `CAO`: vật cao che người (tán cây, mái hiên) – đi xuyên được, client làm mờ khi người đứng sau. Thân cây 1 ô dưới gốc đánh `x`.
  - `THAP`: bụi, đá nhỏ, hoa – đi xuyên được.
  - `BIMAT`: vật ở góc bí mật (rương, bia, mảnh truyện).
  - `NEN_XA`: nền xa parallax (ví dụ `OBJ_BG_HANG_NHAC`, `OBJ_201_KHE_NUT`), x/y là vị trí neo, không va chạm.
  - `TIEN_CANH`: lá / cành mờ ở mép, không va chạm.
  - Vật trang trí chung không có trong `asset_list` đặt tên `DEC_<TILESET>_<LOAI>_<n>` (ví dụ `DEC_TS_DQ_CAO_1` tán cây, `DEC_TS_DQ_THAP_2` bụi cỏ); client sẽ vẽ ảnh tạm theo tên.

Ký tự loại ô (enum `MapCellKind : byte`, giữ đúng số):

| Ký tự | Tên | Số | Đi được |
| --- | --- | --- | --- |
| `.` | Nen (cỏ / đất / sàn hang theo tileset) | 0 | có |
| `=` | Duong (đường chính đất / đá) | 1 | có |
| `:` | San (sân lát đá, phố, quảng trường) | 2 | có |
| `/` | LoiNoi (dốc, bậc đá, thang – nối 2 tầng) | 3 | có |
| `H` | Cau (cầu qua nước / vực) | 4 | có |
| `#` | Vach (mặt vách cliff) | 5 | không |
| `~` | Nuoc (suối, hồ, dung nham) | 6 | không |
| `v` | Vuc (vực sâu) | 7 | không |
| `x` | VatCan (đá to, thân cây, chân nhà) | 8 | không |

## 2. C# thuần trong `Assets/_MainProject/Scripts/Shared/Map/` (namespace `Game.Shared.Map`)
- `MapCellKind.cs` (enum trên) + `MapCellKinds.cs` (static: `char ToChar(MapCellKind)`, `bool TryParse(char, out MapCellKind)`, `bool IsWalkable(MapCellKind)`).
- `MapObjectKind.cs` (enum: Landmark, Cao, Thap, BiMat, NenXa, TienCanh) và `MapObjectPlacement.cs` (AssetId, X, Y, WidthCells, HeightCells, Kind – tọa độ CSV).
- `MapLayout.cs`:
  - `public static MapLayout Parse(string text)`: ném `FormatException` có số dòng khi sai (thiếu dòng, sai độ dài dòng, ký tự lạ, tầng ngoài 0–3).
  - `string MapId`, `int Width`, `int Height`, `string Tileset`, `IReadOnlyList<MapObjectPlacement> Objects`.
  - `MapCellKind GetKind(int csvX, int csvY)`, `int GetTier(int csvX, int csvY)` (ngoài biên: `Vach`, tầng 0).
  - `bool IsWalkableCsv(int csvX, int csvY)`.
  - `CollisionGrid ToCollisionGrid()`: origin (0,0), ô không đi được → `CellType.Solid`, có đổi trục y như trên.
  - `string Serialize()` ghi lại đúng định dạng (để test vòng tròn Parse → Serialize → Parse).
- Không dùng UnityEngine, không LINQ trong hàm truy vấn ô.

## 3. Cấu hình bố cục tay `tools/v12/map_bo_cuc.json`
Một object mỗi map (12 map). Đây là phần sáng tác: dịch **sơ đồ và mô tả** trong thiết kế thành hình khối. Trường:
```json
"MAP_001": {
  "tang": [[x, y, w, h, tang], ...],          // vẽ lần lượt, sau đè trước; mặc định cả map tầng 0
  "nuoc": [[x, y, w, h], ...],                // suối / hồ (đa giác chữ nhật; nối nhiều khối để suối uốn)
  "vuc":  [[x, y, w, h], ...],
  "san":  [[x, y, w, h], ...],                // sân lát / phố
  "loi_noi": [[x, y, w, h], ...],             // dốc / bậc ngoài các chỗ đường tự cắt qua vách
  "cau": [[x, y, w, h], ...],
  "duong": [[[x, y], [x, y], ...], ...],      // đường thêm cho map không có dòng trong map_duong.csv
  "landmark": [["OBJ_001_CO_THU", x, y], ...],// kích thước lấy từ asset_list
  "bimat": [["OBJ_001_GIENG", x, y], ...],
  "nen_xa": [["OBJ_BG_HANG_NHAC", x, y], ...],
  "mat_do_cao": 0.04, "mat_do_thap": 0.08     // mật độ vật trang trí rải ngẫu nhiên
}
```
Yêu cầu nội dung mỗi map (đúng thiết kế):
- Số tầng = `map_brief.so_tang`; vị trí tầng theo sơ đồ (§2 thôn: tầng 1 phía Bắc, tầng 0 bờ suối phía Nam; §4 trấn: tầng 1 quảng trường phía Bắc, bậc đá rộng 4 ô; §5 tông 4 tầng đi từ dưới lên; §6 Hậu Sơn 3 dải tầng ngang; §7 hồ giữa + 2 đảo + cầu tre, đảo bí mật chỉ qua bậc đá chìm; §8 hẻm 3 tầng so le; §9 vực giữa không đi được, gờ hai bên, cầu treo 12 ô Tây–Đông; §10 3 phòng nối tiếp; MAP_910 sân 1 tầng).
- Bãi quái (`spawn.csv`), NPC (`npc.csv`), cổng (`map_gate.csv` cả 2 phía), boss (`boss_dat.csv`), điểm nhiệm vụ (`quest_objective.csv` có x,y): phải nằm **đúng tầng** ghi trong dữ liệu (spawn.tang) và trên ô đi được.
- 3 tông (MAP_003/005/006): đặt các `BLD_<KIM|HOA|THUY>_*` có trong `asset_list` theo tầng ở §5 (sơn môn, quảng trường tầng 0; diễn võ, truyền công, chính điện tầng 1; tàng kinh, động phủ, đạo địa tầng 2; tổ sư, hộ sơn tầng 3). NPC tông đứng trước công trình tương ứng (tọa độ NPC có trong `npc.csv` – đặt công trình quanh NPC, không dời NPC).
- Mỗi map vùng có góc bí mật (M7) sau vách / khuất, nối bằng lối hẹp 1 ô, không nằm trên đường chính.

## 4. Công cụ `tools/v12/gen_map_bo_cuc.py` (Python 3, chỉ thư viện chuẩn)
`python tools/v12/gen_map_bo_cuc.py [--map MAP_001] [--ra Assets/_MainProject/Resources/Maps]` – đọc CSV + JSON, ghi 12 file `.txt`, in bảng kiểm, **mã thoát 1 nếu có lỗi**. Ngẫu nhiên dùng `random.Random(hash ổn định của map_id)` (ví dụ tổng mã byte) để chạy lại ra y hệt.

Các bước:
1. Lưới tầng từ `tang`. Nước, vực, sân.
2. **Vách tự động (M1, M2):** chỗ hai ô kề nhau khác tầng: nếu ô tầng thấp nằm **phía Nam** (y lớn hơn) ô tầng cao → 2 ô vách `#` trên phía tầng thấp (mặt vách nhìn thấy); các hướng khác → 1 ô `#`.
3. Đường: các điểm `map_duong.csv` của map (theo `duong_id`, `thu_tu`) + `duong` trong JSON; nối bằng đoạn ngang–dọc (đi ngang trước rồi dọc, hoặc Bresenham), rộng 2 ô, ghi `=` lên ô `.`; qua nước → `H`; qua vách → `/` (lối nối tự cắt). Cổng phải nằm trên đường (C4).
4. `loi_noi`, `cau` từ JSON.
5. Landmark / bí mật / nền xa: ghi `OBJ`, chân vật đánh `x` như mục 1.
6. Rải trang trí: `CAO` và `THAP` theo mật độ trên ô `.` (không lên đường, sân, lối nối, không trong vòng 1 ô quanh NPC / cổng / tâm bãi, không trong bán kính bãi với `CAO`). Thân cây `CAO` đánh `x`. Thêm `TIEN_CANH` 4–8 cái dọc mép Nam / Tây / Đông.
7. **Kiểm (in OK / LỖI từng dòng, có lỗi → mã thoát 1):**
   - K1 Mọi cổng, NPC, tâm bãi, boss, điểm nhiệm vụ của map: ô đi được, đúng tầng (bãi: `spawn.tang`).
   - K2 Tìm đường (BFS 4 hướng trên ô đi được, chỉ đổi tầng khi một trong hai ô là `/`, `H` hoặc cùng tầng): từ cổng đầu tiên (hoặc NPC đầu, với map không cổng) tới **tất cả** điểm ở K1.
   - K3 Không có hai ô đi được kề nhau khác tầng mà cả hai đều không phải `/` (không xuyên vách).
   - K4 Số tầng thật = `so_tang`; số cụm `/` ≥ `so_loi_noi_tang`.
   - K5 ≥ 3 vật `LANDMARK` hoặc `NEN_XA` (MAP_903, MAP_910 chỉ cần 2).
   - K6 (M4) không có khối 5×5 ô `.` nào không chứa vật `THAP`/`CAO`.
   - K7 ≥ 70% ô trong vòng tròn mỗi bãi đi được.
   - K8 Map vùng (map.loai = BAI) có ≥ 1 `BIMAT`.
8. In thêm bản đồ ASCII thu nhỏ khi có `--in`.

## 5. Test C# `server/Game.Tests/MapLayoutTests.cs`
- Parse một map nhỏ 6×4 viết tay: đúng kích thước, loại ô, tầng, vật thể.
- Ký tự lạ / dòng thiếu → `FormatException`.
- `ToCollisionGrid`: ô `#` ở CSV (2, 0) thành Solid ở lưới (2, H−1); ô `=` Empty.
- Parse → Serialize → Parse giống nhau.
- Đọc cả 12 file thật trong `Assets/_MainProject/Resources/Maps/` (tìm thư mục bằng cách đi ngược từ `AppContext.BaseDirectory` tới chỗ có `Assets`; không có file thì bỏ qua ca này bằng return sớm có ghi chú) – Parse không lỗi, kích thước khớp `map.csv`.

Không sửa server ngoài file test, không sửa client Unity, không tạo `.meta`. Không chạy được Python thì vẫn viết đủ; Claude Code sẽ chạy công cụ, sinh 12 file và sửa JSON nếu kiểm lỗi.
