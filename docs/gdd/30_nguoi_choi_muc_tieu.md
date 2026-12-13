# 30 – Người chơi mục tiêu: dễ hiểu, chơi lâu, không sợ mất công

> Viết từ góc nhìn người chơi, những người không quan tâm game làm bằng gì. Họ chỉ hỏi: dễ hiểu không, đánh có đã tay không, có lý do để quay lại mỗi ngày không, mất công có bị phí không. File này đặt **luật thiết kế** mà mọi file hệ thống phải theo.

## 1. Hai nhóm người chơi (18–35 tuổi; chốt 11/12/2026 bỏ nhóm 15–17)

| Nhóm | Đặc điểm | Họ cần | Thiết kế đáp ứng |
| --- | --- | --- | --- |
| **B. 18–24 tuổi** | Sinh viên, nhiều thời gian, ít tiền | Nhiều thứ để cày, tổ đội, cạnh tranh bảng xếp hạng | Treo máy, hoạt động khung giờ, Luận Kiếm Đài, bảng vàng tông môn, chợ để kiếm tiền trong game |
| **C. 25–35 tuổi** | Đi làm, có tiền, ít thời gian, từng chơi NSO | Phiên chơi 15–30 phút vẫn có kết quả, hoài niệm, chơi cùng bạn cũ | Treo máy cả ngày, nút quét nhanh, thẻ tháng hợp lý, gia tộc để chơi với bạn bè |

**Đã chốt 11/12/2026:** không nhắm nhóm 15–17 tuổi, game 18+ (file 24). Bế quan offline vẫn giữ cho mọi người chơi (file 00 mục 5.6).

## 2. Luật "dễ hiểu"

1. **Mỗi lần chỉ một thứ mới.** Tính năng mở dần theo cảnh giới (file 02 mục 5, file 07 mục 3b). Nút chưa mở thì ẩn hẳn, không hiện khóa xám.
2. **Một câu giải thích.** Mỗi tính năng khi mở có 1 câu "để làm gì" và 1 mũi tên chỉ chỗ bấm. Không có trang hướng dẫn dài.
3. **Từ điển tu tiên.** Mọi thuật ngữ Hán Việt (tu vi, phá bình cảnh, thọ nguyên, uy áp, linh căn…) có **giữ lâu để xem nghĩa**, viết bằng lời thường: "Tu vi = điểm kinh nghiệm". Có trang Cẩm nang tra từ (file 14).
4. **HUD tối giản.** Chỉ 3 loại tiền (file 05). Các điểm khác nằm trong màn hình riêng.
5. **Gộp hệ thống na ná nhau trong mắt người chơi.** Nâng đồ hiện trong **một màn hình "Rèn đồ"** có các tab (cường hóa, khảm, dòng phụ). Tinh luyện để GĐ2.
6. **Con số nói được bằng lời.** Popup dùng chữ kèm số: "Khả năng thành công: Cao (85%)". Thua thì nói lý do và cách khắc phục.

## 3. Luật "không sợ mất công"

| Tình huống | Luật |
| --- | --- |
| Phá bình cảnh thất bại | Không mất cấp; được cộng tích lũy +8% cho lần sau; hiện rõ "Lần sau: 76%" |
| Độ kiếp thất bại | Dùng `BAR_70` (giữ 70% tiến độ), **không tụt cấp** (đề xuất bỏ `DROP_1`); được bù 1 vật phẩm hỗ trợ độ kiếp |
| Hết thọ nguyên | Chỉ phạt nhẹ (file 02 mục 4.4), không chết, không mất đồ |
| Cường hóa thất bại | Hiện tỉ lệ trước khi bấm; có đá bảo hộ; mức rớt cấp ghi rõ (file 04) |
| Chết khi treo máy | Tự hồi sinh về điểm gần nhất và báo lý do; mất ít, không mất đồ đang mặc |
| Mất kết nối giữa chừng | Server giữ trạng thái 60 giây; độ kiếp đang dở thì tạm dừng chờ quay lại |

## 4. Luật "người vào sau không bị bỏ xa"

- **Gió đông (đuổi kịp):** người có cảnh giới thấp hơn mức trung vị của server nhận thêm tu vi: thấp hơn 1 đại cảnh giới thì +30%, từ 2 trở lên thì +60%. Hết thưởng khi đuổi kịp. Số chỉnh trong config.
- **Quà quay lại:** nghỉ ≥ 7 ngày thì quay lại nhận gói đan, phù và 3 ngày +50% tu vi.
- **Server mới theo mùa và gộp server:** khi server cũ vắng thì gộp lại, không để người chơi ở server chết.
- **Hoạt động chia nhóm theo cảnh giới** (Luận Kiếm Đài, tháp) để người mới đấu với người ngang sức.

## 5. Luật "một ngày chơi"

- **Bảng "Hôm nay làm gì"** ở góc HUD: 3–5 việc gợi ý theo cảnh giới và giờ hiện tại, bấm vào là tự đi tới. Ví dụ: "Nhiệm vụ tông (0/10)", "19:00 Boss thế giới", "Bế quan trước khi ngủ".
- **Tổng việc ngày ≤ 30–40 phút chủ động.** Phó bản đã qua có nút **quét nhanh** (tốn phù quét, kiếm được trong game).
- **Treo máy là trung tâm:** treo đúng bãi được phần lớn tu vi. Người bận chỉ cần mở game sáng và tối.
- **Phiên 15 phút:** nhận quà treo → nhiệm vụ tông → chọn bãi treo → thoát. Phải hoàn thành được trong 15 phút.

## 6. Luật "đánh đã tay"

- Cảm giác đánh làm đủ theo file 22 mục 2b (khựng hình, số bay, nổ lan) **trước** khi làm thêm nội dung.
- Chiêu đầu tiên mỗi phái phải đánh lan được vài con quái, để ngay từ phút đầu đã thấy mạnh.
- 10 phút đầu có một **khoảnh khắc "wow"**: tân thủ cho cầm thử sức mạnh cao (giấc mơ về tiền kiếp trong Mảnh gương cổ, file 10) rồi mới về phàm nhân.
- Độ kiếp đầu tiên đến sớm (cuối Ngưng Khí, khoảng ngày 3) và có kịch bản dễ thắng để người chơi thấy hay mà không sợ.

## 7. Luật "chơi cùng người khác"

- Tổ đội +40% tu vi, Ngũ Hành Trận (file 19) là lý do chính để rủ bạn.
- Ghép đội tự động cho mọi hoạt động tổ đội. Thiếu người thì cho đi 3 người.
- Mời bạn mới: cả hai cùng nhận quà khi bạn mới lên Trúc Cơ (file 31).
- Server ít người vẫn đông: mở khu theo nhu cầu (file 25 mục 3).

## 8. Trường hợp biên

| Tình huống | Xử lý |
| --- | --- |
| Người chơi bỏ qua hướng dẫn | Mũi tên và bảng "Hôm nay làm gì" vẫn hiện, không bắt buộc |
| Người chơi kẹt ở một cảnh giới quá 2 lần thời gian chuẩn | Hiện gợi ý cụ thể: bãi treo hợp hơn, đan nên mua, đi tổ đội |
| Người chơi đọc không hiểu thuật ngữ | Giữ lâu xem nghĩa; Cẩm nang có tìm kiếm |

## 9. Tiêu chí hoàn thành

- [x] Không nhắm nhóm 15–17 tuổi (chốt 11/12/2026).
- [ ] Thay `DROP_1` bằng `BAR_70` làm mặc định, cộng quà bù khi thất bại.
- [ ] Bảng "Hôm nay làm gì", Cẩm nang thuật ngữ, giữ lâu xem nghĩa.
- [ ] Gió đông, quà quay lại, quét nhanh.
- [ ] Thử với 5 người chưa từng chơi game tu tiên: tự hiểu và qua được tân thủ không cần hỏi.
