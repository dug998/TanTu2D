# Việc M2-G4: server – tung chiêu, bộ xử lý effect, buff trên người/quái (Game.Server)

Thiết kế: `docs/gdd/03_phai_ky_nang.md` §2.4, §2.6, §2.7; `docs/gdd/43_phoi_hop_chieu_vfx.md` §2 (combo); `docs/gdd/01_chi_so_cong_thuc.md` (sát thương). Dữ liệu chiêu lớp 1: 18 dòng `SKL_(KIM|HOA|THUY)_(A01..A04|P01|P02)` trong `docs/gdd/data/skill.csv` + effect liên quan trong `effect.csv`, buff trong `buff.csv`.
Đã có: `Shared/Skill/*` (SkillGeometry, SkillMath, BuffSet, BuffRules, SkillConditions), `Data/SkillData.cs`, `World/PlayerSkills.cs`, `Combatant.Mp/MpMax/Buffs`, `PlayerEntity.SkillLevels/SkillReadyMs`, gói `CastReq/CastOk/CastStart/BuffUpdate/MpUpdate`.
Mẫu: `World/MapInstance.cs` (`PlayerAttack`, `ResolveAttack`, `BroadcastDamage`, `Heal`, `Kill`), `World/MobBrain.cs`, `World/KiepFlow.cs` (cách tách static class xử lý luồng), `Net/SessionHandler.cs`. Luật code như các việc trước.

## 1. `World/SkillFlow.cs` (static class) – `string Cast(MapInstance map, StaticData data, PlayerEntity p, CastReq req, long nowMs)` trả mã lỗi hoặc null
Thứ tự kiểm: chết → `DangChet`; độ kiếp → `KiepDangDien`; chưa học / bị động → `ChuaHocChieu`; `p.Buffs.BlocksSkill` → `BiKhongChe`; `now < SkillReadyMs` → `HoiChieu`; MP < `SkillMath.MpCost(MpMax, LinhLucBp)` → `ThieuLinhLuc`.
Chọn mục tiêu theo `Chon`:
- `ENEMY`: req.TargetId là quái sống, nhìn thấy; nếu 0/sai → quái gần nhất trong tầm (file 03 §2.6). Không có → `MucTieuSai`. Ngoài tầm `TamX100/100 + 0,5` → `NgoaiTam`.
- `POINT`: điểm (req.X, req.Y), kẹp vào tầm `TamX100/100` theo hướng từ người chơi; nếu req.TargetId là quái hợp lệ thì lấy vị trí quái.
- `SELF`: vị trí bản thân, hướng = FacingDir (dùng `MoveDir` → vector như code cũ).
Lớp 1 chưa PK: chỉ quái là địch (`AREA_ENEMY` = quái sống, nhìn thấy, không Immune).
Trừ MP, đặt `SkillReadyMs = now + CdMs`, quay mặt về mục tiêu, gửi `CAST_OK` (seq, id, CdMs, Mp, MpMax) cho chủ, broadcast `CAST_START` (FromX/Y = vị trí trước khi lướt, ToX/Y = đích / điểm cuối lướt, Dir, CastMs = VanChieuMs, HitDelayMs = 0). Rồi áp effects theo thứ tự trong `Effects` (TU_QUYET: lớp 1 không chiêu nào vận chiêu – tính ngay).

### Vùng trúng (hình dạng chiêu → danh sách mục tiêu "AREA_ENEMY"):
- `DON`: chỉ mục tiêu chính. `THANG`: `InLine(pos, dir, Tam, Rong)`, `Xuyen=false` → chỉ con gần nhất trên đường. `NON`: `InCone(pos, dir, Tam, GocDo)`. `TRON_QUANH`: `InCircle(pos, BanKinh)`. `TRON_DIEM`: `InCircle(điểm, BanKinh)`. `LUOT`: sau khi DASH, mục tiêu = quái trong `InLine(from, dir, quãng đã lướt, 1 ô)`. `BUFF`: không địch. Bán kính thân quái 0,4 ô. Tối đa 10 mục tiêu (gần nhất trước). Dùng list tái sử dụng (không cấp phát mỗi lần nếu dễ).
- Effect MucTieu `TARGET` = mục tiêu chính (với LUOT: con đầu tiên trên đường), `AREA_ENEMY` = vùng trên, `SELF` = bản thân.

### Bộ xử lý – MỘT hàm cho mỗi `Loai` (switch):
- `DAMAGE`: coef = Lerp(GiaTriLv1, GiaTriLv10, cấp); kiểm `SkillConditions.Check` (FIRST_HIT = mục tiêu đầu tiên của lần tung); cộng `BonusVsBuffBp` từ bị động của người đánh (Loai BONUS_VS_BUFF trong EffectsBiDong) → nhân sát thương. `KieuSt` = "TRUE" → bỏ qua phòng thủ (BoQuaThuBp = 10000 nếu DamageCalculator/DamageInput hỗ trợ, nếu không thì đặt Defender.Def = 0 trên bản clone). Dùng `MapInstance.ResolveAttack` (mở rộng thêm tham số `int bonusBp = 0` nếu cần, giữ hành vi đánh thường y nguyên).
- `APPLY_BUFF`: BuffRow theo BuffId; với quái boss (MobDef có cờ boss/loại BOSS nếu có, không thì coi như không phải boss) dùng `BuffRules.ResolveForBoss` (BUFF_CHAM ValueBp 5000). Mục tiêu có `ImmuneToControl` và buff là khống chế → bỏ. ValueBp = Lerp; thời gian = `SkillMath.DurationMs`. Gắn bằng `Buffs.Apply(... sourceAtk = Stats.Atk ...)`, broadcast `BUFF_UPDATE` (Add/Refresh, RemainMs, Stack).
- `CONSUME_BUFF`: nếu điều kiện đúng thì `Remove(BuffId)` + broadcast Remove. Lưu ý thứ tự: effect DAMAGE combo đứng trước CONSUME trong danh sách → tự đúng.
- `DASH`: hướng TOI = về phía mục tiêu/điểm (POINT) hoặc FacingDir; LUI = ngược hướng nhìn. Quãng = KhoangCachX100/100. `SkillGeometry.ResolveDash(null, …)` rồi `map.ClampToMap`. Đặt X/Y, `MoveDirty = true`, phát vị trí ngay (`ENTITY_MOVE` như Teleport hoặc dùng `map.Teleport`). Nhớ điểm bắt đầu cho ZONE `DIEM_BAT_DAU` và đoạn lướt cho `DUONG_LUOT`.
- `ZONE`: tạo vùng tồn tại `DurationMs`, chu kỳ `ChuKyMs`; mỗi chu kỳ áp effect `Con` lên quái trong vùng. `ZoneHinh`: `DIEM_BAT_DAU` = tròn bán kính BanKinhX100/100 tại điểm bắt đầu lướt; `DUONG_LUOT` = InLine từ điểm đầu tới điểm cuối, rộng 2×BanKinh (tối thiểu 1 ô); khác → tròn tại vị trí người tung. Lưu trong `MapInstance` (list `SkillZone` class mới: owner id, hình, hết hạn, kỳ kế, effect con, cấp chiêu). Tick trong `MapInstance.Tick`. Chủ rời map → bỏ vùng.
- `STAT_MOD`, `BONUS_VS_BUFF`: bị động, không xử lý lúc tung (đã ở ApplyLevelStats / DAMAGE).
- Loai khác: `ServerLog.Warn` một lần cho mỗi loai rồi bỏ qua.

## 2. Buff chạy theo nhịp – trong `MapInstance.Tick`
- Với mọi người chơi và quái: `Buffs.Tick(now, due, expired)` (list dùng lại). Buff `TickLoai == "DMG_PCT_ATK"` (Thiêu): sát thương = SourceAtk × ValueBp/10000 × Stacks, tối thiểu 1, trừ Hp, broadcast DAMAGE kind `Dot` (nếu enum DamageKind có; không thì Khac), chết → Kill (killer = người gắn nếu còn trong map, không thì chính nó); quái bị DOT → `MobBrain.OnDamaged`. Hết hạn → broadcast `BUFF_UPDATE` Remove.
- Chết / hồi sinh / quái respawn → `Buffs.Clear()` (broadcast không cần).
- Ảnh hưởng chỉ số khi tính sát thương: trước `DamageCalculator.Compute`, nếu bên thủ có buff `DEF` thì dùng bản clone Stats với Def × (10000 + StatModBp("DEF"))/10000; bên công có buff `ATK` tương tự. `HEAL_RECV` giảm lượng `Heal` nhận (MapInstance.Heal).
- Di chuyển: `BlocksMove` → người chơi không đi (`SetInput` bỏ qua như khi độ kiếp), quái đứng yên trong `MobBrain`; `MOVE_SPD` (Chậm) → tốc độ × (10000 + StatModBp)/10000 cho cả quái và người (chỗ tính bước đi). `BlocksAttack` → quái không đánh, người không đánh thường (`PlayerAttack` trả `BiKhongChe`).

## 3. SessionHandler + GameWorld
- Dispatch `Op.Cast` (`CastReq`) → luồng game → `GameWorld.Cast` → tìm map của người chơi → `SkillFlow.Cast`; lỗi trả `ERROR` như `ATTACK` đang làm.

## 4. Test: `server/Game.Tests/SkillFlowTests.cs`
Dựng map + quái như `MobCombatTests`/`LevelUpTests`, dữ liệu chiêu giả (DON 1 effect DAMAGE; TRON_QUANH DAMAGE + APPLY_BUFF THIEU; LUOT DASH + DAMAGE FIRST_HIT; combo DAMAGE TARGET_HAS_BUFF + CONSUME_BUFF). Ca tối thiểu:
1. Thiếu MP → ThieuLinhLuc; hồi chiêu → HoiChieu; chưa học → ChuaHocChieu; ngoài tầm → NgoaiTam.
2. DON trúng: quái mất máu, MP trừ đúng, SkillReadyMs đặt đúng.
3. TRON_QUANH trúng 2 quái trong bán kính, bỏ quái ngoài; Thiêu gắn lên cả 2; sau 3 nhịp 1 giây quái mất thêm máu DOT; buff hết hạn bị gỡ.
4. LUOT: vị trí đổi đúng quãng, kẹp trong map.
5. Combo: quái có buff → thêm sát thương và buff bị xoá; không có buff → không thêm.
6. Quái bị Đóng băng không di chuyển/đánh trong thời gian buff.
Toàn bộ test cũ phải còn qua. Không sửa file Unity client.
