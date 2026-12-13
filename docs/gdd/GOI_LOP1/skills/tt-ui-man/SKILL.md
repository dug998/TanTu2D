---
name: tt-ui-man
description: Dựng một màn UI hoặc HUD trong Unity đúng thước đo của studio. Dùng ở M5 (lớp 1), M14 (lớp 2) và mỗi khi thêm / sửa màn hình.
---
# Dựng màn UI

Nguồn bắt buộc: `phan_tich_ui_ux_lop1.md` (§4 thước đo, §6 HUD v3, §9 luật màn chức năng), `ui_lop1.md` (+ `ui_lop2.md` khi có), mockup `docs/gdd/ui_mockup/` (ảnh + `.dc.html`), file 11 (danh sách màn, chức năng), file 22 §1.3 (45 màu UI).
**Không dùng canvas UI cũ (NSO) làm tham chiếu** (Q102).

## Bước
1. Canvas Scaler: Scale With Screen Size, ref 1280×720, match height. Neo từng vùng vào góc của nó; vùng an toàn trái/phải 44, đáy 20.
2. Dựng theo mockup nếu có; không có thì theo bảng vùng của file ui lớp + luật §9.
3. Chữ, số lấy từ `text.csv` và dữ liệu; không viết tay.
4. Đủ 4 trạng thái: rỗng, đầy, lỗi, đang tải.
5. **Tự kiểm bằng script editor** (viết một lần `Tools/UI/KiemThuocDo`): duyệt mọi Button/Toggle trong màn → báo nút < 64 px, nút chính < 72 px, chữ < 16 px, nút nằm trong vùng an toàn, hai vùng chạm cách < 12 px.
6. Chụp 1280×720 lưu `docs/ui_anh/<ma_man>.png`, đặt cạnh mockup so sánh.

## Không được
- Không thêm hàng nút chức năng ở đáy HUD (gom vào MENU). Không đổi vị trí cụm nút đánh / chiêu.
