# Tán Tu · Bên Lề Thiên Đạo

**Bàn giao 18/12/2026** · Nhánh `main` gồm PRD-00B, [Sơn Môn](ArtLab/README.md) ([clip 30 giây](ArtLab/SonMon/QA/GioiThieu.mp4)) và Gió núi. [Tiến độ và việc tiếp theo](docs/TIEN_DO.md) · [Video 96 giây](ArtLab/BreezeQA/GioNui.mp4) · [Toàn cảnh](ArtLab/BreezeQA/Overview.png)

## Nhận trên máy mới

Cần Git và Git LFS. Trong thư mục cha chưa có thư mục TanTu2D, chạy

```powershell
git lfs install
git clone --branch main https://github.com/dug998/TanTu2D.git TanTu2D
cd TanTu2D
git lfs pull
git status --short --branch
git lfs fsck
```

Nếu đã có bản clone, kiểm tra nhánh và thay đổi cục bộ trước khi đồng bộ. Trên đúng nhánh sạch có upstream, dùng `git pull --ff-only` rồi `git lfs pull`. GitHub Download ZIP có thể chỉ chứa con trỏ LFS. Mở thư mục repo trong trợ lý và gõ **Nhận bàn giao tiến độ**.

## Chơi hoặc làm tiếp

- **Chơi trên Windows x64** · Mở [Sơn Môn](ArtLab/SonMon.cmd) hoặc bản trước [ArtLab/LangGioNui.cmd](ArtLab/LangGioNui.cmd). Demo ngoại tuyến, không cần tài khoản, Unity Editor, server hoặc MySQL.
- **Chỉnh sửa demo** · Thêm bản sao [Sơn Môn](ArtLab/SonMon/Lab) hoặc [Gió núi](ArtLab/BreezeLab) vào Unity Hub với Unity 6000.3.21f1, mở `Assets/Village.unity` và nhấn Play. [Hướng dẫn build và kiểm chứng](ArtLab/README.md).
- **Dự án chính** · Unity ở gốc repo, .NET 8 ở `server/`. Demo chạy độc lập, chưa ghép vào client online. PRD-00B chờ quyết định G3. Việc nhận bàn giao không yêu cầu chạy SQL hay test tích hợp.
- **Studio Runner** · [PR #6](https://github.com/dug998/TanTu2D/pull/6) trên nhánh riêng. [Bằng chứng, cách dừng và các giới hạn](https://github.com/dug998/TanTu2D/issues/5#issuecomment-7790507021). Không tự bật lịch trên máy nhận.
