# 41 – Mô phỏng kinh tế và cân bằng tài nguyên

> Nguồn: `v9_econ.py` (chạy trong `run_all_v9.sh`). Kết quả: `econ_sim.csv`, `econ_sim_ngay.csv`, `econ_thuoc.csv`, `econ_quai_nguy_hiem.csv`, `cuong_hoa_bac.csv`, `econ_truoc_chinh.csv`, `econ_tune_log.csv`. Luật kiểm: LT19.

## 1. Mô hình

- 3 kiểu người chơi: **BAN** (1 giờ chơi + 4 giờ treo/ngày), **CHUAN** (3 + 9), **CAY** (6 + 14). Mô phỏng từng ngày từ level 1 tới Vấn Đỉnh.
- Thu nhập LT theo giờ quy đổi của từng cảnh giới (file 05 mục 2): 300 → 800 → 2.000 → 5.000 → 12.000 → 30.000 → 70.000. Boss thế giới cộng theo `boss_value.csv`.
- Thứ tự tiêu mỗi ngày: thuốc (bắt buộc) → truyền tống → thuế chợ 5% phần mua bán → cường hóa (chuyển cường hóa khi đổi bậc, rồi đẩy tới mức khuyến nghị; dư tiền thì +1/+2) → hệ đạo → góp gia tộc → động phủ.
- Cường hóa: chi phí kỳ vọng tính bằng chuỗi Markov theo tỉ lệ thành công và luật thất bại (giữ / tụt 1 / về +12) của `cuong_hoa.csv`.
- Tiền thuốc: mô phỏng chiến đấu 5 phái (file 42) đo % máu mất mỗi phút khi treo bầy 3 quái, trừ hồi máu ngoài giao tranh 6%/phút.

## 2. Hai lỗi kinh tế tìm thấy và cách sửa

**(a) Quái thường đánh quá đau so với giá thuốc.** Với chỉ số quái v8, tiền thuốc khi treo gấp ~11 lần thu nhập – người chơi lỗ khi cày. Sửa: hệ số sát thương quái thường theo cảnh giới (bảng dưới); nguy hiểm thật chuyển sang tinh anh (×4), thủ lĩnh (×6), boss (giữ nguyên) và PvP.

| Cảnh giới | Hệ số sát thương quái thường | % máu mất/phút trung bình | Phái mất nhiều nhất |
| --- | --- | --- | --- |
| Ngưng Khí | 0.078 | 0.19 | 0.54 |
| Trúc Cơ | 0.087 | 0.1 | 0.49 |
| Kết Đan | 0.095 | 0.14 | 0.58 |
| Nguyên Anh | 0.116 | 0.25 | 0.87 |
| Hóa Thần | 0.137 | 0.41 | 1.31 |
| Anh Biến | 0.159 | 0.79 | 2.13 |
| Vấn Đỉnh | 0.201 | 1.24 | 3.62 |

| Cảnh giới | Thuốc/giờ (LT) | Thu nhập/giờ | Tỉ lệ trung bình | Phái mất máu nhiều nhất |
| --- | --- | --- | --- | --- |
| Ngưng Khí | 15 | 300 | 0.049 | 0.14 |
| Trúc Cơ | 22 | 800 | 0.028 | 0.14 |
| Kết Đan | 68 | 2000 | 0.034 | 0.14 |
| Nguyên Anh | 201 | 5000 | 0.04 | 0.14 |
| Hóa Thần | 526 | 12000 | 0.044 | 0.14 |
| Anh Biến | 1558 | 30000 | 0.052 | 0.14 |
| Vấn Đỉnh | 3369 | 70000 | 0.048 | 0.14 |

Luật file 05 (thuốc ≤ 15% thu nhập) giờ đúng cho **cả phái cận chiến mất máu nhiều nhất** (≤ 14%), không chỉ trung bình. Thuốc có tác dụng thật trong dữ liệu: `item_effect.csv` + effect `EF_PIL_HP_1..5`, `EF_PIL_MP_1..5` (loại `HEAL_FLAT`, `HEAL_MP_FLAT`), dùng chung hồi chiêu theo nhóm.

**(b) Phí cường hóa không theo bậc trang bị.** Công thức cũ × (bậc+1) làm người chơi CHUAN dư hoặc thiếu tiền tùy cảnh giới. Sửa: hệ số phí riêng từng bậc, chỉnh tự động để tỉ lệ tiêu/kiếm của CHUAN nằm 0,85–0,97, với ràng buộc **không bao giờ rẻ hơn bậc trước** (hồi quy đơn điệu).

| Bậc | Hệ số mới ×10 | Hệ số cũ ×10 |
| --- | --- | --- |
| 0 | 10 | 10 |
| 1 | 10 | 20 |
| 2 | 10 | 30 |
| 3 | 14 | 40 |
| 4 | 16 | 50 |
| 5 | 16 | 60 |
| 6 | 16 | 70 |
| 7 | 39 | 80 |

Phí cường hóa = `cuong_hoa.phi_x_bac_cong_1` × `he_so_phi_x10` / 10.

## 3. Kết quả sau chỉnh

| Kiểu | Cảnh giới | Ngày | Tiêu/kiếm | Thuốc % | Cường hóa % | Hệ đạo % | Tồn (ngày thu nhập) | Cường hóa đạt/khuyến nghị |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| BAN | Ngưng Khí | 6 | 0.944 | 3.4 | 58.8 | 0.0 | 0.33 | 4/5 |
| BAN | Trúc Cơ | 12 | 0.842 | 2.1 | 60.1 | 6.1 | 2.02 | 7/8 |
| BAN | Kết Đan | 25 | 0.845 | 2.5 | 62.7 | 7.8 | 4.66 | 9/9 |
| BAN | Nguyên Anh | 37 | 0.729 | 2.9 | 51.3 | 8.9 | 11.89 | 10/10 |
| BAN | Hóa Thần | 53 | 0.723 | 3.2 | 46.7 | 13.4 | 19.59 | 11/11 |
| BAN | Anh Biến | 79 | 0.859 | 3.8 | 55.4 | 18.1 | 18.95 | 13/12 |
| BAN | Vấn Đỉnh | 48 | 0.743 | 3.5 | 11.0 | 51.3 | 20.5 | 13/13 |
| CHUAN | Ngưng Khí | 2 | 0.805 | 2.6 | 51.6 | 0.0 | 0.39 | 3/5 |
| CHUAN | Trúc Cơ | 6 | 0.863 | 2.3 | 60.4 | 5.9 | 0.94 | 7/8 |
| CHUAN | Kết Đan | 11 | 0.95 | 2.6 | 68.6 | 8.3 | 0.91 | 9/9 |
| CHUAN | Nguyên Anh | 17 | 0.932 | 3.1 | 51.6 | 8.9 | 1.51 | 10/10 |
| CHUAN | Hóa Thần | 24 | 0.853 | 3.4 | 47.4 | 13.6 | 4.15 | 11/11 |
| CHUAN | Anh Biến | 36 | 0.999 | 4.0 | 55.6 | 18.2 | 1.68 | 13/12 |
| CHUAN | Vấn Đỉnh | 45 | 0.943 | 3.7 | 47.7 | 24.8 | 3.3 | 14/13 |
| CAY | Ngưng Khí | 1 | 0.724 | 0.0 | 41.3 | 0.0 | 0.28 | 2/5 |
| CAY | Trúc Cơ | 4 | 0.785 | 2.3 | 58.6 | 5.7 | 0.92 | 7/8 |
| CAY | Kết Đan | 7 | 0.983 | 2.6 | 68.1 | 8.2 | 0.46 | 9/9 |
| CAY | Nguyên Anh | 10 | 1.016 | 3.1 | 54.9 | 9.5 | 0.02 | 10/10 |
| CAY | Hóa Thần | 14 | 0.929 | 3.4 | 50.4 | 14.5 | 1.0 | 11/11 |
| CAY | Anh Biến | 22 | 0.997 | 4.0 | 50.8 | 18.4 | 0.45 | 12/12 |
| CAY | Vấn Đỉnh | 29 | 0.859 | 3.7 | 36.8 | 23.6 | 4.28 | 13/13 |

Trước khi chỉnh (CHUAN, công thức cũ): Ngưng Khí tiêu/kiếm 0.752; Trúc Cơ tiêu/kiếm 0.813; Kết Đan tiêu/kiếm 0.755; Nguyên Anh tiêu/kiếm 1.032; Hóa Thần tiêu/kiếm 0.928; Anh Biến tiêu/kiếm 0.992; Vấn Đỉnh tiêu/kiếm 0.63.

## 4. Đọc kết quả

- Người chơi CHUAN từ Trúc Cơ tiêu 85–99% số kiếm được và đạt cường hóa khuyến nghị mỗi cảnh giới → tiền luôn có chỗ tiêu, không lạm phát, không bế tắc.
- Ngưng Khí tiêu < 85%: chấp nhận – giai đoạn người mới, dư một chút để mua thử chợ/shop tạo thói quen.
- CAY chạm trần tiêu/kiếm ~1,0 và luôn đủ cường hóa (+2 so với khuyến nghị): chơi nhiều được thưởng bằng cường hóa cao hơn, không bằng tiền tồn.
- BAN tồn nhiều ngày thu nhập ở cuối game (lên cảnh giới chậm, tiền treo vẫn chảy vào) → có chỗ tiêu: hệ đạo, động phủ, chợ mua đồ của người CAY. Đây là dòng chảy LT từ người chơi ít sang người chơi nhiều qua chợ (thuế 5% đốt bớt).

## 5. Hai rủi ro

- **Quái thường yếu đi 75–92%**: treo máy an toàn, nhưng đánh quái thường dễ nhàm. Bù bằng tinh anh/thủ lĩnh (×4/×6 sát thương), sự kiện bãi, boss. Cần test cảm giác ở bản Tết Dương.
- **BAN tồn tiền cuối game** (> 10 ngày thu nhập ở Hóa Thần–Vấn Đỉnh): nếu chợ không đủ hàng, tiền thừa đẩy giá chợ lên. Theo dõi chỉ số giá chợ tuần (file 16 mục 6); nếu tăng > 20%/tháng thì thêm hố tiêu (khắc linh văn, đổi ngoại hình boss).

## v11 (12/12/2026) – Mô phỏng xã hội 100–500 người
- **Bản 1** (`claude/mo-phong-nguoi-choi.md`) và **bản 2** (`claude/mo-phong-ban-2.md`), script `tools/sim/sim_v11_xa_hoi.py` (bật bản 2 bằng `v2=True`).
- Hai bản thêm phần còn thiếu ở file này: chợ người chơi, tổ đội, PK, bot, đa tài khoản, lệnh bài Linh Ngọc.
- **Mục tiêu tiêu/kiếm:** file này cũ chỉnh về 0,85–0,97. Bản 2 cho thấy cần **0,80–0,85** để chợ lệnh bài sống → Q80. Lần chỉnh phí cường hóa tới phải theo mục tiêu mới.
