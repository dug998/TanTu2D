# 05 – Tiền tệ, shop, giao dịch, chợ

> **v9:** luật thuốc ≤ 15% thu nhập nay đúng cho cả phái mất máu nhiều nhất (≤ 14%) – `econ_thuoc.csv`, file 41.
>
> Phụ thuộc: 00, 02, 03, 04. Được dùng bởi: 08, 09, 15, 16, 23.
> Dữ liệu: `data/shop.csv` (mọi dòng hàng của mọi shop), `data/currency.csv`.
> Giá viết theo **linh thạch hạ phẩm** (LT). Linh Ngọc viết là LN. Tỉ giá LN với tiền thật chốt ở file 23.

## 1. Danh sách tiền tệ

> **Bản v5 (chốt 29/11): người chơi chỉ thấy 3 loại tiền trên HUD:** Linh thạch (`CUR_LT`, gộp hiển thị phần khóa), Linh Ngọc (`CUR_LN`, gộp phần khóa), Cống hiến (`CUR_CONGHIEN`). Điểm gia tộc, điểm vinh dự, xu sự kiện là **điểm**, chỉ hiện trong màn hình của chúng (gia tộc, Vinh Dự Các, sự kiện), không lên HUD, không gọi là "tiền" trong hướng dẫn. Cực phẩm linh thạch và tiên ngọc là **tài nguyên**, dùng mở trận pháp truyền tống thượng cổ (file 12 mục 3b).

| Mã | Tên | Giao dịch | Kiếm từ | Tiêu vào | Giới hạn giữ |
| --- | --- | --- | --- | --- | --- |
| `CUR_LT` | Linh thạch (hiển thị hạ / trung / thượng phẩm, 100 : 1) | Được | Quái rơi, bán đồ cho NPC, chợ | Shop NPC, phí cường hóa, luyện đá, chợ | 9 tỷ LT |
| `CUR_LT_KHOA` | Linh thạch khóa | Không | Nhiệm vụ, hoạt động, quà | Như linh thạch, trừ chợ và giao dịch | 9 tỷ |
| `CUR_LN` | Linh Ngọc | Chỉ qua chợ | Nạp | Trân Bảo Các, chợ | Không giới hạn |
| `CUR_LN_KHOA` | Linh Ngọc khóa | Không | Điểm danh, sự kiện, top, Tu Tiên Lệnh | Một phần Trân Bảo Các (cột "LN khóa" trong bảng) | Không giới hạn |
| `CUR_CONGHIEN` | Cống hiến tông | Không | Nhiệm vụ tông, tông chiến, thủ hộ sơn môn | Shop tông môn | 999.999 |
| `CUR_GIATOC` | Điểm gia tộc (cá nhân) | Không | Hoạt động gia tộc, góp quỹ | Thương điếm gia tộc | 999.999 |
| `CUR_VINHDU` | Điểm vinh dự | Không | Luận Kiếm Đài, tông chiến | Vinh Dự Các | 99.999, reset một nửa mỗi mùa (file 09) |
| `EVT_XU_*` | Xu sự kiện (mỗi sự kiện một loại) | Tùy sự kiện | Hoạt động sự kiện | Shop sự kiện | Hết sự kiện thì đổi thành LT khóa theo tỉ lệ ghi ở file 15 rồi biến mất |

- **Cực phẩm linh thạch** (`MAT_CUCPHAM_LT`) là **vật phẩm**, không phải tiền: giao dịch được, dùng cho đột phá, cường hóa +13 trở lên và trận pháp truyền tống thượng cổ.
- **Tiên ngọc** để dành cho GĐ3, chưa có trong GĐ1.
- Khi tiêu linh thạch: trừ **linh thạch khóa trước**, thiếu mới trừ linh thạch thường. Popup xác nhận hiện rõ trừ mỗi loại bao nhiêu.

## 2. Mục tiêu thu nhập linh thạch

Dùng để chỉnh lượng rơi (file 06) và giá shop. Đơn vị: LT mỗi giờ quy đổi (GQĐ) ở bãi phù hợp.

| Cảnh giới | LT/GQĐ (thường + khóa) | Tỉ lệ thường : khóa |
| --- | --- | --- |
| Ngưng Khí | 300 | 40 : 60 |
| Trúc Cơ | 800 | 40 : 60 |
| Kết Đan | 2.000 | 45 : 55 |
| Nguyên Anh | 5.000 | 45 : 55 |
| Hóa Thần | 12.000 | 50 : 50 |
| Anh Biến | 30.000 | 50 : 50 |
| Vấn Đỉnh | 70.000 | 50 : 50 |

Nguyên tắc giá: tiền thuốc cho một giờ treo không quá 15% thu nhập giờ đó. Chi tiết dòng tiền vào ra ở file 16.

## 3. Shop NPC

Mọi dòng hàng nằm trong `data/shop.csv` với cột: `shop_id`, `item_id`, `gia`, `tien_te`, `canh_gioi_yc`, `gioi_han` (ngày / tuần / tài khoản / không), `so_luong_gioi_han`, `mo_tu`, `den` (cho hàng theo mùa).

### 3.1 `SHOP_TAPHOA` – Tạp hóa (NPC ở mỗi thôn và thành)

| Hàng | Giá (LT) | Giới hạn |
| --- | --- | --- |
| Hồi Huyết Đan cấp 1 / 2 / 3 / 4 / 5 | 20 / 80 / 250 / 600 / 1.200 | Không |
| Hồi Linh Đan cấp 1 / 2 / 3 / 4 / 5 | 16 / 64 / 200 / 480 / 960 | Không |
| Truyền Tống Phù | 200 | Không |
| Trang bị Phàm phẩm của bậc tương ứng thôn/thành (đủ 10 ô) | 300 × (bậc + 1) mỗi món | Không |
| Đá cường hóa cấp 1 | 150 | 20/ngày |
| Ngự Thú Phù | 2.000 | 5/ngày |

### 3.2 `SHOP_TONGMON` – Đan phòng tông môn (trả bằng cống hiến)

| Hàng | Giá (cống hiến) | Giới hạn |
| --- | --- | --- |
| Bí tịch thần thông A01 / A02 / A03 / A04 / A05 | 50 / 50 / 150 / 300 / 600 | 1 lần mỗi bí tịch |
| Bí tịch Chân Truyền A06 + P03 (theo hướng đã chọn) | 1.000 | 1 lần |
| Bí tịch A07 / A08 | 1.500 / 2.500 | 1 lần |
| Bí tịch công pháp P01 / P02 / P04 | 100 / 300 / 2.000 | 1 lần |
| Phá Chướng Đan cấp R | 200 × R | 2/tuần mỗi cấp |
| Tụ Khí Đan | 30 | 3/ngày |
| Diên Thọ Đan hạ phẩm | 400 | 1/tuần |
| Món bộ tông phái bậc T | 800 × T | 1 món/tuần |
| Ngựa nâu tông môn | 3.000 | 1 lần |

### 3.3 `SHOP_GIATOC` – Thương điếm gia tộc (trả bằng điểm gia tộc)

Hàng mở theo cấp gia tộc (file 09).

| Hàng | Giá | Cấp gia tộc | Giới hạn |
| --- | --- | --- | --- |
| Đá cường hóa cấp 2 / 4 / 6 | 40 / 300 / 1.500 | 1 / 2 / 3 | 10 / 5 / 2 mỗi tuần |
| Bùa May Mắn | 300 | 2 | 3/tuần |
| Bùa Bảo Hộ | 800 | 3 | 1/tuần |
| Hộ Mạch Đan | 1.200 | 3 | 1/tuần |
| Tị Lôi Phù | 600 | 4 | 2/tuần |
| Danh hiệu gia tộc | 5.000 | 4 | 1 lần |

### 3.4 `SHOP_VINHDU` – Vinh Dự Các (trả bằng điểm vinh dự)

| Hàng | Giá | Giới hạn |
| --- | --- | --- |
| Trang bị PvP bậc T (dòng phụ cố định: Kháng bạo, Giảm sát thương nhận) | 1.000 × T mỗi món | Không |
| Danh hiệu "Luận Kiếm" theo hạng mùa | Theo hạng | 1 mỗi mùa |
| Tị Lôi Phù | 500 | 2/tuần |
| Tàn quyển trung | 300 | 3/tuần |

### 3.5 `SHOP_TRANBAO` – Trân Bảo Các (trả bằng Linh Ngọc)

Giá LN là giá tạm, chốt ở file 23. Cột "LN khóa" cho biết có trả bằng LN khóa được không.

| Hàng | Giá (LN) | LN khóa | Giới hạn |
| --- | --- | --- | --- |
| Càn Khôn Đại (+6 ô hành trang) lần 6 / 7 / 8 … | 50 / 80 / 120, mỗi lần sau +40 | Có | Đến khi đủ 120 ô |
| Trữ Vật Rương (+10 ô kho) | 60, mỗi lần sau +30 | Có | Đến khi đủ 150 ô |
| Linh Thú Lồng (+1 ô chuồng) | 80 | Có | Đến khi đủ 12 |
| Đại Tụ Khí Đan | 20 | Có | 5/ngày |
| Bùa May Mắn cao cấp | 40 | Không | 5/ngày |
| Bùa Bảo Hộ cao cấp | 120 | Không | 2/ngày |
| Hoàn Hồn Phù | 10 | Có | Không |
| Tẩy Tủy Đan | 150 | Có | Không |
| Thẻ Đổi Tên | 200 | Không | Không |
| Thời trang thường kỳ | 7 ngày: 30 · 30 ngày: 90 · vĩnh viễn: 300 | Bản 7 ngày | Không |
| Hỏa Lân | 7 ngày: 50 · 30 ngày: 150 · vĩnh viễn: 600 | Bản 7 ngày | Không |
| Linh thú VIP 7 ngày | 99 | Không | 1/tuần |
| Thẻ gia hạn 7 ngày | 25 | Có | Không |

Quy tắc chống "nạp là thắng":

- Không bán trực tiếp đan độ kiếp, đá cường hóa cấp cao, cực phẩm linh thạch, trang bị có chỉ số chính.
- Hàng tăng tỉ lệ (bùa) có giới hạn ngày.
- Chỉ số từ thời trang, tọa kỵ, linh thú VIP đều có trần (file 04).

### 3.6 `SHOP_SUKIEN_*` – Shop sự kiện

- Mỗi sự kiện một shop, trả bằng xu sự kiện hoặc LN. Danh sách hàng ở file 15.
- Bộ trang phục VIP theo chủ đề (ví dụ Thánh Gióng, Sơn Tinh, Thủy Tinh dịp Giỗ Tổ) chỉ bán trong thời gian sự kiện. Bản vĩnh viễn trả bằng LN; bản 7 ngày đổi bằng xu sự kiện.

### 3.7 Dịch vụ NPC Luyện Khí Sư

| Dịch vụ | Phí |
| --- | --- |
| Cường hóa | Theo bảng file 04, mục 3.1 |
| Luyện đá | 100 × N² LT (N = cấp đá đầu vào) |
| Ghép linh văn | 200 × cấp² LT |
| Chuyển cường hóa | Phí cường hóa mức đích × 2 |
| Phân giải | Miễn phí |

### 3.8 Mua lại

- NPC nhận mua vật phẩm có `ban_npc > 0` theo giá đó.
- **Mua lại**: 10 món bán gần nhất trong 30 phút có thể chuộc lại đúng giá đã bán (chống bán nhầm).

## 4. Giao dịch trực tiếp

| Mục | Quy tắc |
| --- | --- |
| Mở | Cả hai bên từ Ngưng Khí 5 |
| Cách làm | Mời → bên kia đồng ý → mỗi bên đặt tối đa 10 ô vật phẩm và một khoản linh thạch → cả hai bấm **Khóa** → cả hai bấm **Xác nhận** |
| Đổi đồ sau khi khóa | Một bên sửa thì cả hai bị mở khóa, phải khóa lại |
| Không giao dịch được | Vật phẩm khóa, có hạn, đang mặc, đang bày bán; Linh Ngọc; tiền khóa |
| Giới hạn | Mỗi ngày gửi đi tối đa 50 × thu nhập 1 GQĐ của cảnh giới mình (chống chuyển tiền bất thường); nhận không giới hạn |
| Khoảng cách | Hai người phải đứng cách nhau không quá 5 ô, cùng map |
| Hủy | Rời map, chết, mất kết nối, quá 60 giây không thao tác thì giao dịch bị hủy, không ai mất gì |
| Túi bên nhận không đủ chỗ | Không cho bấm Xác nhận, báo thiếu ô |

## 5. Chợ (Vạn Bảo Lâu)

| Mục | Quy tắc |
| --- | --- |
| Mở | Ngưng Khí 5. NPC Vạn Bảo Lâu ở thành; mua từ xa được, bày bán phải đến NPC |
| Số món bày | 10 cùng lúc (Tu Tiên Lệnh trả phí +5) |
| Thời gian bày | 48 giờ. Hết hạn chưa bán thì đồ về thư |
| Tiền bán | Người bán chọn LT hoặc LN |
| Phí đăng | 1% giá, tối thiểu 10 LT (không hoàn) |
| Thuế | 5% khi bán được, trừ vào tiền người bán nhận |
| Giá sàn | Không thấp hơn giá bán NPC của món đó |
| Tìm kiếm | Lọc theo loại, phẩm, cảnh giới, phái, ô trang bị, mức cường hóa, dòng phụ; sắp theo giá hoặc mới đăng |
| Xem trước | Xem đủ chỉ số món đồ như tooltip thật |
| Mua | Server khóa món khi có người bấm mua; ai đến server trước thì được |
| Gỡ xuống | Gỡ lúc nào cũng được, không hoàn phí đăng |
| Lịch sử | Mỗi người xem 50 giao dịch gần nhất của mình; mỗi món xem giá bán trung bình 7 ngày |

## 6. Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Giá shop thay đổi khi người chơi đang mở shop | Server tính theo giá mới lúc bấm mua, client hiện thông báo "Giá đã thay đổi" |
| Mua vượt giới hạn ngày khi hai thiết bị cùng bấm | Server đếm giới hạn theo tài khoản, lệnh thứ hai bị từ chối |
| Đổi ngày giữa lúc mua | Giới hạn reset lúc 0h UTC+7 |
| Hàng theo mùa hết thời gian bán | Ẩn khỏi shop ngay, không ảnh hưởng hàng đã mua |
| Tiền vượt mức tối đa khi bán chợ | Tiền vào thư, nhận khi đủ chỗ |
| Hoàn tiền nạp hoặc gian lận | GM khóa và thu hồi theo log (file 21) |

## 7. Gói tin client ↔ server

| Lệnh | Trả | Lỗi |
| --- | --- | --- |
| `SHOP_OPEN(shop_id)` | Danh sách hàng, giá, số còn mua được | `CHUA_MO`, `XA_NPC` |
| `SHOP_BUY(shop_id, item_id, so_luong)` | Vật phẩm, tiền còn lại | `THIEU_TIEN`, `HET_GIOI_HAN`, `TUI_DAY`, `GIA_DOI` |
| `NPC_SELL(list_uid)` | Tiền nhận | `KHONG_BAN_DUOC` |
| `NPC_BUYBACK(idx)` | Vật phẩm | `HET_HAN_CHUOC` |
| `TRADE_*` (mời, đặt, khóa, xác nhận, hủy) | Trạng thái giao dịch | `XA_QUA`, `VAT_PHAM_KHOA`, `VUOT_HAN_MUC` |
| `MARKET_LIST`, `MARKET_SEARCH`, `MARKET_BUY`, `MARKET_CANCEL` | Kết quả | `DA_BAN`, `THIEU_TIEN`, `HET_CHO` |

## 8. Log

Mọi biến động tiền tệ (loại, số, nguồn, số dư sau), mọi lần mua shop, giao dịch trực tiếp (hai bên, đồ, tiền), mua bán chợ, mua lại.

## 9. Tiêu chí hoàn thành

- [ ] 8 loại tiền tệ, trừ tiền khóa trước, chặn mức tối đa.
- [ ] Mọi shop đọc từ `shop.csv`, có giới hạn ngày/tuần/tài khoản, hàng theo mùa.
- [ ] Mua lại 10 món trong 30 phút.
- [ ] Giao dịch trực tiếp 2 bước khóa + xác nhận, hạn mức gửi.
- [ ] Chợ đủ luật mục 5, có tìm kiếm và lịch sử giá.
- [ ] Mọi biến động tiền tệ có log.

<!-- v10 -->
## v10 – shop có hạn dùng
- Mỗi món thời trang sự kiện: 1 dòng shop cho mỗi mức hạn (7/30/90 ngày) + 1 dòng vĩnh viễn (xu) + 1 dòng vĩnh viễn (Linh Ngọc). Bản 3 ngày chỉ tặng ở ngày mốc.
- Giá theo `han_su_dung.ti_le_gia_bp`; 120 ngày dùng cộng dồn = vĩnh viễn. Lượt tẩy chỉ số không bán bằng Linh Ngọc (KC_059, KC_060).

<!-- v10.1 -->
## v10.1
Khóa Dòng Phù thêm đường 20.000 LT (giữ 10 Linh Ngọc – chờ lập trường nạp). Gift code: file 49 §4.

## v11 (12/12/2026) – Giao dịch, lệnh bài Linh Ngọc, Lệnh Súc Địa, trần bùa (Q53, Q56, Q57, Q62, Q63, Q70)

- **Cờ giao dịch** theo luật `data/co_giao_dich.csv`, áp vào `item.csv` bằng `tools/v11/ap_giao_dich.py`. Lần áp 12/12 đổi 44 món.
  - Thứ người chơi làm ra hoặc đồ thô: giao dịch được.
  - Đan, phù chỉ mua ở NPC: khóa. Tẩy Luyện Phù khóa để giá tăng theo từng người.
  - Đồ shop Linh Ngọc (bùa, vé, túi): giao dịch khi chưa dùng.
  - Ngoại hình vĩnh viễn từ shop: khóa. Đồ có hạn ở dạng hộp chưa mở: giao dịch được.
  - Quà nhiệm vụ, hệ thống và hoạt động PvP: khóa.
  - **Khóa theo bản sao:** cùng một mã, bản nhận miễn phí thì khóa, bản tự chế hoặc rơi thì theo cờ mặc định.
- **Tham số** ở `server_config.giao_dich`:
  - dưới Trúc Cơ không giao dịch;
  - trần đồ không khóa 15 món/ngày/tài khoản;
  - thuế chợ 5%;
  - giao dịch tay đôi xác nhận 2 bước, đếm 3 giây mỗi khi đổi món.
- **Lệnh bài Linh Ngọc** `ITM_LENHBAI_LN`:
  - giá 100 Linh Ngọc ở Trân Bảo Các;
  - khóa 7 ngày sau khi mua, sau đó bán trên chợ, thuế 10%;
  - dùng thì nhận 100 Linh Ngọc khóa.
- **Lệnh Súc Địa** `ITM_SUCDIA_7` (60 Linh Ngọc) và `ITM_SUCDIA_30` (200 Linh Ngọc), tên tạm:
  - dịch chuyển không giới hạn tới map đã đến, tới đồng đội, tới gia tộc;
  - hộp chưa mở giao dịch được;
  - Truyền Tống Phù giữ nguyên.
- **Bùa** (`server_config.bua`):
  - mở từ Nguyên Anh;
  - x2 dùng 2 giờ/lá, x3 dùng 1 giờ/lá, không cộng dồn;
  - trần mỗi ngày: 2 giờ x3 và 4 giờ x2.

### v11 bổ sung (12/12 18:08) – Đổ thạch, khoảng giá lệnh bài (Q80, Q86)
- **Đổ thạch:**
  - Mua `ITM_NGUYENTHACH` ở tạp hóa, 3.000 linh thạch/viên, tối đa 20 viên/ngày, từ Kết Đan.
  - Chỉ bán bằng linh thạch, **không bán bằng Linh Ngọc** (không phải gacha nạp).
  - Cắt ở thợ đá. Kết quả: đá vụn 55%, nguyên liệu 35%, hiếm 7%, **gọi tiểu boss 3%** ở bãi đá ngoài thành (vùng không PK, ai đứng gần cũng đánh được).
  - Tỉ lệ đổi nóng (`server_config.do_thach`).
- **Chợ lệnh bài Linh Ngọc:**
  - Giá đăng bán chỉ được nằm trong khoảng 60.000–150.000 linh thạch/lệnh bài (`server_config.giao_dich.lenh_bai_ln.khoang_gia_lt`).
  - Khoảng giá đổi nóng; chốt sau test người thật (Q80).
