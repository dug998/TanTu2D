# TIẾN ĐỘ – Tán Tu

## 1. Thời điểm và phiên bản
- Cập nhật lúc: 13/12/2026
- Bản tài liệu: v12.0 – 13/12/2026 19:00 (Q108)
- Quyết định mới nhất đã áp dụng: Q108
- Unity: 6000.3.21f1 · .NET SDK 8.0.428 ở `D:\dotnet8` (ổ C đầy) · MySQL 8.4.9 bản nén ở `D:\mysql8` · Python 3.12.10 + pymysql

## 2. Mốc
- Mốc hiện tại: **A0 đang làm** (M0 xong 13/12/2026). Song song M1.

## 3. Đã xong
- Nhận tài liệu v12, kiểm dữ liệu đạt (xem `docs/NHAT_KY.md`).
- M0 Nền móng online: server .NET 8 + MySQL, giao thức TCP, đăng nhập/tạo nhân vật (lưu DB), GM, log, RNG seed, tự nối lại. Chấp nhận: 2 client Windows trên 1 máy đăng nhập, tạo nhân vật, thấy nhau đi lại ở Vương Gia Thôn (người dùng thử bằng phím thật 13/12).
- T0: `docs/PHAN_TICH_HIEN_TRANG.md` (10 mục, phân loại nguồn, danh sách dùng lại), `docs/BANG_DOI_TEN.md`. Dự án cũ: `D:\GameGiaitri\nso_clone` (chỉ đọc).

## 4. Bước tiếp theo
1. A0 (đang làm, hợp đồng kỹ thuật `docs/A0_KY_THUAT.md`). Đã xong: runtime `Assets/_MainProject/Scripts/Client/Rig/` (biên dịch 0 lỗi), `Resources/Rig/anim_nv.json` (8 clip), 7 khuôn (`python tools/khuon/ve_khuon.py` → `ref/khuon/`, `tools/khuon_*.json`, `Resources/Rig/BoPhan/XAM_*.png`), `tools/cat_bo_phan.py` (test `python tools/test_cat_bo_phan.py` 5/5). Còn lại, theo thứ tự:
   a. Pixel Perfect Camera (URP) cho camera WorldView: ref 1280×720, PPU 64, Upscale RT.
   b. Gắn `CharacterRig` + `RigAnimator` vào `EntityAvatar` thay khối màu: idle/run theo vận tốc, quay mặt bằng scale.x.
   c. Nút "Xem ghép xương" trong DevLoginGui gọi `RigShowcase.Create(...)`; Play Mode xem 3 nhân vật xám chạy + chém, hiệu ứng +8 đúng tay. Pixel trôi rõ → phương án dự phòng §7, ghi TU_QUYET.
   d. Báo khách: gửi `docs/gdd/gemini/lop1/1_nhan_vat/lan_01.md` cho Gemini, kèm `ref/khuon/khuon_nv_bo_phan.png` + `docs/gdd/mau_chuan/phong_cach_kim.png`.
   e. Chạy server + 2 client, chụp ảnh, tt-xong-viec.
2. Soát tài liệu: Gemini đang viết `docs/SOAT_TAI_LIEU.md` (chỉ đọc GDD). Xong → kiểm vài mục, mục "chặn" thì tự quyết ghi TU_QUYET.
3. M1 song song.

## 5. Việc dở dang
- Không có. (Tạm ở M0, thay ở mốc sau: màn đăng nhập IMGUI → M5; nhân vật khối màu → A0; chưa va chạm map → M4.)
- M0 không có clip quay: người dùng tự thử 2 client và xác nhận; checklist CAM_GIAC_LOP1 chỉ có mục từ M1 trở đi.

## 6. Lỗi đang biết
- Script Python cần `PYTHONUTF8=1` trên Windows.
- Ổ C: đầy (0 MB). Mọi thứ cài trên D:. Biến người dùng: `DOTNET_ROOT=D:\dotnet8`, `NUGET_PACKAGES=D:\nuget\packages`; PATH người dùng có `D:\dotnet8` nhưng `C:\Program Files\dotnet` (bản 5.0) đứng trước → gọi thẳng `D:\dotnet8\dotnet.exe`.

## 7. Kết quả test
- validate_data: 0 lỗi · kiem_cheo_auto 50/50 · parity 15/15 · khoa_style 10/10
- Server: unit test 29/29 (`dotnet test server/TanTu.Server.sln`) · bot `--kiem-loi` 34/34 · 2 bot thấy nhau đi lại, vị trí lưu DB

## 8. Cách chạy
- MySQL (không tự chạy khi khởi động máy): `D:\mysql8\bin\mysqld.exe --defaults-file=D:\mysql8\my.ini --console`. Mật khẩu root ở `server/appsettings.Local.json` (không lên git).
- Server: `server\chay_server.cmd` (tự bật MySQL). Bot thử: `server\chay_bot.cmd`. Tài khoản GM: tên `gm` (danh sách ở `appsettings.json`).
- 2 client Windows: build Windows 64-bit ra `D:\_build\TanTu_win\` (ngoài repo, không commit), rồi chạy `server\chay_2_client.cmd` (2 cửa sổ 1280×720, xếp chồng nhau — kéo tách ra). Build 13/12: 0 lỗi, 99 MB.
- Nạp lại DB: chạy `docs/gdd/sql/schema.sql` → `python tools/load_sql.py --password <...>` → `docs/gdd/sql/player_schema.sql` → `server/sql/*.sql`.
