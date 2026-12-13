# 48 – Số liệu chơi thử (Cây tu luyện Tán Tu – artifact cũ tên "Cây tu luyện Nghịch Thiên")

> v10. Engine: `tools/sim/v10_playtest.py` (Python) = `playtest_engine.js` (web) – cùng RNG mulberry32, kiểm khớp 15/15 bằng `parity_playtest.js`. Mỗi ô = 1 nhân vật chơi 260 ngày từ ngày mở server.

## 1. Giả định
| Kiểu | Chơi chủ động/ngày | Treo/ngày | Hành vi |
|---|---|---|---|
| BẬN | 1 giờ | 4 giờ | Làm nhiệm vụ tông, 1 bí cảnh, không săn boss |
| CHUẨN | 3 giờ | 9 giờ | Đủ hoạt động lịch, chuẩn bị kiếp |
| CÀY | 6 giờ | 14 giờ | Mọi hoạt động, tẩy mặt nạ tới Cực phẩm |

Tu vi/giờ, thu nhập, giá cường hóa lấy đúng CSV (`realm`, `exp_rate`, `cuong_hoa`); độ kiếp dùng `kiep_sim`; sự kiện theo `content_pack` 2027.

## 2. Ngày đạt cảnh giới
| Kiểu | Phái | Trúc Cơ | Kết Đan | Nguyên Anh | Hóa Thần | Anh Biến | Vấn Đỉnh | Lv ngày 30 | Lv ngày 90 | Lần độ kiếp | Trượt |
|---|---|---|---|---|---|---|---|---|---|---|---|
| BẬN 1h+4h treo | Kim | 8 | 20 | 47 | 84 | 137 | 216 | 23 | 38 | 8 | 2 |
| BẬN 1h+4h treo | Thổ | 8 | 20 | 45 | 82 | 135 | 214 | 23 | 39 | 7 | 1 |
| BẬN 1h+4h treo | Hỏa | 8 | 20 | 45 | 82 | 135 | 214 | 23 | 39 | 7 | 1 |
| BẬN 1h+4h treo | Thủy | 8 | 20 | 47 | 85 | 140 | 223 | 23 | 38 | 13 | 7 |
| BẬN 1h+4h treo | Mộc | 8 | 20 | 45 | 82 | 135 | 214 | 23 | 39 | 7 | 1 |
| CHUẨN 3h+9h | Kim | 3 | 9 | 20 | 38 | 63 | 101 | 34 | 53 | 10 | 4 |
| CHUẨN 3h+9h | Thổ | 5 | 10 | 21 | 39 | 64 | 100 | 33 | 52 | 8 | 2 |
| CHUẨN 3h+9h | Hỏa | 3 | 9 | 21 | 38 | 62 | 97 | 33 | 53 | 7 | 1 |
| CHUẨN 3h+9h | Thủy | 3 | 9 | 21 | 38 | 64 | 100 | 33 | 52 | 9 | 3 |
| CHUẨN 3h+9h | Mộc | 3 | 9 | 20 | 37 | 61 | 97 | 34 | 53 | 6 | 0 |
| CÀY 6h+14h | Kim | 3 | 7 | 13 | 24 | 38 | 60 | 42 | 63 | 6 | 0 |
| CÀY 6h+14h | Thổ | 5 | 9 | 15 | 26 | 40 | 63 | 41 | 63 | 8 | 2 |
| CÀY 6h+14h | Hỏa | 3 | 7 | 14 | 25 | 42 | 64 | 41 | 63 | 11 | 5 |
| CÀY 6h+14h | Thủy | 3 | 7 | 13 | 24 | 38 | 60 | 42 | 63 | 6 | 0 |
| CÀY 6h+14h | Mộc | 3 | 7 | 15 | 25 | 40 | 62 | 41 | 63 | 9 | 3 |

Chênh giữa 5 phái cùng kiểu chơi ≤ 9 ngày ở Vấn Đỉnh → không phái nào bị bỏ lại vì công thức kiếp mới.

**Ngày chạm cấp 63 (tối đa GĐ1):** CHUẨN 3h+9h 140–145, CÀY 6h+14h 87–90; BẬN chưa tới cấp 63 ở ngày 260. Kế hoạch cũ ghi ~180 ngày cho 2 giờ + 8 giờ treo – người chơi chuẩn 3 + 9 nhanh hơn ~20%. Sau cấp 63 trang bị vẫn tiến (file 49): ngày 260 người chơi chuẩn mới đưa 107–117/150 cấp tinh luyện.

## 3. Số lần độ kiếp mỗi cảnh giới
| Kiểu | Lên | Lần TB | Nhiều nhất |
|---|---|---|---|
| BẬN 1h+4h treo | Trúc Cơ | 1.8 | 2 |
| BẬN 1h+4h treo | Kết Đan | 1.0 | 1 |
| BẬN 1h+4h treo | Nguyên Anh | 1.8 | 3 |
| BẬN 1h+4h treo | Hóa Thần | 1.2 | 2 |
| BẬN 1h+4h treo | Anh Biến | 1.2 | 2 |
| BẬN 1h+4h treo | Vấn Đỉnh | 1.4 | 3 |
| CHUẨN 3h+9h | Trúc Cơ | 1.0 | 1 |
| CHUẨN 3h+9h | Kết Đan | 1.0 | 1 |
| CHUẨN 3h+9h | Nguyên Anh | 1.4 | 2 |
| CHUẨN 3h+9h | Hóa Thần | 1.4 | 2 |
| CHUẨN 3h+9h | Anh Biến | 1.8 | 3 |
| CHUẨN 3h+9h | Vấn Đỉnh | 1.4 | 3 |
| CÀY 6h+14h | Trúc Cơ | 1.2 | 2 |
| CÀY 6h+14h | Kết Đan | 1.0 | 1 |
| CÀY 6h+14h | Nguyên Anh | 1.6 | 3 |
| CÀY 6h+14h | Hóa Thần | 1.2 | 2 |
| CÀY 6h+14h | Anh Biến | 1.6 | 4 |
| CÀY 6h+14h | Vấn Đỉnh | 1.4 | 2 |

## 4. Kinh tế theo cảnh giới (trung bình 5 phái)
| Kiểu | Cảnh giới | Tiêu / kiếm | Tiền thuốc | Cường hóa | Tinh luyện | Tẩy luyện | Tồn (ngày thu nhập) |
|---|---|---|---|---|---|---|---|
| BẬN 1h+4h treo | Ngưng Khí | 0.89 | 9.2% | 48% | 0% | 0% | 0.7 |
| BẬN 1h+4h treo | Trúc Cơ | 0.92 | 12.7% | 57% | 0% | 0% | 1.0 |
| BẬN 1h+4h treo | Kết Đan | 0.82 | 10.2% | 53% | 0% | 0% | 4.1 |
| BẬN 1h+4h treo | Nguyên Anh | 0.76 | 9.9% | 47% | 0% | 0% | 10.4 |
| BẬN 1h+4h treo | Hóa Thần | 1.06 | 9.4% | 45% | 18% | 12% | 1.2 |
| BẬN 1h+4h treo | Anh Biến | 0.99 | 9.3% | 49% | 8% | 7% | 1.2 |
| BẬN 1h+4h treo | Vấn Đỉnh | 0.53 | 9.2% | 0% | 0% | 0% | 21.4 |
| CHUẨN 3h+9h | Ngưng Khí | 0.81 | 6.7% | 47% | 0% | 0% | 0.4 |
| CHUẨN 3h+9h | Trúc Cơ | 0.88 | 4.0% | 59% | 0% | 0% | 0.7 |
| CHUẨN 3h+9h | Kết Đan | 0.80 | 2.6% | 55% | 0% | 0% | 2.0 |
| CHUẨN 3h+9h | Nguyên Anh | 0.80 | 4.3% | 41% | 0% | 0% | 3.8 |
| CHUẨN 3h+9h | Hóa Thần | 1.03 | 3.2% | 39% | 15% | 16% | 0.6 |
| CHUẨN 3h+9h | Anh Biến | 0.98 | 4.5% | 44% | 6% | 8% | 0.7 |
| CHUẨN 3h+9h | Vấn Đỉnh | 0.99 | 4.3% | 9% | 13% | 50% | 1.2 |
| CÀY 6h+14h | Ngưng Khí | 0.83 | 6.8% | 56% | 0% | 0% | 0.3 |
| CÀY 6h+14h | Trúc Cơ | 0.85 | 13.1% | 53% | 0% | 0% | 0.5 |
| CÀY 6h+14h | Kết Đan | 0.97 | 10.1% | 66% | 0% | 0% | 0.3 |
| CÀY 6h+14h | Nguyên Anh | 0.88 | 9.2% | 40% | 0% | 0% | 1.1 |
| CÀY 6h+14h | Hóa Thần | 1.00 | 8.7% | 42% | 5% | 10% | 0.4 |
| CÀY 6h+14h | Anh Biến | 0.98 | 8.6% | 48% | 1% | 2% | 0.4 |
| CÀY 6h+14h | Vấn Đỉnh | 1.00 | 8.7% | 0% | 10% | 58% | 1.0 |

v10.1: thêm tinh luyện dòng phụ (từ Hóa Thần) và Tẩy Luyện Phù giá tăng dần làm hố tiêu cuối game (file 49). Trước v10.1, Vấn Đỉnh tiêu/kiếm chỉ 0,36–0,63 vì đồ cường hóa xong là hết chỗ tiêu. BẬN ở Vấn Đỉnh vẫn thấp vì đang để dành cường hóa bậc 7 (45 ngày cuối của 260 ngày), không phải lạm phát.

## 5. Huyết Hoang Đoạt Bảo
| Kiểu | Phái | Phiên | Rút ra kịp | Tàn hồn | Chiêu Văn | Linh thạch mỗi phiên (20 phút) | Gấp cày cùng 20 phút |
|---|---|---|---|---|---|---|---|
| CHUẨN 3h+9h | Kim | 222 | 54% | 148 | 82 | 25884 | 1.37 |
| CHUẨN 3h+9h | Thổ | 221 | 66% | 145 | 74 | 28222 | 1.49 |
| CHUẨN 3h+9h | Hỏa | 222 | 53% | 140 | 79 | 26386 | 1.38 |
| CHUẨN 3h+9h | Thủy | 222 | 62% | 138 | 69 | 27881 | 1.47 |
| CHUẨN 3h+9h | Mộc | 223 | 64% | 131 | 78 | 28380 | 1.49 |
| CÀY 6h+14h | Kim | 472 | 48% | 281 | 166 | 27976 | 1.34 |
| CÀY 6h+14h | Thổ | 468 | 65% | 278 | 151 | 30940 | 1.48 |
| CÀY 6h+14h | Hỏa | 470 | 56% | 277 | 159 | 29000 | 1.4 |
| CÀY 6h+14h | Thủy | 472 | 61% | 286 | 187 | 30455 | 1.45 |
| CÀY 6h+14h | Mộc | 470 | 65% | 286 | 159 | 30998 | 1.49 |

Đọc: Đoạt Bảo cho khoảng 1,3–1,5 lần cày bãi cùng thời gian (ngã mất một nửa đồ nhặt). v10 ghi nhầm cột "Linh thạch mỗi phiên" là số quy ra 1 giờ (×3) – kiểm chéo Gemini đọc thành ~20 lần cày; v10.1 tách 2 cột.

## 6. Sự kiện
Xem `45 §6` (cùng nguồn `playtest_sukien.csv`).

## 7. Giới hạn của mô phỏng
- Không mô phỏng chợ người chơi (giá do người chơi đặt) – thu nhập dùng giá NPC.
- Đoạt Bảo dùng tỉ lệ rút ra theo sức mạnh, không mô phỏng 40 người đánh nhau thật.
- Cần đối chiếu bằng log thật ở đợt test Tết Dương: so 3 cột ngày Trúc Cơ / Kết Đan / Nguyên Anh; lệch > 25% → chỉnh `exp_rate` trước khi mở nội bộ.
