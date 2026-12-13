# Kinh tế giao lưu – Tán Tu (chốt studio sau G5)

> Studio · 12/12/2026 11:45 · Lấp chỗ hổng H1–H3 của cây gốc sản phẩm. Nguồn: G5 (`nguon/gemini-G5-kinh-te-giao-luu.md`) + GDD file 04, 05, 09, 15, 45 + sổ Q14, Q37, Q38, Q47, Q52.
> Định hướng khách hàng (Q52): game **hướng tới giao lưu, trao đổi, tích trữ**. Nguyên tắc studio: **thứ người chơi làm ra thì bán được; thứ nhận miễn phí hàng loạt thì khóa** (chặn acc phụ).

## 0. Đối chiếu G5 – nhận / sửa / bỏ

| Ý của G5 | Studio | Lý do |
| --- | --- | --- |
| Tách tiền khóa / không khóa | **Nhận** – GDD đã có (LT/LT khóa, LN/LN khóa, file 05 §1) | — |
| Nguyên liệu thô, đan, phù, đồ chưa mặc giao dịch được | **Nhận** | Nền của chợ |
| Đồ có hạn: giao dịch khi còn dạng **hộp chưa mở**, mở ra thì khóa | **Nhận** – sửa luật file 04 §1.2 (hiện cấm giao dịch mọi đồ có hạn) | Đúng Q52, chống lừa đồ sắp hết hạn |
| Thành phẩm sự kiện đua top khóa, nguyên liệu thô bán được; ân hạn 3 ngày | **Nhận**; giữ luật file 15 đổi phần thừa sang LT khóa tỉ lệ thấp sau ân hạn | Người chơi không thấy mất trắng |
| Túi / nhẫn trữ vật: giao dịch khi chưa dùng | **Nhận** | Lấp H3 |
| **Thiên Nghịch Châu làm kho cá nhân** | **Bỏ** | Trái luật: hạt châu là vật của nhân vật chính, người chơi không sở hữu (concept 1 mục 2.7, Q51). Thay bằng **kho Động phủ** |
| Gọi tiền nạp là "Tiên Ngọc" | **Sửa tên** | Tiền nạp trong GDD là **Linh Ngọc**; **Tiên Ngọc** là tài nguyên khan hiếm in-game từ Hóa Thần (goc-buoc-2 §2.5) |
| Thanh Thể Lực để chặn bot | **Sửa nhẹ** | Không thêm thanh mới (G1 chê quá nhiều hệ). Dùng **trần đồ không khóa / ngày / tài khoản**, vượt trần thì rơi đồ khóa – cùng tác dụng, ít UI |
| Khóa giao dịch tài khoản dưới một cảnh giới | **Nhận: từ Trúc Cơ mới giao dịch** | Chặn acc phụ farm quà tân thủ; người chơi chuẩn tới Trúc Cơ ngày 3–5 |
| Bán **lệnh bài Linh Ngọc** trên chợ lấy linh thạch, thuế | **Nhận có điều kiện** | Hút chợ đen về chợ chính; lệnh bài khóa 7 ngày sau khi mua (chống hoàn tiền), thuế 10% |
| Đồ đã mặc: khóa; bán lại phải dùng Phù Giải Phong | **Nhận** | Giữ giá trị, tạo chỗ tiêu |
| 5 chuỗi nguyên liệu chéo | **Nhận 3 cho bản đầu**, 2 để sau | Q36 chỉ 2 nghề; bỏ nghề khai khoáng/câu cá riêng – thu thập ở map thay cho nghề |

## 1. Bảng cờ giao dịch (H1)

| Loại vật phẩm | Cờ | Điều kiện |
| --- | --- | --- |
| Linh thạch (LT) | Giao dịch | Qua chợ thuế 5%; giao dịch tay đôi có trần/ngày |
| LT khóa | Khóa | Dùng nâng cấp, mua NPC |
| Linh Ngọc (nạp) | Khóa | Chỉ chuyển qua **lệnh bài Linh Ngọc** |
| Lệnh bài Linh Ngọc | Có điều kiện | Khóa 7 ngày sau khi mua; bán trên chợ thuế 10% |
| LN khóa, Cống hiến | Khóa | — |
| Tiên Ngọc (Hóa Thần+) | Giao dịch | Tài nguyên khan hiếm, chỉ qua chợ |
| Nguyên liệu thô (linh thảo, khoáng, yêu đan, thú hồn, nguyên liệu sự kiện) | Giao dịch | Trong trần đồ không khóa/ngày |
| Đan dược, phù lục do người chơi làm | Giao dịch | — |
| Đan, phù mua NPC | Khóa | Tránh mua đi bán lại vô hạn |
| Trang bị, pháp bảo **chưa mặc / chưa nhận chủ** | Giao dịch | — |
| Trang bị, pháp bảo **đã mặc / đã nhận chủ** | Có điều kiện | Khóa; dùng **Phù Giải Phong** (LN hoặc LT phí cao) để bán lại; cấp cường hóa giữ nguyên |
| Dòng hiếm rơi từ quái thường (Q50) | Giao dịch | Hiện rõ chỉ số trên chợ |
| Đồ có hạn (thời trang, tọa kỵ 7/30 ngày) | Có điều kiện | Dạng **hộp chưa mở**: giao dịch; mở ra: khóa |
| Thời trang, tọa kỵ vĩnh viễn từ shop | Khóa | Giữ giá trị nạp |
| Thời trang, tọa kỵ vĩnh viễn từ sự kiện hiếm / boss | Có điều kiện | Dạng hộp chưa mở |
| Túi trữ vật, nhẫn trữ vật | Có điều kiện | Chưa dùng: giao dịch; đã dùng: khóa vào nhân vật |
| Thành phẩm sự kiện tính điểm top | Khóa | Chặn dồn acc phụ |
| Quà tân thủ, đăng nhập, bồi thường, mốc | Khóa | Chặn acc phụ |
| Đồ rơi khi bị PK | Khóa với người nhặt | Q38, chặn chuyển đồ tiền thật |

**Luật chung:**
- Tài khoản **dưới Trúc Cơ không giao dịch** (cả chợ và tay đôi), chỉ bán NPC.
- **Trần đồ không khóa / ngày / tài khoản** theo cảnh giới; vượt trần thì đồ rơi ở dạng khóa. Trần đặt sau mô phỏng kinh tế.
- Giao dịch tay đôi: 2 bước xác nhận, đếm 3 giây mỗi khi bên nào đổi món, viền đỏ cho đồ có hạn hoặc chưa giám định (Q47).

## 2. Nguyên liệu chéo bản đầu (H2)

| Chuỗi | A (nguồn 1) | B (nguồn 2) | C (nguồn 3) | Ai cần ai |
| --- | --- | --- | --- | --- |
| **Đan đột phá** (Trúc Cơ Đan, Kết Kim Đan…) | Linh thảo trăm năm – chỉ ở **vùng PK tự do / cấm địa** | Yêu đan – **boss thế giới, phó bản tổ đội** | Luyện bởi **nghề Luyện Đan** (tỉ lệ theo cấp nghề) | Người PK ↔ người PvE ↔ luyện đan sư |
| **Pháp bảo bản mệnh** | Khoáng (huyền thiết, tinh kim) – **điểm thu thập ở map an toàn** | Thú hồn, tinh huyết – **quái tinh anh map nguy hiểm** | Hỏa chủng – **shop LN hoặc đổi sự kiện**; luyện bởi **nghề Luyện Khí** | Người cày ↔ người đi map khó ↔ người nạp ↔ luyện khí sư |
| **Sự kiện tế lễ** (kiểu làm bánh NSO, đổi chủ đề theo mùa) | Nguyên liệu thường – quái mọi map | Nguyên liệu quý – quái tinh anh, phó bản | Lệnh bài tế lễ – shop LN hoặc thưởng nhiệm vụ ngày (có giới hạn) | Dân cày bán A, B cho người đua top |

Để sau bản đầu: phù lục PK (cần thêm nguồn), nhẫn trữ vật cao cấp có trận bàn.

**Tỉ lệ rơi lệch có chủ ý:** trong mỗi chuỗi, một nguyên liệu rơi nhiều, một nguyên liệu rơi ít → người thừa bán, người thiếu mua (bài học sự kiện NSO).

## 3. Vật chứa và kho (H3)

| Vật chứa | Mở thêm | Nguồn | Cờ |
| --- | --- | --- | --- |
| Túi trữ vật hạ phẩm | +5 ô hành trang | Rơi boss, quái tinh anh | Có điều kiện (chưa dùng thì bán được) |
| Túi trữ vật trung / thượng phẩm | +6 / +8 ô | Nghề Luyện Khí; shop LN (thay "Càn Khôn Đại" ở file 05) | Có điều kiện |
| Nhẫn trữ vật | +10 ô, từ ô 60 trở lên | Không gian thạch (map cao) + luyện khí | Có điều kiện |
| Kho Động phủ | Kho cá nhân, không rơi khi PK | Mở theo cảnh giới; mở rộng bằng **Trữ Vật Trận** (luyện khí hoặc shop) | Trữ Vật Trận chưa dùng: bán được |
| Kho gia tộc | Kho chung | Đã có (file 09 §1.7) | — |

Trần ô giữ như file 05 (120 hành trang, 150 kho).

## 4. Rủi ro

1. **Mở nhiều giao dịch → tiền thật ngoài game:** giảm bằng lệnh bài Linh Ngọc chính thức, giới hạn Trúc Cơ, trần đồ không khóa, máy chủ quyết định, log bất thường (Q37). Không chặn được hết; đo bằng giá LT trên chợ đen.
2. **Trần đồ không khóa đặt sai:** thấp quá thì dân cày không có gì bán; cao quá thì bot lạm phát. Phải chạy mô phỏng kinh tế 30 ngày (file 41) trước khi chốt số.

## 5. Áp vào GDD (v11)

| File | Việc |
| --- | --- |
| 04 §1.2 | Sửa luật đồ có hạn: hộp chưa mở giao dịch được |
| 04 | Thêm cờ `giao_dich` 3 giá trị (GD / KHOA / DIEU_KIEN) + `dieu_kien` cho mọi vật phẩm; Phù Giải Phong |
| 05 §1, §3.5, §4–5 | Lệnh bài Linh Ngọc; túi/nhẫn trữ vật thay Càn Khôn Đại; giới hạn Trúc Cơ; thuế 5% / 10% |
| 15, 45 | Nguyên liệu thô giao dịch được; thành phẩm top khóa; ân hạn 3 ngày; chuỗi tế lễ |
| 18 | 2 nghề nhận công thức chuỗi đan đột phá và pháp bảo bản mệnh |
| 16, 41 | Trần đồ không khóa/ngày; mô phỏng lại |
| validator | Luật mới: mọi vật phẩm có cờ `giao_dich`; vật phẩm nguồn "quà tân thủ/mốc" phải KHOA |
