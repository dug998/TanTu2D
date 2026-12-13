# KẾT QUẢ ASSET LỚP 1 – ĐỢT 0 (KHÓA PHONG CÁCH)

**Dự án:** Tán Tu: Bên Lề Thiên Đạo  
**Phạm vi:** Việc 1 – Đợt 0 (5 ảnh khóa phong cách)  
**Trạng thái chung:** Chưa đạt (chưa xuất được file ảnh PNG trong phiên hiện tại)

> **Lưu ý trung thực về giới hạn công cụ (Mục 4 – Cách trả kết quả):**  
> Phiên làm việc hiện tại **không có công cụ tạo ảnh (Image Generation)** nên chưa thể xuất trực tiếp 5 file ảnh PNG pixel art thật (nền trong suốt, đúng kích thước khung, ép cứng 40 màu, viền 1 px `#1B1B24`). Do đó, toàn bộ 5 mục Đợt 0 được đánh dấu **Chưa làm** và **chưa thể chấm đạt C1–C12** (không giả là đạt).

---

## 1. Bảng ánh xạ thứ tự ảnh dự kiến (Đợt 0)

| Thứ tự ảnh | asset_id / Mã nhóm | Nội dung | Kích thước chuẩn |
| --- | --- | --- | --- |
| Ảnh 1 | `STYLE_CHAR_T0` (tham chiếu `CHR_BODY`, `CHR_KIM_M_T1`, `CHR_HOA_M_T1`, `CHR_THUY_F_T1`) | Bảng phong cách 3 nhân vật phái (Kim, Hỏa, Thủy), bậc T0, đứng cạnh nhau, nhìn sang phải | 3 × (96×96 px), nhân vật cao 60–68 px |
| Ảnh 2 | `MOB_001`, `MOB_007` | Quái Thỏ hoang (64×64) và Phong Lang (96×96), nhìn sang phải | 64×64 px & 96×96 px |
| Ảnh 3 | `STYLE_MAP_CLIFF` (tham chiếu `TS_DQ`) | Góc map 10×6 ô (64 px/ô), vách cliff 2 ô (mặt tối, đỉnh sáng, bóng đổ), cỏ, suối, 1 cây lớn | 640×384 px (10×6 ô 64 px) |
| Ảnh 4 | `STYLE_UI_KIT` (tham chiếu `UI_FRAME_9SLICE`, `UI_BUTTON_MAIN`, `UI_CLOUD_CORNER`) | Bộ khung UI: khung đá xanh xám `#2E3A36`, viền đồng `#B8902A`, thẻ tiêu đề ngọc giản `#F2EBD9`, nút chính, hoa văn mây góc | Theo tỉ lệ 9-slice, pixel thật |
| Ảnh 5 | `ICO_PIL_HP_1`, `ICO_PIL_TRUCCO`, `ICO_WPN_KIM_T0`, `ICO_STN_CH_01`, `ICO_MNT_001` | 5 icon: bình máu, Trúc Cơ Đan, kiếm sắt, đá cường hóa, Lừa xám | 5 × (32×32 px) |

---

## 2. Bảng kết quả & Tự chấm C1–C12 (Đợt 0)

| asset_id | Đã làm | Tự chấm C1–C12 (số câu "Không") | Ghi chú |
| --- | --- | --- | --- |
| `STYLE_CHAR_T0` (`CHR_BODY` / Kim–Hỏa–Thủy T0) | Chưa (chưa xuất PNG) | 12/12 câu "Không" (chưa có ảnh để chấm) | **Lý do chọn theo Art Bible:** Chibi đầu ≈ 1/2,5 thân, nhìn 3/4 sang phải, ánh sáng trên trái, tối đa 3 sắc độ/vùng, viền ngoài `#1B1B24`. Kim: áo `#F2EBD9` + kiếm sau lưng; Hỏa: áo `#C8372D`/`#F28C28` + hồ lô; Thủy: áo `#BFE3F2`/`#3FA9F5` + dải lụa. **Lưu ý:** Việc 1 yêu cầu bậc T0, còn Phụ lục A liệt kê `T1` — ưu tiên vẽ T0 gọn đơn giản theo Việc 1 để khóa dáng gốc. |
| `MOB_001`, `MOB_007` | Chưa (chưa xuất PNG) | 12/12 câu "Không" (chưa có ảnh để chấm) | **Lý do chọn theo Art Bible:** Phong cách "đáng sợ dễ thương", mắt to, dáng tròn, không máu me, nhìn sang phải. `MOB_001` (Thỏ hoang, 64×64, nâu `#A0703C`/`#8B5E34`/`#6B4423`); `MOB_007` (Phong Lang, 96×96, lông tối `#2B2523`/`#3A3A4A`, mắt xanh `#3FA9F5`, bờm gió). |
| `STYLE_MAP_CLIFF` (`TS_DQ`) | Chưa (chưa xuất PNG) | 12/12 câu "Không" (chưa có ảnh để chấm) | **Lý do chọn theo Art Bible:** Khung 640×384 px (10×6 ô 64 px). Vách cliff cao 2 ô có mặt đứng tối (`#6E6A63`/`#4A4741`), đỉnh sáng (`#C9C3B8`/`#9BD45A`), bóng đổ xuống cỏ (`#2E7D32`). Suối dùng `#BFE3F2`/`#3FA9F5`/`#1F6FB2`, cây lớn tán tròn nhiều lớp. |
| `STYLE_UI_KIT` (`UI_FRAME_9SLICE`, `UI_BUTTON_MAIN`, `UI_CLOUD_CORNER`) | Chưa (chưa xuất PNG) | 12/12 câu "Không" (chưa có ảnh để chấm) | **Lý do chọn theo Art Bible:** Khung đá xanh xám, viền đồng `#B8902A` (nhấn `#E8C547`/`#FFF2B3`), thẻ ngọc giản `#F2EBD9`, mây góc cổ trang. **Cảnh báo lệch bảng màu (C3):** Mã `#2E3A36` ở Việc 1 **không có trong bảng 40 màu §1.1**; nếu chạy script ép 40 màu sẽ bị lệch sang `#2B2523` hoặc `#3A3A4A`. Cần xác nhận giữ `#2E3A36` riêng cho UI hay thay bằng `#3A3A4A`/`#4A4741`. |
| `ICO_PIL_HP_1`, `ICO_PIL_TRUCCO`, `ICO_WPN_KIM_T0`, `ICO_STN_CH_01`, `ICO_MNT_001` | Chưa (chưa xuất PNG) | 12/12 câu "Không" (chưa có ảnh để chấm) | **Lý do chọn theo Art Bible:** 5 vật thể tĩnh 32×32 px, căn giữa, nền trong suốt, không vẽ viền phẩm (game tự vẽ), chỉ dùng viền ngoài `#1B1B24`. Bình máu (`#F0533A`/`#C8372D`), Trúc Cơ Đan (viên đan vàng `#E8C547`/`#FFF2B3` có vầng sáng), Kiếm sắt (`#9A948A`/`#5A6B7A`), Đá cường hóa (`#3FA9F5`/`#BFE3F2`), Lừa xám (`#9A948A`/`#6E6A63`). |

---

## 3. Các vấn đề kỹ thuật cần xử lý trước khi khóa Đợt 0

1. **Tạo ảnh thực tế:** Cần chạy ở môi trường có bật công cụ tạo ảnh (Gemini Image / Imagen) hoặc dùng PixelLab MCP cho `STYLE_CHAR_T0` và `MOB_001`, `MOB_007` để đảm bảo đúng kích thước 96×96 px và pixel thật.
2. **Hậu kỳ bắt buộc:** Mọi ảnh sinh từ AI tạo ảnh đều cần qua bước **dọn pixel + ép cứng 40 màu (`palette_master.png`) + tách nền trong suốt PNG** trước khi chấm lại C1–C12.
3. **Điểm cần chốt trong Art Bible:** Màu nền UI `#2E3A36` chưa có trong bảng 40 màu §1.1 (cần chốt thêm vào bảng hay thay bằng màu gần nhất trong 40 màu).