---
description: Cập nhật tài liệu – thay bộ GDD mới từ file TanTu_GDD_*.zip và điều chỉnh việc đang làm
---
Khách hàng vừa gõ "Cập nhật tài liệu" (đã bỏ file `TanTu_GDD_*.zip` vào gốc dự án hoặc `_nhan/`). Làm hết, không hỏi:

1. **Lần đầu** (thư mục chưa có `tools/ban_giao.py`): giải nén zip, chép thư mục `gdd10/` thành `docs/gdd/`, chép `docs/gdd/tools/` ra `tools/`, rồi chạy `python tools/ban_giao.py tailieu` để công cụ chép `CLAUDE.md`, lệnh, **skill và subagent** vào đúng chỗ. Làm tiếp bước 2.
   Các lần sau: chạy `python tools/ban_giao.py tailieu`. Công cụ tự:
   - thay `docs/gdd/`, cất bản cũ vào `_cu/`;
   - chép `GOI_LOP1/CLAUDE.md` ra `CLAUDE.md`, `GOI_LOP1/lenh/` ra `.claude/commands/`, `GOI_LOP1/skills/` ra `.claude/skills/`, `GOI_LOP1/agents/` ra `.claude/agents/`, `tools/` ra gốc;
   - in ra các quyết định Q mới.
2. Đọc lại `CLAUDE.md` mới. Đọc các dòng Q mới trong `docs/gdd/so_quyet_dinh.md` và mục mới nhất của `docs/gdd/CHANGELOG_GDD.md`.
3. So với code và `docs/TU_QUYET.md`:
   - Tài liệu mới **luôn thắng**. Dòng TU_QUYET nào bị quyết định mới thay thì đánh dấu "thay bởi Qxx".
   - Code lệch tài liệu mới: thêm việc sửa vào `docs/TIEN_DO.md`, ưu tiên ngay sau việc đang dở.
4. Dữ liệu: `python tools/validate_data.py docs/gdd/data` → `python tools/gen_sql.py` → `python tools/load_sql.py`. Chạy lại test.
5. Lần đầu: bắt đầu từ bước T0 trong `docs/gdd/GOI_LOP1/NHIEM_VU_LOP1.md`.
6. Báo khách hàng tối đa 3 dòng: bản tài liệu, các Q mới ảnh hưởng gì, việc đang làm tiếp.
