# 00 – Tổng quan thiết kế (GDD) – Giai đoạn 1 – game "Tán Tu: Bên Lề Thiên Đạo" (tên cũ "Nghịch Thiên")

> Tài liệu gốc của bộ GDD. Đọc file này trước mọi file khác.
> Phiên bản: 0.1 · Ngày: 2026-11-28 · Phạm vi chi tiết: **Giai đoạn 1 (Phàm nhân → Vấn Đỉnh)**.

## 1. Tầm nhìn

Game MMORPG tu tiên 2D top-down pixel trên mobile, màn hình ngang, dựng trên base code Ninja School Online (NSO).
Người chơi đi từ phàm nhân lên Vấn Đỉnh bằng cách treo máy ở bãi quái, làm nhiệm vụ, tham gia hoạt động theo giờ, cường hóa trang bị, đột phá cảnh giới và tham gia gia tộc, tông phái.
Cảm hứng lấy từ Tiên Nghịch và Phàm Nhân Tu Tiên. Mọi tên riêng (địa danh, vật phẩm, nhân vật) đều tự đặt.

## 2. Thông số cố định

| Mục | Giá trị |
| --- | --- |
| Nền tảng | Mobile, màn hình ngang |
| Client | Unity (C#) |
| Kiến trúc | **Chỉ online** (Q101): Unity client ↔ socket TCP ↔ server .NET 8 ↔ MySQL 8. Dự án mới làm sạch; dự án cũ (offline, base NSO) chỉ đọc để soát |
| Server online (sau này) | **C# (.NET) + MySQL**, dùng chung `Game.Shared`/`Game.Server` (khách hàng chốt 11/12/2026) |
| Dữ liệu nội dung | Bảng template (item, quái, map, kỹ năng…). GDD xuất dạng CSV để nhập |
| Công cụ | Claude Code + MCP PixelLab để tạo asset pixel |
| Tile map | 64×64 px, 3–4 bộ tileset |
| Tên game | **Tán Tu: Bên Lề Thiên Đạo** (Q11, Q29; tên cũ "Nghịch Thiên"). Công khai luôn dùng đủ tên kèm phụ đề; tra nhãn hiệu + nộp đơn là việc khách hàng (Q45) |
| Nhân vật | Khoảng 64 px chiều cao |
| Di chuyển | **8 hướng** (top-down) |
| Hướng sprite | **Chỉ 1 hướng nhìn ngang (phải)**; đi sang trái thì lật ảnh; đi lên, xuống, chéo thì giữ hướng ngang cuối cùng. Không vẽ hướng lên, xuống |
| Số người online mục tiêu | 1.000 mỗi server ở bản đầu, thiết kế mở rộng được tới 5.000 |
| Đội ngũ | 1 lập trình + 1 mỹ thuật (dùng Claude Code và PixelLab hỗ trợ) |
| Đổi phái | Không cho ở GĐ1 |
| Nét mặt | Cố định, không đổi biểu cảm |
| Cấp tối đa GĐ1 | Vấn Đỉnh tầng 9 (level nội bộ 63) |
| Thời gian lên max GĐ1 | ~180 ngày (6 tháng) |
| Người chơi chuẩn | 3 giờ chơi chủ động + 9 giờ treo máy mỗi ngày |
| Nạp tiền | Có |
| Giao dịch giữa người chơi | Có |

## 3. Các giai đoạn

| Giai đoạn | Cảnh giới | Mức chi tiết trong GDD |
| --- | --- | --- |
| GĐ1 – Phàm Đạo | Phàm nhân → Ngưng Khí → Trúc Cơ → Kết Đan → Nguyên Anh → Hóa Thần → Anh Biến → Vấn Đỉnh | **Chi tiết đến từng mục** |
| GĐ2 – Linh Đạo | 5 cảnh giới bước 2 | Chỉ khung, chi tiết hóa sau khi có góp ý người chơi GĐ1 |
| GĐ3 – Thiên Đạo | 4 cảnh giới bước 3 | Chỉ khung |
| GĐ4 – Nghịch Thiên | 9 Thiên Môn | Chỉ khung |

Khi lên tới Vấn Đỉnh tầng 9 viên mãn, người chơi chạm trần GĐ1. Lúc này tuổi ngừng tăng (xem 02) và người chơi tiếp tục chơi nội dung cuối GĐ1 (cường hóa, gia tộc, PvP, sự kiện) cho đến khi mở GĐ2.

## 4. Bảng đổi tên NSO → game mới

Claude Code dùng bảng này để tìm đúng chỗ trong code NSO. Cột "NSO" phải đối chiếu lại với code thực tế.

| NSO | Game mới | Ghi chú |
| --- | --- | --- |
| Level | Cảnh giới + tầng (level nội bộ 0–63) | Hiển thị "Trúc Cơ tầng 3", lưu số 12 |
| Exp | Tu vi | |
| Trường / phái | Tông phái (5 phái ngũ hành) | Xem 03 |
| Điểm tiềm năng | Tiềm năng (Lực Đạo, Thân Pháp, Căn Cốt, Ngộ Tính) | Xem 01 |
| Chakra / MP | Linh lực | |
| Kỹ năng | Công pháp (bị động), Thần thông (chủ động) | |
| Xu | Linh thạch | Tiền chính, giao dịch được |
| Yên | Linh thạch khóa | Không giao dịch |
| Lượng | Linh Ngọc | Tiền nạp |
| Lượng khóa | Linh Ngọc khóa | |
| Hang động | Bí cảnh Linh Huyệt | |
| Lôi đài | Luận Kiếm Đài | |
| Chiến trường | Tông chiến | |
| Thú cưỡi | Tọa kỵ, phi kiếm | |
| Gia tộc | Gia tộc | Giữ cơ chế, mở rộng |
| Làng | Thôn, thành | |

## 5. Quy ước cho Claude Code

### 5.1 Mã ID

Mọi đối tượng nội dung đều có mã viết hoa, có tiền tố, đánh số 3 chữ số. Mã không đổi khi đổi tên hiển thị.

| Tiền tố | Loại | Ví dụ |
| --- | --- | --- |
| `REALM_` | Cảnh giới | `REALM_03` = Kết Đan |
| `MAP_` | Map | `MAP_001` |
| `NPC_` | NPC | `NPC_012` |
| `MOB_` | Quái thường, tinh anh | `MOB_045` |
| `BOSS_` | Boss | `BOSS_003` |
| `SECT_` | Tông phái | `SECT_KIM` |
| `SKL_` | Kỹ năng | `SKL_KIM_A01` |
| `EQ_` | Trang bị | `EQ_VK_010` |
| `PIL_` | Đan dược | `PIL_TRUCCO` |
| `MAT_` | Nguyên liệu | `MAT_017` |
| `STN_` | Đá cường hóa, linh văn | `STN_CH_05` |
| `ITM_` | Vật phẩm khác | `ITM_TRUYENTONG` |
| `EVT_` | Sự kiện, vật phẩm sự kiện | `EVT_TET_001` |
| `QST_` | Nhiệm vụ | `QST_MAIN_104` |
| `SHOP_` | Shop | `SHOP_TAPHOA` |
| `ACT_` | Hoạt động | `ACT_LINHHUYET` |
| `BUFF_` | Hiệu ứng | `BUFF_CANCO_BATON` |
| `UI_` | Màn hình, popup | `UI_TUI_DO` |
| `ICO_` | Icon, sprite | `ICO_PIL_TRUCCO` |

### 5.2 Trạng thái

Mỗi mục trong GDD gắn một trong 3 nhãn:

- `[CÓ]` đã có trong game và đúng thiết kế.
- `[DEMO]` đã có nhưng tạm, phải làm lại theo GDD.
- `[CHƯA]` chưa có.

### 5.3 Dữ liệu

- Bảng số nằm trong `data/*.csv`, mỗi file khớp một bảng MySQL đề xuất.
- Nếu DB hiện có bảng tương đương thì map cột, không tạo bảng trùng.
- Tu vi, linh thạch dùng số nguyên 64 bit (`long` trong C# và Java, `BIGINT` trong MySQL).
- Tỉ lệ ghi dạng phần trăm trong GDD. Khi lưu DB, nhân 100 và lưu số nguyên (25% → 2500).

### 5.4 Kiến trúc offline → online

Để sau này chuyển online không phải viết lại:

- **Mọi luật game chạy ở lớp server** (kể cả khi offline, lớp này chạy ngay trong máy): tính sát thương, rơi đồ, tỉ lệ phá chướng, mô phỏng và kết quả Thiên Kiếp, cộng tu vi, giao dịch.
- **Client chỉ hiển thị và gửi lệnh** (ví dụ "bắt đầu độ kiếp", "chọn thẻ TK_03"). Client không tự quyết định kết quả.
- Client và server nói chuyện qua một lớp gói tin (message) có định nghĩa rõ. Bản offline chỉ cần chuyển gói tin trong bộ nhớ; bản online đổi sang socket.
- Mọi số ngẫu nhiên sinh ở server.
- Dữ liệu template đọc từ một nguồn duy nhất (CSV trong GDD → bảng dữ liệu của game).

### 5.5 Asset với PixelLab

- Asset pixel tạo bằng Claude Code qua MCP PixelLab.
- File 13 sẽ ghi cho mỗi asset: mã `ICO_`/sprite, kích thước, góc nhìn, số frame, bảng màu và **prompt PixelLab** để sinh lại đồng bộ.
- Kích thước chuẩn: tile 64×64, nhân vật khoảng 64 px, icon vật phẩm 32×32 hoặc 48×48 (chốt ở file 13).

### 5.6 Đơn vị cân bằng: giờ quy đổi (GQĐ)

Mọi tính toán nhịp chơi dùng **giờ quy đổi**:

- 1 giờ chơi chủ động = 1,0 GQĐ
- 1 giờ treo máy = 0,6 GQĐ
- 1 giờ bế quan offline = 0,3 GQĐ (tối đa 8 giờ/ngày)

Người chơi chuẩn mỗi ngày: 3 × 1,0 + 9 × 0,6 + 8 × 0,3 = **10,8 GQĐ**.

## 6. Hiện trạng game

| Hệ thống | Trạng thái | Ghi chú | File GDD |
| --- | --- | --- | --- |
| Di chuyển, đánh, nhận tu vi | `[CÓ]` | Từ base NSO | 01 |
| Cảnh giới 9 tầng, đột phá có tỉ lệ | `[DEMO]` | Mới tới Trúc Cơ. Thiết kế mới: phá bình cảnh có tỉ lệ + Thiên Kiếp 6 đợt chọn thẻ | 02 |
| 5 phái ngũ hành, tương khắc ±25% | `[DEMO]` | Chưa có tên chính thức, chưa có kỹ năng | 03 |
| Kỹ năng | `[CHƯA]` | | 03 |
| Trang bị, cường hóa | `[CHƯA]` | | 04 |
| Tiền tệ | `[DEMO]` | Đang đổi tên từ NSO. Chốt v5: HUD chỉ 3 loại (Linh thạch, Linh Ngọc, Cống hiến) | 05 |
| Shop | `[CHƯA]` | | 05 |
| Map | `[DEMO]` | 3 map: 1 thôn, 1 bãi quái, 1 tông môn. Mục tiêu 40 map | 06, 12 |
| Quái | `[DEMO]` | 5 loại. Mục tiêu 50 loại + 10 boss | 06 |
| Phong cách hình ảnh | `[CÓ]` | Đã quy định trong dự án, là chuẩn (file 28 mục 3) | 22, 28 |
| Mẫu nhân vật | `[CÓ]` | Đã xong 1 mẫu, làm ảnh tham chiếu | 03, 28 |
| NPC | `[DEMO]` | Tạm, chưa liền mạch | 07 |
| Nhiệm vụ | `[DEMO]` | Thu thập đồ cho thôn → vào tông phái | 07 |
| Hoạt động | `[CHƯA]` | Đã thiết kế ở 08 | 08 |
| Gia tộc, PK | `[CHƯA]` | | 09 |
| Cốt truyện | `[CHƯA]` | GĐ1 chỉ có vài vật phẩm gợi mở | 10 |
| UI | `[DEMO]` | Theo NSO | 11 |
| Sự kiện mùa | `[CHƯA]` | | 15 |

## 7. 5 tông phái (tên đề xuất)

| Mã | Tên | Hệ | Khắc | Bị khắc bởi |
| --- | --- | --- | --- | --- |
| `SECT_KIM` | Thiên Phong Kiếm Tông | Kim | Mộc | Hỏa |
| `SECT_MOC` | Thanh Mộc Cốc | Mộc | Thổ | Kim |
| `SECT_THO` | Hậu Thổ Tông | Thổ | Thủy | Mộc |
| `SECT_THUY` | Huyền Băng Cung | Thủy | Hỏa | Thổ |
| `SECT_HOA` | Xích Viêm Môn | Hỏa | Kim | Thủy |

Kim, Thổ, Hỏa đánh cận chiến; Thủy, Mộc đánh tầm xa. Mỗi phái dùng 8 thần thông và 4 công pháp. Ở Kết Đan 1, người chơi chọn 1 trong 2 hướng **Chân Truyền** (tổng 10 hướng build). Chi tiết ở file 03.

## 8. Vòng lặp tài nguyên (mọi hoạt động đều có lý do để làm)

| Hoạt động | Cho ra | Dùng cho |
| --- | --- | --- |
| Treo bãi quái | Tu vi, linh thạch, đá cường hóa cấp thấp, nguyên liệu đan | Lên tầng, cường hóa, luyện đan |
| Nhiệm vụ tông môn | Tu vi, cống hiến tông | Sách kỹ năng, đan cơ bản |
| Truy nã | Đá cường hóa, linh thạch | Cường hóa |
| Bí cảnh Linh Huyệt | Nguyên liệu đan đột phá, Diên Thọ Đan | Đột phá đại cảnh giới, thọ nguyên |
| Boss thế giới | Cực phẩm linh thạch, trứng linh thú | Đột phá, cường hóa +13 trở lên, linh thú |
| Luận Kiếm Đài | Điểm vinh dự | Trang bị PvP, danh hiệu |
| Tông chiến | Cống hiến, buff tông | Sách kỹ năng cao, đan |
| Hoạt động gia tộc | Điểm gia tộc | Đá, bùa bảo hộ |
| Sự kiện mùa | Vật phẩm sự kiện | Đổi thời trang, đan, đá |

Áp lực tiêu hao, để người chơi luôn cần tài nguyên:

1. **Tu vi** cần cho 63 tầng (xem 02).
2. **Đan độ kiếp và vật phẩm hỗ trợ** cho 6 lần Thiên Kiếp, thất bại thì mất đan và bị đánh chết.
3. **Phá Chướng Đan** cho 2 bình cảnh mỗi cảnh giới, có tỉ lệ thất bại.
4. **Thọ nguyên** giảm dần, cần Diên Thọ Đan nếu bị kẹt.
5. **Cường hóa** từ +1 đến +16, có thể thất bại.
6. **Kỹ năng** cần sách và điểm kỹ năng.

## 9. Mục lục GDD và lộ trình viết

| Đợt | File | Nội dung |
| --- | --- | --- |
| 1 | 00_tong_quan.md | File này |
| 1 | 01_chi_so_cong_thuc.md | Chỉ số, tiềm năng, công thức sát thương, tương khắc |
| 1 | 02_canh_gioi.md | Cảnh giới, bảng tu vi, đột phá, thọ nguyên, mốc mở khóa |
| 2 | 03_phai_ky_nang.md | 5 phái, 10 hướng Chân Truyền. Mỗi kỹ năng: mô tả, hệ số, tầm, vùng ảnh hưởng, hồi chiêu, linh lực, hiệu ứng hình (màu, frame, âm thanh). **Ngoại hình nhân vật từng phái**: trang phục theo cảnh giới, tóc, màu chủ đạo, dáng đứng, animation |
| 2 | 04_vat_pham.md | Trang bị, đan, đá, cường hóa. **Vũ khí từng phái** theo phẩm cấp, cách hiển thị trên nhân vật, hiệu ứng sáng +8/+12/+16. **Tọa kỵ, phi kiếm, linh thú, hào quang, danh hiệu**: hình dáng, vị trí vẽ (sau lưng, dưới chân, trên đầu), thứ tự lớp vẽ, kích thước, animation |
| 2 | 05_tien_te_shop.md | Tiền tệ, shop |
| 3 | 06_map_quai.md | 40 map: bố cục (vùng, lối đi, cổng, điểm hồi sinh, linh mạch), tileset, kích thước ô. **Quái ở đâu, bao nhiêu con, thời gian hồi**, quái tinh anh, boss. 50 quái và 10 boss: ngoại hình, kích thước, hành vi, kỹ năng, bảng rơi |
| 3 | 07_npc_nhiem_vu.md | NPC: **ngoại hình, dáng đứng, vị trí tọa độ trên map**, hướng nhìn, lời thoại, chức năng. Chuỗi nhiệm vụ |
| 3 | 12_ban_do_the_gioi.md | Bản đồ thế giới, kết nối các map |
| 4 | 08_hoat_dong.md | Hoạt động ngày, tuần |
| 4 | 09_gia_toc_pk.md | Gia tộc, PK |
| 4 | 15_su_kien_mua.md | Tết, Giỗ Tổ Hùng Vương, Hè, Trung Thu, Halloween, Noel, mở server. Vật phẩm và trang phục sự kiện |
| 5 | 11_ui_ux.md | Màn hình, HUD, luồng thao tác |
| 5 | 13_asset_icon.md | Danh sách asset cần vẽ |
| 5 | 14_tinh_nang.md | Túi, chat, thư, xếp hạng, tân thủ… |
| 6 | 10_cot_truyen_gd1.md | Vật phẩm gợi mở, khung GĐ2–4 |
| 6 | 16_kinh_te.md | Dòng tiền, chống lạm phát |
| 6 | 17_lo_trinh.md | Thứ tự làm, danh sách việc cho Claude Code |
| 4 | 18_nghe_phu_dong_phu.md | Luyện đan, luyện khí, chế phù, linh điền, động phủ, Tụ Linh Trận |
| 4 | 19_xa_hoi.md | Tổ đội, bạn bè, sư đồ, đạo lữ |
| 4 | 20_trang_thai_ai.md | Buff/debuff, AI quái, cài đặt treo máy |
| 5 | 22_style_vfx_am_thanh.md | Style guide, bảng màu, font, VFX, nhạc, tiếng động |
| 6 | 21_ky_thuat.md | Lưu dữ liệu, chống gian lận, GM tool, cấu hình bằng dữ liệu, log, text ID, hiệu năng mobile |
| 6 | 23_nap_vip.md | Gói nạp, VIP, thẻ tháng, chống "nạp là thắng" |
| 6 | 24_test_phat_hanh.md | Test kín/mở, chỉ số theo dõi, kênh góp ý, pháp lý phát hành tại Việt Nam |
| 7 | 25_cau_hinh_server.md | Tỉ lệ exp/rơi đồ x1–x3, bảng rơi theo map, 30 khu, bật tắt sự kiện và hoạt động, bảo trì |
| 7 | 27_giao_thuc.md | Đặc tả gói tin client ↔ server |
| 7 | 26_ra_soat_vai_tro.md | Rà soát theo góc nhìn từng vị trí làm game, câu hỏi còn mở, gợi ý tính năng tu tiên |

> Bổ sung: `28_tich_hop_du_an_hien_co.md` – cách đưa GDD vào dự án đang có, đọc trước khi sửa code.
>
> Bản v5 (góc nhìn ngoài đội làm game):
> - `29_kinh_doanh.md` – bản giới thiệu cho sếp/nhà đầu tư, chỉ tiêu, mốc dừng.
> - `30_nguoi_choi_muc_tieu.md` – 3 nhóm người chơi, phiên chơi, giảm sợ mất công, đuổi kịp, dễ hiểu.
> - `31_marketing_video.md` – kênh, cộng đồng, lịch và kịch bản 8 clip quay trong Unity.
>
> **Bản v6 (độ thực thi):**
> - `32_chuan_du_lieu.md` – chuẩn CSV máy đọc được, hệ hiệu ứng dùng chung, schema mọi bảng, công cụ kiểm tra. **CSV là nguồn sự thật.**
> - `33_may_trang_thai.md` – máy trạng thái và trường hợp biên của kỹ năng, tu vi, phá bình cảnh, Thiên Kiếp, nhiệm vụ, AI quái.
> - `tools/validate_data.py` – chạy sau mỗi lần sửa CSV, phải ra 0 lỗi.
>
> **Bản v7 (luật tồn tại):**
> - `34_luat_ton_tai.md` – mọi thứ trong game trả lời đủ 10 câu; không có nguồn hoặc không có nơi dùng thì không được code.
> - `35_so_ton_tai.md` – 1151 thẻ tồn tại (bản đọc của `data/ton_tai.csv`).
> - `36_tong_mon.md` – tông môn đầy đủ: hồ sơ 5 tông, 13 khu trên 4 tầng, quan hệ ngũ hành, nhiệm vụ tông.
> - `37_he_dao_tien_nghich.md` – 6 hệ đạo (Thần Thức, Pháp Bảo, Luyện Hồn, Ý Cảnh, Cấm Chế, Phân Thân) gắn cảnh giới và 8 chương truyện.
> - `38_luat_ba_lang_kinh.md` – 12 câu + luật art, luật dev, quyền lợi theo cảnh giới, săn boss có đáng không.
> - `39_kiem_cheo.md` – cách để 2–3 AI kiểm chéo tài liệu, câu lệnh giao việc, 45 khẳng định.
> - `40_thoi_trang_ghep_lop.md` – nhân vật ghép lớp, 40 bộ trang phục cảnh giới, mặt nạ/vũ khí/lưng/mũ, bộ có buff, sưu tầm, gói nội dung thêm không sửa code.
> - `41_mo_phong_kinh_te.md` – mô phỏng kinh tế 3 kiểu người chơi, tiền thuốc, phí cường hóa theo bậc.
> - `42_nam_phai_mo_phong.md` – 5 hướng phát triển: mô phỏng đánh quái, boss, PvP từng cặp phái, đi ải 5 người; tương ứng NSO.
> - `43_phoi_hop_chieu_vfx.md` – combo nội phái, phản ứng ngũ hành tương sinh, luật hiệu ứng top-down, bảng VFX.
> - File 12 mục 2: bản đồ thế giới có nhánh, vòng, đường tắt; map nhiều tầng cao (`map_brief.csv`).

## 10. Câu hỏi còn mở

- Bản offline lưu dữ liệu ở đâu (ScriptableObject, JSON, SQLite)? **(Đã chốt 11/12/2026: server C# .NET + MySQL.)** Server online sau này có chắc dùng Java + MySQL không, hay viết server bằng C#?

- Luật PK: tạm giữ kiểu NSO (điểm PK, phạt). Chốt ở file 09.
- Tên Anh Biến, Vấn Đỉnh giống Tiên Nghịch. Tạm giữ, nên đổi trước khi ra mắt thương mại.

## 11. Mẫu bắt buộc cho mỗi hệ thống

Mục tiêu: đọc GDD là dựng được game mà không phải đoán. Mỗi hệ thống trong mọi file phải có đủ 10 mục sau. Thiếu mục nào thì ghi rõ "Không áp dụng" kèm lý do.

1. **Mục đích**: hệ thống này để làm gì, người chơi được gì.
2. **Điều kiện mở**: cảnh giới, nhiệm vụ, vật phẩm.
3. **Luật chính**: từng bước, có số cụ thể.
4. **Công thức**: viết dạng code, có ví dụ số.
5. **Dữ liệu**: tên file CSV, từng cột, kiểu dữ liệu.
6. **Giao diện**: mã `UI_`, các nút, thông báo, màu.
7. **Trường hợp biên**: theo danh sách chung ở mục 12, cộng các trường hợp riêng của hệ thống.
8. **Gói tin client ↔ server**: lệnh client gửi, kết quả server trả, lỗi có thể trả.
9. **Log**: sự kiện cần ghi để cân bằng và tra soát.
10. **Tiêu chí hoàn thành**: danh sách kiểm tra cho Claude Code.

## 12. Trường hợp biên chung (mọi hệ thống phải trả lời)

| # | Trường hợp | Quy tắc mặc định (hệ thống nào khác thì ghi rõ) |
| --- | --- | --- |
| 1 | Mất kết nối hoặc thoát game giữa chừng | Server giữ trạng thái 60 giây; vào lại kịp thì tiếp tục, quá hạn thì xử lý như "bỏ dở" theo luật riêng của hệ thống |
| 2 | Túi đầy khi nhận thưởng | Phần không vào được túi gửi qua thư, giữ 30 ngày |
| 3 | Bấm liên tục, gửi trùng lệnh | Mỗi lệnh có mã duy nhất, server bỏ qua lệnh trùng |
| 4 | Thiếu tiền hoặc vật phẩm lúc xác nhận | Server kiểm tra lại lúc thực hiện, không tin số liệu client gửi lên |
| 5 | Đổi ngày giữa hoạt động (0h) | Giờ chuẩn UTC+7. Hoạt động đang diễn ra tính cho ngày bắt đầu |
| 6 | Server bảo trì giữa hoạt động hoặc sự kiện | Hoàn vật phẩm đã tiêu cho lượt bị cắt, cộng lượt bù |
| 7 | Nhân vật chết giữa thao tác (giao dịch, chế tạo, mở rương) | Thao tác đã gửi vẫn hoàn tất; thao tác chưa gửi bị hủy |
| 8 | Tràn số | Mọi số tiền và tu vi dùng số nguyên 64 bit; chặn ở giá trị tối đa của ô chứa và báo lỗi |
| 9 | Giới hạn chồng vật phẩm | Mỗi vật phẩm có `stack_max`. Vượt mức thì tách ô mới |
| 10 | Vật phẩm khóa và không khóa trộn nhau | Ưu tiên tiêu vật phẩm khóa trước; vật phẩm tạo ra từ vật phẩm khóa thì cũng khóa |
| 11 | Tên nhân vật, gia tộc | 2–12 ký tự, cho phép tiếng Việt có dấu, không trùng, lọc từ cấm |
| 12 | Hai người cùng tranh một thứ (boss, linh mạch, đồ rơi) | Server quyết định theo thời điểm lệnh đến server |
| 13 | Thay đổi dữ liệu khi người chơi đang dùng | Áp dụng từ lần dùng sau, không áp ngược |
| 14 | GM cần sửa sai | Mọi thay đổi tài sản đều có log để hoàn tác được |

## 13. Ghi chú bổ sung từ góp ý

- **Tổ đội là trọng tâm gắn kết người chơi.** File 19 phải có: tổ đội 5 người, chia tu vi và đồ, buff theo số người, buff **Ngũ Hành Trận** khi đội có đủ nhiều hệ, tìm đội nhanh, điểm thân mật. File 08 phải có nhiều hoạt động bắt buộc hoặc khuyến khích đi đội: phó bản tổ đội, boss tổ đội, nhiệm vụ tổ đội hằng ngày, hộ pháp độ kiếp.
- **Nội dung sau khi max GĐ1.** File 08 thêm hệ thống **Tiên Duyên**: người chơi Vấn Đỉnh 9 săn và tích cóp vật phẩm đặc biệt. Khi mở GĐ2, các vật phẩm này đổi được thành phần cộng cho lần độ kiếp đầu tiên của GĐ2 (có giới hạn để không phá cân bằng), cộng thêm danh hiệu và ngoại hình.
- **Hạn sử dụng vật phẩm.** Mọi vật phẩm có kiểu hạn: vĩnh viễn, có hạn tính từ lúc nhận, có hạn tính từ lúc dùng, hết hạn vào ngày giờ cố định, hoặc chỉ tồn tại trong một sự kiện. Ví dụ linh thú VIP 7 ngày chỉ số cao, quà sự kiện hết sự kiện thì biến mất. Chi tiết ở file 04.
- **Nâng cấp trang bị chi tiết** (cường hóa, tỉ lệ, đá, bùa) và **tinh luyện** (lấy ý từ NSO, mở ở bản cập nhật sau). Chi tiết ở file 04.
- **Map VIP** giống Vùng đất ma quỷ, Làng cổ của NSO: vào bằng vé hoặc giới hạn giờ, rơi đồ tốt. Chi tiết ở file 06.
- **Mở rộng hành trang và rương đồ** bằng vật phẩm. Chi tiết ở file 04 và 14.
- **Bộ trang phục VIP theo sự kiện** lấy từ truyền thuyết Việt Nam, ví dụ Thánh Gióng, Sơn Tinh – Thủy Tinh cho Giỗ Tổ Hùng Vương. Bán trong shop sự kiện, có bản có hạn và vĩnh viễn. Chi tiết ở file 15, cơ chế ở file 04.

<!-- v10 -->
## v10 – thêm gì
| File | Nội dung |
|---|---|
| 44 | Cẩm nang người chơi (web hướng dẫn), luật ngôn phong, mẫu patch note |
| 45 | Sự kiện: trang trí map theo mùa, chỉ số ngẫu nhiên, thuê 3/7/30/90 ngày / vĩnh viễn, xu sự kiện |
| 46 | Agent skill S0–S15 + subagent A1–A6, checklist quay video |
| 47 | Thiên Kiếp công thức mới, Tâm Ma, phẩm Kết Đan, khiếu chiêu + Chiêu Văn, Huyết Hoang Đoạt Bảo, lịch ngày, trang phục giai đoạn 1 |
| 48 | Số liệu chơi thử 260 ngày (3 kiểu chơi × 5 phái), engine Python = web |

<!-- v10.1 -->
## v10.1 – thêm gì
| File | Nội dung |
|---|---|
| 49 | Trang bị sau cấp 63 (tinh luyện, tẩy luyện), chống lạm phát, gift code; sửa lỗi kiểm chéo Gemini |
