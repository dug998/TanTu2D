# Việc M2-G3: server – nạp chiêu, linh lực, chọn phái, lưu chiêu (Game.Server .NET 8)

Đã có (đọc trước, KHÔNG viết lại): `Assets/_MainProject/Scripts/Shared/Skill/*` (SkillRow, SkillEffectRow, BuffRow, SkillMath, BuffSet…), gói tin `CastReq/CastOk/CastStart/BuffUpdate/MpUpdate/SkillSlot/SectChooseReq/SectChooseOk`, `PlayerInfo.Mp/MpMax/Skills`, `Op.Cast/CastStart/BuffUpdate/MpUpdate/SectChoose`, các `ErrorCode` mới.
Mẫu cần bắt chước: `server/Game.Server/Data/KiepData.cs` (nạp bảng tĩnh từ MySQL), `Data/StaticData.cs`, `Db/PlayerStore.cs` + `Db/PlayerRecord.cs` + `Db/PlayerSave.cs`, `World/GameWorld.cs` (handler `KiepStart`, `Join`), `Net/SessionHandler.cs` (dispatch `KIEP_PICK`), `World/PlayerProgress.cs` (`ApplyLevelStats`), `World/MapInstance.cs` (`RegenPlayers`), `GmCommandHandler` (lệnh `/setlevel`).
Luật code: `docs/gdd/...` không sửa; C# private field `_camelCase`, không `using` thừa, không local function, một public type một file, log qua `ServerLog` như code cũ, chuỗi `$"..."`.

## 1. Nạp dữ liệu – `Data/SkillData.cs` (mới, mẫu KiepData)
- Nạp bảng `skill` (mọi cột trong `SkillRow`; `effects`, `effects_bi_dong` tách `;`), `effect` (mọi dòng, vào `SkillEffectRow`; cột trống → 0/""), `buff` (vào `BuffRow`). Tên cột DB = tên cột CSV (`docs/gdd/data/skill.csv`, `effect.csv`, `buff.csv`; kiểm `docs/gdd/sql/schema.sql`).
- Bảng `lop_noi_dung` (doi_tuong_id, loai, lop): giữ tập skill_id có `loai='SKILL' AND lop=1` → `IsLayer1(skillId)`. Tập sect lớp 1: sect có ít nhất 1 chiêu lớp 1 (KIM, HOA, THUY).
- API: `bool TryGetSkill(id, out SkillRow)`, `bool TryGetEffect(id, out SkillEffectRow)`, `bool TryGetBuff(id, out BuffRow)`, `IReadOnlyList<SkillRow> SkillsOfSect(string sectId)` (thứ tự CSV), `bool IsLayer1(string skillId)`, `bool IsLayer1Sect(string sectId)`; các hàm `Add*` cho test như KiepData.
- `StaticData`: thêm `public SkillData Skills { get; } = new SkillData();` và gọi `LoadAsync` như Kiep.

## 2. Thực thể
- `Combatant`: thêm `long Mp`, `long MpMax`, `BuffSet Buffs { get; } = new BuffSet();`.
- `PlayerEntity`: thêm `Dictionary<string,int> SkillLevels` (skill đã học → cấp), `Dictionary<string,long> SkillReadyMs` (hết hồi chiêu), `bool SkillsDirty`.
- `PlayerProgress.ApplyLevelStats`: sau khi tính Stats theo cấp, cộng công pháp bị động: mỗi skill đã học có `Active == false`, mỗi effect trong `EffectsBiDong` Loai `STAT_MOD`, `ChiSo` ∈ {ATK, DEF, HP, MP} → nhân chỉ số tương ứng (1 + Lerp/10000); `CRIT` → `Stats.CritBp += Lerp`; `MP_REGEN` → lưu `PlayerEntity.MpRegenBonusBp`. MpMax = Stats.Mp; Mp kẹp ≤ MpMax (lên cấp: Mp = MpMax như Hp).
- `MapInstance.RegenPlayers`: cùng nhịp 5 giây hồi thêm MP theo file 01 §5: ngoài chiến đấu 300 bp, trong chiến đấu 100 bp (+ `MpRegenBonusBp`), tối thiểu 1, gửi `MP_UPDATE` cho chủ khi đổi (không broadcast).

## 3. Học chiêu tự động (TU_QUYET: sách + điểm kỹ năng làm ở M3)
- Hàm `PlayerSkills.SyncLearned(StaticData data, PlayerEntity p)` (static class mới `World/PlayerSkills.cs`): nếu có phái, mọi chiêu của phái thoả `IsLayer1` và `MoLevel ≤ Level` và `ChanTruyen` rỗng mà chưa học → thêm cấp 1, `SkillsDirty = true`. Trả số chiêu mới.
- Gọi khi Join (sau nạp skill từ DB), khi chọn phái, và khi lên cấp (chỗ PlayerProgress xử lý lên tầng / qua kiếp). Có chiêu mới khi đang chơi → gửi `NOTICE` "Lĩnh ngộ <Ten>" (xem cách gửi notice có sẵn) và gửi lại danh sách bằng gói `SECT_CHOOSE_OK` (dùng như gói "danh sách chiêu" – client cập nhật thanh chiêu).
- `SkillSlot[] PlayerSkills.BuildSlots(PlayerEntity p, long nowMs)`: theo thứ tự CSV, CdRemainMs = max(0, ready − now).

## 4. DB
- `PlayerStore`: nạp `player_skill` (skill_id, cap) khi vào game → `PlayerRecord.Skills` (Dictionary). Lưu: khi `SkillsDirty`, `INSERT ... ON DUPLICATE KEY UPDATE cap=VALUES(cap)` cho từng chiêu, cùng giao dịch / cùng lúc với lưu player hiện có. Cột `sect_id` của `player` ghi khi chọn phái (thêm vào UPDATE lưu, và `PlayerSave` mang SectId).
- `Mp` của player đã có cột `mp`: lưu và nạp như `hp` (nếu `hp` chưa lưu thì Mp cũng chỉ nạp và đặt = MpMax khi vào, giống Hp).

## 5. Chọn phái – handler `SECT_CHOOSE`
- `SessionHandler`: dispatch `Op.SectChoose` đọc `SectChooseReq`, post vào luồng game như KIEP_PICK, gọi `GameWorld.SectChoose(session, req)`.
- `GameWorld.SectChoose`: lỗi `DaCoPhai` nếu đã có phái; `PhaiChuaMo` nếu `!IsLayer1Sect`; `XaBanTuyen` nếu map hiện tại khác `MAP_002` (TU_QUYET: bàn tuyển đặt ở M4, giờ chỉ chặn theo map); đang chết / độ kiếp → `KhongHopLe`/`KiepDangDien`.
  - Được: `Record.SectId = id`, đặt lại Speed, AttackRange, NormalAttackBp, Element theo `SectDef` (y như lúc Join – tách hàm dùng chung `ApplySect` nếu Join đang làm tay), `SyncLearned`, `ApplyLevelStats`, `SaveDirty = true`, trả `SECT_CHOOSE_OK` (SectId, BuildSlots, Mp, MpMax), log `ServerLog.Info`.
  - Phát lại `ENTITY_SPAWN` của mình cho người cùng map nếu EntityView có trường liên quan phái (nếu không có thì thôi).
- `PlayerInfo` khi vào game điền `Mp, MpMax, Skills`.

## 6. GM
- `/phai <tên> <KIM|HOA|THUY|NONE>`: đặt phái bỏ qua kiểm map (NONE = bỏ phái, xoá chiêu đã học trong bộ nhớ và DB `DELETE FROM player_skill WHERE player_id=?`). Dùng cùng hàm với SectChoose. Gửi `SECT_CHOOSE_OK` cho người đó.
- `/mp <tên>`: hồi đầy MP, gửi `MP_UPDATE`.

## 7. Test: `server/Game.Tests/SkillServerTests.cs`
Dựng `StaticData` tay như `LevelUpTests` (`CreateData`, `AddPlayer` là internal – dùng lại), thêm 2–3 SkillRow/effect giả của SECT_KIM. Ca: SyncLearned học đúng chiêu theo MoLevel và bỏ ChanTruyen; SectChoose sai map → XaBanTuyen, đúng map → có SectId và chiêu; chọn lần 2 → DaCoPhai; ApplyLevelStats cộng ATK từ bị động; Regen MP tăng đúng tỉ lệ ngoài chiến đấu.

Thêm SQL nếu cần cột mới vào `server/sql/04_*.sql` (chỉ khi thật sự thiếu – `player_skill` đã có trong `docs/gdd/sql/player_schema.sql`). Không sửa file Unity client.
