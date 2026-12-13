# 07 – NPC, nhiệm vụ, tân thủ

> **v7:** mẫu nhiệm vụ ngày (tông môn, truy nã, tổ đội) ở `data/daily_task.csv` (luật chọn mục tiêu, số lượng, thưởng). Bia bảng vàng mỗi tông: `NPC_<PHAI>_BANGVANG`.


> **v6:** số liệu và luật chuẩn nằm trong CSV theo file 32 (`data/npc.csv, quest.csv, quest_objective.csv, quest_reward.csv, unlock.csv, tutorial_step.csv, text.csv`). Bảng trong file này để đọc và giải thích; khi khác CSV thì CSV đúng. Luồng xử lý và trường hợp biên: file 33 mục 5.


> Phụ thuộc: 02, 03, 05, 06, 12. Được dùng bởi: 08, 10, 11, 13.
> Dữ liệu: `data/npc.csv`, `data/quest.csv`, `data/quest_objective.csv`.
> Cốt truyện GĐ1 chỉ ở mức gợi mở (theo yêu cầu): một vài vật phẩm và lời thoại bí ẩn, càng về giai đoạn sau càng rõ (file 10).

## 1. NPC

### 1.1 Quy cách chung

| Mục | Quy cách |
| --- | --- |
| Sprite | Cùng phong cách chibi với nhân vật (file 03), khung 96×96. Chỉ cần animation đứng 4 frame (một số có thêm 1 động tác riêng 4 frame, ví dụ thợ rèn gõ búa) |
| Hướng | NPC đứng yên, quay theo cột `huong` (xuống, trái, phải). Khi người chơi bấm nói chuyện, NPC quay về phía người chơi rồi quay lại sau 5 giây |
| Biểu tượng trên đầu | `!` vàng: có nhiệm vụ mới · `?` vàng: nhiệm vụ đã xong chờ trả · `?` xám: nhiệm vụ đang làm · túi tiền: shop · đe: luyện khí · cánh cổng: truyền tống |
| Tên | Màu xanh lam nhạt, dòng nhỏ phía trên ghi chức năng, ví dụ "‹Tạp hóa›" |
| Nói chuyện | Bấm vào NPC trong phạm vi 3 ô. Ngoài phạm vi thì tự đi tới rồi mở hội thoại |
| Hội thoại | Khung dưới màn hình: chân dung NPC 64×64 bên trái, tên, lời thoại (chữ chạy), các nút chức năng |
| Lời thoại | Mỗi NPC có 3 câu chào ngẫu nhiên. Bảng dưới chỉ ghi 1 câu mẫu; đủ 3 câu nằm trong `npc.csv` |

### 1.2 Vương Gia Thôn (`MAP_001`, 40×30)

| Mã | Tên | Chức năng | Tọa độ | Hướng | Ngoại hình và dáng | Câu mẫu |
| --- | --- | --- | --- | --- | --- | --- |
| `NPC_001` | Lão Lâm (trưởng thôn) | Nhiệm vụ tân thủ chính | (20,6) | Xuống | Ông già râu bạc dài, áo nâu, chống gậy trúc, lưng hơi còng | "Trẻ con trong thôn ai cũng mơ được tu tiên, con thì sao?" |
| `NPC_002` | Thiết Ngưu (thợ rèn) | Shop trang bị Phàm, dạy mặc đồ | (8,12) | Phải | Lực sĩ cởi trần, tạp dề da, liên tục gõ búa lên đe | "Kiếm sắt gỉ thôi, nhưng chém thỏ thì đủ!" |
| `NPC_003` | Bà Tư Dược | Shop thuốc, dạy dùng thuốc | (30,12) | Trái | Bà lão đội khăn, ngồi cạnh rổ thảo dược | "Đánh nhau xong nhớ uống thuốc, đừng cậy khỏe." |
| `NPC_004` | Tiểu Mao | Hướng dẫn thao tác | (22,16) | Xuống | Bé trai búi tóc củ tỏi, cầm chong chóng, nhún nhảy | "Anh chị ơi, bấm vào em để em chỉ cho!" |
| `NPC_005` | Giếng cổ | Điểm hồi sinh | (20,15) | — | Giếng đá có mái ngói nhỏ | — |
| `NPC_006` | Sứ giả 5 tông (5 người đứng hàng ngang) | Chọn phái (xuất hiện khi làm tới bước chọn phái) | (16–24,20) | Xuống | Mỗi người mặc áo bậc 2 của phái mình, cầm vũ khí phái | Mỗi sứ giả giới thiệu phái mình (mục 3, bước 9) |

### 1.3 Hằng Nhạc Trấn (`MAP_002`, 48×36)

| Mã | Tên | Chức năng | Tọa độ | Hướng | Ngoại hình và dáng |
| --- | --- | --- | --- | --- | --- |
| `NPC_010` | Truyền Tống Sứ | Truyền tống | (24,16) | Xuống | Đạo sĩ áo xanh lam, cầm phất trần, đứng cạnh trận pháp sáng |
| `NPC_011` | Chưởng quỹ Hồ | Tạp hóa | (8,18) | Phải | Ông béo đeo bàn tính, cười tít mắt |
| `NPC_012` | Âu Lão (Luyện Khí Sư) | Cường hóa, luyện đá, khảm, phân giải | (8,24) | Phải | Ông già cụt một tay, tay kia cầm búa nhỏ phát sáng, cạnh lò rèn |
| `NPC_013` | Thủ Kho Lục | Kho đồ | (12,10) | Xuống | Người gầy đeo kính tròn, ôm sổ sách |
| `NPC_014` | Vạn Bảo Lâu (chi nhánh) | Chợ | (6,14) | Phải | Cô gái áo đỏ đứng sau quầy gỗ có treo đèn lồng |
| `NPC_015` | Bảng Truy Nã | Nhiệm vụ truy nã | (30,20) | — | Bảng gỗ dán giấy vàng, có chân dung quái |
| `NPC_016` | Hàn Đội Trưởng (Hội Săn Yêu) | Nhiệm vụ tổ đội hằng ngày, tìm đội | (36,18) | Trái | Nam giáp da, đeo cung sau lưng, chống nạnh |
| `NPC_017` | Linh Huyệt Dẫn Lộ | Vào bí cảnh Linh Huyệt | (40,10) | Trái | Nhà sư trẻ đầu trọc, tay lần tràng hạt, cạnh cửa hang nhỏ phát sáng |
| `NPC_018` | Tháp Thủ | Vào Thông Thiên Tháp | (40,26) | Trái | Hộ vệ giáp bạc đứng thẳng, cầm thương |
| `NPC_019` | Thiên Cơ Sứ | Sự kiện, quà, đổi xu sự kiện | (24,24) | Xuống | Cô gái áo trắng tóc dài, cầm quạt có chữ "Cơ", trang phục đổi theo sự kiện mùa |
| `NPC_020` | Tiếp dẫn 5 tông | Giới thiệu và đưa người chơi về tông (truyền tống miễn phí) | (24,4) | Xuống | 5 đệ tử đứng dưới cổng chào lớn có 5 lá cờ hệ |
| `NPC_021` | Trân Bảo Các | Shop Linh Ngọc dạng NPC (cũng mở được từ HUD) | (16,24) | Phải | Thương nhân áo vàng có kính lúp, đứng cạnh rương báu |

### 1.4 Mỗi tông môn (`MAP_003`–`MAP_007`, 44×34)

5 tông dùng chung bộ vai trò và tọa độ, chỉ khác tên, ngoại hình theo màu phái và lời thoại.

| Vai trò | Chức năng | Tọa độ | Hướng | Kim | Thổ | Hỏa | Thủy | Mộc |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Chưởng môn | Nhiệm vụ chính tuyến, chọn Chân Truyền | (22,6) | Xuống | Kiếm Trần Chân Nhân | Thạch Sơn Lão Tổ | Liệt Dương Chân Nhân | Băng Tâm Tiên Tử | Thanh Mộc Lão Nhân |
| Truyền Công Trưởng Lão | Học kỹ năng, nâng cấp kỹ năng | (14,12) | Phải | Phong Lão | Nham Lão | Viêm Lão | Hàn Lão | Mộc Lão |
| Đan Phòng Chấp Sự | Shop cống hiến (file 05, 3.2) | (6,18) | Phải | Lý Chấp Sự | Đồng Chấp Sự | Xích Chấp Sự | Lam Chấp Sự | Lục Chấp Sự |
| Nhiệm Vụ Đường Chấp Sự | Nhiệm vụ tông môn hằng ngày | (36,18) | Trái | Tần sư huynh | Khương sư huynh | Hồng sư tỷ | Tuyết sư tỷ | Diệp sư tỷ |
| Tàng Kinh Các | Đổi tàn quyển, xem sách kỹ năng | (22,4) | Xuống | Người giữ sách tóc bạc, ngồi giữa giá sách |
| Truyền Tống | Về các thành | (22,32) | Lên | Đệ tử gác cổng |
| Đài luyện công | Ngồi thiền +20% tu vi bế quan khi offline ở đây | (22,17) | — | Tượng/đài trung tâm của tông (file 06) |

Ngoại hình chung: Chưởng môn mặc áo bậc 4 (trưởng lão) của phái, có hào quang thân nhẹ; trưởng lão áo bậc 3; chấp sự áo bậc 2; đệ tử áo bậc 1.

### 1.5 Lạc Hà Thành (`MAP_008`, 52×40)

| Mã | Tên | Chức năng | Tọa độ | Hướng | Ngoại hình |
| --- | --- | --- | --- | --- | --- |
| `NPC_040` | Truyền Tống Sứ | Truyền tống | (26,18) | Xuống | Như NPC_010 |
| `NPC_041` | Gia Tộc Điện Quản Sự | Lập gia tộc, nâng cấp, vào lãnh địa | (26,6) | Xuống | Quan văn áo đỏ thẫm, đội mũ cánh chuồn |
| `NPC_042` | Luận Kiếm Đài Quản Sự | Đăng ký Luận Kiếm Đài, xem hạng | (44,20) | Trái | Võ quan râu quai nón, khoanh tay |
| `NPC_043` | Tạp hóa | Như NPC_011 | (8,22) | Phải | Bà chủ tiệm trung niên |
| `NPC_044` | Luyện Khí Sư | Như NPC_012 | (8,28) | Phải | Thợ rèn trẻ đeo kính bảo hộ |
| `NPC_045` | Thủ Kho | Kho đồ | (12,12) | Xuống | |
| `NPC_046` | Vạn Bảo Lâu | Chợ | (6,18) | Phải | |
| `NPC_047` | Bảng Truy Nã | Truy nã | (32,22) | — | |
| `NPC_048` | Ngũ Hành Huyễn Cảnh Sứ | Vào phó bản tổ đội | (40,30) | Trái | Đạo cô áo năm màu, quanh người có 5 quả cầu nhỏ 5 màu xoay |
| `NPC_049` | Dược Sư Lạc Hà | Bán nguyên liệu luyện đan cơ bản, dạy luyện đan | (16,30) | Phải | Thầy thuốc trung niên đeo hộp gỗ thuốc |

### 1.6 Thiên Đô (`MAP_009`, 60×44)

| Mã | Tên | Chức năng | Tọa độ | Hướng | Ngoại hình |
| --- | --- | --- | --- | --- | --- |
| `NPC_060` | Truyền Tống Sứ | Truyền tống | (30,20) | Xuống | |
| `NPC_061` | Thừa Tướng Triều Đình | Tu chân quốc: tọa trấn, cấp quốc gia, thuế (file 09) | (30,4) | Xuống | Quan lớn áo tím thêu rồng, tay cầm hốt ngọc |
| `NPC_062` | Vạn Bảo Lâu Tổng Đà | Chợ, đấu giá server | (30,24) | Xuống | Lão chưởng quỹ áo gấm, ngồi sau bàn có bàn tính vàng |
| `NPC_063` | Thiên Cơ Các Chủ | Sự kiện lớn, bảng xếp hạng | (50,22) | Trái | Người đeo mặt nạ bạc, áo choàng sao |
| `NPC_064` | Chiến Vực Tướng Quân | Vào Huyết Hoang Chiến Vực | (4,22) | Phải | Tướng giáp đen áo choàng đỏ, chống đại đao |
| `NPC_065` | Âm Dương Sư | Vào map VIP (đổi vé) | (10,36) | Phải | Nửa áo trắng nửa áo đen, cầm la bàn phong thủy |
| `NPC_066` | Tông Chiến Lệnh Sứ | Đăng ký tông chiến | (50,36) | Trái | Sứ giả cầm lệnh bài 5 màu |

### 1.7 NPC trong bãi quái

| Mã | Map | Tên | Chức năng | Tọa độ |
| --- | --- | --- | --- | --- |
| `NPC_080` | MAP_304 | Thuyền Phu Lão Hà | Chở ra đảo giữa hồ (10 LT) | (20,30) |
| `NPC_081`… | Mỗi bãi quái | Tiều phu / thợ săn / đạo sĩ lang thang (một người mỗi map) | Bán thuốc cấp map, nhiệm vụ nhánh khám phá của map | Gần cổng vào map |

## 2. Hệ thống nhiệm vụ

### 2.1 Loại nhiệm vụ

| Loại | Mã | Số lượng | Reset | Ghi chú |
| --- | --- | --- | --- | --- |
| Tân thủ | `QST_TT_*` | 12 bước | Không | Phàm nhân, khoảng 30 phút |
| Chính tuyến | `QST_MAIN_*` | 5–6 mỗi cảnh giới | Không | Mở tính năng theo mốc ở file 02 |
| Tông môn hằng ngày | `QST_TM_*` | 10 lượt/ngày | 0h | Từ Ngưng Khí 3 |
| Truy nã | `QST_TN_*` | 5 lượt/ngày | 0h | Từ Ngưng Khí 5 |
| Tổ đội hằng ngày | `QST_TD_*` | 3 lượt/ngày | 0h | Từ Ngưng Khí 7. Cần tổ đội ít nhất 3 người |
| Nhánh khám phá | `QST_KP_*` | 1–2 mỗi bãi quái | Không | NPC lang thang trong bãi |
| Thành tựu | — | — | — | File 14 |

### 2.2 Thưởng theo công thức

Thưởng tu vi tính theo `TV = Tu_vi_GQĐ(cảnh giới hiện tại)` (file 02), linh thạch theo `LT = LT_GQĐ` (file 05). Như vậy thưởng tự lớn theo cảnh giới, không phải chỉnh tay.

| Loại | Tu vi mỗi lượt | Linh thạch khóa mỗi lượt | Thưởng khác |
| --- | --- | --- | --- |
| Tông môn | 0,12 × TV | 0,1 × LT | 20 cống hiến. Lượt 10: thêm 1 Tụ Khí Đan |
| Truy nã | 0,10 × TV | 0,2 × LT | Đá cường hóa cấp theo bãi. Lượt 5: 1 mảnh tàn quyển |
| Tổ đội | 0,15 × TV | 0,15 × LT | 10 điểm thân mật với mỗi đồng đội. Lượt 3: rương tổ đội |
| Chính tuyến | 0,5 × TV | 0,5 × LT | Vật phẩm mở tính năng |
| Nhánh khám phá | 0,3 × TV | 0,3 × LT | Rương khám phá |

Tổng nhiệm vụ mỗi ngày khoảng 2,1 GQĐ tu vi, đúng mức "nhiệm vụ cho 20% tu vi" ở file 00.

### 2.3 Các dạng bước nhiệm vụ

| Dạng | Mô tả | Tham số |
| --- | --- | --- |
| `NOI_CHUYEN` | Nói chuyện với NPC | `npc_id` |
| `GIET` | Hạ N quái loại X | `mob_id`, `so_luong` |
| `THU_THAP` | Nhặt N vật phẩm nhiệm vụ rơi từ quái (chỉ rơi khi đang nhận nhiệm vụ, tỉ lệ 50%) | `item_id`, `mob_id`, `so_luong` |
| `GIAO` | Nộp N vật phẩm có sẵn (đan, nguyên liệu, trang bị) | `item_id`, `so_luong` |
| `DEN` | Đi tới điểm | `map_id`, `x`, `y`, `ban_kinh` |
| `DUNG` | Dùng vật phẩm hoặc kỹ năng | `item_id` hoặc `skill_id` |
| `HANH_DONG` | Làm một việc của hệ thống (cường hóa 1 lần, mặc đồ, ngồi thiền 10 giây, cộng tiềm năng…) | `ma_hanh_dong` |
| `HOAN_THANH_HD` | Hoàn thành một hoạt động (bí cảnh, tháp N tầng, boss) | `act_id`, `so_luong` |
| `HO_TONG` | Hộ tống NPC đi tới đích, NPC không được chết | `npc_id`, đường đi |

### 2.4 Giao diện

- `UI_NHIEMVU_THEO_DOI` (HUD trái, ảnh tham khảo bạn gửi có khung "Nhiệm vụ"): hiện nhiệm vụ đang theo dõi và tiến độ, ví dụ "Hạ Linh Hầu 7/10". Bấm vào thì **tự đi tới** nơi làm.
- `UI_NHIEMVU`: danh sách nhiệm vụ theo tab Chính tuyến / Hằng ngày / Nhánh, có nút Bỏ (trừ chính tuyến và tân thủ), Theo dõi, Tự đi tới.
- Hoàn thành bước: chữ vàng giữa màn hình 1 giây + âm thanh.

## 3. Tân thủ (Phàm nhân, khoảng 30 phút)

Mỗi bước dạy đúng một thao tác. Có mũi tên chỉ và vòng sáng quanh nút cần bấm (lớp hướng dẫn của file 11).

| Bước | Mã | Việc làm | Dạy thao tác | Thưởng |
| --- | --- | --- | --- | --- |
| 1 | `QST_TT_01` | Tỉnh dậy, nói chuyện với Tiểu Mao | Di chuyển bằng cần điều khiển, bấm NPC | — |
| 2 | `QST_TT_02` | Gặp trưởng thôn Lão Lâm | Tự đi tới từ khung nhiệm vụ | Áo vải, dép cỏ |
| 3 | `QST_TT_03` | Mặc trang bị | Mở túi, mặc đồ | — |
| 4 | `QST_TT_04` | Lấy kiếm gỗ ở thợ rèn | Mua ở shop (miễn phí lần này) | Vũ khí bậc 0 |
| 5 | `QST_TT_05` | Hạ 5 Thỏ hoang ở Ngoại Ô | Đánh thường, khóa mục tiêu | 3 Hồi Huyết Đan |
| 6 | `QST_TT_06` | Nhặt 5 Cỏ Thỏ Tai | Nhặt đồ | — |
| 7 | `QST_TT_07` | Bà Tư Dược nhờ thử thuốc | Dùng thuốc từ ô nhanh | — |
| 8 | `QST_TT_08` | Hạ 8 Sói xám con đang quấy thôn | Đánh nhiều quái, quái chủ động | Rương tân thủ |
| 9 | `QST_TT_09` | **Gặp sứ giả 5 tông**, nghe từng người giới thiệu, chọn 1 phái | Màn chọn phái: xem mô tả, video ngắn chiêu A01, A02 của mỗi phái | — |
| 10 | `QST_TT_10` | Lão Lâm trao **Mảnh gương cổ** (vật phẩm gợi mở, không dùng được, mô tả: "Mặt gương nứt, đôi khi lóe sáng khi trời giông") | Xem vật phẩm đặc biệt | Mảnh gương cổ |
| 11 | `QST_TT_11` | Ngồi thiền ở giếng cổ để dẫn khí nhập thể | Nút ngồi thiền | — |
| 12 | `QST_TT_12` | **Đột phá vào Ngưng Khí** (100%, có hiệu ứng ánh sáng) rồi đi Truyền Tống về tông | Đột phá, truyền tống | Ngưng Khí tầng 1, 2 thần thông đầu |

Bỏ qua tân thủ: không cho bỏ, nhưng các đoạn hội thoại có nút "Bỏ qua".

## 3b. Hành trình người chơi và nhịp mở tính năng

**Nguyên tắc:** người mới không bị ngợp. Mỗi lúc chỉ dạy **một** thứ mới, dạy ngay trên map bằng mũi tên và tự đi tới, không bắt đọc chữ dài.

### 3b.1 Quy tắc chung

| Quy tắc | Cụ thể |
| --- | --- |
| Ẩn nút chưa mở | Nút trên HUD của tính năng chưa mở thì **không hiện** (không hiện ổ khóa xám gây rối). Mở tính năng nào thì nút đó bay vào HUD (`UC_MOKHOA`) |
| Một thứ mới mỗi lần | Tối thiểu 15 phút chơi giữa hai tính năng lớn mới trong 2 giờ đầu |
| Dẫn đường trên map | Nhiệm vụ đang theo dõi có **mũi tên dưới chân** chỉ hướng, **chấm vàng** trên minimap và **đường chấm** trên bản đồ map; bấm khung nhiệm vụ là tự đi tới |
| Chữ ngắn | Khung hướng dẫn tối đa 2 dòng; giải thích dài để trong Cẩm nang |
| Không ép | Thông báo hoạt động theo giờ chỉ bắt đầu hiện từ khi hoạt động đó mở cho người chơi |
| Nhắc lại | Tính năng đã mở mà 2 ngày chưa dùng thì có 1 chấm đỏ nhắc nhẹ, không popup |

### 3b.2 Ngày đầu tiên (sửa v11.2 theo G14 – Q99)

| Thời gian chơi | Người chơi làm gì | Tính năng mới gặp |
| --- | --- | --- |
| 0–3 phút | **Kỳ ngộ mở đầu:** đánh con quái đầu tiên, nhặt ngọc bội vỡ → tàn hồn 1 thức dậy, nói câu đầu (Q71) | Di chuyển, đánh, nhặt đồ |
| 3–30 phút | Tân thủ ở thôn: mặc đồ, uống thuốc, **chọn phái**, tung chiêu đặc trưng đầu tiên; vào Ngưng Khí | Túi, trang bị, thuốc, chọn phái |
| 30–50 phút | Về tông: bái chưởng môn, học 2 chiêu; **kênh chat Tông mở** (cộng đồng ngày 1); ra Hậu Sơn | Kỹ năng, tiềm năng, kênh Tông |
| 50–80 phút | Ngưng Khí 3: nhiệm vụ tông môn đầu tiên; boss tân thủ B102 (15 phút/lần, ai đánh cũng có quà) | Nhiệm vụ hằng ngày, boss thế giới nhỏ |
| 80–120 phút | Ngưng Khí 5: **nhận tọa kỵ đầu (Lừa xám)**; **Linh Huyệt tự ghép đội 2–5 người, phó bản 10 phút**; chợ (chỉ mua) | Tọa kỵ, tổ đội, bí cảnh, chợ |
| 2–3 giờ | Ngưng Khí 7: truy nã, Mê Vụ Lâm; quái thường có thể rơi đồ **Hoàn Mỹ** (độ tinh 100, Q69) | Truy nã |
| Khi rời game | Popup bế quan offline + "ngày mai nhận phi kiếm màu" (quà đăng nhập ngày 2) | Bế quan |

**Treo máy** chỉ mở từ Ngưng Khí 3 (sau khi người chơi đã tự đánh quen tay), có bước hướng dẫn 1 lần.

### 3b.3 Tuần đầu (sửa v11.2 theo G14 – Q99)

Ngày tính theo người chơi chuẩn (3 giờ chơi + treo). Tính năng mở theo **cấp cố định** như NSO; cột ngày chỉ là mốc dự kiến.

| Ngày | Cấp | Mở thêm | Điểm chạm cảm xúc (G14 việc 3) |
| --- | --- | --- | --- |
| 1 | Ngưng Khí 1–7 | Như §3b.2 | Chọn phái + chiêu đầu; tọa kỵ đầu; tổ đội đầu; boss tân thủ |
| 2 | Ngưng Khí 8–9 | Quà đăng nhập ngày 2: phi kiếm màu 7 ngày; boss B103 (tông tân thủ bị ép sáp nhập, Q96); **xin vào gia tộc** có sẵn | Trận danh dự cuối Ngưng Khí |
| 3 | Trúc Cơ 1–2 | Độ kiếp lần đầu (hướng dẫn từng bước); phi kiếm; linh thú; **chọn Thuận / Nghịch Tu**; **chợ bán** (Q56); Luận Kiếm Đài (tỉ thí an toàn) | Đột phá lớn đầu tiên; bán món đầu tiên |
| 4 | Trúc Cơ 3–4 | **PK mở từ Trúc Cơ 3** (dưới mức này không bị tấn công); Vực Ngoại Chiến Trường; sự kiện sống sót B207 | Lần đầu bị PK / trả thù |
| 5 | Trúc Cơ 5–6 | **Lập gia tộc từ Trúc Cơ 5** (Gia Tộc Lệnh mua ở shop gia tộc); cường hóa trên +8 (vũ khí phát sáng); Thông Thiên Tháp | Cường hóa sáng / xịt |
| 6–7 | Trúc Cơ 7–9 | Boss thế giới Hỏa Thú lão tổ (B205) theo lịch cuối tuần; **đấu giá gia tộc** đồ boss; quà đăng nhập ngày 7; kết thúc sự kiện mở server (đua top) | Cả server đánh boss; chia tiền đấu giá |
| 8–14 | Kết Đan | Nghề phụ, động phủ, Chân Truyền, Tu Ma Hải, Cổ Thần Chi Địa lớp 1 | — |

### 3b.4 Đo và chỉnh

Theo dõi tỉ lệ bỏ game ở từng bước tân thủ và từng mốc trên (file 24). Bước nào bỏ nhiều thì rút gọn hoặc lùi tính năng sang sau.

## 4. Chính tuyến GĐ1

Mỗi nhiệm vụ chính tuyến mở đúng tính năng ở file 02, mục 5. Lời thoại ngắn, có các mảnh gợi mở về "Mảnh gương cổ".

| Mã | Cảnh giới | Nơi nhận | Việc làm | Mở khóa |
| --- | --- | --- | --- | --- |
| `QST_MAIN_101` | Ngưng Khí 1 | Chưởng môn | Bái kiến chưởng môn, nhận áo đệ tử | Trang phục bậc 1, cộng tiềm năng |
| `QST_MAIN_102` | Ngưng Khí 3 | Chưởng môn | Nhận lệnh bài, gặp Nhiệm Vụ Đường | Nhiệm vụ tông môn |
| `QST_MAIN_103` | Ngưng Khí 5 | Truyền Công Trưởng Lão | Học thần thông thứ 3, ra trấn nhận lừa | A03, tọa kỵ Lừa xám, chợ, truy nã |
| `QST_MAIN_104` | Ngưng Khí 7 | Linh Huyệt Dẫn Lộ | Lập đội vào bí cảnh lần đầu | Bí cảnh Linh Huyệt, nhiệm vụ tổ đội |
| `QST_MAIN_105` | Ngưng Khí 9 | Chưởng môn | Thu thập nguyên liệu Trúc Cơ Đan, nhờ Đan Phòng luyện | 1 Trúc Cơ Đan, hướng dẫn độ kiếp |
| `QST_MAIN_201` | Trúc Cơ 1 | Chưởng môn | Nhận phi kiếm gỗ, bay qua cầu treo Quyết Minh Cốc | Phi kiếm, linh thú, Luận Kiếm Đài, PK |
| `QST_MAIN_202` | Trúc Cơ 3 | Hàn Đội Trưởng | Bắt linh thú đầu tiên bằng Ngự Thú Phù | Linh thú |
| `QST_MAIN_203` | Trúc Cơ 5 | Tháp Thủ | Qua tầng 10 Thông Thiên Tháp | Tháp, cường hóa trên +8 |
| `QST_MAIN_204` | Trúc Cơ 9 | Chưởng môn | Mang Mảnh gương cổ tới Tàng Kinh Các; gương lóe sáng, sách cổ ghi "kính chủ…" rồi mờ đi | Gợi mở cốt truyện, 1 Ngưng Đan Hoàn |
| `QST_MAIN_301` | Kết Đan 1 | Chưởng môn | Khảo hạch Chân Truyền: đánh phân thân của trưởng lão | Chọn Chân Truyền |
| `QST_MAIN_302` | Kết Đan 1 | Gia Tộc Điện | Lập hoặc gia nhập gia tộc | Gia tộc |
| `QST_MAIN_303` | Kết Đan 2 | Dược Sư Lạc Hà | Luyện viên đan đầu tiên trong động phủ | Động phủ, luyện đan cấp 2 |
| `QST_MAIN_304` | Kết Đan 5 | Thiên Cơ Sứ | Tham gia boss thế giới lần đầu | Boss thế giới |
| `QST_MAIN_305` | Kết Đan 9 | Chưởng môn | Chuẩn bị Hóa Anh Đan | 1 Hóa Anh Đan |
| `QST_MAIN_401` | Nguyên Anh 1 | Tông Chiến Lệnh Sứ | Đăng ký tông chiến | Tông chiến, trưởng lão gia tộc |
| `QST_MAIN_402` | Nguyên Anh 4 | Ngũ Hành Huyễn Cảnh Sứ | Qua phó bản tổ đội lần đầu | Phó bản Ngũ Hành |
| `QST_MAIN_403` | Nguyên Anh 9 | Chưởng môn | Đêm giông, gương phát sáng chiếu ra bóng một người lạ rồi tắt | Gợi mở, 1 Hóa Thần Đan |
| `QST_MAIN_501` | Hóa Thần 1 | Thừa Tướng | Bái kiến triều đình Thiên Đô | Thiên Đô, điều kiện gia tộc cấp 4 |
| `QST_MAIN_502` | Hóa Thần 3 | Chiến Vực Tướng Quân | Giữ cứ điểm ở Chiến Vực 5 phút | Huyết Hoang Chiến Vực |
| `QST_MAIN_503` | Hóa Thần 5 | Âm Dương Sư | Vào U Minh Quỷ Vực lần đầu | Map VIP U Minh |
| `QST_MAIN_601` | Anh Biến 1 | Luyện Khí Sư Thiên Đô | Đục lỗ khảm thứ 3 | Lỗ khảm thứ 3, map Anh Biến |
| `QST_MAIN_602` | Anh Biến 9 | Chưởng môn | Gương nứt thêm một đường, hiện chữ "Thiên…" | Gợi mở, 1 Vấn Đỉnh Đan |
| `QST_MAIN_701` | Vấn Đỉnh 1 | Thiên Cơ Các Chủ | Chuẩn bị đón Thiên Khiển | Boss Thiên Khiển |
| `QST_MAIN_709` | Vấn Đỉnh 9 | Thiên Cơ Các Chủ | Gương lơ lửng, nói "Chưa đến lúc" | Trần GĐ1, mở hệ Tiên Duyên (file 08) |

## 5. Nhiệm vụ tông môn hằng ngày

- Nhận ở Nhiệm Vụ Đường Chấp Sự. Mỗi lượt rút ngẫu nhiên một dạng, mục tiêu theo bãi quái phù hợp cảnh giới.
- **Làm mới nhiệm vụ** (đổi dạng khác): miễn phí 3 lần mỗi ngày, sau đó 5 LN khóa mỗi lần.
- **Hoàn thành nhanh**: từ ngày thứ 8 tính từ khi mở tính năng, được dùng 10 LN khóa để hoàn thành 1 lượt, nhận 80% thưởng.

| Dạng | Ví dụ | Tỉ lệ rút |
| --- | --- | --- |
| Diệt yêu | Hạ 30 Linh Hầu | 35% |
| Thu thập | Nhặt 10 Lá Trúc Linh | 25% |
| Giao đồ | Nộp 5 Hồi Huyết Đan cấp 2 | 15% |
| Tuần tra | Đi tới 3 điểm trong Mê Vụ Lâm | 15% |
| Đưa thư | Mang thư tới Luyện Khí Sư ở Hằng Nhạc Trấn | 10% |

## 6. Truy nã

- Bảng Truy Nã ở mỗi thành. Mỗi ngày bảng có 8 lệnh, người chơi nhận 5.
- Mục tiêu là **tinh anh có tên riêng** (ví dụ "Phong Lang Đầu Đàn") xuất hiện ở bãi đã định trong 20 phút sau khi nhận. Chỉ người nhận (và tổ đội) thấy và đánh được.

## 7. Nhiệm vụ tổ đội hằng ngày

Tổ đội là trọng tâm gắn kết. Nhiệm vụ chỉ nhận khi đội có ít nhất 3 người; cả đội cùng nhận, cùng tiến độ.

| Dạng | Mô tả |
| --- | --- |
| Hội săn yêu | Cả đội hạ 100 quái ở cùng một bãi |
| Diệt thủ lĩnh | Cả đội hạ thủ lĩnh bãi được chỉ định (thủ lĩnh riêng của đội, xuất hiện ngay) |
| Hộ tống thương đoàn | Hộ tống xe hàng NPC qua 2 map, quái phục kích 3 đợt |
| Bí cảnh | Qua 1 lần Bí cảnh Linh Huyệt |
| Ngũ hành tề tụ | Đội có ít nhất 3 hệ khác nhau cùng hạ 50 quái (thưởng ×1,5) |

## 8. Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Bỏ nhiệm vụ hằng ngày | Mất lượt đó, không hoàn |
| Túi đầy khi trả nhiệm vụ | Thưởng vào thư |
| Vật phẩm nhiệm vụ | Khóa, không bán, không vứt; bỏ nhiệm vụ thì tự xóa |
| Tổ đội giết quái | Mọi thành viên trong bán kính 15 ô đều được tính tiến độ `GIET` |
| Rời đội giữa nhiệm vụ tổ đội | Người rời mất tiến độ, đội vẫn tiếp tục nếu còn ít nhất 3 người; dưới 3 người thì tạm dừng đến khi đủ |
| Đổi ngày khi đang làm | Lượt đang làm được hoàn thành trong ngày cũ; lượt mới tính ngày mới |
| NPC hộ tống chết | Thất bại, được nhận lại ngay (không mất lượt) |
| Đổi phái | GĐ1 không cho đổi phái |

## 9. Đề xuất bảng dữ liệu

| Bảng | Cột chính |
| --- | --- |
| `npc` | `npc_id`, `ten`, `chuc_nang`, `map_id`, `x`, `y`, `huong`, `sprite`, `cau_chao_1..3`, `shop_id` |
| `quest` | `quest_id`, `loai`, `ten`, `canh_gioi_yc`, `npc_nhan`, `npc_tra`, `quest_truoc`, `thuong_tv_heso`, `thuong_lt_heso`, `thuong_item`, `mo_khoa` |
| `quest_step` | `quest_id`, `buoc`, `dang`, `tham_so` (JSON), `loi_thoai` |
| `player_quest` | `player_id`, `quest_id`, `buoc`, `tien_do`, `trang_thai`, `ngay` |

## 10. Tiêu chí hoàn thành

- [ ] NPC đặt đúng tọa độ, hướng, biểu tượng trên đầu, quay về phía người chơi khi nói chuyện.
- [ ] 9 dạng bước nhiệm vụ chạy từ dữ liệu.
- [ ] Tân thủ 12 bước có lớp hướng dẫn.
- [ ] Chính tuyến mở đúng tính năng ở file 02.
- [ ] Nhiệm vụ ngày: tông môn, truy nã, tổ đội; làm mới; hoàn thành nhanh; reset 0h.
- [ ] Thưởng tính theo công thức mục 2.2.
- [ ] Tự đi tới nơi làm nhiệm vụ.

## v11 (12/12/2026) – Ba tàn hồn dẫn đường (Q71)
- Dữ liệu: `tan_hon.csv` (3 tàn hồn) và `tan_hon_loi.csv` (16 câu).
- Mỗi lần mở tính năng theo mục 3b, tàn hồn nói 1 câu, tối đa 2 dòng, kèm nút mở đúng trang cẩm nang (`trang_cam_nang`).
- **Ngọc bội:** dẫn từ Ngưng Khí tới Kết Đan rồi tiêu tan.
- **Tướng hồn Vực Ngoại:** dẫn ở Trúc Cơ – Kết Đan, nhờ người chơi tìm thân xác.
- **Lão quái:** gặp ở Nguyên Anh, là nhiệm vụ lật mặt kẻ muốn đoạt xá. Nhận mù thì chỉ trừ tạm 1 ngày tu vi.
