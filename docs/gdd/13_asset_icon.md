# 13 – Danh sách asset

> **v9:** nhân vật vẽ theo lớp (file 40): thân gốc + trang phục + mặt nạ + mũ + vũ khí + đeo lưng + hào quang. Luật vẽ lớp mới ở `art_spec.csv`: `FAS_MASK`, `FAS_WEAPON`, `FAS_BACK`, `FAS_HAIR`, `VFX_COMBO`. Danh sách món và giờ vẽ ở `fashion_piece.csv`.
>
> **v8:** `asset_list.csv` thêm NPC mới, icon vật phẩm mới, kiến trúc 5 tông (`BLD_*`), VFX hệ đạo, phô diễn. Luật vẽ từng loại (kích thước, khung, mẫu chuẩn, đúng/sai, cách kiểm) ở `data/art_spec.csv` và file 38 mục 2; ảnh mẫu ở `data/art_ref.csv`.
>
> Phụ thuộc: 03, 04, 06, 07, 15, 20, 22. Dữ liệu: **`data/asset_list.csv`** (709 asset, mỗi dòng có mã, nhóm, kích thước, frame, mô tả, prompt PixelLab, ảnh tham chiếu, trạng thái).
> Quy trình sinh và ép bảng màu ở file 22, mục 4.

## 1. Tổng hợp

| Nhóm | Số lượng | Kích thước | Ghi chú |
| --- | --- | --- | --- |
| Nhân vật (5 phái × 2 giới × 5 bậc trang phục) | 50 | 96×96, **1 hướng**, 8 animation | Mỗi bậc là một bộ hoàn chỉnh. Kiểu tóc khi tạo nhân vật: chỉ đổi **màu tóc** (6 màu bằng đổi bảng màu), không đổi kiểu, để khỏi nhân số bộ sprite |
| Vũ khí | 40 | Ảnh nhìn ngang, 1 frame | Gắn vào tay bằng điểm neo (file 03, mục 8.5) |
| Thời trang sự kiện (9 bộ × 2 giới) | 18 | 96×96 | Lớp trang phục |
| Icon vũ khí | 40 | 32×32 | |
| Icon trang bị (9 ô × 8 bậc) | 72 | 32×32 | |
| Icon vật phẩm | 118 | 32×32 | Theo `item.csv` |
| Icon nguyên liệu | 25 | 32×32 | Theo `material.csv` |
| Icon kỹ năng | 70 | 32×32 | Khung vuông, màu theo phái |
| Icon trạng thái | 25 | 16×16 | Theo file 20 |
| Icon tiền tệ | 7 | 32×32 | |
| Icon sự kiện | 23 | 32×32 | Theo file 15 |
| Quái | 50 | 64 / 96 / 128 | Tinh anh, thủ lĩnh, quỷ hóa làm bằng **shader** (viền đỏ, phóng to, mắt tím), không vẽ thêm |
| Boss | 10 | 192 / 256 | 1 hướng |
| NPC | 37 | 96×96 | Chân dung 64×64 cho hội thoại: cắt từ sprite và vẽ lại chi tiết |
| Tọa kỵ | 15 | 128×96 | |
| Linh thú VIP | 1 | 64×64, 3 dạng | Linh thú thường dùng lại sprite quái thu nhỏ theo 3 cỡ |
| Hào quang | 12 | 96×32 hoặc hạt | |
| VFX kỹ năng | 45 | 64–192 | Kỹ năng bị động không có VFX |
| VFX hệ thống | 31 | 64–192 | File 22, mục 2.2 |
| Tileset | 4 bộ | Ô 64×64 | Mỗi bộ: nền 4 biến thể, autotile 47 ô, vật cản, nước 4 frame, trang trí |
| UI | 16 bộ | Theo file 11, 22 | Khung 9 ô (9-slice), nút, thanh, icon menu, emoji, biểu tượng gia tộc |
| **Tổng** | **709** | | |

Danh hiệu (64×16) dựng bằng chữ + khung trang trí trong game, không cần vẽ từng cái; chỉ cần 6 khung theo độ hiếm.

## 2. Quy ước đặt tên file

| Loại | Mẫu | Ví dụ |
| --- | --- | --- |
| Nhân vật | `CHR_<phái>_<M/F>_T<bậc>_<animation>.png` (chỉ 1 hướng nhìn phải, không ghi hướng) | `CHR_KIM_M_T1_idle.png` |
| Vũ khí | `WPN_<phái>_T<bậc>.png` (1 ảnh, gắn bằng điểm neo) | `WPN_THUY_T3.png` |
| Quái, boss | `<mob_id>_<animation>.png` | `MOB_017_attack.png` |
| Icon | `ICO_<mã>.png` | `ICO_PIL_TRUCCO.png` |
| VFX | `VFX_<mã>.png` | `VFX_SKL_KIM_A05.png` |
| Tileset | `<TS>_<phần>.png` | `TS_DQ_autotile_grass_dirt.png` |

Sprite sheet xếp ngang theo frame, không có khoảng trống giữa các frame. Kèm file `.json` cùng tên ghi kích thước frame, số frame, fps, điểm neo chân (pivot).

## 3. Thứ tự ưu tiên làm asset

Làm theo thứ tự này để có bản chơi được sớm nhất:

| Mức | Asset | Lý do |
| --- | --- | --- |
| 1 | Ảnh mẫu phong cách, bảng màu, `TS_DQ`, `TS_TM`, UI cơ bản | Khung cho mọi thứ khác |
| 2 | Nhân vật bậc 0–1 cả 5 phái, vũ khí bậc 0–1, NPC thôn và trấn, quái MAP_101–104 | Đủ chơi tân thủ và Ngưng Khí |
| 3 | Icon kỹ năng A01–A05, icon vật phẩm cơ bản, VFX kỹ năng A01–A05, VFX hệ thống chính (trúng đòn, lên tầng, Thiên Kiếp) | Đủ chiến đấu và độ kiếp đầu tiên |
| 4 | Quái và map Trúc Cơ, Kết Đan; tọa kỵ, phi kiếm; nhân vật bậc 2 | Mở rộng 1 tháng đầu |
| 5 | Phần còn lại theo cảnh giới, sự kiện sắp tới trước | |

## 4. Lưu ý khi dùng prompt

- Cột `prompt_pixellab` có sẵn đuôi phong cách chung. Một số prompt icon chứa **tên tiếng Việt** của vật phẩm: khi sinh, thay tên đó bằng mô tả tiếng Anh ngắn (ví dụ "Trúc Cơ Đan" → "round green pill glowing softly in a small jade bowl") để PixelLab hiểu đúng.
- Luôn dùng ảnh mẫu phong cách đã duyệt làm tham chiếu.
- Sinh xong: ép bảng màu, dọn pixel, kiểm tra viền, cập nhật cột `trang_thai`.

## 5. Tiêu chí hoàn thành

- [ ] Mọi mã asset được game tham chiếu đều có trong `asset_list.csv`.
- [ ] Game có ảnh tạm (placeholder) tự sinh cho asset `CHUA` để vẫn chạy được: ô màu theo nhóm kèm mã chữ.
- [ ] Công cụ nhỏ đọc `asset_list.csv` báo số asset theo trạng thái.

## v11 (12/12/2026) – Asset mới và lấp danh sách thiếu (Phần 4)
- Sinh bằng `tools/v11/gen_v11_art.py`. Chạy lại an toàn: dòng v11 cũ bị xóa trước khi thêm.
- **Thêm 127 asset v11:**
  - 11 **khuôn boss** (`BOSS_KHUON_*`, art_spec `BOSS_KHUON`);
  - 61 **biến thể đổi màu** boss truyện (`BOSS_V11_*`), không vẽ lại frame;
  - 10 **thú truyện** (`PET_STORY_*`, art_spec `PET_TRUYEN`);
  - 20 **icon pháp bảo** (`ICO_PB_*`);
  - icon lệnh bài Linh Ngọc, Lệnh Súc Địa và nguyên thạch;
  - 24 VFX v11 (sau G7: 3 Ý Cảnh + 3 Thuật Đạo).
- **Lấp TSP_09:** thêm 224 mã ảnh mà dữ liệu đã dùng nhưng danh sách chưa có (icon, lớp thời trang, tọa kỵ, hào quang), đánh dấu `tham_chieu=V11_BU_TSP09`. Còn thiếu 106 mã âm thanh, hoãn theo Q04.
- **Khối lượng:**
  - Tổng khoảng **9.284 frame**; trước v11 là 7.349.
  - Phần v11 thêm khoảng 872 frame có hoạt ảnh. 61 biến thể boss chỉ đổi màu + phụ kiện, không tính frame.
  - `asset_list` có 1.334 dòng.
