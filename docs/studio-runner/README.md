# Studio Runner 02 · Windows

Chỉ dùng cho hai phép thử của [Issue #5](https://github.com/dug998/TanTu2D/issues/5). Runner đọc Issue, gọi CLI với đề bài cố định, ghi checkpoint và đăng bằng chứng. Không tự đánh thức Studio Director. Không sửa game. Bản 02 dùng thư mục riêng, giữ toàn bộ trạng thái bản 01.

## Thiết lập

- Dùng checkout sạch của nhánh PR, Windows 11, Python 3.12, Git for Windows, Codex CLI npm đã đăng nhập và Unity 6000.3.21f1 cùng license hợp lệ. Kiểm tra đường dẫn trong worker.py và hub.py. Chạy lệnh từ tools/studio-runner bằng PowerShell 7.
- Mặc định dùng STUDIO_GITHUB_TOKEN do người vận hành cấp ngoài repo, chỉ cho dug998/TanTu2D, Metadata đọc và Issues đọc/ghi. Xem [GitHub Issues comments](https://docs.github.com/en/rest/issues/comments) và [labels](https://docs.github.com/en/rest/issues/labels). Phải cấp trong ngữ cảnh người dùng chạy lịch. Biến đặt riêng trong một shell có thể không được Task Scheduler kế thừa. Không để token trong lệnh, log, file hoặc task XML. Chạy python hub.py để kiểm tra với token riêng. Không suy ra scope tối thiểu từ tên tài khoản.
- Nếu chưa có nhãn, chạy python setup_labels.py bằng quyền phù hợp. Không tạo nhãn mỗi lần chạy. example.json mô tả chính sách cố định, không phải cấu hình cho phép Issue ghi đè.
- Bộ smoke ngắn có lệnh arm-smoke cho phép dùng phiên Git Credential Manager của chủ repo khi không có token riêng. Quyền thực tế có thể rộng hơn Issues. Chỉ dùng trong phép thử có giám sát. Không dùng GCM cho vận hành dài hạn.
- python runner.py status tạo thư mục D:/Ca_Nhan/StudioRunner/bridge02. Chạy python -m unittest -v trước khi mở đợt. Kiểm tra mã bằng python audit.py trên thay đổi đã stage so với origin/main. Bộ lọc theo mẫu có thể bỏ sót dữ liệu nhạy cảm, cần đọc diff.

## Điều khiển

```powershell
python runner.py arm
.\schedule.ps1 Start
.\schedule.ps1 Status
```

Dùng arm-smoke thay arm cho phép thử GCM. Có thể dùng once để kiểm tra hàng đợi một lần hoặc watch ở foreground. Lịch Start chạy ngay và khi người dùng đăng nhập lại trước hạn. Lịch dùng quyền Limited, một lần thử lại sau 5 giây qua supervisor.py nếu tiến trình Runner thoát bất thường. Không thử lại mã 2 hoặc khi có cờ dừng. Supervisor cũng bị giới hạn bởi thời hạn của lịch, không lưu mật khẩu. Không đặt lịch thường trực.

Từ GitHub trên điện thoại, thêm studio:blocked vào #5 hoặc đóng #5 để ngăn nhận thêm việc khi Runner kiểm tra tiếp. Xóa nhãn khi đã xử lý lý do dừng. Cờ STOP cục bộ là cách dừng khẩn cấp. Dùng pause để chờ bước đang chạy hoàn tất, resume chỉ xóa PAUSE. Dùng clear-stop riêng để gỡ STOP. Khởi động lại lịch còn hạn bằng Start-ScheduledTask hoặc chạy lại watch.

```powershell
python runner.py pause
python runner.py status
python runner.py resume
python runner.py stop
.\schedule.ps1 Remove
.\schedule.ps1 DisableBootProbe
```

Gỡ lịch sau khi tiến trình thoát. Nếu lệnh đang chạy bị hủy và kết quả chưa xác định, giữ BLOCKED. Bảo toàn checkpoint.json và jobs khi rollback. Không dùng reset hoặc xóa ID để thử lại. Đóng đợt đã kết thúc bằng retire. Quay về worktree cũ nếu cần đối chiếu. Không trộn file trạng thái giữa các phiên bản.

## Hợp đồng và phục hồi

Chỉ nhận hai Issue mở do chủ repo có ID cố định phát hành theo thứ tự trong example.json, mỗi Issue cần studio:ready. Dùng đúng tiêu đề, toàn bộ body chỉ một dòng tương ứng. Bỏ qua PR, chỉ thị tự do, nhãn xung đột và ID cũ. Mỗi ID tạo một nhánh tham chiếu cục bộ, thư mục và STUDIO_HANDOFF.md. Không tự push, merge hay gắn studio:done. B chỉ kiểm tra lại tệp Unity thật của A và báo cáo theo SHA-256, khớp xuống dòng LF cho văn bản, cùng bộ đếm lần gọi CLI trong checkpoint. B có lệnh CLI riêng.

- Quét 60 giây, tối đa 100 mục sẵn sàng đầu hàng đợi. Heartbeat khi nhận, khi phục hồi và khoảng mỗi 60 giây chờ lệnh. Lease 240 giây là tín hiệu giám sát. Khóa file Windows chỉ bảo vệ một máy. Ghi trạng thái nguyên tử, log xoay 256 KiB với bốn bản cũ. Giữ lại log để đối soát.
- Tối đa 30 phút và hai lần gọi Codex mỗi đợt. Timeout lệnh 180 giây, tối đa 48 tiến trình, 6 GiB commit và 2 MB stdout cho mỗi nhóm tiến trình. Windows Job Object hủy cả nhóm khi đóng handle. Dừng trước lượt tiếp nếu đã ghi nhận 48.000 token. Không coi đây là trần token cứng của nhà cung cấp. Không tự mua thêm, đổi tài khoản hoặc retry lệnh model. Từ chối nếu dung lượng trống C dưới 768 MiB hay D dưới 2 GiB. Chỉ operator mới mở đợt hoặc extend một lần khi có việc dở đã hết giờ, giữ nguyên số lượt.
- Chế độ CrashTest thay cho Start chạy bài kiểm tra lỗi có chủ đích. PID đầu thoát mã 75 sau checkpoint CLI của nhiệm vụ đầu tiên trong lần chạy đó. Supervisor ghi restart.json và trừ lượt khôi phục trước khi chạy watch. Mất cả supervisor phải chờ đăng nhập lại trong thời hạn hoặc khởi động thủ công. Nếu đã có kết quả, tiếp tục ở bước tạo báo cáo. Nếu CLI hoặc Unity bị ngắt giữa chừng, không tự gọi lại. Khi lỗi mạng, thử lại việc truyền tải một lần. Nếu mất xác thực, kiểm tra events.jsonl và phục hồi kết nối. Không thể gửi cảnh báo vào GitHub khi GitHub hoàn toàn mất kết nối.
- Sau khi hai lượt thành công, retire, chạy python verify_smoke.py. Lệnh đối chiếu chỉ đọc, yêu cầu hai Issue vẫn ở studio:review và có log thử phục hồi. BootProbe là phép thử riêng sau khi retire. Tạo tối đa một vé trong 24 giờ rồi chờ đăng nhập trên phiên Windows có thời gian boot mới hơn. Không tự khởi động lại máy. Chỉ đối chiếu checkpoint đã đóng, không khởi chạy model. Cùng boot, vé hết hạn, thay đổi checkpoint hay cờ dừng đều không được tính PASS. Chỉ công nhận sau khi có bằng chứng thật trên #5.
- Runner không dùng tài khoản Pro như khóa API. Claude kiểm mã nguồn và Gemini xem ảnh gameplay qua kênh được phép riêng. Báo cáo tự động giữ MANUAL_PENDING cho đến khi có kết quả riêng. Scene headless không tạo ảnh gameplay. Chưa có trigger tự động cho Project TanTu. Director cần quyết định B qua kênh độc lập.
