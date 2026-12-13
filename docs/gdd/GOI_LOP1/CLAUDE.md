# CLAUDE.md – Tán Tu: Bên Lề Thiên Đạo · lớp 1–2 (bản v12, 13/12/2026)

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
- `Game.Client` (Unity): gửi lệnh, vẽ, âm thanh. **Không quyết định kết quả.**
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
| Gửi bàn giao tiến độ | `/gui-ban-giao` | – (Claude Code commit + push git) |
| Nhận bàn giao tiến độ | `/nhan-ban-giao` | Máy đã có repo: không làm gì. Máy mới: đưa link repo |
| Cập nhật tài liệu | `/cap-nhat-tai-lieu` | Chép `TanTu_GDD_*.zip` vào thư mục dự án |
| Cập nhật asset | `/cap-nhat-asset` | Chép zip ảnh (Gemini / PixelLab) vào `ref/` |

Câu khác của khách hàng (nhận xét, "chơi thấy chán", "nút khó bấm"…) là **phản hồi người chơi**: ghi vào `docs/PHAN_HOI.md`, tự phân tích và sửa nếu nằm trong tài liệu; nếu cần đổi thiết kế lớn thì ghi lại để studio xử lý ở bản tài liệu sau, rồi làm tiếp. Không hỏi lại.

**Git là cách bàn giao chính** (khách hàng có 2 máy, 2 tài khoản Claude, dùng được git). Lần đầu tạo dự án:
- Chép `docs/gdd/GOI_LOP1/khung/gitignore.txt` thành `.gitignore`, `gitattributes.txt` thành `.gitattributes`.
- Chạy `git init`, `git lfs install`, commit đầu.
- Khách hàng đưa link repo GitHub riêng tư thì `git remote add origin <link>` và `git push -u origin main`.

Zip trong `tools/ban_giao.py` chỉ là đường dự phòng.

**Đổi tài khoản Claude giữa chừng** (hết lượt dùng):
1. Tài khoản cũ: "Gửi bàn giao tiến độ".
2. Tài khoản mới, cùng máy hoặc máy khác: "Nhận bàn giao tiến độ".

Mọi trạng thái nằm trong repo (TIEN_DO, TU_QUYET, NHAT_KY), không nằm trong trí nhớ của phiên.

### Cấu trúc thư mục dự án

```
TanTu/                  ← thư mục dự án mới, sạch
  CLAUDE.md             ← chép từ docs/gdd/GOI_LOP1/CLAUDE.md
  .claude/commands/     ← 4 lệnh, chép từ docs/gdd/GOI_LOP1/lenh/
  docs/gdd/             ← bộ tài liệu (thay nguyên khối mỗi lần cập nhật)
  docs/TIEN_DO.md  docs/TU_QUYET.md  docs/NHAT_KY.md  docs/ASSET_BAO_CAO.md  docs/PHAN_HOI.md
  tools/                ← công cụ (ban_giao.py, validate_data.py, gen_sql.py, load_sql.py…)
  docs/gdd/sql/         ← schema sinh từ CSV (tools/gen_sql.py)
  .claude/skills/ .claude/agents/  ← 13 skill + 5 subagent, chép từ docs/gdd/GOI_LOP1/
  server/               ← Game.Shared, Game.Server (.NET 8)
  client/               ← project Unity (Game.Client)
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
