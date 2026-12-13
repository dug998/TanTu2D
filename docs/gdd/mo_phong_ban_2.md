# Mô phỏng bản 2 + chỉ số giữ chân (H4) – Tán Tu (12/12/2026 14:04)

> Phần 5a lịch v11. Script `tools/sim/sim_v11_xa_hoi.py`, bật bản 2 bằng `v2=True`; bản 1 giữ ở `sim_v11_xa_hoi_ban1.py`. Kịch bản ở `tools/sim/ban2.py`, kết quả thô ở `ket_qua_ban2_quet*.json`.
> Mọi lần chạy có 3 hạt ngẫu nhiên, 60 ngày. Mặc định 300 người, trần 15 món, 5% bot, trần bùa 2h x3 + 4h x2 (Q62).

## 1. Bản 2 thêm gì so với bản 1

| Thêm | Cách mô phỏng | Căn cứ |
| --- | --- | --- |
| Chỗ tiêu linh thạch ở NPC (cường hóa, sửa, phí nghề, tinh luyện, trùng luyện) | Mỗi ngày tiêu `tieu_kiem × thu nhập`; dùng linh thạch khóa trước | File 41: tiêu/kiếm của người chuẩn 0,85–0,97 |
| Vé Cổ Thần Chi Địa | Từ Hóa Thần: rơi cực phẩm linh thạch khi chơi chủ động (giao dịch được); 2 lượt/tuần, mỗi lượt 1 viên; thưởng tu vi | Q65 |
| Linh trùng ăn đồ thừa | 30% người chơi từ Kết Đan nuôi; ăn 3 khoáng + 1 thú hồn/ngày | Q76 |
| Đan thú (thức ăn thú) | Luyện đan sư nấu từ **thú hồn**; người Nguyên Anh+ cần 1/ngày, no thì +2% tu vi | Q76 |
| Trần bùa | 2h x3 + 4h x2/ngày | Q62 |
| Trần theo nhóm hàng | Thô (khoáng) 20 + hàng quý 8, so với trần chung 15 | Q63 |
| Bot khôn | Bot chỉ nhặt hàng quý (thú hồn) | rủi ro bản 1 |

## 2. Kết quả chính

### 2.1 Chỗ tiêu linh thạch quyết định chợ lệnh bài Linh Ngọc

| Tiêu/kiếm người chuẩn | Giá lệnh bài 100 Linh Ngọc cuối kỳ, 6 hạt (linh thạch) | Linh thạch tồn của người chuẩn |
| --- | --- | --- |
| Bản 1 (không có chỗ tiêu) | ~190.000 (chạm trần mô hình) | dư |
| 0,80 | 40.000 – 200.000 (trung vị ~125.000) | ~19.000 |
| 0,85 | 8.000 – 64.000 (trung vị ~23.000) | ~16.500 |
| 0,90 | ~11.500 (sập về sàn) | ~9.500 |

- **Không có chỗ tiêu** thì linh thạch dư, lệnh bài đắt vô hạn (đúng như bản 1 cảnh báo).
- **Chỗ tiêu ≥ 0,90** thì người không nạp hết tiền mua lệnh bài. Người nạp bán không ra, giá sập.
- Ngay ở cùng một mức, giá dao động mạnh giữa các lần chạy. Chợ lệnh bài **mỏng và dễ lệch**: một nhóm nhỏ người nạp bán ra là đủ kéo giá.
- **Studio chốt Q80:**
  - Nhắm tiêu/kiếm của người chuẩn khoảng **0,80–0,85**. Phí cường hóa cũ (file 41) đang chỉnh về 0,85–0,97, nên giảm nhẹ cho người chuẩn.
  - Chợ lệnh bài có **khoảng giá cho phép** (sàn/trần, đổi nóng). Khởi điểm 60.000–150.000 linh thạch cho 100 Linh Ngọc, tức khoảng **600–1.500 linh thạch cho 1 Linh Ngọc**.
  - Chốt tỉ giá thật sau test người thật.

### 2.2 Đan thú phải lấy nguyên liệu ngoài chuỗi đột phá
- Lần chạy đầu cho đan thú nấu từ linh thảo cấp thấp. Kết quả: **người chuẩn tới Hóa Thần tụt từ 57% xuống 39%**, vì linh thảo bị đan thú ăn mất, không còn đủ cho đan Kết Đan.
- Đổi sang nấu từ **thú hồn** thì tỉ lệ về lại 43–48%, và 100% người cần đan thú đều có.
- **Luật rút ra:** nguyên liệu cho chỗ tiêu mới **không được dùng chung** với chuỗi đan đột phá (ghi vào Q80).

### 2.3 Thú hồn và khoáng vẫn thừa
- Kể cả có linh trùng ăn và đan thú, giá thú hồn và khoáng vẫn nằm ở **sàn mô hình** mọi kịch bản.
- → Giảm tỉ lệ rơi hai món này khoảng 30–40% ở lần chỉnh đầu (tham số đổi nóng, Q63).

### 2.4 Trần theo nhóm hàng không chặn được bot khôn

| 300 người | Bot chiếm % thú hồn bán ra | Người chuẩn tới Hóa Thần |
| --- | --- | --- |
| 5% bot thường, trần 15 | 0% | 43% |
| 5% bot khôn, trần 15 | 25% | 47% |
| 5% bot khôn, trần nhóm 20/8 | 31% | 45% |
| 15% bot khôn, trần 15 | **53%** | 39% |
| 15% bot khôn, trần nhóm 20/8 | **58%** | 38% |

- Bản 1 tưởng trần 15 chặn được bot. Thật ra chỉ chặn được **bot ngu**, loại nhặt khoáng rẻ.
- Bot khôn chỉ nhặt hàng quý vẫn chiếm 25–58% lượng thú hồn bán ra.
- Trần theo nhóm không giúp, còn tệ hơn một chút.
- **Hướng đúng** (đã có trong sổ, giờ có số làm căn cứ):
  - Q37: phát hiện hành vi bot (treo 20 giờ, chỉ nhặt một món, không chat, không đội);
  - Q56: dưới Trúc Cơ không giao dịch.
- Không siết trần thêm, vì trần thấp hại người chơi thật (bản 1: trần 5 làm tỉ lệ tới Hóa Thần tụt còn 12%).

### 2.5 Các con số khác (300 người, tiêu/kiếm 0,85)

| Chỉ số | Bản 1 | Bản 2 |
| --- | --- | --- |
| Người chuẩn tới Hóa Thần (ngày, % trong 60 ngày) | 41, 43% | 41, 48% |
| Nạp lớn tới Vấn Đỉnh (ngày, %) | 46, 69% (không trần bùa) | 55, 53% (có trần bùa) |
| Người bận tới Nguyên Anh | 26% | 25% |
| Lượt Cổ Thần Chi Địa / 60 ngày | – | ~470 |
| Giá cực phẩm linh thạch | – | ~25.000–45.000 linh thạch |
| Top 1% giữ linh thạch | 20% | 20% |
| Người không nạp bán được hàng mỗi ngày | 40% | 40% |

- 100 người: giá cực phẩm linh thạch cao hơn (ít người Hóa Thần bán) và chợ lệnh bài rất mỏng.
- 500 người: chợ dày hơn, giá ổn hơn.

## 3. H4 – Chỉ số giữ chân và ngưỡng báo động (12 chỉ số sau Q99)

Vận hành theo dõi hằng ngày. Ngưỡng lấy từ mô phỏng bản 1 và bản 2, chỉnh lại sau test.

| # | Chỉ số | Cách đo | Ngưỡng báo động | Việc làm khi chạm ngưỡng |
| --- | --- | --- | --- | --- |
| 1a | **Giữ chân mọi lượt cài** D1 / D7 / D30 (sửa Q99 theo G14; mặt bằng VN 19% / 5%, RPG toàn cầu 30,5% / 9,85% / 3,48%) | Theo tài khoản mới | **D1 < 25%, D7 < 8%, D30 < 3%** (mục tiêu D1 ≥ 30%, D7 ≥ 10%, D30 ≥ 4%) | Xem phễu tân thủ (3b.4) và chỉ số 11, 12 |
| 1b | Giữ chân **người đã qua D7**, theo kiểu người chơi (bận < 2h, chuẩn 2–5h, cày > 5h online/ngày) | Theo tài khoản, tách người nạp / không nạp | D30 bận < 35%, chuẩn < 50% (ngưỡng mô phỏng cũ, chỉ áp nhóm này) | Xem chỉ số 4, 5 |
| 2 | Người không nạp bán được ≥ 1 món/ngày | Chợ + giao dịch tay đôi | < 30% | Tăng cầu: thêm công thức, nhiệm vụ thu mua NPC |
| 3 | Kẹt đột phá > 3 ngày | Đủ tu vi mà chưa đột phá | > 5% người đang chơi | Tăng tỉ lệ rơi nguyên liệu đan (đổi nóng) |
| 4 | Số ngày từ mốc gần nhất | Mốc = cảnh giới, mốc tuần, đồ mới, thú, danh hiệu | > 7 ngày ở > 20% người bận | Bật mốc tuần dự phòng (mục 4) |
| 5 | Bỏ game trong 24h sau khi bị PK | So với người không bị PK | > 2 lần mức nền | Xem lại vùng PK, phạt nghiệp |
| 6 | Giá đan đột phá so với giá gốc | Trung vị ngày | < 0,5 hoặc > 2 lần | Đổi nóng tỉ lệ rơi linh thảo (Q63) |
| 7 | Chờ ghép đội | Thời gian chờ | > 2 phút ở > 20% lượt | Hạ số người tối thiểu, mở phó bản 2–3 người |
| 8 | Giá lệnh bài Linh Ngọc | Trung vị ngày | Chạm sàn hoặc trần 3 ngày liền | Xem chỉ số 9 |
| 9 | Tiêu/kiếm linh thạch người chuẩn | Theo cảnh giới | < 0,75 hoặc > 0,90 | Chỉnh phí cường hóa/nghề |
| 10 | Bot chiếm % hàng quý bán ra | Theo cờ hành vi Q37 | > 15% | Siết phát hiện bot, không siết trần chung |
| 11 | Người mới có ≥ 1 lượt tổ đội / phó bản trong ngày 1 | Theo tài khoản mới | < 60% | Hạ mốc Linh Huyệt, tăng ghép đội tự động |
| 12 | Người mới vào gia tộc trước ngày 7 | Theo tài khoản mới | < 40% | Đẩy gợi ý gia tộc, quà vào gia tộc |

## 4. Mốc nhỏ hằng tuần cho người bận (ngày 22–38, Kết Đan → Nguyên Anh)

Mô phỏng cho thấy người bận đứng ở Kết Đan khoảng 16 ngày, không có mốc lớn nào. Mỗi tuần 1 mốc nhìn thấy được, làm được trong 1–2 giờ chơi chủ động trong tuần, dùng hệ đã có:

| Tuần | Ngày | Mốc | Hệ dùng |
| --- | --- | --- | --- |
| 4 | 22–28 | Nuôi **linh trùng** đầu tiên + nghề lên bậc 2 (danh hiệu nghề) | Q76, Q77 |
| 5 | 29–35 | Thu phục **khí linh** cho pháp bảo + 3 khối **băng tinh ký ức** (mỗi khối 1 đoạn truyện) | Q36, Q65 |
| 6 | 36–38 | **Trở về Triệu Quốc** chương 1 (mở trước khi lên Nguyên Anh) + thời trang tông môn bậc 3 | cây truyện nhánh 4, file 40 |

- **Luật chung:**
  - Mốc tuần không cộng tu vi lớn, để không phá nhịp cảnh giới.
  - Mốc cho thứ **thấy được**: danh hiệu, thú, đoạn truyện, ngoại hình.
  - Tàn hồn dẫn đường (Q71) báo khi có mốc mới.
  - Bắt kịp (Q43) vẫn chạy song song.
- Mô phỏng chưa đo được tác dụng của mốc tuần, vì tỉ lệ bỏ game là giả định. Đo bằng chỉ số 4 khi test.

## 5. Hai rủi ro
1. Chợ lệnh bài mỏng, giá lệch mạnh. Khoảng giá cho phép giữ chợ khỏi sập, nhưng tỉ giá thật chỉ biết khi có người nạp thật.
2. Mô hình vẫn tự đặt tỉ lệ bỏ game và giá gốc. Kết quả dùng để so các phương án với nhau, không phải dự báo.

## 6. Ba hướng tiếp
1. Phần 5b: đưa Q80, Q81 vào dữ liệu và file 16, 41 (tiêu/kiếm mục tiêu, khoảng giá lệnh bài, giảm rơi thú hồn/khoáng).
2. Ghép kết quả G7 và G8 khi khách hàng gửi, rồi xuất GDD v11 + báo cáo.
3. Test người thật: đo 12 chỉ số ở mục 3 ngay từ ngày đầu (Q99).
