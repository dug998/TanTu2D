# Làng tân thủ · Gió núi

Mở `LangGioNui.cmd` để chơi ở 1280 × 720. Giữ nguyên cả thư mục `Breeze/`. Nếu máy chỉ có những tệp vài trăm byte, chạy `git lfs pull` ở gốc repo. Kiểm tra tệp bản Windows từ PowerShell ở gốc repo bằng `& .\ArtLab\Check-Breeze.ps1`.

Đi từ lối vào lên chợ, rẽ phải qua cầu đá, lên thang bên phải hiệu thuốc rồi rẽ trái tới cối nước. WASD, phím mũi tên hoặc nhấp trái để di chuyển. F1–F3 hoặc con lăn đổi tầm nhìn, H mở hướng dẫn, R về đầu làng, Esc thoát.

| Mục tiêu | Tệp |
| --- | --- |
| Chỉnh bố cục, vật thể, nền và vùng chặn | [BreezeArt](BreezeArt) và [breeze_ground.py](Scripts/breeze_ground.py) |
| Kiểm tra cách dựng cảnh, chuyển động môi trường | [Village.cs](BreezeLab/Assets/Village.cs) và [VillageNature.cs](BreezeLab/Assets/VillageNature.cs) |
| Đối chiếu chuyển động và camera đang giữ nguyên | [VillageNav.cs](BreezeLab/Assets/VillageNav.cs) |
| So sánh với bản bàn giao | [Lối vào](BreezeQA/Entry.png), [chợ](BreezeQA/Market.png), [cầu](BreezeQA/Bridge.png), [cối nước](BreezeQA/Wheel.png), [video](BreezeQA/GioNui.mp4) |

## Dựng lại

Mở Unity 6000.3.21f1 ở `ArtLab/BreezeLab`. Có sẵn scene `Assets/Village.unity`, tài nguyên trong `Assets/Resources` và hai tệp cấu hình Packages. Không cần chạy bộ sinh địa hình để mở bản bàn giao. Khi chủ động tái tạo địa hình, chạy `python ArtLab/Scripts/breeze_ground.py` với Pillow và NumPy ở gốc repo. Lệnh này ghi lại ảnh, bảng vị trí, mặt nạ và dữ liệu va chạm. Kiểm tra diff sau khi chạy.

Để thử build trên Windows, cài module Windows Build Support (Mono) và chạy từ gốc repo. Ví dụ sau tạo bản sao tạm riêng vì [LabBuild.Make](BreezeLab/Assets/Editor/LabBuild.cs) dựng lại scene và ghi ra thư mục Breeze kế bên dự án. Thay đường dẫn Unity bằng đường dẫn trên máy nhận.

```powershell
$unity = 'D:\Unity\Vervion\6000.3.21f1\Editor\Unity.exe'
$test = Join-Path (Resolve-Path ArtLab) ('tmp/check-' + [guid]::NewGuid().ToString('N'))
$lab = New-Item -ItemType Directory -Path "$test/BreezeLab" -Force
Copy-Item ArtLab/BreezeLab/Assets,ArtLab/BreezeLab/Packages,ArtLab/BreezeLab/ProjectSettings -Destination $lab.FullName -Recurse
& $unity -batchmode -quit -nographics -projectPath $lab.FullName -buildTarget Win64 -executeMethod LabBuild.Make -logFile "$test/editor.txt" | Out-Null
if ($LASTEXITCODE) { throw 'Unity build failed' }
& "$test/Breeze/TanTu.exe" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -villageqa -logFile "$test/player.txt" | Out-Null
if ($LASTEXITCODE) { throw 'Player QA failed' }
Get-Content "$test/BreezeQA/proof.txt"
```

Đối chiếu [kết quả gốc](BreezeQA/proof.txt). Cần 14 chặng PASS, 10.000 đích hợp lệ với noPath và missed đều bằng 0, camera đứng yên và vách đá không dịch chuyển. Thời gian khung hình phụ thuộc chế độ cửa sổ và thiết bị. Bài tự động không thay cho chơi thử trực tiếp. Không chạy cờ QA trên bản Windows trong Git vì cờ này ghi lại ảnh và bằng chứng.

## Giới hạn

Đây là bản thử mỹ thuật ngoại tuyến, chưa nghiệm thu, chưa kiểm thử điện thoại. NPC còn ít tư thế. Cần đánh giá thêm bố cục, màu cỏ và độ nổi của nhân vật. Nguồn hình là các bộ ảnh tạo cho Art Lab và nhân vật từ bản Motion. Bộ tham chiếu của Studio không đi kèm. Quyền sử dụng tài sản trong sản phẩm vẫn đang rà soát. Không suy ra quyền phát hành thương mại từ bản bàn giao.
