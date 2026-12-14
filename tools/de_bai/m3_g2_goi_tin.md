# Việc M3-G2: gói tin vật phẩm, đồ rơi, cường hóa, shop (Game.Shared) + test

Giao thức: `docs/gdd/27_giao_thuc.md` mục "Vật phẩm" và "Shop, chợ"; `docs/gdd/04_vat_pham.md` §14; `docs/gdd/05_tien_te_shop.md` §7.
Mẫu: `Assets/_MainProject/Scripts/Shared/Net/Messages/SectChooseOk.cs`, `SkillSlot.cs` (struct trong mảng), `CastStart.cs`, `PlayerInfo.cs`, `EntityView.cs`. Test mẫu: `server/Game.Tests/MessageRoundTripTests.cs` hàm `RoundTrip_SkillMessages_PreserveAllFields` (dùng `DecodeRoundTrip`).
Namespace `Game.Shared.Net.Messages`, mỗi public type 1 file, field public như mẫu, `Write`/`Read` đúng thứ tự khai báo. Mảng ghi độ dài int16 rồi từng phần tử như mẫu; null khi ghi = mảng rỗng. Mảng chuỗi / int64 ghi tương tự.

## 1. `Op.cs` – thêm nhóm hằng mới (sau `SectChoose`, trước `CultivationUpdate`)
`InvFull = "INV_FULL"`, `InvDelta = "INV_DELTA"`, `ItemUse = "ITEM_USE"`, `ItemEquip = "ITEM_EQUIP"`, `ItemUnequip = "ITEM_UNEQUIP"`, `Enhance = "ENHANCE"`, `LootSpawn = "LOOT_SPAWN"`, `LootDespawn = "LOOT_DESPAWN"`, `LootPick = "LOOT_PICK"`, `ShopOpen = "SHOP_OPEN"`, `ShopBuy = "SHOP_BUY"`, `NpcSell = "NPC_SELL"`, `CurrencyUpdate = "CURRENCY_UPDATE"`.

## 2. Kiểu mới
- `SubStatView` (struct): `string Id; int Value; byte Elem`.
- `ItemView` (class IMessage): `long Uid; string ItemId; int Qty; byte Loc` (0 túi, 1 mặc)`; short Slot; bool Locked; string EqSlot` (rỗng nếu không phải trang bị)`; byte Bac; byte Pham; byte Quality; byte Enhance; int EnhanceAccumBp; SubStatView[] Subs`.
- `InvFull` (S→C): `short Capacity; long Lt; long LtKhoa; ItemView[] Items`.
- `InvChange` (struct): `long Uid; bool Removed; ItemView Item` (khi Removed thì Item ghi như ItemView rỗng mặc định – dùng `new ItemView()` khi null).
- `InvDelta` (S→C): `InvChange[] Changes`.
- `ItemUseReq` (C→S): `long Uid; short Qty`.  `ItemUseOk` (S→C, op `ITEM_USE_OK`): `long Uid; string ItemId; int CdMs` (hồi chiêu nhóm, 0 nếu không có)`; string Text` (câu kết quả ngắn).
- `ItemEquipReq`: `long Uid`.  `ItemUnequipReq`: `string Slot`.
- `EnhanceReq` (C→S): `long Uid; string[] Charms`.
- `EnhanceOk` (S→C, op `ENHANCE_OK`): `long Uid; bool Success; byte Level; int AccumBp; int RateBp; long FeePaid`.
- `GroundItem` (struct): `long GroundId; string ItemId; int Qty; byte Pham; byte Quality; float X; float Y; long OwnerId; int OwnerRemainMs` (thời gian còn khóa cho chủ, 0 = ai cũng nhặt)`.
- `LootSpawn` (S→C, phát cả map): `long SourceId` (quái rơi, 0 = không)`; float FromX; float FromY; GroundItem[] Items`.
- `LootDespawn` (S→C): `long[] GroundIds; long PickerId` (0 = hết hạn).
- `LootPickReq` (C→S): `long GroundId`.
- `ShopOpenReq` (C→S): `string ShopId`.
- `ShopEntry` (struct): `string ItemId; long Price; string Currency; byte RealmReq; short Remain` (−1 = không giới hạn).
- `ShopList` (S→C, op `SHOP_OPEN_OK`): `string ShopId; ShopEntry[] Entries`.
- `ShopBuyReq` (C→S): `string ShopId; string ItemId; short Qty; long ExpectedPrice`.
- `ShopBuyOk` (S→C, op `SHOP_BUY_OK`): `string ItemId; short Qty; long Paid; short Remain`.
- `NpcSellReq` (C→S): `long[] Uids`.  `NpcSellOk` (S→C, op `NPC_SELL_OK`): `int Count; long Gained`.
- `CurrencyUpdate` (S→C): `long Lt; long LtKhoa`.

## 3. `EntityView.cs` – thêm vào CUỐI (sau `Flags`), cả Write và Read: `byte WeaponEnhance; byte WeaponPham` (để client vẽ vũ khí phát sáng +8, file 04 §3.5).

## 4. `ErrorCode.cs` – thêm (bỏ qua hằng đã có): `TuiDay = "TUI_DAY"`, `ThieuTien = "THIEU_TIEN"`, `ThieuDa = "THIEU_DA"`, `CanhGioiThap = "CANH_GIOI_THAP"`, `SaiPhai = "SAI_PHAI"`, `ChuaMo = "CHUA_MO"`, `KhongDungDuoc = "KHONG_DUNG_DUOC"`, `ChuaDuocNhat = "CHUA_DUOC_NHAT"`, `XaVatPham = "XA_VAT_PHAM"`, `HetGioiHan = "HET_GIOI_HAN"`, `GiaDoi = "GIA_DOI"`, `KhongBanDuoc = "KHONG_BAN_DUOC"`, `XaNpc = "XA_NPC"`, `DaToiDa = "DA_TOI_DA"`, `KhongCoVatPham = "KHONG_CO_VAT_PHAM"`, `ThieuDan = "THIEU_DAN"`.

## 5. `NoticeKind.cs` – thêm `TheGioi = 4` (kênh Thế giới: đồ Hoàn Mỹ, file CAM_GIAC D7).

## 6. Test – thêm hàm `RoundTrip_ItemMessages_PreserveAllFields` vào `MessageRoundTripTests.cs`
Round-trip đủ mọi kiểu ở mục 2 (ItemView có 2 SubStatView; InvDelta có 1 thay đổi thường + 1 Removed; LootSpawn 2 GroundItem; LootDespawn 2 id; ShopList 2 entry; NpcSellReq 3 uid; EnhanceReq 2 charm và Charms null → mảng rỗng) và EntityView có WeaponEnhance/WeaponPham (kiểm trường cũ vẫn đúng). Mỗi trường một Assert. Nếu test cũ dựng EntityView thì vẫn chạy (trường mới mặc định 0).

Chỉ sửa: `Op.cs`, `ErrorCode.cs`, `NoticeKind.cs`, `EntityView.cs`, file mới trong `Messages/`, `MessageRoundTripTests.cs`. Không tạo `.meta`. Kiểm: `D:/dotnet8/dotnet.exe test server/Game.Tests --artifacts-path C:/Users/Admin/AppData/Local/Temp/claude/s/693936199066/scratchpad/art` phải pass hết.
