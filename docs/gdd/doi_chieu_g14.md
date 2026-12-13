# Đối chiếu G14 – 7 ngày đầu của người chơi (12/12/2026 21:50)

> **Ai làm:** studio tự đánh giá. Khách hàng chỉ chuyển file.
> **Quyết định:** Q99.
> **Lưu ý:** số giữ chân G14 dẫn từ các báo cáo ngành (Adjust, GameAnalytics, Segwise). Studio chưa tự mở các báo cáo này, nên chỉ dùng làm **mặt bằng tham chiếu**.

## 1. Bảng đối chiếu

| Ý G14 | Kết luận | Áp vào |
| --- | --- | --- |
| Mặt bằng VN D1 19% / D7 5%; RPG D1 30,5% / D7 9,85% / D30 3,48% | **Nhận làm mặt bằng.** Sửa ngưỡng Q81: báo động D1 < 25%, D7 < 8%, D30 < 3%; mục tiêu 30% / 10% / 4% | mo-phong-ban-2 §3 (chỉ số 1a) |
| *(studio tự phát hiện)* Ngưỡng D30 35–50% của Q81 sai thang | **Sửa.** Mức đó chỉ đúng cho người đã qua D7, không phải mọi lượt cài | Chỉ số 1b |
| Kỳ ngộ + chọn phái trong 30 phút đầu | **Nhận.** Kỳ ngộ 3 phút đầu: nhặt ngọc bội, tàn hồn 1 thức dậy | 07 §3b.2 |
| Tổ đội / phó bản ngắn ngày 1 | **Nhận.** Linh Huyệt ghép đội 10 phút ở Ngưng Khí 5 (trước là Ngưng Khí 7) | 07 §3b.2; chỉ số 11 |
| Tọa kỵ ngày 1–2 | **Đã có** (Lừa xám ở Ngưng Khí 5). Thêm phi kiếm màu là quà đăng nhập ngày 2 | 07; file 15 |
| Gia tộc ngày 2 | **Điều chỉnh.** Server mới ngày 2 chưa ai Kết Đan, nên không thể có gia tộc. Kênh Tông mở từ ngày 1; lập gia tộc từ Trúc Cơ 5 (ngày 5); xin vào gia tộc khi đã có | 07, 09, 02, 14; `server_config.gia_toc_v11`; shop Gia Tộc Lệnh |
| Chợ + Trúc Cơ ngày 2–3 | **Đã đúng** (Q56: bán từ Trúc Cơ, khoảng ngày 3) | — |
| Thuận / Nghịch ngày 3 | **Đã đúng** | — |
| PK ngày 4–5 | **Nhận.** PK từ Trúc Cơ 3 (trước là Trúc Cơ 1); tỉ thí từ Trúc Cơ 1 | 09 §3.1; `server_config.pk_v11` |
| Boss thế giới + đấu giá gia tộc ngày 6–7 | **Nhận.** Boss Hỏa Thú lão tổ theo lịch cuối tuần; đấu giá gia tộc | 07 §3b.3 |
| 10 điểm chạm tuần đầu | **Nhận.** Lớp 1 MVP bắt buộc có đủ | Q99 (5); §2 dưới |
| Không khóa giao dịch quá lâu | **Bác phần mở bán ngày 1.** Giữ Q56; khóa chỉ chạm 3 ngày đầu | — |
| Tường nạp sớm | **Không áp.** Game không có bùa trước Nguyên Anh (Q14) | — |

## 2. Mười điểm chạm tuần đầu → bắt buộc có trong lớp 1

| # | Điểm chạm | Trong game | Ngày |
| --- | --- | --- | --- |
| 1 | Chọn phái + chiêu đặc trưng đầu | Chọn 1 trong 5 phái, 2 chiêu đầu | 1 |
| 2 | Tọa kỵ đầu | Lừa xám; phi kiếm màu ngày 2; phi kiếm thật ở Trúc Cơ | 1–3 |
| 3 | Tổ đội đánh lần đầu | Linh Huyệt ghép đội; boss tân thủ B102 | 1 |
| 4 | Đồ hiếm đầu | Đồ Hoàn Mỹ (độ tinh 100) rơi từ quái thường | 1+ |
| 5 | Bán món đầu | Chợ ở Trúc Cơ | 3 |
| 6 | Cường hóa phát sáng / xịt | Cường hóa +8 | 5 |
| 7 | Gia tộc + lì xì / đấu giá | Lập từ Trúc Cơ 5; lì xì (Q58) | 5–7 |
| 8 | Bị PK / trả thù | PK từ Trúc Cơ 3; báo thù | 4 |
| 9 | Đột phá lớn đầu | Độ kiếp Trúc Cơ; trận danh dự B103 trước đó | 2–3 |
| 10 | Đua top / boss mở server | Sự kiện mở server 7 ngày (file 15); boss cuối tuần | 1–7 |

## 3. Kiểm sau khi sửa

- validator 0 lỗi, validate_v11 0 lỗi, kiểm chéo 50/50.
- Quét chữ cũ ("PK từ Trúc Cơ 1", "lập gia tộc Kết Đan"): không còn.
