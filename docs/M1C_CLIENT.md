# M1c – Client cảm giác đánh (A1–A5, A9), chết, hồi sinh

## File đã tạo
- `Assets/_MainProject/Shaders/SpriteFlash.shader` – shader `TanTu/SpriteFlash` (unlit, `_Flash` 0–1 trộn sang trắng qua `MaterialPropertyBlock`).
- `Assets/_MainProject/Scripts/Client/World/HealthBarView.cs` – thanh máu 2 SpriteRenderer rộng 0,8 ô trên đầu thực thể (mình xanh lá, quái đỏ, người khác xanh dương).
- `Assets/_MainProject/Scripts/Client/Combat/AttackInput.cs` – phím `J`/`Space`, hồi chiêu 0,8 s, chọn quái gần nhất trong 5 ô (giữ 6 ô), vòng chọn đỏ nhạt dưới chân, vung tay ngay + log A1 (`GULogger.Verbose`), gửi `ATTACK`.
- `Assets/_MainProject/Scripts/Client/Combat/CombatFeedback.cs` – xử lý `DAMAGE` / `DEATH`: khựng hình A2 (40/90 ms), giật lùi 3/6 px về trong 80 ms + chớp trắng 2 frame A3, clip `Hurt`/`Die`/hồi sinh, số bay A4, rung màn A5, âm thanh A9.
- `Assets/_MainProject/Scripts/Client/Combat/FloatingNumber.cs`, `FloatingNumberPool.cs` – số bay `TextMesh` dùng `GUPool` (`IPoolable`), bay lên 0,6 ô trong 0,7 s, lệch ngang −0,25/0/+0,25 ô, dấu chấm ngăn nghìn (`12.345`), bạo kích vàng 1,5× nảy + `"BẠO KÍCH"`, trượt `"Né"` xám, mình bị đánh đỏ, hồi máu khác nguồn xanh lá `"+N"`.
- `Assets/_MainProject/Scripts/Client/Combat/ScreenShake.cs` – rung 0,12 s biên độ 2 px làm tròn 1/64 ô khi mình gây/nhận bạo kích; tắt/bật bằng `BooleanVar("cai_dat_rung_man", true)`.
- `Assets/_MainProject/Scripts/Client/Combat/CombatSfx.cs` – âm thanh tạm sinh bằng `AudioClip.Create` (≤ 0,15 s) cho vung tay, trúng, bạo kích, chết; ghi chú thay bằng `AudioManager` ở M5.

## File đã sửa
- `Assets/_MainProject/Scripts/Client/Rig/RigAnimator.cs` – thêm `Pause()`, `PauseFor(float)`, `Resume()`, `IsPaused` (không dùng `Time.timeScale`).
- `Assets/_MainProject/Scripts/Client/Rig/CharacterRig.cs` – dùng chung material `TanTu/SpriteFlash`, thêm `SetFlash(float)` bằng `MaterialPropertyBlock`, `SetAlpha(float)`, `FacingRight`.
- `Assets/_MainProject/Scripts/Client/World/PlaceholderSprites.cs` – thêm sprite 1×1 cho thanh máu và vòng tròn chọn mục tiêu `TargetRing`.
- `Assets/_MainProject/Scripts/Client/World/EntityAvatar.cs` – quái tạm dùng rig người tô nâu đỏ + scale 0,85, thanh máu, trạng thái chết/hồi sinh/mờ dần 0,3 s, giữ clip hành động không bị `Idle`/`Run` ghi đè.
- `Assets/_MainProject/Scripts/Client/World/WorldView.cs` – cập nhật HP cho `_self` từ `ENTITY_SPAWN`, xử lý `DAMAGE`/`DEATH`/`ENTITY_DESPAWN(Dead)`, khóa di chuyển/đánh khi chết, gửi `REVIVE`, cộng offset rung camera trong `LateUpdate`.
- `Assets/_MainProject/Scripts/Client/Ui/DevLoginGui.cs` – nút IMGUI `"Về điểm hồi sinh"` khi chết và nút bật/tắt `"Rung màn"`.

## Cách thử bằng tay
1. Chạy server + vào Play trong Unity, đăng nhập vào map có quái.
2. Lại gần quái trong 5 ô: thấy vòng đỏ nhạt dưới chân quái và thanh máu trên đầu mình/quái; đi ra xa quá 6 ô vòng biến mất.
3. Bấm `J` hoặc `Space`: nhân vật quay mặt và vung tay ngay (xem log `Verbose` tag `Combat` đo trễ A1), có tiếng chém; đánh trúng thấy khựng hình, quái giật lùi + chớp trắng 2 frame + `Hurt`, thanh máu giảm, số bay lệch ngang; khi bạo kích thấy số vàng 1,5× + `"BẠO KÍCH"` + rung màn.
4. Bấm nút `"Rung màn: Tắt"` góc trên phải → bạo kích không còn rung.
5. Đánh chết quái: phát clip `Die`, vòng chọn chuyển/ẩn, 2 giây sau quái mờ dần 0,3 s rồi biến mất.
6. Để quái đánh chết nhân vật chính: phát clip `Die`, không di chuyển/đánh được, hiện hộp `"Về điểm hồi sinh"` giữa màn → bấm nút để dịch chuyển về điểm hồi sinh, hồi máu (không hiện số bay) và quay về clip `Idle`.

## Chỗ chưa làm / tạm
- Quái tạm mượn khuôn người (`khuon_nv` + `XAM_nv`) tô nâu đỏ scale 0,85; đổi khi có tờ bộ phận quái.
- Âm thanh sinh sóng tạm; thay bằng `AudioManager` + `AudioIdentity` ở M5.
- Nút hồi sinh và nút bật/tắt rung màn dùng IMGUI tạm trong `DevLoginGui`; thay bằng `UIScreen`/`UIPopup` ở M5.
- Tham số cảm giác đánh (40/90 ms, 3/6 px, 40 số bay) hiện đặt hằng khớp `docs/gdd/data/feel.csv` vì `feel.csv` chưa chép vào `Resources/Data/`.
