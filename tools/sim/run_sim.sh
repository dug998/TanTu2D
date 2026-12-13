#!/bin/bash
# Chạy lại toàn bộ mô phỏng trên docs/gdd/data (skill S0 nt-nen-tang). Dùng: bash docs/gdd/tools/sim/run_sim.sh
set -e
cd "$(dirname "$0")"; export NT_GDD="$(cd ../.. && pwd)"
# Chế độ ĐO (mặc định): không sửa số cân bằng. v9_combat/v9_econ/v10_kiep là bộ CHỈNH – chỉnh nhân dồn,
# chạy trên dữ liệu đã chỉnh sẽ trôi số. Chỉ Lead GD chạy chúng, từ dữ liệu gốc, qua pipeline đầy đủ.
echo "== Chiêu Văn PvP";  python3 v10_balance.py | tail -2
echo "== Chơi thử 260 ngày"; python3 v10_playtest.py | tail -2
echo "== Khớp Python/JS";  node parity_playtest.js "$NT_GDD/data"
echo "== Kiểm dữ liệu";    python3 ../validate_data.py "$NT_GDD/data" | tail -3
python3 ../kiem_cheo_auto.py "$NT_GDD/data" | tail -1
python3 gen_docs_v10.py; python3 gen_camnang.py
