# CHANGELOG

## 17/12/2026
- TanTu2D · Đưa demo Gió núi, mã nguồn Unity độc lập, bản Windows, công cụ dựng bản đồ và bằng chứng QA vào ArtLab. Thêm hướng dẫn clone đúng nhánh, kiểm SHA-256 và tiếp nhận trên máy mới.

## 16/12/2026
- TanTuTienDao riêng ở D:/Ca_Nhan/TanTuTienDao. Thêm hồi sinh đồng đội, thi triển, giải hiệu ứng, kỹ năng bị động, né và chí mạng khi đánh quái. ThuHoiSinh.cmd dùng hai hồ sơ tập 92 và 93. Chưa hoàn tất chuyển Long Tinh. Xem HUONG_DAN.md và KY_THUAT.md.
- TanTuTienDao riêng ở D:/Ca_Nhan/TanTuTienDao. Thêm hòm thư M nhận gửi xu, đồ và tiền đấu giá. Bang chiến hai đại diện, ThuBangChien.cmd tập riêng trên bản đồ 160. Chưa hoàn tất chuyển Long Tinh. Xem HUONG_DAN.md và KY_THUAT.md.
- TanTuTienDao riêng ở D:/Ca_Nhan/TanTuTienDao. Thêm sư đồ và đấu giá theo giá cố định tại N. Chưa hoàn tất chuyển Long Tinh. Xem HUONG_DAN.md và KY_THUAT.md.

## 15/12/2026
- TanTuTienDao riêng ở D:/Ca_Nhan/TanTuTienDao. Unity 6 + .NET 8 + MySQL 8 có 8 tệp khởi chạy. Thêm chuyển chức, học 129 kỹ năng, AI quái, tỉ thí, đăng nhập đôi, kết hôn cục bộ, gói quà, cưỡi ngựa và khảm đá. Thử 42 nhiệm vụ theo tuyến và 28 nhiệm vụ bằng dữ liệu mô phỏng. Chưa hoàn tất chuyển Long Tinh.
- TanTuTienDao riêng ở D:/Ca_Nhan/TanTuTienDao. Bản Unity 6 + .NET 8 + MySQL 8 đã thử 42 nhiệm vụ hai phe, tám chiêu của bốn hệ, tổ đội hai cửa sổ, nghề, thú và 25 lối vào phụ bản khó. Có 6 tệp mở game, xem HUONG_DAN.md. Chưa hoàn tất chuyển Long Tinh.
- Vương Gia Thôn có nền ghép chi tiết 16×16 trong ô 64×64, 16 biến thể, mép đường và bờ nước theo ô lân cận, mái ngói, rào, giếng cổ và tán cây. Không đổi dữ liệu va chạm.
- Hình tạm mới cho người chơi, dân làng và Thỏ hoang. Đổi ngoại hình theo ô áo, giày, đồ cầm tay trên máy nhân vật chính. Thêm ảnh đối chiếu ở docs/map_anh/.
- M4-G6 nối nhiệm vụ và hội thoại NPC vào client. Thêm theo dõi tiến độ, dấu nhiệm vụ, tự đi A*, tương tác bằng E hoặc chạm, mở shop, chọn phái ở thôn và truyền tống. Chặn gửi lặp và bỏ phản hồi thoại cũ sau đổi map.
- Bàn giao G5 kèm dữ liệu thử 15 bảng sau SQL 05. Đã kiểm nạp 47 dòng trên bảng tạm, giữ tài khoản thử của bản trước.
- M4-G5 thay nền tạm bằng Tilemap nhiều tầng, vách, bóng, nước, trang trí, sương và hạt nền. Đọc 12 bố cục và dùng chung MoveCollision.Slide khi dự đoán di chuyển. Giữ nền phẳng cho map chưa có bố cục.
- Thêm cổng theo cấp, NPC và API hiển thị dấu nhiệm vụ. Đồng bộ thêm 10 CSV sang client. Có 36 ảnh xem trước từ mã vẽ, chưa chạy Unity.
- M4-G4 tích hợp chiêu quái theo mob_skill. Chốt vùng khi cảnh báo, xét vị trí lúc nổ. Thêm ngắt uống đan, khiên hấp thụ sát thương, lướt có va chạm, chuyển pha, cuồng nộ và đặt lại trận.
- B101 giữ đan khi thua và trả lại khi thắng. B102 báo trước 30 giây, chia thưởng từ 0,5% sát thương. B103 đấu riêng, giới hạn 8 ô, thua còn 1 HP. B101 và B103 nối tiến độ nhiệm vụ và trả người chơi về sau 10 giây.
- Thêm 4 gói sự kiện, GM /boss và /mobskill. Gemini đề xuất 6 tình huống biên. Thêm 16 ca kiểm thử, tổng 251/251. Kiểm tra 2 client TCP trên MySQL riêng, chưa thử hình ảnh Unity.
- M4-G3 thêm chuỗi nhiệm vụ tân thủ, hội thoại, 14 loại mục tiêu, thưởng và lưu nhiệm vụ, mở tính năng và tọa kỵ trong cùng giao dịch MySQL. Thêm SQL 05 cho player_unlock. Kiểm tra cả lượt giao vật phẩm và nhận thưởng trước khi trừ đồ.
- Nhân vật mới xuất hiện cạnh cầu Vương Gia Thôn. Thêm 3 Thỏ hoang, ngọc bội riêng ở bãi đá và lời tàn hồn. Cho chọn phái ở sứ giả khi đang làm TT_09. Lừa xám tăng 20% tốc chạy, trúng đòn tự xuống.
- Giao thức 0.3.0 thêm NPC_TALK, QUEST_ACCEPT, QUEST_SUBMIT, QUEST_UPDATE, QUEST_LIST, MOUNT_RIDE, MountId ở cuối EntityView và NoticeKind.TanHon. Cần build lại client.
- Thêm 17 ca, tổng 235/235. Thử 2 client TCP và MySQL riêng qua 12 nhiệm vụ tân thủ và MAIN_101–103 với hỗ trợ trong môi trường thử. Còn kiểm tra trực quan trên Unity.
- M4-G2 kết nối bố cục với di chuyển, lướt, hồi sinh, dịch chuyển, đường đi A* của quái và vị trí đồ rơi. Thêm cổng hai chiều, truyền tống NPC, phó bản riêng và lưu điểm về.
- Nạp hạng quái, chỉ số, hồi sinh và thông báo thủ lĩnh. Giao thức 0.2.0 thêm Rank và SizeBp vào EntityView, NPC_TELEPORT và mã CHUA_CO_PHAI. Cần build lại client Windows.
- 15 ca kiểm thử M4-G2 mới, 218/218 qua. Hai client TCP chạy với MySQL riêng, xem docs/video/20261215_M4_G2_TCP.txt.
- Kiểm thử M1–M3 với hai client Unity Windows và MySQL riêng. Clip trong docs/video/20261214_*.mp4, không ghi âm.
- M1 D4 đạt. Lam vượt 6 đợt còn 177/983 HP rồi lên Trúc Cơ cấp 10. An nhận thay đổi máu. Ẩn ô GM khi độ kiếp. Thêm test máu người xem.
- M2 D2 đạt. Nới thanh diễn chiêu để tên không bị cắt. Kiếm Tông bái nhập thành công. Đã thấy đòn thường, chiêu và buff ở MAP_101. A6 còn so sánh đủ ba phái.
- M3 D7 đạt. Cấp trang bị bằng GM theo seed 1234, món thứ 9 bậc 1 phẩm 2 là Hoàn Mỹ. Cả hai nhận thông báo. Dùng vũ khí +8 có sẵn trong DB thử để quan sát phát sáng. An bị chặn nhặt 3 lần rồi nhặt thành công sau 19,15 giây, cả hai nhận LOOT_DESPAWN. A7 chưa xác nhận cột sáng đồ phẩm cao.
- Đồng bộ tên, phẩm và giá nguyên liệu với server qua ItemRow.CreateMaterial, ưu tiên item.csv khi có cùng mã. Xác minh MAT_001 hiển thị Cỏ Thỏ Tai và lưu 2 đơn vị sau khi cấp 1, nhặt 1.

## 14/12/2026
- Bàn giao M4 đang làm. Sinh 12 bố cục map lớp 1, kiểm tra đủ tệp và kích thước theo map.csv. Server đọc nguyên liệu từ material và xử lý linh thạch khóa. Thêm migration 04 vào hướng dẫn khôi phục, xuất đủ 14 bảng test gồm player_shop_limit.
- M3 Vật phẩm (Gemini viết 5 phần theo đề `tools/de_bai/m3_g1..g5`; Claude thiết kế đề, soát, sửa, thử):
  - `Shared/Item/`: túi đồ, ô trang bị (10 ô), sinh trang bị T0–T2 (dòng phụ theo phẩm, độ tinh 90–100, Hoàn Mỹ), chỉ số chính theo bậc / phẩm / độ tinh / cường hóa, luật cường hóa tới +8 theo `cuong_hoa.csv` (tỉ lệ, đá, phí, tích lũy +2% mỗi lần trượt, giữ / tụt cấp, mốc mở khóa theo cảnh giới), rơi đồ theo `drop_map` + `drop_pool`, linh thạch thường / khóa, tên trang bị theo bậc.
  - Gói `INV_FULL`, `INV_DELTA`, `ITEM_USE`, `ITEM_EQUIP`, `ITEM_UNEQUIP`, `ENHANCE`, `LOOT_SPAWN`, `LOOT_DESPAWN`, `LOOT_PICK`, `SHOP_OPEN`, `SHOP_BUY`, `NPC_SELL`, `CURRENCY_UPDATE`; `EntityView` thêm mức cường hóa và phẩm vũ khí; `NoticeKind.TheGioi`.
  - Server: lưu túi / trang bị / tiền / HP / MP (`server/sql/04_player_vat_pham.sql`); dùng đan hồi máu / linh lực (hồi chiêu theo nhóm), mở rộng túi; mặc / tháo tính lại chỉ số; cửa hàng NPC (giới hạn mua lưu DB), bán cho NPC; quái chết rơi linh thạch + đồ trên đất (khóa chủ 15 giây, mất sau 60 giây, nhặt trong 2 ô); cường hóa ở NPC Âu Lão; phá chướng / độ kiếp trừ đan; Hoàn Hồn Phù hồi sinh tại chỗ; đồ Hoàn Mỹ báo kênh Thế giới; GM `/give`, `/lt`.
  - Client: túi đồ + trang bị (phím B), cửa hàng, cường hóa, đồ rơi nảy lên + cột sáng theo phẩm, tự nhặt (phím F), chùm hạt sáng khi quái chết, vũ khí +8 phát sáng nhấp nháy theo màu phẩm / hệ, băng chữ vàng kênh Thế giới, phím 5 / 6 uống đan.
  - Sửa khi thử: `drop_pool` có 27 mã chưa có trong `item.csv` (`MAT_001`–`MAT_025`, `CUR_*`) làm rơi đồ không nhặt được và báo nhầm "túi đầy" → server bỏ qua lúc nạp + cảnh báo; client đọc gói `ERROR` lỗi khi nhiều nơi cùng nghe (con trỏ đọc không về đầu) → `NetClient` đưa con trỏ về đầu cho từng nơi nghe; nới nút cửa hàng / NPC bị cắt chữ; vũ khí +8 sáng rõ hơn.
  - Test: 194/194 (thêm `ItemTests`, `ItemServerTests`, `LootEnhanceTests`, round-trip gói vật phẩm, đọc lại gói ERROR từ đầu phần thân).

- M2 3 phái, 6 chiêu mỗi phái (Gemini viết 5 phần theo đề `tools/de_bai/m2_g1..g5`; Claude thiết kế đề, soát, sửa, thử):
  - `Shared/Skill/`: kiểu dòng `skill`, `effect`, `buff`; `SkillMath` (nội suy cấp 1→10, trần cấp theo cảnh giới, linh lực theo % MP tối đa); `SkillGeometry` (thẳng, nón, tròn, lướt dừng trước tường); `BuffSet` (luật gắn lại LAM_MOI / LAY_LON / CONG_TANG, giới hạn tổng, nhịp tick, chặn đi / đánh / chiêu); `BuffRules` (khống chế lên boss thành chậm 50%); `SkillConditions` (TARGET_HAS_BUFF, FIRST_HIT, BONUS_VS_BUFF).
  - Gói `CAST`, `CAST_OK`, `CAST_START`, `BUFF_UPDATE`, `MP_UPDATE`, `SECT_CHOOSE`; `PlayerInfo` thêm linh lực và danh sách chiêu.
  - Server: `SkillData` nạp chiêu / effect / buff / lop_noi_dung; chọn phái ở Hằng Nhạc Trấn, tự lĩnh ngộ chiêu lớp 1 theo tầng, lưu `player.sect_id` + `player_skill`; linh lực + hồi 5 giây; `SkillFlow` một bộ xử lý cho mỗi `effect.loai` (DAMAGE, APPLY_BUFF, CONSUME_BUFF, DASH, ZONE; bị động STAT_MOD, BONUS_VS_BUFF), combo nội phái (Phá Giáp, Thiêu – Kích Nổ, Vỡ Băng); buff chạy theo nhịp (Thiêu đốt mất máu mỗi giây, Chậm, Đóng băng chặn quái đi / đánh, Phá giáp giảm Thủ); vùng lửa / băng tồn tại theo thời gian; GM `/phai`, `/mp`.
  - Client: thanh 4 chiêu (phím 1–4, bấm chuột, lớp phủ hồi chiêu, thiếu linh lực nháy đỏ), thanh linh lực, VFX chiêu bằng Particle System dựng bằng code + decal vùng đúng kích thước `vfx_spec.csv`, màu hệ; buff trên thân (lửa, tô xanh chậm, đóng băng dừng hoạt ảnh + vỡ băng, chữ buff dưới thanh máu); bàn tuyển đệ tử 3 phái có diễn chiêu mẫu + xác nhận bái nhập; dòng thông báo `NOTICE`. Mô tả chiêu lọc bỏ ghi chú nội bộ "(v9 …)".
  - Test: 150/150 (thêm `SkillTests`, `SkillServerTests`, `SkillFlowTests`, round-trip gói chiêu).
- Build Windows mới ở `D:\_build\TanTu_win` (0 lỗi, 0 cảnh báo).

- M1e Thiên Kiếp 6 đợt + thẻ (Gemini làm gói tin, bộ máy, giao diện; Claude thiết kế, nối server, soát):
  - `Shared/Kiep/`: `KiepRun` (sét v10 theo máu gốc, roll ×0,6–1,8, 1–3 tia/đợt, chặn tia, 12 bộ xử lý `effect.loai` của thẻ, rút 4 thẻ có ≥1 An toàn + lọc giới hạn / đợt cấm / tâm ma, thẻ Gợi ý), `KiepSimulator` (khả năng vượt kiếp 500 lần).
  - Gói `KIEP_PREVIEW`, `KIEP_START`, `KIEP_WAVE`, `KIEP_PICK`, `KIEP_RESULT`.
  - Server: `KiepFlow` + `KiepSession` (nơi độ kiếp, 15 giây chọn thẻ rồi tự chọn Gợi ý, tia cách 600 ms, thành công lên Trúc Cơ, thất bại thanh 70% + chết + kinh nghiệm độ kiếp), trong kiếp quái không nhắm, không hồi máu; thoát giữa kiếp chạy nốt bằng Gợi ý; `KiepData` nạp `thien_kiep`, `thien_kiep_the`, effect `EF_TK_*`; cột `player.kiep_that_bai` (`server/sql/03_player_kiep.sql`); GM `/hoi`.
  - Client: `UI_DOKIEP` tạm (nút, popup dự báo, cảnh báo dưới 30%), HUD kiếp (6 chấm, thanh máu 3 màu, sét tới min–max + nhãn nguy hiểm, 4 thẻ + Gợi ý, đếm ngược, log), màn tối, tia sét + chớp màn + rung, chữ kết quả.
  - Test: 127/127 (thêm `KiepTests` 10 ca, `KiepFlowTests` 6 ca, round-trip gói kiếp).
- Sửa lỗi từ M1c: `FloatingNumberPool` báo NullReference khi dừng Play Mode.
- M1d cấp + tu vi + phá bình cảnh:
  - `Shared/Cultivation/`: bảng cảnh giới (level_exp + realm.kiep + pha_chuong), luật tự lên tầng, 3 điểm chặn, kho tích trữ, tràn, phá chướng (tỉ lệ gốc + tích lũy, thất bại giữ 90% thanh).
  - Gói `CULTIVATION_UPDATE`, `PHACHUONG_PREVIEW`, `PHACHUONG_DO`.
  - Server: giết quái cộng tu vi cho người ra đòn cuối; lên tầng hồi đầy HP; lưu cấp / tu vi / tích trữ / tích lũy (`server/sql/02_player_canh_gioi.sql`); nhân vật mới ở cấp 0 Phàm nhân; lệnh GM `/tuvi`; log mọi lần phá chướng.
  - Client: khung tu vi tạm (cảnh giới, thanh, tích trữ, báo tràn, nút + popup phá bình cảnh), vòng sáng + chớp khi lên tầng. Chép thêm `realm.csv` cho client.
  - Test: 110/110 (thêm `LevelUpTests` 9 ca, round-trip gói tu vi).

## 13/12/2026
- Nhận tài liệu GDD v12.0 vào `docs/gdd/`; chép `tools/`, lệnh, skill `tt-*`, 5 subagent; gộp `CLAUDE.md`; `.gitignore`, `.gitattributes`.
- T0: soát dự án cũ `nso_clone` (chỉ đọc) → `docs/PHAN_TICH_HIEN_TRANG.md`, `docs/BANG_DOI_TEN.md`; 5 dòng TU_QUYET.
- M0 (phần 1): cài .NET 8 / MySQL 8 trên D:; nạp DB `tantu` (171 bảng); sửa `tools/gen_sql.py` cho MySQL thật.
  - Game.Shared (`Assets/_MainProject/Scripts/Shared`, asmdef không Unity): 13 file dùng lại + giao thức file 27 phần M0 (vỏ gói, khung TCP, HELLO/LOGIN/CHAR_*/ENTER_OK/PING/MOVE_INPUT/ENTITY_*/MAP_CHANGE/NOTICE/ERROR/GM_COMMAND).
  - Game.Server (`server/`, .NET 8): TCP, nhịp 20/giây, phát di chuyển 10/giây, MySQL (account/player), băm mật khẩu PBKDF2, đá phiên cũ, chống trùng seq 30 giây, giới hạn tần suất, RNG có seed + log, lệnh GM `/who /tp /setlevel /kick /seed`, log file, lưu vị trí 30 giây + khi rời.
  - Game.Bot: bot thử + `--kiem-loi` (34 ca giao thức). Game.Tests: 29 unit test.
  - Client Unity (`Assets/_MainProject/Scripts/Client`): NetClient (luồng riêng, ping, hết giờ), GameSession (tự nối lại, vào lại đúng nhân vật), WorldView (dự đoán di chuyển, nội suy người khác, camera 1280×720 PPU 64), màn đăng nhập TẠM (IMGUI).
  - `error_code.csv` thêm `KHONG_HOP_LE` (file 21 §2). `server/sql/01_player_bo_sung.sql` thêm cột `player.toc_mau`.
- M0 XONG: build Windows thử 2 client trên 1 máy (`server/chay_2_client.cmd`); người dùng xác nhận 2 client đăng nhập, tạo nhân vật, thấy nhau đi lại bằng phím.
- A0 ghép xương: runtime `Client/Rig/` (CharacterRig, RigAnimator 12 fps, SpringBone, PartSheet, AppearanceEffects, RigBuilder dùng chung), 8 hoạt ảnh `anim_nv.json`, 7 khuôn bộ phận (`ref/khuon/`), `tools/cat_bo_phan.py`. Nhân vật trong thế giới thay khối màu bằng người ghép xương xám (idle/run theo di chuyển, quay mặt). Pixel Perfect Camera (1280×720, PPU 64, Upscale RT). Màn đăng nhập tạm có nút "Xem ghép xương (A0)": 3 nhân vật chạy + chém, phím 1–8 thử 8 clip. Sửa lỗi RigShowcase nạp sai tên file khuôn.
- A0 XONG: build Windows 0 lỗi; người dùng thử 2 client với nhân vật ghép xương, chạy ổn.
- Soát GDD lớp 1–2 (Gemini): 65 mục ở `docs/SOAT_TAI_LIEU.md`; tự quyết các mục dính M1 (TU_QUYET).
- M1a: công thức chiến đấu `Game.Shared.Combat` (chỉ số theo cấp, sát thương 8 bước, DoT, hồi máu, tiềm năng, lực chiến, hệ số PvP) + 41 test.
- M1b: gói ATTACK/DAMAGE/DEATH/REVIVE; server nạp `mob`, `spawn`, `ai_profile`, phái (hệ, kiểu đánh, hệ số đánh thường), điểm hồi sinh; quái sinh theo khu, AI file 20, đánh thường, chết/hồi sinh, hồi máu mỗi 5 giây; 10 test.
- M1c: client đánh thường (J/Space), thanh máu, khựng hình, giật lùi, chớp trắng, số bay, rung màn, âm tạm, chết/hồi sinh; ô lệnh GM tạm. Sửa lỗi NullReference khi thoát game.

- 15/12/2026 · Thêm Choi_Long_Tinh.cmd và hướng dẫn LONG_TINH.md cho hai client cục bộ. Runtime riêng trong _gui/LongTinh.
- 15/12/2026 · TanTuTienDao riêng tại D:/Ca_Nhan/TanTuTienDao, tài liệu tại D:/Ca_Nhan/TaiLieuDuAn. Unity 416 nhận /state, test .NET 8 đi 20 ô và đánh Man Hầu. Chưa chuyển toàn bộ game.
- 15/12/2026 · TanTuTienDao/Choi.cmd chạy Unity + Long Tinh Java, DB riêng. Build Windows đạt, vào 416, nhận 1031, lưu qua 1030 và vào lại. QA hội thoại, Balo và đánh Man Hầu 3585 đạt. Chưa xác minh đổi trang bị hay toàn bộ map.
- 15/12/2026 · TanTuTienDao riêng đã chạy Unity 6 + .NET 8 + MySQL 8 qua Choi.cmd, Choi_TuDau.cmd và DangNhap.cmd. Giữ Choi_Java.cmd. Build Windows và .NET 8 đạt, test 21 nhiệm vụ, đăng ký, MySQL, cửa sổ Unity, cổng và đánh quái trên gói không Java đạt. Chưa tương đương toàn bộ Long Tinh.
