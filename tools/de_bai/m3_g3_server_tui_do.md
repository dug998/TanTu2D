# Việc M3-G3: server túi đồ, trang bị, dùng đan, shop NPC, linh thạch, lưu DB + test

Đã có (KHÔNG sửa logic, chỉ dùng): `Assets/_MainProject/Scripts/Shared/Item/*` (namespace `Game.Shared.Item`: ItemRow, EquipTables, EquipGenerator, EquipStats, EquipBonus, Inventory, ItemInstance, CurrencyRules, DropRoller, EnhanceRules…), gói tin `Shared/Net/Messages/` (InvFull, InvDelta, ItemView, ItemUseReq/Ok, ItemEquipReq, ItemUnequipReq, ShopOpenReq, ShopList, ShopEntry, ShopBuyReq/Ok, NpcSellReq/Ok, CurrencyUpdate…), `Op`, `ErrorCode`.
Thiết kế: `docs/gdd/04_vat_pham.md` §1, §2.1, §11, §12.1; `docs/gdd/05_tien_te_shop.md` §1, §3.1, §3.8 (chỉ bán cho NPC, chưa làm mua lại), §6.
Mẫu code server: `Data/SkillData.cs` (nạp bảng từ MySQL), `World/PlayerSkills.cs`, `World/GameWorld.cs` (`SectChoose`, `Cast`), `Net/SessionHandler.cs` (dispatch), `Db/PlayerStore.cs` (load/save, `ClearSkills`), `Gm/GmCommandHandler.cs`, test `server/Game.Tests/SkillServerTests.cs`.
Luật code: như các file mẫu (C# thuần .NET 8, `ServerLog`, không `using` thừa, không local function, một public type một file, `_camelCase`, không dead code). Số liệu lấy từ bảng DB (sinh từ CSV), không hard-code số có trong CSV.

## 1. SQL – tạo `server/sql/04_player_vat_pham.sql` (chạy sau 03; mẫu `02_player_canh_gioi.sql`)
- `ALTER TABLE player_item DROP FOREIGN KEY player_item_ibfk_2;` (trang bị sinh động `EQ_T*_PHAM*` không có dòng trong `item`, file 04 v10.1).
- `ALTER TABLE player_item ADD COLUMN eq_o VARCHAR(4) NULL AFTER item_id, ADD COLUMN bac TINYINT NOT NULL DEFAULT 0 AFTER eq_o, ADD COLUMN pham TINYINT NOT NULL DEFAULT 0 AFTER bac, ADD COLUMN tich_luy_bp INT NOT NULL DEFAULT 0 AFTER cuong_hoa;`
- `ALTER TABLE player ADD COLUMN tui_o INT NOT NULL DEFAULT 30 AFTER kiep_that_bai;`
- `CREATE TABLE player_shop_limit (player_id BIGINT NOT NULL, shop_id VARCHAR(64) NOT NULL, item_id VARCHAR(64) NOT NULL, ky BIGINT NOT NULL, da_mua INT NOT NULL, PRIMARY KEY (player_id, shop_id, item_id), FOREIGN KEY (player_id) REFERENCES player(player_id)) ENGINE=InnoDB;` (`ky` = DayKey hoặc WeekKey lúc mua; khác kỳ hiện tại thì coi da_mua = 0).
`dong_phu` lưu JSON mảng `[{"id":"CRIT","v":120,"e":0}, ...]` (System.Text.Json).

## 2. `Data/ItemData.cs` (mẫu SkillData) + gắn vào `StaticData.Items`
Nạp: `item` (→ ItemRow), `equip_base`, `dong_phu` (o_ra tách `;`), `dong_phu_luat` (khóa `so_dong_theo_pham`), `do_tinh_luat`, `cuong_hoa`, `cuong_hoa_bac`, `drop_pool` (nhóm theo pool_id), `drop_map` (khóa map_id + loai_quai), `shop` (nhóm theo shop_id, giữ thứ tự), `item_effect` (effects tách `;`), `currency.toi_da` của CUR_LT / CUR_LT_KHOA, `npc` (npc_id, map_id, x, y, chuc_nang, shop_id, _ten). Dựng `EquipTables`. Hàm tra: `TryGetItem`, `TryGetItemEffect`, `ShopRows(shopId)`, `DropRows(poolId)`, `TryGetDropPool(mapId, loaiQuai)`, `NpcsOf(mapId)`, `LtMax`, `LtKhoaMax`, `Tables`. Tên cột xem `docs/gdd/sql/schema.sql`. Effect của thuốc (`EF_PIL_*`) đã nằm trong bảng `effect` – tra qua `data.Skills.TryGetEffect` (nếu SkillData chưa nạp mọi dòng effect thì sửa cho nạp đủ).
Toạ độ NPC: CSV ô → thế giới giống `AddRespawnPoint` / chỗ dùng nó trong `MapInstance`.

## 3. `PlayerEntity` thêm
`Inventory Bag; long Lt; long LtKhoa; bool ItemsDirty; Dictionary<string,long> ItemGroupReadyMs` (nhóm hồi chiêu thuốc)`; Dictionary<string,(long ky,int daMua)> ShopBought` (khóa `shopId|itemId`)`; EquipBonus Equip` (cộng dồn đang mặc). `ToView()` điền `WeaponEnhance`, `WeaponPham` từ món ở ô VK.

## 4. `PlayerStore`
- Load khi vào game: `player.tui_o`, mọi `player_item` (vi_tri TUI/MAC; KHO bỏ qua), `player_currency` CUR_LT, CUR_LT_KHOA.
- `ItemUidSource` (class mới, thread-safe `Interlocked`): khởi tạo từ `SELECT COALESCE(MAX(item_uid),0) FROM player_item` lúc server bật; server tự cấp uid và INSERT kèm `item_uid`.
- Lưu khi `ItemsDirty` (cùng vòng lưu định kỳ / thoát game như `SkillsDirty`): trong 1 transaction `DELETE FROM player_item WHERE player_id=@p AND vi_tri IN ('TUI','MAC')` rồi INSERT lại toàn bộ; upsert 2 dòng `player_currency`; `UPDATE player SET tui_o`. Thêm `hp`, `mp` vào `PlayerSave` và câu UPDATE player (TU_QUYET 13/12 hẹn lưu HP/MP ở M3); vào game nếu hp ≤ 0 thì đầy như cũ.
- `player_shop_limit`: load cùng lúc vào game, upsert khi mua hàng có giới hạn.

## 5. Chỉ số
`PlayerProgress.ApplyLevelStats`: sau bị động, `player.Equip = EquipStats.Sum(data.Items.Tables, player.Bag.Equipped())` rồi `EquipStats.ApplyTo(player.Equip, stats)`. Gọi lại ApplyLevelStats sau mỗi lần mặc / tháo / cường hóa, gửi `MpUpdate` và broadcast `EntitySpawn` (như chỗ lên cấp) để thanh máu và vũ khí người khác thấy đổi. MOVE/CDR/HEAL_UP/TU_VI/DROP chưa áp (ghi chú `// M3: áp ở bước sau` KHÔNG viết – chỉ bỏ qua; Claude ghi TU_QUYET).

## 6. Luồng (`GameWorld` + `SessionHandler`, mọi lỗi trả `ErrorCode` như các handler cũ)
- Vào game: sau PlayerInfo gửi `InvFull` (Capacity, Lt, LtKhoa, mọi món) – client cần để hiện túi.
- Mọi thay đổi túi gửi `InvDelta` chỉ những món đổi / bị gỡ; đổi tiền gửi `CurrencyUpdate`; đặt `ItemsDirty = true`.
- `ITEM_EQUIP(uid)`: món trong túi, là trang bị; `CANH_GIOI_THAP` nếu `player.RealmIndex < Bac` (bậc T dùng từ cảnh giới T, file 04 §2.2); đang chết / đang độ kiếp → `DANG_CHET` / `KIEP_DANG_DIEN`. `Inventory.Equip`. Trả `ITEM_EQUIP_OK` (EmptyMessage) + InvDelta.
- `ITEM_UNEQUIP(slot)`: `TUI_DAY` nếu đầy.
- `ITEM_USE(uid, qty)`: qty kẹp [1, số đang có], thuốc dùng 1 mỗi lần. Kiểm `CanhGioiYc`. Có `item_effect` → hồi chiêu nhóm (`DANG_HOI_CHIEU`), chạy từng effect theo `effect.loai`: `HEAL_FLAT` (hồi HP, broadcast `Damage` kiểu Hoi như chỗ lên cấp), `HEAL_MP_FLAT` (hồi linh lực, gửi MpUpdate); loại khác → bỏ qua. Không có item_effect: `ITM_MORONG_TUI` → +6 ô tới 120 (`DA_TOI_DA`), còn lại `KHONG_DUNG_DUOC` (G4 sẽ thêm Hoàn Hồn Phù). Mỗi loại một hàm/handler riêng, không if-else dài theo item_id. Trả `ItemUseOk`.
- `SHOP_OPEN(shopId)`: phải đứng trong 3 ô của một NPC cùng map có `chuc_nang` chứa `SHOP` hoặc `UPGRADE` và `shop_id` = shopId (`XA_NPC`). Trả `ShopList`: chỉ dòng `tien_te = CUR_LT` (tiền khác chưa có ở lớp 1), `Remain` = giới hạn còn lại (−1 nếu KHONG).
- `SHOP_BUY`: như trên + `ExpectedPrice` khác giá → `GIA_DOI`; `CanhGioiYc` > cảnh giới → `CANH_GIOI_THAP`; hết lượt NGAY/TUAN/TAI_KHOAN → `HET_GIOI_HAN`; `TUI_DAY`; tiền: `CurrencyRules.TrySpendLinhThach` (khóa trước) → `THIEU_TIEN`. Trả `ShopBuyOk`.
- `NPC_SELL(uids)`: đứng gần NPC có SHOP (`XA_NPC`); món đang mặc / `ban_npc = 0` → `KHONG_BAN_DUOC` (bỏ qua cả lệnh, không bán dở). Giá trang bị sinh động: `ban_npc` không có dòng → `10 × (Bac+1) × (Pham+1) × (100+Enhance×10)/100` LT (tự quyết, Claude ghi TU_QUYET). Tiền vào CUR_LT (thường), chặn `LtMax`. Trả `NpcSellOk`.
- Log `ServerLog.Info` mỗi lần mua, bán, dùng đan, đổi tiền (file 05 §8).

## 7. Hàm dùng chung cho G4 (đặt trong `World/PlayerItems.cs`, static, mẫu PlayerSkills)
`bool GiveItem(StaticData data, PlayerEntity p, string itemId, int qty, string source)` – nhận `EQ_T<b>_PHAM<p>` (sinh bằng EquipGenerator, uid từ ItemUidSource) hoặc item thường (stack theo `stack_max`); túi đầy → false. `bool TakeItem(data, p, itemId, qty, string reason)`. `void GiveLinhThach(data, p, long free, long locked, string source)`. Tất cả tự gửi InvDelta / CurrencyUpdate và log.

## 8. GM (`GmCommandHandler`, mẫu `/mp`)
`/give <tên> <item_id> [sl]` (item_id có thể là `EQ_T1_PHAM3`; thêm hậu tố `_VK` v.v. để chọn ô: `EQ_T1_PHAM3_VK`), `/lt <tên> <số>` (cộng linh thạch thường). Thêm vào danh sách trợ giúp nếu có.

## 9. Test – `server/Game.Tests/ItemServerTests.cs` (mẫu SkillServerTests, StaticData dựng tay, không DB)
Ít nhất 8 ca: mặc đồ cộng Công vào Stats; mặc đồ bậc cao hơn cảnh giới bị từ chối; tháo khi túi đầy bị từ chối; dùng PIL_HP_1 hồi đúng 300 và lần 2 trong 10 giây bị `DANG_HOI_CHIEU`; mua shop trừ linh thạch khóa trước; mua quá giới hạn ngày bị `HET_GIOI_HAN`; giá đổi `GIA_DOI`; bán NPC cộng tiền và gỡ món; GiveItem EQ sinh món có độ tinh 90–100.

Không sửa client Unity (`Assets/_MainProject/Scripts/Client/**`) và `Shared/Item/*`. Không tạo `.meta`. Kiểm: `D:/dotnet8/dotnet.exe test server/Game.Tests --artifacts-path C:/Users/Admin/AppData/Local/Temp/claude/s/693936199066/scratchpad/art` phải pass hết (server đang chạy nên phải dùng `--artifacts-path`).
