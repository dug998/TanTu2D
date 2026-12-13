# 29 – Kinh doanh: giới thiệu dự án, chỉ tiêu, mốc dừng

> Dành cho sếp, nhà đầu tư, đối tác phát hành. Không cần biết code hay art. Các con số chỉ tiêu là **đề xuất ban đầu**, chỉnh lại sau khi có số liệu thật từ bản test.

## 1. Giới thiệu 1 trang

**Tán Tu: Bên Lề Thiên Đạo** (tên cũ Nghịch Thiên) là game nhập vai online tu tiên 2D pixel trên điện thoại (màn ngang), cho người Việt **từ 18 tuổi** (18–35; khách hàng chốt 11/12/2026).

- **Chơi gì:** tu luyện từ phàm nhân lên Vấn Đỉnh qua 7 cảnh giới, vào 1 trong 5 tông phái ngũ hành, treo quái, đi tổ đội, độ kiếp, tranh bảng vàng tông môn và gia tộc.
- **Cảm giác:** nhịp online quen thuộc của Ninja School Online (treo máy, nhiệm vụ ngày, boss, sự kiện), thêm chiều sâu tu tiên (độ kiếp, thọ nguyên, uy áp cường giả).
- **Khác các game tu tiên đang có:**
  1. **Độ kiếp có lựa chọn:** 6 đợt sét, mỗi đợt người chơi chọn 1 trong 4 thẻ (hồi máu, chắn sét, đánh cược). Thành bại phụ thuộc vào quyết định, không chỉ do may rủi hay số tiền nạp.
  2. **Tổ đội ngũ hành:** đội có càng nhiều hệ khác nhau càng mạnh, đủ 5 hệ thì mạnh nhất. Người chơi phải kết bạn với người phái khác.
  3. **Chất Việt:** sự kiện Tết, Trung Thu, Giỗ Tổ (trang phục Thánh Gióng, Sơn Tinh, Thủy Tinh), lời thoại thuần Việt.
  4. **Hoài niệm NSO:** nhịp chơi và cách vận hành giống game tuổi thơ của nhóm 25–35 tuổi.
  5. **Bảo vệ người yếu:** người cấp cao về map thấp bị Thiên Đạo áp chế, giảm hẳn cảnh "cấp cao giết người mới".
- **Đội ngũ:** 1 lập trình + 1 mỹ thuật, dùng AI (Claude Code, PixelLab) để làm nhanh.
- **Lịch:** test 1/1/2027, chơi nội bộ trên máy chủ nhỏ dịp Tết Âm 2027, sau đó mở rộng theo đợt nội dung.

## 2. Mô hình doanh thu

- Nguồn thu: thẻ tháng, Tu Tiên Lệnh theo mùa, Trân Bảo Các (Linh Ngọc), gói sự kiện, thời trang (file 23).
- **Lập trường về nạp (chờ chốt):**
  - Phương án A – "Nạp vì đẹp và tiện": chỉ bán ngoại hình, tiện ích, tiết kiệm thời gian. Dễ quảng bá "không nạp vẫn mạnh", doanh thu mỗi người thấp hơn.
  - Phương án B – "Nạp có lợi nhưng có trần": được bán vật phẩm tăng sức mạnh, nhưng tổng lợi thế bị giới hạn (ví dụ không quá 10–15% so với người không nạp cùng thời gian chơi). Doanh thu cao hơn, phải công bố rõ để giữ niềm tin.
  - Thiết kế hiện tại: VIP **không** tăng chỉ số chiến đấu (file 23 mục 4), gần với phương án A.
- Game chỉ cho người từ 18 tuổi (chốt 11/12/2026): đăng ký bằng số điện thoại + ngày sinh, dưới 18 không tạo được tài khoản. Không làm chế độ dưới 18 (file 24).

## 3. Chi phí (điền khi có số)

| Khoản | Hằng tháng | Ghi chú |
| --- | --- | --- |
| Nhân sự 2 người | … | |
| Công cụ (Claude, PixelLab, Unity) | … | |
| Máy chủ | … | Máy chủ nhỏ 100 người: 1 VPS (file 21 mục 9c) |
| Phát hành (Google Play, Apple Developer) | … | Phí đăng ký một lần hoặc hằng năm |
| Giấy phép G1, pháp lý | … | File 24 |
| Quảng cáo | … | File 31 |

Hòa vốn khi: doanh thu tháng ≥ tổng chi phí tháng. Doanh thu tháng ≈ số người chơi hằng tháng × tỉ lệ người nạp × số tiền trung bình mỗi người nạp.

## 4. Chỉ tiêu đo (đề xuất, đo từ bản test)

| Chỉ số | Ý nghĩa | Mục tiêu ban đầu |
| --- | --- | --- |
| D1 | Phần trăm người còn quay lại sau 1 ngày | ≥ 35% |
| D7 | … sau 7 ngày | ≥ 15% |
| D30 | … sau 30 ngày | ≥ 6% |
| Thời gian chơi chủ động/ngày | Không tính treo | 45–90 phút |
| Tỉ lệ qua tân thủ | Người hoàn thành 12 bước tân thủ | ≥ 70% |
| Tỉ lệ vào tổ đội trong 3 ngày đầu | Gắn kết xã hội | ≥ 50% |
| Tỉ lệ người nạp (khi mở nạp) | | Đo, chưa đặt mục tiêu |

Cách lấy số: log sự kiện ở file 24.

## 5. Mốc quyết định

| Sau | Nếu đạt | Nếu không đạt |
| --- | --- | --- |
| Test Tết Dương (10 ngày) | D1 ≥ 35%, ≥ 70% qua tân thủ → làm tiếp bản Tết Âm như kế hoạch | Dừng thêm nội dung 2 tuần, sửa tân thủ và cảm giác đánh theo góp ý |
| Chơi nội bộ Tết Âm (30 ngày) | D7 ≥ 15%, phản hồi tích cực → xin giấy phép, mở rộng máy chủ, chuẩn bị ra mắt | Xem lại vòng lặp chính (file 30), cân nhắc thu nhỏ phạm vi |
| Ra mắt + 2 tháng | Hòa vốn tháng hoặc có xu hướng tăng → mở GĐ2 | Giảm chi, tập trung giữ người chơi cũ |

## 6. Rủi ro chính

| Rủi ro | Giảm bằng cách |
| --- | --- |
| Đội 2 người, khối lượng lớn | Ra mắt theo đợt nội dung (file 17 mục 2b), cắt tính năng phụ |
| Tên "Tán Tu" là từ chung (G2) | Công khai luôn dùng đủ "Tán Tu: Bên Lề Thiên Đạo"; tra nhãn hiệu, nộp đơn (khách hàng, Q45); tên kênh và hashtag riêng (file 31) |
| Giấy phép G1 | Chơi nội bộ không thu tiền trước, nộp hồ sơ song song (file 24) |
| Server vắng | Mở khu theo nhu cầu (file 25), gom người vào ít server |
| Bị coi là "game nạp" | Chốt và công bố lập trường nạp (mục 2) |

## 7. Tiêu chí hoàn thành

- [ ] Chốt lập trường nạp (A hoặc B).
- [ ] Điền bảng chi phí.
- [ ] Gắn log để đo đủ chỉ số mục 4 từ bản test.
- [ ] Họp đánh giá sau mỗi mốc ở mục 5.
