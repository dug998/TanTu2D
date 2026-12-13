---
description: Gửi bàn giao tiến độ – lưu toàn bộ tiến độ lên git để làm tiếp ở máy / tài khoản khác
---
Khách hàng vừa gõ "Gửi bàn giao tiến độ" (sắp đổi máy, hoặc đổi tài khoản Claude vì hết lượt). Làm hết, không hỏi:

1. Dừng ở điểm an toàn: code biên dịch được, test đang qua. Việc đang dở thì ghi rõ dở ở đâu.
2. Viết lại `docs/TIEN_DO.md` theo mẫu `docs/gdd/GOI_LOP1/MAU_TIEN_DO.md`. Bước tiếp theo phải cụ thể tới tên file / hàm.
3. MySQL đang chạy: xuất dữ liệu người chơi test ra `sql/dump_nguoi_choi.sql` (mysqldump các bảng trong `sql/player_schema.sql`).
4. **Git (cách chính):**
   ```
   git add -A
   git commit -m "Bàn giao <ngày giờ>: <mốc> – <bước tiếp theo>"
   git push
   ```
   - Repo chưa có remote: báo khách hàng 1 dòng "Cần tạo repo riêng tư trên GitHub và gửi link", rồi làm bước 5.
   - Push lỗi vì máy kia đã đẩy trước: `git pull --rebase` rồi push lại. Xung đột thì giữ bản mới nhất theo `docs/TIEN_DO.md`, ghi vào `docs/TU_QUYET.md`.
5. **Dự phòng** (chỉ khi không push được): `python tools/ban_giao.py gui` → file zip trong `_gui/`.
6. Báo khách hàng 2 dòng: "Đã đẩy lên git: <mã commit ngắn>" (hoặc tên file zip), "Ở máy / tài khoản kia gõ: Nhận bàn giao tiến độ".
