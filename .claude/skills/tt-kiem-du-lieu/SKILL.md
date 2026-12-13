---
name: tt-kiem-du-lieu
description: Chạy đủ bộ kiểm dữ liệu và công cụ của Tán Tu. Dùng sau MỌI lần sửa file trong docs/gdd/data, sau "Cập nhật tài liệu", và trước mọi commit có đổi dữ liệu.
---
# Kiểm dữ liệu Tán Tu

Chạy từ gốc dự án, **đúng thứ tự**, dừng ở lệnh đầu tiên báo lỗi:

```bash
python tools/validate_data.py docs/gdd/data          # phải: "0 lỗi" (cảnh báo được phép)
python tools/v11/validate_v11.py docs/gdd/data       # phải: "LỖI: 0"
python tools/kiem_cheo_auto.py docs/gdd/data         # phải: "50 đạt" (hoặc đủ số khẳng định hiện có)
NT_GDD=docs/gdd node tools/sim/parity_playtest.js docs/gdd/data   # phải: "15/15 khớp"
python tools/v11/can_bang_map_lop1.py docs/gdd/data > docs/CAN_BANG_MAP.md   # mã thoát 0
python tools/test_khoa_style.py                      # phải: "ĐẠT 10/10"
python tools/gen_sql.py                              # sinh lại docs/gdd/sql/schema.sql + khoa.json
python tools/load_sql.py --password <mật khẩu MySQL local>   # nạp lại DB tantu
```

## Khi có lỗi
1. Đọc dòng lỗi, mở đúng file CSV + dòng. Sửa **dữ liệu** cho khớp GDD; không sửa script kiểm cho "qua".
2. Lỗi do GDD tự mâu thuẫn: theo thứ tự ưu tiên ở `CLAUDE.md` §1 (sổ quyết định → file lớp → GDD cũ), ghi 1 dòng `docs/TU_QUYET.md`.
3. Chạy lại từ đầu tới khi sạch.

## Không được
- Không sửa số cân bằng (sát thương, tỉ lệ, kinh tế) chỉ để qua kiểm. Đổi số phải qua skill `tt-can-bang`.
- Không bỏ qua lệnh nào vì "chậm".

## Báo cáo
Ghi 1 dòng vào `docs/NHAT_KY.md`: ngày giờ · 7 kết quả · số dòng dữ liệu.
