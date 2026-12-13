---
name: tt-phat-hanh-thu
description: Đóng gói bản build gửi người thử (APK Android + server LAN) và checklist trước khi gửi. Dùng ở M7 lớp 1 và mỗi bản test sau.
---
# Bản build thử

1. Tăng số phiên bản ở `Game.Shared/PhienBan.cs` và `server_config.json` → `server.phien_ban`. Khi bản mới bắt buộc cập nhật, nâng `server.phien_ban_toi_thieu`: client thấp hơn nhận mã lỗi `PHIEN_BAN_CU` (`error_code.csv`).
2. `tt-kiem-du-lieu` sạch; toàn bộ test qua.
3. Build APK (IL2CPP, ARM64), tên `TanTu_<phiên bản>.apk`; build server `dotnet publish -c Release`.
4. Hướng dẫn chạy server LAN 5 dòng `docs/HUONG_DAN_SERVER.md` (cài MySQL, chạy schema, load, chạy server, IP).
5. Kiểm trên 1 điện thoại thật: đăng nhập, tạo nhân vật, đánh quái 1 phút, mở túi, thoát vào lại.
6. Ghi `docs/CHANGELOG.md` mục phiên bản, liệt kê việc mới bằng lời người chơi (không mã).
7. Báo khách hàng 2 dòng: tên file + 1 câu cách cài.
