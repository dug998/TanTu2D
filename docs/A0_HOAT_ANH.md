# A0 – Bảng hoạt ảnh nhân vật (`anim_nv.json`)

Dữ liệu nguồn: `Assets/_MainProject/Resources/Rig/anim_nv.json` (12 fps, định dạng §6 trong `docs/A0_KY_THUAT.md`).

## Quy ước hệ trục áp dụng
- Nhân vật nhìn **sang phải (+x)**; góc xoay **dương = ngược chiều kim đồng hồ** (CCW), `y` dương = lên trên.
- Xương thân đi lên (`goc → hong → nguc → dau`): góc **âm** = nghiêng về trước, góc **dương** = ngửa ra sau.
- Xương chi buông xuống (`vai_*`, `khuyu_*`, `dui_*`): góc **dương** = vung về trước/lên trên, góc **âm** = kéo ra sau.
- Giới hạn biên độ tay (`vai_*`, `khuyu_*`): mọi khóa đều thỏa `|góc| ≤ 60°` (cao nhất 58° ở `attack` / `cast`).
- Không đặt kênh cho xương lò xo (`toc_sau_1`, `vat_truoc_1`, `vat_sau_1`) để `SpringBone` tự xử lý.

## Danh sách 8 clip

| Clip | Số khung | Lặp | Ý đồ động tác | Khung đỉnh | Sự kiện |
| --- | :---: | :---: | --- | :---: | --- |
| `idle` | 12 | Có | Đứng thở đều: nâng `nguc` +1 px, đầu gật nhẹ -2°, hai tay khẽ nhúc nhích theo nhịp thở, chân giữ yên trên đất. | Khung 6 (hít sâu nhất) | — |
| `run` | 8 | Có | Chạy nghiêng thân trước (`nguc` -7° đến -5°), `goc` nhún 2 px hai lần mỗi vòng (k=2, 6), hai chân `dui_P`/`dui_T` đánh ngược pha ±28°, hai tay đánh ngược pha với chân cùng bên (có bù góc chữ A) và co khuỷu về trước. | Khung 0 & 4 (sải chân tối đa); khung 2 & 6 (đỉnh nhún +2 px) | — |
| `attack` | 6 | Không | Lấy đà vặn thân ngửa nhẹ và kéo tay P ra sau (`vai_P` -58°, k=0–2); chém mạnh xuống trước ở k=3 (`vai_P` +56°, thân lao trước, bước rộng chân); giữ 1 khung (k=4, hạ nhẹ cổ/khuỷu theo quán tính); thu về tư thế chuẩn ở k=6. | Khung 3 (chém trúng) | `k=3`: `trung` |
| `cast` | 8 | Không | Tụ lực thu hai tay gần ngực và hạ nhẹ trọng tâm (k=0–2); đẩy mạnh cả hai tay ra trước đồng thời nhấc nhẹ thân +1 px ở k=4 để phóng pháp quyết; giữ ngắn ở k=5 rồi thu về tư thế chuẩn ở k=8. | Khung 4 (phóng chiêu) | `k=4`: `phong` |
| `hurt` | 4 | Không | Giật lùi do trúng đòn: `goc` lùi -3 px, thân và đầu ngửa ra sau (`hong` +6°, `nguc` +16°, `dau` +14°), hai tay bung phản xạ ở k=1 rồi hồi về k=4. | Khung 1 (ngửa tối đa) | — |
| `die` | 8 | Không | Ngã ngửa ra sau: `goc` xoay dần tới +82° (chạm đất k=6) rồi ổn định ở +80°, đồng thời hạ `y` -6 px và lùi `x` -6 px; tay chân buông lỏng và giữ nguyên tư thế cuối từ k=7–8. | Khung 6 (chạm đất); khung 7–8 (giữ tư thế nằm) | — |
| `meditate` | 16 | Có | Ngồi khoanh chân thiền định: hạ `goc` y = -14 px, xoay `dui_T` +84° và `dui_P` -84° để hai chân xếp chéo dưới hông; hai tay khép nhẹ đặt lên gối; thở chậm ±1 px ở `nguc` (k=8). | Khung 8 (đỉnh nhịp thở +1 px) | — |
| `ride` | 8 | Có | Ngồi trên lưng tọa kỵ: hạ `goc` y = -10 px, hai chân buông hướng trước (`dui_P` ~70°, `dui_T` ~66° tạo độ lệch chiều sâu), hai tay đưa trước giữ dây cương, `goc` nhún +1 px theo nhịp 8 khung. | Khung 4 (đỉnh nhún -9 px) | — |
