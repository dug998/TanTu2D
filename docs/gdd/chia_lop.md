# Chia lớp làm trước / làm sau – Tán Tu: Bên Lề Thiên Đạo (13/12/2026)

> **Quyết định:** Q100. **Nguyên tắc của khách hàng:** làm hết mọi tính năng đã thiết kế, không cắt. Bảng này chỉ xếp **thứ tự làm**.
> **Không ước lượng thời gian** ở đây. Chỉ đo khối lượng: số asset, frame, map, quái, boss, kỹ năng, nhiệm vụ.
> **Dữ liệu máy đọc:**
> - `data/lop_asset.csv`: lớp của 1.349 asset;
> - `data/lop_noi_dung.csv`: lớp của map, quái, boss, kỹ năng, nhiệm vụ, NPC;
> - tool `tools/v11/gen_chia_lop.py`. Chạy lại mỗi khi `asset_list` đổi.
> **Căn cứ:** file 17 §2b–2c (phạm vi các bản), Q99 (lịch 7 ngày đầu, 10 điểm chạm), G14.

## 0. Phát hiện khi chia (lịch sử – **đã thay bởi Q101: lớp 1 chạy online**, có 8/10 điểm chạm)

> Đoạn dưới giữ để biết lý do. Từ Q101, lớp 1 có server, đăng nhập, chat, tổ đội; chỉ giữ chân D7 vẫn đo từ lớp 2.

File 17 §2c ghi **bản test đầu chạy offline** (gửi file cài Android), còn **bản nội bộ mới có máy chủ 50–100 người**. Hệ quả:

- (Trước Q101) Lịch mở 7 ngày đầu và 10 điểm chạm ở Q99 chỉ áp **đủ** khi có máy chủ.
- (Trước Q101) Lớp 1 offline chỉ có 5 điểm chạm chơi một mình:
  1. chọn phái + chiêu đầu;
  2. tọa kỵ đầu;
  3. đồ Hoàn Mỹ đầu;
  4. cường hóa phát sáng;
  5. độ kiếp Trúc Cơ.
- **5 điểm chạm cần người khác** dời sang lớp 2: tổ đội, bán món đầu, gia tộc, PK, đua top.
- **Lớp 1 dùng để đo:** cảm giác đánh, phái, độ kiếp, phễu tân thủ.
- **Lớp 1 không dùng để đo** giữ chân D7. Chỉ số D1 / D7 / D30 của Q99 bắt đầu đo ở lớp 2.

## 1. Năm lớp

| Lớp | Bản | Phạm vi nội dung | Chạy |
| --- | --- | --- | --- |
| **1** | Bản test đầu | Tân thủ → Trúc Cơ 1 (cấp 1–10, độ kiếp đầu); **3 phái Kim, Hỏa, Thủy** (Q101); 12 map (gồm Linh Huyệt); đăng nhập, chat, tổ đội | **Online**: server .NET + MySQL, chạy trên máy / LAN (Q101) |
| **2** | Bản chơi nội bộ | Thêm 2 phái; tới hết **Kết Đan** (cấp 27); toàn bộ xã hội tuần đầu (Q99); Cổ Thần Chi Địa lớp 1; Tu Ma Hải | Máy chủ 50–100 người |
| **3** | Mở rộng 1 | **Nguyên Anh + Hóa Thần**: Cổ Thần Chi Địa lớp 2, Lôi Oa (B513), Vũ Chi Tiên Giới, map VIP, Ý Cảnh, Hóa Phàm, bộ Cổ Thần sao 1 | Máy chủ |
| **4** | Mở rộng 2 | **Anh Biến + Vấn Đỉnh**: Tiên Lực, Thuật Đạo, Chu Tước Mộ, Thiên Vận, Yêu Linh, La Thiên, Lôi Tiên Giới, Vọng Nguyệt | Máy chủ |
| **5** | Bước 2 | Chỉ cờ và cấu trúc đã chừa (REALM_08–13, 10 tuyến); không làm nội dung | — |

## 2. Khối lượng đo được (từ dữ liệu, không phải ước)

| | Lớp 1 | Lớp 2 | Lớp 3 | Lớp 4 |
| --- | --- | --- | --- | --- |
| Map | 12 (gồm Hằng Nhạc Trấn, Linh Huyệt, Đan Phòng Hậu Viện – v12) | 25 | 12 | 6 |
| Quái thường | 10 | 18 | 14 | 12 |
| Boss truyện | 3 (B101, B102, B103) | 13 | 20 | 28 |
| Kỹ năng | 18 (6 × 3 phái) | 37 | 10 | 5 |
| Nhiệm vụ | 26 | 32 | 12 | 8 |
| NPC | 64 | 57 | 15 | 6 |
| Asset (dòng `lop_asset.csv`) | 616 | 485 | 226 | 141 |
| Trạng thái tài liệu (v12) | ✅ đủ bàn giao | ✅ đủ bàn giao (`thiet_ke_lop2.md`) | Khung + dữ liệu thô (`lich_lop3_5.md`) | Khung + dữ liệu thô |

> Số đếm từ `data/lop_noi_dung.csv` (13/12, v12). Nhân vật ghép xương (Q105), VFX bằng Particle System (Q108) nên không còn đếm frame.

- **Map lớp 1:** Vương Gia Thôn, Hằng Nhạc Trấn, Ngoại Ô Vương Gia, Hằng Nhạc Hậu Sơn, Mê Vụ Lâm, Hắc Phong Cốc, Quyết Minh Cốc, Linh Huyệt, Đan Phòng Hậu Viện (phó bản B101), cùng 3 tông của 3 phái. Thiết kế: `thiet_ke_map_lop1.md`.
- **Map lớp 2:** danh sách đủ 25 map, bố cục, gốc truyện, cân bằng ở `thiet_ke_map_lop2.md`; hệ thống lớp 2 ở `thiet_ke_lop2.md`.
- **Icon** rẻ (1 frame). Phần nặng là sprite: nhân vật theo bậc, quái, boss, VFX chiêu.
- **Lớp 1 không cần vẽ boss mới:** B101–B103 dùng khuôn người / thú có sẵn.

## 3. Hệ thống theo lớp (theo nhánh cây gốc)

| Nhánh cây gốc | Lớp 1 (online, Q101) | Lớp 2 (máy chủ) | Lớp 3–4 |
| --- | --- | --- | --- |
| 1. Vào game, tài khoản | Đăng nhập, tạo nhân vật, lưu trên server | Đăng nhập, đa tài khoản + kho chung (Q61, Q94), mật khẩu cấp 2 | — |
| 2. Phái, kỹ năng | 3 phái, chiêu tới cấp 10 | 5 phái, chiêu tới Kết Đan, Chân Truyền | Chiêu cao, Thuật Đạo |
| 3. Tu luyện | Cấp 1–10, Thiên Kiếp 6 đợt, treo máy, bế quan | Kết Đan, Thuận / Nghịch Tu (Q22), Hồng Lôi, hệ đạo Cấm Chế | Ý Cảnh, Hóa Phàm, Tiên Lực, Cổ tộc |
| 4. Trang bị, đồng hành | Trang bị bậc 0–2, cường hóa, độ tinh / Hoàn Mỹ, Lừa xám | Phi kiếm, linh thú, khí linh, Huyết Lang / Hắc Giao, trang bị thú bậc 1, thời trang tông | Pháp bảo 5 bậc, Lôi Oa, Văn Thú, tọa kỵ sao cao |
| 5. Thế giới, boss | 12 map, 3 boss | +25 map, 13 boss, Cổ Thần Chi Địa lớp 1 | 48 boss còn lại |
| 6. Nhiệm vụ, cốt truyện | Tân thủ, tàn hồn 1, chính tuyến tới Trúc Cơ, B103 | Chính tuyến Kết Đan, tàn hồn 2, truy nã, nhiệm vụ ngày | Các chuỗi Hóa Phàm, Trở về Triệu Quốc… |
| 7. Hoạt động, sự kiện | — | Linh Huyệt, tháp, boss cuối tuần, sự kiện mở server 7 ngày | Sự kiện mùa |
| 8. Xã hội | Chat, tổ đội (Q101) | Tổ đội, ghép đội, kênh Tông, gia tộc (lập từ Trúc Cơ 5), bạn bè, thư | Sư đồ, đạo lữ |
| 9. PK | — | PK từ Trúc Cơ 3, Vực Ngoại Chiến Trường, nghiệp | Chiến trường lớn, gia tộc chiến |
| 10. Kinh tế | Shop NPC, linh thạch | Chợ (Q56), trần theo SĐT, lệnh bài Linh Ngọc, đổ thạch, nghề bậc 1–3 | Đan lôi, ủy thác, dị bảo |
| 11. Nạp | — (chưa mở) | Gói Trúc Cơ, thẻ tháng, Tu Tiên Lệnh | Bùa (từ Nguyên Anh), map VIP (từ Hóa Thần) |
| 12. Giao diện | HUD, túi, nhân vật, kỹ năng, độ kiếp, thẻ thuật ngữ | Chợ, gia tộc, tổ đội, chat | Màn của hệ lớp 3–4 |
| 13. Vận hành | Phễu tân thủ (log server) | 12 chỉ số (Q99), tham số đổi nóng | — |
| 14. Pháp lý, tên | Bộ tên B (test kín) | Bộ tên B | **Bộ tên A trước khi công khai** |
| 15. Kỹ thuật | M0–M5 (file 17) | M6 + phần xã hội của M7 + M9 (máy chủ) | Phần còn lại M7, M8 |
| 16. Hình, VFX | VFX chiêu 3 phái, độ kiếp, hệ thống | VFX 2 phái còn lại, Hồng Lôi | VFX Ý Cảnh, Thuật Đạo, boss lớn |
| 17. Gốc Bước 2 | Cấu trúc cấp tối đa đọc từ cấu hình (LT36) | — | Lớp 5 |
| 18. Tiện ích, bảo vệ | Tự đi, ẩn nút chưa mở | Tìm lại đồ, mời bạn, khóa món | — |

## 4. Thứ tự trong lớp 1 (làm trước cái gì)

1. **Lõi chiến đấu + cảnh giới** (M0–M1): đánh, chỉ số, cấp, Thiên Kiếp 6 đợt. File 17 §2c đặt mốc kiểm "Thiên Kiếp chạy đủ 6 đợt".
2. **3 phái, 6 chiêu mỗi phái** (M2) + VFX chiêu.
3. **Vật phẩm cơ bản** (M3): trang bị bậc 0–2, cường hóa, độ tinh / Hoàn Mỹ, đan Trúc Cơ.
4. **12 map + 10 quái + 3 boss + 26 nhiệm vụ** (M4); tân thủ có kỳ ngộ 3 phút đầu và tàn hồn 1.
5. **Giao diện + treo máy + bế quan** (M5); phễu tân thủ ghi log.

## 5. Còn chờ khách hàng

- ~~3 phái~~ → **đã chốt Kim, Hỏa, Thủy (Q101)**.

## 6. Hai rủi ro

1. **Lớp 1 chỉ có chat + tổ đội**, chưa có chợ, gia tộc, PK. G14 cho thấy xã hội là lý do chính để ở lại tuần đầu, nên bản test đầu giới thiệu là "thử cảm giác chơi", chưa đo giữ chân.
2. **Lớp 2 nặng nhất:** 25 map (Trúc Cơ còn lại, Kết Đan, phó bản, map chức năng), 2 phái mới, máy chủ 100 người, xã hội, kinh tế. Asset 485 dòng (≈ 80% lớp 1) nhưng thêm toàn bộ phần mạng.

## 7. Ba hướng tiếp

1. ~~Xác nhận 3 phái~~ → xong (Q101).
2. ~~Gói bàn giao lớp 1~~ → xong: `GOI_LOP1/`.
3. **Sau khi có gói bàn giao:** ước lượng thời gian lớp 1, dựa trên tốc độ đo được sau M1 (file 17 §2b).

## Dữ liệu GDD nhắc tới nhưng chưa có bảng (soát 13/12, Q107 → đã làm ở v12, Q108)

| Bảng | Trạng thái v12 |
| --- | --- |
| `gia_toc_cap.csv`, `gia_toc_kynang.csv` | ✅ có (file 09) |
| `seed.csv`, `dong_phu_cap.csv`, `nghe_bac.csv` | ✅ có (file 18; nghề thống nhất bậc 1–9) |
| `event.csv` | ✅ có (lịch). `event_item/event_shop/event_exchange` là tên cũ: dữ liệu nằm ở `event_drop.csv`, `item.csv`, `shop.csv` (SHOP_SUKIEN_*) |
| `tu_cam.txt` | Claude Code tự lập ở M6 lớp 1 (danh sách từ cấm tiếng Việt công khai + từ lóng). Chưa có thì vẫn chặn link |
