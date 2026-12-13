# 14 – Tính năng chung

> Phụ thuộc: 04, 05, 09, 19, 21. Được dùng bởi: 11.
> Gồm: tài khoản, nhân vật, hành trang và kho, thư, chat, xếp hạng, thành tựu, điểm danh và quà, mã quà tặng, cẩm nang, cài đặt, báo cáo.

## 1. Tài khoản và nhân vật

| Mục | Bản offline (hiện tại) | Bản online (sau này) |
| --- | --- | --- |
| Đăng nhập | Không cần; dữ liệu lưu trên máy | Tài khoản game + liên kết Google/Apple/Facebook; xác thực theo quy định (file 24) |
| Server | 1 server cục bộ | Nhiều server, chọn ở `UI_LOGIN`, hiện trạng thái (Mới, Đông, Bảo trì) |
| Số nhân vật | 3 | 3 mỗi server |
| Tên | 2–12 ký tự, có dấu, không trùng trong server, lọc từ cấm | Như trên |
| Xóa nhân vật | Chờ 72 giờ, hủy được; nhân vật Kết Đan trở lên phải xác nhận lại | Như trên |
| Lưu | Tự lưu mỗi 60 giây và khi đổi map, đóng app | Server lưu theo thời gian thực (file 21) |

## 2. Hành trang và kho

| Mục | Quy tắc |
| --- | --- |
| Sắp xếp | Theo loại → phẩm (cao trước) → cảnh giới yêu cầu → mã |
| Khóa ô | Người chơi khóa một vật phẩm (biểu tượng ghim) để không bị bán nhanh, phân giải nhầm |
| Tách chồng | Giữ lâu → nhập số lượng |
| Gộp | Tự gộp vật phẩm cùng mã, cùng khóa, cùng hạn |
| Bán nhanh | Chọn nhiều món phẩm Phàm, Pháp → bán cho NPC (khi đứng gần NPC hoặc có Trữ Vật Phù) |
| Vứt | Vật phẩm có `vut_duoc`. Vứt ra đất 60 giây (chỉ mình nhặt lại được); đồ phẩm Linh trở lên hỏi xác nhận |
| Kho | Theo file 04, mục 12.1 |

## 3. Thư

| Mục | Quy tắc |
| --- | --- |
| Loại | Hệ thống (thưởng, bồi thường, hết hạn vật phẩm), người chơi (chỉ chữ, từ Ngưng Khí 5), gia tộc (tộc trưởng gửi cả gia tộc) |
| Đính kèm | Chỉ thư hệ thống có đính kèm (tối đa 10 món + tiền) |
| Lưu | 30 ngày; thư có đính kèm chưa nhận nhắc trước 3 ngày |
| Hộp thư | Tối đa 100 thư; đầy thì thư cũ nhất **không có đính kèm** bị xóa trước |
| Nhận tất cả | Nhận đính kèm mọi thư; túi đầy thì dừng và báo |

## 4. Chat

| Kênh | Ai thấy | Điều kiện gửi | Giãn cách |
| --- | --- | --- | --- |
| Thế giới | Cả server | Ngưng Khí 5; tốn 1 `ITM_LOA` (Truyền Âm Phù) hoặc 100 LT | 10 giây |
| Khu | Người cùng khu, cùng map | Ngưng Khí 1 | 3 giây |
| Tông | Đệ tử cùng phái | | 3 giây |
| Gia tộc | Thành viên gia tộc | | 1 giây |
| Đội | Đồng đội | | 1 giây |
| Riêng | Một người | Bạn bè, hoặc người lạ từ Ngưng Khí 5 | 1 giây |
| Hệ thống | Mọi người, chỉ đọc | — | — |

- **Bản test và máy chủ nhỏ (Tết Dương, Tết Âm):** chỉ mở 4 kênh Thế giới, Khu, Đội, Riêng. Kênh Tông mở từ ngày 1 (sau khi bái tông); kênh Gia tộc mở khi vào gia tộc (lập từ Trúc Cơ 5) – Q99. Danh sách kênh mở đọc từ `chat_kenh_mo` trong `server_config.json`.
- Tối đa 60 ký tự mỗi tin (kênh thế giới 40). Có emoji riêng của game (30 biểu cảm pixel).
- **Gửi vật phẩm vào chat:** giữ lâu vật phẩm → "Khoe" → tin nhắn có tên màu phẩm, chạm vào xem tooltip.
- Lọc từ cấm (danh sách trong `data/tu_cam.txt`), thay bằng `***`. Gửi link web bị chặn.
- Báo cáo người chơi: giữ lâu tên trong chat → Báo cáo (lý do: chửi bới, lừa đảo, quảng cáo, khác). Từ 5 báo cáo khác nhau trong 1 giờ thì tự cấm chat 30 phút chờ GM xem.
- Chặn: không thấy tin của người bị chặn ở mọi kênh.
- Chat mini trên HUD hiện 3 dòng gần nhất của các kênh đã chọn trong cài đặt.

## 5. Xếp hạng

| Bảng | Tiêu chí | Cập nhật | Thưởng |
| --- | --- | --- | --- |
| Cảnh giới | Level, rồi tu vi, rồi thời điểm đạt | Mỗi giờ | Top 10 mỗi tuần: danh hiệu tuần |
| Lực chiến | Lực chiến (file 01, mục 6) | Mỗi giờ | Như trên |
| Từng phái | Lực chiến trong phái | Mỗi giờ | Top 1 phái: danh hiệu "Thủ tịch [phái]" |
| Thông Thiên Tháp | Tầng cao nhất, rồi thời gian | Mỗi giờ | |
| Luận Kiếm Đài | Điểm hạng mùa | Thời gian thực | Theo mùa (file 08) |
| Gia tộc | Tổng lực chiến 20 người mạnh nhất | Mỗi giờ | |
| Tiên Duyên | Số Tiên Duyên Châu đã nhận | Mỗi giờ | |
| Sự kiện | Theo sự kiện | Thời gian thực | File 15 |

Mỗi bảng hiện top 100, ghim thứ hạng của mình ở dưới cùng. Chạm tên để xem thông tin công khai (trang bị, cảnh giới, phái, gia tộc).

## 6. Thành tựu

- Danh mục: Tu luyện, Chiến đấu, Khám phá, Trang bị, Xã hội, Gia tộc, Sự kiện, Ẩn (không hiện điều kiện trước khi đạt).
- Mỗi thành tựu cho **điểm thành tựu**; mốc điểm mở danh hiệu và ngoại hình.
- Tối thiểu 150 thành tựu ở GĐ1 (danh sách trong `data/achievement.csv`). Ví dụ:

| Thành tựu | Điều kiện | Thưởng |
| --- | --- | --- |
| Bước Chân Đầu Tiên | Đạt Ngưng Khí 1 | 5 điểm |
| Thiên Kiêu | Đột phá khi tuổi dưới 50% thọ nguyên | 10 điểm, danh hiệu |
| Vạn Yêu Sát | Hạ 10.000 quái | 20 điểm |
| Thợ Rèn Gan Dạ | Cường hóa thất bại 50 lần | 10 điểm, danh hiệu |
| Ngũ Hành Viên Mãn | Đi đội đủ 5 hệ 10 lần | 15 điểm |
| Du Hành Hằng Nhạc | Khám phá mọi map vùng Hằng Nhạc | 10 điểm, danh hiệu |
| Bất Khuất | Độ kiếp thành công sau 3 lần thất bại | 15 điểm, danh hiệu |
| (Ẩn) Gương Soi Bóng | Ngồi thiền 1 giờ liên tục khi đang mang Mảnh gương cổ | 20 điểm |

## 7. Điểm danh, quà, mã quà tặng

| Tính năng | Quy tắc |
| --- | --- |
| Điểm danh tháng | Mỗi ngày đăng nhập nhận quà theo lịch tháng; bỏ lỡ được điểm danh bù 3 lần/tháng bằng 10 LN khóa |
| Quà online | Online 10 / 30 / 60 / 120 phút trong ngày nhận rương nhỏ |
| Quà mốc cảnh giới | Đạt mỗi cảnh giới nhận rương (có Càn Khôn Đại cho 5 lần mở rộng đầu) |
| Mã quà tặng | Ô nhập mã trong `UI_CAIDAT`. Mỗi mã có hạn dùng, số lượt toàn server, 1 lần mỗi nhân vật hoặc mỗi tài khoản. Sai mã 10 lần liên tiếp thì khóa nhập 10 phút |
| Quay lại | Người chơi vắng 7 ngày trở lên khi đăng nhập lại nhận quà quay lại (Tụ Khí Đan, thuốc) |

## 8. Cẩm nang trong game (`UI_TROGIUP`)

Bách khoa tự sinh từ dữ liệu: cảnh giới và mốc mở khóa, 5 phái và kỹ năng, quái theo map và đồ rơi chính, công thức nghề, lịch hoạt động, câu hỏi thường gặp. Có ô tìm kiếm.

## 9. Cài đặt (`UI_CAIDAT`)

| Nhóm | Tùy chọn |
| --- | --- |
| Âm thanh | Tổng, nhạc nền, tiếng động, UI (0–100) |
| Hình ảnh | Độ phóng camera ×2 / ×3 / ×4, khung hình 30 / 60 fps, giảm hiệu ứng, rung màn hình, thời tiết |
| Hiển thị | Số người hiển thị tối đa (10 / 20 / 40 / tất cả), ẩn hào quang người khác, ẩn tên người khác, ẩn tọa kỵ người khác, hiện số bay của đồng đội |
| Chiến đấu | Tự chọn mục tiêu, tự cưỡi khi chạy xa, kéo vòng ngắm chiêu vùng, khóa xoay hướng khi dùng chiêu |
| Thông báo | Bật/tắt từng loại thông báo hoạt động, push notification |
| Chat | Kênh hiện trên chat mini, chặn người lạ chat riêng |
| Điều khiển | Kích thước và độ mờ cần điều khiển, vị trí nút (kéo thả bố cục, có nút khôi phục mặc định) |
| Tài khoản | Đổi nhân vật, liên kết tài khoản, mã quà tặng, hỗ trợ, điều khoản |

## 10. Báo cáo và hỗ trợ

- Báo lỗi trong game: mô tả + chụp màn hình tự động + thông tin máy, gửi về hệ thống hỗ trợ (bản online).
- Câu hỏi thường gặp trong cẩm nang.

## 11. Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Đổi tên khi đang trong gia tộc, đội | Tên mới cập nhật ngay cho mọi người; danh sách bạn bè lưu theo mã nhân vật, không theo tên |
| Hộp thư đầy toàn thư có đính kèm | Thư mới vào hàng chờ, nhận khi có chỗ |
| Mã quà tặng hết lượt giữa chừng | Báo "Mã đã hết lượt", không trừ gì |
| Xếp hạng bằng nhau | So thời điểm đạt, ai đạt trước xếp trên |

## 12. Tiêu chí hoàn thành

- [ ] Tạo, chọn, xóa nhân vật; lưu tự động vào MySQL (Q101).
- [ ] Hành trang: sắp xếp, khóa ô, tách, gộp, bán nhanh, vứt.
- [ ] Thư 3 loại, đính kèm, nhận tất cả, giới hạn 100.
- [ ] Chat 7 kênh (6 nhắn được + Hệ thống), bật tắt từng kênh bằng config, giãn cách, lọc từ, khoe vật phẩm, báo cáo, chặn.
- [ ] 8 bảng xếp hạng.
- [ ] Thành tựu ít nhất 150, có danh mục ẩn.
- [ ] Điểm danh, quà online, quà mốc, mã quà tặng, quà quay lại.
- [ ] Cẩm nang tự sinh từ dữ liệu.
- [ ] Cài đặt đầy đủ, bố cục nút kéo thả được.

## v11 (12/12/2026) – Tài khoản theo số điện thoại (Q61)
- Một số điện thoại có tối đa 5 tài khoản (sửa Q59 từ 3). Đổi qua lại giữa các tài khoản ngay ở màn chọn nhân vật.
- Kho chung của số điện thoại nằm ở màn Động phủ, mở cho mọi tài khoản cùng số điện thoại. Chi tiết ở file 19, mục v11.
