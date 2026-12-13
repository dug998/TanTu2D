# Phân tích UI/UX lớp 1 – Tán Tu (studio, 13/12/2026, Q102)

> Studio tự phân tích và tự chốt. **Không lấy UI cũ làm chuẩn:** canvas UI cũ là bản dựng tạm từ NSO (khách hàng xác nhận 13/12), chưa qua phân tích, và có rủi ro bản quyền. Bản HUD v1, v2 của studio sáng 13/12 cũng bị chấm lại ở §5.
> File này là **lý do**; `ui_lop1.md` là **quy định** Claude Code làm theo.

## 1. Quy trình studio dùng

1. Bối cảnh người chơi và thiết bị (§2).
2. Quy ước chung của dòng game: thứ người chơi đã quen tay, **không chép riêng game nào** (§3).
3. Thước đo đo được: kích thước, vùng ngón cái, thứ bậc thông tin (§4).
4. Chấm các bản hiện có theo thước đo (§5).
5. Chốt bố cục, có tọa độ (§6). Dựng mockup (Design "Tán Tu – UI lớp 1").
6. Thử trên điện thoại thật ở mốc M5. Có tiêu chí đạt (§7). Trượt thì sửa theo số đo, không theo cảm tính.

## 2. Bối cảnh

| Mục | Thực tế | Hệ quả cho UI |
| --- | --- | --- |
| Thiết bị | Điện thoại 6–6,7 inch, cầm ngang, 2 ngón cái | Chỉ có 2 vùng chạm thoải mái: góc dưới trái, góc dưới phải |
| Phiên chơi | 5–30 phút, nhiều lúc treo máy, xem lướt | Thông tin quan trọng phải **nhìn liếc 1 giây là đọc được** |
| Vòng lõi tu tiên | Đánh quái → tu vi → đột phá cảnh giới | **Thanh tu vi là thước tiến bộ chính**, phải luôn thấy, không giấu thành vòng nhỏ |
| Người chơi | Đã quen game nhập vai mobile (kiếm hiệp, tu tiên) | Đặt nút đúng chỗ họ quen thì không cần dạy |
| Màn hình | Tai thỏ / camera hai bên, thanh home ở đáy | Chừa vùng an toàn: trái / phải 44 px, đáy 20 px (khung 1280×720) |

## 3. Quy ước dòng game (MMO nhập vai mobile ngang)

Đây là quy ước **chung của cả dòng game**, không phải của riêng một game nào:

- **Tay trái di chuyển.** Cần điều khiển nổi ở nửa trái dưới.
- **Tay phải đánh.** Nút đánh to ở góc dưới phải. Các ô chiêu **xếp vòng cung quanh nút đánh**, để ngón cái chỉ xoay, không phải nhấc tay đi xa.
- **Trên trái: bản thân.** Gồm chân dung, cảnh giới, máu, mana, thanh tiến bộ, buff.
- **Trên phải: thế giới.** Gồm bản đồ nhỏ, lối vào hoạt động, nút menu gom các bảng.
- **Trên giữa: mục tiêu đang đánh** (tên, máu) và dòng thông báo hệ thống.
- **Trái giữa:** nhiệm vụ đang theo dõi, đội.
- **Dưới giữa:** chat thu nhỏ, thông báo nhặt đồ. Đây là vùng chỉ để nhìn, ít bấm.
- **Bảng chức năng** (túi, nhân vật, kỹ năng…) gom vào **một nút menu**, không trải thành hàng nút ở đáy màn hình.

## 4. Thước đo

### 4.1 Kích thước vật lý

Điện thoại 6,1 inch cầm ngang có chiều cao màn khoảng 7 cm. Khung thiết kế cao 720 px, nên **1 px ≈ 0,1 mm**.

Hướng dẫn chung của iOS và Android: vùng chạm tối thiểu khoảng 7–9 mm. Studio đặt:

| Loại nút | Tối thiểu (khung 1280×720) | ≈ mm | Ví dụ |
| --- | --- | --- | --- |
| Nút đánh | 120 | 12 | Đánh |
| Nút dùng liên tục khi đánh | 84 | 8,5 | Ô chiêu |
| Nút dùng thỉnh thoảng khi đánh | 72 | 7 | Bình máu, bình linh lực, đổi mục tiêu |
| Nút ngoài lúc đánh | 64 | 6,5 | Cưỡi, tự đánh, lối vào hoạt động, icon trong menu |
| Khoảng cách giữa 2 vùng chạm | ≥ 12 | 1,2 | |

### 4.2 Vùng ngón cái phải

- Điểm tựa của ngón cái phải khoảng (1230, 700).
- **Vùng thoải mái:** bán kính ≈ 350 px quanh điểm tựa (khoảng 3,5 cm). Mọi nút dùng khi đánh phải nằm trong vùng này.
- **Vùng với tới được:** 350–500 px. Dành cho nút thỉnh thoảng mới bấm.
- Ngoài 500 px: chỉ đặt thứ để nhìn hoặc thứ bấm khi không đánh.

### 4.3 Thứ bậc thông tin khi đang đánh

1. Máu bản thân.
2. Máu mục tiêu.
3. Hồi chiêu.
4. Tu vi tăng.
5. Thông báo rơi đồ.
6. Còn lại: chat, nhiệm vụ, hoạt động. Nhóm này không được tranh chỗ với nhóm 1–4.

## 5. Chấm các bản (U1–U8)

| # | Tiêu chí | Canvas cũ (NSO tạm) | v1 (sáng 13/12) | v2 (08:45) |
| --- | --- | --- | --- | --- |
| U1 | Ô chiêu nằm trong vùng thoải mái ngón cái phải | ✗ (hàng giữa đáy, xa 380–800 px) | ✗ (lưới, nút Đánh nằm trái lưới) | ✗ (hàng giữa đáy) |
| U2 | Ô chiêu ≥ 84 px | ✗ 64 | ✗ 64 | ✗ 64 |
| U3 | Nút đánh ≥ 120 px, sát góc phải | ✓ | ✗ lệch vào giữa | ✓ |
| U4 | Không có hàng nút chức năng ở đáy | ✓ | ✗ | ✓ |
| U5 | Tu vi luôn thấy, đọc được % | ✗ vòng nhỏ quanh avatar | ✓ thanh đáy | ✗ vòng nhỏ |
| U6 | Có khung mục tiêu (tên + máu) trên giữa | ✗ | ✗ | ✗ |
| U7 | Tôn trọng vùng an toàn 44 / 20 px | ✗ | ✗ | ✗ |
| U8 | Không chồng lấn, khoảng cách ≥ 12 px | ? | ✗ (2 px) | ✓ |

**Kết luận:** cả 3 bản đều trượt U1, U2, U6, U7. Studio làm **bản v3** từ §3–§4. Bản v2 bỏ, vì phần lớn chép bố cục canvas cũ.

## 6. HUD v3: bố cục chốt (khung 1280×720)

| Vùng | Thành phần | Tọa độ / cỡ | Thước đo đạt |
| --- | --- | --- | --- |
| A trên trái | Chân dung 88; tên, cảnh giới; thanh máu; thanh linh lực; **thanh tu vi vàng có %**; hàng buff có giờ còn lại | x 44–410, y 12–150 | U5 |
| B trái giữa | 2 tab Nhiệm vụ / Đội, tối đa 3 dòng, thu gọn | x 44–294, y 168–300 | |
| C trên giữa | Dải thông báo ① (y 12–42); **khung mục tiêu**: tên, cấp, thanh máu (y 52–100) | tâm x 640 | U6 |
| D trên phải | Bản đồ nhỏ 160×120 + tên map; lối vào Quà, Hoạt động (Ø 60, có đồng hồ đếm ngược); linh thạch; nút MENU 110×48. MENU mở **một hàng 8 icon Ø 64** | bản đồ x 1076–1236; menu y 198–300 | U4 |
| E dưới trái | Cần điều khiển nổi Ø 200 (tâm 180, 560); chạm đâu ở nửa trái dưới thì tâm dời tới đó | x 80–280 | |
| F dưới giữa | Dải thông báo ② (y ≈ 585); chat 2 dòng, chạm để mở | x 330–730, y 610–676 | |
| G dưới phải | Nút **Đánh Ø 132**, tâm (1120, 590). **4 ô chiêu Ø 84 trên vòng cung bán kính 140**, góc 180°/140°/100°/60°. Bình máu, bình linh lực Ø 72 bên trái vòng. Đổi mục tiêu Ø 72 tâm (945, 440). Cưỡi, Tự đánh Ø 68 phía trên vòng | toàn cụm trong bán kính 400 px quanh (1230, 700) | U1–U3 |

Ghi chú:
- **Lớp 2 trở đi:** chiêu 5–8 ở **trang 2**, vuốt trên vòng cung để đổi trang. Không thêm ô.
- **Khi đang đánh:** vùng D mờ 50%, vùng B thu còn 1 dòng.
- **Treo máy:** nút Tự đánh sáng viền xanh, vòng cung chiêu tự nháy theo chiêu đang dùng.

## 7. Thử trên máy thật (tiêu chí đạt ở mốc M5)

- 5 người chưa từng chơi, mỗi người 10 phút đánh quái và mở túi.
- **Chạm trượt** (bấm sai nút, hoặc bấm không ăn) < 5% số lần chạm.
- Mở được Túi lần đầu trong ≤ 5 giây, không cần hướng dẫn.
- Nói đúng "tu vi đang bao nhiêu %" khi được hỏi bất chợt: 5/5 người.
- Đánh 1 phút không có lần nào **nhìn xuống tay** để tìm ô chiêu. Quan sát bằng quay màn hình + camera.
- Trượt tiêu chí nào: sửa đúng số đo ở §4 (to nút hơn, dời vị trí), ghi `docs/TU_QUYET.md`.

## 8. Thông báo trên màn chơi

Các kiểu thông báo ở `ui_lop1.md` §6 là quy ước chung của dòng game, studio tự chọn. Gồm: dải chạy trên, dải dưới, khung tên map, bong bóng NPC, số bay. Canvas cũ chỉ là một ví dụ có cùng kiểu đó, **không phải nguồn**.

Thông số chốt:
- Thời gian hiện mỗi tin.
- Hàng đợi 11 tin.
- Gộp tin trùng.
- Thứ tự ưu tiên.

Kiểm lại ở mốc M5 cùng §7.

## 9. Màn chức năng (chọn phái, độ kiếp, cường hóa, túi…) – luật chung (Q107)

| Mục | Luật |
| --- | --- |
| Chữ | Thân ≥ 16 px (khung 1280×720 ≈ 1,6 mm), tiêu đề màn ≥ 28 px, tên mục ≥ 22 px. Một dòng tên không xuống hàng |
| Nút chính | Cao ≥ 72 px, đặt **dưới phải** (tầm ngón cái phải). Một màn chỉ một nút chính |
| Nút phụ | Cao ≥ 64 px, bên trái nút chính |
| Đóng / quay lại | Ø 64, góc trên (đóng: trên phải; quay lại: trên trái) |
| Thẻ chọn | Cả thẻ là vùng chạm, cao ≥ 160 px. Thẻ đang chọn nổi lên + viền màu |
| Vùng an toàn | Trái / phải 44 px, đáy 20 px |
| Nội dung | Chữ và số lấy từ dữ liệu, không viết tay. Mockup v1 mô tả phái Hỏa "pháp tầm xa" và Thủy "hồi máu" là **sai dữ liệu** (`sect.csv`: Hỏa cận chiến hộ thủ, Thủy khống chế quạt ngọc) – đã sửa |

**Chấm 3 màn:**
- v1 trượt chữ (12–13 px) và nút chính (cao 32–40 px).
- v2 đạt cả 7 luật: `ui_mockup/`.
