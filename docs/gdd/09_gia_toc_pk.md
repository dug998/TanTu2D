# 09 – Gia tộc, tu chân quốc, PK

> Phụ thuộc: 01, 02, 05, 06, 08. Được dùng bởi: 11, 14, 16.
> Dữ liệu: `data/gia_toc_cap.csv`, `data/gia_toc_kynang.csv`.

## 1. Gia tộc

### 1.1 Lập gia tộc

| Mục | Quy tắc |
| --- | --- |
| Điều kiện | **Trúc Cơ 5 trở lên** (sửa v11.2, Q99; trước là Kết Đan 1), không ở gia tộc nào, có `ITM_GIATOCLENH` (Gia Tộc Lệnh, nhận từ nhiệm vụ chính tuyến `QST_MAIN_302` hoặc mua 1 lần ở Gia Tộc Điện) |
| Phí | 50.000 LT |
| Tên | 2–8 ký tự, không trùng, lọc từ cấm. Đổi tên bằng `ITM_DOITEN_GT` |
| Biểu tượng | Chọn 1 trong 30 biểu tượng 8×8 + 1 màu nền (hiện cạnh tên thành viên) |
| Nơi | NPC Gia Tộc Điện Quản Sự ở Lạc Hà Thành |

### 1.2 Cấp gia tộc và số thành viên

Số thành viên tối đa = `chỗ_theo_cấp + 10 × số_trưởng_lão_đạt_Nguyên_Anh` (tối đa 2 trưởng lão được tính). Ví dụ: gia tộc cấp 1 có 2 trưởng lão Nguyên Anh thì được 20 + 20 = 40 người.

| Cấp | Chỗ theo cấp | Tối đa (có 2 trưởng lão NA) | Điều kiện nâng | Chi phí nâng | Mở thêm |
| --- | --- | --- | --- | --- | --- |
| 1 | 20 | 40 | — | — | Lãnh địa, quỹ, thương điếm bậc 1 |
| 2 | 25 | 45 | 15 thành viên, 30.000 điểm xây dựng | 500.000 LT quỹ | Gia tộc chiến, kỹ năng gia tộc bậc 2, thương điếm bậc 2 |
| 3 | 30 | 50 | 20 thành viên, 100.000 điểm xây dựng | 2.000.000 LT | Phó bản gia tộc độ khó 2, thương điếm bậc 3 |
| 4 | 35 | 55 | 25 thành viên, **ít nhất 1 thành viên Hóa Thần tọa trấn**, 300.000 điểm xây dựng | 8.000.000 LT | Danh hiệu gia tộc, thương điếm bậc 4, được tranh tọa trấn quốc gia |
| 5 | 40 | 60 | 30 thành viên, 3 thành viên Hóa Thần, 1.000.000 điểm xây dựng | 30.000.000 LT | Hào quang gia tộc, kỹ năng gia tộc bậc 5 |

- **Điểm xây dựng** tăng khi thành viên làm hoạt động gia tộc, góp quỹ, tưới cây gia tộc.
- Nếu điều kiện giữ cấp không còn (ví dụ thành viên Hóa Thần rời đi), gia tộc **không tụt cấp** nhưng bị khóa tính năng của cấp đó cho đến khi đủ lại.

### 1.3 Chức vụ

| Chức vụ | Số lượng | Điều kiện | Quyền |
| --- | --- | --- | --- |
| Tộc trưởng | 1 | — | Mọi quyền, chuyển chức, giải tán |
| Phó tộc trưởng | 2 | — | Duyệt vào, đuổi (trừ phó khác), đăng ký gia tộc chiến, dùng quỹ nâng cấp |
| Trưởng lão | 4 | Nguyên Anh trở lên | Duyệt vào, tổ chức phó bản; 2 người đầu tính thêm chỗ thành viên |
| Tinh anh | 10 | Cống hiến gia tộc tuần ≥ 500 | Được ưu tiên đấu giá trước 5 phút |
| Thành viên | Còn lại | — | — |

- Tộc trưởng offline liên tục 7 ngày: chức tự chuyển cho phó tộc trưởng có cống hiến tổng cao nhất (không có phó thì trưởng lão, rồi thành viên).
- Giải tán: chỉ khi gia tộc còn dưới 5 người, chờ 24 giờ, hủy được trong thời gian chờ. Quỹ mất.

### 1.4 Vào và rời gia tộc

| Tình huống | Quy tắc |
| --- | --- |
| Xin vào | Gửi đơn; người có quyền duyệt trong 48 giờ, quá hạn tự hủy |
| Được mời | Người được mời bấm đồng ý |
| Tự rời | Chờ 24 giờ mới vào gia tộc khác. Điểm gia tộc cá nhân giữ nguyên nhưng không dùng thương điếm trong 24 giờ đó |
| Bị đuổi | Không phải chờ. Không đuổi được thành viên trong lúc gia tộc chiến hoặc phó bản gia tộc đang diễn ra |
| Đổi gia tộc trong tuần | Không nhận thưởng gia tộc chiến và đấu giá của tuần đó |

### 1.5 Quỹ, cống hiến, kỹ năng gia tộc

- **Góp quỹ:** góp LT vào quỹ (tối đa 10 × LT_GQĐ mỗi ngày). Mỗi 100 LT góp được 1 điểm gia tộc cá nhân và 1 điểm xây dựng.
- **Cống hiến gia tộc** (điểm tổng, không tiêu): xếp hạng thành viên, xét Tinh anh.
- **Kỹ năng gia tộc:** tộc trưởng hoặc phó dùng quỹ nghiên cứu, mọi thành viên học bằng điểm gia tộc cá nhân.

| Kỹ năng | Hiệu quả mỗi cấp | Cấp tối đa theo cấp gia tộc |
| --- | --- | --- |
| Tụ Linh | +1% tu vi treo | 2 × cấp gia tộc |
| Cường Thân | +1% HP | 2 × cấp gia tộc |
| Lợi Khí | +1% Công | 2 × cấp gia tộc |
| Hộ Thể | +1% Thủ | 2 × cấp gia tộc |
| Phúc Duyên | +1% tỉ lệ rơi đồ | cấp gia tộc |

### 1.6 Lãnh địa (`MAP_906`)

- **Cây gia tộc:** mỗi thành viên tưới 1 lần/ngày (+tu vi bằng 3% tầng hiện tại, +10 điểm xây dựng). Đủ số lượt tưới trong ngày (bằng 60% số thành viên) thì cây ra quả, cả gia tộc nhận rương lúc 0h.
- **Sân tập:** cọc gỗ đánh thử sát thương (hiện DPS).
- **Kho gia tộc:** đồ rơi từ phó bản gia tộc chờ đấu giá.

### 1.7 Phó bản gia tộc (Thứ Hai 21h)

- Boss gia tộc trong lãnh địa, HP theo cấp gia tộc và số người tham gia. 30 phút.
- Thưởng: mỗi người theo % sát thương; đồ rơi chung vào kho gia tộc để đấu giá Thứ Sáu.

### 1.8 Đấu giá gia tộc (Thứ Sáu 21h)

- Hàng là đồ trong kho gia tộc. Chỉ thành viên đã tham gia phó bản tuần đó được trả giá. Tinh anh được vào trước 5 phút.
- Trả bằng LN (không khóa). Mỗi món 5 phút, ai trả cao nhất lúc hết giờ thì được; mỗi lần trả giá trong 30 giây cuối thì cộng thêm 30 giây.
- Kết thúc: tổng tiền chia đều cho các thành viên đã tham gia phó bản (gia tộc giữ 10% vào quỹ, quy đổi sang LT theo tỉ giá chợ).
- Món không ai mua thì đưa lên đấu giá server ở Vạn Bảo Lâu Tổng Đà.

### 1.9 Gia tộc chiến (Thứ Bảy 21h, `MAP_801`)

| Mục | Quy tắc |
| --- | --- |
| Đăng ký | Gia tộc cấp 2 trở lên, phó tộc trưởng đăng ký trước 20h Thứ Bảy, chọn tối đa 30 người ra trận |
| Cứ điểm | 3 cứ điểm ở Huyết Hoang Chiến Vực (Bắc, Trung, Nam). Mỗi cứ điểm có cờ và trụ phòng thủ |
| Điểm | Giữ cứ điểm +3 mỗi 10 giây (Trung +5). Hạ người +1 |
| Thời gian | 40 phút |
| Kết quả | Gia tộc giữ mỗi cứ điểm khi hết giờ được giữ nó cả tuần: cả gia tộc +10% tu vi khi treo ở Chiến Vực, thu 1% thuế linh thạch rơi ở Chiến Vực. Gia tộc điểm cao nhất (cấp 4 trở lên) được tranh **tọa trấn quốc gia** (mục 2) |
| Người không đăng ký | Không vào được Chiến Vực trong giờ gia tộc chiến |

## 2. Tu chân quốc: Vân Châu Quốc

| Mục | Quy tắc |
| --- | --- |
| Cấp mặc định | 3 |
| Lên cấp 4 | Gia tộc thắng gia tộc chiến (cấp 4 trở lên) có **ít nhất 3 thành viên Hóa Thần**, nộp **5.000.000 LT vào Quốc khố** ở NPC Thừa Tướng trước Chủ nhật 12h. Thành công thì gia tộc **tọa trấn** và quốc gia lên cấp 4 trong 1 tuần (Chủ nhật 12h đến Chủ nhật 12h tuần sau) |
| Quyền lợi cả server khi cấp 4 | +5% tu vi treo, mở Triều Đình Thương Hội (hàng đặc biệt), linh mạch bạo phát thêm 1 lần mỗi ngày |
| Quyền lợi gia tộc tọa trấn | Danh hiệu "Hộ Quốc" cho mọi thành viên, thu 1% thuế giao dịch chợ (chia cho thành viên theo cống hiến), hào quang Hộ Quốc |
| Mất tọa trấn | Tuần sau gia tộc khác thắng và nộp Quốc khố; hoặc không còn đủ 3 thành viên Hóa Thần lúc gia hạn |
| Cấp 5, 6 | Để dành cho GĐ2 |

## 3. PK

### 3.1 Chế độ PK

| Chế độ | Đánh được ai |
| --- | --- |
| Hòa bình | Không đánh ai (mặc định) |
| Tổ đội | Mọi người trừ đồng đội |
| Gia tộc | Mọi người trừ đồng đội và người cùng gia tộc |
| Thiện ác | Chỉ người đang tên đỏ |
| Tự do | Mọi người |

- Đổi chế độ: hồi 30 giây; từ Tự do về Hòa bình phải chờ 3 phút không chiến đấu.
- Mở PK từ **Trúc Cơ 3** (sửa v11.2, Q99). Người dưới Trúc Cơ 3 không bị tấn công và không tấn công được. Tỉ thí ở Luận Kiếm Đài mở từ Trúc Cơ 1.
- Không PK được ở vùng an toàn, trong hoạt động không phải PvP, với người đang độ kiếp.
- **Bảo vệ người thấp hơn:** không tấn công được người thấp hơn mình từ 2 đại cảnh giới trở lên (trừ map PK, map VIP U Minh, gia tộc chiến, tông chiến).

### 3.2 Sát khí (điểm PK)

| Tình huống | Sát khí |
| --- | --- |
| Hạ người không có sát khí, không ở chế độ Tự do, không đánh mình trước | +1 |
| Hạ người đang tên đỏ, hoặc người đánh mình trước (tự vệ) | 0 |
| Hạ người ở map PK, U Minh, Chiến Vực, linh mạch (tranh chỗ), tông chiến, gia tộc chiến | 0 |
| Giảm dần | −1 mỗi 60 phút online; −1 mỗi 10 phút nếu ngồi thiền ở **Hối Quá Nhai** (góc Thiên Đô) |

| Sát khí | Tên | Hình phạt khi bị hạ | Hạn chế |
| --- | --- | --- | --- |
| 0 | Trắng | Theo luật chết thường (file 01) | — |
| 1–4 | Vàng cam | Mất thêm 1% tu vi tầng hiện tại × sát khí | — |
| 5–9 | Đỏ | Mất thêm 2% × sát khí (tối đa 15%); 10% × sát khí cơ hội rơi 1 vật phẩm không khóa trong túi (không rơi đồ đang mặc) | Không vào được thành và tông môn (bị đưa ra cổng), NPC không bán hàng |
| ≥ 10 | Đỏ thẫm | Như trên, tối đa 50% cơ hội rơi | Như trên, hiện vị trí trên bản đồ thế giới cho mọi người |

### 3.3 Kẻ thù, tỉ thí

- Người hạ mình vào **danh sách kẻ thù** (tối đa 50, giữ 7 ngày). Dùng `ITM_TRUYTUNG` (Truy Tung Phù) xem vị trí kẻ thù 1 lần.
- **Tỉ thí:** mời người khác đấu 1 đấu 1 ở bất kỳ đâu (kể cả trong thành). Tạo vòng tròn 5 ô, người ngoài không vào được, thua không mất gì, không sát khí, kết thúc khi một bên còn 1 HP.

### 3.4 Trường hợp biên PK

| Tình huống | Quy tắc |
| --- | --- |
| Hai người cùng đánh nhau trước | Người gây sát thương đầu tiên là người tấn công; người kia tính tự vệ trong 60 giây |
| Kỹ năng diện rộng trúng người ở chế độ Hòa bình | Không gây sát thương lên người không được phép đánh |
| Linh thú, vật triệu hồi hạ người | Tính cho chủ |
| Chết do sát thương theo thời gian sau khi người đánh đã rời map | Vẫn tính cho người gây |
| Đang tên đỏ thì vào tổ đội | Cho phép; đồng đội không bị tính sát khí khi hạ người tấn công đội |

## 4. Gói tin

`GUILD_CREATE`, `GUILD_APPLY`, `GUILD_INVITE`, `GUILD_ACCEPT`, `GUILD_LEAVE`, `GUILD_KICK`, `GUILD_SET_ROLE`, `GUILD_DONATE`, `GUILD_UPGRADE`, `GUILD_SKILL_RESEARCH`, `GUILD_SKILL_LEARN`, `GUILD_WATER_TREE`, `GUILD_AUCTION_BID`, `GUILDWAR_REGISTER`, `NATION_PAY_TREASURY`, `PK_SET_MODE`, `DUEL_INVITE`, `DUEL_ACCEPT`, `ENEMY_TRACK`.

## 5. Log

Mọi thay đổi thành viên và chức vụ, góp quỹ, chi quỹ, nghiên cứu kỹ năng, đấu giá (người trả, giá, người thắng, chia tiền), kết quả gia tộc chiến, tọa trấn quốc gia, mọi lần hạ người kèm sát khí trước và sau.

## 6. Tiêu chí hoàn thành

- [ ] Lập, vào, rời, đuổi, chức vụ, tự chuyển tộc trưởng sau 7 ngày.
- [ ] Số thành viên tối đa theo cấp và trưởng lão Nguyên Anh.
- [ ] Nâng cấp, khóa tính năng khi mất điều kiện, kỹ năng gia tộc.
- [ ] Lãnh địa, cây gia tộc, phó bản, đấu giá, gia tộc chiến.
- [ ] Tọa trấn quốc gia, quyền lợi cả server.
- [ ] 5 chế độ PK, sát khí, hình phạt, bảo vệ người thấp, kẻ thù, tỉ thí.

## v11 (12/12/2026) – Trận nhãn trong gia tộc chiến (Q88)
- Phe thủ có người đạt hệ đạo Cấm Chế cấp ≥ 3 được đặt **1 trận nhãn ẩn** trong lãnh địa trước giờ chiến.
- Trận nhãn cộng giáp và sát thương cho cả gia tộc thủ trong phạm vi.
- Phe công thấy trận nhãn khi có người Thần Thức đủ cao đứng gần. Phá trận nhãn thì mất buff.
- Không dùng màu đỏ cảnh báo cho trận nhãn (LT17).
