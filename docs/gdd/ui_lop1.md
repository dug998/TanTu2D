# Giao diện lớp 1 – Tán Tu: Bên Lề Thiên Đạo (13/12/2026)

> **Bổ sung cho file 11.** File 11 có danh sách màn hình và chức năng; file này thêm phần **nhìn và cảm giác** cho các màn lớp 1. Mockup xem được nằm ở artifact Design "Tán Tu – UI lớp 1".
> **Màn hình:** ngang, **khung thiết kế 1280×720**, vùng an toàn trái / phải 44 px, đáy 20 px (Q102). Số đo trong file này đều theo khung đó.
> **Bảng màu, font:** theo file 22 §1.3.

## 1. Hướng thị giác: "ngọc giản trên đá"

| Thành phần | Quy cách |
| --- | --- |
| Khung | (Bảng màu UI 45 màu: file 22 §1.3) Đá xanh xám tối `#2E3A36` mờ 92%; viền vàng đồng `#B8902A` 2 px; 4 góc có hoa văn mây cuộn (sprite 24×24, lặp ở mọi khung) |
| Tiêu đề khung | Treo trên **thẻ ngọc giản** (dải tre vàng nhạt `#F2EBD9`, chữ `#2B2523`, font serif) đè lên mép trên khung 50% |
| Nút chính | Phiến đồng `#6B5A2A`, viền `#E8C547`, chữ `#FFF2B3`. Nhấn thì lún 4 px, sáng viền 120 ms |
| Ô vật phẩm | 80×80 (≥ 64), nền tối `#1B1B24`, viền theo phẩm. **Phẩm cao (Hoàn Mỹ):** viền vàng có 1 điểm sáng chạy vòng quanh (2 giây / vòng) |
| Thanh máu / pháp lực | Ống ngọc: viền đồng, lõi màu, vạch sáng chạy khi hồi. Mất máu thì phần mất **giữ màu trắng 300 ms rồi tụt** (thấy được cú đánh to) |
| Chuyển động | Khung mở: trượt 24 px + hiện dần 160 ms. Đóng: 120 ms. Không có hiệu ứng nào chặn thao tác quá 200 ms |
| Âm thanh UI | Có tiếng chạm, mở khung, nhận đồ, lên cấp (file 22 §3.3). Lớp 1 dùng âm tạm nhưng **phải có** |

## 2. Các màn lớp 1 (12 màn)

| # | Mã | Màn | Điểm "đã mắt" bắt buộc |
| --- | --- | --- | --- |
| 1 | `UI_LOGIN` | Đăng nhập + chọn máy chủ | Nền là cảnh Vương Gia Thôn chuyển động chậm (parallax 3 lớp), logo hiện bằng nét bút lông |
| 2 | `UI_TAONHANVAT` | Tạo nhân vật | Nhân vật đứng / chạy / vung tay xem trước; 6 màu tóc; tên kiểm trùng ngay khi gõ |
| 3 | `UI_HUD` | Màn chơi | Bố cục HUD v3 (§7, thay file 11 §2). **Lớp 1 ẩn:** Gia tộc, Nạp, Trân Bảo, Sự kiện (Q99, file 07 §3b.1). Nút hiện dần theo mốc mở |
| 4 | `UI_CHONPHAI` | Bàn tuyển đệ tử (3 phái) | 3 thẻ dọc như cờ tông; chạm thẻ thì nhân vật mẫu **diễn chiêu đặc trưng** + 3 dòng (vai trò, độ khó, lối đánh) |
| 5 | `UI_NHANVAT` | Nhân vật | Hình nhân vật giữa, 10 ô đồ quanh; lực chiến **nhảy số** khi đổi đồ |
| 6 | `UI_TUI` | Túi | Lưới 6 cột; đồ mới có chấm sáng; nhặt đồ hiếm thì icon bay từ màn chơi vào nút Túi |
| 7 | `UI_KYNANG` | Kỹ năng | Ô chiêu lớn, xem trước VFX lặp ở khung phải; kéo vào ô phím tắt |
| 8 | `UI_NHIEMVU` + `UI_HOITHOAI` | Nhiệm vụ, hội thoại | Chân dung NPC nửa người, chữ chạy theo từng chữ (chạm để hiện hết) |
| 9 | `UI_CUONGHOA` | Cường hóa | Đồ đặt giữa lò; thành công thì **sáng bùng + rung nhẹ**; thất bại thì khói xám + tiếng xèo. Từ +8 vũ khí phát sáng ngay trên nhân vật |
| 10 | `UI_DOKIEP` + `UI_HUD_THIENKIEP` | Chuẩn bị độ kiếp, trong kiếp | Mây đen tụ dần; mỗi đợt sét lớn hơn; **4 thẻ** chọn trong 5 giây; qua kiếp thì ánh vàng từ trời rọi xuống, chữ "TRÚC CƠ" bằng nét bút lông |
| 11 | `UI_DOI` + `UI_GHEPDOI` | Tổ đội, ghép đội Linh Huyệt | Khung 5 người bên trái HUD; ghép đội có vòng đếm và "Đã tìm thấy 3/5" |
| 12 | `UI_CHAT` | Chat (Thế giới, Tông, Đội, Riêng) | Kênh Tông có màu phái; tin hệ thống (đồ hiếm, qua kiếp) nổi bật trên kênh Thế giới |

## 3. Khoảnh khắc "lên tay" phải có trong lớp 1

| Khoảnh khắc | Phản hồi |
| --- | --- |
| Lên tầng | Cột sáng từ chân, chữ "Ngưng Khí · Tầng 4" giữa màn 1,2 giây, âm chuông |
| Nhặt đồ phẩm cao | Cột sáng màu phẩm trên đồ rơi (thấy từ xa); nhặt thì chậm thời gian 80 ms + tiếng ngân |
| Đồ Hoàn Mỹ | Thông báo toàn kênh Thế giới (lớp 1 có máy chủ – Q101) |
| Mở tính năng | Icon bay vào HUD (`UC_MOKHOA`) |
| Nhận tọa kỵ đầu | Cảnh ngắn 2 giây: con lừa chạy tới, nhân vật nhảy lên |
| Qua kiếp | Như dòng 10 ở trên. Cả kênh Tông được thông báo |

## 4. Phản hồi chiến đấu trên UI

Bổ sung file 22 §2b:

- **Số bay:** đánh thường trắng, chí mạng vàng to ×1,5 và nảy, chiêu theo màu hệ (Kim / Hỏa / Thủy), nhận sát thương màu đỏ.
- Gộp số khi > 6 số trong 0,5 giây.
- **Ô chiêu:**
  - vòng quét hồi chiêu;
  - 0,3 giây trước khi hồi xong thì viền lóe;
  - bấm lúc chưa hồi thì ô rung nhẹ (không hiện chữ lỗi).
- **Thanh máu quái** hiện trên đầu khi bị đánh. Boss có thanh lớn trên cùng màn hình, kèm tên và pha.

## 5. Tiêu chí xong

1. 12 màn có đủ trạng thái: rỗng, đầy, lỗi, đang tải.
2. Mọi nút đạt số đo §7 (HUD) và `phan_tich_ui_ux_lop1.md` §9 (màn chức năng): nút nhỏ nhất 64 px ở khung 1280×720.
3. Font hiện đúng "ĐỘ KIẾP", "Ngũ Hành Viên Mãn".
4. Quay video 60 giây chơi tân thủ: người xem không chơi game vẫn hiểu đang làm gì.

## 6. Thông báo trên màn chơi (quy ước chung của dòng game, studio chọn – `phan_tich_ui_ux_lop1.md` §8)

Các dạng dưới là quy ước chung của dòng game, studio tự chọn và tự đặt số. **Không lấy canvas UI cũ làm nguồn** (bản tạm dựng từ NSO, Q102). Màu theo §1.

| # | Dạng | Vị trí | Hành vi |
| --- | --- | --- | --- |
| ① | **Dải chữ chạy trên** | Sát mép trên, cao 30 px, nền tối mờ 55% | Trượt vào từ phải, đứng 2,7 giây (tin hệ thống 5 giây), chạy sang trái. Hàng đợi 11 tin; tin trùng 8 ký tự đầu thì gộp. Màu: vàng = hệ thống / boss, kem = kênh Thế giới |
| ② | **Dải chữ chạy dưới** | Giữa dưới, trên hàng nút, rộng 760 px | Như ① nhưng đứng 0,7 giây. Vàng = nhận đồ, đỏ = lỗi (túi đầy…), trắng = thường. Ẩn khi đang mở hộp thoại; không đè vùng nút cảm ứng |
| ③ | **Khung tên map** | Giữa trên | Hiện 5 giây khi vào map rồi ẩn: tên map + dòng nhỏ "Khu an toàn" / "Khu PK". **Nằm dưới cửa sổ** MENU / NPC (phương án C khách hàng chốt 26/11). Có kiểu "đang tải" với vòng quay |
| ⑨ | **Bong bóng lời thoại NPC** | Trên đầu NPC | Trồi lên 0,2 giây, mỗi NPC 1 bong bóng, tự mờ sau 4 giây |
| ⑩ | **Chữ nổi** | Trên đầu nhân vật | Theo §4 (số bay) và file 22 §2b.2 |
| ⑪ | **Hiệu ứng hình thay chữ** | Quanh nhân vật | Hồi máu: vòng sáng xanh lá thay cho chữ khi hồi nhỏ |
| ⑫ | **Menu hàng ô** | Đáy màn khi nói chuyện với NPC | Lớp 1 dùng nút trong khung hội thoại (như dự án đang làm); hàng ô để dự phòng |

**Ưu tiên khi nhiều thông báo cùng lúc:** cảnh báo boss > độ kiếp > đồ hiếm > nhiệm vụ > chat. Thông báo kênh Thế giới về đồ Hoàn Mỹ / qua kiếp (§3) đi vào dải ①.

**Các màn chức năng khác** (Túi, Trang bị, Kỹ năng, Cảnh giới, Shop, Lò rèn…): Claude Code dựng theo danh sách file 11 + luật `phan_tich_ui_ux_lop1.md` §9 + khung §1. **Không** dùng canvas UI cũ làm tham chiếu (Q102).

## 7. HUD màn chơi v3 (13/12, Q102 – thay bố cục file 11 §2)

Lý do và số đo: `phan_tich_ui_ux_lop1.md`. **Không dùng canvas UI cũ làm tham chiếu**, vì canvas đó dựng tạm từ NSO.

Bảng tọa độ chốt ở `phan_tich_ui_ux_lop1.md` §6. Mẫu: artboard "HUD – màn chơi (v3)" trong Design.

Luật bắt buộc:
- Nút đánh Ø ≥ 120. Ô chiêu Ø ≥ 84, **xếp vòng cung quanh nút đánh**. Nút dùng thỉnh thoảng Ø ≥ 72, nút ngoài lúc đánh Ø ≥ 64. Khoảng cách giữa 2 vùng chạm ≥ 12 px.
- Mọi nút dùng khi đánh nằm trong bán kính 400 px quanh điểm (1230, 700).
- Vùng an toàn: trái / phải 44 px, đáy 20 px. Không đặt nút trong vùng này.
- Thanh tu vi có % luôn hiện ở khung bản thân.
- Có khung mục tiêu trên giữa khi đang chọn mục tiêu.
- Chức năng gom vào MENU, không có hàng nút ở đáy.
- Khung 1280×720 là khung thiết kế. Unity dùng Canvas Scaler theo chiều cao 720, giữ tỉ lệ, neo từng vùng vào góc của nó.

> **Q107 (13/12):** 3 màn chọn phái, độ kiếp, cường hóa làm lại theo `phan_tich_ui_ux_lop1.md` §9. Ảnh và mã ở `ui_mockup/`. Mọi màn chức năng khác của lớp 1 theo cùng luật §9.
