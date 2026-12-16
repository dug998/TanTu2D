# CLAUDE.md – Tán Tu: Bên Lề Thiên Đạo (Unity + GameUp Core)

File gộp (13/12/2026) từ `docs/gdd/GOI_LOP1/CLAUDE.md` (Phần A) và CLAUDE.md của GameUp Core (Phần B, bản gốc lưu ở `_cu/CLAUDE_gameup_goc.md`).
- Nội dung game, kiến trúc client/server, dữ liệu, quy trình bàn giao: **Phần A thắng**.
- Cách viết C# trong Unity (GULogger, MonoSingleton, GUPool, UIScreen/UIPopup, naming, không `using` thừa…): **Phần B thắng**. Luật B áp cho code Unity; code `server/` (.NET thuần) theo luật C# chung của Phần B §2–3 trừ phần phụ thuộc Unity/GameUp.
- **Lệnh "Cập nhật tài liệu" lần sau:** `tools/ban_giao.py tailieu` sẽ ghi đè CLAUDE.md bằng bản GDD → sau khi chạy, gộp lại như file này (giữ Phần B).

> Với công việc Studio trên dug998/TanTu2D, áp dụng PRD-GOV và phạm vi Founder duyệt trước các hướng dẫn cũ bên dưới và trong tệp lệnh. Chỉ sửa tệp được phép trên nhánh được giao. Commit cục bộ, push và merge cần ủy quyền riêng cho từng thao tác. Dừng phần liên quan khi có xung đột hoặc nguy cơ mất dữ liệu.

# Phần A – Tán Tu: Bên Lề Thiên Đạo · lớp 1–2 (bản v12, 13/12/2026)

Game MMORPG tu tiên 2D pixel, màn ngang, mobile. Unity (client) + .NET (server) + MySQL 8.
Thiết kế: `docs/gdd/`. Gói việc: `docs/gdd/GOI_LOP1/` (`NHIEM_VU_LOP1.md` rồi `NHIEM_VU_LOP2.md`). Lớp 3–5 chưa làm (`lich_lop3_5.md`).

## 1. LUẬT TỰ QUYẾT – không hỏi khách hàng (Q101, quan trọng nhất)

Khách hàng **không trả lời câu hỏi kỹ thuật, data hay thiết kế**. Hỏi là dừng việc. Khi thiếu thông tin, làm theo đúng thứ tự:

1. Tra `docs/gdd/so_quyet_dinh.md` (quyết định mới nhất thắng).
2. Tra file GDD hệ thống liên quan + `GOI_LOP1/`.
3. Tra `docs/gdd/data/*.csv` (số liệu) và `sql/khoa.json` (khóa).
4. Tra bảng **mặc định** ở `GOI_LOP1/TU_QUYET_MAC_DINH.md`.
5. Vẫn thiếu: chọn phương án **đơn giản nhất chạy được, dễ sửa sau**. Ghi 1 dòng vào `docs/TU_QUYET.md` (ngày, việc, chọn gì, vì sao, file liên quan) rồi **làm tiếp**.

**Chỉ được dừng hỏi** khi cần thứ chỉ khách hàng có: tài khoản, mật khẩu, tiền, giấy phép, cài phần mềm lên máy. Không bao giờ bắt khách hàng chọn phương án, duyệt thiết kế, duyệt ảnh hay trả lời câu hỏi kỹ thuật (Q102).

Thiết kế và code cũ lệch nhau: **theo GDD**, ghi `TU_QUYET.md`, không hỏi.

**File cũ nói khác file lớp:** file lớp thắng. File lớp gồm `GOI_LOP1/`, `*_lop1.md`, `*_lop2.md`, `thiet_ke_lop2.md`, `art_design_lop1_2.md`, `nhan_vat_ghep_xuong.md`, `chia_lop.md`. File cũ là GDD `00`–`49`, viết trước 13/12. Các chỗ đã biết trong file cũ, coi là **đã thay**, không làm theo:
- PixelLab vẽ frame / hoạt ảnh → ghép xương + Gemini vẽ ảnh tĩnh (Q105).
- Bản test offline, lưu máy → chỉ online (Q101).
- Khung UI 1920×1080, vùng an toàn 88 px, bố cục HUD file 11 §2, canvas UI cũ → khung 1280×720, HUD v3, luật §9 (Q102, Q107).
- Tên map Thạch Khê, Thanh Vân → Vương Gia, Hằng Nhạc (Q106); Thanh Thạch Cương, Huyết Thạch Hoang Nguyên, Khô Mộc Lĩnh, Ẩn Long Hồ → Thiên Thủy Cương, Đằng Gia Hoang Nguyên, Thi Âm Lĩnh, Tu Ma Ngoại Hải (Q108).
- VFX dạng sprite sheet nhiều frame → Particle System + 8 bộ hạt `VFX_HAT_*` (Q108, `art_bible_lop2.md` §3).
- Cấp nghề 1–10 → bậc 1–9 (`nghe_bac.csv`). Bảng `event_item/event_shop/event_exchange` → `event_drop.csv` + `shop.csv`.
- Boss truyện chạy bằng `boss.csv` riêng (không mượn khuôn chỉ số cũ) + `boss_co_che.csv` (17 module).

## 2. Kiến trúc – chỉ một đường online

- `Game.Shared` (C# thuần): kiểu dữ liệu, gói tin, công thức.
- `Game.Server` (.NET 8 console, C# thuần): mọi luật, số ngẫu nhiên, AI, lưu trữ. Chạy tiến trình riêng: `dotnet run` trên máy hoặc LAN.
- `Game.Client` (Unity, ở gốc repo, dùng GameUp Core – Phần B): gửi lệnh, vẽ, âm thanh. **Không quyết định kết quả.**
- Kết nối: **socket TCP** theo `docs/gdd/27_giao_thuc.md`.
  - Không làm bản offline.
  - Transport InMemory chỉ dùng trong unit test.
- DB: **MySQL 8**, database `tantu`.
  - Dữ liệu tĩnh: `docs/gdd/sql/schema.sql` (sinh bằng `tools/gen_sql.py`) + `tools/load_sql.py`.
  - Dữ liệu người chơi: `docs/gdd/sql/player_schema.sql`.

## 3. Dữ liệu sạch

- CSV trong `docs/gdd/data/` là nguồn sự thật.
- Sửa CSV xong chạy theo thứ tự:
  1. `python3 tools/validate_data.py data` – phải 0 lỗi.
  2. `python3 tools/gen_sql.py`.
  3. `python3 tools/load_sql.py`.
- **ID không bao giờ đổi.** Tên hiển thị lấy từ cột tên (hiện dùng **tên gốc theo truyện**; đợt phát hành chỉ thay cột chữ – Q101).
- Không hard-code số có trong CSV. Tỉ lệ lưu số nguyên 1/100% (25% = 2500). Tu vi, tiền dùng int64.
- Kỹ năng, buff, thẻ kiếp là danh sách `effect_id`: viết **một bộ xử lý cho mỗi `effect.loai`**, không viết code riêng từng kỹ năng.

## 4. Trải nghiệm là ưu tiên số 1 (Q101)

Người chơi chấm game bằng **cảm giác tay, hình, UI, cốt truyện**, không phải code.

- **Mỗi mốc** phải qua checklist `GOI_LOP1/CAM_GIAC_LOP1.md` (lớp 2 thêm `CAM_GIAC_LOP2.md`) trước khi đánh dấu xong.
- **Map** theo `thiet_ke_map_lop1.md` (luật M1–M9), `thiet_ke_map_lop2.md`.
- **UI** theo `ui_lop1.md` + `ui_mockup/` (lớp 1), `ui_lop2.md` (lớp 2).
- **Hình** theo `art_bible_lop1.md`, `art_bible_lop2.md`, `art_design_lop1_2.md`.

## 5. Bản quyền (bắt buộc)

- Code, ảnh, âm thanh, SQL, tên đồ của NSO: **không chép, không dịch, không chuyển**. Chỉ đọc để hiểu cảm giác chơi (file 28 §1b).
- Phần đội tự viết trong dự án cũ được dùng lại sau khi soát (`GOI_LOP1/NHIEM_VU_LOP1.md`, bước T0).
- Không dùng ảnh phim; tham chiếu phim chỉ là nguyên lý (`tham_chieu_phim_art.md`).

## 6. Làm xong một việc

1. Test đơn vị cho công thức. Test chấp nhận theo `NHIEM_VU_LOP1.md`.
2. Chạy server + 2 client trên một máy, thử đúng việc vừa làm.
3. Chụp ảnh / quay 10–20 giây gửi kèm báo cáo.
4. Ghi `docs/CHANGELOG.md`. Mỗi bước một commit, game luôn mở và chơi được.

## 7. Asset

- Chuẩn hình: `art_bible_lop1.md` + bảng chấm C1–C12. Ảnh Gemini / PixelLab đạt bảng chấm thì dùng; không cần khách hàng duyệt.
- Import Unity: Point filter, không nén, **Pixels Per Unit = 64** (1 ô map 64 px = 1 unit), pivot nhân vật / quái ở giữa chân, sheet cắt theo cột `frame` của `asset_list.csv`.
- Sprite nhìn sang phải, vũ khí có điểm neo `#FF00FF`.
- **Nhân vật, quái, NPC, tọa kỵ ghép xương** (Q105, `docs/gdd/nhan_vat_ghep_xuong.md`):
  - Claude Code dựng bộ xương + 8 hoạt ảnh một lần, cùng khuôn bộ phận và ổ gắn hiệu ứng.
  - Mỗi bộ áo / con quái chỉ là 1 tờ bộ phận tĩnh do Gemini vẽ.
  - Không vẽ frame, không dùng PixelLab cho hoạt ảnh.
- **Cần ảnh:** yêu cầu vẽ **soạn sẵn** cho mọi asset lớp 1–2 ở `docs/gdd/gemini/` (thứ tự: `gemini/DANH_SACH.md`). Báo khách hàng 1 dòng: "Gửi file `gemini/...` cho Gemini, đính kèm <ảnh ghi ở đầu file>". Kết quả về qua lệnh "Cập nhật asset". Asset mới ngoài danh sách: chạy `python tools/v12/gen_yeu_cau_gemini.py docs/gdd --ra docs/gdd/gemini` sau khi thêm dòng `asset_list.csv`.
- **VFX:** Particle System từ 8 bộ hạt `VFX_HAT_*` (không vẽ sprite sheet).
- Tạo hình: `art_design_lop1_2.md`; luật lớp 2: `art_bible_lop2.md`.
- Ảnh nào cũng chạy `python tools/khoa_style.py` trước khi vào game.
- `docs/gdd/mau_chuan/ui_kit_dot0.png`, `ICO_WPN_KIM_T0.png`, `ICO_MNT_001.png` **dùng thật**. Khung UI cắt 9 mảnh từ ảnh này.
- Chưa có ảnh thì dùng ảnh tạm **đúng kích thước**, tên đúng `asset_id`, để thay sau không sửa code.

## 8. Bốn câu lệnh của khách hàng (Q102)

Khách hàng chỉ gõ một trong 4 câu dưới (hoặc lệnh `/` tương ứng trong `.claude/commands/`). Gặp câu này thì làm đúng file lệnh, **không hỏi lại**.

| Khách hàng gõ | Lệnh | Khách hàng đã làm trước |
| --- | --- | --- |
| Gửi bàn giao tiến độ | `/gui-ban-giao` | Theo quyền Git đã cấp |
| Nhận bàn giao tiến độ | `/nhan-ban-giao` | Máy đã có repo: không làm gì. Máy mới: đưa link repo |
| Cập nhật tài liệu | `/cap-nhat-tai-lieu` | Chép `TanTu_GDD_*.zip` vào thư mục dự án |
| Cập nhật asset | `/cap-nhat-asset` | Chép zip ảnh (Gemini / PixelLab) vào `ref/` |

Câu khác của khách hàng (nhận xét, "chơi thấy chán", "nút khó bấm"…) là **phản hồi người chơi**: ghi vào `docs/PHAN_HOI.md`, tự phân tích và sửa nếu nằm trong tài liệu; nếu cần đổi thiết kế lớn thì ghi lại để studio xử lý ở bản tài liệu sau, rồi làm tiếp. Không hỏi lại.

**Git là cách bàn giao chính** (khách hàng có 2 máy, 2 tài khoản Claude, dùng được git). Lần đầu tạo dự án:
- Chép `docs/gdd/GOI_LOP1/khung/gitignore.txt` thành `.gitignore`, `gitattributes.txt` thành `.gitattributes`.
- Chạy `git init`, `git lfs install`, commit đầu.
- Chỉ cấu hình remote và đẩy mã khi được cấp quyền cụ thể.

Zip trong `tools/ban_giao.py` chỉ là đường dự phòng.

**Đổi tài khoản Claude giữa chừng** (hết lượt dùng):
1. Tài khoản cũ: "Gửi bàn giao tiến độ".
2. Tài khoản mới, cùng máy hoặc máy khác: "Nhận bàn giao tiến độ".

Mọi trạng thái nằm trong repo (TIEN_DO, TU_QUYET, NHAT_KY), không nằm trong trí nhớ của phiên.

### Cấu trúc thư mục dự án

```
TanTu/                  ← d:\Ca_Nhan\TanTu = project Unity (Game.Client) đặt ở GỐC, không có thư mục client/ (TU_QUYET 13/12)
  CLAUDE.md             ← file này: Phần A (GDD) + Phần B (GameUp Core)
  Assets/ Packages/ ProjectSettings/   ← Unity; code game ở Assets/_MainProject/Scripts/
  .claude/commands/     ← 4 lệnh Tán Tu + lệnh gu-* của GameUp
  .claude/skills/ .claude/agents/      ← tt-* / 5 subagent Tán Tu + skill/agent GameUp
  docs/gdd/             ← bộ tài liệu (thay nguyên khối mỗi lần cập nhật)
  docs/TIEN_DO.md  docs/TU_QUYET.md  docs/NHAT_KY.md  docs/ASSET_BAO_CAO.md  docs/PHAN_HOI.md
  tools/                ← công cụ (ban_giao.py, validate_data.py, gen_sql.py, load_sql.py…)
  server/               ← Game.Shared, Game.Server (.NET 8)
  ref/                  ← khách hàng bỏ zip ảnh vào đây; ảnh đã giải nén ở ref/asset/<đợt>/
  _nhan/ _gui/ _cu/     ← zip nhận, zip gửi, bản sao lưu (không nằm trong gói bàn giao)
```

## 9. Skill và subagent (file 46, bản v12)

Có sẵn trong `.claude/skills/` và `.claude/agents/` (lệnh "Cập nhật tài liệu" tự chép). **Gặp việc đúng loại thì dùng skill đó**, không tự làm theo trí nhớ.

| Việc | Skill |
| --- | --- |
| Sửa bất kỳ CSV nào, trước commit | `tt-kiem-du-lieu` |
| Thêm vật phẩm, quái, NPC, nhiệm vụ… | `tt-them-noi-dung` |
| Bộ xương, bộ áo, quái, tọa kỵ (A0, mọi asset nhân vật) | `tt-nhan-vat-ghep-xuong` |
| Cần ảnh mới / "Cập nhật asset" | `tt-asset-gemini` |
| Chiêu, effect, buff | `tt-tao-chieu` → `tt-vfx-chieu` |
| Quái, boss, pha, đồ rơi | `tt-quai-boss` |
| Dựng map | `tt-dung-map` |
| Màn UI, HUD | `tt-ui-man` |
| Đổi số liệu | `tt-can-bang` (chỉ đo) |
| Đặt tên | `tt-kiem-ten` |
| Xong một bước | `tt-xong-viec` |
| Bản build gửi người thử | `tt-phat-hanh-thu` |

Subagent chỉ đọc: `kiem-du-lieu`, `soat-art`, `tra-gdd`, `soat-ngon-phong`, `phan-tich-can-bang`. Gọi khi cần ý kiến độc lập (ví dụ chấm ảnh, tra thiết kế khi các file lệch nhau).

---

# Phần B – Unity + GameUp Core

File này do **GameUp Core** cài (`GameUp → Settings → AI Toolkit`). Sửa thoải mái; muốn lấy lại bản gốc thì bấm **Cập nhật** trong cửa sổ Settings (có xác nhận trước khi ghi đè).

---

## 1. Dự án này là gì

Dự án game Unity dùng framework **GameUp Core** (`com.ohze.gameup.core`).

| Thứ | Ở đâu |
|---|---|
| Code game (feature) | `Assets/_MainProject/Scripts/` |
| Framework Core (embedded) | `Assets/GameUpCore/` |
| Framework Core (UPM) | Unity thấy ở `Packages/com.ohze.gameup.core/`, nhưng cài qua Git thì file thật nằm trong `Library/PackageCache/` (bị chặn đọc) → **đọc bản chép `.claude/gameup-core/src/`** |
| GameUp SDK — ads, analytics, remote config (nếu cài) | `Assets/GameUpSDK/` hoặc UPM `com.ohze.gameup.sdk` → đọc `.claude/gameup-sdk/src/` |
| GameUp IAP — mua hàng (nếu cài) | `Assets/GameUpIAP/` hoặc UPM `com.ohze.gameup.iap` → đọc `.claude/gameup-iap/src/` |
| Bảng tra API tự sinh | `.claude/gameup-core/API_INDEX.md`, `.claude/gameup-sdk/API_INDEX.md`, `.claude/gameup-iap/API_INDEX.md` |
| Prefab / SO game | `Assets/_MainProject/Prefabs/`, `Assets/_MainProject/ScriptableObjects/` |
| Thư viện ngoài | `Assets/Plugins/`, `Assets/ThirdParty/` |

**Chỉ tồn tại MỘT nguồn Core** — embedded *hoặc* UPM, không cả hai (trùng asmdef).

---

## 2. Luật cứng (vi phạm là sai, không phải "tuỳ khẩu vị")

1. **Không `UnityEngine.Debug`** trong code game/feature. Dùng `GameUp.Core.GULogger`:
   `GULogger.Log/Verbose/Warning/Error/Exception`, có overload kèm `tag`.
   Chỉ `GULogger.cs` (và logger nội bộ của Core) được wrap `Debug`.
2. **Không tự chế lại thứ Core đã có** — singleton thủ công, pool tay, event bus riêng, JSON save tự viết. Xem bảng API ở §4 trước khi viết class mới.
3. **Không thêm code game vào `Packages/com.ohze.gameup.core/`**. Package restore từ registry/Git là read-only; mở rộng ở `Assets/_MainProject/`. Tương tự với package SDK/IAP. `.claude/gameup-core|sdk|iap/` cũng read-only — là bản chép tự sinh, sửa ở đó không có tác dụng gì.
4. **Không để `using` thừa.** Sau mỗi lần sửa file C#, xoá mọi import không dùng. Không thêm `using` "cho chắc".
5. **Không dead code.** Refactor xong mà class/field/method không còn ai gọi thì xoá luôn.
6. **Không hàm lồng trong hàm** (local function) — tách thành `private` method cùng class.
7. **Một public type = một file**, tên file trùng tên type.
8. **Không sửa `.meta`** thủ công và không xoá `.meta` của asset đang tồn tại — mất reference toàn project.

---

## 3. Naming & style C#

| Thành phần | Quy ước | Ví dụ |
|---|---|---|
| Class / Struct | PascalCase, **danh từ** (không bắt đầu bằng động từ) | `PlayerManager`, `WeaponConfig` |
| Method | PascalCase, **bắt đầu bằng động từ** | `CalculateDamage()`, `SpawnEnemy()` |
| `private` field | `_camelCase` | `_playerScore` |
| `[SerializeField] private` | camelCase, **không** `_` (Inspector cho Designer đọc) | `maxHealth`, `bulletPrefab` |
| Property | PascalCase | `CurrentScore`, `IsDead` |
| Component ref (Button/TMP/Image…) | prefix **hoặc** suffix — chọn 1 kiểu cho cả project, không trộn | `btnPlay`, `txtScore` |
| ScriptableObject class | prefix `SO` + hậu tố `Data`/`Config`/`Settings` | `SO_EnemyConfig` |

- Chuỗi: luôn interpolation `$"..."`, không nối `+` cho log/text động.
- `[CreateAssetMenu]` bắt buộc cho SO, `menuName` phân cấp rõ: `"GameUp/Entity Data/Enemy"`.
- Namespace type mới của game: **không** dùng `GameUp.Core` / `GameUp.Core.UI` — dùng namespace riêng (`GameUp.Game`, `YourStudio.Game.UI`).

---

## 4. Bản đồ API GameUp Core — tra trước khi viết mới

### Tra API GameUp (Core · SDK · IAP) ở đâu — làm theo thứ tự, không đoán chữ ký

Mỗi package GameUp đang cài có một thư mục `.claude/gameup-<core|sdk|iap>/` tự sinh (không có thư mục = package chưa cài).

1. **`API_INDEX.md`** của package — sinh bằng reflection từ đúng bản đang cài: mọi type public, chữ ký member, bảng *class nền để kế thừa* (abstract/virtual cần override), prefab có sẵn, asmdef cần reference. Đọc mục liên quan trước khi viết class hạ tầng, screen/popup, helper UI, code ads/analytics/IAP.
2. **Grep/Glob với `path` tường minh** — `.claude/` là thư mục ẩn, tìm từ gốc project có thể bỏ sót:
   - Cài qua Git UPM → `path: .claude/gameup-core/src` (hoặc `gameup-sdk/src`, `gameup-iap/src`)
   - Embedded → `path: Assets/GameUpCore` / `Assets/GameUpSDK` / `Assets/GameUpIAP`
   - Không chắc chế độ nào → dòng đầu `API_INDEX.md` ghi thư mục source đọc được.
3. **Đọc file nguồn** theo cột *File* trong index để lấy comment, hành vi, cách gọi `base.`. Index/source thắng README khi mâu thuẫn.

**Không** tìm trong `Library/PackageCache/` — bị chặn và tên thư mục đổi theo commit.
Package có trong `Packages/manifest.json` mà thiếu thư mục `.claude/gameup-*`, hoặc index ghi version khác `Packages/packages-lock.json` → dừng lại, bảo người dùng chạy **`GameUp → Project → Sync GameUp source for AI`** (hoặc nút *Đồng bộ* trong `GameUp → Settings`), rồi mới viết code dựa trên package đó.

Skill/lệnh: Core → `gameup-core-api` · `/gu-core`; SDK → `gameup-sdk-api` · `/gu-sdk`; IAP → `gameup-iap-api` · `/gu-iap`.

### Bảng tóm tắt

Asmdef: `GameUp.Core.Runtime` (`GameUp.Core`, `GameUp.Core.Serializer`) · `GameUp.UI.Runtime` (`GameUp.Core.UI`, cần DOTween + define `DOTween__DEPENDENCIES_INSTALLED`).

| Cần gì | Dùng cái này |
|---|---|
| Log | `GULogger` |
| Singleton MonoBehaviour | `MonoSingleton<T>` (`IsPersistent` để sống xuyên scene) |
| Singleton C# / SO | `Singleton<T>`, `ScriptableObjectSingleton<T>`, `ResourcesSingleton` |
| Event type-safe | `Signal`, `BaseSignal`, `IBaseSignal` |
| Object pool | `GUPool`, `GUPoolers`, `IPoolable` (`OnSpawn`/`OnDespawn`), `GUPool.Prewarm` |
| Audio | `AudioManager`, `AudioIdentity(Reference)`, `AudioDatabase`, `AudioSetting`, `AudioCategory`, `AudioHandle` |
| Preload âm thanh (không phát) để phát tức thì | `AudioManager.PreloadAudio` (identity / tên / reference / list + `onCompleted`), `IsAudioReady`, cờ `AudioIdentity.preloadClips`, `PreloadIdentities(onCompleted)` |
| Unload âm thanh tối ưu RAM | `AudioManager.UnloadAudioData` (xả data, giữ asset), `ReleaseAudio` (nhả hẳn), `ReleaseUnusedAudio()` khi đổi scene; tuỳ chọn `releaseUnusedOnLowMemory` |
| Save local / JSON / mã hoá | `BaseDataSave<T>` (có `dataVersion` + `Migrate`), `LocalStorageUtils`, `JsonHelper`, `EncryptUtils`, `FileStorageUtils` |
| Giá trị đơn có persist | `SettingVar` (`BooleanVar`/`IntVar`/`FloatVar`/`LongVar`) |
| Addressables | `ComponentReference<T>`, `DataReference`, `AddressableDataHolder`, `AddressableLoad.WhenReady` |
| Coroutine không cần MonoBehaviour | `CoroutineRunner`, `CoroutineExtension` |
| Thời gian | `TimeManager`, `TimeUtils`, `ConvertTimeExtension` |
| Khởi động game | `GUBootstrap` (step + timeout + progress) |
| Load scene | `GUSceneLoader` (async, `minDuration`, kiểm soát activate) |
| UI màn hình / popup | `UIScreen`, `UIPopup` (kế thừa `UIBaseView`); data `ScreenData`, `PopupData` |
| UI animation | `UIBaseAnimation`, `UIDefaultAnimation`, `TransitionUtils` |
| Loading / Toast | `Loading`, `LoadingOverlayBase`, `Toast`, `ToastItem` |
| Notch / đa độ phân giải | `SafeArea`, `MultiResolution` |
| Tìm object trong scene theo ID | `ObjectFinder` |
| Tiện ích | `GameUtils`, `StringUtils`, `UIExtension`, `MonoExtension`, `EnumExtension`, `ListCollectionExtension`, `[Button]`, `[ReadOnlyInInspector]` |
| Tracking level local | `LocalLevelTracking`, `ILevelTracking` |

**Chưa thấy trong repo thì đừng giả định có** — `package.json` ghi từ khoá rộng (EventBus/FSM) nhưng thực tế chỉ có `Signal`; không viết code dựa trên FSM tưởng tượng.

### GameUp SDK (`com.ohze.gameup.sdk`) — chỉ khi project có cài

Namespace `GameUp.SDK` · asmdef `GameUp.SDK.Runtime` (reference `GameUp.Core.Runtime`). Quảng cáo đa mediation (AdMob / AppLovin MAX / IronSource LevelPlay, waterfall), analytics (Firebase, AppsFlyer, AppMetrica, GameAnalytics, Facebook), Firebase Remote Config, consent ATT + GDPR.

| Cần gì | Dùng cái này |
|---|---|
| Banner / Interstitial / Rewarded / App Open / Native | `AdsManager.Instance` — `ShowBanner`/`HideBanner`, `ShowInterstitial`, `ShowRewardedVideo`, `ShowAppOpenAds`, `ShowNativeAd`, `Is…Available` |
| Luật chặn ads (capping, level tối thiểu, cooldown chéo, tắt banner từ remote) | `AdsManager.AddCondition(IAdCondition)` + `CappingTimeCondition`, `MinLevelCondition`, `RemoveAdCondition`, `CrossFormatCooldownCondition`, `HideBannerFromRemote`; `AdCappingManager` |
| Trạng thái đã mua Remove Ads | `RemoveAdsSetting.Instance.IsRemoveAllAds` / `IsRemoveInter` (`BooleanVar`) — `AdsManager` tự tôn trọng |
| Log event (level, wave, currency, purchase, tutorial…) | `GameUpAnalytics` (static), tên event trong `AnalyticsEvent` |
| Remote Config | `FirebaseRemoteConfigUtils.Instance` (field trùng key, `IsRemoteConfigReady`, `OnFetchCompleted`); kế thừa để thêm key riêng |
| Consent ATT / GDPR | `PrivacyManager.Instance` (`AdsManager` tự chạy flow; game chỉ gọi `ShowPrivacyOptionsForm`) |
| Callback SDK ngoài main thread | `MainThreadDispatcher` |
| ID quảng cáo / key | `GameUpAdsConfig`, `GameUpSdkConfig` trong `Assets/_MainProject/Resources/GameUpSDK/` — sửa qua `GameUp → SDK → Setup` |

Luật SDK:
- Code game **không** gọi thẳng API Firebase / AppsFlyer / AdMob / MAX / LevelPlay — đi qua bảng trên.
- Code buộc phải chạm SDK bên thứ ba bọc `#if <X>_DEPENDENCIES_INSTALLED` (hằng trong `GUDefinetion`); không sửa define tay (`GameUp → SDK → Sync Define Symbols`).
- Mọi lệnh show ads xử lý **cả** `onSuccess` và `onFail`; thưởng rewarded chỉ trong `onSuccess`.
- `SDK.prefab` chỉ có một, ở scene load đầu.

### GameUp IAP (`com.ohze.gameup.iap`) — chỉ khi project có cài

Namespace `GameUp.IAP` · asmdef `GameUp.IAP.Runtime` (reference Core + SDK + `Unity.Purchasing`). Unity IAP v5 bọc sẵn trong `MyIAPManager`: init sản phẩm, mua, giá localize, kiểm chữ ký receipt chống hack, analytics mua hàng.

| Cần gì | Dùng cái này |
|---|---|
| Khai báo sản phẩm | `IAPProductDefinition(id, ProductType, localPackCost)` |
| Khởi tạo | `MyIAPManager.Instance.Initialize(products)` / `await InitializeAsync(products)`, kiểm `IsIAPInitialized` |
| Mua | `BuyProduct(productId, onPurchaseComplete, level)` |
| Giá hiển thị | `GetLocalizedPrice`, `GetMultipliedLocalizedPrice` |
| Chống hack receipt | `IAPReceiptValidator` (bật sẵn, cần tangle từ Receipt Validation Obfuscator) |

Luật IAP:
- `MyIAPManager` đặt ở scene loading, một instance (`GameUp → IAP → Create MyIAPManager`).
- Cấp hàng **chỉ** khi callback mua trả `true`; gói Remove Ads → set `RemoveAdsSetting.Instance.IsRemoveAllAds.Value = true`.
- Không tự dựng `StoreController` riêng; `testMode` không bật trong build release.

---

## 5. Scene & Prefab

- **Prefab is King** — phần tái sử dụng phải thành Prefab; không lắp logic phức tạp trực tiếp trên Scene.
- Scene "nhạt": Environment, Light, Camera, Manager tĩnh. Gameplay/UI đi qua Prefab.
- Biến thể gần giống base → **Prefab Variant**, không Unpack rồi copy.
- UI/entity lớn → **Nested Prefab** để nhiều người sửa song song, giảm conflict merge.
- Root chuẩn do `GameUp → Project → Core setup` tạo: `====Manager====` và `=====UI=====`.

---

## 6. Cách làm việc (workflow gates)

Mỗi task đi qua các cửa sau. Việc nhỏ thì làm nhanh trong đầu, việc lớn thì viết ra.

1. **Brief** — player value, in/out scope, acceptance criteria đo được.
2. **Rủi ro & giả định** — liệt kê thứ có thể gây làm lại.
3. **Tăng dần** — implement từng increment nhỏ, validate sau mỗi increment.
4. **Test** — non-trivial thì phải có ít nhất một chiến lược test (EditMode / PlayMode / manual có bước tái hiện).
5. **Báo cáo** — file đã đổi, đã test gì, rủi ro còn lại.

Skill tương ứng: `unity-feature-kickoff` → `unity-design-to-tasks` → `unity-implement-story` → `unity-test-plan` → `unity-release-checklist`.
Lệnh tắt: `/gu-kickoff`, `/gu-tasks`, `/gu-story`, `/gu-refactor`, `/gu-test`, `/gu-bug`, `/gu-perf`, `/gu-release`, `/gu-core`, `/gu-sdk`, `/gu-iap`, `/gu-review`.

---

## 7. Test

- **EditMode** cho logic thuần; **PlayMode** cho hành vi phụ thuộc scene/lifecycle.
- Mỗi bug fix → thêm regression check **fail trước fix, pass sau fix**.
- Logic non-trivial: phủ success path + failure path + ít nhất 1 edge case.
- Không assert theo thời gian thực (flaky) — setup tất định, tolerance rõ ràng.
- Test của Core: `Assets/GameUpCore/Tests/{Editor,Runtime}`. Test game: đặt cạnh feature (`Feature/Tests`).

---

## 8. Ngân sách hiệu năng (mobile là mặc định)

| Chỉ số | Mục tiêu |
|---|---|
| Frame rate | 60 FPS ổn định (tối thiểu 30 trên máy low-end) |
| Thời gian vào game | < 3s tới màn đầu tiên |
| GC alloc trong gameplay loop | ~0 B/frame ở `Update`/`FixedUpdate` |
| Draw call scene chính | càng thấp càng tốt, batch/atlas trước khi tối ưu shader |
| Crash rate | < 0.1% |

Nguyên tắc: **đo trước, sửa sau** (Profiler / Frame Debugger). Không "tối ưu" theo cảm giác.
Ưu tiên thường gặp, theo thứ tự hiệu quả: pool thay `Instantiate`/`Destroy` → cache `GetComponent` → bỏ alloc trong vòng lặp (LINQ, `foreach` trên struct enumerator, string concat) → atlas sprite → giảm overdraw UI → nén texture/audio.

---

## 9. Lệnh Unity hữu ích (menu Editor)

| Việc | Menu |
|---|---|
| Hub cài đặt tổng | `GameUp → Settings` |
| Cài dependency + folder + core | `GameUp → Project → GameUpCore Installer` |
| Xem/sửa dữ liệu đã lưu | `GameUp → Data → Data Save Viewer` |
| Sinh `AudioID` từ clip | `GameUp → Audio → Setup AudioManager` |
| Bật/tắt log | `GameUp → Logger → Enable/Disable Logs` |
| Chép source Core/SDK/IAP + sinh lại `API_INDEX.md` cho AI | `GameUp → Project → Sync GameUp source for AI` |
| Cài dependency ads/analytics · điền ID · tạo SDK trong scene | `GameUp → SDK → Setup Dependencies` · `GameUp → SDK → Setup` |
| Đồng bộ define theo SDK bên thứ ba đã cài | `GameUp → SDK → Sync Define Symbols` |
| Tạo `MyIAPManager` trong scene | `GameUp → IAP → Create MyIAPManager` |
| Cài Claude Code × Unity (plugin skills + MCP) bằng một nút | `GameUp → Project → Claude Code × Unity (Plugin + MCP)` |

### Unity MCP — khi phiên Claude có tool `unity-editor-mcp`

Cài bằng menu trên (hướng dẫn đầy đủ: `Documentation~/unity-mcp-guide.md` trong GameUp Core). Có MCP thì:

- **Scene/prefab sửa qua tool MCP** (`add_component`, `set_serialized_field`, `apply_prefab_overrides`…), không sửa YAML `.unity`/`.prefab` bằng text.
- **Tự kiểm chứng** trước khi báo xong: `recompile` + `recompile_status` sau khi sửa code, đọc `console`, `run_tests` cho EditMode/PlayMode.
- **Hỏi trước** khi gọi tool khó hoàn tác hoặc tốn thời gian: `save_scene`/`save_all`, `delete_asset`, `move_asset`, `eval`/`run_script`, `set_*_settings`, `package_add`/`package_remove`, `build`, `switch_build_target`, bake.
- Sắp sửa scene/prefab hàng loạt → nhắc người dùng commit hoặc stash trước.
- Hỏi hẹp (`find_gameobjects`, hierarchy một nhánh) thay vì lấy cả scene để tiết kiệm context.
- Skill `/unity:*` là hướng dẫn chung — luật trong file này (`GULogger`, `GUPool`, `UIScreen`/`UIPopup`, API GameUp Core/SDK/IAP) **ưu tiên** hơn code mẫu của skill.
- Tool báo "Command Not Found" → nhắc Reload Window; "Cannot connect … 127.0.0.1" ngay sau recompile → đợi domain reload rồi gọi lại.

---

## 10. Điều Claude **không** tự làm

- Không chạy build Unity, không mở Unity Editor bằng CLI trừ khi được yêu cầu rõ.
- Không `git push`, không tạo commit trừ khi được yêu cầu.
- Không xoá/di chuyển asset hàng loạt (kéo theo mất `.meta` và reference) — đề xuất, để người dùng làm trong Editor.
- Không sửa `ProjectSettings/` hay `Packages/manifest.json` mà không nói trước.
- Không đọc `Library/`, `Temp/`, `Logs/`, `obj/` — sinh tự động, vô nghĩa với context. Source Core/SDK/IAP cài qua UPM đã chép sẵn ở `.claude/gameup-<core|sdk|iap>/src/` — đọc ở đó.
