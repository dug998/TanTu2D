# AGENTS.md – dành cho MỌI trợ lý AI (Gemini / Antigravity, Claude, Cursor, Codex…)

> Với công việc Studio trên dug998/TanTu2D, áp dụng PRD-GOV và phạm vi Founder duyệt trước các hướng dẫn cũ bên dưới và trong tệp lệnh. Chỉ sửa tệp được phép trên nhánh được giao. Commit cục bộ, push và merge cần ủy quyền riêng cho từng thao tác. Dừng phần liên quan khi có xung đột hoặc nguy cơ mất dữ liệu.

Dự án: **Tán Tu: Bên Lề Thiên Đạo** – MMORPG tu tiên 2D pixel. Unity (gốc repo) + server .NET 8 (`server/`) + MySQL 8.

## Khi Founder báo sắp ngủ hoặc rời máy

Đọc [quy ước ca đêm](docs/CA_DEM.md) ngay. Xác nhận một lần các lựa chọn còn thiếu về làm liên tục, giờ dừng, xử lý khi kẹt và thông báo. Không hỏi lại điều đã chốt. Ưu tiên đầu ra chơi được trong phạm vi đã duyệt.

## Đọc trước khi làm bất cứ gì
1. `CLAUDE.md` – luật dự án. Tên file có chữ Claude nhưng **áp dụng cho mọi trợ lý**. Đặc biệt §1 (tự quyết, không hỏi khách hàng câu kỹ thuật), §2 (kiến trúc), §3 (dữ liệu), §10 (điều không tự làm).
2. `docs/TIEN_DO.md` – đang ở đâu, **bước tiếp theo**, cách chạy, môi trường máy này.
3. `docs/TU_QUYET.md` – các quyết định đã chốt. Không làm ngược.
4. `docs/NHAT_KY.md` – 20 dòng cuối.

## Khách hàng chỉ gõ 4 câu – làm đúng file lệnh, không hỏi lại

| Khách hàng gõ | Làm theo file |
| --- | --- |
| Nhận bàn giao tiến độ | `.claude/commands/nhan-ban-giao.md` |
| Gửi bàn giao tiến độ | `.claude/commands/gui-ban-giao.md` |
| Cập nhật tài liệu | `.claude/commands/cap-nhat-tai-lieu.md` |
| Cập nhật asset | `.claude/commands/cap-nhat-asset.md` |
| **Làm tiếp** | Làm bước đầu tiên chưa xong trong `docs/TIEN_DO.md` mục "Bước tiếp theo" / "Việc dở dang" |

"Skill" trong `CLAUDE.md` §9 là file `.claude/skills/<tên>/SKILL.md` – mở file đó ra đọc rồi làm theo, trợ lý nào cũng dùng được.

## Môi trường máy chính (ổ C đầy – mọi thứ ở D:)
- .NET: gọi thẳng `D:\dotnet8\dotnet.exe` (bản `dotnet` trong PATH là 5.0, sai). Build: `D:\dotnet8\dotnet.exe build server/TanTu.Server.sln`; test: `... test server/TanTu.Server.sln` (tắt server đang chạy trước, nó khóa file).
- MySQL: `server\chay_server.cmd` tự bật. Mật khẩu chỉ ở `server/appsettings.Local.json` (không lên git, không chép ra đâu khác).
- Python: đặt `PYTHONUTF8=1`.
- Unity 6000.3.21f1 ở `D:\Unity\Vervion\6000.3.21f1`.

## Luật bắt buộc khi sửa code
- Unity C#: `GULogger` (không `Debug.Log`), một public type một file, không `using` thừa, không sửa file `.meta` bằng tay.
- Không chép code / ảnh / tên đồ NSO. Dự án cũ `D:\GameGiaitri\nso_clone` chỉ đọc.
- Sửa CSV trong `docs/gdd/data/` → chạy skill `tt-kiem-du-lieu`.
- Sau mỗi việc, build và test. Chỉ cập nhật nhật ký, tiến độ và changelog trong phạm vi được giao. Khi được phép commit, dùng mẫu `<bước>: <việc>`.
- Không đọc `Library/ Temp/ Logs/ obj/`.

## Khi làm thay Claude (Claude hết lượt)
Ghi vào cuối `docs/NHAT_KY.md` một dòng: `<ngày giờ> · <tên trợ lý> · <việc đã làm> · <build/test kết quả>`. Claude sẽ soát lại các dòng này khi quay lại.
