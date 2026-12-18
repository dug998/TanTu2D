**Review nhập liệu (đọc code, chưa chạy)**

1. **Lỗi chính:** `ActionAt` không chặn chạm vào khung gợi ý (16,55,334,38) và khung hội thoại (369,531,542,82). Chạm vào đó sẽ gọi `Route`, nên test `hint` và `dialogueBody` có thể fail.
2. Khi bản đồ đang mở, nhấn Esc thoát game luôn thay vì đóng bản đồ.
3. Khi bản đồ đang mở, `Strike` vẫn đặt `swipe`.
4. Chưa tạo thư mục `QA` trước khi ghi file. Nên gọi `Directory.CreateDirectory`.
5. `Proof` chỉ ghi CSV, không trả mã lỗi khi test fail. Trong Editor, `Application.Quit` cũng không có tác dụng.
6. Test `leave` chạy 90 frame nhưng không kiểm tra nhân vật đã tới đích.
