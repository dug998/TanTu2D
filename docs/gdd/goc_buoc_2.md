# Xây gốc ở Bước 1 để lên Âm Hư – Dương Thực – Bước 2 không đổ

> Studio · 11/12/2026 23:50 · theo yêu cầu khách hàng 23:34: "Tuy làm đến Vấn Đỉnh nhưng phải chuẩn bị lên Âm Hư Dương Thực và B2; Vấn Đỉnh cần xây gốc để lên B2 không bị đổ vì gốc ban đầu yếu, thiếu sót."
> Game: **Tán Tu** (tên mới, trước là Nghịch Thiên). Phạm vi bản đầu vẫn dừng ở Vấn Đỉnh.

---

## 0. Kết luận trước

- Bản đầu **khóa ở Vấn Đỉnh**, nhưng mọi bảng dữ liệu, kiểu số, hệ năng lượng, ý cảnh, bản đồ, phe phái phải **có chỗ sẵn** cho 3 tầng tiếp theo: **Âm Hư – Dương Thực** (quá độ), **Khuy Niết – Tịnh Niết – Toái Niết** (Bước 2 thật), **Thiên Nhân Ngũ Suy** (kiếp cuối Bước 2).
- Quan trọng nhất về thiết kế: truyện nói sang Bước 2 phải có **bản nguyên**, và bản nguyên của nhân vật chính mọc từ **ý cảnh** đã ngộ ở Bước 1 (sinh tử → nhân quả → chân giả). Vì vậy **Ý Cảnh ở Bước 1 chính là cái gốc**. Ý Cảnh làm nông (chỉ +% sát thương) thì lên Bước 2 sẽ đổ.
- Đề xuất mới: chỉ số **Căn Cơ Vấn Đỉnh**: ghi lại người chơi đã xây gốc dày hay mỏng. Khi mở Bước 2, căn cơ quyết định điểm xuất phát, không chặn người chơi mà cho họ biết phải bù chỗ nào.

---

## 1. Truyện nói gì về đoạn chuyển Bước 1 → Bước 2 (đã có trong cây)

| Mốc | Truyện | Nguồn |
| --- | --- | --- |
| Anh Biến | Linh lực chuyển thành **Tiên Lực** | Gemini; ch.395 |
| Vấn Đỉnh | Thiên Nghịch Châu đủ **ngũ hành**; đột phá ở Yêu Linh Chi Địa | Gemini + khách hàng xác nhận |
| Vấn Đỉnh đại viên mãn | ch.732 | Mục lục |
| Âm Hư – Dương Thực | Quá độ: tách rồi dung hợp hư–thực, âm–dương | Gemini |
| Khuy Niết (Bước 2) | ch.851; ý cảnh nhân quả ngưng thành thực thể nhập vào thân | Mục lục; ch.851 |
| Bước 2 cần | **Bản nguyên** – khoảng cách lớn với Bước 1 | Nghiên cứu phiên trước |
| Ý cảnh → đạo | Sinh tử → nhân quả → chân giả; về sau đều là đạo của chính mình | ch.264, 670, 724 |

---

## 2. Bảy lớp gốc phải chuẩn bị từ bây giờ

Mỗi dòng: việc cần có · trạng thái so với GDD v10.1 · ai làm · làm khi nào.

### 2.1 Kiểu số và mã (Dev)

| Việc | GDD hiện tại | Đề xuất |
| --- | --- | --- |
| Tu vi, linh thạch dùng số 64 bit | **ĐÃ CÓ** (file 00: `long` C#, `BIGINT` MySQL; file 33 kẹp tràn int64) | Giữ. Kiểm thêm: sát thương, HP, lực chiến, kinh nghiệm thú cưng cũng phải 64 bit |
| Mã cảnh giới mở rộng | REALM_01–07 | Đặt trước **REALM_08 Âm Hư, REALM_09 Dương Thực, REALM_10–12 Khuy/Tịnh/Toái Niết, REALM_13 Thiên Nhân Ngũ Suy** trong bảng với cờ `mo = 0` |
| Cấp tối đa không viết cứng | Lv 63 | Cấp tối đa đọc từ `server_config` (đề xuất luật LT36: không có số 63 viết cứng trong code) |
| Giao thức gói tin | — | Trường cảnh giới, cấp, cấp ý cảnh dùng ít nhất 16 bit |

### 2.2 Năng lượng (Combat + Dev)

| Việc | GDD | Đề xuất |
| --- | --- | --- |
| Loại năng lượng của chiêu | Chưa có trường | Mỗi chiêu có `nang_luong` = **LINH_LUC / TIEN_LUC / BAN_NGUYEN**. Bước 1 dùng 2 loại đầu; Anh Biến chuyển Tiên Lực (chiêu đổi màu trắng/vàng). Bước 2 thêm Bản Nguyên mà không viết lại hệ chiêu |
| Công thức sát thương | 01_chi_so_cong_thuc | Thêm hệ số theo **chênh lệch Bước** (Bước 2 đánh Bước 1 bị áp chế mạnh), để trống giá trị cho Bước 2 |

### 2.3 Ý Cảnh = hạt giống Bản Nguyên (Lead GD + Combat)

| Việc | GDD | Đề xuất |
| --- | --- | --- |
| Nhánh ý cảnh | Ý Cảnh cấp 1–10, +2% mỗi cấp (file 37) | **NÊN ĐỔI** như phần 1: nhánh **Sát Lục / Sinh Tử**, chạm **Nhân Quả** cuối Vấn Đỉnh |
| Trần cấp | 10 | Bảng `dao_cap` có cột `buoc`; Bước 1 trần 10, Bước 2 mở 11+ mà không đổi cấu trúc |
| Chuyển sang bản nguyên | Không có | Ở Bước 2: mỗi nhánh ý cảnh đạt viên mãn → **1 hạt bản nguyên** cùng tên. Người có 2–3 nhánh viên mãn có nhiều lựa chọn bản nguyên hơn (đúng truyện: nhân vật chính có sinh tử + nhân quả + chân giả) |

### 2.4 Căn Cơ Vấn Đỉnh (mới – trả lời trực tiếp "gốc yếu thì đổ")

Chỉ số tổng hợp, hiện trong bảng nhân vật từ Hóa Thần trở đi; **không ảnh hưởng sức đánh Bước 1**, chỉ ghi lại độ dày của gốc.

| Thành phần | Lấy từ (đều có trong cây) | Trọng số đề xuất |
| --- | --- | --- |
| Ý cảnh: số nhánh viên mãn | Sát Lục / Sinh Tử / Nhân Quả | 30% |
| Ngũ hành: đủ 5 tinh hoa | Điều kiện Vấn Đỉnh (truyện) | 20% |
| Thần Thức | DAO_THANTHUC | 15% |
| Thể tu Cổ Thần: số sao | Nhánh luyện thể | 15% |
| Tâm cảnh: đã qua Hóa Phàm, Tâm ma, báo thù / nhân quả sạch | Phó bản Hóa Phàm, Sổ Nhân Quả | 10% |
| Đan dược đã dùng để đẩy tu vi (càng nhiều càng **trừ**) | Kinh tế đan | −10% đến 0 |

Khi mở Bước 2:
- Căn cơ quyết định **tỉ lệ thành công Âm Hư** và **số hạt bản nguyên ban đầu**.
- Căn cơ thấp **không bị chặn**: được phó bản "bù gốc" (khó, chậm). Truyện cũng vậy: ai gốc mỏng thì kẹt lâu.
- Đúng tinh thần Phàm Nhân Tu Tiên mà Gemini nêu: cày đan lên nhanh ở đầu được, nhưng trả giá về sau.
- Rủi ro: người chơi thấy "điểm phạt" sẽ khó chịu → hiển thị dạng **"gốc dày / mỏng"** kèm gợi ý bù, không hiện số trừ.

### 2.5 Kinh tế (Economy)

| Việc | GDD | Đề xuất |
| --- | --- | --- |
| Tiền chính | Linh thạch, đến Vấn Đỉnh khoảng 600.000/ngày (file 02) | **Không thổi phồng linh thạch cho Bước 2.** Bước 2 dùng tiền tầng mới (truyện: tiên ngọc → tiên tinh) |
| Tiên Ngọc | Có trong cây (Vũ Chi Tiên Giới) | Ra mắt ở Hóa Thần–Anh Biến như **tài nguyên khan hiếm**; Bước 2 là tiền chính → người chơi Bước 1 tích trữ có giá trị |
| Đồ Bước 1 khi lên Bước 2 | — | Đồ Bước 1 **không thành rác**: luyện hóa ra nguyên liệu, hoặc pháp bảo bản mệnh nâng tiếp |
| Tràn tu vi ở lv 63 | — | Tu vi vượt trần được **tích vào "bình cảnh"**, có trần (ví dụ 30 ngày). Mở Bước 2 thì đổ vào Âm Hư. Không phí thời gian người cày, không cho ai nhảy vọt |

### 2.6 Thế giới và cốt truyện (Content)

| Việc | Đề xuất |
| --- | --- |
| Quốc cấp | Bảng quốc cấp tới 9; server dừng ở 5. Cấp 6+ = tinh cầu, tinh vực (La Thiên), Tu Chân Liên Minh: có tên trong dữ liệu, chưa mở |
| Bản đồ | Mỗi map có trường `tang_the_gioi` (quốc / tinh cầu / tinh vực / tiên giới). Bước 2 thêm tầng, không đổi cấu trúc |
| Mạch truyện bỏ ngỏ cuối Bước 1 (hook sang Bước 2) | Tàn hồn Lý Mộ Uyển; Thác Sâm; âm mưu Thiên Vận Tử; Thanh Thủy; Tư Đồ Nam (thân Tôn Thái, gặp lại ở La Thiên); Tham Lang. Mỗi mạch có ít nhất 1 nhiệm vụ "chưa giải" ở Vấn Đỉnh |
| Đại năng giáng thế | Đã hiển thị tên cảnh giới Bước 2–3 → dùng chung bảng REALM 08+ |

### 2.7 Art (chỉ để chừa chỗ)

| Việc | Đề xuất |
| --- | --- |
| Màu năng lượng | Linh lực (màu hệ) → Tiên Lực (lõi trắng + viền vàng phủ lên màu hệ) → **Bản Nguyên: lõi đen hư không + viền màu nhánh ý cảnh** (Q51; tránh trùng Hồn Phiên đen/tím khói) |
| Paperdoll | Bộ lớp áo theo cảnh giới đã có 82 lớp (v10.2 phiên 1) → chừa mã lớp cho Âm Hư trở đi |
| VFX | Kiếp **Thiên Nhân Ngũ Suy** (5 kiếp) dùng lại khung thiên kiếp 6 đợt |

---

## 3. Vấn Đỉnh phải "dày" thế nào (nội dung cần có trong bản đầu)

Theo cây (nhánh 7), Vấn Đỉnh không chỉ là thêm 9 cấp, mà là **cảnh giới xây gốc**:

1. Đột phá vào: Vấn Đỉnh chi tinh + Thăng Tiên Quả + **đủ 5 tinh hoa ngũ hành**, độ kiếp trong Yêu Linh Chi Địa.
2. Trong Vấn Đỉnh: hoàn thiện 2 nhánh ý cảnh; chạm Nhân Quả; luyện thể Cổ Thần lên sao; Thần Thức tối đa; pháp bảo bản mệnh cuối.
3. Vấn Đỉnh đại viên mãn: **tường bản nguyên**, bình cảnh tích tu vi, bảng "Căn Cơ" hiện đủ.
4. Nội dung Vấn Đỉnh đang có trong cây: Hoàng Tuyền, Lôi Tiên Điện → Lôi chi Tiên Giới, Thiên Trượng Cấm Địa, Viễn Cổ Tiên Vực, Vọng Nguyệt, Tham Lang, Thiên Vận Tử truy sát.

---

## 4. So với GDD v10.1

- **ĐÃ CÓ:** số 64 bit cho tu vi/linh thạch; khung thiên kiếp 6 đợt; Phân Thân Vấn Đỉnh (dao_he: DAO_PHANTHAN mở ở REALM_07); Thần Thức 10 cấp.
- **THIẾU:** REALM_08+ để trống; trường năng lượng chiêu; cột `buoc` ở dao_cap; Căn Cơ; bình cảnh tích tu vi; tầng thế giới trên map; tiền tầng Bước 2.
- **NÊN ĐỔI:** Ý Cảnh +2%/cấp → nhánh có chuyển sang bản nguyên.
- Luật validator đề xuất: **LT36** (không viết cứng lv 63 / REALM_07 là cuối), **LT37** (mọi chiêu có `nang_luong`).

## 5. Hai rủi ro

1. **Làm thừa:** chừa chỗ quá nhiều làm chậm bản đầu. Giới hạn: chỉ chừa **cấu trúc** (cột, mã, cờ), **không làm nội dung** Bước 2.
2. **Căn Cơ thành gánh nặng tâm lý:** người chơi sợ "sai gốc" nên không dám chơi. Phải luôn có đường bù gốc, và đừng công bố công thức chi tiết trước khi mô phỏng.

## 6. Ba hướng

1. **Studio khuyên:** phiên 4 đưa mục 2.1–2.3 + Căn Cơ vào concept phần 3 làm yêu cầu bắt buộc; khi dev chạy lại (sau duyệt concept) thêm LT36/LT37.
2. Làm thêm "lộ trình Bước 2" 1 trang (chỉ khung: cảnh giới, map, tiền, mạch truyện) để đội hình dung đường dài.
3. Bỏ Căn Cơ, chỉ giữ chừa chỗ kỹ thuật (rẻ hơn, nhưng mất phần "gốc dày/mỏng" khách hàng muốn).
