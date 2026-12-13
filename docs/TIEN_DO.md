# TIẾN ĐỘ – Tán Tu

## 1. Thời điểm và phiên bản
- Cập nhật lúc: 13/12/2026
- Bản tài liệu: v12.0 – 13/12/2026 19:00 (Q108)
- Quyết định mới nhất đã áp dụng: Q108
- Unity: 6000.3.21f1 · .NET SDK 8.0.428 ở `D:\dotnet8` (ổ C đầy) · MySQL 8.4.9 bản nén ở `D:\mysql8` · Python 3.12.10 + pymysql

## 2. Mốc
- Mốc hiện tại: **M1 đang làm** (M1a–c xong 13/12/2026; kế: M1d cấp + tu vi). A0 XONG. Ảnh bộ áo thật từ Gemini thay người xám khi về (không chặn M1).

## 3. Đã xong
- Nhận tài liệu v12, kiểm dữ liệu đạt (xem `docs/NHAT_KY.md`).
- M0 Nền móng online: server .NET 8 + MySQL, giao thức TCP, đăng nhập/tạo nhân vật (lưu DB), GM, log, RNG seed, tự nối lại. Chấp nhận: 2 client Windows trên 1 máy đăng nhập, tạo nhân vật, thấy nhau đi lại ở Vương Gia Thôn (người dùng thử bằng phím thật 13/12).
- A0 ghép xương: người dùng thử 2 client Windows 13/12, chạy ổn. bộ xương 21 xương + 7 ổ, 8 hoạt ảnh, 7 khuôn, công cụ cắt, nhân vật trong thế giới là người ghép xương xám, Pixel Perfect Camera, nút "Xem ghép xương (A0)" ở màn đăng nhập. Ảnh: `docs/video/20261213_A0_*.png`.
- T0: `docs/PHAN_TICH_HIEN_TRANG.md` (10 mục, phân loại nguồn, danh sách dùng lại), `docs/BANG_DOI_TEN.md`. Dự án cũ: `D:\GameGiaitri\nso_clone` (chỉ đọc).

## 4. Bước tiếp theo
1. M1 – chiến đấu + cảnh giới (`NHIEM_VU_LOP1.md` dòng M1; GDD 01, 02, 20, 33, 47; nghiệm thu CAM_GIAC A1–A5, A8, A9, D4). Chia bước:
   - M1a công thức `Shared/Combat/` + 41 test – XONG (Gemini, Claude soát; PvP hồi ×0,5 hút ×0,6).
   - M1b server – XONG: gói ATTACK/DAMAGE/DEATH/REVIVE; quái theo `spawn.csv` + AI `ai_profile.csv` (đứng/tuần/đuổi/đánh/quay về/chết 2 s/hồi sinh), đánh thường 0,8 s tầm 1,5/5 ô, chết mất 1% tu vi, về điểm hồi sinh 50% HP, hồi máu 5 giây (2% / 0,5% trong chiến đấu). 10 test `MobCombatTests`. Chưa: A* + dàn quanh mục tiêu (M4), lưu HP DB (M3), MP.
   - M1c client – XONG (Gemini, Claude soát + thử Play Mode): phím J/Space, vung tay 0,2 ms, khựng hình, giật lùi + chớp trắng (`Resources/Shaders/SpriteFlash`), số bay, rung màn (tắt được), âm tạm, chết/hồi sinh. Ảnh `docs/video/20261213_M1_danh_quai.png`. Thử: đăng nhập `gm`, ô "Lệnh GM" góc dưới trái gõ `/tp MAP_101 14 8` (map có quái).
   - M1d cấp 1–10, tu vi từ quái, phá bình cảnh (file 02).
   - M1e Thiên Kiếp 6 đợt + thẻ (`thien_kiep*.csv`), D4 độ kiếp Trúc Cơ quay clip.
2. Ảnh bộ áo (không chặn): báo khách gửi `docs/gdd/gemini/lop1/1_nhan_vat/lan_01.md` cho Gemini, kèm `ref/khuon/khuon_nv_bo_phan.png` + `docs/gdd/mau_chuan/phong_cach_kim.png`; ảnh về qua "Cập nhật asset" → `python tools/cat_bo_phan.py <ảnh> --khuon tools/khuon_nv.json` → đặt vào `Resources/Rig/BoPhan/`.
3. Soát tài liệu: Gemini đang viết `docs/SOAT_TAI_LIEU.md` (chỉ đọc GDD). Xong → kiểm vài mục, mục "chặn" thì tự quyết ghi TU_QUYET.

## 5. Việc dở dang
- Không có. (Tạm ở M0, thay ở mốc sau: màn đăng nhập IMGUI → M5; chưa va chạm map → M4.)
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
