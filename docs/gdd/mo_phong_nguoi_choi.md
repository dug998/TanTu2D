# Mô phỏng người chơi Tán Tu – 100 đến 500 người, 60 ngày (bản 1)

Ngày 12/12/2026. Studio Tán Tu. Script: `tools/sim/sim_v11_xa_hoi.py` (chạy lại: `python3 sim_v11_xa_hoi.py --N 300 --ngay 60 --cap 15 --bot 0.05`), kịch bản `chay_kich_ban.py`, `bien_the.py`, `da_acc.py`. Kết quả thô: `ket_qua_kich_ban.json`, `ket_qua_bien_the.json`, `ket_qua_da_acc.json`.

## 1. Đọc nhanh

| Câu hỏi | Kết quả (mặc định: trần 15 món/ngày, 5% bot) |
| --- | --- |
| Người chơi chuẩn vào Hóa Thần ngày nào? | **Ngày ~42**, 45% đạt trong 60 ngày. File 48 (không có chợ) là ngày 37–39 → chợ và chuỗi nguyên liệu làm chậm 3–5 ngày |
| Người cày | Hóa Thần **ngày ~31**, Anh Biến ~48 |
| Người bận (1h + treo) | **Không ai tới Hóa Thần** trong 60 ngày; Nguyên Anh ngày ~38, chỉ 26% đạt |
| Nạp lớn, bùa không giới hạn | Hóa Thần ngày ~26, **Vấn Đỉnh ngày ~48–51** – nhanh gấp đôi người cày |
| Nạp lớn, trần bùa 2h x3 + 4h x2/ngày | Hóa Thần ~29, Vấn Đỉnh ~56 |
| Người đầu server tới Hóa Thần | Ngày 22–23, luôn là nạp lớn |
| Tổ đội | ~55% người chơi vào đội mỗi ngày; 89% lượt thắng; 70% đội có phái Mộc |
| Người không nạp bán được hàng | ~38% mỗi ngày bán được ít nhất 1 món trên chợ |
| Giàu nghèo | Top 1% giữ 15–20% tổng linh thạch |
| Đa tài khoản (20% người chơi có 3–5 acc) | Chiếm ~25% lượng bán trên chợ; tài khoản chính nhanh hơn **1–2 ngày**; người 1 acc **không bị chậm đi** |

## 2. Mô hình (để bên khác kiểm)

**Số liệu lấy từ GDD:** bảng cảnh giới file 02 (tổng tu vi, tu vi/GQĐ), linh thạch/GQĐ và tỉ lệ thường:khóa file 05 §2, GQĐ file 00 §5.6 (chủ động 1.0, treo 0.6, bế quan 0.3), đan đột phá theo `data/realm.csv`, tổ đội 2–5 người và thưởng +10%/người file 19.

**Luật đã chốt đưa vào:** Q14 bùa từ Nguyên Anh, map VIP từ Hóa Thần; Q32 chuỗi Hóa Phàm 7 ngày; Q38 đồ PK rơi thành đồ khóa; Q43 bắt kịp; Q53–Q57 (3 chuỗi nguyên liệu chéo, dưới Trúc Cơ không giao dịch, trần đồ không khóa/ngày, lệnh bài Linh Ngọc thuế 10%).

**Người chơi:**

| Kiểu | Tỉ lệ | Chủ động + treo + bế quan (giờ/ngày) |
| --- | --- | --- |
| Bận | 35% | 1 + 4 + 8 |
| Chuẩn | 35% | 3 + 9 + 8 |
| Cày | 15% | 6 + 14 + 4 |
| Nạp nhỏ | 10% | như Chuẩn + 1 bùa x3 + 1 bùa x2/ngày, 1 vé VIP/ngày |
| Nạp lớn | 5% | như Cày + bùa x3 cả ngày, 4 vé VIP/ngày |
| Bot | 0–15% thêm | treo 20h, chỉ lên tới Kết Đan, cày khoáng và thú hồn |
| Acc phụ | 0–40% người Chuẩn/Cày có thêm 2–4 acc | treo 16h, chủ động 0.5h; dồn hàng về acc chính qua kho chung |

Phái chia đều 5 hệ; 20% làm luyện đan, 15% luyện khí; 10% thích PK. Mỗi ngày có 1% người mới vào.

**Vòng một ngày:**
1. Tu luyện, nhận linh thạch.
2. Thu thập: khoáng khi treo; linh thảo ở vùng PK; thú hồn từ quái tinh anh và map VIP; hỏa chủng từ shop Linh Ngọc.
3. PK cướp 30% linh thảo; đồ cướp thành đồ khóa.
4. Ghép đội phó bản theo tầng cảnh giới, rơi yêu đan.
5. Boss thế giới: top 10 mỗi tầng nhận yêu đan.
6. Luyện đan (3 thảo + 2 yêu đan, 70%); luyện khí (4 khoáng + 2 thú hồn + 1 hỏa chủng, 75%).
7. Chợ khớp cung–cầu từng mặt hàng, thuế 5%. Giá đi theo lệch cung–cầu, giới hạn 0.2–5 lần giá gốc.
8. Đột phá: cần đan đúng tầng, độ kiếp 85%.
9. Bỏ game.

**Giả định chưa có trong GDD (cần playtest thật):**
- Hệ số nhiệm vụ 1.19 (để khớp file 48).
- Tỉ lệ rơi linh thảo 0.5–1.0 món/giờ.
- Tỉ lệ thắng phó bản: 55% gốc, +25% nếu có Mộc, +10% nếu có Thổ.
- **Tỉ lệ bỏ game:**
  - Mỗi ngày: Bận 2.5%, Chuẩn 1.5%, Cày 1%, Nạp nhỏ 0.8%, Nạp lớn 0.5%.
  - Cộng thêm khi kẹt đột phá 3 ngày, khi tụt 2 cảnh giới so với trung vị, khi bị giết.
  - Trừ bớt khi bán được hàng.
- Giá gốc mỗi mặt hàng.
- **Chưa mô phỏng chỗ tiêu linh thạch** (cường hóa, sửa đồ, shop NPC). Vì vậy mọi kết quả về giá linh thạch chỉ là chỉ báo.

**Tổng số lượt chạy:** 108 lượt ma trận (N 100/300/500 × trần 5/15/30/không trần × bot 0/5/15% × 3 hạt ngẫu nhiên), 50 lượt biến thể, 48 lượt đa tài khoản.

## 3. Kết quả theo câu hỏi

### 3.1 Số người 100 – 300 – 500

Chỉ số tính trên đầu người gần như không đổi giữa 100 và 500 người: ngày vào cảnh giới lệch ≤2 ngày, tỉ lệ đội thắng 87–90%, tỉ lệ bán được hàng 37–41%.

Khác nhau ở **độ dày chợ**:
- 100 người: chỉ ~4 viên đan đột phá được mua bán mỗi ngày trên toàn server.
- 500 người: ~18 viên/ngày.
- Ở 100 người, đan Vấn Đỉnh có ngày không có ai bán, nên người kẹt phải tự cày.

→ Server đông dưới ~150 người đang hoạt động thì chuỗi nguyên liệu chéo dễ đứt. Cần gộp kênh (Q35 đã có server một khối nhiều kênh) và NPC thu mua/bán sàn cho đan cấp thấp.

### 3.2 Trần đồ không khóa mỗi ngày (Q56)

| Trần/ngày/acc | Người Chuẩn tới Hóa Thần | Người kẹt đột phá (500 người) | Bot chiếm hàng thú hồn |
| --- | --- | --- | --- |
| 5 món | **12%** | 124 | 0% |
| 15 món | 46–49% | 13–30 | 0% |
| 30 món | 43–49% | 19–21 | 0% |
| Không trần | 46–48% | 18–24 | **15–32%** |

- **Trần 5 làm nghẹt cả game**: người chơi thật không có đủ hàng để bán cho nhau.
- **Trần 15 gần như không chạm người chơi thật** nhưng chặn được bot ở hàng quý. Lý do là bot hết trần bằng khoáng (hàng rẻ) trước.
- Nếu bot khôn, chỉ nhặt hàng quý, trần 15 không đủ. Bản 2 nên chia trần theo nhóm hàng.

### 3.3 Tỉ lệ rơi linh thảo – chỗ nhạy nhất

300 người, trần 15, bot 5%, 5 hạt:

| Linh thảo/giờ ở vùng PK | Chuẩn tới Hóa Thần | Người kẹt đột phá | Giá đan Hóa Thần cuối kỳ |
| --- | --- | --- | --- |
| 1.0 | 45% | ~8 | 14.400 (giá sàn – thừa) |
| 0.8 | 43% | ~16 | 14.400 |
| 0.7 | 38% | ~22 | 14.400 |
| 0.5 | **22%** | ~44 | ~150.000–210.000 |
| 0.3 | **8%** | ~77 | ~290.000 |

Đổi một con số rơi đồ làm tỉ lệ người chuẩn tới Hóa Thần đi từ 8% lên 45%. **Mọi tỉ lệ rơi phải là tham số chỉnh nóng trên server**, không đóng cứng trong bản build. Khởi điểm 0.8.

### 3.4 Bùa x2/x3 (Q14)

| Trần bùa nạp lớn mỗi ngày | Hóa Thần | Anh Biến | Vấn Đỉnh (tỉ lệ đạt trong 60 ngày) |
| --- | --- | --- | --- |
| Không trần (x3 cả ngày) | ~26 | ~34 | ~48–51 (60%) |
| 3h x3 + 6h x2 | ~29 | ~39 | ~55 (51%) |
| 2h x3 + 4h x2 | ~29–30 | ~39–40 | ~56 (49–65%) |
| 1h x3 + 2h x2 | ~30 | ~43 | không ai |

So sánh: người Cày không nạp tới Hóa Thần ngày ~31.

Không có trần bùa thì người nạp lớn tới Vấn Đỉnh trong khi người chuẩn mới vào Hóa Thần. Như vậy nội dung cuối game (Vấn Đỉnh) bị một nhóm nhỏ ăn hết sớm, còn bảng xếp hạng tách thành 2 thế giới. Có trần 2h x3 + 4h x2 thì nạp lớn vẫn dẫn đầu server, nhưng chỉ nhanh hơn người cày 1–2 ngày ở Hóa Thần → Q62.

### 3.5 Tổ đội

- ~55% người chơi (Trúc Cơ trở lên) vào phó bản mỗi ngày; với 500 người là ~54 đội/ngày.
- 70% đội có phái Mộc, khớp xác suất 5 phái chia đều. Đội có Mộc thắng ~95%, không có Mộc ~75%.
- **Lưu ý:** tỉ lệ thắng là giả định đầu vào, nên phần này chỉ cho biết **số đội**, không chứng minh cân bằng phái. Cân bằng phái cần playtest thật (file 42 có mô phỏng 5 phái riêng).
- Có đa tài khoản: số đội tăng 25–70%, vì acc phụ lấp chỗ trống.

### 3.6 Đa tài khoản kiểu NSO (theo trải nghiệm khách hàng 12:01)

| Tỉ lệ người có acc phụ | Hàng bán trên chợ đến từ nhóm này | Acc chính so với người 1 acc (Hóa Thần) | Người 1 acc |
| --- | --- | --- | --- |
| 10% (3 acc) | 10–15% | nhanh hơn ~1–2 ngày | không đổi |
| 20% (3 acc) | ~23% | ~1 ngày | không đổi |
| 20% (5 acc) | ~25% | ~1 ngày | không đổi |
| 40% (3 acc) | 40–45% | ~2–3 ngày | không đổi |

- Đa tài khoản **làm chợ dày hơn và giá nguyên liệu rẻ hơn**: linh thảo Hóa Thần giảm 30–70% ở 500 người. Người 1 acc vẫn đạt Hóa Thần như cũ (41–45%).
- Kho chung cùng SĐT cho đồ khóa gần như không đổi kết quả, vì hàng acc phụ làm ra chủ yếu là hàng giao dịch được → mở được, không hại chợ.
- **Giới hạn của mô hình:** acc phụ chỉ lên tới Kết Đan rồi treo. Người chơi thật nuôi acc phụ lên cao, nên ảnh hưởng thật lớn hơn.

### 3.7 Giữ chân 30 ngày (D30)

| Bận | Chuẩn | Cày | Nạp nhỏ | Nạp lớn |
| --- | --- | --- | --- | --- |
| ~40% | ~57% | ~67% | ~70% | ~75% |

Con số này chủ yếu do giả định tỉ lệ bỏ game, nên **không dùng làm dự báo**. Điều dùng được:
- Người Bận không có mốc cảnh giới lớn nào trong tháng 2 (kẹt Kết Đan → Nguyên Anh từ ngày 22 đến 38).
- Đó là khoảng trống mốc thật, khớp chỗ hổng **H4** của cây gốc: cần mốc nhỏ không theo cảnh giới (thời trang, danh hiệu, Động phủ, nghề) cho nhóm này.

### 3.8 Linh thạch và lệnh bài Linh Ngọc

- Giá lệnh bài 100 Linh Ngọc chạm trần mô hình (~200.000 linh thạch) ở hầu hết kịch bản.
- Lý do: người không nạp dư linh thạch mà không có chỗ tiêu, vì mô hình chưa có chỗ tiêu linh thạch.
- Chưa kết luận được. **Bản 2 phải thêm chỗ tiêu linh thạch** từ file 04, 16 (cường hóa, sửa đồ, phí nghề) trước khi chốt tỉ giá lệnh bài.

## 4. Studio chốt sau mô phỏng (ghi sổ Q61–Q63)

- **Q61 – Đa tài khoản là lối chơi hợp lệ:**
  - 1 SĐT được tối đa **5 tài khoản**, sửa Q59 từ 3.
  - Treo nhiều acc trên một máy không bị phạt; chỉ gắn cờ khi >5 acc/máy hoặc có hành vi bot (sửa Q37).
  - Kho chung các tài khoản cùng SĐT, chuyển được cả đồ khóa (khóa theo SĐT, không ra chợ).
  - Phó bản chỉnh độ khó theo số người 2–5 (GDD 19 đã cho 2–5 người, thêm hệ số độ khó). Có ít nhất 1 phó bản/ngày cho đội 2–3 người.
  - Các thưởng giữa 2 người (báo thù, mời bạn, sư đồ) vẫn cần khác SĐT (Q38, Q58, Q59 giữ nguyên).
- **Q62 – Trần bùa mỗi ngày:** hiệu lực tối đa **2h x3 + 4h x2/ngày/tài khoản**. Đây là tham số server, chỉnh lại sau test.
- **Q63 – Tham số kinh tế khởi điểm:**
  - Trần đồ không khóa **15 món/ngày/tài khoản**.
  - Linh thảo vùng PK **0.8/giờ**.
  - Mọi tỉ lệ rơi và trần là **tham số chỉnh nóng** trên server.
  - Mục tiêu theo dõi: ≥40% người chơi chuẩn tới Hóa Thần trong 60 ngày; giá đan đột phá nằm trong 0.5–2 lần giá gốc; dưới 5% người chơi kẹt đột phá quá 3 ngày.

## 5. Rủi ro riêng của dự án (2)

1. **Mô hình tự chấm bằng giả định của chính nó** (tỉ lệ bỏ game, thắng phó bản, giá gốc). Kết quả đúng về **hướng và độ nhạy**, chưa đúng về con số tuyệt đối.
2. **Chưa có chỗ tiêu linh thạch** → chưa biết lạm phát. Tỉ giá lệnh bài Linh Ngọc hiện là số giả.

## 6. Hướng tiếp (3)

1. **Bản 2 mô phỏng:**
   - Thêm chỗ tiêu linh thạch (cường hóa, sửa đồ, phí nghề theo file 04, 16).
   - Thêm trần theo nhóm hàng.
   - Thêm acc phụ lên cao và bot khôn.
   - Chạy lại để chốt tỉ giá lệnh bài.
2. **Đưa Q61–Q63 vào GDD v11:** file 19 hệ số phó bản 2–5 người; file 14 kho chung SĐT; file 05 và 23 trần bùa; file 25 tham số chỉnh nóng.
3. **Lấp H4:** thiết kế mốc nhỏ hằng tuần cho người Bận ở giai đoạn Kết Đan → Nguyên Anh, rồi chạy lại mô phỏng để xem khoảng trống ngày 22–38 có được lấp không.
