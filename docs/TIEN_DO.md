# TIẾN ĐỘ – Tán Tu

> Người nhận: đọc file này sau `CLAUDE.md`. Làm tiếp đúng mục 4, không hỏi khách hàng.

## 1. Thời điểm và phiên bản
- Bàn giao lúc: 13/12/2026 ~23:10
- Bản tài liệu đang dùng: v12.0 – 13/12/2026 19:00 (Q108)
- Quyết định mới nhất đã áp dụng: Q108 (+ tự quyết trong `docs/TU_QUYET.md`)
- Unity 6000.3.21f1 · .NET SDK 8.0.428 ở `D:\dotnet8` · MySQL 8.4.9 bản nén ở `D:\mysql8` · Python 3.12.10 + pymysql

## 2. Mốc
- Mốc hiện tại: **M1 – chiến đấu + cảnh giới, đang làm**. M0 xong, A0 xong. Trong M1: M1a, M1b, M1c xong; còn M1d (cấp + tu vi + phá bình cảnh) và M1e (Thiên Kiếp).
- Tiêu chí M1 (`NHIEM_VU_LOP1.md`): A1–A5, A8, A9 đã có trong game; D4 (độ kiếp Trúc Cơ quay clip) chưa có, thuộc M1e.
- Checklist `CAM_GIAC_LOP1.md` đã qua khi thử Play Mode (13/12):
  - A1: vung tay trễ 0,2 ms.
  - A2–A5: khựng hình, giật lùi + chớp trắng, số bay, rung màn.
  - A8: di chuyển mượt từ M0.
  - A9: âm tạm.
  - Chưa thử bằng 2 client build Windows.

## 3. Đã xong từ lần bàn giao trước
- Gemini soát tài liệu GDD lớp 1–2: 65 mục, ghi ở `docs/SOAT_TAI_LIEU.md`. Các mục dính M1 đã tự quyết và ghi vào `docs/TU_QUYET.md`. Các mục khác xử lý khi làm tới mốc của chúng.
- M1a: công thức `Assets/_MainProject/Scripts/Shared/Combat/` gồm `DamageCalculator` (8 bước, DoT, hồi máu), `StatCalculator`, `PotentialRules`, `ElementRules`, `PvpCoef`. Có 41 test trong `server/Game.Tests/Combat/`.
- M1b server:
  - Gói tin `ATTACK`, `DAMAGE`, `DEATH`, `REVIVE`.
  - `StaticData` nạp thêm `mob`, `spawn`, `ai_profile`, `sect` (hệ, kiểu đánh, hệ số đánh thường) và điểm hồi sinh (NPC có chức năng `RESPAWN_POINT`).
  - `World/Combatant.cs` là lớp nền chung, `PlayerEntity` và `MobEntity` kế thừa.
  - `MobBrain`: AI theo file 20.
  - `MapInstance`: đánh, chết, hồi sinh, hồi máu mỗi 5 giây.
  - Test: `MobCombatTests`, 10 ca.
- M1c client:
  - Thư mục `Client/Combat/`: `AttackInput`, `CombatFeedback`, `FloatingNumber`, `ScreenShake`, `CombatSfx`.
  - `World/HealthBarView.cs`, shader `Resources/Shaders/SpriteFlash.shader`.
  - Ô lệnh GM tạm: `Ui/GmConsoleGui.cs`.
  - Ghi chú đầy đủ: `docs/M1C_CLIENT.md`.
- Sửa lỗi NullReference khi thoát game (`WorldView` và `GameSession` giữ tham chiếu singleton).
- Đề bài giao trợ lý AI lưu ở `tools/de_bai/` (m1a, m1b1, m1c, g6). Cài thêm Codex; khách hàng chưa đăng nhập.

## 4. Bước tiếp theo (cụ thể tới file / hàm)
1. **M1d – cấp, tu vi, phá bình cảnh** (GDD `02_canh_gioi.md` §1–2; dữ liệu `level_exp.csv` với các cột `tu_vi_can`, `tu_vi_tich_luy`; `realm.csv`):
   - `server/Game.Server/Net/SessionHandler.cs` (hàm tạo nhân vật, chỗ `const int startLevel = 1`): đổi thành cấp 0, `REALM_00` (TU_QUYET, soát #1). `StaticData` đã nạp được cấp 0 nhờ LEFT JOIN.
   - `World/MapInstance.Kill`: khi quái chết, cộng `mob.Def.TuVi` vào `PlayerEntity.Record.TuVi` của người giết. Phát gói tu vi hoặc cấp (tra file 27; thiếu gói thì tự quyết và ghi TU_QUYET).
   - Lên tầng khi `TuVi ≥ tu_vi_can`, rồi gọi `GameWorld.ApplyLevelStats` và lưu DB (`PlayerStore.SetLevelAsync`, thêm lưu `tu_vi`).
   - Tầng cuối mỗi đại cảnh giới phải phá bình cảnh theo §2.1 (tỉ lệ thất bại, `PIL_PHACHUONG_*`). Quay tỉ lệ bằng `RngService.Roll`.
   - Test mới: `server/Game.Tests/LevelUpTests.cs`.
   - Client: hiện cấp và tu vi trên HUD (`Ui/DevLoginGui.DrawHud`), hiệu ứng lên cấp.
   - Nên giao Gemini phần công thức thuần trong `Shared/` cùng test (mẫu đề ở `tools/de_bai/`). Claude làm phần server và kiểm.
2. **M1e – Thiên Kiếp 6 đợt + thẻ** (`02_canh_gioi.md` §3; `thien_kiep.csv`, `thien_kiep_the.csv`; TU_QUYET soát #9–#11): server chạy từng đợt sét, chọn thẻ 15 giây, kết quả. Client làm `UI_DOKIEP` tạm bằng IMGUI. Xong thì quay clip D4.
3. Build Windows mới (`D:\_build\TanTu_win`) rồi thử 2 client đánh quái trên `MAP_101`. Xong thì đánh dấu M1 trong CHANGELOG và mục này.
4. Ảnh bộ áo (không chặn): khách hàng gửi `docs/gdd/gemini/lop1/1_nhan_vat/lan_01.md` cho Gemini, đính kèm `ref/khuon/khuon_nv_bo_phan.png` và `docs/gdd/mau_chuan/phong_cach_kim.png`. Ảnh về thì chạy "Cập nhật asset", rồi `python tools/cat_bo_phan.py <ảnh> --khuon tools/khuon_nv.json`.

## 5. Việc dở dang
- Không dở. M1d chưa bắt đầu.
- Phần làm tạm, sẽ thay ở mốc sau:
  - Màn đăng nhập, nút hồi sinh, ô GM đang là IMGUI; thay ở M5.
  - Quái đang mượn rig người tô nâu đỏ; đổi khi có khuôn và tờ bộ phận quái.
  - Âm thanh đang sinh bằng code; thay ở M5.
  - Quái đi thẳng, chưa tìm đường A*; làm ở M4.
  - HP chưa lưu DB; làm ở M3.
  - Hồi sinh tại chỗ chưa dùng được (cần túi đồ, M3).
  - Chưa có cổng nối các map (M4), nên thử M1 phải dùng `/tp`.

## 6. Lỗi đang biết
- Script Python cần `PYTHONUTF8=1` trên Windows.
- Ổ C gần đầy. Mọi thứ cài trên D:, nên gọi thẳng `D:\dotnet8\dotnet.exe`. `dotnet` có cảnh báo NU1900 (không đủ chỗ ghi cache NuGet ở C:), không ảnh hưởng build.
- Unity Game view nhỏ hiện cảnh báo đỏ của Pixel Perfect Camera về độ phân giải. Đây là chuyện riêng của Editor; bản build 1280×720 không bị.
- Chưa thử bằng mắt cảnh mình bị quái đánh chết rồi bấm hồi sinh trong game, vì quái cấp 0 chỉ gây 1 máu mỗi đòn. Phía server đã có test.

## 7. Kết quả test lúc bàn giao
- Unit test server: **100/100** (`D:\dotnet8\dotnet.exe test server/Game.Tests`).
- Unity: biên dịch 0 lỗi. Play Mode với server và MySQL thật: 48 quái ở `MAP_101`, đánh trúng, quái chết rồi hồi sinh, quái đánh trả, console 0 lỗi.
- `validate_data`: không đổi CSV trong phiên này (lần chạy gần nhất 0 lỗi, xem `docs/NHAT_KY.md`).

## 8. Cách chạy
1. MySQL: `D:\mysql8\bin\mysqld.exe --defaults-file=D:\mysql8\my.ini --console`. Mật khẩu root ở `server/appsettings.Local.json` (không lên git).
   - Nạp lại DB theo thứ tự: `docs/gdd/sql/schema.sql`, rồi `python tools/load_sql.py --password <...>`, rồi `docs/gdd/sql/player_schema.sql`, rồi `server/sql/*.sql`, rồi `sql/dump_nguoi_choi.sql` (dữ liệu người chơi test).
2. Server: `server\chay_server.cmd` (tự bật MySQL nếu chưa chạy).
3. Client:
   - Unity: Play, đăng nhập. Thử M1: tài khoản `gm`, ô "Lệnh GM" góc dưới trái gõ `/tp MAP_101 14 8`, đánh bằng J hoặc Space.
   - 2 client: build Windows ra `D:\_build\TanTu_win\` rồi chạy `server\chay_2_client.cmd`.
4. Tài khoản test (máy tự tạo tài khoản khi đăng nhập lần đầu). `sql/dump_nguoi_choi.sql` không mang mã băm mật khẩu thật: nạp dump xong thì mọi tài khoản trong đó có mật khẩu `kiem123`.
   - GM: `gm` / `kiem123`, nhân vật QuảnTrò.
   - Bot: `bot1`, `bot2` (`server\chay_bot.cmd`).
