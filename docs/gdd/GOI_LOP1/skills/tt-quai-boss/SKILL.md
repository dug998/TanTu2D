---
name: tt-quai-boss
description: Làm quái, tinh anh, thủ lĩnh, boss: chỉ số, AI, chiêu quái có cảnh báo, pha boss, vật thể triệu hồi, chỗ đặt, lịch, đồ rơi, giá trị boss. Dùng ở M4 và mỗi khi thêm boss / quái.
---
# Quái và boss

Nguồn: file 06, 20, `data/mob.csv`, `mob_rank.csv`, `ai_profile.csv`, `mob_skill.csv`, `boss.csv`, `boss_phase.csv`, `boss_object.csv`, `boss_value.csv`, `boss_v11.csv` (lớp truyện), `boss_dat.csv` (chỗ đặt + lịch, nếu đã có), `spawn.csv`, `drop_pool.csv`, `drop_map.csv`.

## Dữ liệu chạy của boss
- `boss.csv` là **chỉ số chạy** (hp_bp, cong_bp… nhân trên quái cùng level). `boss_v11.csv` là **lớp truyện** (tên, chương, cơ chế); cột `khuon_chi_so` trỏ vào dòng `boss.csv` dùng để chạy.
- Pha: `boss_phase.csv` (HP ≤ `hp_tu_bp` thì vào pha; `ky_nang` là danh sách `mob_skill`; `effects_vao_pha` chạy 1 lần; `trieu_hoi` = `obj_id:số`).
- Vật thể / lính triệu hồi: `boss_object.csv`.
- Mọi chiêu quái / boss **có vòng cảnh báo đỏ** (`canh_bao_ms` ≥ 600 ms với chiêu nặng). Không có đòn chết ngay không né được.

## Bước thêm boss
1. Dòng `boss.csv` (ID `BOSS_Bxxx` cho boss truyện), `boss_v11.khuon_chi_so` = chính ID đó.
2. 2–4 pha `boss_phase.csv`; mỗi cơ chế ghi trong `_co_che` phải thành **dữ liệu chạy được** (mob_skill / effect / boss_object). Cơ chế không biểu diễn được bằng dữ liệu → thêm luật nhỏ vào bộ xử lý pha, ghi `TU_QUYET.md`.
3. Chỗ đặt, lịch, số người: `boss_dat.csv` + `activity.csv`.
4. Đồ rơi: `drop_pool` với `dieu_kien = BOSS=<id>`; giá trị: `boss_value.csv` (phải "ĐÁNG": thưởng/giờ ≥ cày thường).
5. Ảnh: biến thể theo khuôn trong `asset_list.csv` (`BOSS_V11_<mã>`), skill `tt-nhan-vat-ghep-xuong`.
6. Chạy `tt-kiem-du-lieu` và `tt-can-bang` (kinh tế: thuốc ≤ 15% thu nhập).
