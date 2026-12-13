# Yêu cầu của khách hàng – Concept tổng thể (11/12/2026, 21:16)

> Nguyên văn yêu cầu của khách hàng. Các phiên 2–4 và buổi báo cáo 12/12 phải trả lời đúng 3 phần dưới đây.

Tôi là khách hàng muốn làm một tựa **game Online 2D Top-Down đề tài Tu Tiên**, lấy cảm hứng chủ đạo từ truyện **Tiên Nghịch** (kết hợp tinh hoa các truyện và game tu tiên hiện nay).

Tôi chỉ là người đọc truyện nên đưa ra vài nét phác thảo để bên bạn hình dung "chất" game tôi mong muốn:
- **Góc nhìn nhân vật phụ:** Người chơi khởi đầu là phàm nhân bình thường đi tìm đường tu tiên, không phải nhân vật chính.
- **Vài ví dụ về trải nghiệm tôi thích:** Nhân vật chính Vương Ma Tử trở thành Boss bị treo thưởng truy sát; các Đại Năng Bước 2, Bước 3 giáng thế giảng đạo tăng tốc tu luyện; các chiến trường Giới Nội – Giới Ngoại – Tiên Giới và đua Top; nhánh Nghịch Tu lên cấp khó, bị thiên đạo đàn áp nhưng mạnh hơn cùng cảnh giới... (đây chỉ là gợi ý ban đầu, không phải giới hạn).

Nhiệm vụ của bên bạn KHÔNG PHẢI chỉ lấy vài ý trên rồi viết lại cho dài, mà phải chủ động nghiên cứu và đề xuất chuyên môn cho tôi theo 3 phần:
1. **Phân tích chi tiết truyện Tiên Nghịch dưới góc độ làm game:** Bóc tách sâu thế giới quan, hệ thống cảnh giới (Bước 1–2–3), Ý Cảnh, Pháp Bảo, Đoạt Xá, Nhân Quả... để chỉ ra những yếu tố "đắt giá" nhất có thể chuyển hóa thành cơ chế game Online (bổ sung thêm những thứ tôi chưa nhắc tới).
2. **Phân tích thị trường game & truyện tu tiên hiện nay:** Đánh giá các game tu tiên nổi bật hiện tại đang làm tốt điểm nào, người chơi đang chán điều gì, và ngách "2D Top-Down Online góc nhìn nhân vật phụ" nên đánh vào đâu để tạo khác biệt và giữ chân người chơi.
3. **Đề xuất bản Concept định hướng tổng thể:** Kết hợp phân tích từ mục 1, mục 2 và ý tưởng phác thảo của tôi để đề xuất một khung game hoàn chỉnh, khả thi, kèm các câu hỏi quan trọng cần tôi duyệt để bước sang giai đoạn thiết kế chi tiết.

Đây là vài ý mà hôm nay tôi mới nghĩ ra, xem dự án hiện tại để áp dụng vào.

## Ghi chú của studio khi nhận yêu cầu

- **Không dùng tên riêng của truyện:** "Vương Ma Tử", tên đại năng, tên giới, tên tông trong truyện đều không đưa vào game. Studio thiết kế nhân vật gốc cùng vai trò, ví dụ "người được thiên đạo chọn" bị treo thưởng toàn server.
- **Áp vào dự án hiện tại:** GDD v10.1 đã có phần lớn Bước 1 (phàm nhân → Vấn Đỉnh, 63 cấp, Thiên Kiếp, Tâm Ma, 6 hệ đạo có Ý Cảnh, Pháp Bảo, Cấm Chế). Phần 3 phải có bảng **giữ / đổi / thêm** so với GDD v10.1, kèm chi phí Dev/Art. Không đề xuất viết lại từ đầu nếu không có lý do đo được.
- **Phạm vi:** Bước 2–3, Giới Ngoại, Tiên Giới lớn hơn nhiều so với GĐ1. Concept phải chia giai đoạn mở dần, mỗi giai đoạn chơi được trọn vẹn.
- **Mọi dữ kiện về truyện, game, thị trường phải có nguồn;** điểm nào chỉ là phỏng đoán thì ghi rõ "phỏng đoán".

## Khách hàng làm rõ (11/12/2026, 21:25)

- **Phạm vi:** ý tưởng chủ đạo vẫn từ Tiên Nghịch. **Tạm dừng ở Vấn Đỉnh (hết Bước 1).** Bước 2, Bước 3 triển khai sau.
- **Vẫn muốn có đại năng Bước 2, Bước 3 giáng thế** (NPC/sự kiện) để tạo động lực mạnh cho người chơi. Người chơi chưa đạt tới các bước này, nên đại năng vừa là mục tiêu để hướng tới, vừa là người giảng đạo, ban cơ duyên.
- **Bám sát truyện:** phân tích chi tiết Tiên Nghịch (khách hàng đọc và thấy hay).
- **Tên:** có thể "lái" khác đi một chút để tránh trùng tên với game đã có.

## Luật đặt tên studio áp dụng (chờ khách hàng chốt)

- Đánh giá của studio, không phải ý kiến luật sư: tên "lái nhẹ" mà người đọc vẫn nhận ra ngay là nhân vật nào (đổi một chữ, đổi dấu) vẫn bị coi là dựa vào tác phẩm gốc. Rủi ro còn tăng khi game có nạp và đi xin giấy phép.
- Cách đặt tên cho từng nhóm:
  - **Thuật ngữ chung của thể loại** (Trúc Cơ, Kết Đan, Nguyên Anh, Hóa Thần, Ý Cảnh, Pháp Bảo, Đoạt Xá, Nhân Quả, Thiên Kiếp): dùng tự do, vì truyện tu tiên nào cũng dùng.
  - **Tên riêng đặc trưng của Tiên Nghịch** (nhân vật, giới, tông, bảo vật, cảnh giới chỉ truyện này có): phiên 2 đề xuất 2 phương án cho mỗi tên quan trọng. (A) Tên gốc tự đặt, cùng ý nghĩa và vai trò. (B) Tên lái nhẹ, kèm mức rủi ro. Mặc định GDD dùng phương án A cho tới khi khách hàng chốt.
  - **Cơ chế, cảm giác, nhịp truyện:** được bám sát. Ý tưởng và cơ chế không bị giữ bản quyền như tên và lời văn.

## Khách hàng chốt cách đặt tên (11/12/2026, 21:29)

- **Giai đoạn làm và test dùng bộ tên B** (lái nhẹ từ truyện) cho dễ hình dung và dễ test. **Khi game ổn định và chuẩn bị phát hành, khách hàng sẽ yêu cầu chuyển sang bộ tên A** (tự đặt) để tránh rủi ro.
- **Studio làm để đổi tên rẻ** (bắt buộc từ concept trở đi):
  - Mọi tên riêng nằm trong một bảng `ten_rieng.csv` (mã, loại, `ten_b`, `ten_a`, gốc trong truyện, mức rủi ro).
  - Code, dữ liệu và chữ cho người chơi chỉ dùng **mã**, không ghi cứng tên.
  - Cờ `bo_ten = B | A` trong cấu hình server. Chuyển sang A là đổi cờ rồi sinh lại cẩm nang, không sửa code.
  - Asset có chữ (logo, bảng hiệu, tên trên ảnh) tách lớp chữ riêng để đổi được.
- **Lưu ý của studio:** thứ gì đưa ra công khai trước khi phát hành (clip TikTok/YouTube, cẩm nang công khai, trang cửa hàng, nhóm cộng đồng) nên dùng **bộ A**. Clip đã đăng thì không rút lại được. Bộ B chỉ dùng trong test nội bộ và test kín.
