# Việc M2-G1: bộ máy chiêu và buff (C# thuần, Game.Shared) + test

Thiết kế: `docs/gdd/03_phai_ky_nang.md` §2.3–2.7; `docs/gdd/43_phoi_hop_chieu_vfx.md` §2. Dữ liệu: `docs/gdd/data/skill.csv`, `effect.csv`, `buff.csv`, enum ở `docs/gdd/data/_schema.json`.
Mẫu phong cách: `Assets/_MainProject/Scripts/Shared/Kiep/*.cs` (KiepEffectRow, KiepRun). Toạ độ: `Game.Shared.Model.Vec2`. Va chạm: `Game.Shared.Map.CollisionGrid` (`IsSolid(cx,cy)`, `WorldToCellX/Y`, `MinX/MaxX/MinY/MaxY`). Ngẫu nhiên: `Game.Shared.Random.IRandom`.

Tạo thư mục `Assets/_MainProject/Scripts/Shared/Skill/`, namespace `Game.Shared.Skill`. Mỗi public type 1 file, tên file = tên type. Không UnityEngine, không LINQ, không static mutable, không local function, không `using` thừa. Field private `_camelCase`. Comment XML ngắn bằng tiếng Việt như các file mẫu.

Server sẽ tự nạp CSV vào các kiểu dưới (bạn chỉ khai báo, KHÔNG viết code đọc CSV/DB).

## 1. Kiểu dữ liệu dòng CSV (class, chỉ property `{ get; set; }`)
- `SkillShape` enum: `Don, Thang, Non, TronQuanh, TronDiem, Luot, Buff, Hoi, TrieuHoi, BiDong`. Static class `SkillShapes` có `SkillShape Parse(string)` cho "DON","THANG","NON","TRON_QUANH","TRON_DIEM","LUOT","BUFF","HOI","TRIEU_HOI","BI_DONG" (lạ → ném `FormatException`).
- `SkillRow`: `string Id; string SectId; string Slot` (cột `o`)`; bool Active` (loai == "CHU_DONG")`; int MoLevel; string ChanTruyen; SkillShape Shape; string Chon` (ENEMY/POINT/SELF)`; int TamX100; int RongX100; int BanKinhX100; int GocDo; int SoVung; bool Xuyen; string HuongLuot` (TOI/LUI/rỗng)`; int LinhLucBp; int CdMs; int VanChieuMs; int FrameTrung; string[] Effects; string[] EffectsBiDong; string Vfx; string SfxCast; string SfxHit; string Icon; string Ten`.
- `SkillEffectRow`: `string Id; string Loai; string MucTieu; int GiaTriLv1; int GiaTriLv10; int ThoiGianLv1Ms; int ThoiGianLv10Ms` (0 = bằng lv1)`; int TiLeBp; int SoLan; int ChuKyMs; int BanKinhX100; int KhoangCachX100; string ChiSo; string BuffId; string KieuSt; int BoQuaThuBp; string ZoneHinh; string Con` (effect con của ZONE)`; string DieuKien; string DieuKienThamSo; string MoTa`. Ô trống trong CSV = 0 hoặc null/"".
- `BuffRow`: `string Id; string Nhom; bool Tot` (tot_xau == "TOT")`; int TangToiDa; string LuatGanLai` (LAM_MOI/LAY_LON/CONG_TANG)`; bool GiaiTruDuoc; bool ChanDiChuyen; bool ChanDanhThuong; bool ChanThanThong; bool NgatVanChieu; string LenBoss` (BINH_THUONG/DOI_THANH_CHAM_50/MIEN)`; string ChiSo; int GioiHanTongBp; int TickMs; string TickLoai; string KieuSt; string Icon; string Vfx; string Ten`.

## 2. `SkillMath` (static class)
- `int Lerp(int lv1, int lv10, int level)`: kẹp level vào [1,10]; `lv1 + (lv10 − lv1) × (level − 1) / 9` (chia nguyên, tính bằng long).
- `int DurationMs(SkillEffectRow e, int level)`: `ThoiGianLv10Ms == 0` → `ThoiGianLv1Ms`, ngược lại Lerp.
- `int MaxLevelForRealm(int realmIndex)` = `min(10, realmIndex + 3)`, realmIndex < 1 coi như 1 (file 03 §2.3).
- `long MpCost(long mpMax, int linhLucBp)` = `mpMax × linhLucBp / 10000`, tối thiểu 1 nếu linhLucBp > 0.
- `float Tiles(int x100)` = x100 / 100f.

## 3. `SkillGeometry` (static class) – mọi khoảng cách tính bằng ô (1 ô = 1 unit)
Tham số `dir` là vector hướng đã chuẩn hoá (nếu độ dài ≈ 0 thì coi là (1,0)). `targetRadius` là bán kính thân mục tiêu (cộng vào để chạm rìa vẫn trúng).
- `Vec2 Normalize(Vec2 v)`.
- `bool InCircle(Vec2 center, float radius, Vec2 p, float targetRadius)`.
- `bool InLine(Vec2 origin, Vec2 dir, float length, float width, Vec2 p, float targetRadius)`: hình chữ nhật từ origin dài `length` theo dir, rộng `width` (nửa mỗi bên); chiếu p lên trục: `0 ≤ t ≤ length + targetRadius` và khoảng cách vuông góc ≤ `width/2 + targetRadius`.
- `bool InCone(Vec2 origin, Vec2 dir, float length, float angleDeg, Vec2 p, float targetRadius)`: trong bán kính `length + targetRadius` và góc giữa dir và (p − origin) ≤ angleDeg/2 (p trùng origin = trúng).
- `Vec2 ResolveDash(CollisionGrid grid, Vec2 from, Vec2 dir, float distance)`: đi từng bước 0,25 ô; dừng ở điểm cuối cùng mà ô chứa nó không Solid và còn trong [MinX,MaxX)×[MinY,MaxY) (file 03 §2.6 "lướt gặp tường dừng ở ô trống cuối"). `grid == null` → đi thẳng đủ quãng.

## 4. Buff đang gắn
- `BuffInstance` (class): `BuffRow Row; long SourceId; int ValueBp; int Stacks; long ExpireMs; long NextTickMs; long SourceAtk` (Công người gắn, cho DOT)`; int SourceLevel`.
- `BuffChange` enum: `Added, Refreshed, Ignored, Removed`.
- `BuffSet` (class, 1 cho mỗi thực thể, chỉ luồng game dùng):
  - `IReadOnlyList<BuffInstance> Active`.
  - `BuffChange Apply(BuffRow row, long sourceId, int valueBp, int durationMs, long nowMs, long sourceAtk, int sourceLevel)`:
    - chưa có → thêm (Stacks = 1, ExpireMs = now + duration, NextTickMs = now + TickMs nếu TickMs > 0) → Added.
    - đã có, `LAM_MOI` → thay ValueBp, Source*, đặt lại ExpireMs → Refreshed.
    - `LAY_LON` → ValueBp = max(cũ, mới), ExpireMs = max(cũ, now+duration); nếu mới lớn hơn thì thay Source* → Refreshed.
    - `CONG_TANG` → Stacks = min(Stacks+1, TangToiDa (≥1)), đặt lại ExpireMs, ValueBp = mới → Refreshed.
  - `bool Has(string buffId)`; `BuffInstance Get(string buffId)` (null nếu không có); `bool Remove(string buffId)`.
  - `void Clear()`.
  - `int StatModBp(string chiSo)`: tổng `ValueBp × Stacks` của các buff có `Row.ChiSo == chiSo`, kẹp về [−GioiHanTongBp, GioiHanTongBp] nếu GioiHanTongBp > 0 (kẹp theo buff lớn nhất có giới hạn; đơn giản: lấy GioiHanTongBp lớn nhất trong các buff khớp). Buff xấu (`!Tot`) trả số âm (giảm), buff tốt trả số dương.
  - `bool BlocksMove`, `BlocksAttack`, `BlocksSkill` (property): có buff nào với cờ tương ứng.
  - `bool ImmuneToControl`: có buff `BUFF_MIEN_KC` (so sánh theo `Row.Id`).
  - `void Tick(long nowMs, List<BuffInstance> dueTicks, List<BuffInstance> expired)`: không cấp phát; với mỗi buff: nếu `TickMs > 0` và `now ≥ NextTickMs` (và NextTickMs ≤ ExpireMs) → thêm vào dueTicks, NextTickMs += TickMs; nếu `now ≥ ExpireMs` → gỡ khỏi Active và thêm vào expired. (Gọi Clear 2 list là việc của người gọi.)
- `BuffRules` (static class):
  - `bool IsControl(BuffRow row)` = Nhom == "KHONG_CHE".
  - `BuffRow ResolveForBoss(BuffRow row, BuffRow chamRow, out bool skip)`: LenBoss "MIEN" → skip = true; "DOI_THANH_CHAM_50" → trả chamRow (người gọi dùng ValueBp 5000, cùng thời gian, file 03 §2.4); còn lại trả row.

## 5. Điều kiện effect – `SkillConditions` (static class)
- `bool Check(SkillEffectRow e, BuffSet targetBuffs, bool firstHit)`:
  - `DieuKien` rỗng → true.
  - `TARGET_HAS_BUFF` → targetBuffs có BẤT KỲ buff nào trong `DieuKienThamSo` tách bằng `;`.
  - `FIRST_HIT` → firstHit.
  - khác → true (bỏ qua, chưa hỗ trợ).
- `BONUS_VS_BUFF`: hàm `int BonusVsBuffBp(IReadOnlyList<SkillEffectRow> passives, IReadOnlyList<int> levels, BuffSet targetBuffs)`: cộng `Lerp(GiaTriLv1, GiaTriLv10, level)` của các effect Loai "BONUS_VS_BUFF" mà mục tiêu có buff `BuffId` hoặc bất kỳ buff trong `DieuKienThamSo` (tách `;`).

## 6. Test: `server/Game.Tests/SkillTests.cs` (xUnit, namespace như file test khác, dữ liệu dựng tay, không đọc CSV)
Tối thiểu:
1. Lerp: (12000,16500) level 1 → 12000, 10 → 16500, 5 → 14000; level 0 và 11 bị kẹp.
2. MaxLevelForRealm: 0→4, 1→4, 2→5, 7→10, 9→10. MpCost(1000, 200) = 20; MpCost(10, 1) = 1.
3. InLine: điểm trên trục trong tầm trúng; lệch ngang quá width/2 trượt; sau lưng trượt.
4. InCone 120°: điểm lệch 50° trúng, 70° trượt; ngoài bán kính trượt.
5. ResolveDash: grid 10×3 có ô Solid ở x=5 → lướt từ (1.5,1.5) hướng (1,0) 6 ô dừng trước x=5 (X < 5 và ≥ 4.5); không tường → tới đủ 4 ô; ra ngoài biên → dừng trong biên.
6. BuffSet: LAY_LON giữ giá trị lớn; LAM_MOI thay giá trị; CONG_TANG cộng tầng tới TangToiDa; StatModBp kẹp theo GioiHanTongBp và mang dấu âm cho buff xấu.
7. Tick: buff TickMs 1000, sống 3000 → 3 lần dueTicks ở 1000/2000/3000 rồi hết hạn ở 3000.
8. BlocksMove/ImmuneToControl; ResolveForBoss với DOI_THANH_CHAM_50 trả chamRow, MIEN → skip.
9. SkillConditions: TARGET_HAS_BUFF với "BUFF_CHAM;BUFF_DONGBANG" đúng khi có 1 trong 2; BonusVsBuffBp cộng đúng.

Xong thì liệt kê file đã tạo. Không sửa file nào ngoài thư mục `Shared/Skill/` và `server/Game.Tests/SkillTests.cs`.
