---
name: tt-tao-chieu
description: Tạo hoặc sửa kỹ năng (chiêu phái, chiêu quái, thẻ kiếp, buff) bằng hệ effect dùng chung. Dùng khi làm M2 hoặc khi thêm / chỉnh bất kỳ chiêu nào.
---
# Tạo chiêu bằng effect

Nguồn: file 03, 43, `data/skill.csv`, `effect.csv`, `buff.csv`, `mob_skill.csv`, `vfx_spec.csv`, `_schema.json` (enum `EFFECT_LOAI`, `HINH_DANG`, `EFFECT_MUC_TIEU`, `ZONE_HINH`).

## Luật code
- **Một bộ xử lý cho mỗi `effect.loai`** (DAMAGE, APPLY_BUFF, ZONE, DASH…). Không viết code riêng cho từng chiêu.
- Chiêu = hình dạng (`hinh_dang` + tâm/rộng/bán kính) + danh sách `effects` + `effects_bi_dong` + VFX/SFX.
- Giá trị cấp 1 → cấp 10 nội suy tuyến tính (`gia_tri_lv1`, `gia_tri_lv10`). Tỉ lệ lưu bp (10000 = 100%).
- Server tính trúng / sát thương; client chỉ vẽ VFX theo `frame_trung` và cảnh báo.

## Thêm chiêu mới
1. Thêm dòng `skill.csv` (hoặc `mob_skill.csv` cho quái/boss), ID theo mẫu `SKL_<PHAI>_<O>` / `MSK_<CHU>_<TEN>`.
2. Mỗi tác động là 1 dòng `effect.csv` (`EF_<chiêu>_<n>`). Dùng lại `buff.csv` có sẵn trước khi tạo buff mới.
3. Thêm dòng `vfx_spec.csv` (màu theo luật Q51: mỗi hệ / thần thông một bảng màu; **không dùng đỏ cảnh báo** `#FF3B3B` cho chiêu người chơi – chỉ cho vòng cảnh báo của quái/boss, LT17).
4. Chạy `tt-kiem-du-lieu`, rồi `tt-can-bang` (mô phỏng 5 phái: bản sắc phái giữ hạng, PvP 40–60%).

## Không được
- Không thêm `effect.loai` mới khi tổ hợp loại cũ làm được. Thật sự cần thì thêm vào enum `_schema.json`, viết bộ xử lý + test, ghi `TU_QUYET.md`.
