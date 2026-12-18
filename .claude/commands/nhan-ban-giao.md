---
description: Nhận bàn giao tiến độ – lấy tiến độ mới nhất từ git và làm tiếp đúng chỗ dừng
---
## Nhận main ngày 18/12/2026

Trên main, kiểm tra git status, đọc README.md, docs/TIEN_DO.md và ArtLab/README.md. Kiểm Git LFS, Check-SonMon.ps1 và Check-Breeze.ps1. Báo mốc HEAD và việc dở. Giữ nguyên Quality Gate, bản Play và dữ liệu máy nhận. Dừng trước hướng dẫn lịch sử bên dưới.

## Nhận nhánh Gió núi ngày 17/12/2026

Khi nhận `task/prd-00b-baseline-hygiene` hoặc demo Gió núi, dùng quy trình sau và dừng trước phần lịch sử.

1. Máy mới chưa có repo thì làm theo [README](../../README.md) để clone đúng nhánh. Nếu đã có repo, kiểm tra `git status -sb` và nhánh hiện tại trước. Không đổi nhánh, ghi đè hoặc rebase trên cây có việc dở. Đồng bộ đúng nhánh sạch bằng fast-forward.
2. Đọc CLAUDE.md, docs/TIEN_DO.md, docs/TU_QUYET.md và 20 dòng cuối docs/NHAT_KY.md. Chạy `git lfs pull`, `git lfs fsck` và `./ArtLab/Check-Breeze.ps1` trên Windows. Đối chiếu 141 tệp và báo rõ nếu còn thiếu.
3. Báo SHA đã nhận, cách mở `ArtLab/LangGioNui.cmd` và dự án Unity 6000.3.21f1 tại `ArtLab/BreezeLab`. Chỉ tiếp tục công việc theo quyền hiện hành. Không dựng DB, chạy full server hoặc tự bật Studio Runner khi nhận demo.

## Lịch sử nhận dự án chính

Chỉ áp dụng theo phạm vi riêng được Founder duyệt.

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
