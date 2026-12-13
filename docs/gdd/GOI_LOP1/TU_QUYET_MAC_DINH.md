# Mặc định tự quyết – lớp 1 (Claude Code dùng thay cho việc hỏi)

| Gặp tình huống | Mặc định |
| --- | --- |
| Số liệu không có trong CSV | Thêm dòng / cột vào CSV với giá trị hợp lý nhỏ nhất chạy được, cột `_ghi_chu` = "TU_QUYET ngày…"; chạy validator |
| Thứ không có thẻ `ton_tai` (luật tồn tại) | Lớp 1 vẫn làm nếu nằm trong `chia_lop` lớp 1; tạo thẻ tối thiểu trạng thái `DU_TAM`, ghi `TU_QUYET.md` |
| Thiết kế và code cũ lệch | Theo GDD |
| Hai file GDD lệch nhau | File có quyết định mới hơn trong sổ thắng; không rõ thì file hệ thống (01–49) thắng file tổng hợp |
| Bố cục UI chưa có | Lấy khung `ui_lop1.md` §1 + bố cục gần nhất trong mockup; nút ≥ 96 px (1080p) |
| Map chưa có chi tiết | Theo `thiet_ke_map_lop1.md` + `map_brief.csv`; tự đặt trang trí theo luật M1–M9 |
| Ảnh chưa có | Ảnh tạm đúng kích thước, tên `asset_id`, màu theo phái / hệ |
| Âm thanh chưa có | Âm tạm miễn phí bản quyền (CC0) hoặc tạo bằng sfxr; tên đúng `SFX_*` |
| Chữ hiển thị chưa có | Text ID mới + câu tiếng Việt ngắn, ghi `data/text.csv` |
| Lỗi mạng, mất kết nối | Client tự nối lại 3 lần (1 s, 3 s, 5 s), giữ trạng thái server; quá thì về màn đăng nhập |
| Cân bằng (máu, sát thương) thấy sai | Không tự sửa số cân bằng (file 41, 42); ghi `TU_QUYET.md` mục "Cần Lead GD xem", làm tiếp với số hiện có |
| Thư viện bên ngoài | Chỉ dùng thư viện giấy phép MIT / Apache / BSD; ghi `docs/THU_VIEN.md` |
| Tên class, file, bảng | Theo mã ID (MAP_, MOB_, SKL_…) và tiếng Anh không dấu cho code; chữ hiển thị tiếng Việt |
| Không chắc một thao tác có phá dữ liệu người chơi | Viết migration có số phiên bản; không xóa dữ liệu cũ |
