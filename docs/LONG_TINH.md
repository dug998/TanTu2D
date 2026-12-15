# Long Tinh trên Windows · 15/12/2026

## Mở trên máy Admin

Tại D:/Ca_Nhan/TanTu mở Choi_Long_Tinh.cmd. Chọn 1 để thử nội suy hoặc 2 để đối chiếu client gốc. Đợi cửa sổ giả lập, bấm vào màn hình rồi dùng phím mũi tên, nút giữa và hai phím mềm. Game tự chọn LongTinh ô 0. Hai chế độ dùng chung tiến độ. Đóng giả lập và chờ cửa sổ lệnh kết thúc trước khi mở lại.

Bản chơi cá nhân nằm ở _gui/LongTinh, tách khỏi Unity và MySQL Tán Tu. Bản nguồn C:/Users/Admin/Desktop/Loco/A được giữ riêng. Git chỉ chứa hướng dẫn và menu, cần giữ cả thư mục cục bộ để chơi. Gói tài liệu không chứa game. Tài liệu 01–07 đi kèm nguồn mô tả phiên bản Linux. Trên Windows ưu tiên mục này.

## Bản đồ tài liệu

| Tệp | Dùng để tra |
|---|---|
| 01 | Kiến trúc client và máy chủ |
| 02 | Đăng nhập cục bộ, chọn nhân vật |
| 03 | Bản đồ, NPC, nhiệm vụ, vật phẩm và chiến đấu |
| 04 | Vận hành Linux |
| 05 | Danh mục gói tin XML |
| 06 | Ba schema và 90 bảng |
| 07 | Giới hạn bản gốc |
| 08 | Chỉ mục thư mục và số lượng tệp, gồm 284 tệp bản đồ |

## Vận hành Windows

Các đường dẫn dưới đây tính từ _gui/LongTinh. Python 3.12 chạy play.py, thêm --original để dùng client gốc. Chỉ chạy một phiên. JDK 23 ở C:/Program Files/Java/jdk-23. MariaDB 11.8.3 portable dùng 127.0.0.1 cổng 13306. Lần đầu nạp dữ liệu và tạo cấu hình riêng, các lần sau dùng db/. Không xóa ready, db hoặc .dbkey. Khi thoát, launcher xuất xj_gameserver_9 vào Game/local/save.sql. Sao lưu toàn bộ thư mục khi đã tắt. Giữ kín .dbkey, XML cấu hình, SQL và nhật ký.

Game/local/server chạy hero.entrance.R_HeroStart với patch ưu tiên trước xjGameServer.jar. LocalLogin cổng 7000, game 6751 và HTTP 6752. Hồ sơ có sẵn gắn với server/local-roles.properties. Không có xác thực tài khoản riêng. Chỉ dùng trên máy cá nhân, không mở cổng công khai. MicroEmulator nạp game.CMidlet từ Smooth.jar hoặc LongTinhMobile.jar. Khi lỗi kiểm tra server.log, client.log và cổng đang bận. Không tắt MySQL Tán Tu.

## Phân tích di chuyển

Game/local/client/base/DCanvas.java đặt chu kỳ 100 ms, tương ứng trần khoảng 10 lần cập nhật mỗi giây. model/ORPMe.java doMove phụ thuộc số bước, có gom gói vị trí theo hàng đợi và thời gian. Chỉ giảm thời gian ngủ có thể làm thay đổi tốc độ và hoạt ảnh. Chưa đo độ trễ mạng.

smooth/base/DCanvas.java thêm hai lần vẽ trung gian khi đi bước ngắn, nội suy người chơi và camera rồi khôi phục tọa độ. smooth/network/NetManager.java dùng URL cục bộ khi cắt chuỗi để tránh lỗi truy cập đồng thời. Bản thử giữ nhịp xử lý phím cũ, có thể vẫn trễ khi đổi hướng. Cần kiểm tra hiệu ứng phụ với hoạt ảnh đếm theo lần vẽ.

Đã chạy cả hai client và nhận 10753, 10754, 10763 ở luồng vào map. Hồ sơ ở map 416. QA.jar riêng mô phỏng bốn hướng bằng python play.py --test --qa. Bước 30 đến 40, X tăng 232 lên 285, Y giữ 136, bộ đếm vẽ tăng 73 lên 103 trong 1010 ms. Đây là 29,7 lần gọi vẽ/giây trong đoạn mẫu. Chưa đo FPS hiển thị, độ trễ đầu vào hay thời gian phản hồi server. Bản Smooth cuối chạy --test 20 giây và thoát mã 0. Hai lựa chọn trong menu không tự bấm phím.

## Tiêu chí trước khi chuyển nền tảng

1. So sánh hai client cùng tuyến đường. Đo thời gian từ nhấn phím đến đổi tọa độ, khoảng cách sau 10 giây, giật khi đổi hướng, va tường và sai lệch sau phản hồi server.
2. Kiểm tay nói chuyện NPC, nhận nhiệm vụ, đổi đồ thấy ngoại hình, chuyển bản đồ, chọn quái, đánh, nhận vật phẩm và vào lại để kiểm tra lưu. Các mục này chưa được xác nhận trên Windows.
3. Giữ Java làm bản đối chiếu. Dùng Unity và .NET 8 hiện có dựng một vòng chơi tương đương ở Vương Gia Thôn, tách hiển thị khỏi bước mô phỏng. Đo cùng tiêu chí trước khi nhân rộng. Chưa chuyển dữ liệu Long Tinh sang Unity. Nếu cần tài khoản nhiều người, phải thiết kế xác thực và phân quyền lưu nhân vật trước khi triển khai.
