# CHANGELOG

## 14/12/2026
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
