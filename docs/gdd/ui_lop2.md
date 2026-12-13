# Giao diện lớp 2 – Tán Tu (13/12/2026, Q108)

> **Luật chung bắt buộc:** `phan_tich_ui_ux_lop1.md` §4 (thước đo), §9 (màn chức năng); `ui_lop1.md` §1 (khung "ngọc giản trên đá"), §7 (HUD v3). Khung 1280×720, vùng an toàn trái / phải 44, đáy 20. 45 màu UI (file 22 §1.3).
> **Không dùng canvas UI cũ** (Q102). Chữ, số từ `text.csv` và dữ liệu. Dựng bằng skill `tt-ui-man`.

## 1. Ba khuôn màn (mọi màn lớp 2 dùng 1 trong 3)

| Khuôn | Bố cục (khung 1280×720) | Dùng cho |
| --- | --- | --- |
| **K1 Danh sách – chi tiết** | Thanh tiêu đề y 20–84 (tiêu đề 28 px giữa, nút đóng Ø64 trên phải). Trái x 44–520: danh sách cuộn, mỗi dòng cao 96, chạm cả dòng. Phải x 540–1236: chi tiết mục đang chọn. Nút chính 72 px dưới phải (x ≥ 1000, y 616–688), nút phụ 64 px bên trái nó | Chợ, thư, bạn bè, nhiệm vụ, gia tộc (danh sách), xếp hạng, hoạt động |
| **K2 Lưới** | Tiêu đề như K1. Tab dọc trái x 44–200 (mỗi tab cao 72). Lưới ô 80×80, khoảng cách 12, x 220–1236. Ô chọn hiện thẻ chi tiết nổi (popup 480×360 neo cạnh ô). Nút chính dưới phải | Túi, kho chung, shop, linh thú, tọa kỵ, thành tựu, thời trang |
| **K3 Thẻ chọn** | Tiêu đề như K1. 2–5 thẻ dọc giữa màn, mỗi thẻ ≥ 220×400, cả thẻ là vùng chạm, thẻ chọn nổi lên + viền màu. Dòng mô tả dưới thẻ ≥ 16 px. Nút xác nhận 72 px dưới phải | Chọn phái (lớp 1 mẫu `ui_mockup/ChonPhai`), **đạo tâm**, chọn phe, chọn nghề chính, Chân Truyền |

## 2. Màn lớp 2

| Mã | Màn | Khuôn | Nội dung chính | Dữ liệu | Điểm "đã mắt" / luật riêng |
| --- | --- | --- | --- | --- | --- |
| `UI_DAOTAM` | Chọn Thuận / Nghịch Tu | K3 (2 thẻ) | Mỗi thẻ: tên, 3 dòng con số (tu vi ×, cùng cảnh ×, kiếp), 1 câu truyện | `tu_dao.csv` | Thẻ Nghịch có tia sét đỏ chạy viền; xác nhận lần 2 ("Đổi chỉ 1 lần") |
| `UI_CHONPHE` | Chọn phe Vực Ngoại | K3 (2 thẻ) | Hỏa Phần / Tuyên Vũ, số người hiện tại mỗi phe, thưởng phe ít người | `boss_dat.phe` | Cờ phe bay; gợi ý phe ít người bằng nhãn "Thiếu người +10%" |
| `UI_CHO` | Chợ (Vạn Bảo Lâu) | K1 | Tab Mua / Bán / Lệnh bài Linh Ngọc / Ủy thác; lọc theo loại, phẩm, giá | `co_giao_dich.csv`, `server_config.giao_dich` | Hiện đủ chỉ số món, khóa 3 giây trước khi bấm mua (Q47); dưới Trúc Cơ: tab Bán xám kèm lý do |
| `UI_GIAODICH` | Giao dịch tay đôi | 2 cột đối xứng | Ô đồ 2 bên, nút Khóa → Xác nhận (2 bước) | Q47 | Cảnh báo đỏ khi món giá trị cao |
| `UI_GIATOC` | Gia tộc | K1 + tab trên | Tab: Thông tin, Thành viên, Kỹ năng, Lãnh địa, Đấu giá, Gia tộc chiến | `gia_toc_cap.csv`, `gia_toc_kynang.csv` | Chưa có gia tộc: màn danh sách gia tộc + nút "Lập gia tộc" (cần Trúc Cơ 5, Gia Tộc Lệnh, 50.000 LT) |
| `UI_PK` | Chế độ PK (nút trên HUD) | Popup 480×400 | 5 chế độ dạng 5 nút 72 px; sát khí hiện tại + màu tên | file 09 §3 | Nút PK trên HUD vùng D, Ø64; viền màu theo chế độ |
| `UI_HUD_VUNG` | Nhãn vùng trên HUD | Dải dưới tên map | "An toàn" xanh / "PK có điều kiện" vàng / "PK tự do" đỏ / "Chiến trường phe" tím | `map_luat.csv` | Đổi vùng: dải ① báo 3 giây |
| `UI_BANBE`, `UI_THU` | Bạn bè, thư | K1 | Như file 19, 14 | – | Thân mật hiện bằng tim 1–5 |
| `UI_XEPHANG` | Xếp hạng | K1 | Cảnh giới, lực chiến, gia tộc, phe | file 14 §5 | Top 3 có khung vàng / bạc / đồng |
| `UI_THANHTUU` | Thành tựu | K2 | `achievement.csv` | – | Mở thành tựu: icon bay vào nút |
| `UI_LINHTHU`, `UI_TOAKY` | Linh thú, tọa kỵ, phi kiếm | K2 + vùng xem trước | Xem trước chạy hoạt ảnh thật bên phải; cấp, sao, 4 ô trang bị thú | `toa_ky_v11.csv`, `trang_bi_thu.csv`, `pet_story.csv` | Lên sao: chớp sáng + rung nhẹ |
| `UI_KHILINH` | Khí linh | K1 | Danh sách câu thoại đã mở, cấp thân mật | `dong_hanh_loi.csv` | Khí linh nói 1 câu ngẫu nhiên khi mở màn |
| `UI_NGHE` | Luyện đan / luyện khí / chế phù | K1 | Công thức trái, chi tiết + nguyên liệu phải, tinh lực trên | `recipe.csv`, `nghe_bac.csv` | Kết quả phẩm: thường / tốt / cực (vân sáng) |
| `UI_DONGPHU` | HUD trong động phủ | HUD riêng | Nút lò, linh điền, Tụ Linh Trận, ổ trứng gắn trên vật thể map (chạm vật thể) | `dong_phu_cap.csv`, `seed.csv` | Cây chín: chấm vàng trên ô |
| `UI_CHANTRUYEN` | Chân Truyền | K3 (2 thẻ) | 2 hướng chân truyền của phái | `sect.csv` | – |
| `UI_HOATDONG` | Lịch hoạt động | K1 | Danh sách theo giờ; đang diễn ra ở trên, nút "Đi ngay" 72 px | `activity.csv` | Đồng hồ đếm ngược trên nút |
| `UI_BOSS_HUD` | HUD khi đánh boss | Thêm vào HUD v3 | Thanh máu boss lớn trên cùng (tên, pha 1/3), bảng hạng sát thương thu gọn bên phải dưới bản đồ nhỏ | `boss_phase.csv` | Vào pha mới: chữ tên pha giữa màn 1 giây |
| `UI_VUCNGOAI_HUD` | HUD Vực Ngoại | Thêm vào HUD v3 | Điểm phe 2 bên trên cùng, đồng hồ hắc phong (vòng 60 giây) | – | Hắc phong sắp tới: viền màn tím nhấp nháy 3 giây |
| `UI_SUKIEN` | Sự kiện (Tết, mở server) | K1 + tab | Mục tiêu 7 ngày, đổi quà, xếp hạng | `event.csv`, `shop.csv` | Trang trí theo sự kiện |
| `UI_NAP` | Nạp, thẻ tháng, Tu Tiên Lệnh | K2 | Gói theo file 23 | file 23 | Chỉ hiện khi bật cổng thanh toán (Q45) |
| `UI_BAOMAT` | Mật khẩu cấp 2, khóa món | Popup | Bàn phím số 3×4, mỗi phím 80×80 | Q58 | – |

## 3. HUD v3 thêm ở lớp 2

- **Ô Hồng Lôi** (chỉ Nghịch Tu từ Kết Đan): Ø84 trên vòng cung, vị trí góc 20° (sau ô chiêu 4), vẫn trong bán kính 400 px quanh (1230, 700).
- **Nút PK** Ø64 vùng D, cạnh MENU. **Nút Gia tộc** vào MENU (không thêm hàng nút đáy).
- MENU lớp 2 có 12 icon (2 hàng × 6), icon Ø64, khoảng cách 12.

## 4. Tiêu chí xong

1. Mọi màn §2 đủ 4 trạng thái (rỗng, đầy, lỗi, đang tải), qua script kiểm thước đo (`tt-ui-man`).
2. Ảnh chụp 1280×720 mỗi màn ở `docs/ui_anh/`.
3. Thử 5 người: mở Chợ và mua 1 món trong ≤ 20 giây không hướng dẫn; lập gia tộc trong ≤ 60 giây.
