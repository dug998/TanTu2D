# Danh mục gói tài liệu Tán Tu – v12.0 (13/12/2026)

> **Phạm vi làm ngay: lớp 1 rồi lớp 2** (cấp 1–27, Ngưng Khí → Kết Đan, 5 phái, 37 map, online, máy chủ 100 người). Lớp 3–5 có khung + dữ liệu thô; studio hoàn thiện theo `lich_lop3_5.md`.
> Gói có 97 file thiết kế (.md), 158 file dữ liệu (≈ 16.800 dòng CSV), 41 công cụ kiểm / sinh / mô phỏng, SQL, mockup UI, mẫu phong cách, 181 yêu cầu vẽ soạn sẵn (`gemini/`), 13 skill + 5 subagent cho Claude Code.

## 1. Đọc gì trước (theo thứ tự)

| # | File | Nội dung |
| --- | --- | --- |
| 1 | `BAT_DAU_O_DAY.md`, `GOI_LOP1/README.md` | Cách dùng gói, 4 câu lệnh của khách hàng |
| 2 | `GOI_LOP1/CLAUDE.md` | Luật cho AI lập trình: tự quyết, kiến trúc online, dữ liệu, bản quyền, asset, skill, bàn giao git |
| 3 | `chia_lop.md` | 5 lớp sản phẩm, mỗi lớp gồm gì, trạng thái tài liệu |
| 4 | `GOI_LOP1/NHIEM_VU_LOP1.md` → `NHIEM_VU_LOP2.md`; `CAM_GIAC_LOP1.md`, `CAM_GIAC_LOP2.md`; `TU_QUYET_MAC_DINH.md` | Thứ tự T0, A0, M0–M7 rồi M8–M15 + tiêu chí xong; checklist trải nghiệm; mặc định khi thiếu thông tin |
| 5 | `thiet_ke_map_lop1.md`, `thiet_ke_map_lop2.md` | Map: sơ đồ, gốc truyện / phim, cân bằng, bảng thông số vẽ |
| 6 | `thiet_ke_lop2.md` | Hệ thống lớp 2: phái mới, đạo tâm + Hồng Lôi, PK, Vực Ngoại, 17 module boss, hoạt động, chuỗi nhiệm vụ, điểm nối lớp 3 |
| 7 | `phan_tich_ui_ux_lop1.md` → `ui_lop1.md` → `ui_mockup/`; `ui_lop2.md` | UI: quy trình, thước đo, HUD, màn chức năng |
| 8 | `art_bible_lop1.md`, `art_bible_lop2.md`, `art_design_lop1_2.md`, `nhan_vat_ghep_xuong.md`, `mau_chuan/`, `palette_master.png` | Phong cách, tạo hình từng phái / quái / boss / map, nhân vật ghép xương, VFX Particle System |
| 9 | `gemini/DANH_SACH.md` → `gemini/lop1/`, `gemini/lop2/` | Yêu cầu vẽ soạn sẵn, thứ tự gửi |
| 10 | `so_quyet_dinh.md` | Q01–Q108: mọi quyết định và lý do |
| 11 | `lich_lop3_5.md` | Lịch studio hoàn thiện lớp 3–5 |
| 12 | `00`–`49_*.md` | GDD đầy đủ từng hệ thống (cả lớp 3–5; file lớp thắng khi khác) |

## 2. Dữ liệu và công cụ

| Nhóm | File | Kiểm bằng |
| --- | --- | --- |
| Dữ liệu trò chơi | `data/*.csv`, `_schema.json`, `server_config.json` | `tools/validate_data.py data`; `tools/v11/validate_v11.py`; `tools/kiem_cheo_auto.py` (50 khẳng định) |
| SQL | `sql/schema.sql` (158 bảng), `player_schema.sql` (13 bảng), `khoa.json` | `tools/gen_sql.py`, `tools/load_sql.py` |
| Cân bằng | `tools/sim/*`, `tools/v11/can_bang_map_lop1.py --lop 1,2` | `parity_playtest.js` 15/15; cân bằng map mã thoát 0 |
| Asset | `asset_list.csv`, `lop_asset.csv`, `art_spec.csv`, `map_thong_so_lop1.csv`, `map_thong_so_lop2.csv`, `hieu_ung_ngoai_hinh.csv` | `tools/khoa_style.py` + `tools/test_khoa_style.py` 10/10 |
| Sinh lớp 2 | `tools/v12/*.py` (map, boss, nhiệm vụ, hệ thống, thẻ tồn tại, yêu cầu Gemini) | Chạy lại được, ghi đè theo khóa |
| Bàn giao | `tools/ban_giao.py`, `GOI_LOP1/lenh/*.md`, `GOI_LOP1/skills/`, `GOI_LOP1/agents/`, `GOI_LOP1/khung/` | Chạy thử đủ 4 lệnh |

## 3. Trạng thái kiểm lúc đóng gói

Ghi ở `CHANGELOG_GDD.md` mục v12.0 (chạy lại toàn bộ trước khi nén).

## 4. Biết trước, không chặn lớp 1–2

| Mục | Vì sao chưa | Khi nào |
| --- | --- | --- |
| Khuôn bộ phận nhân vật, bộ xương, `cat_bo_phan.py` | Claude Code dựng ở bước A0 | Tuần đầu làm |
| Ảnh Gemini nhóm nhân vật / quái / boss | Cần khuôn A0 trước (gửi nhóm map, icon, UI trước) | Sau A0 |
| Lớp 3–5 | Đang theo lịch studio | `lich_lop3_5.md` |
| Cẩm nang người chơi (file 44, web) | Bản v10 cũ tên Nghịch Thiên | Lớp 4, trước phát hành |
| Tên làng, tên trấn | Truyện không đặt tên ⇒ tên tự đặt ⚠ | Đổi chữ được bất cứ lúc nào, ID giữ |
| Kích thước nút UI | Mới tính trên giấy | Thử 5 người trên điện thoại ở M5 |
