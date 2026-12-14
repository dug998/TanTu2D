# Việc M4-G4: server chiêu quái có cảnh báo, boss B101–B103 (pha + 3 module) + test

Đã có (dùng): từ G2 phó bản riêng (`CanEnterInstance`, `LeaveInstance`), tinh anh / thủ lĩnh (`MobRankDef`, `EntityView.Rank/SizeBp`); từ G3 `QuestFlow.OnActivityCleared(player, actId)`, nhiệm vụ `QST_L1_01` (B101), `QST_L1_02` (B103); M2 `World/SkillFlow.cs` (bộ xử lý theo `effect.loai`: DAMAGE, HEAL_MAXHP, APPLY_BUFF, SHIELD_MAXHP…, hình dạng vùng `Shared/Skill/SkillGeometry`), `World/MobBrain.cs`, `World/MobEntity.cs`, `World/LootFlow.cs` (rơi theo pool, `TryGetDropPool`), `World/PlayerItems.cs`.
Thiết kế: `docs/gdd/thiet_ke_lop2.md` §4 (module `DANH_DAN`, `QUA_DEU`, `DANH_DU`; "mọi chiêu boss cảnh báo ≥ 1 giây"), `docs/gdd/06_map_quai.md` (boss, thủ lĩnh), `docs/gdd/thiet_ke_map_lop1.md` §6 (B102), §8 (B103), `docs/gdd/43_*.md` (phối hợp chiêu / cảnh báo).
Dữ liệu `docs/gdd/data/`: `boss.csv` (hp_bp, cong_bp, thu_bp, cuong_no_sau_ms, cuong_no_bp_moi_phut, reset_khong_ai_ms, level, he), `boss_phase.csv`, `boss_co_che.csv`, `boss_dat.csv`, `mob_skill.csv` (hinh_dang, tam_x100, rong_x100, ban_kinh_x100, goc_do, so_diem, canh_bao_ms, cd_ms, effects, vfx), `effect.csv` (`EF_B10*`, `EF_MSK_*`), `drop_pool.csv` (`POOL_B101..103`, điều kiện `BOSS=`), `activity.csv`.

## 1. Chiêu quái có cảnh báo (dùng chung cho tinh anh, thủ lĩnh, boss)
- `Data/MobSkillDef.cs` + nạp `mob_skill` (số `_x100` chia 100 ra ô).
- `World/MobSkillFlow.cs`: quái có danh sách chiêu (tinh anh / thủ lĩnh: `mob_rank.ky_nang_them`; boss: `ky_nang` của pha hiện tại). Trong chiến đấu, mỗi tick chọn chiêu hết hồi (`cd_ms`) theo thứ tự, mục tiêu = mục tiêu hiện tại:
  - Tạo cảnh báo: chốt vùng (hình dạng: THANG = chữ nhật từ quái theo hướng mục tiêu dài `tam`, rộng `rong`; NON = quạt `ban_kinh`/`goc_do`; TRON_QUANH = tròn quanh quái `ban_kinh`; TRON_DIEM = `so_diem` vòng tròn `ban_kinh` tại vị trí mục tiêu (+ lệch ngẫu nhiên ≤ 1,5 ô cho điểm thứ 2 trở đi) trong tầm `tam`; LUOT = quái lướt thẳng `tam` ô theo hướng mục tiêu, vùng chữ nhật trên đường lướt; BUFF = lên chính nó).
  - Gửi gói mới `MOB_SKILL_WARN { MobId, SkillId, Shape(byte), X, Y, DirX, DirY, Length, Width, Radius, AngleDeg, Points: float[] (x,y nối tiếp), WarnMs }` cho cả map. Quái đứng yên trong lúc cảnh báo.
  - Hết `canh_bao_ms` → áp `effects` lên **người chơi đang ở trong vùng lúc nổ** qua bộ xử lý effect có sẵn (caster là quái; sát thương % Công boss/quái như `effect` ghi). LUOT: dịch quái tới cuối đường (Slide, G2) rồi áp. Gửi `MOB_SKILL_HIT { MobId, SkillId }`.
  - `EF_B101_HOI` (uống đan): bị **ngắt** nếu quái nhận ≥ 3 đòn trong lúc cảnh báo → không hồi, gửi `MOB_SKILL_HIT` có cờ `Interrupted = true`.
  - Chiêu thiếu dữ liệu / effect loại chưa có bộ xử lý → bỏ qua và log 1 lần.
- Kiểm: mọi chiêu boss lớp 1 có `canh_bao_ms ≥ 1000` (log cảnh báo nếu dưới).

## 2. Boss – `Data/BossDef.cs`, `BossPhaseDef`, `BossMechanicDef`, `BossSpotDef` + `World/BossFlow.cs`
- Boss là `MobEntity` có `BossDef` (Rank = BOSS, `EntityView.Rank = 3`), chỉ số: `boss.hp_bp/cong_bp/thu_bp` là **hệ số × chỉ số quái thường cùng level** (`_schema.json`: "× HP quái cùng level"). Quái gốc = dòng `mob.csv` có `level` = level boss (nhiều dòng thì dòng đầu; không có thì level gần nhất nhỏ hơn). Ví dụ B101 level 6: HP = hp quái level 6 × 400000 / 10000. Level, hệ theo `boss.csv`.
- Pha: `hp_tu_bp` giảm dần; HP ≤ ngưỡng → sang pha, áp `effects_vao_pha`, đổi danh sách chiêu, gửi `Notice` map nếu `_mo_ta` có (chỉ phần chữ trước dấu ":" ngắn gọn) – không bắt buộc.
- Cuồng nộ: `cuong_no_sau_ms` sau khi bắt đầu đánh → mỗi phút +`cuong_no_bp_moi_phut` công.
- `reset_khong_ai_ms`: không ai trong 15 ô đánh nó quá thời gian này → hồi đầy HP, về pha 1, về chỗ.
- Rơi: pool `POOL_<mã ngắn>` theo `drop_pool.dieu_kien = BOSS=<boss_id>` (thêm tra theo điều kiện vào `ItemData` nếu chưa có).

## 3. Ba module – một lớp mỗi mã, đăng ký trong `Dictionary<string, Func<...>>` (`World/BossMechanics/*.cs`), đọc `tham_so` dạng `a=1;b=2`
- **DANH_DAN (B101, `MAP_910` phó bản riêng, chỗ `boss_dat`)**:
  - Vào `MAP_910` qua `NPC_PB_910` (`DUNGEON_ENTRY`) khi đang làm `QST_L1_01` bước 2 hoặc đã TRA (ôn tập 1 lượt/ngày – lưu ngày trong bộ nhớ ở lớp 1, ghi chú). Sửa `CanEnterInstance`.
  - Boss sinh khi người vào. "Đan nhiệm vụ" = `PIL_HP_1` trong túi (TU_QUYET). Thua (người chết trong phó bản): trừ `thua_mat_bp` (5000 = 50%, làm tròn xuống) số `PIL_HP_1`, giữ lại trong "túi sư huynh" (bộ nhớ theo người); hồi sinh ra ngoài (`LeaveInstance`). Thắng: trả lại đủ số đã giữ + rơi `POOL_B101` cho người đó + `QuestFlow.OnActivityCleared(player, "ACT_PB_B101")`; 10 giây sau tự `LeaveInstance`.
- **QUA_DEU (B102, `MAP_102` (24,20))**: `chu_ky_phut` = 15: boss xuất hiện theo chu kỳ (lần đầu sau khi server chạy 1 chu kỳ; cấu hình `BossFirstSpawnSec` để test / GM). `bao_truoc_giay` = 30 giây trước: `Notice` cả map "Yêu lang Hậu Sơn sắp xuất hiện!" + gói `BOSS_WARN { BossId, X, Y, Sec }` (client vẽ cột sáng). Ghi sát thương từng người; boss chết → mọi người có sát thương ≥ `nguong_st_bp` (50 = 0,5% HP tối đa) nhận một lần rơi `POOL_B102` riêng (khóa chủ) + `OnActivityCleared(player, "ACT_B102")`. Boss sống quá chu kỳ thì giữ tới khi chết, chu kỳ tính lại từ lúc chết. Lớp 1 bỏ giờ 8h–23h của `activity` (ghi chú).
- **DANH_DU (B103, `MAP_104` (44,10))**: người đang làm `QST_L1_02` bước 2 tới gần điểm `boss_dat` (≤ 3 ô) → tạo **phó bản riêng** bản sao `MAP_104` không quái thường (hoặc vòng riêng trong map – chọn phó bản: gọi hàm G2 với khóa riêng) và đặt người + boss trong vòng tròn bán kính 8 ô quanh điểm. Ra khỏi vòng bị đẩy lại (Slide giới hạn). Thua (HP về 0): không chết, về 1 HP, boss hồi đầy, đánh lại ngay (`thua_mat = 0`). Thắng: `POOL_B103` + `OnActivityCleared(player, "ACT_B103")`, 10 giây sau trả về `MAP_104` chỗ cũ. Pha 2 (khiên): gửi `Notice` thoại NPC đồng môn ("Sư huynh cố lên!").

## 4. Gói mới (Shared/Net/Messages, Op, codec test)
`MOB_SKILL_WARN`, `MOB_SKILL_HIT`, `BOSS_WARN` như trên; `BOSS_STATE { BossId, EntityId, Phase, HpPctBp }` gửi khi đổi pha. Thêm vào bảng kiểm codec.

## 5. GM (`server/Game.Server/Gm/`)
`/boss <BOSS_B102>`: sinh boss ngay ở chỗ `boss_dat` trên map của GM (bỏ qua chu kỳ) để thử. `/mobskill <MSK_*>`: quái gần nhất dùng chiêu đó ngay.

## 6. Test – `server/Game.Tests/BossTests.cs` (ít nhất 10 ca)
Cảnh báo gửi trước, sát thương chỉ khi đứng trong vùng lúc nổ; người ra khỏi vùng trước khi nổ không mất máu; TRON_DIEM nhiều điểm; uống đan bị ngắt sau 3 đòn; boss sang pha 2 đúng ngưỡng và đổi chiêu; reset khi không ai đánh; B101 thua trừ 50% PIL_HP_1, thắng trả lại + nhiệm vụ xong; B102 cảnh báo 30 giây trước, người ≥ 0,5% nhận rơi, người dưới ngưỡng không; B103 thua về 1 HP không chết, ra vòng bị chặn, thắng xong nhiệm vụ.

Không sửa client Unity (trừ `Shared`). Không tạo `.meta`. Claude chạy test.
