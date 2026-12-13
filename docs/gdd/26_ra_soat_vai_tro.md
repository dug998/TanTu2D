# 26 – Rà soát theo góc nhìn từng vị trí làm game

> **Tài liệu lịch sử (13/12, Q102).** Các mục chưa tick đã được trả lời ở sổ quyết định, `GOI_LOP1/TU_QUYET_MAC_DINH.md` và các file sau v10. Claude Code **không** dùng file này để hỏi khách hàng; mục nào còn thiếu thì tự quyết theo `CLAUDE.md` §1.
>
> Đặt ở cuối bộ GDD. Mỗi vị trí đọc toàn bộ tài liệu và ghi lại: **còn thiếu gì, cần hỏi lại gì** trước khi bắt tay làm. Đánh dấu [x] khi đã bổ sung vào file tương ứng.
> Phần cuối có **gợi ý tính năng tu tiên** chưa dùng để cân nhắc.

## 1. Thiết kế game (Game Designer)

- [ ] **Chưa chạy thử số liệu.** Toàn bộ tu vi, sát thương, giá đều là tính toán trên giấy. Cần công cụ mô phỏng (file 16) và test thực tế trước khi chốt.
- [ ] **Cân bằng 5 phái chưa kiểm chứng.** Cần bảng tính DPS, khả năng sống sót, tốc độ treo của từng phái theo cảnh giới; mục tiêu chênh lệch không quá 10%.
- [ ] **Boss mới có ý tưởng kỹ năng**, chưa có: thời gian từng kỹ năng, phạm vi chính xác, % HP chuyển pha, thời gian cảnh báo.
- [ ] Nội dung chữ: đã có lời chào NPC, 200 câu Vấn Đáp, 150 thành tựu (`data/`). Còn: lời thoại chi tiết 24 nhiệm vụ chính tuyến, mô tả vật phẩm, mẹo màn hình tải.
- [ ] **Nhân vật tạo mới:** chưa có ngoại hình khuôn mặt và cách phối 6 kiểu tóc với trang phục bậc 4 (mũ, trâm).
- [ ] **Nội dung 6 tháng có đủ không:** cảnh giới Anh Biến và Vấn Đỉnh dài 105 ngày nhưng chỉ có 6 bãi. Cân nhắc thêm hoạt động hoặc map phụ cho giai đoạn này.
- [x] Số người: 1.000 online mỗi server, mở rộng tới 5.000.
- [x] Không cho đổi phái.
- [x] Uy áp không áp lên đồng đội, cùng gia tộc, và không áp trong Luận Kiếm Đài.

## 2. Lập trình client (Unity)

- [ ] **Hitbox và va chạm:** chưa có bán kính va chạm của nhân vật, quái từng cỡ, boss; chưa có hình học chính xác của vùng kỹ năng (nón tính từ đâu, đường thẳng có tính chiều rộng từ tâm hay mép).
- [x] Di chuyển 8 hướng, sprite 1 hướng nhìn ngang. Còn cần: tốc chạy gốc (đề xuất 4 ô/giây = 256 px/giây).
- [ ] **Điểm neo (pivot) và thứ tự vẽ theo chiều sâu:** vật thể nào che nhân vật khi đi phía sau (cây, mái nhà), cách sắp xếp theo trục Y.
- [ ] **Animation:** thời gian từng frame của đòn đánh, frame bắt đầu và kết thúc có thể hủy (cancel) bằng lướt.
- [ ] **Dự đoán phía client** cho bản online: client tự di chuyển trước rồi server sửa, hay chờ server.
- [ ] **Định dạng UI:** chưa có wireframe chi tiết từng màn hình (kích thước, vị trí từng nút), chỉ có danh sách và bố cục HUD.
- [ ] **Font:** chưa chốt font pixel có đủ dấu tiếng Việt.
- [x] Base code NSO: **không dùng**, viết mới 100% trong dự án mới (Q18, Q101, Q102).

## 3. Lập trình server và backend

- [x] Đặc tả gói tin: file 27.
- [ ] **Cấu trúc bảng DB** mới có cột chính, chưa có khóa, chỉ mục, ràng buộc.
- [x] CCU 1.000 → 5.000 (file 21, mục 9b).
- [ ] **Gộp server** khi server vắng: luật gộp tên trùng, gia tộc trùng, xếp hạng.
- [ ] **Giao dịch DB:** chợ, giao dịch, đấu giá cần khóa và giao dịch nguyên tử; nên ghi rõ cách xử lý khi hai người mua cùng lúc (đã có quy tắc, chưa có thiết kế kỹ thuật).
- [x] Server: **C# .NET 8 + MySQL 8** (Q101).

## 4. Mỹ thuật (Art pixel)

- [ ] **Chưa có ảnh mẫu phong cách** đã duyệt. Đây là việc đầu tiên phải làm, mọi asset khác dựa vào nó.
- [ ] **Khối lượng animation rất lớn:** 50 bộ nhân vật × 8 animation × 4 hướng, chưa kể tóc tách lớp và 40 vũ khí khớp từng frame. Cần ước lượng thời gian hoặc giảm (ví dụ trang phục bậc dùng chung khung chuyển động, chỉ đổi lớp màu).
- [ ] **Tileset:** chưa có danh sách từng ô cần vẽ cho mỗi bộ (bao nhiêu loại cây, đá, nhà), chưa có bản phác bố cục từng map.
- [ ] **Chân dung NPC 64×64** cho hội thoại chưa có mô tả biểu cảm.
- [ ] **Biểu tượng hệ, khung danh hiệu 6 độ hiếm, khung icon 5 phẩm** cần thiết kế chung trước.
- [x] Nét mặt cố định.

## 5. Hoạt họa và hiệu ứng (Animation, VFX)

- [ ] Mỗi VFX kỹ năng mới có mô tả 1 dòng; cần **bảng phân cảnh** (frame nào làm gì) cho ít nhất A07, A08 và Chân Truyền.
- [ ] Thời điểm âm thanh khớp frame chưa có.
- [ ] Hiệu ứng khi mặc thời trang sự kiện đủ bộ cần mô tả chi tiết hơn.

## 6. Giao diện (UI/UX)

- [ ] **Wireframe và bản mẫu** từng màn hình chưa có. Đề xuất dựng mockup các màn hình chính trước khi code.
- [ ] Chữ tiếng Việt dài hơn tiếng Anh; cần quy định độ dài tối đa tên vật phẩm, tên kỹ năng để không tràn khung.
- [ ] **Người mù màu:** 5 màu hệ có thể khó phân biệt (đỏ và xanh lá). Thêm icon hệ cạnh màu.
- [ ] Luồng khi mất mạng, khi server bảo trì, khi cập nhật bản mới chưa vẽ.

## 7. Âm thanh

- [ ] Danh sách có, chưa có **bản nhạc tham khảo** cho từng không khí.
- [ ] Chưa quyết định có lồng tiếng nhân vật (tiếng hét khi đánh, khi độ kiếp) hay không.

## 8. Kiểm thử (QA)

- [ ] **Chưa có bộ kịch bản test** cho từng trường hợp biên (đã có danh sách trong các file, cần chuyển thành ca test có bước và kết quả mong đợi).
- [ ] **Môi trường test:** server test riêng, tài khoản GM test, cách đặt nhanh cảnh giới, vật phẩm.
- [ ] Danh sách thiết bị test (các dòng điện thoại phổ biến ở Việt Nam, cấu hình thấp nhất hỗ trợ).
- [ ] Test hiệu năng: map đông 30 người mỗi khu, boss thế giới 100 người.

## 9. Quản lý dự án (Producer)

- [ ] Đội 1 lập trình + 1 mỹ thuật: đã có kế hoạch ra mắt theo đợt nội dung (file 17, mục 2b); vẫn cần đo tốc độ sau M1 để lập lịch.
- [ ] **Chưa có danh sách rủi ro:** khối lượng asset, độ khó chuyển online, pháp lý, cân bằng.
- [ ] Ngân sách (máy chủ, công cụ, PixelLab, quảng cáo).
- [ ] Phân vai: ai duyệt thiết kế, ai duyệt art, ai quyết định khi có tranh luận.

## 10. Vận hành, chăm sóc khách hàng, GM

- [ ] Lịch bảo trì định kỳ (ví dụ thứ Ba hằng tuần 7h–9h).
- [ ] **Chính sách xử phạt:** mức phạt cho chửi bới, lừa đảo, dùng phần mềm thứ ba, lợi dụng lỗi.
- [ ] **Chính sách bồi thường** khi lỗi hoặc bảo trì quá giờ.
- [ ] Quy trình xử lý khiếu nại mất đồ, bị lừa giao dịch.

## 11. Marketing và cộng đồng

- [x] Tên game: **Tán Tu: Bên Lề Thiên Đạo** (Q29, 12/12; tên cũ Nghịch Thiên). Lưu ý: đây cũng là từ phổ biến trong truyện và nhiều game tu tiên; cần kiểm tra nhãn hiệu, tên trên cửa hàng ứng dụng, và cân nhắc thêm hậu tố riêng (ví dụ "Nghịch Thiên: Ngũ Hành") để dễ tìm và tránh trùng.
- [ ] Điểm khác biệt chính để quảng bá (ví dụ: Thiên Kiếp chọn thẻ, Ngũ Hành Trận tổ đội, sự kiện truyền thuyết Việt Nam).
- [ ] Đối tượng người chơi mục tiêu (độ tuổi, người từng chơi NSO).
- [ ] Trang cửa hàng ứng dụng: ảnh, video, mô tả.

## 12. Kinh doanh và pháp lý

- [ ] Giá nạp chính thức, phí kênh thanh toán.
- [ ] Giấy phép G1, phê duyệt nội dung, chính sách quyền riêng tư, điều khoản sử dụng.
- [ ] Kiểm tra tên game, tên phái, tên vật phẩm có trùng nhãn hiệu đã đăng ký không.
- [ ] Hỏi luật sư về giới hạn thời gian chơi cho người dưới 18 khi game có treo máy dài (file 24).

## 13. Gợi ý tính năng tu tiên chưa dùng

Chọn những mục muốn thêm, sẽ bổ sung vào đúng file.

| # | Tính năng | Mô tả ngắn | Gợi ý đưa vào |
| --- | --- | --- | --- |
| 1 | **Linh căn** | Lúc bắt đầu, người chơi được kiểm tra linh căn (đơn, song, tam, tạp linh căn) theo hệ; linh căn hợp phái tăng tốc tu luyện 5–15%. Có thể "tẩy linh căn" bằng vật phẩm hiếm | GĐ1, file 02 và 07 (bước kiểm tra ở tân thủ) |
| 2 | **Công pháp tu luyện** riêng | Ngoài kỹ năng chiến đấu, có "tâm pháp tu luyện" quyết định tốc độ tăng tu vi khi ngồi thiền/treo, nâng cấp bằng sách hiếm | GĐ1, file 03 |
| 3 | **Thần thức** | Chỉ số mới: thấy quái ẩn, điểm bí ẩn, người đang ẩn thân; thần thức cao thì minimap rộng hơn | GĐ1 nhẹ, GĐ2 mạnh |
| 4 | **Cơ duyên, kỳ ngộ** | Khi treo hoặc đi bãi có tỉ lệ nhỏ gặp sự kiện ngẫu nhiên: lão nhân bí ẩn, hang động cổ, thiên tài địa bảo xuất hiện 5 phút cho cả khu tranh | GĐ1, file 08 |
| 5 | **Thiên tài địa bảo** (ĐÃ THÊM: file 06, mục 7b) | Cây linh dược quý mọc ngẫu nhiên trên map theo giờ, có thú canh giữ, ai hái được nhận nguyên liệu hiếm | GĐ1, file 06 |
| 6 | **Thú triều** | Theo lịch, đàn yêu thú tràn vào thành; cả server cùng thủ thành | GĐ1, file 08 |
| 7 | **Ngày đêm và linh khí** (ĐÃ THÊM cho map Hóa Thần trở lên: file 06, mục 7c) | Chu kỳ ngày đêm 2 giờ; ban đêm quái âm (ma) mạnh hơn và rơi đồ khác, linh khí thay đổi theo giờ | GĐ1, file 06 |
| 8 | **Chức vị trong tông** (ĐÃ THÊM: file 03, mục 9) | Đệ tử ngoại môn → nội môn → chân truyền → trưởng lão tông (theo cống hiến), mở quyền lợi và trang phục riêng | GĐ1, file 03 và 05 |
| 9 | **Đại hội tông môn** (ĐÃ THÊM: file 03, mục 9.4) | Giải đấu nội bộ mỗi phái hằng tháng, nhất được danh hiệu "Thủ tịch đệ tử" | GĐ1, file 08 |
| 10 | **Luyện thể** | Nhánh tu luyện thân thể song song (rèn bằng chịu đòn, đan luyện thể), tăng HP và Thủ | GĐ1 cuối hoặc GĐ2 |
| 11 | **Trận pháp người chơi đặt** | Dùng trận kỳ đặt trận tạm thời (tụ linh, phòng ngự, mê trận) trên map | GĐ2 |
| 12 | **Khôi lỗi** | Chế tạo con rối chiến đấu hoặc treo hộ trong động phủ | GĐ2 |
| 13 | **Pháp bảo bổn mạng** | Một món pháp bảo gắn với nhân vật, nuôi lớn theo cảnh giới | GĐ2 (đã có ô chờ trong file 04) |
| 14 | **Sinh tử đấu** | Lôi đài sinh tử đặt cược vật phẩm, khán giả xem và cược điểm (không dùng tiền thật) | GĐ1, file 09 |
| 15 | **Truyền thừa cổ** | Bí cảnh hiếm mở theo mùa, vượt qua nhận công pháp hoặc pháp bảo truyền thừa | GĐ1 sự kiện hoặc GĐ2 |
| 16 | **Thiện ác, nhân quả** | Điểm thiện/ác từ hành động (giúp người mới, PK); ảnh hưởng một số nhiệm vụ, NPC, Thiên Kiếp (ác nhiều sét mạnh hơn) | GĐ1 nhẹ, GĐ2 gắn với Đạo |
| 17 | **Bảng Thiên Kiêu** | Xếp hạng người đột phá sớm nhất mỗi cảnh giới so với tuổi | GĐ1, file 14 |
| 18 | **Phi kiếm truyền thư, tọa độ bạn bè** | Gửi đồ nhỏ cho bạn bè từ xa bằng phi kiếm (có phí) | GĐ1, file 14 |

## 14. Tiêu chí hoàn thành

- [ ] Mỗi vị trí trong đội đã đọc và bổ sung vào danh sách của mình.
- [ ] Mọi câu hỏi đã có câu trả lời và được ghi vào file liên quan.
- [ ] Các gợi ý ở mục 13 đã được chọn: thêm, để GĐ sau, hoặc bỏ.
