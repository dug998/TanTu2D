# M1c – Client: cảm giác đánh (A1–A5, A9), chết, hồi sinh

Bạn viết code **client Unity** (C#, `Assets/_MainProject/Scripts/Client/`). Server làm song song (Claude), giao thức đã chốt ở dưới — **không sửa** `Assets/_MainProject/Scripts/Shared/` và `server/`.

Đọc trước: `CLAUDE.md` Phần B (luật C# Unity: GULogger, không `Debug`, không LINQ trong Update, không `using` thừa, một public type một file, không local function), `docs/gdd/GOI_LOP1/CAM_GIAC_LOP1.md` dòng A1–A5, A9, `docs/A0_KY_THUAT.md` (bộ xương), các file hiện có: `Client/World/WorldView.cs`, `Client/World/EntityAvatar.cs`, `Client/Rig/RigAnimator.cs`, `Client/Rig/RigClipNames.cs`, `Client/Input/KeyboardMoveInput.cs`, `Client/Net/NetClient.cs`, `Client/Ui/DevLoginGui.cs`, `Shared/Net/Messages/{AttackReq,DamageMsg,DamageKind,DeathMsg,ReviveReq,ReviveMode,EntityView}.cs`, `Shared/Net/Op.cs`.

## Giao thức (server gửi đúng như sau)

- Quái hiện bằng `ENTITY_SPAWN` với `Kind = EntityKind.Mob`, `TemplateId = mob_id`, `Name` = tên quái, `Hp/HpMax`. Quái đi bằng `ENTITY_MOVE` như người.
- **Chính mình:** sau khi vào map server gửi `ENTITY_SPAWN` của chính mình (để client biết Hp/HpMax). Hiện `WorldView.Spawn` bỏ qua id của mình → sửa: nếu id là mình thì chỉ cập nhật Hp/HpMax cho `_self`.
- `ATTACK` (C→S, `AttackReq.TargetId`, có seq): server trả OK hoặc `ERROR` (ngoài tầm, chưa hồi chiêu, mục tiêu chết…). Client **không chờ** trả lời để vung tay.
- `DAMAGE` (S→C, phát cho cả map): `SrcId, DstId, Value, Kind, Elem, HpAfter, HitIndex`.
  - `Kind = Ne` → trượt, `Value = 0`. `Kind = Bao` → bạo kích. `Kind = Hoi` → hồi máu (`HpAfter` là máu mới).
  - `Kind = Hoi` và `SrcId == DstId` là hồi máu tự nhiên / hồi sinh: **chỉ cập nhật thanh máu, không hiện số**.
- `DEATH` (S→C, cả map): `EntityId, KillerId, ReviveOptions`. Quái chết: phát clip `Die`, 2 giây sau server gửi `ENTITY_DESPAWN` (lý do `Dead`) → mờ dần 0,3 giây rồi xóa. Quái hồi lại: `ENTITY_SPAWN` mới.
- Mình chết: hiện nút IMGUI giữa màn "Về điểm hồi sinh" → gửi `REVIVE` (`ReviveReq.Mode = DiemHoiSinh`). Server dịch chuyển (`ENTITY_MOVE`) và gửi `DAMAGE Kind=Hoi Src=Dst=mình HpAfter>0`. Thực thể đang chết nhận `Hoi` có `HpAfter > 0` → sống lại (clip `Idle`, ẩn nút). Khi chết không gửi `MOVE_INPUT` khác `Stop`, không đánh.

## Việc cần làm

1. **Đánh thường** (`Client/Combat/AttackInput.cs` hoặc trong WorldView, tùy bạn nhưng giữ WorldView gọn):
   - Phím `J` hoặc `Space` (Input System, như `KeyboardMoveInput`). Hồi chiêu phía client 0,8 giây (server cũng kiểm).
   - Chọn mục tiêu: quái còn sống gần nhất trong 5 ô; giữ mục tiêu cũ nếu còn sống và còn trong 6 ô. Không có mục tiêu thì vẫn vung tay, không gửi gói.
   - Bấm → **ngay khung hình đó** phát clip `Attack` trên rig của mình và quay mặt về mục tiêu (A1 ≤ 100 ms; ghi `GULogger.Verbose` thời điểm bấm/phát).
   - Vòng tròn chọn mục tiêu dưới chân quái đang nhắm (sprite tạm vẽ bằng code, màu đỏ nhạt).
2. **Thanh máu** trên đầu mọi thực thể (người, quái): 2 SpriteRenderer (nền tối + phần đỏ/xanh), rộng 0,8 ô, cập nhật từ `HpAfter`. Của mình màu xanh lá, quái màu đỏ, người khác xanh dương.
3. **Khi trúng đòn** (`DAMAGE` không phải `Ne`/`Hoi`):
   - **Khựng hình** (A2): dừng hoạt ảnh của cả người đánh và người bị đánh 40 ms (bạo kích 90 ms). Làm bằng cách tạm dừng `RigAnimator` (thêm hàm Pause/Resume nếu chưa có) — **không** dùng `Time.timeScale`.
   - **Giật lùi + chớp trắng** (A3): đẩy hình người bị đánh ra xa người đánh 3 px (bạo 6 px; 1 px = 1/64 ô), trở về trong 80 ms; chớp trắng 2 khung hình. Chớp trắng: shader nhỏ `Assets/_MainProject/Shaders/SpriteFlash.shader` (unlit, giống Sprites/Default + `_Flash` 0–1 trộn sang trắng), áp cho các SpriteRenderer của rig bằng `MaterialPropertyBlock` (không tạo material mới mỗi lần).
   - Người bị đánh phát clip `Hurt` nếu không đang `Attack`/`Die`.
4. **Số bay** (A4) – `Client/Combat/FloatingNumber.cs` + bộ quản lý dùng `GUPool` (tra `.claude/gameup-core/API_INDEX.md`):
   - Thường: trắng; bạo: vàng, to 1,5×, nảy lên + chữ "BẠO KÍCH" phía trên; trượt: chữ "Né" xám; mình bị đánh: đỏ; hồi máu (khác nguồn): xanh lá "+N".
   - Bay lên 0,6 ô trong 0,7 giây rồi mờ. Lệch ngang luân phiên (−0,25 / 0 / +0,25 ô) để không chồng.
   - Dùng `TextMesh` như nhãn tên hiện có (font mặc định), sortingOrder trên cùng. Số hiện đầy đủ, dấu chấm ngăn nghìn (12.345).
5. **Rung màn hình** (A5) – chỉ khi **mình** gây hoặc nhận bạo kích: rung 0,12 giây biên độ 2 px, bước theo pixel (làm tròn 1/64 ô để không vỡ Pixel Perfect). Tắt được bằng `BooleanVar` (GameUp `SettingVar`) tên `cai_dat_rung_man`, mặc định bật. Rung qua offset của camera trong `WorldView.LateUpdate` (camera đang bám nhân vật ở đó).
6. **Âm thanh tạm** (A9) – chưa có file âm thanh: sinh `AudioClip` bằng code (`AudioClip.Create`, sóng ngắn ≤ 0,15 s) cho: vung tay, trúng, bạo kích, chết. Một `AudioSource` trên đối tượng combat, phát `PlayOneShot`. Ghi chú đầu file: thay bằng `AudioManager` + `AudioIdentity` khi có âm thật (M5).
7. **Chết / hồi sinh** như phần giao thức. Quái chết không còn được chọn làm mục tiêu.
8. Quái tạm dùng chính rig người (`RigBuilder.CreateCharacter`) nhưng tô màu nâu đỏ và scale 0,85 để phân biệt; ghi chú: đổi sang khuôn quái khi có tờ bộ phận.

## Không được
- Không sửa `Shared/`, `server/`, `ProjectSettings/`, `Packages/`, file `.meta`, scene/prefab.
- Không `Debug.*`, không `Time.timeScale`, không `FindObjectOfType` trong Update, không cấp phát mỗi khung hình trong vòng lặp (dùng pool).
- Không đổi hành vi di chuyển hiện có (A0/M0 đã thử ổn).

## Xong khi
- Code biên dịch (Claude sẽ refresh Unity kiểm). Viết ngắn `docs/M1C_CLIENT.md` (≤ 40 dòng): file đã tạo/sửa, cách thử bằng tay, chỗ chưa làm.
