# Việc: soát bộ tài liệu GDD tìm chỗ mơ hồ / thiếu / mâu thuẫn

CHỈ ĐỌC `docs/gdd/` (mọi file .md và .csv trong `docs/gdd/data/`), `CLAUDE.md`, `docs/TU_QUYET.md`.
CHỈ GHI MỘT file: `docs/SOAT_TAI_LIEU.md`. Không sửa file nào khác.

## Thứ tự ưu tiên khi các file nói khác nhau (đã có luật, đừng báo là mâu thuẫn nếu luật đã giải quyết)
- `docs/gdd/so_quyet_dinh.md` (quyết định mới nhất thắng) → file lớp (`GOI_LOP1/`, `*_lop1.md`, `*_lop2.md`, `thiet_ke_lop2.md`, `art_design_lop1_2.md`, `nhan_vat_ghep_xuong.md`, `chia_lop.md`) → file cũ `00`–`49`.
- Danh sách "đã thay" ở CLAUDE.md §1 coi như đã giải quyết.
- Mục đã có dòng trong `docs/TU_QUYET.md` coi như đã giải quyết.

## Tìm gì (chỉ phạm vi lớp 1–2, bỏ qua lớp 3–5)
1. **Mâu thuẫn còn sống**: hai file lớp (hoặc file lớp và CSV) nói khác nhau mà luật trên không phân xử được. Ghi rõ 2 chỗ trích.
2. **Thiếu để code được**: một hệ thống ở `GOI_LOP1/NHIEM_VU_LOP1.md` / `NHIEM_VU_LOP2.md` cần số / công thức / luật mà không file nào cho (ví dụ: công thức có biến chưa định nghĩa, cột CSV tham chiếu ID không tồn tại, trạng thái không có điều kiện thoát).
3. **Mơ hồ**: câu có thể hiểu ≥ 2 cách dẫn tới code khác nhau.
4. **Tham chiếu gãy**: file / mục / asset_id / effect_id được nhắc nhưng không tồn tại.

Không báo: lỗi chính tả, văn phong, gợi ý thiết kế mới, ý kiến cân bằng.

## Định dạng `docs/SOAT_TAI_LIEU.md`
Tiếng Việt. Đầu file: 1 đoạn tóm tắt (bao nhiêu mục mỗi loại, mốc nào bị ảnh hưởng nhiều nhất).
Sau đó bảng, sắp theo mốc (M1, M2, … theo NHIEM_VU_LOP1 rồi LOP2):

| # | Loại (mâu thuẫn/thiếu/mơ hồ/gãy) | Mốc | File:mục (trích ≤ 20 chữ) | Vấn đề | Đề xuất cách tự quyết đơn giản nhất | Mức (chặn/nên rõ/nhỏ) |

"chặn" = không thể code đúng nếu không quyết. Tối đa 80 dòng; ưu tiên mục "chặn". Chỉ báo điều bạn đã thấy tận mắt trong file, kèm đường dẫn thật; không đoán.
