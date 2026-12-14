# TIẾN ĐỘ – Tán Tu

> Người nhận: đọc file này sau `CLAUDE.md`. Làm tiếp đúng mục 4, không hỏi khách hàng.

## 1. Thời điểm và phiên bản
- Cập nhật 15/12/2026 sau khi thử hai client Windows.
- Bàn giao lúc 14/12/2026 23:26 (UTC+7)
- Bản tài liệu đang dùng: v12.0 – 13/12/2026 19:00 (Q108)
- Quyết định mới nhất đã áp dụng: Q108 (+ tự quyết trong `docs/TU_QUYET.md`)
- Unity 6000.3.21f1 · .NET SDK 8.0.428 ở `D:\dotnet8` · MySQL 8.4.9 bản nén ở `D:\mysql8` · Python 3.12.10 + pymysql

## 2. Mốc
- M0, A0 xong. M1–M3 đã thử hai client, có clip D4, D2, D7. Còn kiểm tra đủ A6 và A7 trước khi chốt toàn bộ checklist. M4 đã có bố cục 12 map, chưa tích hợp vào thế giới.
- Tiêu chí M1 (`NHIEM_VU_LOP1.md`): A1–A5, A8, A9 đã có trong game; D4 (độ kiếp Trúc Cơ) đã qua 6 đợt trên Windows, có clip.
- Checklist `CAM_GIAC_LOP1.md` đã qua khi thử Play Mode (13/12):
  - A1: vung tay trễ 0,2 ms.
  - A2–A5: khựng hình, giật lùi + chớp trắng, số bay, rung màn.
  - A8: di chuyển mượt từ M0.
  - A9: âm tạm.
  - Đã thử hai client Windows ngày 14/12. Chưa thử năm người cùng map trong phiên này.

## 3. Đã xong từ lần bàn giao trước
- M1d–e tu vi, phá chướng, Thiên Kiếp. M2 chọn phái và chiêu. M3 túi, trang bị, cường hóa, rơi đồ và cửa hàng. Chi tiết ở CHANGELOG và ảnh trong docs/video/.
- M4-G1 có MapLayout.Parse, ToCollisionGrid, 12 tệp Resources/Maps và bộ sinh tools/v12/gen_map_bo_cuc.py. Test bắt buộc đọc đủ 12 map. Chưa chấm hình M1–M9.
- ItemData nạp thêm 25 nguyên liệu từ material. LootFlow cộng CUR_LT_KHOA trực tiếp, CUR_LN_KHOA chỉ ghi log. Đã nhặt MAT_001 bằng client và kiểm tra tên Cỏ Thỏ Tai, giá bán 2 LT.
- Cấu hình giao Gemini tại tools/gemini/giao_viec.sh và LUAT.md. Đã kết nối agy, chế độ plan để soát test. Cấu hình MySQL riêng ở server/appsettings.Local.json, không commit.

- Bốn clip 1280×720, 15 fps, không tiếng tại docs/video/20261214_*.mp4. D4, D2, D7 và góc nhìn An. Bản thử riêng dùng hai tài khoản trên DB tạm, điều khiển qua GameSession và NetClient.

## 4. Bước tiếp theo (cụ thể tới file / hàm)
1. M4-G2 theo tools/de_bai/m4_g2_server_the_gioi.md. Tạo Shared/Map/MoveCollision.cs, nối MapLayout.ToCollisionGrid vào server/Game.Server/World/MapInstance.cs (Tick, Teleport), kiểm tra LootFlow.PickDropPosition. G3–G5 đã có đề ở tools/de_bai/.
2. Khi kiểm lại trải nghiệm, so sánh hình 6 chiêu mỗi phái (A6) và quay đồ phẩm cao rơi có cột sáng (A7). Phiên này đã thử chiêu mẫu Kiếm Tông và đồ thường rơi.

### Cách thử lại M1–M3
0. Máy chính có bản trước khi sửa UI và tên nguyên liệu. Chạy server\chay_server.cmd rồi server\chay_2_client.cmd D:\_build\TanTu_BanGiao_142323\TanTu.exe trên máy chính. Máy mới build Windows trước. Bản mặc định TanTu_win mới tới M2. M3 cần cấp đan bằng lệnh /give <tên> PIL_PHACHUONG_1 1 và /give <tên> PIL_TRUCCO 1 trước khi thử tương ứng.
1. ~~M1d~~ xong 14/12 (CHANGELOG). Thử: tài khoản `gm`, `/setlevel <tên> 0`, `/tuvi <tên> 30000` → nút "Phá bình cảnh" ở khung tu vi góc trên trái.
2. ~~M1e~~ xong 14/12 (CHANGELOG). Thử: `gm`, `/tp MAP_001 20 15` (độ kiếp chỉ ở thôn / thành / tông môn), `/setlevel <tên> 9`, `/tuvi <tên> 27000`, `/hoi <tên>` → nút "Độ Thiên Kiếp" dưới khung tu vi. Cân bằng lệch mục tiêu, xem TU_QUYET "đo cân bằng".
3. ~~M2~~ xong phần code 14/12 (CHANGELOG). Thử: `gm`, `/phai <tên> NONE`, `/tp MAP_002 24 18` → nút "Bàn tuyển đệ tử" góc phải trên → chọn phái; `/tp MAP_101 14 8`, phím 1–4 tung chiêu; `/mp <tên>` hồi linh lực.
4. Đã thử hai client trên MAP_101, nhận CAST_START, BUFF_UPDATE, DAMAGE và DEATH. Đã ẩn ô GM lúc độ kiếp và nới khung chiêu mẫu.
   - VFX chiêu đang nhỏ và mảnh (hạt vuông dựng bằng code); làm đậm khi có ảnh `VFX_HAT_*` từ Gemini.
4b. ~~M3~~ xong phần code 14/12 (CHANGELOG). Thử: `gm`, `/give <tên> EQ_T1_PHAM3_VK 1`, `/give <tên> STN_CH_01 4` (đá cấp 1–5: STN_CH_01..05), `/lt <tên> 200000`; phím B mở túi, bấm món để mặc; cường hóa ở Âu Lão `/tp MAP_002 9.5 11.5`; cửa hàng Chưởng quỹ Hồ `/tp MAP_002 9.5 17.5`; rơi đồ `/tp MAP_101 14 8`, đánh quái, phím F nhặt. Gửi lệnh GM cách nhau ≥0,5 giây (chặn "Thao tác quá nhanh"). `/tp` nhận tọa độ thế giới (y = cao map − y_csv − 0,5).
   - Đã thử 2 client cùng lúc: đồ rơi người khác thấy, khóa chủ 15 giây; vũ khí +8 phát sáng nhìn từ client kia; thông báo Hoàn Mỹ hiện ở client kia. Clip D7.
5. Ảnh bộ áo (không chặn): khách hàng gửi `docs/gdd/gemini/lop1/1_nhan_vat/lan_01.md` cho Gemini, đính kèm `ref/khuon/khuon_nv_bo_phan.png` và `docs/gdd/mau_chuan/phong_cach_kim.png`. Ảnh về thì chạy "Cập nhật asset", rồi `python tools/cat_bo_phan.py <ảnh> --khuon tools/khuon_nv.json`.

## 5. Việc dở dang
- Đã hoàn thành lượt kiểm tra hai client. M4-G2–G5 chưa làm.
- Phần làm tạm, sẽ thay ở mốc sau:
  - Màn đăng nhập, nút hồi sinh, ô GM đang là IMGUI; thay ở M5.
  - Quái đang mượn rig người tô nâu đỏ; đổi khi có khuôn và tờ bộ phận quái.
  - Âm thanh đang sinh bằng code; thay ở M5.
  - Quái đi thẳng, chưa tìm đường A*; làm ở M4.
  - Túi đồ, cửa hàng, cường hóa là IMGUI tạm; thay ở M5. Đồ rơi, cột sáng, vũ khí phát sáng dùng ảnh tạm.
  - Vị trí đồ rơi chỉ kẹp trong biên map, chưa tránh ô Solid (M4). Mọi quái là hạng thường (tinh anh / thủ lĩnh ở M4).
  - Chưa có cổng nối các map (M4), nên thử M1 phải dùng `/tp`.

## 6. Lỗi đang biết
- Script Python cần `PYTHONUTF8=1` trên Windows.
- Ổ C gần đầy. Mọi thứ cài trên D:, nên gọi thẳng `D:\dotnet8\dotnet.exe`. `dotnet` có cảnh báo NU1900 (không đủ chỗ ghi cache NuGet ở C:), không ảnh hưởng build.
- Unity Game view nhỏ hiện cảnh báo đỏ của Pixel Perfect Camera về độ phân giải. Đây là chuyện riêng của Editor; bản build 1280×720 không bị.
- Chưa thử bằng mắt cảnh mình bị quái đánh chết rồi bấm hồi sinh trong game, vì quái cấp 0 chỉ gây 1 máu mỗi đòn. Phía server đã có test.

## 7. Kết quả test lúc bàn giao
- Unit test server: **203/203** (`D:\dotnet8\dotnet.exe test server/Game.Tests`).
- Build server 0 lỗi, 0 cảnh báo. Unity Windows 64-bit build thử thành công từ bản sao dự án. Cân bằng map đạt, sinh 12/12 qua K1–K8.
- Khôi phục thử DB riêng thành công, 172 bảng, 9 tài khoản, 11 nhân vật, 25 dòng player_item. Bản xuất hiện có 0 dòng player_skill, chọn lại phái để thử M2.
- Unity phiên trước: biên dịch 0 lỗi. Play Mode với server và MySQL thật: 48 quái ở `MAP_101`, đánh trúng, quái chết rồi hồi sinh, quái đánh trả, console 0 lỗi. M1e: độ kiếp Trúc Cơ 6 đợt chạy hết, cả thất bại lẫn thành công. M2: chọn phái ở Hằng Nhạc Trấn, tung chiêu Kiếm Tông trúng quái, DB lưu phái + chiêu. M3: cường hóa +0→+8 (có lần trượt, tích lũy +2%), vũ khí phát sáng, rơi linh thạch + đồ, cửa hàng mua / bán, băng Thế giới, túi đồ lưu DB qua đăng xuất.
- `validate_data`: 0 lỗi, 19 cảnh báo. GDD không đổi, chép thêm material.csv sang Resources/Data.

## 8. Cách chạy
1. MySQL: `D:\mysql8\bin\mysqld.exe --defaults-file=D:\mysql8\my.ini --console`. Mật khẩu root ở `server/appsettings.Local.json` (không lên git).
   - Chỉ với DB mới, nạp theo thứ tự: `docs/gdd/sql/schema.sql`, rồi `python tools/load_sql.py --password <...>`, rồi `docs/gdd/sql/player_schema.sql`, rồi `server/sql/*.sql` theo số thứ tự (01, 02, 03, 04), rồi `sql/dump_nguoi_choi.sql` (dữ liệu người chơi test).
2. Server: `server\chay_server.cmd` (tự bật MySQL nếu chưa chạy).
3. Client:
   - Unity: Play, đăng nhập. Thử M1: tài khoản `gm`, ô "Lệnh GM" góc dưới trái gõ `/tp MAP_101 14 8`, đánh bằng J hoặc Space.
   - 2 client: build Windows ra `D:\_build\TanTu_win\` rồi chạy `server\chay_2_client.cmd`.
4. Tài khoản test (máy tự tạo tài khoản khi đăng nhập lần đầu). `sql/dump_nguoi_choi.sql` không mang mã băm mật khẩu thật: nạp dump xong thì mọi tài khoản trong đó có mật khẩu `kiem123`.
   - GM: `gm` / `kiem123`, nhân vật QuảnTrò.
   - Bot: `bot1`, `bot2` (`server\chay_bot.cmd`).
