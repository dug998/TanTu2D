# Phân tích hiện trạng dự án cũ – bước T0 (13/12/2026)

> Theo `docs/gdd/28_tich_hop_du_an_hien_co.md` §4 (10 mục) và `GOI_LOP1/NHIEM_VU_LOP1.md` bước T0.
> Dự án cũ: `D:\GameGiaitri\nso_clone` (chỉ đọc, không sửa). Commit soát: `41c6ea47c` (09/12), 277 commit.
> Dự án cũ đã có báo cáo T0 ngày 29/11 (`Docs/PHAN_TICH_HIEN_TRANG.md` trong repo cũ). Báo cáo đó viết theo hướng "đi lên từ code cũ" và để 30 câu hỏi cho người dùng. Từ 11/12 (file 28) và Q101–Q108, hướng đã đổi: **repo mới sạch, server .NET + TCP + MySQL, nhân vật ghép xương, VFX Particle System**. Báo cáo này dùng lại phần đo đạc của bản 29/11, bổ sung **phân loại nguồn** (mục 10) và tự quyết theo luật mới, không hỏi lại.

## Kết luận

1. **Không chép nguyên khối gì từ dự án cũ.** Kiến trúc mới (server riêng, TCP, MySQL, ghép xương, PPU 64, khung 1280×720) khác dự án cũ ở mọi lớp. Phần lớn code cũ gắn chặt với cách cũ (mô phỏng chạy trong client, lưu SQLite trên máy, sprite sheet vẽ khung).
2. **Chuyển 13 file hạ tầng C# thuần** (9 mục) đội tự viết, không dính NSO, làm điểm xuất phát cho `Game.Shared` (mục 10, bảng "Danh sách dùng lại"). Chuyển thêm **font Be Vietnam Pro**: file 22 §1.3 đã gọi tên font này.
3. **Mẫu nhân vật cũ là ĐỘI_VIẾT nhưng không làm mẫu chuẩn**: lệch luật kỹ thuật mới (cao 75 px so với 60–68 px, khoảng 130 màu so với bảng 40 màu, sheet vẽ khung so với ghép xương Q105). Mẫu chuẩn là `docs/gdd/mau_chuan/` (đợt 0, art_bible_lop1 ưu tiên 1, nhánh "không có").
4. **UI cũ, số cân bằng, AI quái, dữ liệu SO xếp loại NSO**: nhiều chỗ ghi rõ "theo Legacy / game mẫu". Q102 cấm dùng UI cũ.
5. **"Bản HTML phái Kiếm"** (ứng viên trong NHIEM_VU_LOP1): **không tìm thấy** trong repo cũ (ngoài `Legacy/` và thư viện pixelfx không có file `.html` nào). Bỏ qua.

---

## 1. Cấu trúc dự án cũ

| Mục | Hiện trạng |
| --- | --- |
| Unity | 6000.3.21f1, URP 2D, Tilemap, uGUI, Test Framework. **Cùng bản với repo mới** |
| Framework | GameUp Core (UPM Git), DOTween (`Assets/Plugins/Demigiant`) |
| Plugin | SQLite: sqlite-net + SQLitePCLRaw (`Assets/Plugins/SQLite`, `Plugins/Android/libs`, x86_64, Linux) |
| Scene | `_MainProject/Scenes/Boot`, `Game`, `UI_Preview`, `Base1_CliffTest`, `SkillTest/*` (3 cảnh test chiêu); `Assets/Scenes/SampleScene` (mặc định Unity) |
| Assembly | `TuTien2D.Shared` (C# thuần) · `TuTien2D.Simulation` (luật game, C# thuần) · `TuTien2D.Net` (4 file: `IGameSession`, `LocalSession`, `LoopbackSerializedSession`, `WorldSessionBase`) · `TuTien2D.Content` (ScriptableObject) · `TuTien2D.Client` · `TuTien2D.Editor` · Tests EditMode (khoảng 110 file) / PlayMode |
| Số script | 760 file `.cs` trong `Assets/_MainProject/Scripts` |
| Dữ liệu | ScriptableObject `SO_*` (1.288 file trong `ScriptableObjects/`) → bake → `Defs` C# thuần. Có bộ đọc CSV + kiểm schema GDD (`Shared/Data`) cho bản GDD cũ |
| Lưu | SQLite trên máy (`Client/Save/Sqlite/SqliteSaveRepository`), có chuyển save `.bin` cũ |
| Art | 2.936 file trong `Art/`: PixelLab (nhân vật, quái, NPC, ô Wang), Tiny Swords, Cainos, Forgotten Memories, PixelFX. Quy định: `ART_STYLE.md`, `Docs/18_CHARACTER_ART_PIPELINE.md` |
| Map | 15 prefab map (`Maps/Map_00x_*`, `Map_02x_Sect`), dựng bằng `Editor/Maps/OutdoorMapBuilder` từ file layout chữ (`Docs/map_layouts/*.txt`) |
| Tool | `Tools/art/*.py|.mjs` (canh khung, đổi tông, cắt tileset, bóng, icon), `Tools/pixelfx`, `Tools/maps` |
| Legacy | `Legacy/client`, `Legacy/server`, `Legacy/tools`: code NSO, nằm ngoài `Assets/` |

## 2. Bảng đối chiếu hệ thống

Mốc theo `GOI_LOP1/NHIEM_VU_LOP1.md`. "Việc" là việc trong **repo mới**: mọi hệ thống đều viết mới theo GDD. Cột "Dự án cũ" chỉ để biết đã có gì.

| Hệ thống | Dự án cũ (file, class) | Trạng thái cũ | Khớp GDD v12? | Việc trong repo mới | Mốc |
| --- | --- | --- | --- | --- | --- |
| Kiến trúc client–server | `Shared`/`Simulation` không dùng Unity; `IGameSession`, `LocalSession` (trong máy), `LoopbackSerializedSession` | CÓ (trong máy) | Một phần: tinh thần đúng; **không có server riêng, không có TCP** | Viết `Game.Shared` / `Game.Server` (.NET 8) / client; TCP theo file 27 | M0 |
| Gói tin | `Shared/Protocol` (77 file, 28 lệnh, `MessageId`, `Write/Read`) | CÓ | Không: mã, cấu trúc khác file 27 | Viết mới theo file 27; dùng lại `ByteBuffer` | M0 |
| Đăng nhập, tài khoản | `AccountStore` (nhiều nhân vật trên máy) | DEMO | Không (cần đăng nhập server) | Viết mới, MySQL `player_schema.sql` | M0 |
| Lưu dữ liệu | SQLite trên máy, bảng `player_*` theo GDD 21 cũ | CÓ | Không (Q101: chỉ online, MySQL) | Server lưu MySQL | M0 |
| RNG có seed | `IRandom`, `XorShiftRandom` | CÓ | Có | **Chuyển** (mục 10) | M0 |
| Text ID | `Shared/Text` (`TextTable`, `TextCsvParser`, `TextIds`), `Client/Localization` | CÓ | Một phần (khóa khác `text.csv` v12) | Chuyển `CsvReader`, `TextTable`; đọc `text.csv` mới | M0 |
| Lệnh GM, log | `CheatCommand`, `IGameLog` | CÓ | Một phần | Viết mới lệnh GM theo file 25; chuyển `IGameLog` | M0 |
| Di chuyển 8 hướng, va chạm | `MovementSystem`, `GridPhysics`, `CollisionGrid` | CÓ | Có (lưới ô) | Chuyển `CollisionGrid`; server tự kiểm vị trí | M0 |
| Tự đi, tìm đường | `GridPathFinder`, `MapRouter`, `Client/Walk/*` | CÓ | Có | Chuyển `GridPathFinder`; viết lại `MapRouter` theo `map_duong.csv` và phần client | M5 |
| Chỉ số, sát thương | `StatFormula`, `DamageFormula` (số mặc định "cơ chế Legacy") | CÓ | **Không**: chưa phải hàm 8 bước file 01 | Viết mới theo file 01 | M1 |
| Cảnh giới | `RealmRules` (2 cảnh giới × 9 tầng, đột phá 70 %; quy đổi "cấp Legacy") | DEMO | **Không**: GDD có 63 level, phá bình cảnh, Thiên Kiếp 6 đợt | Viết mới theo file 02 | M1 |
| AI quái | `MobAISystem`, `MobDef` ("cơ chế theo Legacy / game mẫu") | DEMO | Không (file 20 khác) | Viết mới theo file 20, 33 | M1 |
| Phái, kỹ năng | 3 tông (Hành Vân-Kim, Sơn Mạch-Thổ, Linh Văn-Hỏa), 9 chiêu/tông, `SkillKind` "cơ chế Legacy" | DEMO | Không: lớp 1 là Kim/Hỏa/Thủy, 6 chiêu/phái, bộ xử lý theo `effect.loai` | Viết mới theo file 03, `effect.csv` | M2 |
| VFX chiêu | PixelFX sprite sheet + `SkillTestVfxPresenter` (độ lệch "px Legacy") | DEMO | Không (Q108: Particle System) | Viết mới bằng `VFX_HAT_*` | M2 |
| Vật phẩm, túi, cường hóa | `ItemFactory`, `UpgradeItemHandler` ("như Legacy"), `ItemDescriber.IsLegacyEquipment` | CÓ | Không (độ tinh / Hoàn Mỹ, `cuong_hoa.csv`) | Viết mới theo file 04 | M3 |
| Tiền tệ | `Currency`: Xu / Bạc / Linh thạch, kiểu `int` | DEMO | Không (`currency.csv`, int64) | Viết mới | M3 |
| Shop NPC | `ShopDef`, `BuyItemCommand` | CÓ | Không đối chiếu được (dữ liệu SO cũ) | Viết mới theo `shop.csv` | M3 |
| Map | 15 prefab, 2 tầng cao, vách, Wang 64×64 tông A | DEMO | Một phần: nguyên lý nhiều tầng đúng M1–M9; **tên, bố cục, tile khác** | Dựng mới 12 map theo `thiet_ke_map_lop1.md` | M4 |
| Quái, boss, NPC | 25 mã quái, 17 NPC (SO) | DEMO | Không (`mob.csv`, `boss.csv`, `npc.csv` v12) | Viết mới | M4 |
| Nhiệm vụ | `QuestSystem`, tutorial 5 chặng + 7 nhiệm vụ | DEMO | Không (26 nhiệm vụ lớp 1) | Viết mới theo file 07 | M4 |
| UI, HUD | `Client/Hud/*` (78 file), `GameUiBuilder` ("bố cục từ game mẫu") | DEMO | **Không dùng** (Q102) | Viết mới theo `ui_lop1.md`, khung 1280×720 | M5 |
| Thiền / bế quan, treo máy | `MeditationSystem`; chưa có treo máy | DEMO / CHƯA | Không (file 20 §3) | Viết mới | M5 |
| Chat, tổ đội, Linh Huyệt | — | CHƯA | — | Viết mới | M6 |
| Phễu tân thủ, trang GM | — | CHƯA | — | Viết mới | M7 |
| Nhân vật ghép xương | — (sheet 28 khung 96×96 vẽ PixelLab) | CHƯA | Không (Q105) | Viết mới theo `nhan_vat_ghep_xuong.md` | A0 |

## 3. Kiến trúc

- **Đã đúng tinh thần**: luật game, RNG, kết quả nằm ở `Shared`/`Simulation` (không Unity), client gửi `ICommand`, nhận `IGameEvent`. `UnityEngine.Random` chỉ còn ở phần hiển thị (bong bóng NPC, chớp mắt).
- **Khác căn bản với kiến trúc mới**: mô phỏng chạy **trong tiến trình client** (`LocalSession`), không có server riêng, không có socket, lưu SQLite trên máy. Q101 yêu cầu server .NET chạy tiến trình riêng, TCP, MySQL; InMemory chỉ cho unit test.
- **Hệ quả**: không chuyển `Simulation`, `Net`, `Protocol`, `Client`. Chỉ lấy lại **cách tách lớp** làm nguyên lý (file 21 đã ghi) và một số lớp hạ tầng thuần (mục 10).
- Code cũ dùng `Assembly` tên `TuTien2D.*`; repo mới dùng `Game.Shared` / `Game.Server` / client (GDD `GOI_LOP1/CLAUDE.md` §2).

## 4. Số cứng

Repo mới đọc mọi số từ `docs/gdd/data/*.csv` (CLAUDE.md §3). **Không mang số nào từ dự án cũ sang.** Danh sách dưới chỉ để biết, tránh vô tình chép lại:

| Dự án cũ | Giá trị | Trong repo mới |
| --- | --- | --- |
| `ElementRules` khắc / bị khắc | 125 / 75 % | Theo file 01 và CSV |
| `DamageFormula.MaxTakenReducePercent` | 90 | Hàm 8 bước file 01 |
| `SO_RealmConfig`: đột phá 70 % (+10, trần 90, thất bại −10 % tu vi), `toNext = 80·n^1.8` | — | `realm.csv`, `level_exp.csv`, `thien_kiep*.csv` |
| `BalanceConfig` (mặc định "cơ chế Legacy", Docs/01 §6) | nhiều hệ số | **NSO, không dùng** |
| `RealmRules.LegacyMobLevels/Tiers` | {30,24,19,…} → {16,13,10,…} | **NSO, không dùng** |
| `MobDef` lang thang 2,5 ô, vùng đuổi 5 ô ("nếp game mẫu") | — | `ai_profile.csv` |
| `BuyItemHandler.MaxCount` | 999 | `item.csv` / `shop.csv` |

## 5. Đối chiếu tên

Repo mới dùng mã ID và tên của GDD v12. Bảng này để đọc tài liệu cũ, không phải để đổi tên code cũ. Chi tiết ghi ở `docs/BANG_DOI_TEN.md`.

| Loại | Dự án cũ | Repo mới (GDD v12) |
| --- | --- | --- |
| Phái | Hành Vân (Kim, id 8) | `SECT_KIM` Thiên Phong Kiếm Tông |
| | Linh Văn (Hỏa, id 10) | `SECT_HOA` Xích Viêm Môn |
| | Sơn Mạch (Thổ, id 9) | `SECT_THO` Hậu Thổ Tông (lớp 2) |
| | Huyền Băng (chỉ có art `huyen_bang_male.png`) | `SECT_THUY` Huyền Băng Cung |
| | Người thường (id 7) | Chưa vào phái (`REALM_00` Phàm nhân) |
| Tiền | `Coin` "Xu" | `CUR_LT` Linh thạch |
| | `Silver` "Bạc" | `CUR_LT_KHOA` Linh thạch khóa |
| | `Jade` "Linh thạch" (**trùng chữ, khác nghĩa**) | `CUR_LN` Linh Ngọc |
| | — | `CUR_LN_KHOA`, `CUR_CONGHIEN` |
| Cảnh giới | Luyện Khí, Trúc Cơ (tầng 1–18) | `REALM_00` Phàm nhân, `REALM_01` Ngưng Khí, … level 0–63 |
| Map | Bãi Tập Võ, Làng Trúc Xanh, Đồng Cỏ Gió, Rừng Thông Cổ, Hồ Sương Mù, Đường Rừng, Đường Núi Mây, Sơn Môn Tam Tông | **Không ánh xạ.** 12 map lớp 1 mới (Vương Gia Thôn, Hằng Nhạc Trấn…) theo `thiet_ke_map_lop1.md` |
| Quái | 25 mã (Thỏ Cuồng, Sói Đồng Cỏ, Heo Rừng Nanh Sắt, Nhện Rừng Sâu, Rắn Cỏ Độc, Bù Nhìn Rơm…) | **Không ánh xạ.** 10 quái + 3 boss lớp 1 theo `lop_noi_dung.csv` |

## 6. Đối chiếu phong cách

| Điểm | Dự án cũ (`ART_STYLE.md`, `Docs/18`) | Repo mới (`art_bible_lop1.md`) | Kết luận |
| --- | --- | --- | --- |
| Hướng nhìn | 1 hướng 3/4 phải, lật trái | 1 hướng 3/4 phải, lật trái | Khớp |
| Khung | 96×96 | 96×96 | Khớp |
| Chiều cao thân | ~75 px | 60–68 px (máy đo) | **Lệch** |
| Bảng màu | ≤ 130 màu/skin, viền `#1B1830` | 40 màu cố định, viền ngoài `#1B1B24` | **Lệch** |
| Hoạt ảnh | Sheet 28 khung vẽ bằng PixelLab | Ghép xương, 8 hoạt ảnh, không vẽ khung (Q105) | **Lệch** |
| Vũ khí | Vẽ liền trong sheet (hero Người thường) | Ảnh rời, gắn ổ xương `O_VU_KHI` | **Lệch** |
| PPU | 64 (Q98 cũ) | 64 | Khớp |
| Tile map | Wang 64×64 tông A + ô 32 px phóng 2× (FM, Cainos) | 64×64, bảng 40 + 6 màu môi trường, không trộn tỉ lệ pixel | **Lệch** (trộn tỉ lệ) |
| VFX | PixelFX sprite sheet | Particle System, 8 bộ `VFX_HAT_*` (Q108) | **Lệch** |
| Bóng chân | Oval `#2C2133` bắt buộc | Không quy định riêng | Không xung đột |
| Font | Be Vietnam Pro | Be Vietnam Pro (nội dung) + serif tiêu đề | Khớp |

**Mẫu chuẩn**: lệch ở 5 điểm kỹ thuật, nên theo file 28 §6 ("mẫu cũ lệch thì không dùng") và art_bible_lop1 §2 ("luật kỹ thuật không đổi"), **mẫu chuẩn là bảng phong cách đợt 0** ở `docs/gdd/mau_chuan/`. Không sửa file 22 / `asset_list.csv` theo dự án cũ (file 28 §3 áp dụng khi mẫu cũ là chuẩn; ở đây không phải).

## 7. Rủi ro

1. **Chép nhầm phần NSO**: nhiều file đội viết vẫn mang số / cơ chế "theo Legacy". Biện pháp: chỉ chuyển đúng 13 file + font trong danh sách dùng lại; mọi thứ khác viết mới từ GDD. Kiểm bằng grep `Legacy|NSO|game mẫu` trên file chuyển sang (đã sạch, mục 10).
2. **Mất công sức đã làm**: 466 test, 15 map, khoảng 40 sheet nhân vật / quái không mang sang. Chấp nhận, vì kiến trúc và luật art đã đổi (Q101, Q105, Q108). Kinh nghiệm cũ vẫn dùng được qua tài liệu (Docs/18 về canh pixel, map nhiều tầng).
3. **Máy chưa đủ công cụ cho M0**: chưa có .NET 8 SDK, chưa có MySQL 8 (xem `docs/TIEN_DO.md`).
4. **Giấy phép art bên thứ ba** (Cainos, Forgotten Memories, Tiny Swords): không mang sang, nên repo mới không vướng điều khoản "không phân phối lại".
5. **Hai repo cùng tên công cụ**: repo cũ có `.claude/` (GameUp) giống repo mới. Không chép `.claude/rules/project-architecture.md` cũ (luật "hỏi lại, không đoán", "UI qua canvas duyệt" trái Q101 / Q102).

## 8. Kế hoạch (repo mới)

| Bước | Việc | Xong khi |
| --- | --- | --- |
| T0 | Báo cáo này + danh sách dùng lại | ✅ (13/12) |
| T3 (dời lên đầu M0) | Chép 13 file hạ tầng + test tương ứng sang `Game.Shared`, đổi namespace `TuTien2D.Shared.*` → `Game.Shared.*`; chép font Be Vietnam Pro | Biên dịch được, test cũ của 13 file chạy đạt; grep không còn `TuTien2D`, `Legacy` |
| M0 | `Game.Shared` / `Game.Server` (.NET 8 console) / client; TCP theo file 27; MySQL: `schema.sql`, `load_sql.py`, `player_schema.sql`; đăng nhập, tạo nhân vật; text ID; RNG; GM; log; tự nối lại | 2 client trên 1 máy đăng nhập, tạo nhân vật (lưu DB), thấy nhau đi lại ở Vương Gia Thôn |
| A0 | Bộ xương + 8 hoạt ảnh, 7 khuôn, bộ phận xám tạm | Video 10 giây (NHIEM_VU_LOP1) |
| M1 → M7 | Theo `NHIEM_VU_LOP1.md` | Tiêu chí từng mốc + `CAM_GIAC_LOP1.md` |

## 9. Tự quyết đã chọn (đã ghi `docs/TU_QUYET.md`)

1. Căn cứ phân loại là **lịch sử git**: commit đầu `a924d8668` (30/09, "Lưu dự án NSO client, server và tool map") và `Legacy/` là NSO; file thêm từ 23/11 (`f8422da3b` trở đi) là đội viết, **trừ** file ghi rõ dựa trên Legacy / game mẫu (luật "file trộn tính là NSO").
2. Đã so hash nội dung toàn bộ file hiện tại với commit NSO: chỉ 24 file trùng, đều là thiết lập mặc định của Unity / IDE (`ProjectSettings/*`, `SampleScene`, `.vscode`, `.idea`). Không có code / art NSO nằm lẫn trong `Assets/_MainProject`.
3. Mẫu nhân vật cũ: ĐỘI_VIẾT, **không làm mẫu chuẩn** (lệch 5 luật kỹ thuật, mục 6). Mẫu chuẩn là `mau_chuan/` đợt 0.
4. Art bên thứ ba (Tiny Swords, Cainos, Forgotten Memories): không phải NSO, cũng không phải ĐỘI_VIẾT → **không chuyển**. Lý do: lệch bảng 40 màu và tỉ lệ pixel, art bible cấm trộn, giấy phép cấm phân phối lại ảnh gốc.
5. Art PixelLab đội làm (nhân vật, quái, NPC, ô Wang, skin UI, icon, PixelFX): ĐỘI_VIẾT nhưng **không chuyển**. Lớp 1 đã có danh sách asset riêng (`lop_asset.csv`, `gemini/`) với tên, cỡ, bảng màu khác; ảnh tạm dùng khối xám đúng cỡ (CLAUDE.md §7).
6. Map demo: **không chuyển prefab**. Tên và bố cục không có trong GDD; tile trộn ô 32 px phóng 2× với 64 px. Chỉ giữ nguyên lý nhiều tầng (đã có trong `thiet_ke_map_lop1.md` M1–M9).
7. "Bản HTML phái Kiếm": không có trong repo cũ → bỏ qua.
8. Bảng câu hỏi Q-A1…Q-E5 của báo cáo 29/11: đã được GDD v12 trả lời (Q101–Q108: tên game, phái, tiền, kiến trúc, art, lộ trình) → không mang sang.

## 10. Phân loại nguồn

**ĐỘI_VIẾT** = đội tự làm, không dựa trên NSO. **NSO** = code / dữ liệu / phân tích NSO, hoặc file đội viết có trộn cơ chế / số / bố cục NSO. **CHƯA_RÕ** = coi như NSO. **BÊN_THỨ_BA** = gói có giấy phép từ tác giả khác (không phải NSO, không phải đội).

| Nhóm (dự án cũ) | Phân loại | Căn cứ | Chuyển? |
| --- | --- | --- | --- |
| `Legacy/client`, `Legacy/server`, `Legacy/tools` | NSO | Commit đầu `a924d8668` | Không |
| `Assets/NSO_FINAL`, `Assets/Resources` cũ, `Assets/Scripts`, `Assets/Map_Update`, `Assets/File_SQL_Create` (đã xóa khỏi Assets, còn trong lịch sử git) | NSO | Commit đầu | Không |
| `Assets/Scenes/SampleScene.unity`, `ProjectSettings/*` mặc định | Mặc định Unity | Trùng hash, không phải nội dung NSO | Không cần (repo mới có sẵn) |
| `Scripts/Shared/Serialization` (`ByteBuffer`, `IByteReader`, `IByteWriter`, `Int64Codec`) | ĐỘI_VIẾT | Thêm 23/11, không nhắc Legacy | **Có** |
| `Scripts/Shared/Random` (`IRandom`, `XorShiftRandom`) | ĐỘI_VIẾT | như trên | **Có** |
| `Scripts/Shared/Map` (`CollisionGrid`, `GridPathFinder`, `CellType`) + `Shared/Model/Vec2` | ĐỘI_VIẾT | như trên | **Có** (4 file) |
| `Scripts/Shared/Map` (`MapRouter`, `MapData`, `MapDataSerializer`, `*SpawnData`, `WaypointData`) | ĐỘI_VIẾT | — | Không (gắn `ContentDatabase` / định dạng map cũ; map mới theo `map_*.csv`) |
| `Scripts/Shared/Text` (`CsvReader`, `TextTable`, `TextArg`) | ĐỘI_VIẾT | không nhắc Legacy | **Có** (3 file); `TextIds`, `TextCsvParser` không (khóa cũ) |
| `Scripts/Shared/Time` (`IWallClock`, `SystemWallClock`), `Shared/Logging/IGameLog` | ĐỘI_VIẾT | — | Không (quá nhỏ, viết lại theo file 21 nhanh hơn đổi tên) |
| `Scripts/Shared/Data` (`CsvTable`, `GddCsvValidator`, `GddCsvSchemas`) | ĐỘI_VIẾT | — | Không (schema GDD cũ; repo mới có `data/_schema.json` + `tools/validate_data.py`) |
| `Scripts/Shared/Rules` (`DamageFormula`, `StatFormula`, `ElementRules`, `MobStatFormula`), `BalanceConfig`, `RealmRules` | **NSO** (trộn) | `BalanceConfig`: "mặc định theo cơ chế Legacy (Docs/01 §6)"; `RealmRules.TierFromLegacyLevel` | Không |
| `Scripts/Shared/Content` (`MobDef`, `SkillKind`, …), `Shared/Items`, `Shared/Model`, `Shared/Combat` | **NSO** (trộn) | `MobDef`, `SkillKind` ghi "cơ chế Legacy"; cùng mô hình dữ liệu | Không |
| `Scripts/Shared/Protocol` (77 file) | ĐỘI_VIẾT | Không nhắc Legacy | Không (file 27 định nghĩa gói tin mới) |
| `Scripts/Simulation/*` | **NSO** (trộn) | `MobAISystem`, `UpgradeItemHandler`, `LearnSkillHandler` ghi "như Legacy / game mẫu" | Không |
| `Scripts/Net/*` | ĐỘI_VIẾT | — | Không (trong tiến trình; Q101 dùng TCP) |
| `Scripts/Content/*` (SO), `ScriptableObjects/*` (1.288 asset dữ liệu) | **NSO** (trộn) | Cấp đồ / chiêu "theo bảng nội dung cũ" (`TierFromLegacyLevel`), cân bằng theo Legacy | Không |
| `Scripts/Client/Hud/*`, `Editor/Ui/GameUiBuilder*`, `Art/UI/*`, `Docs/06_UI_LAYOUT_SPEC`, `Docs/mockups` | **NSO** | Commit `2d58d7412` "UI: bố cục từ game mẫu"; Q102 | Không |
| `Scripts/Client/SkillTest/*`, `Editor/SkillTest/*`, `Scenes/SkillTest/*`, `Docs/skill_test/skilltest_legacy.csv` | **NSO** | "dàn cảnh chiêu Legacy (nj_skill + effect_data)" | Không |
| `Docs/skill_test/skilltest_game2d.csv`, `Docs/tham_khao/KY_NANG_GAME2D.*`, `game2d_skills.json` | CHƯA_RÕ | Tài liệu kỹ năng của một game khác | Không |
| `Scripts/Client/Save/*` (SQLite), `Plugins/SQLite`, `Plugins/Android/libs` | ĐỘI_VIẾT + BÊN_THỨ_BA (sqlite-net, MIT) | — | Không (Q101: lưu trên server MySQL) |
| `Scripts/Client/Presentation`, `Walk`, `Input`, `Bootstrap`, `State`, `Quests`, `Tutorial` | ĐỘI_VIẾT (phần lớn), gắn với Simulation cũ | — | Không (client mới theo kiến trúc TCP) |
| `Scripts/Editor/Maps/*` (`OutdoorMapBuilder`, `TinySwordsLayoutDocument`), `Docs/map_layouts/*` | ĐỘI_VIẾT; `map_00x_tinyswords` dựa trên Tiny Swords | — | Không (map mới dựng theo skill `tt-dung-map`) |
| `Scripts/Tests/*` | ĐỘI_VIẾT | — | Chỉ test của 13 file chuyển sang (nếu có) |
| `Art/Characters/*` (commoner, 5 hero phái, NPC), `Art/Monsters/*` (PixelLab) | ĐỘI_VIẾT | `Docs/art_sources/*/README.md` ghi quy trình PixelLab | Không (lệch luật kỹ thuật, mục 6) |
| `Art/Environment/Tiles` (ô Wang tông A PixelLab, `Elements`) | ĐỘI_VIẾT | `Docs/18` §6.3 | Không |
| `Art/Environment` gốc FM, Cainos; `Art/TinySwords` | BÊN_THỨ_BA | `Docs/art_sources/env_fm|env_cainos/LICENSE.md` | Không |
| `Docs/art_sources/env_user_tilemap`, `env_elements` (bảng mẫu người dùng đưa) | CHƯA_RÕ | Không ghi nguồn ảnh gốc | Không |
| `Art/PixelFX`, `Editor/PixelFXImporter.cs`, `Tools/pixelfx`, `Tools/build-fx.*` | ĐỘI_VIẾT | — | Không (Q108: Particle System) |
| `Art/Icons`, `Tools/icons`, `Tools/art/make_gdd_*icons.py` | ĐỘI_VIẾT | Sinh bằng script | Không (icon lớp 1 từ `gemini/` + `mau_chuan/`) |
| `Art/Shadows`, `Tools/art/make_shadows.py` | ĐỘI_VIẾT | — | Không (ghép xương có bóng riêng) |
| `Art/Fonts/BeVietnamPro` | BÊN_THỨ_BA (SIL OFL, Google Fonts) | File 22 §1.3 gọi tên font này | **Có** |
| `Tools/art/*` khác (canh khung, đổi tông, cắt tileset) | ĐỘI_VIẾT | — | Không (repo mới có `tools/khoa_style.py`, `cat_bo_phan.py`) |
| `Docs/01_LEGACY_ANALYSIS`, `11_NPC_SHOP_LOCK_ANALYSIS`, `13_NOTIFICATION_LEGACY_SPEC`, `08_ITEM_DESIGN` (phân tích cơ chế game mẫu) | **NSO** | Phân tích NSO | Không |
| `Docs/02_ARCHITECTURE_DESIGN`, `18_CHARACTER_ART_PIPELINE`, `ART_STYLE.md` | ĐỘI_VIẾT | — | Không chép; chỉ đọc khi cần kinh nghiệm |
| `Docs/03…05, 07, 10, 12, 14…17, KE_HOACH_M0_M9, TRA_LOI_TICH_HOP, PHAN_TICH_HIEN_TRANG` | ĐỘI_VIẾT (lộ trình, quyết định cũ) | Đã bị GDD v12 thay | Không |
| `Docs/gdd/`, `NghichThien_tich_hop_du_an/` (GDD bản cũ) | Studio | Bản cũ của chính GDD | Không (repo mới có v12) |
| `.claude/rules/project-architecture.md`, `CLAUDE.md`, `GEMINI.md`, `.cursorrules` cũ | ĐỘI_VIẾT | Luật cũ trái Q101 / Q102 | Không |

### Danh sách dùng lại (làm ở bước đầu M0)

| # | File dự án cũ | Đích trong repo mới |
| --- | --- | --- |
| 1 | `Scripts/Shared/Serialization/ByteBuffer.cs` | `Game.Shared/Serialization/` |
| 2 | `Scripts/Shared/Serialization/IByteReader.cs` | như trên |
| 3 | `Scripts/Shared/Serialization/IByteWriter.cs` | như trên |
| 4 | `Scripts/Shared/Serialization/Int64Codec.cs` | như trên |
| 5 | `Scripts/Shared/Random/IRandom.cs` | `Game.Shared/Random/` |
| 6 | `Scripts/Shared/Random/XorShiftRandom.cs` | như trên |
| 7 | `Scripts/Shared/Map/CollisionGrid.cs` + `CellType.cs` | `Game.Shared/Map/` |
| 8 | `Scripts/Shared/Map/GridPathFinder.cs` + `Scripts/Shared/Model/Vec2.cs` (2 file map dùng `Vec2`) | `Game.Shared/Map/`, `Game.Shared/Model/` |
| 9 | `Scripts/Shared/Text/CsvReader.cs` + `TextTable.cs` + `TextArg.cs` | `Game.Shared/Text/` |
| F | `Art/Fonts/BeVietnamPro/*.ttf` | `Assets/_MainProject/Art/Fonts/BeVietnamPro/` |

Cách chuyển: chép file `.cs` (không chép `.meta`), đổi namespace, chỉnh cho khớp GDD, chạy lại grep `Legacy|NSO|game mẫu|TuTien2D` phải ra 0. Ghi từng file vào `docs/CHANGELOG.md`.
