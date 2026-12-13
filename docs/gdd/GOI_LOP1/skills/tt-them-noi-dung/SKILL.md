---
name: tt-them-noi-dung
description: Thêm hoặc sửa một thứ trong game (vật phẩm, quái, NPC, nhiệm vụ, map, chiêu, boss, thời trang). Dùng trước khi tạo bất kỳ ID mới nào để giữ đủ dây chuyền dữ liệu.
---
# Thêm nội dung mới đúng dây chuyền

Mọi thứ trong game là **một dòng dữ liệu có ID**, không phải code riêng.

## Bước
1. **Tra trước:** `docs/gdd/so_quyet_dinh.md` (có quyết định nào nói về thứ này?), file lớp (`*_lop1.md`, `*_lop2.md`), rồi GDD hệ thống. Nếu đã có ID tương tự, dùng lại.
2. **Đặt ID** theo `docs/gdd/00_tong_quan.md` §5.1 (MAP_, MOB_, NPC_, ITEM/ITM_, SKL_, EF_, BUFF_, QST_, BOSS_, OBJ_, VFX_, ICO_…). **ID không bao giờ đổi** sau khi tạo (Q101).
3. **Ghi đủ các bảng liên quan** (thiếu một là lỗi dây chuyền):
   | Thứ | Bảng phải có dòng |
   | --- | --- |
   | Vật phẩm | `item.csv`, `co_giao_dich.csv` (cờ GD/KHOA), nguồn (`drop_pool`/`shop`/`recipe`/`quest_reward`), `text.csv`, icon trong `asset_list.csv` |
   | Quái | `mob.csv`, `spawn.csv`, `drop_map.csv`, `asset_list.csv` (tờ bộ phận theo khuôn), `lop_noi_dung.csv` |
   | Boss | dùng skill `tt-quai-boss` |
   | NPC | `npc.csv`, `npc_dialogue.csv` (≥ 1 câu), `asset_list.csv`, `lop_noi_dung.csv` |
   | Nhiệm vụ | `quest.csv`, `quest_objective.csv`, `quest_reward.csv` (≥ 1 dòng), `text.csv` |
   | Chiêu | dùng skill `tt-tao-chieu` |
   | Map | dùng skill `tt-dung-map` |
4. **Thẻ tồn tại** (file 34, 35): thứ mới phải trả lời được "có bằng cách nào / dùng làm gì / bỏ đi thì sao". Không trả lời được câu "dùng làm gì" thì không thêm.
5. **Lớp:** ghi `lop` trong `lop_noi_dung.csv` / `lop_asset.csv` (chạy `python tools/v11/gen_chia_lop.py` nếu có).
6. Tên hiển thị: tên gốc theo truyện khi làm nội bộ (Q101); tên tự đặt ghi ⚠ trong cột ghi chú. Không dùng tên đồ / map / quái của NSO. Chạy skill `tt-kiem-ten`.
7. Chạy skill `tt-kiem-du-lieu`.

## Không được
- Không hard-code số đã có trong CSV.
- Không tạo vật phẩm "chỉ để có" (không nguồn hoặc không chỗ dùng).
