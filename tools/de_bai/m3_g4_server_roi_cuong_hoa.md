# Việc M3-G4: server đồ rơi + nhặt, cường hóa, đan độ kiếp / phá chướng, Hoàn Hồn Phù, báo Hoàn Mỹ + test

Đã có (dùng, không sửa logic): `Shared/Item/*` (DropRoller, EnhanceRules, EquipTables, ItemInstance…), gói tin `LootSpawn`, `LootDespawn`, `GroundItem`, `LootPickReq`, `EnhanceReq`, `EnhanceOk`, `NoticeKind.TheGioi`, `ErrorCode`. Từ G3: `Data/ItemData.cs` (`StaticData.Items`), `World/PlayerItems.cs` (`GiveItem`, `TakeItem`, `GiveLinhThach`), `PlayerEntity.Bag/Lt/LtKhoa/ItemsDirty`, `ItemUidSource`.
Thiết kế: `docs/gdd/06_map_quai_boss.md` §6.1, §6.4 (đồ trên đất 60 giây, 15 giây đầu chỉ người hạ nhặt); `docs/gdd/04_vat_pham.md` §3.1–3.3, §3.7, §11, §12; `docs/gdd/02_canh_gioi.md` (đan độ kiếp, Phá Chướng Đan); `docs/gdd/GOI_LOP1/CAM_GIAC_LOP1.md` A7, D7.
Mẫu: `World/MapInstance.cs` (chết quái, cộng tu vi, Broadcast), `World/SkillZone.cs` + `TickZones` (vật thể có hạn trên map), `World/PlayerProgress.cs` (phá chướng), `World/KiepFlow.cs` (độ kiếp), `World/GameWorld.cs` (Revive), test `server/Game.Tests/SkillFlowTests.cs`, `KiepFlowTests` nếu có.
Luật code như G3 (C# .NET 8 thuần, ServerLog, một handler mỗi loại, không hard-code số có trong CSV).

## 1. Đồ rơi (`World/LootDrop.cs` class đồ trên đất + `World/LootFlow.cs` static, gắn vào MapInstance)
- Quái chết vì người chơi P (người gây đòn kết liễu như chỗ cộng tu vi hiện có):
  - Pool = `data.Items.TryGetDropPool(map.Id, loaiQuai)`; `loaiQuai` lấy từ hạng quái: thêm `string Rank` vào MobDef/MobEntity mặc định `"THUONG"` (map `TINH_ANH`→`TINHANH`, `THU_LINH`→`THULINH` khi sau này có). Không có pool → chỉ rơi linh thạch.
  - `DropRoller.Roll(rng, rows, dropBonusBp: P.Equip.Drop, output)` dùng RNG của map/world có sẵn (không `new Random()`).
  - Linh thạch: `RollLinhThach(rng, mob.lt_tb)` (thêm `LtTb` vào MobDef, cột `lt_tb`) → `SplitLocked` → cộng thẳng cho P bằng `GiveLinhThach` (không nằm đất; client hiện số bay vàng qua CurrencyUpdate).
  - Mỗi món tạo `LootDrop`: `GroundId` tăng dần trong map, `ItemId`, `Qty`, nếu `EQ_T*` thì sinh `ItemInstance` ngay lúc rơi (để biết Pham/Quality hiện cột sáng), vị trí = chỗ quái chết + lệch ngẫu nhiên ≤ 0,8 ô (kẹp trong ô không Solid), `OwnerId = P.Id`, `OwnerUntilMs = now + 15000`, `ExpireMs = now + 60000`. Hai số 15000 / 60000 đặt hằng có tên trong LootFlow, ghi `// file 06 §6.4`.
  - Broadcast `LootSpawn { SourceId = mob.Id, FromX/FromY = chỗ chết, Items }` cho cả map. Người vào map sau: gửi `LootSpawn` (SourceId 0) cho mọi đồ đang nằm.
- Tick map: hết `ExpireMs` → gỡ, broadcast `LootDespawn { PickerId = 0 }`.
- `LOOT_PICK(groundId)`: không có → `KHONG_CO_VAT_PHAM`; xa hơn 2 ô → `XA_VAT_PHAM`; còn khóa và không phải chủ → `CHUA_DUOC_NHAT`; `GiveItem` (với trang bị đã sinh dùng `Inventory.AddInstance` + uid mới) thất bại → `TUI_DAY` (đồ giữ trên đất). Thành công: gỡ, broadcast `LootDespawn { PickerId = P.Id }`, trả `LOOT_PICK_OK` (EmptyMessage).
- **D7 Hoàn Mỹ:** khi người chơi nhận trang bị `Quality == ItemQuality.HoanMy` (nhặt, GM give, mọi nguồn – đặt trong GiveItem/AddInstance dùng chung), gửi `Notice` kiểu `NoticeKind.TheGioi` tới **mọi người chơi online**: `"[Thế giới] {tên} nhận được {tên đồ} Hoàn Mỹ!"`. Tên đồ: `EquipNames.Display(bac, eqSlot)` (xem mục 4).

## 2. Cường hóa – `World/EnhanceFlow.cs` + `ENHANCE(uid, charms)`
- Phải đứng trong 3 ô của NPC có `chuc_nang` chứa `UPGRADE` (`XA_NPC`), món trong túi hoặc đang mặc, là trang bị.
- Mức đích = Enhance + 1; > `EnhanceRules.MaxLevel` → `DA_TOI_DA`; `!IsUnlocked(đích, RealmIndex, tầng)` → `CHUA_MO` (tầng trong cảnh giới lấy từ LevelStats như chỗ PlayerProgress dùng).
- Cần 1 `StoneId(row)` + `CucPhamLinhThach` × `MAT_CUCPHAM_LT` → `THIEU_DA`; phí `Fee` → `THIEU_TIEN` (trừ khóa trước). Thiếu gì không trừ gì.
- `Charms` chưa dùng: bùa chưa có trong `item.csv` (Claude ghi TU_QUYET); có phần tử → bỏ qua.
- Trừ đá + phí, `Roll(rng, row, Enhance, EnhanceAccumBp, 0)`, cập nhật món; nếu đang mặc → ApplyLevelStats + broadcast EntitySpawn (vũ khí phát sáng). Khóa bấm liên tục: lần trước < 500 ms → `DANG_HOI_CHIEU` (file 04 §3.7).
- Trả `EnhanceOk` + InvDelta; log đủ món, mức, tỉ lệ, kết quả (file 04 §15).

## 3. Đan và phù dùng chung túi
- **Phá chướng** (`PlayerProgress`, chỗ TU_QUYET 14/12 "chưa trừ PIL_PHACHUONG_R"): trước khi làm, cần 1 viên `pha_chuong.dan` của cảnh giới (cột đã nạp) → thiếu trả `THIEU_DAN`; trừ khi bắt đầu phá. Preview báo có đủ đan (nếu message preview có cờ đan thì điền, không có thì thôi).
- **Độ kiếp** (`KiepFlow`, chỗ `du_dan = true`): đan = cột `realm.dan_dot_pha` của cảnh giới đích (ví dụ Trúc Cơ → `PIL_TRUCCO`; nạp thêm cột này) – `KIEP_PREVIEW.du_dan` = có đủ; `KIEP_START` thiếu → `THIEU_DAN`; trừ 1 viên lúc bắt đầu.
- **Hoàn Hồn Phù** `ITM_HOISINH`: `REVIVE` kiểu "tại chỗ" (hiện trả lỗi, TU_QUYET 13/12) → nếu có phù: trừ 1, hồi sinh tại chỗ đầy HP/MP (file 04 §12); không có → `KHONG_CO_VAT_PHAM`. Dùng từ túi (ITEM_USE) khi đang chết cũng làm giống vậy (thêm handler cho item_id này ở bảng handler của G3).
- Sửa các dòng TU_QUYET tương ứng KHÔNG cần (Claude tự ghi).

## 4. `EquipNames` (thêm vào `Assets/_MainProject/Scripts/Shared/Item/EquipNames.cs`, static)
Tên bậc 0–7: `Phàm Thiết, Thanh Đồng, Hàn Thiết, Tinh Ngân, Huyền Kim, Tử Tinh, Thiên Thạch, Thái Cổ` (file 04 §2.2). `string Display(int bac, string eqSlot)` = `"{tên bậc} {tên ô}"` với tên ô: VK Kiếm khí, MU Mũ, AO Áo, QU Quần, GI Giày, HU Hộ uyển, DA Đai, DC Dây chuyền, NH Nhẫn, NB Ngọc bội. (VK theo phái làm sau.)

## 5. Test – `server/Game.Tests/LootEnhanceTests.cs`
Ít nhất 9 ca: giết quái với pool tỉ lệ 10000 → có LootSpawn và đồ trên đất; người khác nhặt trong 15 giây → `CHUA_DUOC_NHAT`, sau 15 giây nhặt được; hết 60 giây đồ biến mất; túi đầy → `TUI_DAY` và đồ còn; linh thạch chia 40/60; cường hóa +1 trừ đá + phí; thiếu đá không trừ tiền; mức 8 → 9 ở Trúc Cơ 4 bị `CHUA_MO`; thất bại mức 6 giữ mức và tích lũy +200 (RNG cố định / bảng tỉ lệ 0); Hoàn Hồn Phù hồi sinh tại chỗ và trừ 1; phá chướng thiếu đan → `THIEU_DAN`; Hoàn Mỹ gửi Notice TheGioi.

Không sửa client Unity. Không tạo `.meta`. Kiểm: `D:/dotnet8/dotnet.exe test server/Game.Tests --artifacts-path C:/Users/Admin/AppData/Local/Temp/claude/s/693936199066/scratchpad/art` pass hết.
