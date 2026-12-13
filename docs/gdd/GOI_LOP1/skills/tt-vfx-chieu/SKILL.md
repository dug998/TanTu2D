---
name: tt-vfx-chieu
description: Dựng VFX chiêu, cảnh báo, hiệu ứng hệ thống trong Unity theo vfx_spec.csv. Dùng khi một dòng vfx_spec chưa có prefab, hoặc khi làm M2.
---
# VFX chiêu

Nguồn: `data/vfx_spec.csv`, file 22 §2, file 43, luật màu Q51.

## Bước mỗi dòng vfx_spec
1. Prefab `client/Assets/VFX/<vfx_id>.prefab`: decal mặt đất (dưới nhân vật) + phần thân (trên nhân vật) theo cột lớp vẽ.
2. **Kích thước decal = vùng trúng server** (`tam_x100`, `rong_x100`, `ban_kinh_x100` của skill / mob_skill). Không to hơn.
3. Nhịp: vòng cảnh báo (`canh_bao_ms`) → frame trúng → hit-stop 40–60 ms với chiêu nặng → rung camera ≤ 4 px.
4. Sprite sheet 12–15 fps, khung 64/96/128/192, additive cho lửa / sét / sáng.
5. Màu: đúng 2 màu hex ở cột màu chính / màu lõi. Cảnh báo của quái / boss dùng `#FF3B3B` + viền trắng; chiêu người chơi **không** dùng màu đó.
6. Quay GIF 3 giây lưu `docs/vfx_gif/<vfx_id>.gif`.

## Tiêu chí
- Thấy rõ trên nền sáng và nền tối (C11). Không che tên / thanh máu quá 0,5 giây.
- Chế độ "Giảm hiệu ứng" (file 21): VFX người khác giảm còn decal.
