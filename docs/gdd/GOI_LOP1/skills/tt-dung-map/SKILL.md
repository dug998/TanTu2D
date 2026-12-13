---
name: tt-dung-map
description: Dựng map trong Unity theo thiết kế: tilemap nhiều tầng cao, vách cliff, lối nối, đường chính, landmark, bãi quái, cổng, NPC, góc bí mật, không khí. Dùng ở M4 (lớp 1) và M10 (lớp 2) cho từng map.
---
# Dựng map

Nguồn theo thứ tự: `thiet_ke_map_lop1.md` / `thiet_ke_map_lop2.md` (bố cục, gốc truyện, bí mật), `data/map_thong_so_lop1.csv` / `_lop2.csv` (tileset, màu, landmark, tile cần vẽ, không khí), `map.csv` (kích thước), `map_brief.csv` (tầng), `spawn.csv`, `map_duong.csv`, `map_gate.csv`, `npc.csv`, file 12.

## Bước
1. Kiểm cân bằng trước khi vẽ: `python tools/v11/can_bang_map_lop1.py docs/gdd/data` (mặc định đo lớp 1 và 2; `--lop 2` để đo riêng) – mã thoát 0. Sai thì sửa `spawn.csv` / `map_duong.csv`, không dời bãi bằng tay trong Unity.
2. Tilemap 7 lớp (file 06): nền, mép, tầng cao 1–3, vật cản, trang trí thấp, trang trí cao (che người, mờ 50% khi nhân vật đi sau), va chạm.
3. Đúng **luật M1–M9** của thiết kế map lớp 1 §0 (vách cliff 2 ô, lối nối, ≥ 3 điểm nhấn, 3 lớp trang trí, đường cong ≥ 2 lần, không khí, góc bí mật, quái không đứng giữa đường, 3 tầng sâu thị giác).
4. Đặt cổng đúng tọa độ `map_gate.csv`; bãi quái đúng `spawn.csv` (tâm, bán kính, tầng); đường chính theo `map_duong.csv`; NPC theo `npc.csv`.
5. Landmark `OBJ_*`, `BLD_*`: ảnh tạm đúng kích thước trong `asset_list.csv` tới khi có ảnh thật.
6. Màu: chỉ bảng 40 + 6 màu môi trường (file 22 §1.2). Lớp phủ + hạt nền theo cột `lop_phu`, `khong_khi`.
7. Chụp 3 ảnh (cổng vào, điểm nhấn chính, toàn map nhỏ) lưu `docs/map_anh/<map_id>_*.png`. Tự chấm M1–M9, ghi kết quả vào `docs/TIEN_DO.md`.
