---
name: tt-can-bang
description: Chạy mô phỏng cân bằng ở chế độ ĐO và báo cáo trước/sau; không tự sửa số. Dùng sau mọi thay đổi số liệu chiến đấu, kinh tế, kiếp, map.
---
# Cân bằng (chỉ đo)

```bash
bash tools/sim/run_sim.sh            # Chiêu Văn PvP, chơi thử 260 ngày, parity, kiểm dữ liệu
python tools/v11/can_bang_map_lop1.py docs/gdd/data
```
- So với ngưỡng file 48 (`so_lieu_choi_thu.md`) và file 41.
- Ghi bảng trước/sau vào `docs/CAN_BANG.md`.
- **Không chạy** `v9_combat.py`, `v9_econ.py`, `v10_kiep.py` (bộ CHỈNH – chỉ studio chạy).
- Lệch ngưỡng: không tự chỉnh số; ghi vào `docs/PHAN_HOI.md` mục "cần studio", làm tiếp việc khác.
