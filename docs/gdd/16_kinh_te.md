# 16 – Kinh tế

> **v9:** mô phỏng kinh tế 3 kiểu người chơi × 7 cảnh giới ở file 41 (`v9_econ.py`). Người chơi chuẩn tiêu 85–99% số kiếm được từ Trúc Cơ; hai lỗi đã sửa: quái quá đau so với giá thuốc, phí cường hóa không theo bậc.
>
> Phụ thuộc: 02, 04, 05, 06, 08, 18, 23. Mục tiêu: giá trị đồ và tiền ổn định suốt 6 tháng GĐ1, người không nạp vẫn theo kịp, chợ có giao dịch thật.

## 1. Nguồn vào và nguồn ra

### 1.1 Linh thạch

| Nguồn vào | Tỉ trọng dự kiến |
| --- | --- |
| Quái rơi (không khóa) | 40% |
| Nhiệm vụ, hoạt động (khóa) | 45% |
| Bán đồ cho NPC | 15% |

| Nguồn ra | Tỉ trọng dự kiến |
| --- | --- |
| Phí cường hóa, luyện đá, ghép linh văn, chuyển cường hóa | 35% |
| Thuốc, phù, vé ở shop NPC | 20% |
| Nâng cấp động phủ, hạt giống | 15% |
| Gia tộc (lập, góp quỹ, Quốc khố) | 15% |
| Phí và thuế chợ (đăng 1%, thuế 5%), truyền tống, kênh thế giới | 10% |
| Khác (đổi tên gia tộc, mở rộng bằng LT) | 5% |

**Mục tiêu:** tổng linh thạch ra mỗi ngày bằng 85–95% tổng vào. Dưới 85% là lạm phát; trên 100% là thiếu tiền.

### 1.2 Vật phẩm

| Vật phẩm | Vào | Ra |
| --- | --- | --- |
| Đá cường hóa | Quái, truy nã, phân giải, shop (cấp thấp) | Cường hóa, luyện đá (4 → 1) |
| Nguyên liệu đặc trưng, yêu hạch | Quái, tinh anh, thủ lĩnh | Luyện đan, luyện khí, chế phù |
| Cực phẩm linh thạch | Boss, VIP, gia tộc chiến | Đột phá, cường hóa +13 trở lên, đan cao cấp, động phủ cấp 5 |
| Trang bị | Quái, boss, luyện khí | Phân giải, bán NPC, thay mới mỗi cảnh giới |
| Vật phẩm sự kiện | Rơi trong sự kiện | Ghép, đổi; hết sự kiện thì đổi thành LT khóa |

## 2. Công cụ chống lạm phát

| Công cụ | Ở đâu |
| --- | --- |
| Tiền khóa chiếm hơn nửa nguồn vào, không giao dịch được | File 05 |
| Phí cường hóa tăng theo bậc và mức | File 04 |
| Tinh lực giới hạn số lần chế tạo | File 18 |
| Thuế chợ 5%, phí đăng không hoàn | File 05 |
| Giới hạn mua ngày/tuần ở shop | File 05 |
| Trần nhặt vật phẩm sự kiện mỗi ngày | File 15 |
| Hạn mức gửi linh thạch qua giao dịch trực tiếp | File 05 |
| Vật phẩm có hạn không giao dịch | File 04 |
| Đồ tạo từ nguyên liệu khóa cũng khóa | File 00, mục 12 |

**Nút điều chỉnh** (config, không sửa code): hệ số rơi linh thạch, hệ số rơi đá, thuế chợ, phí cường hóa, giá shop NPC. Đổi tối đa 10% mỗi tuần, có thông báo trước.

## 3. Theo dõi hằng ngày

Bảng theo dõi kinh tế (công cụ GM, file 21) hiện:

| Chỉ số | Cảnh báo khi |
| --- | --- |
| Tổng LT vào / ra theo nguồn | Ra / vào < 85% hoặc > 105% trong 3 ngày liền |
| Tổng LT trong server chia số người hoạt động | Tăng hơn 15% một tuần |
| Giá trung bình 7 ngày trên chợ: đá cấp 6, 9, 12; cực phẩm linh thạch; đan độ kiếp | Biến động hơn 30% một tuần |
| Số đá cường hóa sinh ra / tiêu thụ theo cấp | Tồn kho tăng liên tục 2 tuần |
| Phân bố cảnh giới so với kế hoạch 180 ngày (file 02) | Lệch hơn 20% so với ngày dự kiến |
| Top 1% giàu nhất nắm bao nhiêu % tổng LT | Hơn 30% |
| Giao dịch bất thường (một chiều, lặp lại giữa 2 tài khoản) | Theo luật phát hiện ở file 21 |

## 4. Chống mua bán bằng tiền thật ngoài game và tài khoản phụ

- Hạn mức gửi linh thạch qua giao dịch trực tiếp theo cảnh giới.
- Chợ có giá sàn (không thấp hơn giá NPC) để khó "đẩy tiền" bằng cách bán rẻ.
- Đánh dấu giao dịch một chiều lặp lại giữa cùng 2 tài khoản; GM xem xét.
- Tài khoản mới dưới Ngưng Khí 5 không giao dịch, không dùng chợ, không gửi thư.

## 5. Kiểm tra trước khi ra mắt

- Viết mô phỏng 1.000 người chơi ảo theo 3 kiểu (chơi ít 3 giờ, chuẩn, cày 16 giờ) trong 180 ngày, dùng đúng công thức GDD, xuất đường tiền vào/ra, phân bố cảnh giới, số đá theo cấp. Chỉnh hệ số đến khi đạt mục tiêu ở mục 1 và 3.
- Chạy lại mô phỏng mỗi khi đổi số liệu lớn.

## 6. Tiêu chí hoàn thành

- [ ] Mọi biến động tiền và vật phẩm quan trọng có log theo nguồn (file 05, 21).
- [ ] Bảng theo dõi kinh tế cho GM.
- [ ] Nút điều chỉnh bằng config.
- [ ] Công cụ mô phỏng 180 ngày.

<!-- v10 -->
## v10 – nguồn/tiêu mới
- Xu sự kiện: 40 + 20/giờ, trần 200/ngày. Tiêu: thuê/mua trang phục, tẩy chỉ số (60 xu giá trị, 150 xu dòng).
- Đoạt Bảo: linh thạch/phiên so với cày ở `playtest_doatbao.csv`. Chơi thử kinh tế 260 ngày: file 48 §4.

<!-- v10.1 -->
## v10.1 – hố tiêu cuối game
Tinh luyện + Tẩy Luyện Phù giá tăng dần: Vấn Đỉnh tiêu/kiếm 0,36–0,63 → ≈ 0,99 (chuẩn, cày). Gift code ≤ 6 giờ thu nhập/tháng. File 49.

## v11 (12/12/2026) – Mục tiêu kinh tế sau mô phỏng bản 2 (Q80)
- **Tiêu/kiếm linh thạch** của người chuẩn nhắm **0,80–0,85**. Từ 0,90 trở lên thì chợ lệnh bài sập (mô phỏng bản 2, `claude/mo-phong-ban-2.md`).
- **Chỗ tiêu mới:**
  - vé Cổ Thần Chi Địa (cực phẩm linh thạch);
  - đổ thạch;
  - thức ăn thú (đan thú từ thú hồn);
  - linh trùng ăn đồ;
  - trùng luyện độ tinh;
  - ủy thác luyện (phí đăng 2%).
- **Luật:** nguyên liệu cho chỗ tiêu mới **không dùng chung** với chuỗi đan đột phá.
- **Chỉnh lần đầu:** rơi thú hồn và khoáng × 0,65 (`ti_le_roi_chinh_nong`).
- **Chống bot khôn:** dùng phát hiện hành vi (Q37), không siết trần chung.
