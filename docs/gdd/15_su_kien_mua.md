# 15 – Sự kiện mùa và sự kiện định kỳ

> **v9:** mỗi sự kiện là 1 gói nội dung (`content_pack.csv`) gồm 1 trang phục + 3–4 món lớp nhỏ (mặt nạ, vũ khí, lưng, mũ) ghép thành bộ có buff (`fashion_set.csv`). Thêm sự kiện mới không sửa code – quy trình ở file 40 mục 5.
>
> **v8:** bộ đồ và tọa kỵ Hè, Trung Thu (Hằng Nga, Chú Cuội, Thỏ Ngọc), Bách Quỷ Dạ Hành, Tuyết Linh **đã có thẻ và được làm**. Hai tọa kỵ đổi cho hợp bối cảnh tu tiên: Chổi Bay → **U Hỏa Liên Đài** (`MNT_UHOA`), Tuần Lộc → **Tuyết Linh Lộc** (`MNT_TUYETLOC`). Bản vĩnh viễn mua được bằng 1.200 xu sự kiện (thời trang) để người không nạp vẫn có.
>
> **v7:** vật phẩm sự kiện Tết, Giỗ Tổ, Trung Thu đã có mã trong `item.csv` (tiền tố `EVT_`, `FAS_`, `MNT_LANSU_7D`), tỉ lệ rơi ở `data/event_drop.csv`, công thức ghép ở `recipe.csv`, hàng ở `shop.csv` (`SHOP_SUKIEN_*`). Bộ đồ và tọa kỵ của Hè, Halloween, Giáng sinh, bộ Hằng Nga/Chú Cuội/Thỏ Ngọc **chưa có thẻ tồn tại → không được code** (file 34 mục 5).


> Phụ thuộc: 04, 05, 06, 08. Được dùng bởi: 11, 13, 16, 23.
> Dữ liệu (v12): `data/event.csv` (lịch), `data/event_drop.csv` (rơi + trần ngày), `data/item.csv` (vật phẩm `EVT_`), `data/shop.csv` (`SHOP_SUKIEN_*`: shop và đổi quà, tiền là xu / vật phẩm sự kiện), `data/su_kien_xu.csv`, `data/recipe.csv` (ghép).

## 1. Khung chung cho mọi sự kiện

Mọi sự kiện dùng chung một khung để thêm sự kiện mới chỉ cần nhập dữ liệu, không sửa code.

| Thành phần | Mô tả |
| --- | --- |
| `event_id` | Ví dụ `EVT_TET_2027` |
| Thời gian | `bat_dau`, `ket_thuc` (UTC+7), `ngay_doi_qua_cuoi` (thêm 3 ngày sau khi kết thúc để đổi quà) |
| Trang trí | Bộ tileset trang trí đè lên map thành, tông môn, map sự kiện `MAP_908`; nhạc nền sự kiện; trang phục Thiên Cơ Sứ |
| Vật phẩm rơi | Quái mọi bãi rơi vật phẩm sự kiện (tỉ lệ theo bảng), `kieu_han = SU_KIEN` |
| Ghép đồ | Ghép vật phẩm rơi thành vật phẩm cao hơn ở NPC hoặc trong túi |
| Đổi quà | Đổi vật phẩm sự kiện hoặc xu sự kiện lấy quà ở Thiên Cơ Sứ |
| Hoạt động riêng | Boss sự kiện, minigame theo giờ |
| Shop sự kiện | Hàng bán bằng xu sự kiện hoặc LN, có bộ trang phục VIP theo chủ đề |
| Bảng xếp hạng | Xếp theo xu tích lũy hoặc điểm sự kiện, thưởng top |
| Kết thúc | Vật phẩm sự kiện biến mất hoặc đổi thành LT khóa theo `ti_le_doi_cuoi`. Xu sự kiện đổi thành LT khóa |

Quy tắc chung:

- Vật phẩm sự kiện rơi từ quái ngang hoặc thấp hơn người chơi tối đa 5 tầng (tránh đứng bãi thấp nhặt).
- Mỗi người có trần nhặt mỗi ngày cho từng vật phẩm sự kiện (cột `tran_ngay`) để người chơi ít giờ không thua xa.
- Bộ trang phục VIP: bản 7 ngày đổi bằng xu sự kiện; bản vĩnh viễn bán bằng LN và **chỉ bán trong sự kiện**. Năm sau có thể bán lại với tỉ lệ thấp hơn hoặc ra bộ mới.

## 2. Lịch năm

| Sự kiện | Thời gian | Thời lượng | Chủ đề |
| --- | --- | --- | --- |
| Mở server | 7 ngày đầu mỗi server | 7 ngày | Đua top, quà đăng nhập |
| Tết Nguyên Đán | Từ 23 tháng Chạp đến mùng 10 tháng Giêng (âm lịch) | ~17 ngày | Bánh chưng, lì xì, hoa đào |
| Giỗ Tổ Hùng Vương | Quanh mùng 10 tháng 3 âm lịch | 7 ngày | Truyền thuyết Hùng Vương |
| Hè | Từ 1/6 đến 31/7 | 2 tháng (2 đợt) | Biển, hải đảo |
| Trung Thu | Từ 1 đến 20 tháng 8 âm lịch | 20 ngày | Trăng, lồng đèn, chị Hằng |
| Halloween | 25/10 đến 2/11 | 9 ngày | Ma quỷ, bí ngô |
| Giáng sinh – Năm mới | 20/12 đến 2/1 | 14 ngày | Tuyết, quà |

Ngày âm lịch đổi ra dương lịch mỗi năm, nhập vào `event.csv` (không tính trong code).

## 3. Chi tiết từng sự kiện

### 3.1 Mở server (7 ngày)

| Mục | Nội dung |
| --- | --- |
| Đua top cảnh giới | 1 người đầu tiên đạt Trúc Cơ, Kết Đan, Nguyên Anh trong server: danh hiệu "Thiên Kiêu Đệ Nhất" + hào quang độc nhất (vĩnh viễn) |
| Top ngày 7 | Top 10 cảnh giới, top 10 lực chiến, top 3 gia tộc: LN khóa, thời trang, tọa kỵ |
| Quà đăng nhập 7 ngày | Ngày 1: Càn Khôn Đại · **ngày 2: phi kiếm màu đặc biệt 7 ngày** (mồi quay lại D2, Q99) · ngày 3: gia hạn phi kiếm màu lên 30 ngày · ngày 7: linh thú VIP 7 ngày |
| Mục tiêu 7 ngày | Danh sách việc làm mỗi ngày (đạt tầng, cường hóa, vào bí cảnh), mỗi việc cho điểm đổi quà |
| Nạp đầu | Gói nạp lần đầu (file 23) |

### 3.2 Tết Nguyên Đán – "Tân Xuân Tụ Phúc"

| Thành phần | Nội dung |
| --- | --- |
| Trang trí | Hoa đào, hoa mai, câu đối đỏ, đèn lồng, pháo hoa ban đêm ở thành |
| Vật phẩm rơi | `EVT_TET_LA_DONG` Lá dong, `EVT_TET_GAO_NEP` Gạo nếp, `EVT_TET_DAU_XANH` Đậu xanh (mỗi loại 3%, trần 60/ngày) |
| Ghép | 3 lá dong + 3 gạo nếp + 2 đậu xanh + 1 dây lạt (shop 50 LT) → `EVT_TET_BANH_CHUNG` Bánh chưng |
| Dùng / đổi | Ăn bánh chưng: +tu vi 2% tầng hiện tại (tối đa 20 lần/ngày). Hoặc nộp Thiên Cơ Sứ đổi xu Tết |
| Lì xì theo giờ | 10h, 15h, 20h: Thiên Cơ Sứ phát bao lì xì ngẫu nhiên LT khóa / LN khóa / đá cường hóa (mỗi người 1 bao mỗi khung) |
| Boss sự kiện | **Niên Thú** xuất hiện 21h30 ở Hằng Nhạc Trấn ngoài cổng; đánh bằng pháo (vật phẩm ném, rơi từ quái) gây thêm sát thương |
| Hái lộc | Cây nêu ở mỗi thành: 1 lần/ngày rung cây nhận lộc ngẫu nhiên |
| Shop Tết | Bộ **Tân Xuân** (áo gấm đỏ, mũ khăn đóng/khăn vấn), tọa kỵ **Lân Sư** (múa lân, có tiếng trống khi chạy), hào quang hoa đào rơi |

### 3.3 Giỗ Tổ Hùng Vương – "Lạc Hồng Truyền Thuyết"

| Thành phần | Nội dung |
| --- | --- |
| Trang trí | Trống đồng, cờ ngũ sắc, hoa văn chim Lạc trên cổng thành |
| Vật phẩm rơi | `EVT_GT_BANH_GIAY` Bánh giầy, `EVT_GT_BANH_CHUNG` Bánh chưng nhỏ (gợi tích Lang Liêu), `EVT_GT_MANH_TRONG` Mảnh trống đồng |
| Ghép | 10 mảnh trống đồng → `EVT_GT_TRONG_DONG` Trống đồng: mở rương Lạc Hồng |
| Minigame "Sơn Tinh – Thủy Tinh" | 20h mỗi ngày ở `MAP_908`: người chơi chọn phe Sơn Tinh hoặc Thủy Tinh, 15 phút. Phe Sơn Tinh xây núi (nhặt đá ném vào gò), phe Thủy Tinh dâng nước (nhặt sóng thả vào sông). Phe nào đạt mức cao hơn thắng; phe thắng thưởng ×1,5 |
| Boss sự kiện | **Giặc Ân** (tướng giặc cưỡi voi) 21h30; ai mặc bộ Thánh Gióng gây thêm 10% sát thương lên boss này |
| Shop Giỗ Tổ | Bộ **Thánh Gióng** (giáp sắt, nón sắt, roi tre, tọa kỵ Ngựa Sắt Phun Lửa), bộ **Sơn Tinh** (áo núi rừng, mũ lông chim, tọa kỵ Voi Chín Ngà), bộ **Thủy Tinh** (áo vảy cá, mũ sóng, tọa kỵ Rồng Nước). Hiệu ứng đủ bộ ở file 04, mục 9.1 |

### 3.4 Hè – "Hải Đảo Linh Hội" (2 đợt, mỗi đợt 1 tháng)

| Thành phần | Nội dung |
| --- | --- |
| Map | `MAP_908` đổi thành đảo nhiệt đới: bãi cát, dừa, biển |
| Vật phẩm rơi | `EVT_HE_VO_SO` Vỏ sò, `EVT_HE_NGOC_TRAI` Ngọc trai (hiếm) |
| Câu cá | Ở `MAP_908` dùng cần câu (shop sự kiện); minigame bấm đúng lúc phao chìm; câu được cá thường / cá hiếm / rương biển |
| Đua thuyền | 19h30: đua thuyền 8 người trên đường biển có chướng ngại, top 3 nhận thưởng |
| Shop Hè | Bộ **Hải Đảo** (áo hoa, nón lá rộng vành), tọa kỵ **Thuyền Rồng Nhỏ** (đi được trên nước), hào quang sóng biển |

### 3.5 Trung Thu – "Nguyệt Hạ Đoàn Viên"

| Thành phần | Nội dung |
| --- | --- |
| Trang trí | Lồng đèn ông sao, đèn kéo quân, trăng tròn to trên nền trời đêm |
| Vật phẩm rơi | `EVT_TT_BOT_MI` Bột mì, `EVT_TT_NHAN_THAP_CAM` Nhân thập cẩm, `EVT_TT_NHAN_DAU` Nhân đậu |
| Ghép | → Bánh nướng, bánh dẻo. Ăn: +tu vi; tặng bạn bè: +thân mật |
| Rước đèn | 20h: tổ đội cầm lồng đèn đi theo lộ trình trong Hằng Nhạc Trấn, mỗi chặng nhận quà, cuối đường gặp chị Hằng |
| Phá cỗ | 21h ở `MAP_908`: mâm cỗ khổng lồ, cả server cùng "phá cỗ" bằng cách bấm, mỗi người nhận quà theo số lượt |
| Boss | **Thỏ Ngọc nghịch ngợm** chạy quanh map, ai đập trúng nhận bánh |
| Phụ kiện | Lồng đèn ông sao (hồi máu nhỏ), Lồng Mặt Trăng (phong ấn tu vi), file 04 mục 10c |
| Shop Trung Thu | Bộ **Hằng Nga** (áo lụa trắng, dải lụa bay), bộ **Chú Cuội** (áo nâu, rìu, gốc đa sau lưng), tọa kỵ **Thỏ Ngọc**, hào quang ánh trăng |

### 3.6 Halloween – "Bách Quỷ Dạ Hành"

| Thành phần | Nội dung |
| --- | --- |
| Trang trí | Bí ngô khắc mặt, mạng nhện, đèn lồng ma xanh |
| Vật phẩm rơi | `EVT_HL_BI_NGO` Bí ngô, `EVT_HL_KEO` Kẹo ma |
| Hoạt động | 22h–23h: quỷ đi theo hàng qua các bãi (Bách Quỷ Dạ Hành), hạ quỷ rơi kẹo nhiều; **Quỷ Vương Bí Ngô** cuối hàng |
| Trò chơi | "Cho kẹo hay bị ghẹo": tặng kẹo cho người chơi khác, người nhận được hóa trang ngẫu nhiên 10 phút |
| Shop | Bộ **Quỷ Môn** (áo choàng đen, mặt nạ quỷ), tọa kỵ **Chổi Bay**, hào quang ma trơi |

### 3.7 Giáng sinh – Năm mới "Tuyết Linh"

| Thành phần | Nội dung |
| --- | --- |
| Trang trí | Tuyết phủ map thành, cây thông đèn, tất đỏ treo ở NPC |
| Vật phẩm rơi | `EVT_NOEL_BONG_TUYET` Bông tuyết, `EVT_NOEL_CHUONG` Chuông bạc |
| Hoạt động | **Người Tuyết** khổng lồ ở mỗi thành: góp bông tuyết để lớn dần, đủ mốc cả server nhận quà. Đêm 24/12 và 31/12 có mưa quà 0h |
| Boss | **Tuyết Yêu** 21h30 |
| Shop | Bộ **Tuyết Linh** (áo lông trắng đỏ, mũ len), tọa kỵ **Tuần Lộc Tuyết**, hào quang tuyết rơi |

## 4. Sự kiện định kỳ (không theo mùa)

| Sự kiện | Lịch | Nội dung |
| --- | --- | --- |
| Cuối tuần nhân đôi | Thứ Bảy, Chủ nhật | Tu vi treo ×1,5 |
| Ngưng Khí Thịnh Hội | Tuần thứ 2 mỗi tháng, 3 ngày | Cường hóa +5%, phí −30% |
| Đan Hội | Tuần thứ 3 mỗi tháng, 3 ngày | Tỉ lệ luyện đan +10%, tinh lực luyện đan −30% (file 18) |
| Tích lũy đăng nhập tháng | Mỗi tháng | Đăng nhập 7 / 14 / 21 / 28 ngày nhận quà |
| Nạp tích lũy, tiêu tích lũy | Theo đợt | File 23 |
| Vòng quay Thiên Cơ Bàn | Theo đợt | File 23 (có tỉ lệ công khai) |

## 5. Bảng đổi quà mẫu (Tết)

| Đổi | Nhận | Giới hạn |
| --- | --- | --- |
| 5 Bánh chưng | 1 Tụ Khí Đan | 5/ngày |
| 20 Bánh chưng | 1 đá cường hóa cấp theo cảnh giới + 1 | 3/ngày |
| 100 xu Tết | Thời trang Tân Xuân 7 ngày | 1 |
| 300 xu Tết | Lân Sư 7 ngày | 1 |
| 500 xu Tết | Hào quang hoa đào 30 ngày | 1 |
| 1.000 xu Tết | Danh hiệu "Phúc Mãn Đường" (vĩnh viễn) | 1 |

Các sự kiện khác cùng cấu trúc, giá trị ghi trong `event_exchange.csv`.

## 6. Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Sự kiện kết thúc khi người chơi offline | Vật phẩm sự kiện xử lý lúc đăng nhập: đổi thành LT khóa theo tỉ lệ, gửi thư tóm tắt |
| Vật phẩm sự kiện đang trên chợ lúc kết thúc | Tự gỡ, đổi như trên |
| Thời trang 7 ngày đổi ở ngày cuối | Vẫn đủ 7 ngày từ lúc mặc (`TU_KHI_DUNG`) |
| Hai sự kiện chồng nhau | Cho phép; mỗi sự kiện có vật phẩm và xu riêng |
| Người chơi ở bãi quá thấp | Không rơi vật phẩm sự kiện (quy tắc chênh 5 tầng) |

## 7. Tiêu chí hoàn thành

- [ ] Khung sự kiện chạy hoàn toàn từ dữ liệu: thời gian, trang trí, rơi, ghép, đổi, shop, xếp hạng, kết thúc.
- [ ] Trần nhặt mỗi ngày, quy tắc chênh tầng.
- [ ] Minigame dùng chung được nhiều năm: rước đèn (đi theo lộ trình), Sơn Tinh – Thủy Tinh (2 phe góp điểm), câu cá, đua thuyền, phá cỗ (bấm), người tuyết (góp cả server).
- [ ] Đổi vật phẩm sự kiện còn dư khi kết thúc.

<!-- v10 -->
## v10 – sự kiện có trang trí map + chỉ số ngẫu nhiên + hạn dùng
Mọi sự kiện mới phải có: 1 chủ đề `deco_theme` (6 prop + LUT), xu sự kiện theo `su_kien_xu.csv`, món chính bán theo 4 mức hạn, ít nhất 1 món có dòng ngẫu nhiên. Chi tiết file 45.
