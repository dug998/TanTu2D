# Đối chiếu G11 – soát độc lập GDD v11.1 (12/12/2026 21:15)

> **Ai làm:** studio tự đánh giá. Khách hàng chỉ chuyển file.
> **Cách xét:** một ý của G11 được nhận khi kiểm lại trên tài liệu hoặc dữ liệu thấy đúng. Nhận thì sửa ngay; bác thì ghi dẫn chứng.

## 1. Việc 1 – 12 mâu thuẫn

**Kết quả:** nhận 11, nhận một phần 1. Không có mục nào bác hẳn.

| # | Lỗi G11 nêu | Kết luận | Đã sửa vào đâu |
| --- | --- | --- | --- |
| 1 | Số boss lúc ghi 61, lúc ghi 62 | **Nhận.** `boss_v11.csv` có 62 dòng | Q64, cây gốc, phan-tich (4 chỗ) → 62 |
| 2 | Cây gốc vẫn ghi tọa kỵ sao 0–5 | **Nhận** | Cây gốc nhánh 4 → sao 0–9, cấp, trang bị thú (Q89) |
| 3 | Mục 3 phan-tich còn "nhánh luyện thể" | **Nhận** | Đổi thành nâng bộ cải trang Cổ Thần (Q90, Q94) |
| 4 | Cổ Thần sao 1: Kết Đan hay Hóa Thần | **Nhận.** Chốt ở Q94, **sau G13 thay bằng Q97** (sao 1 Hóa Thần) | `co_toc_bo`, phan-tich mục 3, đối chiếu G9/G10 |
| 5 | Phan-tich còn ghi "5 nhánh Ý Cảnh" | **Nhận** | Mục 1 (#4) và mục 9.2 → 3 Ý Cảnh + 3 Thuật Đạo |
| 6 | Cây gốc ghi Q01–Q88, thiếu Q93 | **Nhận** | Đầu cây gốc → Q01–Q95; thêm dòng Q93, Q94 |
| 7 | Nhãn "chờ G7" còn sót | **Nhận** | Q67, Q74, phan-tich mục 7 và 9.1. Tị Thiên Quan chuyển sang chờ G12 (⚠) |
| 8 | Cổ Thần Chi Địa lớp 2 ghi 3–5 người, Q61 ghi 2–5 | **Nhận** | Phan-tich → 2–5 người |
| 9 | Xạ Thần Xa (Anh Biến) là thưởng của boss Vấn Đỉnh B702 | **Nhận** | `pet_story`, `toa_ky_v11` → Vấn Đỉnh |
| 10 | B405 xếp ở Nguyên Anh nhưng diễn ra ở lớp 1 (Kết Đan) | **Nhận.** Giữ mã để khỏi sửa dây chuyền | `boss_v11` cảnh giới → Kết Đan; ghi chú trong phan-tich |
| 11 | "Phường thị ẩn danh" mâu thuẫn với việc loại "hội kín ẩn danh" | **Nhận một phần.** Hai thứ khác nhau, nhưng chưa định nghĩa rõ | Q95 (5) |
| 12 | Phan-tich mục 7 thiếu REALM_13 | **Nhận** | Thêm Thiên Nhân Ngũ Suy |

## 2. Ba điểm trọng yếu

### Kho chung SĐT

- **Kết luận: nhận.** Đây là lỗi thật của studio.
- Q61 cho kho chung cất được đồ khóa, nên vô hiệu hóa luật khóa quà miễn phí ở Q79.
- **Sửa (Q94):**
  - Kho chung chỉ nhận đồ giao dịch được và đồ khóa phát sinh (rơi vượt trần, đồ PK rơi).
  - Tài khoản dưới Trúc Cơ không gửi vào kho chung.
  - Thêm trần theo SĐT: 30 món không khóa mỗi ngày.
  - Đổ thạch 20 viên mỗi ngày tính theo SĐT.
  - Tài khoản phụ được bỏ qua chuỗi tân thủ.
- Lối chơi nhiều tài khoản của khách hàng (Q61) vẫn giữ nguyên.

### Cổ Thần sao

- **Kết luận: nhận** (Q94).
- **Mốc mới:**
  - sao 1 ở Kết Đan: lớp 1, băng tinh ký ức;
  - sao 2 ở Hóa Thần: lớp 2, máu Cổ Thần;
  - sao 3 ở Vấn Đỉnh.
- Mốc này khớp Q65 và truyện.

### 7 ngày đầu

- **Kết luận: nhận một phần.** Một số nhận xét của G11 chưa đúng:
  - Người chơi chuẩn tới Trúc Cơ khoảng **ngày 3** (Ngưng Khí 32 giờ, file 38), nên khóa giao dịch chỉ chạm 3 ngày đầu, không phải cả tuần.
  - Đã có sẵn Mục tiêu 7 ngày và quà đăng nhập 7 ngày (file 15).
  - Đã có map vé linh thạch `MAP_V01` từ Trúc Cơ (file 06) và Gói Trúc Cơ (file 23).
- **Nhận:** cần một mốc nhìn thấy được cho mỗi ngày 1–7 (Q95).
- **Phát hiện thêm:** gọi `MAP_V01` / `MAP_V03` là "VIP" dễ lẫn với map VIP nạp của Q14. Đã làm rõ ở Q95.

## 3. Việc 2 – lỗ hổng người chơi

**Người mới**

| Ý G11 | Kết luận | Xử lý |
| --- | --- | --- |
| Quá tải thuật ngữ, ngại mở web | Nhận | Thẻ giải thích 2 dòng trong game (Q95) |
| Cốt truyện "đi sau một bước" + bộ tên A gây rời rạc | Nhận một phần | Tàn hồn dẫn đường đã kể bối cảnh (Q71). Viết lời bộ A trong đợt đặt tên |
| Phải chọn Thuận / Nghịch quá sớm, không đổi được | **Bác.** Đã có quy tắc đổi 1 lần, nhưng chưa ghi vào sổ | Ghi vào Q95 |
| 7 ngày đầu khô khan | Nhận một phần | Xem §2 |

**Người chơi nhiều tài khoản**

| Ý G11 | Kết luận | Xử lý |
| --- | --- | --- |
| Kho chung chuyển đồ khóa | Nhận | Q94 |
| Nhân 5 trần giao dịch và đổ thạch | Nhận | Trần theo SĐT (Q94) |
| Tài khoản dưới Trúc Cơ có dùng kho chung không | Nhận | Không được (Q94) |
| Phải chạy tân thủ lặp lại | Nhận | Bỏ qua tân thủ cho tài khoản phụ (Q94) |

**Người nạp vừa**

| Ý G11 | Kết luận | Xử lý |
| --- | --- | --- |
| Tuần đầu không có gì để tiêu | Nhận một phần | Gói Trúc Cơ, Tu Tiên Lệnh, Lệnh Súc Địa đã có. Bùa từ Nguyên Anh là quyết định của khách hàng (Q14), giữ |
| Hệ thống may rủi đốt tài nguyên | Nhận một phần | Đã có vé bảo hiểm cường hóa (Q14) và cộng may mắn khi lên sao tọa kỵ thất bại (`toa_ky_sao`). Kiểm lại khi cân bằng |
| ×0,5 PvP không ghi rõ gây bức xúc | Nhận | In 2 con số trên món đồ (Q95) |
| Điểm nóng bị bang lớn chiếm | **Bác.** Đây là thiết kế rủi ro đổi lấy phần thưởng | Trong thành vẫn luyện được tới thượng phẩm (Q85) |

## 4. Việc 3 – thiếu để dựng game

| # | Thiếu | Kết luận | Làm ở đâu |
| --- | --- | --- | --- |
| 1 | Kho chung: danh sách, số ô, khóa khi 2 acc mở cùng lúc | Nhận | dev_spec, đợt chia lớp |
| 2 | Độ tinh: phân phối xác suất, trùng luyện | **Bác một phần.** Đã có `do_tinh_luat.csv` (P(100) = 2%) | Bổ sung luật tụt % khi trùng luyện + UI ở đợt cân bằng |
| 3 | Đan lôi: điểm địa hỏa, cơ chế chặn sét, bị giết giữa lúc luyện | Nhận | dev_spec + đặt điểm trên map |
| 4 | Đổ thạch: bảng vật phẩm, tiểu boss, tranh chấp | Nhận | Đợt cân bằng |
| 5 | Tọa kỵ: dòng item, tỉ lệ sao, thanh no, linh trùng | **Bác một phần.** Tỉ lệ sao đã có (`toa_ky_sao.csv`) | Dòng item + thanh no + linh trùng ở đợt chia lớp |
| 6 | Pháp bảo: chỉ số, ôn dưỡng, dòng Dị | Nhận | Đợt cân bằng |
| 7 | Kỹ năng 6 nhánh, Phàm Tâm | Nhận | Đợt cân bằng (sau chia lớp) |
| 8 | Chỉ số 62 boss, boss_phase, 62 Chiêu Văn | Nhận | Đợt cân bằng; boss lớp 1 làm trước |
| 9 | Bộ tên A, màu Thiên Vận, Lôi Oa | Nhận | Bộ A trước khi công khai; Thiên Vận và Lôi Oa ⚠ chờ G12 / G13 |
| 10 | Giao diện các tính năng v11 | Nhận | Wireframe ở đợt chia lớp |

Ghi chú: G11 nói `ten_rieng.csv` có 79 tên; thực tế có 92. Lệch nhỏ, không ảnh hưởng.

## 5. Điểm G11 chấm và nhận xét của studio

- **Rõ ràng 6,5 / 10:** đúng. Nguyên nhân là sửa quyết định nhanh mà tài liệu con theo không kịp. **Luật mới:** mỗi quyết định sửa phải kèm danh sách file con cần sửa và quét chuỗi cũ trước khi đóng.
- **Cân bằng 6 / 10:** lỗi kho chung là chính, đã sửa.

## 6. Còn treo ⚠

- Lôi Oa: mốc thu phục và hình thái cưỡi.
- Tị Thiên Quan: quan tài hay cửa ải.
- Thiên Vận 7 màu.
- Mốc chương sao Cổ Thần (mốc trong game đã chốt ở Q94).

Tất cả chờ G12, G13 và câu trả lời của Tako.
