---
description: Nhận bàn giao tiến độ – lấy tiến độ mới nhất từ git và làm tiếp đúng chỗ dừng
---
Khách hàng vừa gõ "Nhận bàn giao tiến độ". Làm hết, không hỏi:

1. Lấy bản mới nhất:
   - Thư mục đã là repo git: `git pull`.
   - Thư mục trống, khách hàng đưa link repo: `git clone <link> .`
   - Không có git mà có file `TanTu_bangiao_*.zip`: giải nén vào thư mục hiện tại. Đã có `tools/ban_giao.py` thì chạy `python tools/ban_giao.py nhan`.
   - Repo có Git LFS (`.gitattributes`): chạy `git lfs install` và `git lfs pull`.
2. Đọc theo thứ tự: `CLAUDE.md` → `docs/TIEN_DO.md` → `docs/TU_QUYET.md` → `docs/NHAT_KY.md` (20 dòng cuối).
3. Kiểm tra môi trường: Unity (đúng bản ghi trong TIEN_DO), .NET 8 SDK, MySQL 8, Python 3 + Pillow, Git LFS.
   - Thiếu phần mềm: báo **một danh sách cài đặt có link tải**. Đây là việc duy nhất cần khách hàng. Trong lúc đó làm tiếp phần không cần phần mềm đó.
4. Dựng lại DB:
   - Tạo database `tantu`.
   - Chạy `sql/schema.sql`, rồi `python tools/load_sql.py`, rồi `sql/player_schema.sql`.
   - Có `sql/dump_nguoi_choi.sql` thì nạp vào.
5. Build server + client, chạy test. Kết quả phải giống mục "Kết quả test" trong TIEN_DO; khác thì sửa trước.
6. Làm tiếp đúng "Bước tiếp theo" trong TIEN_DO.
7. Báo khách hàng 2 dòng:
   - "Đã nhận bàn giao <commit hoặc file>, đang ở mốc <...>"
   - "Đang làm: <bước>"
