# Việc M2-G5: client Unity – thanh chiêu, VFX chiêu bằng Particle System, buff, linh lực, bàn chọn phái

Thiết kế: `docs/gdd/03_phai_ky_nang.md` §2.6–2.7; `docs/gdd/43_phoi_hop_chieu_vfx.md` §4 (luật hiệu ứng top-down – BẮT BUỘC); `docs/gdd/art_bible_lop2.md` §3 (VFX = Particle System); `docs/gdd/22_style_vfx_am_thanh.md` §2b; `docs/gdd/thiet_ke_map_lop1.md` §4 (bàn tuyển đệ tử: đứng gần thấy chiêu mẫu). Dữ liệu: `docs/gdd/data/vfx_spec.csv` (dòng `VFX_SKL_(KIM|HOA|THUY)_A0[1-4]`), `skill.csv`, `sect.csv`, `buff.csv`, `effect.csv`.
Gói tin (đã có trong `Shared/Net/Messages`): `CastReq`, `CastOk`, `CastStart`, `BuffUpdate`/`BuffOp`, `MpUpdate`, `SkillSlot`, `SectChooseReq`, `SectChooseOk`, `PlayerInfo.Mp/MpMax/Skills/Sect`; `Op.Cast/CastStart/BuffUpdate/MpUpdate/SectChoose`.
Code client hiện có (đọc kỹ, bắt chước cách làm): `Client/Combat/AttackInput.cs` (chọn mục tiêu, gửi ATTACK, phím), `Client/Combat/CombatFeedback.cs` (khựng hình, rung màn), `Client/World/WorldView.cs` (OnPacket, `_entities`, `_self`), `Client/World/EntityAvatar.cs`, `Client/World/HealthBarView.cs`, `Client/Ui/KiepGui.cs` + `CultivationGui.cs` + `DevLoginGui.cs` (UI IMGUI tạm, cách vẽ, cách gọi `Draw`), `Client/Rig/AppearanceEffects.cs` (tạo ParticleSystem bằng code), `Client/Data/ClientData.cs` (đọc CSV trong Resources/Data), `Client/Session/GameSession.cs`.
Luật Unity (CLAUDE.md Phần B): `GULogger` không `Debug`; không `using` thừa; không local function; một public type một file; field private `_camelCase`, `[SerializeField] private` camelCase; không cấp phát trong Update (không LINQ, không nối chuỗi mỗi frame – cache chuỗi khi dữ liệu đổi); pool bằng `GUPool` của GameUp Core (tra `.claude/gameup-core/API_INDEX.md` và `.claude/gameup-core/src/` trước khi dùng, KHÔNG tự viết pool). UI vẫn là IMGUI tạm như M1 (thay ở M5), nhưng gọn và không đè lên khung tu vi / ô GM / khung kiếp.

## 1. Dữ liệu
- `tools/chep_du_lieu_client.py`: thêm `skill.csv`, `sect.csv`, `buff.csv`, `vfx_spec.csv` vào `DANH_SACH` (Claude sẽ chạy script).
- `ClientData`: thêm hàm tra (nạp lười như các hàm sẵn có): `SkillName(id)`, `SkillSlotOf(id)` (cột `o`), `SkillCdMs(id)`, `SkillMpBp(id)` (linh_luc_bp), `SkillTamTiles(id)` (tam_x100/100), `SkillChon(id)`, `SkillVfx(id)`, `SkillsOfSect(sectId)` (danh sách skill_id theo thứ tự CSV), `SkillDescription(id)` (nối `_mo_ta` các effect của chiêu bằng "; "), `SectName(id)`, `SectElement(id)` (cột he), `SectKieuDanh(id)`, `SectWeapon(id)`, `BuffName(id)`, `VfxRow(id)` → class `VfxSpecRow { string Id; string Hinh; string KichThuoc; Color MauChinh; Color MauPhu; int HitStopMs; int RungManPx; }` (file riêng `Client/Data/VfxSpecRow.cs`).
- Ba phái lớp 1 hiển thị: `SECT_KIM`, `SECT_HOA`, `SECT_THUY` (danh sách hằng trong SectGui, ghi chú nguồn `lop_noi_dung.csv`).

## 2. Trạng thái chiêu – `Client/Skill/SkillState.cs` (class thường, WorldView giữ 1 instance như `KiepState`)
- `string SectId`, `long Mp`, `long MpMax`, danh sách `SkillSlot` đã học, `float[] ReadyAt` theo chiêu (Time.time), các chiêu chủ động theo ô A01..A04 (bỏ bị động `BI_DONG`).
- Cập nhật từ: `EnterOk.Player` (Sect, Mp, MpMax, Skills), `SECT_CHOOSE_OK` (cũng là gói server gửi khi lĩnh ngộ chiêu mới), `MP_UPDATE`, `CAST_OK` (ReadyAt = now + CdMs/1000, Mp).
- Đăng ký trong `WorldView.OnPacket` (thêm case) + chỗ `OnEntered`.

## 3. Tung chiêu – `Client/Skill/SkillInput.cs` (MonoBehaviour cạnh AttackInput, WorldView gọi Tick như AttackInput)
- Phím 1, 2, 3, 4 = ô A01..A04 (Input System `Keyboard.current`, như AttackInput). Không tung khi đang gõ ô GM / đang độ kiếp / đã chết / chưa có phái.
- Mục tiêu: lấy mục tiêu đang khóa của AttackInput (thêm property public `CurrentTarget` nếu chưa có); không có thì quái sống gần nhất trong tầm chiêu. `Chon == POINT`: X/Y = vị trí mục tiêu nếu có, không thì điểm trước mặt cách `tam` ô theo hướng nhìn. `SELF`: X/Y = vị trí mình.
- Kiểm cục bộ để phản hồi ngay (server vẫn quyết): đang hồi chiêu → không gửi; thiếu MP → nháy thanh MP đỏ 0,3 giây.
- Gửi `NetClient.Instance.Request(Op.Cast, new CastReq{…Seq tăng dần}, OnCastReply)`; lỗi → hiện chữ lỗi `ClientData.Error(code)` ngắn trên đầu như AttackInput đang làm (nếu có), hoặc log GULogger.
- Bản thân chơi hoạt ảnh đánh (rig clip đánh như đánh thường) khi nhận `CAST_START` của chính mình (không đoán trước).

## 4. VFX chiêu – `Client/Skill/SkillVfx.cs` (+ các file con nếu cần)
Khi nhận `CAST_START` (của bất kỳ ai): tra `ClientData.SkillVfx(skillId)` → `VfxRow`. Dựng hiệu ứng bằng **ParticleSystem tạo bằng code** (hạt vuông pixel 1–3 px kiểu `AppearanceEffects`, vật liệu/texture lấy cách AppearanceEffects đang làm) + **decal vùng vẽ bằng code** (mesh hoặc LineRenderer đơn giản, nằm dưới nhân vật, sortingOrder thấp hơn nhân vật). 1 ô = 1 unit. Theo cột `hinh`:
- `DAN_DON`: tầm ≤ 2 ô → nhát chém hình cung tại mục tiêu (hạt bung theo cung 90° quanh hướng đánh); tầm > 2 → viên đạn hạt bay từ caster tới (ToX,ToY) trong 0,15–0,25 giây rồi bung nhỏ.
- `HINH_CHU_NHAT` `dài×rộng`: decal chữ nhật từ người theo Dir đúng kích thước + hạt chạy dọc.
- `TRON_QUANH_NGUOI` `rN`: decal tròn bán kính N quanh caster nở từ 0 → N trong 0,15 giây + hạt bung tròn.
- `TRON_TAI_DIEM` `rN`: như trên tại (ToX,ToY).
- `HINH_NON` `R@deg`: decal hình quạt bán kính R góc deg theo Dir + hạt phun theo quạt.
- `VET_LUOT`: vệt hạt từ (FromX,FromY) tới (ToX,ToY), caster hiện ngay ở điểm cuối (server cũng gửi ENTITY_MOVE).
- Màu: `mau_chinh` cho decal/hạt chính, `mau_phu` cho hạt viền/sáng. Hỏa dùng additive (cùng shader additive AppearanceEffects nếu có, không thì alpha). Decal alpha ~35–45%, mờ dần 0,3–0,4 giây. KHÔNG to hơn vùng (`kich_thuoc_o`). KHÔNG dùng đỏ #FF3B3B.
- Độ rõ: của mình alpha 100%, người khác 45% (43 §4.5).
- Chiêu của mình: gọi `CombatFeedback` khựng hình `hit_stop_ms` và rung `rung_man_px` (nếu >0) khi gói DAMAGE đầu tiên từ mình tới sau CAST_START (hoặc ngay khi CAST_START nếu đơn giản hơn – chọn cách đơn giản, ghi chú).
- Mọi GameObject hiệu ứng lấy từ pool `GUPool` và trả lại khi xong; không Instantiate/Destroy mỗi lần.

## 5. Buff trên thực thể
- `BUFF_UPDATE` → `EntityAvatar` giữ danh sách buff (id → hết hạn). Hiển thị:
  - `BUFF_THIEU`: hạt lửa cam nhỏ bốc lên quanh thân (ParticleSystem gắn avatar, bật/tắt).
  - `BUFF_CHAM`: tô thân xanh nhạt (multiply màu renderer của rig/sprite, nhớ trả lại màu gốc).
  - `BUFF_DONGBANG`: tô xanh băng đậm + dừng hoạt ảnh (đặt tốc animator = 0) + hạt băng vỡ vụn khi Remove.
  - `BUFF_PHAGIAP`, `BUFF_GIAM_HOI`, `BUFF_MIEN_KC`: chữ nhỏ tên buff (`ClientData.BuffName`) dưới thanh máu (HealthBarView), cache chuỗi khi danh sách đổi.
  - Hết `RemainMs` mà chưa nhận Remove → tự gỡ phía client.

## 6. HUD chiêu – `Client/Ui/SkillBarGui.cs` (IMGUI tạm, DevLoginGui gọi Draw như KiepGui)
- Góc dưới giữa màn: 4 ô vuông 56 px (A01..A04): tên chiêu viết tắt 2 dòng, số phím 1–4 ở góc, lớp phủ tối theo tỉ lệ hồi chiêu còn lại + số giây; thiếu MP → viền xám. Chiêu chưa lĩnh ngộ: ô trống ghi "Mở ở tầng N" (từ `mo_level`). Bấm chuột vào ô = tung chiêu như phím.
- Thanh linh lực (MP) màu lam 200×10 px ngay trên thanh chiêu, số `Mp/MpMax`.
- Chưa có phái: không vẽ thanh chiêu.
- Gói `NOTICE` (`NoticeMsg`, hiện client chưa xử lý): thêm case trong WorldView; hiện dòng chữ giữa-trên màn 2,5 giây (tối đa 3 dòng xếp chồng). Chữ = `ClientData.Text(TextId)`; nếu text.csv không có khóa đó thì hiện nguyên `TextId` (server đang gửi sẵn câu "Lĩnh ngộ <tên chiêu>").

## 7. Bàn tuyển đệ tử – `Client/Ui/SectGui.cs` (IMGUI tạm)
- Hiện nút "Bàn tuyển đệ tử" khi: chưa có phái và đang ở `MAP_002` (TU_QUYET: bàn đặt ở M4, giờ mở theo map). Ở map khác mà chưa có phái: dòng nhắc nhỏ "Đến Hằng Nhạc Trấn để bái nhập tông môn".
- Bấm → khung giữa màn 3 cột (Kim / Hỏa / Thủy), viền màu hệ (Kim #E8E4D0, Hỏa #FF6A2A, Thủy #62C6FF). Mỗi cột: tên phái, hệ, kiểu đánh (CAN = cận chiến, XA = đánh xa), vũ khí, 4 chiêu A01–A04 (tên + mô tả ngắn 1 dòng), nút "Xem chiêu mẫu", nút "Bái nhập".
- "Xem chiêu mẫu" (D2: chọn phái có diễn chiêu mẫu): phát lần lượt VFX A01→A04 của phái đó (gọi SkillVfx như một CAST_START giả, caster = chính mình, mục tiêu = điểm cách 2 ô trước mặt), mỗi chiêu cách 1 giây, chỉ phía client, không gửi server.
- "Bái nhập" → hỏi lại 1 lần "Bái nhập <tên phái>? Không đổi được." (Đồng ý / Thôi) → gửi `SECT_CHOOSE`; OK → đóng khung, hiện banner giữa màn 2 giây "Đã bái nhập <tên phái>" + vòng sáng màu hệ quanh chân (dùng LevelUpGlow nếu cho đổi màu được, không thì hạt màu hệ). Lỗi → chữ lỗi trong khung.

## 8. Phạm vi file
Được sửa: `ClientData.cs`, `WorldView.cs`, `AttackInput.cs` (chỉ thêm property / hàm nhỏ), `EntityAvatar.cs`, `HealthBarView.cs`, `DevLoginGui.cs` (gọi Draw), `CombatFeedback.cs` (chỉ thêm overload nếu cần), `tools/chep_du_lieu_client.py`. Tạo mới trong `Client/Skill/`, `Client/Ui/`, `Client/Data/`. Không sửa `Shared/`, `server/`, `.meta`, scene, prefab. Liệt kê file đã đổi khi xong.
