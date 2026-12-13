# Hướng dẫn khách hàng – các lệnh cơ bản

Bạn chỉ cần mở trợ lý AI **trong thư mục `D:\Ca_Nhan\TanTu`** rồi gõ một câu dưới đây. Trợ lý nào cũng làm được (Claude Code, Gemini/Antigravity, Codex…) vì luật nằm sẵn trong repo (`AGENTS.md`, `CLAUDE.md`, `docs/TIEN_DO.md`).

## 1. Các câu gõ

| Gõ | Khi nào |
| --- | --- |
| **Làm tiếp** | Làm bước tiếp theo ghi trong `docs/TIEN_DO.md` |
| **Gửi bàn giao tiến độ** | Trước khi đổi trợ lý / đổi máy / sắp hết lượt. Trợ lý lưu tiến độ và đẩy lên GitHub |
| **Nhận bàn giao tiến độ** | Khi bắt đầu với trợ lý mới hoặc máy khác. Trợ lý lấy bản mới nhất và làm tiếp đúng chỗ |
| **Cập nhật tài liệu** | Sau khi chép file `TanTu_GDD_*.zip` mới vào thư mục dự án |
| **Cập nhật asset** | Sau khi chép zip ảnh (Gemini vẽ) vào thư mục `ref/` |
| Câu nhận xét bất kỳ ("nút khó bấm", "chạy hơi chậm"…) | Trợ lý ghi vào `docs/PHAN_HOI.md` và tự sửa |

## 2. Mở trợ lý

**Claude Code:** mở VS Code ở thư mục `D:\Ca_Nhan\TanTu`, mở khung Claude, gõ câu ở bảng trên.

**Gemini (khi Claude hết lượt):**
- Cách 1 – Antigravity IDE: File → Open Folder → `D:\Ca_Nhan\TanTu`, mở khung Agent, chọn model **Gemini 4 Neon (High)**, gõ câu ở bảng trên.
- Cách 2 – dòng lệnh: mở PowerShell rồi gõ
  ```
  cd D:\Ca_Nhan\TanTu
  agy --model gemini-4-neon-high
  ```
  rồi gõ câu ở bảng trên. Khi nó hỏi quyền chạy lệnh, cho phép các lệnh `dotnet`, `python`, `git` trong thư mục dự án.
- Xem còn bao nhiêu lượt Gemini: `agy usage`.

**Codex (ChatGPT Plus, khi Claude hết lượt):**
- Cách 1 – VS Code: mở thư mục `D:\Ca_Nhan\TanTu`, bấm biểu tượng Codex ở thanh bên trái, gõ câu ở bảng trên.
- Cách 2 – dòng lệnh: mở PowerShell rồi gõ
  ```
  cd D:\Ca_Nhan\TanTu
  codex
  ```
  rồi gõ câu ở bảng trên. Codex tự đọc `AGENTS.md`.
- Xem lượt còn lại: trong Codex gõ `/status`.

## 3. Quy trình đổi trợ lý (an toàn nhất)
1. Trợ lý đang làm: gõ **Gửi bàn giao tiến độ** (nếu nó đã hết lượt giữa chừng thì bỏ qua bước này).
2. Trợ lý mới: gõ **Nhận bàn giao tiến độ** rồi **Làm tiếp**.
3. Khi Claude quay lại: gõ **Nhận bàn giao tiến độ**. Claude sẽ soát những gì trợ lý khác đã làm (ghi trong `docs/NHAT_KY.md`) và sửa nếu cần.

## 4. Chạy game để thử
- Server: bấm đúp `server\chay_server.cmd` (tự bật MySQL).
- 2 cửa sổ game: `server\chay_2_client.cmd` (cần bản build Windows ở `D:\_build\TanTu_win`).
- Thêm 2 bot đi lại: `server\chay_bot.cmd`.
