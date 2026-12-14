# Việc M3-G1: bộ máy vật phẩm (C# thuần, Game.Shared) + test

Thiết kế: `docs/gdd/04_vat_pham.md` §1.1, §1.3, §2.1–2.5, §3.1–3.3, §12.1; `docs/gdd/05_tien_te_shop.md` §1, §3, §6; `docs/gdd/25_cau_hinh_server.md` (drop_pool, mỗi dòng quay độc lập; `EQ_T<bậc>_PHAM<phẩm>` là lệnh sinh trang bị); `docs/gdd/06_map_quai_boss.md` §6.4.
Dữ liệu: `docs/gdd/data/item.csv`, `equip_base.csv`, `dong_phu.csv`, `dong_phu_luat.csv`, `do_tinh_luat.csv`, `cuong_hoa.csv`, `cuong_hoa_bac.csv`, `drop_pool.csv`, `drop_map.csv`, `shop.csv`, `item_effect.csv`, `currency.csv`.
Mẫu phong cách: `Assets/_MainProject/Scripts/Shared/Skill/*.cs`, `Shared/Kiep/*.cs`. Ngẫu nhiên: `Game.Shared.Random.IRandom` (`NextInt(minIncl, maxExcl)`). Chỉ số: `Game.Shared.Combat.StatBlock`, `Element`, `ElementRules`.

Tạo thư mục `Assets/_MainProject/Scripts/Shared/Item/`, namespace `Game.Shared.Item`. Mỗi public type 1 file, tên file = tên type. Không UnityEngine, không LINQ, không static mutable, không local function, không `using` thừa. Field private `_camelCase`. Comment XML ngắn tiếng Việt. Server tự nạp CSV vào các kiểu dưới (bạn KHÔNG viết code đọc CSV/DB).

## 1. Kiểu dòng CSV (class, property `{ get; set; }`; ô trống = 0 / null)
- `ItemRow`: `string Id; string Ten; string Loai; int Pham; int CanhGioiYc; string PhaiYc; int StackMax; string Khoa; long BanNpc; bool VutDuoc; string KieuHan; string Icon`.
- `EquipBaseRow`: `int Bac; int LevelThamChieu; string O; string TenO; string ChiSo` (atk/hp/df/mp/hit/eva)`; long GiaTriPhamTrang`.
- `SubStatRow` (dong_phu): `string Id; string Ten; string[] ORa; int MaxBac1; int MaxBac7; string DonVi` (PCT_BP/DIEM)`; bool ChiPve`.
- `EnhanceRow` (cuong_hoa): `int Muc; int TiLeBp; int DaCap; int CucPhamLinhThach; long PhiXBacCong1; string ThatBai` (""/GIU/TUT_1/VE_12)`; int TongTangChiSoPct`.
- `EnhanceTierRow` (cuong_hoa_bac): `int Bac; int HeSoPhiX10`.
- `QualityWeightRow` (do_tinh_luat): `int DoTinh; int TrongSo; string Nhan`.
- `DropRow` (drop_pool): `string PoolId; string ItemId; int TiLeBp; int SlMin; int SlMax; string DieuKien`.
- `ShopRow`: `string ShopId; string ItemId; long Gia; string TienTe; int CanhGioiYc; string GioiHan` (KHONG/NGAY/TUAN/TAI_KHOAN)`; int SoLuongGioiHan`.
- `ItemEffectRow`: `string ItemId; string[] Effects; int HoiChieuMs; string NhomHoiChieu`.

## 2. Hằng và mã
- `EquipSlots` (static): mảng `All` theo thứ tự ô 0..9 = `VK, MU, AO, QU, GI, HU, DA, DC, NH, NB` (file 04 §2.1); `int IndexOf(string o)` (−1 nếu lạ); `bool IsValid(string o)`.
- `ItemQuality` (static): `int PhamCoefBp(int pham)` = 10000/11000/12000/13500/15000 cho phẩm 0–4 (file 04 §2.3; ngoài khoảng → kẹp); `int SubStatCount(string soDongTheoPham, int pham)` đọc chuỗi `"PHAM:0;PHAP:1;LINH:2;BAO:3;TIEN:4"` (khóa `so_dong_theo_pham` của dong_phu_luat), phần tử thứ `pham` theo thứ tự xuất hiện; `const int HoanMy = 100`.
- `EquipCode` (static): `bool TryParse(string itemId, out int bac, out int pham)` cho `EQ_T<bậc>_PHAM<phẩm>` (bậc 0–7, phẩm 0–4); `string Make(int bac, int pham)`.
- `SpecialLines` (static, đồ Tiên §2.5): mảng 5 id `TIEN_THIEN_PHAT, TIEN_BAT_DONG, TIEN_HUYET_MA, TIEN_NGU_HANH, TIEN_TRUONG_THANH` (chỉ sinh và hiển thị; hiệu ứng làm sau).

## 3. `ItemInstance` (class, một món trong túi / đang mặc)
`long Uid; string ItemId; int Qty; ItemLocation Loc` (enum byte `Tui=0, Mac=1`)`; int Slot` (ô túi 0..cap−1; nếu Mac thì = chỉ số EquipSlots)`; bool Locked` (khóa giao dịch)`; ` và phần trang bị (chỉ khi `IsEquip`): `string EqSlot` (VK…)`; int Bac; int Pham; int Quality` (độ tinh 90–100)`; int Enhance; int EnhanceAccumBp` (tích lũy cường hóa ở mức hiện tại)`; List<SubStat> Subs`. Property `bool IsEquip => !string.IsNullOrEmpty(EqSlot)`. `ItemInstance Clone()` sâu.
`SubStat` (struct): `string Id; int Value; byte Elem` (chỉ dùng cho ELEM_RES: 1..5 theo `Element`, khác = 0).

## 4. `EquipTables` (class giữ bảng tra, nạp sẵn từ server/test)
Constructor nhận `IList<EquipBaseRow>, IList<SubStatRow>, IList<QualityWeightRow>, IList<EnhanceRow>, IList<EnhanceTierRow>, string soDongTheoPham`. Phương thức: `bool TryGetEnhance(int muc, out EnhanceRow)`, `int FeeCoefX10(int bac)` (không có dòng → 10), `IReadOnlyList<SubStatRow> SubStatsFor(string o)`, `void MainBase(int bac, string o, List<KeyValuePair<string,long>> output)` (các dòng equip_base khớp bậc + ô, giữ thứ tự CSV), `int MaxBac => bậc lớn nhất có trong equip_base`.

## 5. `EquipGenerator` (static)
`ItemInstance Generate(EquipTables t, IRandom rng, int bac, int pham, string fixedSlot)`:
- Ô: `fixedSlot` nếu hợp lệ, không thì đều nhau trong 10 ô.
- Độ tinh: rút theo trọng số `do_tinh_luat` (tổng trọng số bất kỳ).
- Dòng phụ: số dòng = `SubStatCount`; rút không trùng `Id` từ các dòng có ô này trong `ORa` (hết dòng thì dừng sớm). Giá trị = `MaxAtBac(row, bac) × NextInt(4000, 10001) / 10000`, tối thiểu 1. `MaxAtBac`: bậc ≤ 1 → MaxBac1; bậc ≥ 7 → MaxBac7; giữa nội suy tuyến tính `MaxBac1 + (MaxBac7 − MaxBac1) × (bac − 1) / 6` (long, chia nguyên). Dòng `ELEM_RES` rút thêm `Elem` 1..5.
- Phẩm 4 thêm 1 dòng đặc biệt: `SubStat { Id = một trong SpecialLines, Value = 0 }` (thêm SAU các dòng phụ).
- Trả `ItemInstance` với `ItemId = EquipCode.Make(bac, pham)`, `Qty = 1`, `Enhance = 0`, `Uid = 0` (server gán).
Kèm `public static int MaxAtBac(SubStatRow row, int bac)`.

## 6. `EquipStats` (static)
- `long MainValue(long goc, int pham, int quality, int enhancePct)` = `goc × PhamCoefBp/10000 × quality/100 × (100 + enhancePct)/100`, tính tuần tự bằng long, làm tròn xuống, tối thiểu 1 nếu goc > 0.
- `void MainStats(EquipTables t, ItemInstance item, List<KeyValuePair<string,long>> output)`: với mỗi dòng `MainBase(item.Bac, item.EqSlot)`, giá trị = `MainValue(...)`, `enhancePct` = `TongTangChiSoPct` của mức `item.Enhance` (0 nếu chưa cường hóa).
- `EquipBonus Sum(EquipTables t, IEnumerable<ItemInstance> equipped)`: cộng mọi chỉ số chính (flat) và dòng phụ của các món `Loc == Mac`.
`EquipBonus` (class): flat `long Atk, Hp, Def, Mp, Hit, Eva, ElemAtk; long[] ElemRes` (5 phần tử), bp `int AtkPct, HpPct, DefPct, Crit, CritDmg, CritRes, Pen, Lifesteal, DmgUp, DmgDown, Move, Cdr, HealUp, TuVi, Drop`. Map dòng phụ: ATK_PCT→AtkPct, HP_PCT→HpPct, DEF_PCT→DefPct, CRIT→Crit, CRIT_DMG→CritDmg, CRIT_RES→CritRes, PEN→Pen, LIFESTEAL→Lifesteal, ELEM_ATK→ElemAtk, ELEM_RES→ElemRes[Elem−1], DMG_UP, DMG_RED→DmgDown, MOVE, CDR, HEAL_UP, TU_VI, DROP. Chỉ số chính: atk/hp/df/mp/hit/eva → Atk/Hp/Def/Mp/Hit/Eva. Id lạ (kể cả TIEN_*) bỏ qua.
- `void ApplyTo(EquipBonus b, StatBlock s)`: cộng flat vào s, rồi `s.Atk += s.Atk × AtkPct / 10000` (tương tự Hp, Def), cộng Crit/CritDmg/CritRes/Pen/Lifesteal/DmgUp/DmgDown vào các bp tương ứng của StatBlock, ElemAtk, ElemRes.

## 7. `EnhanceRules` (static)
- `const int MaxLevel = 16; const int AccumStepBp = 200; const int AccumMaxBp = 2000; const int GateLevel = 8`.
- `bool IsUnlocked(int targetLevel, int realmIndex, int tangTrongCanhGioi)`: mức ≤ 8 luôn mở; > 8 cần cảnh giới > 2, hoặc cảnh giới == 2 và tầng ≥ 5 (Trúc Cơ 5, file 04 §3.1). (Cảnh giới đánh số như `LevelStats.RealmIndex`: 0 Phàm nhân, 1 Ngưng Khí, 2 Trúc Cơ.)
- `long Fee(EquipTables t, EnhanceRow row, int bac)` = `PhiXBacCong1 × FeeCoefX10(bac) / 10`.
- `string StoneId(EnhanceRow row)` = `"STN_CH_" + DaCap.ToString("00")`.
- `int FinalRateBp(EnhanceRow row, int accumBp, int bonusBp)` = min(10000, TiLeBp + accumBp + bonusBp).
- `EnhanceOutcome Roll(IRandom rng, EnhanceRow row, int currentLevel, int accumBp, int bonusBp)`: `roll = NextInt(0, 10000)`; thành công nếu `roll < FinalRateBp` → `NewLevel = currentLevel + 1`, `NewAccumBp = 0`. Thất bại: GIU/"" → giữ mức; TUT_1 → mức − 1; VE_12 → 12; `NewAccumBp = min(AccumMax, accumBp + AccumStep)`, nếu mức đổi thì accum về 0. `EnhanceOutcome` struct: `bool Success; int NewLevel; int NewAccumBp; int RateBp`.

## 8. `DropRoller` (static)
`void Roll(IRandom rng, IList<DropRow> rows, int dropBonusBp, List<KeyValuePair<string,int>> output)`: mỗi dòng quay độc lập; bỏ dòng có `DieuKien` khác rỗng (sự kiện chưa làm); tỉ lệ = `TiLeBp × (10000 + min(dropBonusBp, 5000)) / 10000` (×1,5 tối đa, file 06 §6.4); trúng nếu `NextInt(0,10000) < tỉ lệ`; số lượng `NextInt(SlMin, SlMax+1)` (SlMax < SlMin coi = SlMin; ≤ 0 coi 1).
`long RollLinhThach(IRandom rng, long ltTb)`: `ltTb × NextInt(70, 131) / 100`, tối thiểu 0 (±30%, file 06 §6.1). `void SplitLocked(long total, out long free, out long locked)`: free = total × 40 / 100, locked = phần còn lại (file 05 §2, tỉ lệ 40:60 – lớp 1 dùng chung).

## 9. `Inventory` (class, túi một nhân vật; không biết DB / mạng)
- `Inventory(int capacity)`; `int Capacity`; `IReadOnlyList<ItemInstance> Items` (cả túi lẫn đang mặc).
- `ItemInstance Find(long uid)`, `ItemInstance EquippedAt(string eqSlot)`, `int FreeSlots`, `int CountOf(string itemId)` (chỉ trong túi), `int FirstFreeSlot()` (−1 nếu đầy).
- `bool CanAdd(string itemId, int qty, int stackMax)`: tính chồng vào các ô cùng `ItemId` chưa đầy (không phải trang bị) rồi ô trống.
- `void AddStack(string itemId, int qty, int stackMax, Func<long> nextUid, List<ItemInstance> changed)`: chồng trước, rồi tạo ô mới với `nextUid()`; mỗi món mới / đổi số lượng đưa vào `changed`. Gọi khi đã `CanAdd`.
- `bool AddInstance(ItemInstance item, List<ItemInstance> changed)`: đặt vào ô trống đầu tiên (Loc = Tui), false nếu đầy.
- `bool Consume(string itemId, int qty, List<ItemInstance> changed, List<long> removed)`: chỉ khi đủ; trừ từ ô có số nhỏ nhất trước; ô về 0 thì gỡ và thêm uid vào `removed`.
- `bool RemoveQty(long uid, int qty, List<ItemInstance> changed, List<long> removed)`.
- `bool Equip(long uid, out ItemInstance unequipped)`: món ở túi, IsEquip; nếu ô đó đang có đồ thì đổi chỗ (đồ cũ về đúng ô túi của món mới). Món mới: Loc = Mac, Slot = IndexOf(EqSlot).
- `bool Unequip(string eqSlot, out ItemInstance item)`: cần ô túi trống, false nếu đầy hoặc ô không có đồ.
- `IEnumerable<ItemInstance> Equipped()`.

## 10. `CurrencyRules` (static)
- `bool TrySpendLinhThach(ref long free, ref long locked, long cost)`: trừ khóa trước, thiếu mới trừ thường; không đủ tổng → false, không đổi gì (file 05 §1).
- `long AddCapped(long current, long amount, long max)` (max ≤ 0 = không giới hạn; không âm).
- `long DayKey(long unixMs)` = (unixMs + 7 giờ) / 1 ngày (0h UTC+7, file 05 §6); `long WeekKey(long unixMs)`: tuần bắt đầu thứ Hai 0h UTC+7.

## 11. Test – `server/Game.Tests/ItemTests.cs` (dùng `XorShiftRandom` seed cố định, bảng dựng tay trong test, KHÔNG đọc CSV)
Ít nhất 16 ca: EquipCode parse đúng/sai; Generate phẩm 0 không dòng phụ, phẩm 3 đủ 3 dòng không trùng và chỉ thuộc ô; giá trị dòng trong [40%,100%] của max; MaxAtBac bậc 0/1/4/7; ELEM_RES có Elem 1..5; phẩm 4 có dòng TIEN_*; độ tinh luôn 90–100 và ra 100 với trọng số chỉ có 100; MainValue (ví dụ goc 40, phẩm 1, độ tinh 95, +8 → 40×1.1=44 → ×0.95=41 → ×1.36=55); Sum + ApplyTo (Công% nhân sau khi cộng flat); Roll thành công / GIU / TUT_1 / VE_12 và tích lũy +200 tới trần 2000; FinalRate kẹp 10000; IsUnlocked mức 8/9 ở Trúc Cơ 4/5; Fee với hệ số bậc 3 (×14/10); DropRoller tỉ lệ 10000 luôn trúng, 0 không trúng, bỏ dòng có DieuKien; Inventory chồng, đầy, Consume nhiều ô, Equip đổi chỗ, Unequip khi đầy; TrySpendLinhThach khóa trước + thiếu; DayKey đổi ngày đúng 17:00 UTC.

Chỉ tạo file trong `Assets/_MainProject/Scripts/Shared/Item/` và `server/Game.Tests/ItemTests.cs`. Không sửa file khác, không tạo `.meta`. Kiểm biên dịch: `D:/dotnet8/dotnet.exe build server/Game.Tests` (nếu bị khóa DLL thì thêm `--artifacts-path C:/Users/Admin/AppData/Local/Temp/claude/s/693936199066/scratchpad/art`).
