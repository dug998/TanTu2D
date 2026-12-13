---
description: Cập nhật asset – đưa ảnh Gemini / PixelLab trong ref/ vào game, ảnh lệch thì giữ ảnh tạm
---
Khách hàng vừa gõ "Cập nhật asset" (đã bỏ file zip ảnh vào `ref/` hoặc `_nhan/`). Làm hết, không hỏi:

1. Chạy `python tools/ban_giao.py asset`. Công cụ tự:
   - giải nén vào `ref/asset/<ngày giờ>/`;
   - khớp tên file với `asset_id` trong `docs/gdd/data/asset_list.csv`;
   - **khóa style** (`tools/khoa_style.py`, art bible §2b): ép lưới pixel, nền, 40 màu, viền, kích thước;
   - chép ảnh đạt (đã chuẩn hóa) vào `client/Assets/Art/<tiền tố>/`;
   - ghi `docs/ASSET_BAO_CAO.md`.
2. Ảnh đạt:
   - Unity import: Point filter, không nén, Pixels Per Unit theo `art_bible_lop1.md`, pivot chân nhân vật.
   - Cắt sheet theo số frame trong cột `frame` của asset_list.
   - Thay ảnh tạm cùng `asset_id`, không sửa code.
3. Ảnh trượt khóa style: giữ ảnh tạm, ghi vào danh sách làm lại. Không tự vẽ đè để "cứu" ảnh.
   - **Đợt 0** (bảng phong cách): đạt thì chép 3 ảnh vào `ref/mau_chuan/`. Từ đây đó là mẫu chuẩn.
   - **Đợt sau:** ghép mỗi ảnh cạnh mẫu chuẩn thành 1 ảnh so sánh (`ref/asset/<đợt>/_so_sanh/`), chấm C1, C2, C8. Trượt thì làm lại.
4. **Ảnh tên ngẫu nhiên** (Gemini thường không đặt được tên file), khi trong zip có file `.md` kết quả (ví dụ `G15_ket_qua_asset.md`):
   - Mở từng ảnh, đối chiếu thứ tự và mô tả trong bảng của file `.md` để gán `asset_id`.
   - Đổi tên ảnh trong `ref/asset/<đợt>/`.
   - Chạy lại `python tools/ban_giao.py asset ref/asset/<đợt>`.
   - Không chắc ảnh nào là ảnh nào thì gán theo thứ tự trong bảng, ghi vào báo cáo.
5. Ảnh vẫn không khớp `asset_id` (concept, key art, ảnh tham khảo): để trong `ref/`.
   - Đọc như tham chiếu phong cách khi làm UI / VFX.
   - Không đưa vào build.
6. Chấm nhanh từng ảnh vào game theo bảng C1–C12 của `docs/gdd/art_bible_lop1.md`. Ảnh trượt tiêu chí bắt buộc thì vẫn giữ ảnh tạm.
7. Mở game, chụp 1 ảnh màn chơi có asset mới.
8. Báo khách hàng 2 dòng:
   - "Vào game X ảnh, giữ ảnh tạm Y ảnh."
   - Danh sách `asset_id` cần làm lại, gửi Gemini / PixelLab đợt sau.
