# 08 – Hoạt động ngày, tuần và nội dung sau khi max

> **v8:** 6 hoạt động tuần ở mục 4 nay có dòng trong `activity.csv` (`ACT_TONGCHIEN`, `ACT_THUHO`, `ACT_GT_PHOBAN`, `ACT_GT_DAUGIA`, `ACT_GT_CHIEN`, `ACT_THIENKHIEN`) và thẻ tồn tại. Thiên Khiển mở từ Hóa Thần (level 37) như mục 4.3. Mã `ACT_NGUHANH` trong văn bản cũ = `ACT_PHOBAN_NH` trong dữ liệu. Thêm `ACT_NGODAO` (file 36).
>
> Phụ thuộc: 02, 05, 06, 07, 09, 19. Được dùng bởi: 11, 15, 16.
> Dữ liệu: `data/activity.csv` (cột `khung_gio` là lịch).
> Thưởng tu vi viết theo `TV` = tu vi một giờ quy đổi của cảnh giới người nhận (file 02). Linh thạch theo `LT` (file 05).

## 1. Mục tiêu

- Hoạt động cho khoảng **20% tu vi** mỗi ngày (khoảng 2 GQĐ), cùng với nhiệm vụ (20%) và treo (50%), bế quan (10%).
- Hoạt động là nguồn chính của **đồ hiếm**: nguyên liệu đan độ kiếp, Diên Thọ Đan, tàn quyển thượng, cực phẩm linh thạch.
- Khung giờ cố định để người chơi online cùng lúc và gặp nhau. Nhiều hoạt động **bắt buộc hoặc khuyến khích đi tổ đội**.
- Mọi hoạt động có mã `ACT_`, điều kiện mở, khung giờ, luật, thưởng, trường hợp biên.

## 2. Điểm hoạt động ngày

- Mỗi hoạt động hoàn thành cho điểm (cột "Điểm" ở bảng mục 3, 4). Tối đa 150 điểm/ngày, reset 0h.
- Mốc 30 / 60 / 90 / 120 / 150 mở rương ngày. Rương 150 có 1 Tụ Khí Đan và 20 LN khóa.
- Điểm hoạt động ngày cộng dồn vào **điểm tuần**: mốc 500 / 800 / 1.000 mở rương tuần (đá cường hóa cấp cao, tàn quyển, Hộ Mạch Đan).

## 3. Hoạt động hằng ngày

| Mã | Tên | Mở | Giờ | Hình thức | Lượt | Điểm | Thưởng chính |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `ACT_NV_TONGMON` | Nhiệm vụ tông môn | LK3 | Cả ngày | Một mình | 10 | 2/lượt | File 07 |
| `ACT_TRUYNA` | Truy nã | LK5 | Cả ngày | Một mình hoặc đội | 5 | 3/lượt | File 07 |
| `ACT_NV_TODOI` | Nhiệm vụ tổ đội | LK7 | Cả ngày | Đội từ 3 người | 3 | 5/lượt | File 07 |
| `ACT_LINHHUYET` | Bí cảnh Linh Huyệt | LK7 | 4 khung 60 phút: 8h, 12h, 18h, 22h | Đội 1–5 | 2 | 10/lượt | 0,3 TV, nguyên liệu đan độ kiếp, Diên Thọ Đan hạ |
| `ACT_THAP` | Thông Thiên Tháp | TC5 | Cả ngày | Một mình | Leo không giới hạn, quét 1 lần/ngày | 10 | 0,2 TV khi quét, thưởng mốc tầng |
| `ACT_BOSS_TG` | Boss thế giới | KĐ5 | 11h30, 19h30 | Cả server | 2 | 10/lượt | Rương boss theo hạng (file 06) |
| `ACT_VANDAP` | Vấn Đáp Tông Môn | LK3 | 12h30–12h40 | Một mình | 1 | 5 | 0,1 TV, LN khóa |
| `ACT_LUANKIEM` | Luận Kiếm Đài | TC1 | 20h–20h30 (xếp hạng) | 1 đấu 1 | 10 trận có thưởng | 10 | Điểm vinh dự, 0,02 TV/trận |
| `ACT_PHOBAN_NH` | Ngũ Hành Huyễn Cảnh | NA4 | Cả ngày | Đội đúng 5 người | 1 | 15 | 0,4 TV, đồ Bảo, Phá Chướng Đan |
| `ACT_MAPVIP` | Map VIP | TC1 / HT1 | Cả ngày | Tự do | 2 vé | 5/vé | File 06, mục 7 |
| `ACT_LINHMACH_BP` | Linh mạch bạo phát | LK1 | 3 lần ngẫu nhiên từ 9h–23h, mỗi lần 15 phút | Tự do | — | 5 | ×3 tu vi tại 1 bãi ngẫu nhiên, báo trước 5 phút trên kênh thế giới |

### 3.1 Bí cảnh Linh Huyệt (`MAP_903`)

- Đội 1–5 người, cảnh giới của bí cảnh theo **đội trưởng**; thành viên chênh quá 1 đại cảnh giới không vào được.
- 3 phòng quái (mỗi phòng 3 đợt) và 1 phòng boss Linh Huyệt Thủ Hộ. Giới hạn 30 phút.
- Quái và boss mạnh theo số người: HP × (0,6 + 0,4 × số người).
- Thưởng đánh giá sao theo thời gian: dưới 10 phút 3 sao, dưới 20 phút 2 sao, còn lại 1 sao. Rương thưởng ×1,0 / ×1,3 / ×1,6.
- Đi đủ 5 người: mỗi người +20% thưởng. Đội có ít nhất 3 hệ: +10% thưởng.
- Chết trong bí cảnh: hồi sinh ở đầu phòng sau 10 giây, không mất tu vi. Cả đội chết hết thì phòng reset.
- Thoát giữa chừng: không mất lượt nếu chưa hạ phòng 1; đã hạ phòng 1 thì mất lượt.

### 3.2 Thông Thiên Tháp (`MAP_904`)

- 100 tầng. Quái tầng n có level = min(63, 10 + n × 0,55), tầng chia hết cho 10 có thủ lĩnh.
- Một mình, mỗi tầng giới hạn 3 phút. Thua thì giữ tầng cao nhất.
- **Thưởng lần đầu** mỗi mốc 10 tầng: tàn quyển trung, đá cường hóa, danh hiệu ở tầng 50 và 100.
- **Quét ngày**: nhận thưởng theo tầng cao nhất đã qua mà không phải đánh lại, 1 lần mỗi ngày.
- Bảng xếp hạng tháp theo tầng và thời gian.

### 3.3 Vấn Đáp Tông Môn

- 10 câu trắc nghiệm về thế giới game (ngũ hành, NPC, cảnh giới), mỗi câu 20 giây. Bộ câu hỏi trong `data/vandap.csv`, tối thiểu 200 câu.
- Đúng mỗi câu +10 điểm, trả lời nhanh +1 đến +5. Top 10 server nhận thêm LN khóa.

### 3.4 Luận Kiếm Đài (`MAP_901`)

| Mục | Quy tắc |
| --- | --- |
| Ghép trận | Theo điểm hạng, chênh tối đa 200 điểm; chờ quá 60 giây thì nới dần. Chỉ ghép cùng **nhóm cảnh giới**: Trúc Cơ–Kết Đan, Nguyên Anh–Hóa Thần, Anh Biến–Vấn Đỉnh |
| Trận | 3 phút, ai hết máu trước thua. Hết giờ thì so % máu còn lại |
| Điểm hạng | Bắt đầu 1.000. Thắng +20 đến +30, thua −15 đến −25 tùy chênh điểm |
| Bậc | Đồng (<1.100), Bạc, Vàng, Bạch Kim, Kim Cương, Tông Sư, Chí Tôn (top 10) |
| Mùa | 4 tuần. Hết mùa thưởng theo bậc, điểm hạng về `1.000 + (điểm − 1.000) / 2` |
| Ngoài giờ | Giao hữu không tính điểm, không thưởng |
| Rời trận | Tính thua |

## 4. Hoạt động hằng tuần (21h)

| Thứ | Mã | Tên | Mở | Hình thức | Thời gian | Thưởng chính |
| --- | --- | --- | --- | --- | --- | --- |
| Hai | `ACT_GT_PHOBAN` | Phó bản gia tộc | Có gia tộc | Cả gia tộc | 30 phút | Điểm gia tộc, đồ Bảo, rương theo sát thương |
| Ba, Năm | `ACT_TONGCHIEN` | Tông chiến | NA1 | 5 tông | 30 phút | Cống hiến, vinh dự, buff tông |
| Tư | `ACT_THUHO` | Thủ hộ sơn môn | LK5 | Đệ tử cùng tông | 25 phút | Tu vi, đá, cống hiến |
| Sáu | `ACT_GT_DAUGIA` | Đấu giá gia tộc | Có gia tộc | Gia tộc | 30 phút | Chia tiền đấu giá |
| Bảy | `ACT_GT_CHIEN` | Gia tộc chiến | Gia tộc cấp 2 | Gia tộc | 40 phút | Cứ điểm Chiến Vực, tọa trấn quốc gia (file 09) |
| Chủ nhật | `ACT_THIENKHIEN` | Thiên Khiển | VĐ1 (có người đủ) | Cả server | 30 phút | Cực phẩm linh thạch, hào quang hiếm |

### 4.1 Tông chiến (`MAP_902`)

| Mục | Quy tắc |
| --- | --- |
| Chia sân | 2 sân theo cảnh giới: Nguyên Anh–Hóa Thần và Anh Biến–Vấn Đỉnh. Mỗi sân tối đa 50 người mỗi tông |
| Bố cục | 5 doanh trại ở 5 góc ngôi sao, 1 cờ trung tâm, 5 cờ phụ giữa các cặp doanh trại |
| Điểm tông | Giữ cờ trung tâm: +5 mỗi 10 giây. Giữ cờ phụ: +1 mỗi 10 giây. Hạ người: +2 (hạ người phái mình khắc: +1, phái khắc mình: +3) |
| Chiếm cờ | Đứng trong vòng cờ 5 giây không bị đánh và không có địch trong vòng |
| Chết | Hồi sinh ở doanh trại sau 10 giây; liên tục bị hạ thì tăng thêm 2 giây mỗi lần (tối đa 20 giây) |
| Kết quả | Xếp hạng 5 tông theo điểm. Tông hạng 1 nhận **buff tông** cả tuần: +5% tu vi treo cho mọi đệ tử; hạng 2: +3% |
| Cá nhân | Cống hiến và vinh dự theo điểm cá nhân (hạ người, giữ cờ, hỗ trợ). Top 10 mỗi sân có danh hiệu tuần |
| Không cưỡi, không dùng Truyền Tống Phù, khống chế giảm dần theo file 03 | |

### 4.2 Thủ hộ sơn môn

- Diễn ra ở map tông môn của mỗi phái (instance riêng mỗi tông). Yêu thú tấn công Hộ Sơn Đại Trận ở giữa sân trong 20 đợt.
- Đại Trận có HP chung; về 0 thì kết thúc. Mỗi 5 đợt có 1 thủ lĩnh.
- Thưởng theo đợt cao nhất cả tông giữ được và đóng góp cá nhân (sát thương, hồi máu, chịu đòn).

### 4.3 Thiên Khiển

- Khi server có người ở Vấn Đỉnh, Chủ nhật 21h Thiên Khiển Sứ Giả giáng xuống Thái Cổ Chiến Trường (MAP_703). Trước đó, khung giờ này dùng boss thế giới mạnh nhất hiện có.
- Mọi người từ Hóa Thần trở lên vào được; HP boss tăng theo số người tham gia lúc bắt đầu.
- 5 pha theo 5 hệ, đổi mỗi 20% HP. Người phái khắc hệ của pha gây thêm 25% (đúng luật tương khắc).
- Thua (hết 30 phút chưa hạ): cả server nhận debuff "Thiên uy" −5% tu vi đến Chủ nhật sau. Thắng: cả server +5% tu vi cả tuần.

## 5. Nội dung sau khi max GĐ1: hệ thống Tiên Duyên

Người chơi đạt Vấn Đỉnh 9 Đại viên mãn vẫn có mục tiêu để săn và tích cóp cho đến khi mở GĐ2.

### 5.1 Nguồn

| Nguồn | Nhận |
| --- | --- |
| Tu vi tiếp tục nhận sau khi đầy Vấn Đỉnh 9 | Mỗi 100% thanh tầng 9 (70,9 triệu tu vi) đổi thành 1 **Tiên Duyên Châu** |
| Boss thế giới Vấn Đỉnh, Thiên Khiển, boss U Minh | **Đạo Ngân** (vật phẩm, khóa) 5–20% mỗi rương |
| Thông Thiên Tháp tầng 90–100 lần đầu | 1 Đạo Ngân mỗi tầng |
| Luận Kiếm Đài bậc Tông Sư trở lên hết mùa | 3 Đạo Ngân |

### 5.2 Dùng

| Vật phẩm | Giới hạn tích | Dùng khi mở GĐ2 |
| --- | --- | --- |
| Đạo Ngân | 100 | Mỗi Đạo Ngân: +0,3% kháng lôi cho **lần độ kiếp đầu tiên của GĐ2** (tối đa +30%) và +0,2% tỉ lệ phá bình cảnh đầu tiên của GĐ2 (tối đa +20%) |
| Tiên Duyên Châu | Không giới hạn | Đổi ở **Tiên Duyên Các** (Thiên Đô): thời trang, hào quang, danh hiệu "Bán bộ Linh Đạo"; 10 Tiên Duyên Châu đổi 1 Đạo Ngân (vẫn trong giới hạn 100) |

- Trần +30% đảm bảo người tích cóp được lợi rõ ràng nhưng không bỏ qua được Thiên Kiếp GĐ2.
- Bảng xếp hạng "Tiên Duyên" theo số Tiên Duyên Châu đã nhận.

## 6. Lịch tổng hợp

| Giờ | Thứ Hai | Thứ Ba | Thứ Tư | Thứ Năm | Thứ Sáu | Thứ Bảy | Chủ nhật |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 8h | Linh Huyệt | Linh Huyệt | Linh Huyệt | Linh Huyệt | Linh Huyệt | Linh Huyệt | Linh Huyệt |
| 11h30 | Boss TG | Boss TG | Boss TG | Boss TG | Boss TG | Boss TG | Boss TG |
| 12h | Linh Huyệt | ← | ← | ← | ← | ← | ← |
| 12h30 | Vấn đáp | ← | ← | ← | ← | ← | ← |
| 18h | Linh Huyệt | ← | ← | ← | ← | ← | ← |
| 19h30 | Boss TG | ← | ← | ← | ← | ← | ← |
| 20h | Luận Kiếm | ← | ← | ← | ← | ← | ← |
| 21h | Phó bản GT | Tông chiến | Thủ hộ | Tông chiến | Đấu giá GT | Gia tộc chiến | Thiên Khiển |
| 22h | Linh Huyệt | ← | ← | ← | ← | ← | ← |

Hoạt động sự kiện mùa chèn thêm theo file 15. Mọi giờ là UTC+7, đọc từ cột `khung_gio` của `activity.csv` để đổi không cần sửa code.

## 7. Thông báo

- 10 phút và 1 phút trước mỗi hoạt động theo giờ: thông báo chạy trên đầu màn hình và trong kênh hệ thống. Người chơi bật/tắt từng loại trong cài đặt (file 14).
- Nút **Tham gia** trên thông báo: truyền tống miễn phí tới NPC hoặc map của hoạt động.
- Push notification (nếu người chơi cho phép): boss thế giới, tông chiến, Thiên Khiển.

## 8. Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Đang trong hoạt động thì tới giờ hoạt động khác | Không bị kéo đi; thông báo vẫn hiện |
| Mất kết nối trong hoạt động | Giữ chỗ 60 giây (file 00, mục 12). Tông chiến, gia tộc chiến giữ 3 phút |
| Không đủ người (tông chiến dưới 5 người mỗi tông) | Vẫn diễn ra; tông không có ai thì không tính |
| Hoạt động trùng bảo trì | Dời sang ngày hôm sau cùng giờ, thông báo trước |
| Đổi ngày giữa Linh Huyệt khung 22h | Tính lượt của ngày bắt đầu |
| Treo máy trong hoạt động | Cho phép tự đánh trong bí cảnh và tháp; không cho tự đánh trong Luận Kiếm Đài |

## 9. Gói tin

`ACT_LIST` (lịch và trạng thái), `ACT_JOIN(act_id)`, `ACT_LEAVE`, `ACT_STATE` (server đẩy: điểm, thời gian, xếp hạng), `ACT_REWARD`, `DAILY_POINT_CLAIM(moc)`. Lỗi: `CHUA_MO`, `HET_LUOT`, `NGOAI_GIO`, `THIEU_NGUOI`, `CHENH_CANH_GIOI`.

## 10. Log

Tham gia, kết quả, thời gian hoàn thành, thưởng của mọi hoạt động; điểm hoạt động ngày/tuần; điểm và xếp hạng tông chiến, Luận Kiếm Đài.

## 11. Tiêu chí hoàn thành

- [ ] Lịch hoạt động đọc từ dữ liệu, có thông báo trước 10 phút và 1 phút, nút Tham gia.
- [ ] Điểm hoạt động ngày và tuần, rương mốc.
- [ ] Linh Huyệt, Tháp, Vấn đáp, Luận Kiếm Đài, Ngũ Hành Huyễn Cảnh, Linh mạch bạo phát.
- [ ] Tông chiến, Thủ hộ sơn môn, Thiên Khiển (kèm buff/debuff cả server).
- [ ] Hệ thống Tiên Duyên: đổi tu vi dư, Đạo Ngân, Tiên Duyên Các, trần +30%.

<!-- v10 -->
## v10 – hoạt động mới + lịch
- Huyết Hoang Đoạt Bảo (từ lv 37, 13:00 và 22:15, 40 người, 20 phút, rút ra ở phút 8/14/18): `doat_bao_rule.csv`, `doat_bao_pool.csv`.
- Lịch ngày chuẩn: `lich_ngay.csv` – không 2 hoạt động SERVER trùng giờ (LT26, KC_062).

<!-- v10.1 -->
## v10.1
- `ACT_KHAOHACH` Khảo hạch Chân Truyền (QST_MAIN_301 trước trỏ mã chưa khai báo). Đoạt Bảo: Rương Đồng phá chậm 8 giây khi chưa có Cấm Chế. Vấn Đáp trả lời được khi đang trong bí cảnh.
