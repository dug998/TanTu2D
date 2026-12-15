# Vương Gia Thôn · Bản thử 15/12/2026

[Toàn cảnh](Thon_ThonFull.png) · [Đường làng](Thon_Village.png) · [Giếng](Thon_Square.png) · [Suối](Thon_Stream.png) · [Đổi trang bị và thỏ](Thon_Outfit.png)

Ảnh tĩnh kiểm tra mã vẽ, ghép tờ theo tư thế nghỉ. Các mẫu đổi trang bị lần lượt là áo ban đầu, mặc áo, thêm giày và thêm đồ cầm tay. Nhân vật đứng cạnh thỏ để so tỷ lệ. Chưa mô phỏng chuyển động, tỷ lệ riêng của Tiểu Mao, hạt, nhãn và thứ tự che khuất trong Unity.

Mỗi ô vẫn rộng một đơn vị, bốn mảng chi tiết trên mỗi chiều, mỗi mảng rộng 16 pixel. Chỉ MAP_001 dùng cách ghép nền này. Các ảnh G5 bên dưới giữ làm mốc so sánh.

# M4-G5 · Ảnh xem trước ngày 15/12/2026

Ảnh tĩnh từ MapPixels và MapLayout, dựng bằng .NET ngoài Unity với kiểu màu thay thế. Ảnh mô tả địa hình, bóng, vật thể, vị trí NPC và cột cổng. Lượt dựng này chưa mô phỏng thứ tự che khuất của NPC, hướng nhìn, chữ, nền xa, độ trong của tiền cảnh, hạt, sương và chuyển động. Hai phó bản không có dòng map_gate nên dùng góc giữa map.

| Map | Toàn cảnh | Điểm nhấn đầu tiên | Cổng hoặc giữa map | LANDMARK cao ≥ 3 ô |
| --- | --- | --- | --- | ---: |
| MAP_001 | [Tổng](MAP_001_tong_G5_preview.png) | [Mốc](MAP_001_moc_G5_preview.png) | [Cổng](MAP_001_cong_G5_preview.png) | 6 |
| MAP_002 | [Tổng](MAP_002_tong_G5_preview.png) | [Mốc](MAP_002_moc_G5_preview.png) | [Cổng](MAP_002_cong_G5_preview.png) | 3 |
| MAP_003 | [Tổng](MAP_003_tong_G5_preview.png) | [Mốc](MAP_003_moc_G5_preview.png) | [Cổng](MAP_003_cong_G5_preview.png) | 15 |
| MAP_005 | [Tổng](MAP_005_tong_G5_preview.png) | [Mốc](MAP_005_moc_G5_preview.png) | [Cổng](MAP_005_cong_G5_preview.png) | 15 |
| MAP_006 | [Tổng](MAP_006_tong_G5_preview.png) | [Mốc](MAP_006_moc_G5_preview.png) | [Cổng](MAP_006_cong_G5_preview.png) | 15 |
| MAP_101 | [Tổng](MAP_101_tong_G5_preview.png) | [Mốc](MAP_101_moc_G5_preview.png) | [Cổng](MAP_101_cong_G5_preview.png) | 1 |
| MAP_102 | [Tổng](MAP_102_tong_G5_preview.png) | [Mốc](MAP_102_moc_G5_preview.png) | [Cổng](MAP_102_cong_G5_preview.png) | 1 |
| MAP_103 | [Tổng](MAP_103_tong_G5_preview.png) | [Mốc](MAP_103_moc_G5_preview.png) | [Cổng](MAP_103_cong_G5_preview.png) | 2 |
| MAP_104 | [Tổng](MAP_104_tong_G5_preview.png) | [Mốc](MAP_104_moc_G5_preview.png) | [Cổng](MAP_104_cong_G5_preview.png) | 4 |
| MAP_201 | [Tổng](MAP_201_tong_G5_preview.png) | [Mốc](MAP_201_moc_G5_preview.png) | [Cổng](MAP_201_cong_G5_preview.png) | 0 |
| MAP_903 | [Tổng](MAP_903_tong_G5_preview.png) | [Mốc](MAP_903_moc_G5_preview.png) | [Giữa](MAP_903_giua_G5_preview.png) | 2 |
| MAP_910 | [Tổng](MAP_910_tong_G5_preview.png) | [Mốc](MAP_910_moc_G5_preview.png) | [Giữa](MAP_910_giua_G5_preview.png) | 1 |

## Đối chiếu thiết kế

M3 yêu cầu ba điểm nhấn cao từ ba ô. MAP_101, 102, 103, 201, 903 và 910 thiếu theo cách đếm riêng LANDMARK. G1 kiểm cả NEN_XA và có ngưỡng riêng cho phó bản. Cần duyệt góc từ cổng và chiều cao ảnh thật trước khi đổi bố cục. M5 cần kiểm số lần uốn của đường. Sáu bản đồ có NEN_XA riêng, các map còn lại chỉ có trời chuyển sắc phía sau địa hình.

## Kiểm thử

Gemini đề xuất sáu tình huống. Dùng thông số của G5 khi kiểm tra.

1. Đổi trục theo H − 1 − y. Đã đối chiếu 24.688 ô với lưới va chạm, thử Slide từ tâm từng ô đi được với bước (4, −3). Đã kiểm tra 4 biến thể khác nhau cho từng loại ô và tầng xuất hiện.
2. Trong Unity, đứng ở y = 4,2 trước chân vật y = 4,5. Thứ tự vẽ phải là −420 và −450.
3. Đi sau tán CAO và quay lại. Alpha từ 1 về 0,5 trong 0,15 giây rồi hồi về 1. Mặt nạ MAP_103 đã kiểm tra alpha tại 0, 6, 7 ô lần lượt là 0, 117, 235 trên 255.
4. Camera dịch phải 10 ô. Nền xa dịch trái 2 ô trên màn hình, tiền cảnh dịch trái 11,5 ô. Kiểm rung sát biên.
5. Nước đổi sắc mỗi 0,5 giây. Dùng Unity Profiler đo cấp phát mỗi khung hình và FPS trong 30 giây.
6. Đã đọc xen kẽ MAP_001 và MAP_101 50 lần, kiểm đích và khả năng đứng tại cổng. Cần đổi map thực trong Unity để kiểm tra bộ nhớ và đối tượng còn sót.
