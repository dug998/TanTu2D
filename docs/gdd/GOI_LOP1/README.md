# GÓI BÀN GIAO LỚP 1–2 – Tán Tu: Bên Lề Thiên Đạo (13/12/2026, v12.0)

> Gói này đủ để Claude Code tự làm **lớp 1 rồi lớp 2** từ một dự án mới, sạch, không hỏi khách hàng. Lớp 3–5: lịch studio ở `lich_lop3_5.md`.

## Khách hàng chỉ làm 4 việc

| Việc | Khách hàng làm | Rồi gõ trong Claude Code |
| --- | --- | --- |
| Bắt đầu / có tài liệu mới | Chép `TanTu_GDD_*.zip` vào thư mục dự án (lần đầu: thư mục trống) | **Cập nhật tài liệu** |
| Gửi Gemini đúng file trong `docs/gdd/gemini/` Claude Code báo (kèm ảnh ghi ở đầu file), nhận zip ảnh | Chép zip ảnh vào thư mục `ref/` | **Cập nhật asset** |
| Đổi máy / đổi tài khoản Claude | – | **Gửi bàn giao tiến độ** (Claude Code đẩy lên git) |
| Ở máy / tài khoản kia | Máy mới: mở thư mục trống, đưa link repo | **Nhận bàn giao tiến độ** |

Chi tiết từng lệnh: `GOI_LOP1/lenh/*.md` (được chép thành `.claude/commands/`). Skill: `GOI_LOP1/skills/` → `.claude/skills/`; subagent: `GOI_LOP1/agents/` → `.claude/agents/`. Công cụ: `tools/ban_giao.py`.

## Claude Code đọc theo thứ tự

1. `GOI_LOP1/CLAUDE.md` → chép ra gốc dự án làm `CLAUDE.md`. Gồm luật tự quyết, kiến trúc online, dữ liệu, bản quyền, 4 lệnh, cấu trúc thư mục.
2. `chia_lop.md`: lớp 1, 2 gồm gì.
3. `GOI_LOP1/NHIEM_VU_LOP1.md` (T0 → M7) rồi `GOI_LOP1/NHIEM_VU_LOP2.md` (M8 → M15): thứ tự, tiêu chí xong.
4. `GOI_LOP1/CAM_GIAC_LOP1.md`, `CAM_GIAC_LOP2.md`: checklist trải nghiệm bắt buộc.
5. `GOI_LOP1/TU_QUYET_MAC_DINH.md`: thiếu thông tin thì chọn gì.
6. Thiết kế lớp 1:
   - `thiet_ke_map_lop1.md`;
   - `phan_tich_ui_ux_lop1.md` → `ui_lop1.md` (+ mockup Design "Tán Tu – UI lớp 1": https://claude.ai/artifact/RSe46ehih5SrYZhSjhQwLq);
   - `art_bible_lop1.md`, `nhan_vat_ghep_xuong.md`, `mau_chuan/`.
6b. Thiết kế lớp 2: `thiet_ke_lop2.md` → `thiet_ke_map_lop2.md`, `ui_lop2.md`, `art_bible_lop2.md`, `art_design_lop1_2.md`, `gemini/DANH_SACH.md`.
7. `sql/` (sinh lại bằng `tools/gen_sql.py`):
   - `schema.sql`: 157 bảng tĩnh, 113 khóa ngoại;
   - `player_schema.sql`: 13 bảng người chơi;
   - `khoa.json`: thứ tự nạp.
8. `so_quyet_dinh.md`: khi cần biết vì sao (Q01–Q108).

## Dự án cũ

Không mở hay sửa trong thư mục dự án mới. Bước T0 chỉ đọc dự án cũ để phân loại.
- Phần đội tự viết: chép sang.
- Phần của NSO hoặc chưa rõ nguồn: bỏ. Gồm cả canvas UI cũ, vì UI cũ dựng tạm từ NSO, **không dùng làm tham chiếu**.

## Kiểm dữ liệu (chạy lúc đóng gói)

- `validate_data`: 0 lỗi.
- `validate_v11`: 0 lỗi.
- `kiem_cheo_auto`: 50/50.
- Nạp thử SQL: 0 lỗi khóa.
- `parity_playtest`: 15/15.
- `ban_giao.py`: chạy thử đủ 4 lệnh.
- `can_bang_map_lop1.py` (mặc định đo lớp 1 + 2; `--lop 2` đo riêng): mã thoát 0.
- `test_khoa_style.py`: 10/10.

## Không có trong gói này

Nội dung Nguyên Anh trở lên (lớp 3–5): studio làm theo `lich_lop3_5.md`, gói sau sẽ thêm `NHIEM_VU_LOP3.md`.
