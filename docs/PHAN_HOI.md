# PHẢN HỒI NGƯỜI CHƠI

| Ngày | Phản hồi | Phân tích | Xử lý |
| --- | --- | --- | --- |
| 13/12/2026 | (Kỹ thuật, gửi studio) `tools/gen_sql.py` v12 sinh `schema.sql` không nạp được vào MySQL 8 thật | 3 lỗi: kiểu cột khóa ngoại lệch cột đích (`chieu_van_pvp_test.level`), chuỗi >64 ký tự trong cột khai báo (`tham_so`), TEXT làm khóa chính (`canh_gioi`) | Đã sửa công cụ trong dự án (TU_QUYET 13/12). **Lệnh "Cập nhật tài liệu" sau nếu ghi đè `tools/` thì phải sửa lại** – studio nên đưa bản sửa vào bộ tài liệu |
