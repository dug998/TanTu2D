# tools/sim – mô phỏng cân bằng (v10)
`bash docs/gdd/tools/sim/run_sim.sh` (chế độ ĐO, không sửa số) chạy lại: Chiêu Văn PvP, chơi thử 260 ngày (Python), kiểm khớp engine web (JS), validator, kiểm chéo, tài liệu 44–48, web cẩm nang.
- Đường dẫn: mặc định `docs/gdd` (2 cấp trên thư mục này); đổi bằng biến `NT_GDD`.
- Cần: Python 3.10+, Node 18+. Không cần thư viện ngoài.
- Luật: đổi số cân bằng → chạy file này → dán bảng trước/sau vào CHANGELOG_GDD.md. Parity phải 15/15.
- `v9_combat.py`, `v9_econ.py`, `v10_kiep.py` là bộ CHỈNH (nhân dồn lên số hiện có). **Không chạy trên `docs/gdd/data`** – chạy 2 lần là số trôi, validator báo LT19/LT24. Muốn chỉnh: báo Lead GD kèm số đo.
