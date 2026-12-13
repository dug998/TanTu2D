# 24 – Test, chỉ số, góp ý, phát hành

> Phụ thuộc: 02, 16, 21, 23. Mục tiêu GĐ1: ra mắt, đo người chơi thật, lấy góp ý để thiết kế GĐ2.

## 1. Các giai đoạn test

| Giai đoạn | Bản | Người chơi | Thời gian | Mục tiêu | Dữ liệu |
| --- | --- | --- | --- | --- | --- |
| Alpha nội bộ | Offline | Đội làm game | Liên tục | Đủ vòng lặp chơi tới Kết Đan, không lỗi chặn | — |
| Test kín (CBT) | Online | 200–500 người mời | 2–3 tuần | Kiểm tra server, kinh tế, nhịp lên cấp 2 tuần đầu | Xóa sau test, trả quà ra mắt cho người tham gia |
| Test mở (OBT) | Online | Mở cho mọi người | 2–4 tuần | Tải server, hoàn thiện cân bằng | Xóa hoặc giữ (quyết định trước, thông báo rõ) |
| Ra mắt | Online | Công chúng | — | | Giữ vĩnh viễn |

Mỗi giai đoạn chỉ chuyển tiếp khi đạt các tiêu chí ở mục 2.

## 2. Chỉ số cần theo dõi

| Nhóm | Chỉ số | Mục tiêu tham khảo |
| --- | --- | --- |
| Giữ chân | Tỉ lệ quay lại ngày 1 / 7 / 30 | 40% / 20% / 10% |
| Tân thủ | % người hoàn thành 12 bước tân thủ; bước bỏ nhiều nhất | > 80% hoàn thành |
| Nhịp lên cấp | Ngày trung bình đạt mỗi cảnh giới so với kế hoạch (file 02) | Lệch không quá 20% |
| Độ kiếp | Tỉ lệ vượt kiếp lần đầu theo cảnh giới; số lần thử trung bình | Gần mục tiêu 70% khi có chuẩn bị |
| Thời gian chơi | Giờ online, giờ treo, giờ chơi chủ động mỗi ngày | Gần 3 + 9 giờ ở người chơi chuẩn |
| Hoạt động | Tỉ lệ tham gia từng hoạt động; % đi tổ đội | Mỗi hoạt động chính > 30% người đủ điều kiện |
| Xã hội | % người trong gia tộc, % có bạn bè, số đội ghép tự động | > 60% có gia tộc sau Kết Đan |
| Kinh tế | Các chỉ số ở file 16, mục 3 | |
| Doanh thu | Tỉ lệ người nạp, doanh thu trung bình mỗi người hoạt động mỗi ngày | Theo kế hoạch kinh doanh |
| Kỹ thuật | Tỉ lệ crash, fps trung bình, độ trễ, lỗi server | Crash < 1% phiên |

Mọi chỉ số tính từ log (file 21). Có bảng theo dõi cập nhật mỗi ngày.

## 3. Kênh góp ý

| Kênh | Cách dùng |
| --- | --- |
| Khảo sát trong game | Hiện sau mốc (Trúc Cơ, Kết Đan, Nguyên Anh) và sau lần độ kiếp đầu: 3–5 câu chấm điểm 1–5 + 1 ô ý kiến. Thưởng LN khóa nhỏ |
| Báo lỗi trong game | File 14, mục 10 |
| Cộng đồng | Nhóm Facebook, Discord hoặc Zalo: kênh góp ý, kênh báo lỗi, kênh đề xuất GĐ2 |
| Bình chọn | Trước khi thiết kế GĐ2: cho người chơi bình chọn tính năng mong muốn |

Quy trình: gom góp ý mỗi tuần → phân loại (lỗi, cân bằng, tính năng mới) → chọn việc làm → ghi vào nhật ký cập nhật → thông báo người chơi đã sửa gì.

## 4. Cân bằng từ dữ liệu

| Vấn đề phát hiện | Nút chỉnh (config, file 21) |
| --- | --- |
| Lên cấp nhanh hoặc chậm hơn kế hoạch | Hệ số tu vi quái, nhiệm vụ, hoạt động |
| Độ kiếp quá khó hoặc quá dễ | `k_R`, `g_R` (file 02), trọng số thẻ kiếp |
| Lạm phát | Hệ số rơi linh thạch, phí, thuế (file 16) |
| Một phái quá mạnh | Hệ số kỹ năng trong `skill.csv` (đổi tối đa 10% mỗi lần) |
| Hoạt động ít người tham gia | Thưởng, khung giờ |

Mọi thay đổi cân bằng ghi vào nhật ký cập nhật, thông báo trước khi áp dụng.

## 5. Pháp lý phát hành tại Việt Nam

> Mục này là ghi chú tham khảo, **không thay cho tư vấn pháp lý**. Quy định có thể thay đổi; kiểm tra lại với luật sư hoặc cơ quan quản lý trước khi phát hành. Thông tin dưới đây tổng hợp tháng 11/2026.

| Yêu cầu | Nội dung cần làm trong game | Nguồn |
| --- | --- | --- |
| Giấy phép | Game nhiều người chơi tương tác qua máy chủ của doanh nghiệp là trò chơi **G1**, cần giấy phép cung cấp dịch vụ G1 và quyết định phê duyệt nội dung từng trò chơi | Nghị định 147/2024/NĐ-CP |
| Đăng ký tài khoản | Xác thực bằng số điện thoại; **game chỉ cho người từ 18 tuổi** (chốt 11/12/2026): khai ngày sinh khi đăng ký, dưới 18 không tạo được tài khoản (`server_config.tai_khoan`) | Nghị định 147/2024/NĐ-CP |
| Giới hạn thời gian người dưới 18 tuổi | Game 18+ nên không áp dụng. Giữ cờ `nguoi_duoi_18.bat = false` (60/180 phút) trong config để bật lại nếu đổi chính sách | Nghị định 147/2024/NĐ-CP |
| Dự thảo sửa đổi | Có dự thảo sửa đổi Nghị định 147 đề xuất giới hạn 60 phút/ngày cho người dưới 16 tuổi và bắt buộc gắn nhãn độ tuổi, cảnh báo sức khỏe. Theo dõi khi được ban hành | Dự thảo (2026) |
| Xử phạt | Có nghị định xử phạt vi phạm hành chính lĩnh vực công nghệ thông tin, áp dụng cả với khai gian tuổi khi đăng ký tài khoản game | Nghị định 174/2026/NĐ-CP |
| Phân loại độ tuổi | Hiển thị phân loại độ tuổi của trò chơi ở trang tải và màn hình đăng nhập | Theo phê duyệt nội dung |
| Quản lý nội dung trao đổi | Hệ thống kỹ thuật quản lý nội dung chat và diễn đàn (lọc từ, báo cáo, lưu log) | Nghị định 147/2024/NĐ-CP |

**Ảnh hưởng tới thiết kế:**

- Game chỉ cho người từ 18 tuổi (chốt 11/12/2026) nên nhịp 3 giờ chơi + 9 giờ treo không vướng luật giới hạn giờ. Cổng tuổi ở màn đăng ký; khai gian tuổi bị xử phạt (bảng trên).
- Giới hạn thời gian đọc từ config (file 21) để chỉnh nhanh khi quy định thay đổi.
- Nội dung: tránh máu me, cờ bạc thật (vòng quay phải công khai tỉ lệ, không đổi ngược ra tiền thật), tên và hình ảnh không xúc phạm.
- Sử dụng tích Thánh Gióng, Sơn Tinh – Thủy Tinh: giữ hình ảnh trang trọng, không chế giễu.

Nguồn tham khảo: [Nghị định 147/2024 – giới hạn 60/180 phút (LSVN)](https://lsvn.vn/nguoi-duoi-18-tuoi-khong-duoc-choi-mot-game-qua-60-phut-ngay-a149774.html), [Điều kiện cung cấp game G1 (LuatVietnam)](https://luatvietnam.vn/linh-vuc-khac/lam-the-nao-de-duoc-cung-cap-tro-choi-dien-tu-g1-883-99958-article.html), [Dự thảo sửa đổi Nghị định 147 (Tiền Phong)](https://tienphong.vn/de-xuat-nguoi-duoi-16-tuoi-chi-duoc-choi-game-60-phutngay-game-phai-gan-nhan-do-tuoi-post1862173.tpo), [Tin liên quan Nghị định 147 (LuatVietnam)](https://luatvietnam.vn/bai-viet-lien-quan/147-2024-nd-cp-372523.html).

## 6. Danh sách kiểm tra trước ra mắt

- [ ] Giấy phép và phê duyệt nội dung đã có.
- [ ] Xác thực số điện thoại và cổng 18+ hoạt động; cờ giới hạn giờ dưới 18 tắt.
- [ ] Mô phỏng kinh tế 180 ngày đạt mục tiêu (file 16).
- [ ] Tỉ lệ crash dưới 1% ở test mở.
- [ ] Thông báo bảo trì, bồi thường, nhật ký cập nhật sẵn sàng.
- [ ] Đội hỗ trợ và quy trình xử lý báo cáo vi phạm.
- [ ] Mọi tỉ lệ ngẫu nhiên bán bằng tiền thật đã công khai.
