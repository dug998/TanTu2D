---
name: tt-asset-gemini
description: Viết file yêu cầu ảnh cho Gemini và nhận ảnh về game: khóa style bằng máy, chấm C1–C12, ghép cạnh mẫu chuẩn. Dùng khi cần bất kỳ ảnh mới nào (tờ bộ phận, icon, UI, tileset, vật thể map) và khi khách hàng gõ "Cập nhật asset".
---
# Ảnh từ Gemini

Gemini chỉ vẽ **ảnh tĩnh**. Khách hàng là người gửi / nhận; khách hàng **không chấm, không chọn**.

## A. Yêu cầu soạn sẵn

Bộ yêu cầu cho **mọi asset lớp 1–2** đã có ở `docs/gdd/gemini/` (sinh bằng `python tools/v12/gen_yeu_cau_gemini.py docs/gdd --ra docs/gdd/gemini`). Thứ tự gửi + số lần ở `gemini/DANH_SACH.md`. Báo khách hàng 1 dòng: "Gửi file `gemini/lop1/7_icon/lan_01.md` cho Gemini, đính kèm <ảnh ghi ở đầu file>." Ghi lần đã gửi vào `docs/ASSET_BAO_CAO.md`.

## A2. Chỉ khi asset mới không có trong bộ soạn sẵn: viết yêu cầu (`docs/yeu_cau_gemini/<đợt>_<nhóm>.md`)
Mỗi file gom ≤ 8 ảnh cùng loại. Mỗi ảnh ghi đủ:
1. `asset_id` (tên file phải đặt), kích thước px, khung, số ô (tờ bộ phận 4×4).
2. Mô tả lấy từ `asset_list.csv` + `map_thong_so_*.csv` (cho map) + art bible §1, §2.
3. **Bảng màu:** liệt kê đúng mã hex được dùng (40 màu chung; +6 màu môi trường cho `TS_/BLD_/OBJ_`; +5 màu UI cho `UI_`) – file 22 §1.
4. Luật: pixel art, viền 1 px `#1B1B24`, ánh sáng trên trái, nền trong suốt, không chữ, nhìn 3/4 sang phải, **không chép hình phim / NSO / game khác**.
5. Ảnh đính kèm khách hàng phải gửi kèm: tên file khuôn (`khuon_nv.png`…) + 3 ảnh `docs/gdd/mau_chuan/`.
6. Câu cuối: "Trả về 1 file zip, mỗi ảnh đúng tên `asset_id`.png, kèm bảng .md: tên file – mô tả 1 dòng."
Báo khách hàng **1 dòng**: "Gửi file X cho Gemini kèm ảnh Y, Z; nhận zip thì bỏ vào ref/ và gõ Cập nhật asset."

## B. Nhận ảnh (lệnh "Cập nhật asset")
Làm đúng `.claude/commands/cap-nhat-asset.md`. Tóm tắt:
1. `python tools/ban_giao.py asset` → khóa style (`tools/khoa_style.py`).
2. Tờ bộ phận → skill `tt-nhan-vat-ghep-xuong` mục B.
3. Ghép ảnh cạnh mẫu chuẩn → chấm C1–C12 (art bible §4). **Không tin điểm Gemini tự chấm** (Q105).
4. Trượt C1, C2, C3 hoặc C8 → giữ ảnh tạm, ghi danh sách làm lại vào `docs/ASSET_BAO_CAO.md`, viết sẵn file yêu cầu đợt sau.

## Không được
- Không tự vẽ đè để "cứu" ảnh trượt. Không đưa ảnh concept / key art vào build.
