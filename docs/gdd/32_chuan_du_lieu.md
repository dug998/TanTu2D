# 32 – Chuẩn dữ liệu (v6, mở rộng v7) – bắt buộc cho mọi bảng

> **Vì sao có file này:** ở v5, phần mô tả trong markdown đủ chi tiết, nhưng nhiều cột CSV lại là câu văn ("120 → 165%", "1,5", "Xuyên qua mọi mục tiêu…"). Claude Code phải đoán, nên chỉ dựng được phần đầu. Từ v6, **CSV là nguồn sự thật duy nhất cho số và luật**. Markdown chỉ giải thích *vì sao* và *trông ra sao*.
>
> Phụ thuộc: 00, 01, 21. Được dùng bởi: mọi file hệ thống. Cấu trúc máy đọc: `data/_schema.json`. Công cụ kiểm tra: `tools/validate_data.py`.

## 1. Thứ tự ưu tiên khi mâu thuẫn

1. Quyết định mới của người dùng.
2. CSV v6 (`data/*.csv`) theo `_schema.json`.
3. Bảng trong markdown (chỉ để đọc, có thể đã cũ).
4. Code cũ.

Khi CSV và markdown khác nhau: **dùng CSV**, ghi lại chỗ khác vào `docs/TU_QUYET.md`; studio sửa markdown ở bản tài liệu sau.

## 2. Luật định dạng CSV

| Luật | Đúng | Sai |
| --- | --- | --- |
| Mã hóa | UTF-8 không BOM, xuống dòng LF | BOM, CRLF |
| Số | Số nguyên, không dấu phân cách | `1,5` · `1.500` · `120 → 165%` |
| Tỉ lệ | bp: 10000 = 100%, 2500 = 25% | `25%`, `0.25` |
| Thời gian | mili giây (`_ms`) | giây, "1,5 giây" |
| Khoảng cách | ô × 100 (`_x100`): 1,5 ô = 150 | `1,5` |
| Giá trị theo cấp | 2 cột `..._lv1`, `..._lv10`, nội suy tuyến tính | một ô ghi "a → b" |
| Danh sách | ngăn bằng `;`, không khoảng trắng | `A, B`, `A và B` |
| Đúng/sai | `0` / `1` | `Có`, `x` |
| Mã | ASCII, bắt đầu bằng chữ hoa, chỉ chữ, số, `_` | `NPC_TKIM_CHƯỞNG`, ``NPC_081`…`` |
| Ô trống | chỉ ở cột có dấu `?` trong schema | bỏ trống cột bắt buộc |
| Chữ hiển thị | trong `text.csv`, khóa `name.<ID>`, `desc.<ID>` | tên, mô tả nằm trong cột logic |
| Cột ghi chú | bắt đầu bằng `_` (ví dụ `_ten`, `_mo_ta`), importer bỏ qua | |

**Nội suy theo cấp kỹ năng** `lv` (1–10), làm tròn xuống ở kết quả cuối:
```
v(lv) = lv1 + (lv10 − lv1) × (lv − 1) / 9        (lv10 trống → v = lv1)
```

## 3. Hệ hiệu ứng dùng chung (`effect.csv`)

Một kỹ năng, một thẻ kiếp, một buff có kích hoạt, một kỹ năng quái **đều là danh sách `effect_id`**. Code chỉ cần một bộ xử lý cho mỗi `loai`.

### 3.1 Ý nghĩa từng loại

| `loai` | Giá trị `gia_tri_*` | Cột cần | Ghi chú xử lý |
| --- | --- | --- | --- |
| `DAMAGE` | % Công (bp) | | Đi qua hàm sát thương 8 bước (file 01). `so_lan` > 1: chia đều theo `chu_ky_ms`. `kieu_st` ≠ DIRECT: tính như sát thương theo thời gian (file 01 mục 2b): không bạo kích. `bo_qua_thu_bp` cộng vào Xuyên thủ của đòn này |
| `HEAL` | % Công (bp) | | Công thức hồi file 01 mục 2b |
| `HEAL_MAXHP` / `HEAL_MP_MAX` | % HP / Linh lực tối đa | | |
| `SHIELD` | % Công (bp) | `buff_id`, `thoi_gian` | Tạo buff khiên mang lượng khiên |
| `SHIELD_MAXHP` | % HP tối đa | `buff_id`, `thoi_gian` | |
| `APPLY_BUFF` | độ lớn buff (bp) | `buff_id`, `thoi_gian` | Độ lớn: buff chỉ số → bp chỉ số; buff tick `DMG_PCT_ATK` → % Công người gắn mỗi tick; `DMG_PCT_HPMAX` → % HP tối đa |
| `STAT_MOD` | bp | `chi_so` | Chỉ số dạng số (`HP MP ATK DEF HIT EVA ELEM_ATK`): **+% giá trị**. Chỉ số dạng % (còn lại): **cộng thẳng điểm**. Ví dụ `ATK 1200` = +12% Công; `CRIT 800` = +8 điểm % Bạo kích. Trong kỹ năng bị động: vĩnh viễn khi đã học. Trong thẻ kiếp: theo `so_dot` |
| `DASH` / `LEAP` | — | `khoang_cach_x100` | DASH theo hướng (`skill.huong_luot`), dừng trước tường. LEAP tới điểm chọn, tối đa khoảng cách |
| `KNOCKBACK` / `PULL` | — | `khoang_cach_x100` | Không qua tường. Boss miễn |
| `ZONE` | — | `zone_hinh`, `ban_kinh_x100`, `thoi_gian`, `chu_ky_ms`, `con` | Mỗi `chu_ky_ms` chạy các effect con lên mọi đối tượng đúng `muc_tieu` trong vùng. `bam_theo=1`: vùng đi theo người tạo. Effect con dùng cấp kỹ năng của người tạo |
| `SUMMON` | — | `tham_chieu` = `summon_id`, `thoi_gian` | Chỉ số vật triệu hồi = % chủ (`summon.csv`) |
| `REVIVE` | % HP hồi sinh | | Chỉ mục tiêu đã ngã trong tầm |
| `BONUS_VS_BUFF` | +% sát thương (bp) | `buff_id` | Đòn của mình lên mục tiêu đang có buff đó. `dieu_kien_tham_so` có thể liệt kê nhiều buff, ngăn bằng `;` |
| `SKILL_ADD_EFFECT` | — | `tham_chieu` = skill_id hoặc `BASIC_ATTACK`, `con` | Thêm effect con vào chiêu đó khi chiêu trúng |
| `PASSIVE_TRIGGER` | — | `tham_chieu` = trigger, `con`, `hoi_noi_ms` | Bị động có điều kiện (ví dụ HP < 30% thì tạo khiên) |
| `KIEP_*` | xem mục 3.3 | | Chỉ dùng trong Thiên Kiếp |

### 3.2 Điều kiện, thứ tự, cấp

- Effect trong một danh sách chạy **theo thứ tự**. Effect có `dieu_kien` không thỏa thì bỏ qua, các effect sau vẫn chạy.
- `FIRST_HIT`: chỉ áp lên mục tiêu đầu tiên bị chạm (chiêu lướt).
- `NO_DEAD_ALLY`: chỉ chạy khi effect REVIVE trước đó không tìm được ai.
- Effect chạy từ **trigger của buff** (ví dụ `BUFF_KIEMTAM` → `EF_KIM_A06a_PHU`) dùng **cấp của kỹ năng đã gắn buff**: buff instance phải lưu `skill_id` và `skill_lv` nguồn.
- `ti_le_bp` trống = luôn xảy ra. Mọi lần tung ngẫu nhiên dùng RNG có seed ở server (file 21).
- `khong_len_boss = 1`: bỏ qua khi mục tiêu có `rank = BOSS`.

### 3.3 Hiệu ứng Thiên Kiếp

| `loai` | Ý nghĩa |
| --- | --- |
| `KIEP_BLOCK_BOLT` | Chặn hoàn toàn `gia_tri_lv1` tia của đợt kế |
| `KIEP_WAVE_DMG_MOD` | Sát thương đợt ± `gia_tri_lv1` bp, áp `so_dot` đợt, bắt đầu sau `tre_dot` đợt (0 = đợt kế) |
| `KIEP_CHARGE_NEXT` | Thẻ chọn ở lượt sau: mọi `gia_tri` ×`gia_tri_lv1`/10000 |
| `KIEP_REROLL` | Rút lại `gia_tri_lv1` thẻ mới ngay trong lượt |
| `KIEP_GAMBLE` | Tung `ti_le_bp`: được → đợt kế −`gia_tri_lv1`; trượt → +`gia_tri_lv1` |
| `KIEP_HP_COST_MAX` / `KIEP_HP_COST_CUR` | Mất % HP tối đa / hiện tại (không chết vì thẻ: tối thiểu còn 1 HP) |
| `KIEP_PERMA_HPMAX` | Khi `dieu_kien = ON_KIEP_SUCCESS`: +% HP tối đa vĩnh viễn (lưu vào nhân vật) |
| `KIEP_LAST_STAND` | Một lần trong kiếp: HP xuống dưới ngưỡng thì hồi `gia_tri_lv1` % HP tối đa |
| `KIEP_HOPHAP_DMG_DOWN` | −`gia_tri_lv1` bp sát thương mỗi người hộ pháp, tính tối đa `so_lan` người, trong `so_dot` đợt |
| `STAT_MOD` + `so_dot = 0` | Hiệu lực tới hết kiếp |

## 4. Các bảng v6

Bảng mới hoặc viết lại ở v6. Kiểu cột: `id`, `int`, `int64`, `bp`, `ms`, `x100`, `bool`, `enum:<TÊN>`, `ref:<bảng>`, `list:<kiểu>`, `npcref` (mã NPC hoặc `NPCR_<VAI_TRO>` = NPC vai trò đó ở tông của người chơi), `mapref` (mã map hoặc `SECT_HOME`), `str` (mã tài nguyên), `text` (chữ tự do, chỉ ở cột `_` và `text.csv`). Dấu `?` = được trống.

**Bảng thêm ở v7** (file 34): `ton_tai`, `item_source`, `item_use`, `recipe`, `activity`, `daily_task`, `map_gate`, `map_brief`, `world_map`, `outfit`, `sect_rank`, `event_drop`; `spawn.csv` thêm cột `tang`; `skill.csv` thêm `hoc_phi_conghien`; `item.csv` thêm 87 dòng (linh văn, rương, nguyên liệu phụ, vật phẩm sự kiện).

Bảng v5 giữ nguyên (đã đạt chuẩn số): `level_exp`, `base_stats`, `realm`, `thien_kiep`, `pha_chuong`, `sect`, `spawn`, `drop_map`, `drop_pool`, `equip_base`, `cuong_hoa`, `linh_van`, `item`, `material`, `shop`, `currency`, `feel`, `achievement`, `vandap`, `npc_dialogue` (đã đổi mã NPC sang ASCII), `asset_list` (đã đổi mã NPC), `server_config.json`.


### 4.1 `effect.csv` – Mọi tác động (kỹ năng, thẻ kiếp, buff kích hoạt, đan). Một hệ thống dùng chung.

Khóa: `effect_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `effect_id` | `id` | EF_... |
| `loai` | `enum:EFFECT_LOAI` | Loại tác động |
| `muc_tieu` | `enum:EFFECT_MUC_TIEU` | Ai nhận |
| `gia_tri_lv1` | `int?` | Giá trị ở cấp kỹ năng 1 (bp nếu là tỉ lệ) |
| `gia_tri_lv10` | `int?` | Giá trị ở cấp 10; trống = bằng lv1. Nội suy tuyến tính |
| `thoi_gian_lv1_ms` | `ms?` | Thời gian hiệu lực ở cấp 1 |
| `thoi_gian_lv10_ms` | `ms?` | Thời gian ở cấp 10; trống = bằng lv1 |
| `ti_le_bp` | `bp?` | Xác suất xảy ra; trống = 10000 |
| `so_lan` | `int?` | Số lần đánh/tick; trống = 1 |
| `chu_ky_ms` | `ms?` | Khoảng giữa các lần (đánh nhiều lần, ZONE tick) |
| `ban_kinh_x100` | `x100?` | Bán kính vùng của riêng effect (ZONE, AREA_*) |
| `khoang_cach_x100` | `x100?` | DASH/LEAP/KNOCKBACK/PULL: số ô ×100 |
| `chi_so` | `enum:STAT?` | STAT_MOD: chỉ số bị đổi |
| `buff_id` | `ref:buff?` | APPLY_BUFF/SHIELD/BONUS_VS_BUFF: buff liên quan |
| `kieu_st` | `enum:KIEU_ST?` | DAMAGE: loại sát thương; trống = DIRECT |
| `bo_qua_thu_bp` | `bp?` | DAMAGE: bỏ qua thêm % Thủ |
| `zone_hinh` | `enum:ZONE_HINH?` | ZONE: hình vùng |
| `bam_theo` | `bool?` | ZONE: vùng đi theo người tạo |
| `con` | `list:ref:effect?` | ZONE/PASSIVE_TRIGGER/SKILL_ADD_EFFECT: effect con |
| `dieu_kien` | `enum:DIEU_KIEN?` | Điều kiện áp; trống = NONE |
| `dieu_kien_tham_so` | `str?` | Tham số điều kiện (mã buff; hoặc ngưỡng bp) |
| `tham_chieu` | `str?` | SUMMON: summon_id; SKILL_ADD_EFFECT: skill_id hoặc BASIC_ATTACK; PASSIVE_TRIGGER: trigger |
| `hoi_noi_ms` | `ms?` | PASSIVE_TRIGGER: hồi nội tại |
| `so_dot` | `int?` | KIEP_*: số đợt hiệu lực (0 = đến hết kiếp) |
| `tre_dot` | `int?` | KIEP_*: bắt đầu sau N đợt |
| `khong_len_boss` | `bool?` | 1 = không áp lên boss |
| `_mo_ta` | `text` | Ghi chú |

### 4.2 `buff.csv` – Trạng thái (buff/debuff) và luật cộng dồn, khống chế, tick, kích hoạt.

Khóa: `buff_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `buff_id` | `id` | BUFF_... |
| `nhom` | `enum:BUFF_NHOM` |  |
| `tot_xau` | `enum:TOT_XAU` |  |
| `tang_toi_da` | `int` | 1 = không cộng tầng |
| `luat_gan_lai` | `enum:LUAT_GAN_LAI` |  |
| `giai_tru_duoc` | `bool` | Thanh Tâm Đan/kỹ năng giải trừ xóa được |
| `qua_chet` | `bool` | Giữ sau khi chết |
| `qua_offline` | `bool` | Thời gian trôi khi offline |
| `chan_di_chuyen` | `bool` |  |
| `chan_danh_thuong` | `bool` |  |
| `chan_than_thong` | `bool` |  |
| `ngat_van_chieu` | `bool` |  |
| `len_boss` | `enum:LEN_BOSS` |  |
| `giam_dan_pvp` | `bool` | Áp luật giảm dần khống chế PvP (file 20 mục 1.3) |
| `chi_so` | `enum:STAT?` | Chỉ số buff thay đổi (giá trị lấy từ effect gắn buff) |
| `gioi_han_tong_bp` | `bp?` | Trần tổng của mọi nguồn cùng chỉ số |
| `tick_ms` | `ms?` | Chu kỳ tick |
| `tick_loai` | `enum:TICK_LOAI` |  |
| `kieu_st` | `enum:KIEU_ST?` | Loại sát thương của tick |
| `pvp_he_so_bp` | `bp?` | Hệ số trong PvP; trống = 10000 |
| `trigger` | `enum:TRIGGER` |  |
| `trigger_effects` | `list:ref:effect?` | Effect chạy khi trigger |
| `trigger_tham_so` | `int?` | Ví dụ ngưỡng HP bp |
| `icon` | `str` | Mã icon |
| `vfx` | `str?` |  |
| `_ten` | `text` |  |
| `_mo_ta` | `text` |  |

### 4.3 `skill.csv` – 70 kỹ năng 5 phái, chỉ số dạng số, hiệu ứng tham chiếu effect.

Khóa: `skill_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `skill_id` | `id` |  |
| `sect_id` | `ref:sect` |  |
| `o` | `enum:SKILL_O` |  |
| `loai` | `enum:SKILL_LOAI` |  |
| `mo_level` | `int` | Level mở (1 = Ngưng Khí 1, 10 = Trúc Cơ 1…) |
| `chan_truyen` | `enum:CHAN_TRUYEN?` |  |
| `hinh_dang` | `enum:HINH_DANG` |  |
| `chon` | `enum:SKILL_CHON` | Cách chọn mục tiêu |
| `tam_x100` | `x100?` | Tầm dùng |
| `rong_x100` | `x100?` | THANG: bề rộng |
| `ban_kinh_x100` | `x100?` | TRON_*: bán kính |
| `goc_do` | `int?` | NON: góc |
| `so_vung` | `int?` | Số vùng (Thiên Hỏa Phù Trận = 3) |
| `xuyen` | `bool?` | Đi xuyên mọi mục tiêu trên đường |
| `huong_luot` | `enum:HUONG_LUOT?` | LUOT |
| `linh_luc_bp` | `bp` | Tiêu hao theo % Linh lực tối đa |
| `cd_ms` | `ms` |  |
| `van_chieu_ms` | `ms` | 0 = dùng ngay |
| `frame_trung` | `int` | Frame tính sát thương |
| `effects` | `list:ref:effect?` | Chạy theo thứ tự khi thi triển |
| `effects_bi_dong` | `list:ref:effect?` | Luôn có hiệu lực khi đã học (bị động, hoặc phần bị động của chiêu chủ động) |
| `vfx` | `str?` | Trống với kỹ năng bị động |
| `sfx_cast` | `str?` |  |
| `sfx_hit` | `str?` |  |
| `icon` | `str` |  |
| `_ten` | `text` |  |
| `hoc_phi_conghien` | `int` | Cống hiến để học ở Truyền Công Trưởng Lão (v7, thay bí tịch) |

### 4.4 `summon.csv` – Vật triệu hồi của người chơi.

Khóa: `summon_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `summon_id` | `id` |  |
| `ke_thua_lv1_bp` | `bp` | Chỉ số = % của chủ ở cấp 1 |
| `ke_thua_lv10_bp` | `bp` |  |
| `so_luong` | `int` |  |
| `khieu_khich` | `bool` | Quái ưu tiên đánh vật này |
| `biet_danh` | `bool` | Tự đánh mục tiêu của chủ |
| `ai_profile` | `ref:ai_profile` |  |
| `_ten` | `text` |  |

### 4.5 `thien_kiep_the.csv` – 12 thẻ Thiên Kiếp, hiệu ứng tham chiếu effect.

Khóa: `the_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `the_id` | `id` |  |
| `loai` | `enum:THE_LOAI` |  |
| `hiem` | `bool` |  |
| `trong_so` | `int` | Trọng số rút |
| `gioi_han_loai` | `enum:GIOI_HAN_LOAI` |  |
| `gioi_han_so` | `int?` |  |
| `can_ho_phap` | `bool` | Chỉ xuất hiện khi có ≥1 người hộ pháp |
| `cam_o_dot` | `list:int?` | Không xuất hiện ở các đợt này |
| `effects` | `list:ref:effect` |  |
| `icon` | `str` |  |
| `_ten` | `text` |  |

### 4.6 `ai_profile.csv` – Tham số AI dùng chung cho quái, tinh anh, thủ lĩnh, triệu hồi.

Khóa: `ai_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `ai_id` | `id` |  |
| `chu_dong` | `bool` | Tự tấn công người vào tầm phát hiện |
| `tam_phat_hien_x100` | `x100` |  |
| `tam_danh_x100` | `x100` |  |
| `giu_khoang_cach_x100` | `x100` | 0 = áp sát |
| `toc_chay_bp` | `bp` | % tốc chạy gốc của người chơi |
| `chu_ky_danh_ms` | `ms` |  |
| `ban_kinh_tuan_x100` | `x100` |  |
| `nghi_min_ms` | `ms` |  |
| `nghi_max_ms` | `ms` |  |
| `leash_x100` | `x100` | Ra quá khoảng này khỏi tâm khu thì quay về |
| `bo_cuoc_ms` | `ms` | Không gây sát thương quá lâu thì quay về |
| `doi_muc_tieu_bp` | `bp` | Ngưỡng thù để đổi mục tiêu |
| `bay` | `bool` | Đi qua water/low |
| `quay_ve_toc_bp` | `bp` |  |
| `tim_duong_ms` | `ms` | Chu kỳ tính lại A* |
| `_mo_ta` | `text` |  |

### 4.7 `mob_rank.csv` – Hệ số theo hạng quái.

Khóa: `rank`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `rank` | `enum:MOB_RANK` |  |
| `hp_bp` | `bp` | × HP quái gốc |
| `cong_bp` | `bp` |  |
| `thu_bp` | `bp` |  |
| `tu_vi_bp` | `bp` |  |
| `kich_thuoc_bp` | `bp` | Tỉ lệ vẽ |
| `so_con_moi_map` | `int?` |  |
| `hoi_sinh_ms` | `ms?` |  |
| `ky_nang_them` | `list:ref:mob_skill?` |  |
| `bao_ca_map` | `bool` |  |
| `vien_mau` | `str?` |  |
| `khong_che` | `enum:LEN_BOSS` | Cách nhận khống chế |

### 4.8 `mob_skill.csv` – Kỹ năng quái, tinh anh, thủ lĩnh, boss.

Khóa: `mskill_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `mskill_id` | `id` |  |
| `hinh_dang` | `enum:HINH_DANG` |  |
| `tam_x100` | `x100?` |  |
| `rong_x100` | `x100?` |  |
| `ban_kinh_x100` | `x100?` |  |
| `goc_do` | `int?` |  |
| `so_diem` | `int?` | Số điểm rơi (đá rơi, sét…) |
| `canh_bao_ms` | `ms` | Vòng cảnh báo đỏ trước khi trúng |
| `cd_ms` | `ms` |  |
| `effects` | `list:ref:effect` |  |
| `vfx` | `str` |  |
| `_ten` | `text` |  |

### 4.9 `mob.csv` – 50 loại quái thường.

Khóa: `mob_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `mob_id` | `id` |  |
| `map_id` | `ref:map` |  |
| `level` | `int` |  |
| `he` | `enum:HE` |  |
| `ai_profile` | `ref:ai_profile` |  |
| `hp` | `int64` |  |
| `cong` | `int` |  |
| `thu` | `int` |  |
| `tu_vi` | `int64` |  |
| `lt_tb` | `int` | Linh thạch trung bình mỗi con |
| `da_cap` | `int` |  |
| `ky_nang` | `list:ref:mob_skill?` |  |
| `kich_thuoc_bp` | `bp` |  |
| `_ten` | `text` |  |
| `_ngoai_hinh` | `text` |  |

### 4.10 `boss.csv` – 10 boss; chỉ số theo hệ số trên quái cùng level (file 06 mục 5).

Khóa: `boss_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `boss_id` | `id` |  |
| `loai_boss` | `enum:BOSS_LOAI` |  |
| `level` | `int` | 0 = theo cấp đội |
| `he` | `enum:HE` | NONE = đổi theo pha |
| `map_id` | `ref:map?` |  |
| `hp_bp` | `bp` | × HP quái cùng level |
| `cong_bp` | `bp` |  |
| `thu_bp` | `bp` |  |
| `cuong_no_sau_ms` | `ms?` |  |
| `cuong_no_bp_moi_phut` | `bp?` |  |
| `reset_khong_ai_ms` | `ms?` |  |
| `ai_profile` | `ref:ai_profile` |  |
| `trang_thai` | `str` | DUYET / NHAP (chờ cân bằng) |
| `_ten` | `text` |  |
| `_ngoai_hinh` | `text` |  |

### 4.11 `boss_phase.csv` – Pha của boss theo % HP.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `boss_id` | `ref:boss` |  |
| `pha` | `int` |  |
| `hp_tu_bp` | `bp` | Bắt đầu khi HP ≤ giá trị này |
| `he` | `enum:HE` |  |
| `ky_nang` | `list:ref:mob_skill` |  |
| `effects_vao_pha` | `list:ref:effect?` | Chạy một lần khi vào pha |
| `trieu_hoi` | `str?` | mob_id × số lượng, ví dụ MOB_X:3 |
| `_mo_ta` | `text` |  |

### 4.12 `quest.csv` – Khung nhiệm vụ.

Khóa: `quest_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `quest_id` | `id` |  |
| `chuoi` | `enum:QUEST_CHUOI` |  |
| `thu_tu` | `int` |  |
| `level_yc` | `int` |  |
| `quest_truoc` | `ref:quest?` |  |
| `npc_nhan` | `npcref?` | Trống = tự nhận. NPCR_<VAI_TRO> = NPC vai trò đó ở tông của người chơi |
| `npc_tra` | `npcref?` | Trống = tự hoàn thành |
| `tu_dong_nhan_tiep` | `bool` | Xong thì tự nhận nhiệm vụ kế |
| `_ten` | `text` |  |
| `_mo_ta` | `text` |  |

### 4.13 `quest_objective.csv` – Mục tiêu nhiệm vụ: kiểu + đối tượng + số lượng.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `quest_id` | `ref:quest` |  |
| `stt` | `int` |  |
| `loai` | `enum:OBJ_LOAI` |  |
| `doi_tuong` | `str?` | Mã quái/NPC/vật phẩm/map/tính năng tùy loại |
| `so_luong` | `int` |  |
| `map_id` | `mapref?` | Map dẫn đường; SECT_HOME = tông môn của người chơi |
| `x` | `int?` | Ô dẫn đường |
| `y` | `int?` |  |
| `ti_le_roi_bp` | `bp?` | COLLECT_DROP |
| `_mo_ta` | `text` |  |

### 4.14 `quest_reward.csv` – Phần thưởng nhiệm vụ.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `quest_id` | `ref:quest` |  |
| `loai` | `enum:REWARD_LOAI` |  |
| `ma` | `str?` | item_id / currency / unlock_id / skill ô… |
| `so_luong` | `int64` |  |
| `tham_so` | `str?` | EQUIP_GEN: bac=0;o=AO;pham=1 |

### 4.15 `unlock.csv` – Mốc mở tính năng (thay file 02 mục 5 khi code).

Khóa: `unlock_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `unlock_id` | `id` | FEAT_... |
| `level_yc` | `int` |  |
| `quest_yc` | `ref:quest?` | Mở khi hoàn thành nhiệm vụ này (ưu tiên hơn level) |
| `nut_hud` | `str?` | Mã nút HUD bay vào khi mở |
| `thong_bao` | `bool` |  |
| `file_gdd` | `text` | Nơi mô tả chi tiết |
| `_ten` | `text` |  |

### 4.16 `tutorial_step.csv` – Bước hướng dẫn trên màn hình cho tân thủ.

Khóa: `step_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `step_id` | `id` |  |
| `quest_id` | `ref:quest` |  |
| `stt` | `int` |  |
| `kich_hoat` | `enum:TUT_TRIGGER` |  |
| `hanh_dong` | `enum:TUT_HANH_DONG` |  |
| `muc_tieu_ui` | `str?` | Mã nút UI hoặc NPC/map |
| `text_key` | `ref:text` |  |
| `ket_thuc` | `enum:TUT_KET_THUC` |  |
| `timeout_ms` | `ms?` |  |

### 4.17 `npc.csv` – NPC với tọa độ số và chức năng dạng mã.

Khóa: `npc_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `npc_id` | `id` |  |
| `map_id` | `ref:map` |  |
| `x` | `int` |  |
| `y` | `int` |  |
| `huong` | `enum:HUONG` | Sprite 1 hướng: PHAI hoặc lật TRAI |
| `sect_id` | `ref:sect?` | NPC trong tông môn |
| `vai_tro` | `enum:NPC_VAI_TRO?` | Vai trò dùng chung 5 tông (quest gọi NPCR_<vai_tro>) |
| `chuc_nang` | `list:enum:NPC_CHUC_NANG` |  |
| `tham_chieu` | `str?` | shop_id / dungeon / sect… |
| `hien_khi_quest` | `ref:quest?` | Chỉ hiện khi đang làm nhiệm vụ này |
| `_ten` | `text` |  |
| `_ngoai_hinh` | `text` |  |

### 4.18 `map.csv` – Map với level và kích thước dạng số.

Khóa: `map_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `map_id` | `id` |  |
| `loai` | `enum:MAP_LOAI` |  |
| `realm_id` | `ref:realm` |  |
| `level_min` | `int` |  |
| `level_max` | `int` |  |
| `tileset` | `str` |  |
| `rong` | `int` | Ô |
| `cao` | `int` | Ô |
| `_ten` | `text` |  |

### 4.19 `ton_tai.csv` – Thẻ tồn tại: mọi thứ trong game trả lời đủ 10 câu (file 34). Không có thẻ DU thì không được code.

Khóa: `ma`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `ma` | `str` | Mã thực thể |
| `nhom` | `enum:NHOM_TON_TAI` |  |
| `ten` | `text` |  |
| `q1_hinh_hai` | `text` | 1. Trông ra sao |
| `q2_xuat_hien` | `text` | 2. Xuất hiện ở đâu |
| `q3_cach_co` | `text` | 3. Có được bằng cách nào |
| `q4_dieu_kien` | `text` | 4. Điều kiện |
| `q5_cach_dung` | `text` | 5. Người chơi thao tác thế nào |
| `q6_tac_dung` | `text` | 6. Tác dụng bằng số |
| `q7_muc_dich` | `text` | 7. Vì sao tồn tại |
| `vong_lap` | `enum:VONG_LAP` | Vòng lặp phục vụ |
| `q8_vong_doi` | `text` | 8. Vòng đời |
| `q9_lien_ket` | `list:str?` | 9. Liên kết (mã) |
| `q10_gap_lan_dau` | `text` | 10. Gặp lần đầu khi nào |
| `q11_gia_tri_lau_dai` | `text` | 11. Về lâu dài người chơi được gì, dùng tới khi nào |
| `q12_choi_cung` | `enum:CHOI_CUNG` | 12. Chơi một mình hay cần người khác |
| `art_id` | `str?` | Luật art áp dụng (art_spec.csv) |
| `dev_id` | `str?` | Luật dev áp dụng (dev_spec.csv) |
| `level_gap` | `int` | Level gặp lần đầu |
| `trang_thai` | `enum:TRANG_THAI_TT` | DU = đủ, được code; NHAP = có thẻ nhưng số chờ cân bằng; HOAN = để sau; CAT = bỏ |
| `ghi_chu` | `text` |  |

### 4.20 `item_source.csv` – Mọi nguồn có được vật phẩm.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `item_id` | `str` |  |
| `loai_nguon` | `enum:NGUON_LOAI` |  |
| `ma_nguon` | `str` |  |
| `chi_tiet` | `text` |  |

### 4.21 `item_use.csv` – Mọi nơi tiêu/dùng vật phẩm (bán NPC không tính).

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `item_id` | `str` |  |
| `loai_dung` | `enum:DUNG_LOAI` |  |
| `ma_dich` | `str` |  |
| `chi_tiet` | `text` |  |

### 4.22 `recipe.csv` – Công thức luyện đan, luyện khí, chế phù, ghép (file 18).

Khóa: `recipe_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `recipe_id` | `id` |  |
| `nghe` | `enum:NGHE` |  |
| `thanh_pham` | `str` |  |
| `so_luong` | `int` |  |
| `nguyen_lieu` | `list:str` | MA:SO;MA:SO |
| `cap_nghe` | `int` |  |
| `ti_le_goc_bp` | `bp` |  |
| `tinh_luc` | `int` |  |
| `kinh_nghiem` | `int` |  |

### 4.23 `activity.csv` – Hoạt động ngày (file 08).

Khóa: `act_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `act_id` | `id` |  |
| `level_mo` | `int` |  |
| `khung_gio` | `text` |  |
| `hinh_thuc` | `text` |  |
| `luot` | `text` |  |
| `thuong` | `text` |  |
| `npc` | `npcref?` |  |
| `_ten` | `text` |  |

### 4.24 `map_gate.csv` – Cổng nối map (hai chiều).

Khóa: `gate_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `gate_id` | `id` |  |
| `map_a` | `ref:map` |  |
| `x_a` | `int` |  |
| `y_a` | `int` |  |
| `huong_a` | `enum:HUONG4` |  |
| `map_b` | `ref:map` |  |
| `x_b` | `int` |  |
| `y_b` | `int` |  |
| `huong_b` | `enum:HUONG4` |  |
| `kieu` | `enum:GATE_KIEU` |  |
| `level_mo` | `int` |  |
| `hai_chieu` | `bool` |  |
| `_ghi_chu` | `text` |  |

### 4.25 `map_brief.csv` – Bố cục nhiều tầng cao của từng map.

Khóa: `map_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `map_id` | `ref:map` |  |
| `so_tang` | `int` |  |
| `dia_hinh` | `text` |  |
| `tang_0` | `text` |  |
| `tang_1` | `text` |  |
| `tang_2` | `text` |  |
| `tang_3` | `text` | Tầng 3 (map 4 tầng) |
| `so_dao` | `int` |  |
| `so_loi_noi_tang` | `int` |  |
| `linh_mach_tang` | `int?` |  |
| `khu_theo_tang` | `text` |  |
| `thu_linh` | `text` |  |
| `thu_linh_tang` | `int?` |  |
| `tileset_pixellab` | `text` |  |
| `_ten` | `text` |  |

### 4.26 `world_map.csv` – Vị trí map trên bản đồ thế giới 64×40.

Khóa: `map_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `map_id` | `ref:map` |  |
| `vung` | `enum:VUNG` |  |
| `world_x` | `int` |  |
| `world_y` | `int` |  |

### 4.27 `outfit.csv` – v9: trang phục cảnh giới 5 phái × 8 bậc + phàm nhân, lớp AO ghép lên CHR_BODY.

Khóa: `outfit_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `outfit_id` | `str` |  |
| `sect_id` | `str?` |  |
| `bac` | `str?` |  |
| `level_mo` | `str?` |  |
| `dieu_kien` | `str?` | Điều kiện thêm ngoài level (mã chức vị) |
| `kieu_ve` | `str` | NEW vẽ mới | ACC bộ gốc + phụ kiện | RECOLOR đổi màu |
| `goc` | `str?` | Bộ gốc khi kieu_ve ACC/RECOLOR |
| `can_truoc` | `str?` | Mốc phải vẽ xong |
| `sprite_nam` | `str?` |  |
| `sprite_nu` | `str?` |  |
| `gio_ve` | `str?` | Tổng giờ vẽ (2 giới tính nếu là trang phục) |
| `trang_thai_art` | `str?` | DA_VE | NHAP | CHUA_VE |
| `du_phong` | `str?` | Trang phục hiện thay khi chưa có ảnh |
| `giai_doan` | `int?` | Giai đoạn vẽ (1 = 10 bộ đầu) |
| `_mo_ta` | `text` |  |

### 4.28 `sect_rank.csv` – Chức vị tông môn.

Khóa: `rank_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `rank_id` | `id` |  |
| `level_yc` | `int` |  |
| `dieu_kien` | `text` |  |
| `quyen_loi` | `text` |  |
| `hien_thi` | `text` |  |
| `_ten` | `text` |  |

### 4.29 `daily_task.csv` – Mẫu nhiệm vụ ngày (tông môn, truy nã, tổ đội) – file 07 mục 5–7.

Khóa: `task_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `task_id` | `id` |  |
| `chuoi` | `enum:QUEST_CHUOI` |  |
| `dang` | `text` |  |
| `obj_loai` | `enum:OBJ_LOAI` |  |
| `chon_doi_tuong` | `text` | Luật chọn mục tiêu |
| `so_luong` | `int` |  |
| `ti_le_rut_bp` | `bp` |  |
| `thuong_tu_vi_phut` | `int` | Tu vi = số phút treo quy đổi của level |
| `thuong_conghien` | `int` |  |
| `thuong_lt_khoa_x_R` | `int` | LT khóa × chỉ số cảnh giới R |
| `thuong_item` | `text` |  |
| `_mo_ta` | `text` |  |

### 4.30 `event_drop.csv` – Vật phẩm rơi trong sự kiện (thay dòng giữ chỗ EVT_*).

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `event_id` | `str` |  |
| `item_id` | `str` |  |
| `ti_le_bp` | `bp` |  |
| `tran_ngay` | `int` |  |
| `nguon` | `text` |  |

### 4.31 `text.csv` – Mọi chữ hiển thị. Khóa: name.<ID>, desc.<ID>, obj.<quest>.<stt>, tut.<step>…

Khóa: `key`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `key` | `str` |  |
| `vi` | `text` |  |

### 4.32 `sect_profile.csv` – Hồ sơ tông môn: vị trí, tổ sư, bí mật cốt truyện, hệ đạo thân thuộc (file 36).

Khóa: `sect_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `sect_id` | `ref:sect` |  |
| `map_id` | `ref:map` |  |
| `vi_tri` | `text` |  |
| `to_su` | `text` |  |
| `nam_lap` | `int` |  |
| `triet_ly` | `text` |  |
| `dao_than` | `str` | DAO_* thân thuộc |
| `dao_dia` | `text` | Tên đạo địa |
| `hau_mon` | `ref:map` | Bãi nối hậu môn |
| `ho_son_thu` | `text` |  |
| `mau` | `text` |  |
| `kien_truc` | `text` |  |
| `am_nhac` | `text` |  |
| `bi_mat` | `text` |  |
| `vai_cot_truyen` | `text` |  |
| `nhap_mon` | `text` |  |

### 4.33 `sect_zone.csv` – 13 khu chức năng mỗi tông, cùng lưới tọa độ cho 5 tông (file 36).

Khóa: `zone_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `zone_id` | `id` |  |
| `sect_id` | `ref:sect` |  |
| `map_id` | `ref:map` |  |
| `ma_khu` | `enum:KHU_TONG` |  |
| `tang` | `int` | 0 = thấp nhất |
| `x` | `int` | Ô |
| `y` | `int` | Ô |
| `w` | `int` | Ô |
| `h` | `int` | Ô |
| `rank_yc` | `str?` | Chức vị tối thiểu; trống = ai cũng vào |
| `khach` | `bool` | Khách có Khách Khanh Lệnh vào được |
| `co_che` | `text` | Cơ chế bằng số |
| `_ten` | `text` |  |
| `_tong` | `text` |  |

### 4.34 `sect_relation.csv` – Quan hệ ngũ hành giữa 5 tông.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `sect_a` | `ref:sect` |  |
| `sect_b` | `ref:sect` |  |
| `quan_he` | `enum:QUAN_HE` |  |
| `hieu_ung` | `text` |  |
| `_lore` | `text` |  |

### 4.35 `dao_he.csv` – 6 hệ đạo chất Tiên Nghịch (file 37).

Khóa: `dao_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `dao_id` | `id` |  |
| `ten` | `text` |  |
| `realm_mo` | `ref:realm` |  |
| `level_mo` | `int` |  |
| `quest_mo` | `str` |  |
| `sect_than` | `str?` | Phái thân thuộc; trống = không phái nào |
| `tai_nguyen` | `str` |  |
| `vong_lap` | `enum:VONG_LAP` |  |
| `_ban_chat` | `text` |  |
| `_gameplay` | `text` |  |
| `_cot_truyen` | `text` |  |

### 4.36 `dao_cap.csv` – 10 cấp mỗi hệ đạo: điều kiện, chi phí, hiệu ứng bằng số, thay đổi hình ảnh.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `dao_id` | `str` |  |
| `cap` | `int` |  |
| `level_yc` | `int` |  |
| `realm_yc` | `ref:realm` |  |
| `chi_phi` | `list:str` | MA:SO;MA:SO |
| `lt` | `int` | Linh thạch |
| `gio_on_duong` | `int` | Giờ online ôn dưỡng (pháp bảo) |
| `diem_ngo` | `int` | Điểm ngộ cần (ý cảnh) |
| `chi_so` | `str` |  |
| `gia_tri` | `int` |  |
| `hieu_ung` | `text` |  |
| `hien_thi` | `text` | Thay đổi hình ảnh cho art |
| `mo_khoa` | `text` |  |
| `xung_ban_kinh_o` | `int?` | Bán kính xung thần thức (ô) |
| `xung_hoi_ms` | `int?` | Hồi chiêu xung |

### 4.37 `skill_dao.csv` – Thần thông biến hóa theo mốc Ý Cảnh.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `skill_id` | `str` |  |
| `sect_id` | `ref:sect` |  |
| `y_canh_cap` | `int` |  |
| `bien_hoa` | `text` |  |
| `vfx_moi` | `str` |  |
| `_ten` | `text` |  |

### 4.38 `story_arc.csv` – 8 chương cốt truyện GĐ1 theo cảnh giới, gắn hệ đạo và tông.

Khóa: `chuong`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `chuong` | `int` |  |
| `realm_id` | `ref:realm` |  |
| `ten` | `text` |  |
| `boi_canh` | `text` |  |
| `xung_dot` | `text` |  |
| `dao_mo` | `str?` |  |
| `he_lo` | `text` |  |
| `boss_chuong` | `str?` |  |
| `quest_mo` | `str` |  |
| `quest_ket` | `str` |  |
| `tong_vai_tro` | `text` |  |

### 4.39 `dao_lu_cap.csv` – Cấp Duyên đạo lữ.

Khóa: `cap`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `cap` | `int` |  |
| `than_mat_sau_ket` | `int` |  |
| `quyen_loi` | `text` |  |

### 4.40 `cosmetic.csv` – Đồ phô diễn (khung tên, hiệu ứng tên, hào quang, pháp tướng, vệt, khung chat) – không chỉ số.

Khóa: `cos_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `cos_id` | `id` |  |
| `o` | `enum:COS_O` |  |
| `bac` | `int` |  |
| `nguon_loai` | `enum:COS_NGUON` |  |
| `dieu_kien` | `text` |  |
| `item_id` | `str?` | Nếu lấy dạng vật phẩm |
| `_ten` | `text` |  |
| `_hinh` | `text` |  |

### 4.41 `art_spec.csv` – Luật art cho từng loại hình ảnh: kích thước, khung, bảng màu, mẫu chuẩn, PixelLab, đúng/sai (file 38).

Khóa: `art_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `art_id` | `id` |  |
| `ten` | `text` |  |
| `kich_thuoc` | `text` |  |
| `huong` | `text` |  |
| `khung_hinh` | `text` | Số frame từng hoạt ảnh |
| `bang_mau` | `text` |  |
| `vien` | `text` |  |
| `goc_nhin` | `text` |  |
| `neo` | `text` | Điểm neo/pivot |
| `dat_ten_file` | `text` |  |
| `mau_chuan` | `text` | Mã ảnh mẫu trong art_ref.csv |
| `pixellab` | `text` | Công cụ + tham số |
| `dung` | `text` | Tiêu chí đạt |
| `sai` | `text` | Lỗi bị trả về |
| `kiem` | `text` | Cách kiểm |

### 4.42 `art_ref.csv` – Đường dẫn ảnh mẫu đã duyệt trong dự án; Claude Code điền duong_dan ở bước T1.

Khóa: `ref_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `ref_id` | `id` |  |
| `art_id` | `str` |  |
| `mo_ta` | `text` |  |
| `duong_dan` | `text` | Điền khi tích hợp |
| `trang_thai` | `text` | CHO_DIEN / DA_DIEN |

### 4.43 `dev_spec.csv` – Luật dev cho từng hệ thống: module, bảng, máy trạng thái, gói tin, server quyết gì, cấm gì, test chấp nhận (file 38).

Khóa: `dev_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `dev_id` | `id` |  |
| `ten` | `text` |  |
| `module` | `text` | Namespace C# |
| `bang` | `text` |  |
| `may_trang_thai` | `text` |  |
| `goi_tin` | `text` |  |
| `server_quyet` | `text` |  |
| `client_chi` | `text` |  |
| `cam` | `text` |  |
| `test_chap_nhan` | `text` | Cho/Khi/Thì |
| `log` | `text` |  |
| `file_gdd` | `text` |  |

### 4.44 `realm_quyen_loi.csv` – Lên cảnh giới này được làm gì, quyền lợi gì, chơi cùng ai, mất bao lâu (file 38).

Khóa: `realm_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `realm_id` | `ref:realm` |  |
| `ten` | `text` |  |
| `gio_choi_uoc` | `text` | Giờ chơi quy đổi để qua |
| `mo_map` | `text` |  |
| `mo_he` | `text` |  |
| `mo_tinh_nang` | `text` |  |
| `mo_hoat_dong` | `text` |  |
| `chuc_vi_tong` | `text` |  |
| `ngoai_hinh` | `text` |  |
| `dong_doi` | `text` |  |
| `muc_tieu_ngan` | `text` |  |
| `muc_tieu_dai` | `text` |  |

### 4.45 `boss_value.csv` – Săn boss có đáng không: phần thưởng kỳ vọng so với cày bãi cùng thời gian (file 38).

Khóa: `boss_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `boss_id` | `str` |  |
| `cap` | `int` |  |
| `lich` | `text` |  |
| `so_nguoi` | `text` |  |
| `phut` | `int` | Phút gồm chờ + đánh |
| `lt_cay_cung_thoi_gian` | `int` |  |
| `lt_ky_vong_dong` | `int` |  |
| `lt_ky_vong_vang` | `int` |  |
| `doc_quyen` | `text` | Thứ chỉ boss mới cho |
| `he_so_dang` | `text` | Thưởng boss / cày cùng thời gian |
| `ket_luan` | `text` |  |

### 4.46 `kiem_cheo.csv` – Khẳng định kiểm chéo cho 2–3 AI (file 39).

Khóa: `kc_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `kc_id` | `id` |  |
| `nhom` | `text` |  |
| `khang_dinh` | `text` |  |
| `cach_kiem` | `text` |  |
| `file` | `text` |  |
| `ai` | `text` | A/B/C |

### 4.47 `sect.csv` – 5 phái: hệ, kiểu đánh, vũ khí, tiềm năng chính, 2 nhánh chân truyền, hệ số v9 từ mô phỏng.

Khóa: `sect_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `sect_id` | `str` |  |
| `ten` | `text` |  |
| `he` | `str` |  |
| `kieu_danh` | `str?` |  |
| `vu_khi` | `text` |  |
| `tiem_nang_chinh` | `str?` |  |
| `chan_truyen_a` | `text` |  |
| `chan_truyen_b` | `text` |  |
| `danh_thuong_bp` | `int?` | Hệ số đánh thường của phái (v9) |
| `toc_chay_bp` | `int?` | Tốc chạy so với chuẩn (cận chiến 11000) |

### 4.48 `fashion_slot.csv` – Ô ghép lớp nhân vật: thứ tự vẽ, neo, cách vẽ.

Khóa: `slot_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `slot_id` | `str` |  |
| `ten` | `text` |  |
| `lop_z` | `int?` | Thứ tự vẽ: nhỏ vẽ trước (dưới) |
| `neo` | `text` | Điểm neo pixel trong khung 96×96 của CHR_BODY |
| `hoat_anh` | `text` |  |
| `cach_lam` | `text` |  |
| `gio_ve_moi_mon` | `int?` | Giờ vẽ ước tính mỗi món, 1 giới tính |

### 4.49 `fashion_piece.csv` – Mọi món ngoại hình (trang phục cảnh giới, thời trang, mặt nạ, vũ khí, lưng, mũ, hào quang, tọa kỵ) và ô của nó.

Khóa: `piece_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `piece_id` | `str` |  |
| `slot_id` | `str` |  |
| `gioi` | `str?` |  |
| `sect_id` | `str?` |  |
| `kieu_ve` | `str` | NEW vẽ mới | ACC bộ gốc + phụ kiện | RECOLOR đổi màu |
| `goc` | `str?` | Bộ gốc khi kieu_ve ACC/RECOLOR |
| `pack_id` | `str` | Gói nội dung chứa món |
| `chi_so` | `str?` | Chỉ số buff (ATK/HP/TU_VI/ROI_DO) hoặc STAT |
| `gia_tri_bp` | `int?` | Giá trị buff, bp |
| `gio_ve` | `int?` | Tổng giờ vẽ (2 giới tính nếu là trang phục) |
| `sprite` | `text` |  |
| `_ten` | `text` |  |
| `_hinh` | `text` |  |

### 4.50 `fashion_set.csv` – Bộ thời trang sự kiện: buff 2/3/4 món.

Khóa: `set_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `set_id` | `str` |  |
| `ten` | `text` |  |
| `pack_id` | `str` | Gói nội dung chứa món |
| `mon` | `str` | Danh sách piece_id, cách nhau ; |
| `buff_2` | `str?` | Buff khi mặc đủ 2 món (CHI_SO:bp) |
| `buff_3` | `str?` | Buff 3 món |
| `buff_4` | `str?` | Buff 4 món |
| `han` | `text` |  |

### 4.51 `fashion_collection.csv` – Mốc sưu tầm thời trang vĩnh viễn.

Khóa: `moc`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `moc` | `int` | Số món vĩnh viễn khác nhau cần có |
| `buff` | `str?` |  |
| `danh_hieu` | `text` |  |
| `cach_tinh` | `text` |  |

### 4.52 `fashion_cap.csv` – Trần tổng buff từ thời trang.

Khóa: `chi_so`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `chi_so` | `str` | Chỉ số buff (ATK/HP/TU_VI/ROI_DO) hoặc STAT |
| `tran_bp` | `int?` | Trần tổng buff thời trang |
| `ghi_chu` | `text` |  |

### 4.53 `content_pack.csv` – Gói nội dung: đơn vị thêm sự kiện/món mới không sửa code.

Khóa: `pack_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `pack_id` | `str` | Gói nội dung chứa món |
| `loai` | `str` |  |
| `ten` | `text` |  |
| `bat_dau` | `str?` | MM-DD giờ server |
| `ket_thuc` | `str?` | MM-DD |
| `event_id` | `str?` |  |
| `shop_id` | `str?` |  |
| `set_id` | `str?` |  |
| `mon` | `str` | Danh sách piece_id, cách nhau ; |
| `trang_thai` | `str?` | Buff làm điều kiện |

### 4.54 `combo.csv` – Phối hợp chiêu nội phái và phản ứng ngũ hành tương sinh giữa 2 người.

Khóa: `combo_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `combo_id` | `str` |  |
| `loai` | `str` |  |
| `sect_dat` | `str?` | Phái đặt trạng thái |
| `skill_dat` | `str?` | Chiêu đặt trạng thái (ANY = bất kỳ) |
| `trang_thai` | `str?` | Buff làm điều kiện |
| `sect_an` | `str?` | Phái ăn combo |
| `skill_an` | `str?` | Chiêu ăn combo |
| `effect_thuong` | `str?` | Effect thưởng (đã gắn vào chiêu ăn) |
| `gia_tri_lv1` | `int?` |  |
| `gia_tri_lv10` | `int?` |  |
| `tieu_hao` | `int?` | 1 = xóa trạng thái sau đòn (CONSUME_BUFF) |
| `cua_so_ms` | `str?` | Thời gian trạng thái tồn tại = cửa sổ bấm |
| `nhip_ms` | `str?` | Combo lặp tối đa 1 lần mỗi nhịp này |
| `thu_tu_bam` | `text` |  |
| `vfx_phan_ung` | `str?` |  |
| `sfx_phan_ung` | `str?` |  |
| `cach_day` | `text` |  |
| `_ten` | `text` |  |
| `_vi_sao_hay` | `text` |  |
| `loi_ich_uoc_tinh` | `text` |  |

### 4.55 `vfx_spec.csv` – Đặc tả hiệu ứng top-down cho mọi chiêu chủ động, chiêu quái/boss, phản ứng combo.

Khóa: `vfx_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `vfx_id` | `str` |  |
| `nguon` | `str` |  |
| `loai` | `str` |  |
| `hinh` | `str` | Hình vùng hiển thị |
| `kich_thuoc_o` | `str?` | Kích thước theo ô (1 ô = 64 px, khớp tile 64×64) |
| `mo_ta_vung` | `text` |  |
| `canh_bao_ms` | `str?` | Thời gian vùng cảnh báo trước khi gây sát thương |
| `mau_chinh` | `str?` |  |
| `mau_phu` | `str?` |  |
| `lop` | `str?` | Lớp vẽ: DECAL_DAT dưới nhân vật | TREN_NHAN_VAT |
| `frame_trung` | `text` |  |
| `hit_stop_ms` | `int?` | Dừng hình khi trúng (cảm giác đòn) |
| `rung_man_px` | `int?` | Biên độ rung màn |
| `so_sat_thuong` | `str?` | Kiểu số sát thương bay lên |
| `khung_hinh` | `text` |  |
| `do_ro` | `text` | Độ trong suốt theo người nhìn |
| `am_thanh` | `str?` |  |
| `_ten` | `text` |  |

### 4.56 `bo_di_mat_gi.csv` – Đồ thị bỏ đi thì mất gì cho mọi thẻ tồn tại (sinh tự động).

Khóa: `ma`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `ma` | `str` |  |
| `nhom` | `str?` |  |
| `so_phu_thuoc` | `int?` | Số dòng dữ liệu khác tham chiếu tới thẻ này |
| `so_noi_toi` | `int?` | Số thứ thẻ này nối tới |
| `bo_di_mat` | `text` | Bỏ đi thì mất gì (sinh từ đồ thị tham chiếu) |
| `muc_do` | `str` | CAO ≥5 phụ thuộc | VUA 1–4 | THAP 0 (chỉ mất tác dụng của chính nó) |

### 4.57 `item_effect.csv` – Tác dụng vật phẩm dùng được (thuốc) bằng effect.

Khóa: `item_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `item_id` | `str` |  |
| `effects` | `str` | Effect khi dùng |
| `hoi_chieu_ms` | `int?` | Hồi chiêu sau khi dùng |
| `nhom_hoi_chieu` | `str?` | Món cùng nhóm dùng chung hồi chiêu |

### 4.58 `cuong_hoa_bac.csv` – Hệ số phí cường hóa theo bậc trang bị (v9, mô phỏng kinh tế).

Khóa: `bac`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `bac` | `int` |  |
| `he_so_phi_x10` | `int?` | Hệ số phí cường hóa ×10 (v9) |
| `he_so_cu_x10` | `int?` | Hệ số cũ (bậc+1)×10, để so sánh |
| `ghi_chu` | `text` |  |

### 4.59 `sect_identity.csv` – Bản sắc 5 phái: mục tiêu và kết quả mô phỏng (thang 0–10).

Khóa: `sect_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `sect_id` | `str` |  |
| `muc_tieu_don` | `str?` |  |
| `muc_tieu_don_quai` | `str?` |  |
| `muc_tieu_song` | `str?` |  |
| `muc_tieu_khong` | `str?` |  |
| `muc_tieu_ho_tro` | `str?` |  |
| `mo_phong_don` | `str?` |  |
| `mo_phong_don_quai` | `str?` |  |
| `mo_phong_song` | `str?` |  |
| `mo_phong_khong` | `str?` |  |
| `mo_phong_ho_tro` | `str?` |  |
| `dps_boss_tb` | `str?` |  |
| `quai_moi_phut_tb` | `str?` |  |
| `mat_mau_pct_phut` | `str?` |  |
| `he_so_don` | `str?` |  |
| `he_so_dien_rong` | `str?` |  |

### 4.60 `pvp_he_so.csv` – Hệ số sát thương PvP theo phái × mốc level (nội suy giữa mốc).

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `sect_id` | `str?` |  |
| `level` | `int?` |  |
| `he_so_bp` | `int?` |  |
| `ghi_chu` | `text` |  |

### 4.61 `pvp_matrix.csv` – Tỉ lệ thắng PvP từng cặp phái theo level (mô phỏng).

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `level` | `int?` |  |
| `sect_a` | `str?` |  |
| `sect_b` | `str?` |  |
| `ti_le_thang_a` | `str?` |  |
| `giay_tb` | `str?` |  |
| `quan_he` | `str?` |  |

### 4.62 `team_sim.csv` – Đội 5 người: cùng phái vs đủ ngũ hành.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `level` | `int?` |  |
| `doi` | `text` |  |
| `dps_boss` | `str?` |  |
| `song_tuong_doi` | `str?` |  |
| `dap_quai_phut` | `str?` |  |

### 4.63 `econ_sim.csv` – Mô phỏng kinh tế theo kiểu người chơi × cảnh giới.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `arch` | `str?` |  |
| `canh_gioi` | `text` |  |
| `so_ngay` | `str?` |  |
| `lt_vao` | `str?` |  |
| `ty_le_ra_vao` | `str?` | LT tiêu / LT kiếm (mục tiêu 0,85–0,97) |
| `thuoc_pct` | `str?` |  |
| `cuong_hoa_pct` | `str?` |  |
| `he_dao_pct` | `str?` |  |
| `gia_toc_pct` | `str?` |  |
| `dong_phu_pct` | `str?` |  |
| `khac_pct` | `str?` |  |
| `boss_pct_vao` | `str?` |  |
| `ton_cuoi_ngay_thu_nhap` | `str?` |  |
| `cuong_hoa_dat` | `str?` |  |
| `cuong_hoa_khuyen` | `str?` |  |
| `he_dao_cap` | `str?` |  |
| `dong_phu` | `str?` |  |

### 4.64 `econ_thuoc.csv` – Tiền thuốc so với thu nhập (luật ≤ 15%).

Khóa: `canh_gioi`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `canh_gioi` | `text` |  |
| `thuoc_moi_gio` | `str?` |  |
| `thu_nhap_gio` | `str?` |  |
| `ty_le` | `str?` |  |
| `ty_le_can_chien_max` | `str?` | Phái mất máu nhiều nhất: tiền thuốc / thu nhập (≤ 0,15) |

### 4.65 `econ_quai_nguy_hiem.csv` – Hệ số sát thương quái thường theo cảnh giới (v9).

Khóa: `canh_gioi`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `canh_gioi` | `text` |  |
| `he_so_sat_thuong_quai_thuong` | `str?` |  |
| `mat_mau_rong_pct_phut_tb` | `str?` |  |
| `mat_mau_rong_pct_phut_can_chien_max` | `str?` |  |

### 4.66 `tinh_luyen.csv` – Tinh luyện dòng phụ cấp 1–5 (file 04 §5; v10.1 thêm phí theo giờ thu nhập).

Khóa: `cap`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `cap` | `int` |  |
| `ti_le_bp` | `str?` |  |
| `that_bai` | `str?` |  |
| `stn_tinhluyen` | `int?` |  |
| `gio_thu_nhap_moi_lan` | `str?` |  |
| `tang_gia_tri_bp` | `int?` |  |
| `ky_vong_gio` | `str?` |  |

### 4.67 `tinh_luyen_luat.csv` – Luật Tinh Luyện (v10.1).

Khóa: `khoa`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `khoa` | `str` |  |
| `gia_tri` | `text` |  |
| `ghi_chu` | `text` |  |

### 4.68 `dong_phu.csv` – Dòng phụ trang bị (file 04 §2.4, v10.1 đưa vào CSV).

Khóa: `dong_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `dong_id` | `str` |  |
| `ten` | `text` |  |
| `o_ra` | `str?` |  |
| `max_bac1` | `int?` |  |
| `max_bac7` | `int?` |  |
| `don_vi` | `str?` |  |
| `chi_pve` | `int?` |  |

### 4.69 `dong_phu_luat.csv` – Luật tẩy dòng phụ (v10.1).

Khóa: `khoa`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `khoa` | `str` |  |
| `gia_tri` | `text` |  |
| `ghi_chu` | `text` |  |

### 4.70 `gift_code_loai.csv` – Loại gift code + trần quà (v10.1).

Khóa: `loai`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `loai` | `str` |  |
| `ten` | `text` |  |
| `luot_moi_tk` | `int?` |  |
| `han_ngay` | `int?` | Hạn của dòng bán (0 = vĩnh viễn) – theo han_su_dung |
| `tran_gio_thu_nhap` | `int?` |  |
| `qua_mau` | `str?` |  |
| `khi_nao` | `str?` |  |

### 4.71 `gift_code_luat.csv` – Luật gift code (v10.1).

Khóa: `khoa`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `khoa` | `str` |  |
| `gia_tri` | `text` |  |
| `ghi_chu` | `text` |  |

### 4.72 `boss_object.csv` – Thực thể boss triệu hồi (v10.1).

Khóa: `obj_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `obj_id` | `str` |  |
| `loai` | `str` |  |
| `boss_id` | `str?` |  |
| `hp_pct_boss_bp` | `int?` |  |
| `cong_pct_boss_bp` | `int?` |  |
| `ai_profile` | `str?` |  |
| `chet_khi_boss_chet` | `int?` |  |
| `_ten` | `text` |  |
| `_mo_ta` | `text` |  |

### 4.73 `tam_ma_phai.csv` – Hệ số bóng Tâm Ma riêng (phái, kiếp) (v10, từ mô phỏng).

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `sect_id` | `str?` |  |
| `den_realm` | `str?` |  |
| `he_so_bong_bp` | `str?` |  |
| `ghi_chu` | `text` |  |

### 4.74 `su_kien_xu.csv` – Xu sự kiện mỗi ngày (dùng cho mọi sự kiện).

Khóa: `khoa`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `khoa` | `str` |  |
| `gia_tri` | `text` |  |
| `ghi_chu` | `text` |  |

### 4.75 `han_su_dung.csv` – Các mức hạn dùng và giá so với vĩnh viễn.

Khóa: `han_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `han_id` | `str` |  |
| `so_ngay` | `int?` | Số ngày (0 = vĩnh viễn) |
| `ti_le_gia_bp` | `int?` | Giá so với giá vĩnh viễn |
| `cach_nhan` | `text` |  |
| `ghi_chu` | `text` |  |

### 4.76 `fashion_roll.csv` – Chỉ số ngẫu nhiên của mặt nạ / ngoại hình vũ khí sự kiện (tỉ lệ công khai).

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `roll_id` | `str?` |  |
| `chi_so` | `str?` | Chỉ số buff (ATK/HP/TU_VI/ROI_DO) hoặc STAT |
| `trong_so_dong` | `int?` | Trọng số chọn dòng chỉ số |
| `pham` | `str?` |  |
| `ten_pham` | `text` |  |
| `ti_le_pham_bp` | `int?` | Tỉ lệ phẩm (công khai) |
| `gia_tri_min_bp` | `int?` | Giá trị nhỏ nhất của phẩm |
| `gia_tri_max_bp` | `int?` | Giá trị lớn nhất |
| `tay_gia_tri_xu` | `int?` | Giá tẩy giá trị (giữ dòng) |
| `doi_dong_xu` | `int?` | Giá đổi dòng |
| `tien_te_tay` | `text` |  |
| `cong_khai` | `text` |  |

### 4.77 `deco_theme.csv` – Chủ đề trang trí theo mùa lễ.

Khóa: `theme_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `theme_id` | `str` |  |
| `pack_id` | `str` | Gói nội dung chứa món |
| `ten` | `text` |  |
| `mo_ta` | `text` |  |
| `thoi_tiet_vfx` | `text` |  |
| `nhac` | `str?` |  |
| `mau_lut` | `str?` |  |
| `lut_file` | `str?` |  |
| `gio_ve` | `int?` | Tổng giờ vẽ (2 giới tính nếu là trang phục) |

### 4.78 `deco_prop.csv` – Đạo cụ trang trí theo chủ đề × loại chỗ.

Khóa: `prop_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `prop_id` | `str` |  |
| `theme_id` | `str?` |  |
| `loai_cho` | `str?` | Loại điểm DECO_SLOT |
| `ten` | `text` |  |
| `sprite` | `text` |  |
| `kich_thuoc` | `text` |  |
| `gio_ve` | `int?` | Tổng giờ vẽ (2 giới tính nếu là trang phục) |
| `mo_ta` | `text` |  |

### 4.79 `deco_quota.csv` – Số điểm trang trí mỗi map theo loại chỗ.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `map_id` | `str?` |  |
| `loai_cho` | `str?` | Loại điểm DECO_SLOT |
| `so_cho` | `int?` | Số điểm đặt trên map |
| `ghi_chu` | `text` |  |

### 4.80 `lich_ngay.csv` – Lịch khung giờ hoạt động trong ngày/tuần.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `ngay` | `str?` |  |
| `gio` | `str?` |  |
| `phut` | `int?` |  |
| `act_id` | `str?` |  |
| `quy_mo` | `str?` | SERVER | TONG | GIA_TOC | PHONG |
| `uoc_ccu_bp` | `int?` | Ước % người online tham gia |
| `ghi_chu` | `text` |  |

### 4.81 `doat_bao_rule.csv` – Luật Huyết Hoang Đoạt Bảo.

Khóa: `khoa`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `khoa` | `str` |  |
| `gia_tri` | `text` |  |
| `ghi_chu` | `text` |  |

### 4.82 `chieu_van.csv` – Chiêu Văn: hiệu ứng, giá trị cấp 1→5, hình dạng/phái được khắc.

Khóa: `cv_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `cv_id` | `str` |  |
| `ten` | `text` |  |
| `hieu_ung` | `text` |  |
| `gia_tri_cap1_bp` | `int?` | Giá trị cấp 1 |
| `gia_tri_cap5_bp` | `int?` | Giá trị cấp 5 |
| `hinh_dang_ap_dung` | `text` |  |
| `phai_cho_phep` | `text` |  |
| `vfx_tham_so` | `text` |  |
| `pvp_he_so_bp` | `int?` | Hệ số trong PvP |
| `ghi_chu` | `text` |  |
| `he_so_quy_doi_bp` | `int?` |  |
| `diem_suc_manh_bp` | `int?` |  |

### 4.83 `chieu_khieu.csv` – Khiếu chiêu: điều kiện mở.

Khóa: `khieu`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `khieu` | `int` |  |
| `dieu_kien` | `text` | Điều kiện thêm ngoài level (mã chức vị) |
| `gia_tri` | `text` |  |
| `mo_ta` | `text` |  |
| `tran_tong_bp` | `int?` | Trần tổng mọi Chiêu Văn |
| `ghep` | `text` |  |

### 4.84 `agent_skill.csv` – Agent skill và subagent cho Claude Code (file 46).

Khóa: `ma`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `ma` | `str` |  |
| `ten` | `text` |  |
| `loai` | `str` |  |
| `dung_khi` | `text` |  |
| `lam_gi` | `text` |  |
| `cong_kiem` | `text` |  |
| `luot` | `int?` |  |

### 4.85 `cam_nang_trang.csv` – Trang cẩm nang người chơi và nguồn dữ liệu (file 44).

Khóa: `trang_id`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `trang_id` | `str` |  |
| `ten` | `text` |  |
| `noi_dung` | `text` |  |
| `nguon_du_lieu` | `text` |  |

### 4.86 `ket_dan_pham.csv` – Phẩm Kết Đan theo % máu còn sau kiếp.

Khóa: `pham`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `pham` | `int` |  |
| `hp_con_pct_min` | `str?` | % máu còn tối thiểu sau đợt 6 để đạt phẩm |
| `thuong_hp_bp` | `int?` | HP tối đa thêm vĩnh viễn |
| `thien_tuong_id` | `str?` |  |
| `thong_bao_server` | `int?` |  |
| `tay_dan` | `text` |  |

### 4.87 `kiep_sim.csv` – Mô phỏng Thiên Kiếp + Tâm Ma (file 47).

Khóa: `den_realm`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `den_realm` | `str` |  |
| `canh_gioi` | `text` |  |
| `k_R_bp` | `str?` |  |
| `tam_ma_hs_bp` | `str?` | Chỉ số bóng so với người chơi |
| `co_chuan_bi` | `str?` | Tỉ lệ qua kiếp có chuẩn bị |
| `khong_chuan_bi` | `str?` | Tỉ lệ qua kiếp không chuẩn bị |
| `qua_set_co_chuan_bi` | `str?` |  |
| `thang_tam_ma_khi_qua_set` | `str?` |  |
| `co_chuan_bi_KIM` | `str?` |  |
| `co_chuan_bi_THO` | `str?` |  |
| `co_chuan_bi_HOA` | `str?` |  |
| `co_chuan_bi_THUY` | `str?` |  |
| `co_chuan_bi_MOC` | `str?` |  |
| `hp_con_tb_pct` | `str?` |  |
| `pham_1_pct` | `str?` |  |
| `pham_2_pct` | `str?` |  |
| `pham_3_pct` | `str?` |  |
| `pham_4_pct` | `str?` |  |
| `pham_5_pct` | `str?` |  |
| `pham_6_pct` | `str?` |  |
| `pham_7_pct` | `str?` |  |
| `pham_8_pct` | `str?` |  |
| `pham_9_pct` | `str?` |  |

### 4.88 `chieu_van_pvp_test.csv` – Một phái có Chiêu Văn, 4 phái không: tỉ lệ thắng PvP.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `level` | `str?` |  |
| `sect_id` | `str?` |  |
| `khong_chieu_van` | `str?` |  |
| `them_100` | `str?` |  |
| `them_pvp` | `str?` |  |

### 4.89 `playtest_moc.csv` – Thử chơi: ngày tới từng cảnh giới.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `arch` | `str?` |  |
| `sect_id` | `str?` |  |
| `ngay_R1` | `str?` |  |
| `ngay_R2` | `str?` |  |
| `ngay_R3` | `str?` |  |
| `ngay_R4` | `str?` |  |
| `ngay_R5` | `str?` |  |
| `ngay_R6` | `str?` |  |
| `ngay_R7` | `str?` |  |
| `level_ngay_30` | `str?` |  |
| `level_ngay_90` | `str?` |  |
| `tong_lan_do_kiep` | `str?` |  |
| `lan_truot` | `str?` |  |
| `ngay_lv63` | `str?` |  |
| `sao_tinh_luyen_260` | `str?` |  |
| `luot_tay_260` | `str?` |  |

### 4.90 `playtest_kinhte.csv` – Thử chơi: kinh tế theo cảnh giới.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `arch` | `str?` |  |
| `sect_id` | `str?` |  |
| `canh_gioi` | `text` |  |
| `so_ngay` | `int?` | Số ngày (0 = vĩnh viễn) |
| `tieu_tren_kiem` | `str?` | LT tiêu / LT kiếm |
| `thuoc_pct` | `str?` |  |
| `cuong_hoa_pct` | `str?` |  |
| `tinh_luyen_pct` | `str?` |  |
| `tay_dp_pct` | `str?` |  |
| `ton_cuoi_ngay_thu_nhap` | `str?` |  |

### 4.91 `playtest_kiep.csv` – Thử chơi: số lần độ kiếp mỗi cảnh giới.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `arch` | `str?` |  |
| `sect_id` | `str?` |  |
| `den` | `text` |  |
| `so_lan` | `int?` |  |

### 4.92 `playtest_sukien.csv` – Thử chơi: kết quả từng sự kiện.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `arch` | `str?` |  |
| `sect_id` | `str?` |  |
| `pack_id` | `str` | Gói nội dung chứa món |
| `ngay_tham_gia` | `str?` |  |
| `xu_con` | `str?` |  |
| `ban_3_ngay_tich` | `str?` |  |
| `mat_na_pham` | `text` |  |
| `lan_tay` | `str?` |  |
| `ngay_dat_pham_muon` | `text` |  |
| `trang_phuc` | `text` |  |

### 4.93 `playtest_doatbao.csv` – Thử chơi: Huyết Hoang Đoạt Bảo.

Không có khóa đơn (nhiều dòng cho một đối tượng).

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `arch` | `str?` |  |
| `sect_id` | `str?` |  |
| `phien` | `str?` |  |
| `ti_le_rut` | `str?` |  |
| `tan_hon` | `str?` |  |
| `chieu_van` | `str?` |  |
| `lt_moi_phien` | `str?` |  |
| `lt_moi_gio_quy_doi` | `str?` |  |
| `gap_cay_cung_thoi_gian` | `str?` |  |

## 5. Danh sách enum

| Enum | Giá trị |
| --- | --- |
| `HE` | `KIM`, `MOC`, `THUY`, `HOA`, `THO`, `NONE` |
| `STAT` | `HP`, `MP`, `ATK`, `DEF`, `HIT`, `EVA`, `CRIT`, `CRIT_DMG`, `CRIT_RES`, `PEN`, `LIFESTEAL`, `ELEM_ATK`, `DMG_UP`, `DMG_DOWN`, `MOVE_SPD`, `CAST_SPD`, `HP_REGEN`, `MP_REGEN`, `HP_REGEN_COMBAT`, `HEAL_UP`, `HEAL_RECV`, `CD_REDUCE`, `AOE_DMG_UP`, `DOT_DMG_UP`, `CC_DUR_UP`, `RANGE_UP`, `ZONE_RADIUS_UP`, `REFLECT_MELEE`, `THUNDER_RES`, `EXP_GAIN`, `POISON_HEAL_CUT`, `ALL_CORE` |
| `STAT_SO` | `HP`, `MP`, `ATK`, `DEF`, `HIT`, `EVA`, `ELEM_ATK` |
| `EFFECT_LOAI` | `DAMAGE`, `HEAL`, `HEAL_MAXHP`, `HEAL_MP_MAX`, `SHIELD`, `SHIELD_MAXHP`, `APPLY_BUFF`, `STAT_MOD`, `DASH`, `LEAP`, `KNOCKBACK`, `PULL`, `ZONE`, `SUMMON`, `REVIVE`, `BONUS_VS_BUFF`, `SKILL_ADD_EFFECT`, `PASSIVE_TRIGGER`, `CLEANSE`, `KIEP_BLOCK_BOLT`, `KIEP_WAVE_DMG_MOD`, `KIEP_CHARGE_NEXT`, `KIEP_REROLL`, `KIEP_GAMBLE`, `KIEP_HP_COST_MAX`, `KIEP_HP_COST_CUR`, `KIEP_PERMA_HPMAX`, `KIEP_LAST_STAND`, `KIEP_HOPHAP_DMG_DOWN`, `CONSUME_BUFF`, `HEAL_FLAT`, `HEAL_MP_FLAT` |
| `EFFECT_MUC_TIEU` | `TARGET`, `SELF`, `AREA_ENEMY`, `AREA_ALLY`, `ALLY_SINGLE`, `DEAD_ALLY`, `ATTACKER`, `TAM_MA` |
| `DIEU_KIEN` | `NONE`, `FIRST_HIT`, `TARGET_HAS_BUFF`, `SELF_HAS_BUFF`, `TARGET_HAS_BUFF_ALLY`, `HP_BELOW`, `HP_NOT_BELOW`, `NO_DEAD_ALLY`, `ON_KIEP_SUCCESS` |
| `KIEU_ST` | `DIRECT`, `DOT_THIEU`, `DOT_DOC`, `DOT_MAU`, `TRUE` |
| `TRIGGER` | `NONE`, `ON_BASIC_ATTACK`, `ON_HIT_TAKEN_MELEE`, `ON_BREAK`, `ON_EXPIRE`, `ON_HP_BELOW` |
| `ZONE_HINH` | `TRON_DIEM`, `TRON_QUANH`, `DUONG_LUOT`, `DIEM_BAT_DAU` |
| `SKILL_O` | `A01`, `A02`, `A03`, `A04`, `A05`, `A06a`, `A06b`, `A07`, `A08`, `P01`, `P02`, `P03a`, `P03b`, `P04` |
| `SKILL_LOAI` | `CHU_DONG`, `BI_DONG` |
| `HINH_DANG` | `DON`, `THANG`, `NON`, `TRON_QUANH`, `TRON_DIEM`, `LUOT`, `BUFF`, `HOI`, `TRIEU_HOI`, `BI_DONG` |
| `SKILL_CHON` | `ENEMY`, `SELF`, `ALLY_OR_SELF`, `PARTY`, `DEAD_ALLY`, `POINT` |
| `HUONG_LUOT` | `TOI`, `LUI` |
| `CHAN_TRUYEN` | `A`, `B` |
| `BUFF_NHOM` | `KHONG_CHE`, `GAY_HAI`, `TANG`, `GIAM`, `DAC_BIET` |
| `TOT_XAU` | `TOT`, `XAU` |
| `LUAT_GAN_LAI` | `LAM_MOI`, `CONG_TANG`, `LAY_LON` |
| `LEN_BOSS` | `BINH_THUONG`, `DOI_THANH_CHAM_50`, `MIEN` |
| `TICK_LOAI` | `NONE`, `DMG_PCT_ATK`, `DMG_PCT_HPMAX`, `HEAL_PCT_ATK` |
| `THE_LOAI` | `AN_TOAN`, `CHIEN_LUOC`, `MAO_HIEM` |
| `GIOI_HAN_LOAI` | `NONE`, `MOI_LUOT`, `MOI_KIEP`, `MOI_CANH_GIOI` |
| `QUEST_CHUOI` | `TAN_THU`, `CHINH`, `TONG_NGAY`, `TO_DOI_NGAY`, `TRUY_NA`, `NHANH` |
| `OBJ_LOAI` | `TALK`, `KILL`, `COLLECT_DROP`, `PICKUP`, `EQUIP_ANY`, `BUY`, `USE_ITEM`, `REACH`, `MEDITATE`, `BREAKTHROUGH`, `LEVEL`, `CHOOSE_SECT`, `LEARN_SKILL`, `ADD_POTENTIAL`, `MOUNT`, `CAPTURE_PET`, `CLEAR_DUNGEON`, `TOWER_FLOOR`, `JOIN_PARTY`, `JOIN_GUILD`, `CRAFT_PILL`, `BOSS_PARTICIPATE`, `REGISTER_EVENT`, `HOLD_POINT`, `SOCKET_PUNCH`, `DELIVER_ITEM`, `CUTSCENE`, `CHOOSE_CHANTRUYEN`, `TELEPORT` |
| `REWARD_LOAI` | `ITEM`, `EQUIP_GEN`, `CURRENCY`, `TU_VI`, `SKILL`, `OUTFIT_TIER`, `UNLOCK`, `TITLE`, `MOUNT` |
| `EQ_O` | `VK`, `MU`, `AO`, `QUAN`, `GIAY`, `HU`, `DAY`, `NHAN`, `BOI` |
| `CURRENCY` | `CUR_LT`, `CUR_LT_KHOA`, `CUR_LN`, `CUR_LN_KHOA`, `CUR_CONGHIEN` |
| `MOB_RANK` | `THUONG`, `TINH_ANH`, `THU_LINH`, `BOSS`, `TRIEU_HOI` |
| `BOSS_LOAI` | `THE_GIOI`, `VUOT_GIOI`, `MAP_VIP`, `BI_CANH`, `PHO_BAN` |
| `NPC_CHUC_NANG` | `QUEST`, `SHOP`, `TELEPORT`, `ANCIENT_ARRAY`, `STORAGE`, `MARKET`, `UPGRADE`, `BOUNTY`, `PARTY_FINDER`, `DUNGEON_ENTRY`, `TOWER_ENTRY`, `EVENT`, `GUILD`, `ARENA`, `RESPAWN_POINT`, `SECT_SELECT`, `SECT_GUIDE`, `TUTORIAL`, `FERRY`, `STATE`, `WARZONE_ENTRY`, `VIP_MAP_ENTRY`, `SECT_WAR`, `ALCHEMY`, `AUCTION`, `RANKING`, `DIALOG` |
| `HUONG` | `PHAI`, `TRAI` |
| `NHOM_TON_TAI` | `VAT_PHAM`, `NGUYEN_LIEU`, `TRANG_BI_BAC`, `TRANG_BI_O`, `TRANG_PHUC`, `CANH_GIOI`, `PHAI`, `CHUC_VI_TONG`, `TIEM_NANG`, `TIEN_TE`, `KY_NANG`, `QUAI`, `BOSS`, `NPC`, `NHIEM_VU`, `MAP`, `HOAT_DONG`, `THE_KIEP`, `TRANG_THAI`, `DANH_HIEU`, `KHU_TONG`, `HE_DAO`, `CHUONG_TRUYEN`, `PHO_DIEN`, `QUAN_HE_TONG`, `DAO_LU`, `PHOI_HOP`, `GOI_NOI_DUNG`, `BO_THOI_TRANG`, `SUU_TAM`, `O_THOI_TRANG` |
| `VONG_LAP` | `SINH_TON`, `TU_VI`, `DOT_PHA`, `TRANG_BI`, `KINH_TE`, `XA_HOI`, `PHO_DIEN`, `TIEN_ICH`, `CHE_TAO`, `KHAM_PHA`, `CO_TRUYEN`, `SU_KIEN`, `THU_THAP`, `CHIEN_DAU` |
| `TRANG_THAI_TT` | `DU`, `NHAP`, `HOAN`, `CAT`, `THIEU` |
| `NGUON_LOAI` | `SHOP`, `DROP`, `QUEST`, `CRAFT`, `EVENT`, `ACTIVITY`, `SYSTEM`, `GATHER` |
| `DUNG_LOAI` | `CONSUME`, `CRAFT_INPUT`, `UPGRADE_INPUT`, `BREAKTHROUGH`, `QUEST_DELIVER`, `QUEST`, `EQUIP`, `UNLOCK`, `EXCHANGE`, `COLLECT` |
| `NGHE` | `LUYEN_DAN`, `LUYEN_KHI`, `CHE_PHU`, `GHEP`, `GHEP_SU_KIEN` |
| `GATE_KIEU` | `DI_BO`, `PHI_KIEM`, `CAU_TREO`, `THUYEN`, `CAU_MAY`, `AN` |
| `HUONG4` | `BAC`, `NAM`, `DONG`, `TAY` |
| `VUNG` | `TAY_NAM`, `THANH_VAN`, `LAC_HA`, `THIEN_DO`, `DAC_BIET`, `TONG_MON` |
| `MAP_LOAI` | `THON`, `THANH`, `TONG`, `BAI`, `VIP`, `PK`, `ARENA`, `TONGCHIEN`, `INSTANCE`, `SUKIEN` |
| `NPC_VAI_TRO` | `CHUONGMON`, `TRUYENCONG`, `DANPHONG`, `NHIEMVUDUONG`, `TANGKINH`, `TRUYENTONG_TONG`, `DAI_LUYENCONG`, `THUSON`, `HINHNHAN`, `DAODIA`, `TOSU`, `HOSON`, `TRUONGLAO` |
| `TUT_TRIGGER` | `QUEST_ACCEPT`, `OBJECTIVE_START`, `UI_OPEN`, `FIRST_COMBAT`, `HP_BELOW`, `ITEM_GET`, `LEVEL_UP` |
| `TUT_HANH_DONG` | `ARROW_WORLD`, `ARROW_UI`, `HIGHLIGHT_UI`, `DIALOG_NPC`, `TOAST`, `LOCK_INPUT_EXCEPT`, `CAMERA_PAN` |
| `TUT_KET_THUC` | `OBJECTIVE_DONE`, `UI_CLICK`, `UI_CLOSE`, `TIMEOUT`, `QUEST_DONE` |
| `KHU_TONG` | `SONMON`, `QUANGTRUONG`, `HAUMON`, `DIENVO`, `TRUYENCONG`, `CHINHDIEN`, `DANPHONG`, `TANGKINH`, `DONGPHU`, `DAODIA`, `TOSU`, `HOSON`, `TRUONGLAO` |
| `QUAN_HE` | `SINH`, `KHAC` |
| `COS_O` | `KHUNG_TEN`, `HIEU_UNG_TEN`, `HAO_QUANG_CHAN`, `HAO_QUANG_THAN`, `PHAP_TUONG`, `VET`, `KHUNG_CHAT` |
| `COS_NGUON` | `REALM`, `TOP`, `VIP`, `ACHIEVEMENT`, `CUONG_HOA`, `RANK`, `DAO_LU`, `DAO`, `EVENT` |
| `CHOI_CUNG` | `MOT_MINH`, `DOI`, `TONG`, `GIA_TOC`, `SERVER`, `DAO_LU`, `TUY_CHON` |
| `ART_LOAI` |  |
| `DEV_HE` |  |

## 6. Công cụ kiểm tra và importer

- Chạy `python3 docs/gdd/tools/validate_data.py docs/gdd/data` sau **mỗi lần sửa CSV**. Phải ra `0 lỗi` mới commit.
- Công cụ kiểm tra: đúng header theo schema, kiểu, enum, mã trùng, tham chiếu tồn tại, cột bắt buộc theo từng `loai` effect, mỗi phái đủ 14 ô kỹ năng, nhiệm vụ có mục tiêu, chuỗi nhiệm vụ không vòng lặp, NPC và điểm dẫn đường nằm trong map, chữ hiển thị có trong `text.csv`, effect không dùng.
- **Importer C# trong `Game.Server` phải làm đúng các luật trên** (đọc `_schema.json` để sinh class hoặc kiểm tra lúc nạp) và dừng server với thông báo `file:dòng [cột] giá trị: lý do` nếu có lỗi. Không âm thầm bỏ qua dòng sai.
- Class C# sinh từ schema: tên bảng `skill` → `SkillRow`, cột `snake_case` → thuộc tính `PascalCase`, enum → `enum` C#, `list:` → `IReadOnlyList<>`, `ref:` → chuỗi mã + tra cứu sau khi nạp hết bảng.
- ScriptableObject chỉ dùng phía client cho hiển thị (sprite, VFX, âm thanh), liên kết bằng mã ID. Server không dùng ScriptableObject.

## 7. Phạm vi v6 và việc còn lại

| Nhóm | Trạng thái v6 |
| --- | --- |
| Kỹ năng, hiệu ứng, buff, triệu hồi (70 kỹ năng, 169 effect, 36 buff) | Đủ, máy đọc được |
| Thiên Kiếp (12 thẻ) | Đủ |
| Quái 50 loại + AI 9 hồ sơ + hạng quái | Đủ; quái thường chưa có kỹ năng riêng (chỉ tinh anh, thủ lĩnh) |
| Boss 10 | `BOSS_001, 002, 007, 009, 010` DUYET; `003, 004, 005, 006, 008` NHAP (số chờ cân bằng, có triệu hồi `BOSS_003_ANH`, `OBJ_LONGVU`, `MOB_THIENBINH`, `OBJ_TINHTHE` chưa có bảng riêng) |
| Nhiệm vụ: tân thủ 12 + chính tuyến 24 + 11 mẫu nhiệm vụ ngày | Đủ (v7: `daily_task.csv`) |
| Mở khóa 37 tính năng, 17 bước tân thủ | Đủ |
| NPC 70, map 47 | Đủ tọa độ số. NPC phụ mỗi bãi quái (file 07) chưa có tọa độ, chưa đưa vào |
| Chữ hiển thị | 793 khóa. Tên vật phẩm vẫn ở cột `ten` của `item.csv` (v5) |
| Công thức luyện đan, luyện khí, chế phù, ghép | Đủ (v7: `recipe.csv`, 111 công thức) |
| Prompt PixelLab của NPC v5 | Đang có câu tiếng Việt; nên đổi sang tiếng Anh khi làm asset |

## 8. Tiêu chí hoàn thành

- [ ] `validate_data.py` báo 0 lỗi trên toàn bộ `data/`.
- [ ] Importer C# nạp mọi bảng v6, sai thì dừng với thông báo đúng dòng.
- [ ] Mỗi `loai` effect có bộ xử lý và test đơn vị (ít nhất 1 test mỗi loại).
- [ ] Dùng thử: đổi `gia_tri_lv1` của `EF_KIM_A01_1` trong CSV → sát thương trong game đổi theo, không sửa code.
