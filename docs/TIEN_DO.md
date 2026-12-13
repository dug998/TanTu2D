# TIẾN ĐỘ – Tán Tu

## 1. Thời điểm và phiên bản
- Cập nhật lúc: 13/12/2026
- Bản tài liệu: v12.0 – 13/12/2026 19:00 (Q108)
- Quyết định mới nhất đã áp dụng: Q108
- Unity: 6000.3.21f1 · .NET SDK 8.0.428 ở `D:\dotnet8` (ổ C đầy) · MySQL 8.4.9 bản nén ở `D:\mysql8` · Python 3.12.10 + pymysql

## 2. Mốc
- Mốc hiện tại: M0 gần xong – server + bot đạt; client Unity chạy trong Editor: đăng nhập, tạo nhân vật, thấy 2 bot đi lại, tự nối lại khi server khởi động lại

## 3. Đã xong
- Nhận tài liệu v12, kiểm dữ liệu đạt (xem `docs/NHAT_KY.md`).
- T0: `docs/PHAN_TICH_HIEN_TRANG.md` (10 mục, phân loại nguồn, danh sách dùng lại), `docs/BANG_DOI_TEN.md`. Dự án cũ: `D:\GameGiaitri\nso_clone` (chỉ đọc).

## 4. Bước tiếp theo
1. Thử 2 client Unity thật trên 1 máy (Editor + bản build Windows) bằng phím, quay 10–20 giây → đánh dấu M0 xong (tt-xong-viec, CAM_GIAC_LOP1).
3. Sau đó A0 (ghép xương) song song M1.

## 5. Việc dở dang
- M0: chưa thử 2 client Unity cùng lúc (mới có Editor + bot) và chưa đi bằng phím thật (điều khiển qua MCP).

## 6. Lỗi đang biết
- Script Python cần `PYTHONUTF8=1` trên Windows.
- Ổ C: đầy (0 MB). Mọi thứ cài trên D:. Biến người dùng: `DOTNET_ROOT=D:\dotnet8`, `NUGET_PACKAGES=D:\nuget\packages`; PATH người dùng có `D:\dotnet8` nhưng `C:\Program Files\dotnet` (bản 5.0) đứng trước → gọi thẳng `D:\dotnet8\dotnet.exe`.

## 7. Kết quả test
- validate_data: 0 lỗi · kiem_cheo_auto 50/50 · parity 15/15 · khoa_style 10/10
- Server: unit test 29/29 (`dotnet test server/TanTu.Server.sln`) · bot `--kiem-loi` 34/34 · 2 bot thấy nhau đi lại, vị trí lưu DB

## 8. Cách chạy
- MySQL (không tự chạy khi khởi động máy): `D:\mysql8\bin\mysqld.exe --defaults-file=D:\mysql8\my.ini --console`. Mật khẩu root ở `server/appsettings.Local.json` (không lên git).
- Server: `server\chay_server.cmd` (tự bật MySQL). Bot thử: `server\chay_bot.cmd`. Tài khoản GM: tên `gm` (danh sách ở `appsettings.json`).
- Nạp lại DB: chạy `docs/gdd/sql/schema.sql` → `python tools/load_sql.py --password <...>` → `docs/gdd/sql/player_schema.sql` → `server/sql/*.sql`.
