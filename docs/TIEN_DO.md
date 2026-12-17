# TIẾN ĐỘ – Tán Tu

> Nhánh `task/prd-00b-baseline-hygiene` · [Nhận trên máy mới](../README.md) · [Chơi và chỉnh sửa Gió núi](../ArtLab/README.md)

## 1. Thời điểm và phiên bản
- Bàn giao 17/12/2026 lúc 08:35 UTC+7. Nhánh này chứa 00B-1 `e0e37e4`, 00B-2 `cc4bddb` và bản bàn giao Art Lab. Mốc chung `ba15338`. Không merge main.
- Bản tài liệu đang dùng: v12.0 – 13/12/2026 19:00 (Q108)
- Quyết định mới nhất đã áp dụng: Q108 (+ tự quyết trong `docs/TU_QUYET.md`)
- Unity 6000.3.21f1 · .NET SDK 8.0.428 ở `D:\dotnet8` · MySQL 8.4.9 bản nén ở `D:\mysql8` · Python 3.12.10 + pymysql

## 2. Mốc
- **Đang bàn giao** · Demo làng tân thủ Gió núi chạy ngoại tuyến trên Windows. Nguồn ở `ArtLab/BreezeLab`, tách khỏi Unity ở gốc. Bản sao sạch đã build và chạy QA với 14/14 chặng và 10.000 đích mô phỏng. Chưa tích hợp game online hay nghiệm thu mỹ thuật.
- **PRD-00B** · REV02B-N01 đã xác minh. Suite A đạt 251/251 unit, 45 kiểm tra offline và 2/2 integration gồm guard cùng hai chu kỳ MySQL. Giữ ngoại lệ 1681 và hai ca mô phỏng. Suite B chưa chạy. Chờ Founder nghiệm thu G3 giới hạn cho e0e37e4 và cc4bddb, bảo lưu bốn phát hiện REV-04. Quyền push nhánh để đổi máy chưa bao gồm tích hợp hoặc thay đổi Quality Gate.
- **Studio Runner** · [PR #6](https://github.com/dug998/TanTu2D/pull/6) thuộc nhánh `codex/studio-bridge-02`. Xem trạng thái mới của [Issue #5](https://github.com/dug998/TanTu2D/issues/5). Tại lúc bàn giao, lịch Runner đã gỡ, REBOOT_PENDING và DIRECTOR_WAKE_BLOCKED. Không đăng ký lịch hoặc phục hồi checkpoint trên máy mới.

### Lịch sử M1–M4 của dự án chính
- M0, A0 xong. M1–M3 đã thử hai client, có clip D4, D2, D7. Còn kiểm tra đủ A6 và A7 trước khi chốt toàn bộ checklist. M4-G1 đến G4 xong phía server. Server đã nạp 12 bố cục. G5 đã có mã và ảnh xem trước. G6 đã có giao diện thử. Đã build Windows gồm G5, G6 và làng mẫu, chờ kiểm trực tiếp sau đăng nhập.
- Tiêu chí M1 (`NHIEM_VU_LOP1.md`): A1–A5, A8, A9 đã có trong game; D4 (độ kiếp Trúc Cơ) đã qua 6 đợt trên Windows, có clip.
- Checklist `CAM_GIAC_LOP1.md` đã qua khi thử Play Mode (13/12):
  - A1: vung tay trễ 0,2 ms.
  - A2–A5: khựng hình, giật lùi + chớp trắng, số bay, rung màn.
  - A8: di chuyển mượt từ M0.
  - A9: âm tạm.
  - Đã thử hai client Windows ngày 14/12. Chưa thử năm người cùng map trong phiên này.

## 3. Đã xong từ lần bàn giao trước
- Ưu tiên mới từ khách hàng sau G6. Lấy Long Tinh làm tham khảo độ hoàn thiện. Làm Vương Gia Thôn trước khi nhân rộng. Không sao chép ảnh hoặc mã. MAP_001 ghép chi tiết 16×16 trên ô 64×64. Dựng mái ngói, cửa sổ, giếng, cây và bờ suối. Hình tạm bằng code theo khuôn A0 cho dân làng, nhân vật và thỏ. InvFull/InvDelta đổi áo, giày, đồ cầm tay của người chơi tại máy mình.

- Nhận 0bb0140, Git LFS fsck OK. DB chính gồm 173 bảng, 9 tài khoản, 11 nhân vật. Không nạp đè dump.
- M4-G6 nạp 26 nhiệm vụ theo lop_noi_dung.csv. WorldView nhận QuestList và QuestUpdate. QuestJournal cập nhật dấu NPC. QuestInteraction mở hội thoại bằng E trong 3 ô hoặc chạm NPC để đi tới. WASD và Esc hủy. QuestGui hiển thị tiến độ, bấm số thứ tự để đổi nhiệm vụ. Dùng đề nghị của server cho nút nhận/trả, mở shop, chọn phái và truyền tống theo chức năng NPC.

- Từ bản 964f5b6 (M4-G1), đã thử M1–M3 bằng hai client Windows, sửa HUD và hiển thị nguyên liệu, hoàn thành mã G2–G5. Các commit lần lượt là 42fddb7, b3fc1b6, 0f664b2, f34905f, 931b748.
- M4-G5 dùng Client/Map/MapView.cs để dựng Tilemap, cổng, sương và vật thể. Client/World/NpcView.cs hiển thị NPC. EntityAvatar.PredictLocal dùng MoveCollision.Slide. Đã chép thêm 10 CSV bằng tools/chep_du_lieu_client.py. Ảnh tại docs/map_anh là bản dựng ngoại tuyến.
- M4-G2 đã có va chạm, A*, cổng, NPC_TELEPORT, phó bản riêng, tinh anh và thủ lĩnh. ServerConfig.MapsDir để trống sẽ dò Assets/_MainProject/Resources/Maps từ thư mục chạy. Nếu thiếu bố cục thì chỉ kẹp biên.
- M4-G3 nạp 26 nhiệm vụ lớp 1, hội thoại NPC, kỳ ngộ ngọc bội và tọa kỵ. Nhân vật chưa có chuỗi nhận QST_TT_01. NPC_006 chỉ có khi làm TT_09. Cấu hình NewbieSpawnX/Y và NewbieMob* ở server/appsettings.json.
- M4-G4 thêm MOB_SKILL_WARN, MOB_SKILL_HIT, BOSS_WARN, BOSS_STATE. Có 3 boss, 6 pha, 3 bảng thưởng. Thử GM ở MAP_102 bằng /boss BOSS_B102 hoặc /mobskill MSK_LAOTOI cạnh quái. BossFirstSpawnSec trong server/appsettings.json mặc định 0 để dùng chu kỳ CSV. Vào MAP_910 qua NPC_PB_910 cần QST_L1_01 bước 2 hoặc đã trả và còn lượt ôn tập. QST_L1_02 bước 2 mở đấu riêng trong bán kính 3 ô quanh điểm CSV (44,10) ở MAP_104.
- ItemData nạp thêm 25 nguyên liệu từ material. LootFlow cộng CUR_LT_KHOA trực tiếp, CUR_LN_KHOA chỉ ghi log. Đã nhặt MAT_001 bằng client và kiểm tra tên Cỏ Thỏ Tai, giá bán 2 LT.
- Cấu hình giao Gemini tại tools/gemini/giao_viec.sh và LUAT.md. Đã kết nối agy, chế độ plan để soát test. Cấu hình MySQL riêng ở server/appsettings.Local.json, không commit.

- Bốn clip 1280×720, 15 fps, không tiếng tại docs/video/20261214_*.mp4. D4, D2, D7 và góc nhìn An. Bản thử riêng dùng hai tài khoản trên DB tạm, điều khiển qua GameSession và NetClient.

## 4. Bước tiếp theo (cụ thể tới file / hàm)

1. Kiểm tra nhánh, Git LFS và chạy `./ArtLab/Check-Breeze.ps1` ở gốc. Mở `ArtLab/LangGioNui.cmd` để thử hoặc mở `Assets/Village.unity` trong dự án `ArtLab/BreezeLab` để chỉnh sửa.
2. Khi tiếp tục mỹ thuật, đối chiếu chợ, cầu và cối nước trong [BreezeQA](../ArtLab/BreezeQA). Xem `ArtLab/Scripts/breeze_ground.py`, `Village.cs` và `VillageNature.cs` cho bố cục, màu cỏ, độ nổi nhân vật. Giữ chuyển động và camera của `VillageNav.cs`.
3. Chưa tái sử dụng fixture. Khi được giao bảo trì, kiểm tra `server/Game.IntegrationTests/fixture.py` về đường dẫn cố định và sổ chạy một lần, lọc định danh tại nguồn, dọn khi đổi DB rồi lỗi và cập nhật hồ sơ cũ. PRD-IP-A, PRD-DATA và AUDIT_10 vẫn mở.

**Từ đây là ghi chép cũ của dự án chính.** Lệnh dựng DB và các bước M4 bên dưới không thuộc việc nhận demo.

### Kế hoạch M4 đã ghi trước PRD-00B

1. Ưu tiên bản chơi Vương Gia Thôn. Đối chiếu docs/map_anh/Thon_*.png với khung hình chạy thật 1280×720. Kiểm tra NPC_004, giếng NPC_005, đi qua cầu tới suối, đánh MOB_001, mặc và tháo áo/giày TT_02 trong khi đi, thử đồ cầm tay TT_04. Tinh chỉnh VillagePixels.cs, VillageCostume.cs, EntityAvatar.Dress và các điểm nối. Chưa nhân rộng bộ nền sang map khác. Chưa có đồng bộ bộ đồ đầy đủ cho người nhìn từ xa, chưa có clip riêng của thỏ.
2. Sau bản mẫu – cảnh báo chiêu và boss phía client. Trong Assets/_MainProject/Scripts/Client/World/WorldView.cs, xử lý MobSkillWarn, MobSkillHit, BossWarn, BossState ở OnPacket theo Shared/Net/Messages. Vẽ vùng báo trước theo dữ liệu G4, xóa khi trúng hoặc ChangeMap, hiển thị pha boss. Đọc server/Game.Server/World/MobSkillFlow.cs và docs/gdd/GOI_LOP1/NHIEM_VU_LOP1.md trước.
   - Kiểm tay G6 ở 1280×720 khi chạy Unity. Từ thôn bấm Tự đi tới, nói với Tiểu Mao, trả TT_01, gặp Lão Lâm. Thử đi về trả TT_05, chọn phái ở NPC_006 khi TT_09, về tông qua NPC_020, chạm để hiện hết chữ và bấm Esc. Cần kiểm tra vị trí trỏ chuột ở các tỷ lệ màn hình, đi quanh vách và chuyển map. Chưa có ảnh UI G6.
   - Kiểm tay G5 khi chạy được Unity theo §10. Theo đề G5, Claude thực hiện lượt /tp qua 12 map. Kiểm che khuất, nhãn, va chạm, camera, sương, nước và Profiler khi đổi map. Xem docs/map_anh/README.md. M3 còn 6 map có ít hơn 3 LANDMARK cao ≥ 3 ô. Chưa xác nhận M5 và M9 trong game.
3. Khi kiểm lại trải nghiệm, so sánh hình 6 chiêu mỗi phái (A6) và quay đồ phẩm cao rơi có cột sáng (A7). Phiên này đã thử chiêu mẫu Kiếm Tông và đồ thường rơi.

### Cách thử lại M1–M3
0. Build lại client Windows từ mã hiện tại trước khi chạy hai client. Server M4-G4 dùng giao thức 0.3.0, bản 0.1.0 và 0.2.0 sẽ gặp PHIEN_BAN_CU. Xem mục 8.
1. ~~M1d~~ xong 14/12 (CHANGELOG). Thử: tài khoản `gm`, `/setlevel <tên> 0`, `/tuvi <tên> 30000` → nút "Phá bình cảnh" ở khung tu vi góc trên trái.
2. ~~M1e~~ xong 14/12 (CHANGELOG). Thử: `gm`, `/tp MAP_001 20 15` (độ kiếp chỉ ở thôn / thành / tông môn), `/setlevel <tên> 9`, `/tuvi <tên> 27000`, `/hoi <tên>` → nút "Độ Thiên Kiếp" dưới khung tu vi. Cân bằng lệch mục tiêu, xem TU_QUYET "đo cân bằng".
3. ~~M2~~ xong phần code 14/12 (CHANGELOG). Thử: `gm`, `/phai <tên> NONE`, `/tp MAP_002 24 18` → nút "Bàn tuyển đệ tử" góc phải trên → chọn phái; `/tp MAP_101 14 8`, phím 1–4 tung chiêu; `/mp <tên>` hồi linh lực.
4. Đã thử hai client trên MAP_101, nhận CAST_START, BUFF_UPDATE, DAMAGE và DEATH. Đã ẩn ô GM lúc độ kiếp và nới khung chiêu mẫu.
   - VFX chiêu đang nhỏ và mảnh (hạt vuông dựng bằng code); làm đậm khi có ảnh `VFX_HAT_*` từ Gemini.
4b. ~~M3~~ xong phần code 14/12 (CHANGELOG). Thử: `gm`, `/give <tên> EQ_T1_PHAM3_VK 1`, `/give <tên> STN_CH_01 4` (đá cấp 1–5: STN_CH_01..05), `/lt <tên> 200000`; phím B mở túi, bấm món để mặc; cường hóa ở Âu Lão `/tp MAP_002 9.5 11.5`; cửa hàng Chưởng quỹ Hồ `/tp MAP_002 9.5 17.5`; rơi đồ `/tp MAP_101 14 8`, đánh quái, phím F nhặt. Gửi lệnh GM cách nhau ≥0,5 giây (chặn "Thao tác quá nhanh"). `/tp` nhận tọa độ thế giới (y = cao map − y_csv − 0,5).
   - Đã thử 2 client cùng lúc: đồ rơi người khác thấy, khóa chủ 15 giây; vũ khí +8 phát sáng nhìn từ client kia; thông báo Hoàn Mỹ hiện ở client kia. Clip D7.
5. Ảnh bộ áo (không chặn): khách hàng gửi `docs/gdd/gemini/lop1/1_nhan_vat/lan_01.md` cho Gemini, đính kèm `ref/khuon/khuon_nv_bo_phan.png` và `docs/gdd/mau_chuan/phong_cach_kim.png`. Ảnh về thì chạy "Cập nhật asset", rồi `python tools/cat_bo_phan.py <ảnh> --khuon tools/khuon_nv.json`.

## 5. Việc dở dang
- Đã hoàn thành lượt kiểm tra hai client. Còn kiểm tay M4-G5/G6 và làm cảnh báo chiêu, hiển thị boss. Chức năng đi tới chỉ đi trong map hoặc tới cổng kề. Màn nhiệm vụ hiện là khung theo dõi xoay từng mục, chưa có màn đầy đủ M5. Chưa kiểm tra hình ảnh và nhịp né chiêu M4 bằng Unity.
- Phần làm tạm, sẽ thay ở mốc sau:
  - Màn đăng nhập, nút hồi sinh, ô GM đang là IMGUI; thay ở M5.
  - MOB_001 có ngoại hình thỏ tạm theo xương A0. Các quái khác đang mượn rig người tô nâu đỏ; đổi khi có khuôn và tờ bộ phận quái.
  - Âm thanh đang sinh bằng code; thay ở M5.
  - Túi đồ, cửa hàng, cường hóa là IMGUI tạm; thay ở M5. Đồ rơi, cột sáng, vũ khí phát sáng dùng ảnh tạm.

## 6. Lỗi đang biết
- Bàn giao giữ nguyên thay đổi sẵn có của Unity trong ProjectSettings/ProjectSettings.asset (preloadedAssets rỗng, trước đây có InputSystem_Actions) và 10 tệp .meta do Unity sinh. Kiểm tra KeyboardMoveInput.ReadDir, phím J và Space khi chạy lại. Chưa thử Unity sau thay đổi.
- Script Python cần `PYTHONUTF8=1` trên Windows.
- Ổ C gần đầy. Mọi thứ cài trên D:, nên gọi thẳng `D:\dotnet8\dotnet.exe`. `dotnet` có cảnh báo NU1900 (không đủ chỗ ghi cache NuGet ở C:), không ảnh hưởng build.
- Unity Game view nhỏ hiện cảnh báo đỏ của Pixel Perfect Camera về độ phân giải. Đây là chuyện riêng của Editor; bản build 1280×720 không bị.
- Chưa thử bằng mắt cảnh mình bị quái đánh chết rồi bấm hồi sinh trong game, vì quái cấp 0 chỉ gây 1 máu mỗi đòn. Phía server đã có test.

## 7. Kết quả test lúc bàn giao
- Bản làng mẫu. Roslyn đạt, server 251/251. Kiểm tĩnh 64 tổ hợp vai và đồ theo khớp gốc, 16 biến thể, các tile làng kín 64×64, kiểm 12 lưới. Hai bot TCP thử lại luồng tân thủ có hỗ trợ trên DB riêng, đọc lại 15 nhiệm vụ và MNT_001. Ảnh thử không phải ảnh chụp trong game.
- Nhận 0bb0140, M4-G6. Roslyn biên dịch client riêng với Game.Shared và DLL của bản Windows. 15/15 ca mô phỏng mã client qua, gồm các tình huống Gemini gợi ý. Chạy lại luồng G3 với hai client TCP có hỗ trợ thử và DB riêng tantu_g3_b3fc1b6. Đã đọc lại 15 nhiệm vụ trả và MNT_001. Xem docs/video/20261215_M4_G6_TCP.txt. Chưa chạy Play Mode hoặc build Unity M4.
- Unit test server: **251/251** (`D:\dotnet8\dotnet.exe test server/Game.Tests`).
- M4-G5 biên dịch Client + Shared bằng Roslyn với DLL Unity của bản Windows, không mở Unity. 12 map, 24.688 ô khớp trục va chạm, 1.844 vật thể, 67 NPC hiện sẵn và 21 đầu cổng. Xem 36 ảnh tĩnh trong docs/map_anh. M1–M2 có vách, bóng, lưới. M3 còn thiếu chiều cao ở một số map. M4 đủ 4 biến thể, chưa thử mờ. M5 cần duyệt đường. M6 đã đọc chủ đề, chưa thử hạt. M7 có BIMAT ở 5 map bãi. M8 có 0/17 tâm bãi trên đường chính, chưa đo quái di chuyển. M9 cần thử cuộn camera.
- M4-G4 thử 2 client TCP và MySQL riêng với cấp, vị trí, nhiệm vụ và sát thương dựng sẵn. Đã kiểm tra GM, cảnh báo trước 30 giây, chia thưởng, phó bản riêng, khiên pha 2, trở về sau 10 giây và đọc lại 2 nhiệm vụ XONG. Trích log docs/video/20261215_M4_G4_TCP.txt.
- M4-G3 dùng 2 client TCP với MySQL riêng. Lượt đầu giữ TT_05 ở mức 1/5. Lượt mở rộng dùng sự kiện thử, dịch chuyển, cấp nguyên liệu và cấp nhân vật, rút ngắn thiền. Đọc lại được 15 nhiệm vụ đã trả và MNT_001 đang cưỡi. Xem docs/video/20261215_M4_G3_TCP.txt. Chưa đo 3 phút đầu hoặc chơi hết 26 nhiệm vụ bằng Unity.
- Build server 0 lỗi, 0 cảnh báo. Hai client TCP và MySQL riêng qua cổng MAP_001 → MAP_101, NPC_010 → MAP_102, nhận 3 tinh anh và thông báo Hầu Vương Trúc Lâm, vào hai MAP_910 riêng rồi về MAP_002. Log ở docs/video/20261215_M4_G2_TCP.txt. Cân bằng map đạt, sinh 12/12 qua K1–K8.
- DB chính có 173 bảng sau SQL 05. Bản bàn giao có 15 bảng dữ liệu thử kể cả player_shop_limit và player_unlock. Đã nạp lại trong bảng tạm, đối chiếu đủ 47 dòng, gồm 9 tài khoản thử, 11 nhân vật, 25 dòng player_item và 2 dòng player_currency. Bản xuất hiện có 0 dòng player_skill, chọn lại phái để thử M2.
- Unity phiên trước: biên dịch 0 lỗi. Play Mode với server và MySQL thật: 48 quái ở `MAP_101`, đánh trúng, quái chết rồi hồi sinh, quái đánh trả, console 0 lỗi. M1e: độ kiếp Trúc Cơ 6 đợt chạy hết, cả thất bại lẫn thành công. M2: chọn phái ở Hằng Nhạc Trấn, tung chiêu Kiếm Tông trúng quái, DB lưu phái + chiêu. M3: cường hóa +0→+8 (có lần trượt, tích lũy +2%), vũ khí phát sáng, rơi linh thạch + đồ, cửa hàng mua / bán, băng Thế giới, túi đồ lưu DB qua đăng xuất.
- `validate_data`: 0 lỗi, 19 cảnh báo. Đã thêm các lỗi nhiệm vụ và DANG_CHIEN_DAU vào error_code.csv, đồng bộ client và DB máy chính.

## 8. Cách chạy
- Trên máy chính, mở Choi_Vuong_Gia_Thon.cmd ở gốc repo. Tệp dùng _gui/VuongGiaThon/TanTu.exe bản thử Windows 1280×720, khởi động server nếu chưa có dịch vụ ở cổng 7777. Đăng nhập 127.0.0.1 bằng tài khoản thử mới để bắt đầu ở thôn. Bản .exe chỉ nằm trên máy này. Máy khác cần build lại từ mã hiện tại. Build 6000.3.21f1 thành công, kiểm tra khởi động ẩn 9 giây không có ngoại lệ trong log. Chưa xác nhận hình ảnh sau đăng nhập.
1. MySQL: `D:\mysql8\bin\mysqld.exe --defaults-file=D:\mysql8\my.ini --console`. Mật khẩu root ở `server/appsettings.Local.json` (không lên git).
   - Chỉ với DB mới, nạp theo thứ tự: `docs/gdd/sql/schema.sql`, rồi `python tools/load_sql.py --password <...>`, rồi `docs/gdd/sql/player_schema.sql`, rồi `server/sql/*.sql` theo số thứ tự (01, 02, 03, 04, 05), rồi `sql/dump_nguoi_choi.sql` (dữ liệu người chơi test).
   - DB đã có M3 cần chạy thêm server/sql/05_player_nhiem_vu.sql trước khi đăng nhập. Máy chính đã áp dụng và bổ sung 4 mã lỗi.
2. Server: `server\chay_server.cmd` (tự bật MySQL nếu chưa chạy).
3. Client:
   - Unity: Play, đăng nhập. Thử M1: tài khoản `gm`, ô "Lệnh GM" góc dưới trái gõ `/tp MAP_101 14 8`, đánh bằng J hoặc Space.
   - 2 client: build Windows ra `D:\_build\TanTu_win\` rồi chạy `server\chay_2_client.cmd`.
4. Tài khoản test (máy tự tạo tài khoản khi đăng nhập lần đầu). `sql/dump_nguoi_choi.sql` không mang mã băm mật khẩu thật: nạp dump xong thì mọi tài khoản trong đó có mật khẩu `kiem123`.
   - GM: `gm` / `kiem123`, nhân vật QuảnTrò.
   - Bot: `bot1`, `bot2` (`server\chay_bot.cmd`).

## Lưu trữ ngoài TanTu2D · Long Tinh và TanTuTienDao

Các ghi chép dưới đây giữ nguyên từ ba15338. Chúng thuộc dự án khác, không dùng làm chỉ dẫn, quyết định hoặc kết quả kiểm thử cho TanTu2D.

TanTuTienDao riêng ở D:/Ca_Nhan/TanTuTienDao. Thêm hồi sinh đồng đội, thi triển, giải hiệu ứng, kỹ năng bị động, né và chí mạng khi đánh quái. ThuHoiSinh.cmd dùng hai hồ sơ tập 92 và 93. Chưa hoàn tất chuyển Long Tinh. Xem HUONG_DAN.md và KY_THUAT.md. Tiếp theo xem KIEM_THU_NHIEM_VU.csv và KIEM_KE_NHIEM_VU.csv để tìm vị trí NPC và quái cho 24 mã chưa đạt, kiểm tra hiệu ứng từng chiêu và tuyến cấp cao. Xem hạn chế ở KY_THUAT.md.

Lịch sử · TanTuTienDao riêng ở D:/Ca_Nhan/TanTuTienDao. Thêm hòm thư M nhận gửi xu, đồ và tiền đấu giá. Bang chiến hai đại diện, ThuBangChien.cmd tập riêng trên bản đồ 160. Chưa hoàn tất chuyển Long Tinh. Xem HUONG_DAN.md và KY_THUAT.md. Tiếp theo xem KIEM_KE_NHIEM_VU.csv và Tools/audit_tasks.py để đối chiếu 35 cảnh báo, kiểm tra hiệu ứng từng chiêu và tuyến cấp cao. Xem hạn chế ở KY_THUAT.md.

Lịch sử · TanTuTienDao riêng ở D:/Ca_Nhan/TanTuTienDao. Thêm sư đồ và đấu giá theo giá cố định tại N. Chưa hoàn tất chuyển Long Tinh. Xem HUONG_DAN.md và KY_THUAT.md. Tiếp theo xem KIEM_KE_NHIEM_VU.csv và Tools/audit_tasks.py để đối chiếu 35 cảnh báo, kiểm tra hiệu ứng từng chiêu và tuyến cấp cao. Xem hạn chế ở KY_THUAT.md.

Lịch sử · TanTuTienDao riêng ở D:/Ca_Nhan/TanTuTienDao. Unity 6 + .NET 8 + MySQL 8 có 8 tệp khởi chạy. Thêm chuyển chức, học 129 kỹ năng, AI quái, tỉ thí, đăng nhập đôi, kết hôn cục bộ, gói quà, cưỡi ngựa và khảm đá. Thử 42 nhiệm vụ theo tuyến và 28 nhiệm vụ bằng dữ liệu mô phỏng. Chưa hoàn tất chuyển Long Tinh. Tiếp theo xem KIEM_KE_NHIEM_VU.csv và Tools/audit_tasks.py để đối chiếu 35 cảnh báo, kiểm tra hiệu ứng từng chiêu và tuyến cấp cao. Xem hạn chế ở KY_THUAT.md.

Lịch sử · TanTuTienDao riêng ở D:/Ca_Nhan/TanTuTienDao. Bản Unity 6 + .NET 8 + MySQL 8 đã thử 42 nhiệm vụ hai phe, tám chiêu của bốn hệ, tổ đội hai cửa sổ, nghề, thú và 25 lối vào phụ bản khó. Có 6 tệp mở game, xem HUONG_DAN.md. Chưa hoàn tất chuyển Long Tinh. Tiếp theo xem KIEM_KE_NHIEM_VU.csv và Tools/audit_tasks.py để đối chiếu 39 cảnh báo, tiếp tục Skills.cs và chuyển chức. Xem hạn chế ở KY_THUAT.md.

Lịch sử · TanTuTienDao riêng đã chạy Unity 6 + .NET 8 + MySQL 8 qua Choi.cmd, Choi_TuDau.cmd và DangNhap.cmd. Giữ Choi_Java.cmd. Build Windows và .NET 8 đạt, test 21 nhiệm vụ, đăng ký, MySQL, cửa sổ Unity, cổng và đánh quái trên gói không Java đạt. Chưa tương đương toàn bộ Long Tinh. Xem ../TanTuTienDao/README.md. Tiếp theo đối chiếu chiến đấu, trang bị, nhiệm vụ và AI còn khác bản gốc.

Lịch sử trước khi tách Java · TanTuTienDao/Choi.cmd chạy Unity + Long Tinh Java, DB riêng. Build Windows đạt, vào 416, nhận 1031, lưu qua 1030 và vào lại. QA hội thoại, Balo và đánh Man Hầu 3585 đạt. Chưa xác minh đổi trang bị hay toàn bộ map. Tiếp theo kiểm tra trang bị và cổng, xem ../TanTuTienDao/README.md.

Lịch sử bản thử .NET · TanTuTienDao riêng tại D:/Ca_Nhan/TanTuTienDao, tài liệu tại D:/Ca_Nhan/TaiLieuDuAn. Unity 416 nhận /state, test .NET 8 đi 20 ô và đánh Man Hầu. Chưa chuyển toàn bộ game. Xem README.md của dự án mới để làm tiếp phần ANU và tài khoản. Các bước bên dưới áp dụng riêng Tán Tu cũ.

Ưu tiên 15/12 tối · Đọc LONG_TINH.md. Đã chạy Long Tinh Java riêng bằng Choi_Long_Tinh.cmd. So sánh hai chế độ, đo phản hồi phím và kiểm tay NPC, chiến đấu, đổi đồ, lưu trước khi mở rộng Unity.
