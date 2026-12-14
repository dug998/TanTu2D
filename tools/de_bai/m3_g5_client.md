# Việc M3-G5: client túi đồ, trang bị, shop, cường hóa, đồ rơi (Unity, UI tạm IMGUI)

Đã có: gói tin `Shared/Net/Messages/` (InvFull, InvDelta, ItemView, SubStatView, ItemUseReq/Ok, ItemEquipReq, ItemUnequipReq, EnhanceReq/Ok, LootSpawn, LootDespawn, GroundItem, LootPickReq, ShopOpenReq, ShopList, ShopEntry, ShopBuyReq/Ok, NpcSellReq/Ok, CurrencyUpdate), `EntityView.WeaponEnhance/WeaponPham`, `NoticeKind.TheGioi`, `Shared/Item/*` (EquipTables, EquipStats, EquipGenerator.MaxAtBac, EquipNames, EquipSlots, ItemQuality, EnhanceRules).
Thiết kế: `docs/gdd/04_vat_pham.md` §1.3 (màu phẩm), §2.3–2.4 (tooltip: thanh % tối đa dòng phụ), §3.1, §3.5 (vũ khí sáng +8), §12.1; `docs/gdd/05_tien_te_shop.md` §3.1, §3.8; `docs/gdd/GOI_LOP1/CAM_GIAC_LOP1.md` A7 (quái chết tan hạt sáng, đồ rơi nảy lên, đồ phẩm cao có cột sáng), D7 (Hoàn Mỹ có thông báo kênh Thế giới); `docs/gdd/ui_lop1.md` (màn Hành trang, Cường hóa, Shop – chỉ lấy bố cục/chữ; UI thật làm ở M5).
Mẫu client: `Client/Ui/SectGui.cs`, `SkillBarGui.cs`, `NoticeQueue.cs`, `DevLoginGui.cs` (chỗ gắn GUI tạm), `Client/Skill/SkillVfx.cs` (hạt Particle + GUPool), `Client/World/WorldView.cs` (dispatch gói, `HandleDeath`), `EntityAvatar.cs`, `Client/Combat/CombatFeedback.cs`, `FloatingNumber`, `Client/Data/ClientData.cs`.
Luật Unity (CLAUDE.md Phần B): `GULogger` (không `Debug`), `GUPool` cho vật trên đất / hạt, không `using` thừa, không dead code, không local function, một public type một file, `_camelCase`, không sửa `.meta`, không alloc mỗi frame trong Update (cache chuỗi / list). Namespace như các file client cùng thư mục.

## 1. Dữ liệu
- `tools/chep_du_lieu_client.py`: thêm vào `DANH_SACH`: `item.csv`, `dong_phu.csv`, `dong_phu_luat.csv`, `equip_base.csv`, `cuong_hoa.csv`, `cuong_hoa_bac.csv`, `do_tinh_luat.csv`, `npc.csv`. (Claude sẽ chạy script.)
- `ClientData`: nạp các bảng trên; dựng `EquipTables` (để tooltip tính chỉ số chính, % dòng phụ, phí/đá cường hóa); tra `TryGetItem(id)`, tên hiển thị món: item thường = `ten`, trang bị = `EquipNames.Display(bac, eqSlot)`; `DongPhuName(id)`, `DongPhuIsPercent(id)`; `NpcsOf(mapId)` (id, tên `_ten`, toạ độ thế giới – đổi ô CSV giống cách WorldView/SectGui đang đổi điểm bàn tuyển, `chuc_nang`, `shop_id`); `ErrorText(code)` nếu chưa có thì dùng chỗ đang hiện lỗi hiện tại, thiếu mã thì tự viết câu ngắn tiếng Việt cho các mã mới (TUI_DAY "Hành trang đã đầy", THIEU_TIEN "Không đủ linh thạch", THIEU_DA "Thiếu đá cường hóa", CHUA_DUOC_NHAT "Vật phẩm của người khác", XA_NPC "Đến gần NPC hơn", HET_GIOI_HAN "Đã hết lượt mua hôm nay", GIA_DOI "Giá đã thay đổi", THIEU_DAN "Thiếu đan dược", CANH_GIOI_THAP "Cảnh giới chưa đủ", KHONG_BAN_DUOC "Không bán được", DA_TOI_DA "Đã tối đa").
- Màu phẩm (file 04 §1.3): 0 `#E6E6E6`, 1 `#5BD15B`, 2 `#4AA8FF`, 3 `#B66BFF`, 4 `#FF9A2E`; Hoàn Mỹ thêm viền vàng `#FFD54A`. Đặt trong một static class `ItemColors` (client).

## 2. `Client/Item/InventoryState.cs`
Giữ túi theo uid từ `InvFull`/`InvDelta`, `Capacity`, `Lt`, `LtKhoa`; sự kiện `Changed`. Lần đầu nhận đồ mới (sau InvFull) bắn số bay nhỏ "+Tên ×n" màu phẩm trên đầu nhân vật mình (qua CombatFeedback/FloatingNumber có sẵn, hoặc hàm mới tương tự). Linh thạch tăng: số bay vàng "+N linh thạch".

## 3. `Client/Ui/BagGui.cs` (phím **B** hoặc nút "Hành trang" cạnh thanh chiêu)
- Trái: 10 ô trang bị (đúng thứ tự EquipSlots, nhãn tên ô). Phải: lưới túi 6 cột, đủ `Capacity` ô; mỗi ô: viết tắt tên 2 chữ, viền màu phẩm, số lượng góc dưới, `+N` góc trên nếu cường hóa, chấm vàng nếu Hoàn Mỹ. Dưới: "Linh thạch: X · khóa: Y" (định dạng nghìn bằng dấu chấm).
- Bấm ô → khung chi tiết: tên (màu phẩm), "Bậc T · <ô>", "Độ tinh 97%" (100 → "Hoàn Mỹ" chữ vàng), chỉ số chính đã tính (`EquipStats.MainStats`), từng dòng phụ: tên + giá trị (bp → "%" 1 chữ số thập phân; DIEM → số) + thanh nhỏ = giá trị / `MaxAtBac` (file 04 §2.4), dòng TIEN_* hiện tên tiếng Việt chữ cam. Nút: **Mặc** / **Tháo** / **Dùng** (vật phẩm không phải trang bị) / **Bán** (chỉ khi đang mở shop, hiện giá).
- Phím **5** dùng Hồi Huyết Đan, phím **6** dùng Hồi Linh Đan (món `PIL_HP_*` / `PIL_MP_*` cấp cao nhất đang có) – gợi ý trên thanh chiêu.

## 4. `Client/Ui/ShopGui.cs` và `Client/Ui/EnhanceGui.cs`
- Mỗi frame (thưa, 4 lần/giây) tìm NPC trong 3 ô của mình trên map hiện tại (`NpcsOf`). Có NPC `SHOP` → nút "Cửa hàng · <tên NPC>" góc phải; có `UPGRADE` → nút "Cường hóa · <tên NPC>". Đi xa thì tự đóng.
- ShopGui: gửi `SHOP_OPEN`, hiện danh sách (tên màu phẩm, giá, "còn N hôm nay" nếu Remain ≥ 0), nút Mua ×1 / ×10 gửi `SHOP_BUY` với `ExpectedPrice`; khi mở shop, BagGui bật chế độ Bán.
- EnhanceGui: chọn một trang bị (đang mặc hoặc trong túi) từ danh sách; hiện mức hiện tại → mức đích, tỉ lệ = `EnhanceRules.FinalRateBp(row, accum, 0)`, "Tích lũy +x%", đá cần (tên + đang có / cần), phí, thất bại thì (giữ / tụt 1 / về +12). Nút "Cường hóa" khóa 0,5 giây sau mỗi lần bấm. Kết quả `EnhanceOk`: thành công → chữ lớn "+N thành công" vàng + chớp sáng quanh nhân vật; thất bại → chữ xám "Thất bại".

## 5. Đồ rơi trên đất – `Client/Item/GroundItemView.cs` (IPoolable, GUPool) + quản lý trong `Client/Item/LootView.cs`
- `LootSpawn` có SourceId ≠ 0: mỗi món bay vòng cung từ (FromX,FromY) tới (X,Y) trong 0,35 giây, nảy 1 lần (A7). SourceId 0: hiện ngay tại chỗ.
- Hình: ô vuông nhỏ 0,4 ô màu phẩm có viền tối (ảnh tạm, PlaceholderSprites nếu có hàm tương tự); trang bị Pháp+ (Pham ≥ 1) lấp lánh nhẹ; Linh+ (Pham ≥ 2) có **cột sáng** dọc cao ~2 ô, màu phẩm, mờ dần lên trên, nhấp nháy chậm; Quality 100 → cột vàng `#FFD54A` dày hơn.
- Đồ còn khóa cho người khác (OwnerId ≠ mình, OwnerRemainMs > 0): hiện mờ 50% tới khi hết khóa.
- **Tự nhặt**: đồ của mình hoặc hết khóa trong 1,2 ô quanh nhân vật mình → gửi `LOOT_PICK` (mỗi ground id tối đa 1 lần / 0,5 giây). Phím **F** nhặt món gần nhất trong 2 ô.
- `LootDespawn`: PickerId = mình → bay vào nhân vật 0,2 giây rồi trả pool; khác → mờ dần 0,2 giây.
- Đổi map / thoát: trả hết về pool.

## 6. Cảm giác
- **A7 quái chết tan hạt sáng**: trong `HandleDeath` của quái (không phải người chơi) thêm chùm 16–24 hạt sáng trắng-vàng bay lên tản ra 0,6 giây (dùng hạt của SkillVfx / GUPool), nếu chưa có.
- **Vũ khí phát sáng** (`EntityAvatar`, file 04 §3.5): `WeaponEnhance` 8–11 → viền sáng mảnh quanh vũ khí (ổ vũ khí trong rig), màu hệ phái (Elem), nhấp nháy chậm (chu kỳ ~1,5 giây); 12–15 thêm hạt sáng bay quanh; 16 sáng mạnh. Cập nhật khi EntitySpawn mới tới.
- **D7**: `Notice` kiểu `TheGioi` hiện băng chữ vàng trên đầu màn hình 5 giây với tiền tố "[Thế giới]" (NoticeQueue thêm kiểu này).
- HUD: dòng linh thạch nhỏ dưới thanh máu của mình hoặc cạnh khung tu vi.

## 7. Gắn vào
`WorldView` dispatch các op mới (INV_FULL, INV_DELTA, CURRENCY_UPDATE, LOOT_SPAWN, LOOT_DESPAWN, ITEM_USE_OK, ENHANCE_OK, SHOP_OPEN_OK, SHOP_BUY_OK, NPC_SELL_OK, *_OK khác bỏ qua êm). Các GUI vẽ từ `DevLoginGui` như SectGui / SkillBarGui. Phím B/F/5/6 đọc bằng Input System như `SkillInput` đang làm. Gửi lệnh qua `NetClient.Instance.Request(Op…, req, null)` như SectGui.

Chỉ sửa / tạo file trong `Assets/_MainProject/Scripts/Client/**` và `tools/chep_du_lieu_client.py`. Không sửa `Shared/**`, server, scene, prefab, `.meta`. Không chạy Unity (Claude kiểm biên dịch).
