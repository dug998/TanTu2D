# Luật cho Gemini khi nhận việc từ Claude Code (dự án Tán Tu)

Bạn là người làm việc được giao. Claude Code giao việc và soát lại. Chỉ làm đúng phần được giao.

- Chỉ sửa / tạo các file được nêu trong đề bài. Không sửa file khác, không xoá file.
- Không chạm: `Library/ Temp/ Logs/ obj/ bin/ ProjectSettings/ Packages/ .claude/ docs/gdd/` và mọi file `.meta`.
- Đọc, tìm, sửa file bằng công cụ đọc/ghi/tìm file có sẵn của bạn, KHÔNG dùng terminal: mọi lệnh terminal đều bị từ chối. Claude Code sẽ tự build, chạy test và soát.
- Không chạy git (commit, push, checkout, reset…). Không cài phần mềm, không chạy Unity.
- C#: một public type một file, tên file trùng tên type; `_camelCase` cho field private; method bắt đầu bằng động từ; không `using` thừa; không hàm lồng trong hàm; không code chết.
- Code Unity dùng `GameUp.Core.GULogger` thay `UnityEngine.Debug`. Code `Assets/_MainProject/Scripts/Shared` là C# thuần, không dùng UnityEngine.
- Không hard-code số có trong `docs/gdd/data/*.csv`. Tỉ lệ là số nguyên 1/100 % (2500 = 25 %). Tiền, tu vi dùng `long`.
- Chú thích và chữ hiển thị bằng tiếng Việt.
- Không tự chạy build/test; tự soát kỹ để code biên dịch được (đúng namespace, đúng tên member trong file nguồn).
- Xong thì in báo cáo ngắn: file đã đổi, việc đã làm, điều chưa chắc.
