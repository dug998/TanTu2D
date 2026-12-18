**Các điểm có thể làm OFF/ON lệch nhau ngoài chủ đích:**

1. **`Stage` không reset `cam` và `velocity`.** Frame i=0 nhận camera từ lúc khởi động, còn i=192 nhận camera từ cuối lượt trước. Vì vậy đầu section 0 lệch dù cùng tick. Nên snap `cam=hero` và đặt `velocity=0` ngay trong `Stage`.
2. **Nhãn `F6 ON/OFF` luôn khác pixel.** Khi diff ảnh cần che vùng `527,16,226,33`.
3. **`time` phải tăng tất định.** Nếu `Update` thường vẫn gọi `Drive(Time.deltaTime)` trong lúc chạy Proof thì `time` lệch giữa hai lượt. Cần chặn `Update` khi đang chạy Proof.
4. **`Pool`/`Ripple` không kiểm `life`.** Nếu `Paint` gọi `Pool` không có cổng `life` thì OFF vẫn có gợn nước. Phần code gửi không có `Paint` nên chưa xác nhận được.
5. **`Dummy` giả định `recovery` khởi điểm đúng `.84`.** Nếu `Strike` đặt giá trị khác thì pha lắc sai.
