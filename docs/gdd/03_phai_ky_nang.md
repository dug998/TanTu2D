# 03 – Tông phái, kỹ năng, ngoại hình nhân vật

> **v9:** bản sắc 5 phái đo bằng mô phỏng (file 42): Kim đơn mục tiêu, Hỏa dọn quái, Thổ chịu đòn + khống chế, Thủy khống chế, Mộc hỗ trợ. Effect đã chỉnh có ghi chú 'v9:' trong `effect.csv`; hệ số đánh thường `sect.danh_thuong_bp`, tốc chạy `sect.toc_chay_bp`. Mỗi phái có 2 combo + 5 phản ứng tương sinh (file 43, `combo.csv`).
>
> **v8:** tiềm năng `POT_THAN` hiển thị là **Ngộ Tính** (mã giữ nguyên) để không trùng hệ Thần Thức. Tông môn thiết kế đầy đủ ở file 36; thần thông biến hóa theo Ý Cảnh ở `skill_dao.csv` (file 37). Icon kỹ năng vẽ 32×32 hiển thị 64 (thẻ cũ ghi 48 px là sai, đã sửa).
>
> **v7:** bỏ "bí tịch" (70 vật phẩm chưa từng tồn tại). Học kỹ năng bằng cống hiến ở Truyền Công Trưởng Lão, giá ở cột `hoc_phi_conghien` của `skill.csv`. Trang phục cảnh giới: `data/outfit.csv`; chức vị tông: `data/sect_rank.csv`.


> **v6:** số liệu và luật chuẩn nằm trong CSV theo file 32 (`data/skill.csv, effect.csv, buff.csv, summon.csv`). Bảng trong file này để đọc và giải thích; khi khác CSV thì CSV đúng. Luồng xử lý và trường hợp biên: file 33 mục 1.


> Phụ thuộc: 00, 01, 02. Được dùng bởi: 04, 06, 11, 13, 22.
> Dữ liệu: `data/skill.csv` (mọi kỹ năng), `data/sect.csv`.
> Đơn vị tầm đánh: **ô** = 1 tile 64 px. Thời gian tính bằng giây.

## 1. Tổng quan 5 phái

| Mã | Tên | Hệ | Kiểu đánh | Vai trò | Vũ khí | Tiềm năng chính | Độ khó |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `SECT_KIM` | Thiên Phong Kiếm Tông | Kim | Cận chiến | Sát thương đơn mục tiêu, bạo kích, xuyên thủ | Kiếm | Lực Đạo | Trung bình |
| `SECT_THO` | Hậu Thổ Tông | Thổ | Cận chiến | Chống chịu, khống chế, bảo vệ đội | Chùy + thuẫn | Lực Đạo, Căn Cốt | Dễ |
| `SECT_HOA` | Xích Viêm Môn | Hỏa | Cận chiến | Bùng nổ diện rộng quanh mình | Hộ thủ (găng lửa) | Lực Đạo | Khó |
| `SECT_THUY` | Huyền Băng Cung | Thủy | Tầm xa | Khống chế diện rộng, làm chậm, đóng băng | Quạt ngọc | Ngộ Tính | Trung bình |
| `SECT_MOC` | Thanh Mộc Cốc | Mộc | Tầm xa | Hồi phục, độc, trói chân, triệu hồi | Trượng gỗ | Ngộ Tính | Trung bình |

Vòng khắc: Kim → Mộc → Thổ → Thủy → Hỏa → Kim (khắc +25%, bị khắc −25%, xem 01).

**Thiết kế cân bằng PvP 5 phái:** mỗi phái khắc 1 phái và bị 1 phái khắc. Kiểu đánh được trộn để mỗi cặp khắc có lối chơi khác nhau: Kim (cận) khắc Mộc (xa, máu giấy); Mộc (độc, trói) khắc Thổ (tank chậm); Thổ (khống chế, lao tới) khắc Thủy (xa); Thủy (đóng băng) khắc Hỏa (phải áp sát); Hỏa (diện rộng) khắc Kim.

## 2. Hệ thống kỹ năng

### 2.1 Cấu trúc

Mỗi phái có 9 thần thông (chủ động) và 5 công pháp (bị động). Người chơi dùng **8 thần thông + 4 công pháp**:

| Ô | Loại | Mở ở | Ghi chú |
| --- | --- | --- | --- |
| A01 | Thần thông cơ bản | Ngưng Khí 1 | Đòn đánh chính, hồi chiêu ngắn |
| A02 | Thần thông | Ngưng Khí 1 | Diện rộng hoặc hỗ trợ |
| A03 | Thần thông di chuyển | Ngưng Khí 5 | Lướt hoặc dịch chuyển |
| A04 | Thần thông | Trúc Cơ 1 | |
| A05 | Thần thông | Trúc Cơ 5 | Phòng thủ hoặc buff |
| A06a / A06b | Thần thông Chân Truyền | Kết Đan 1 | Chọn 1 trong 2 |
| A07 | Thần thông mạnh | Nguyên Anh 1 | |
| A08 | Tuyệt kỹ | Hóa Thần 1 | |
| P01 | Công pháp | Ngưng Khí 3 | |
| P02 | Công pháp | Trúc Cơ 1 | |
| P03a / P03b | Công pháp Chân Truyền | Kết Đan 1 | Đi kèm A06 cùng chữ cái |
| P04 | Công pháp | Anh Biến 1 | |

### 2.2 Chân Truyền (2 hướng mỗi phái)

- Đến Kết Đan 1, nhiệm vụ tông phái cho chọn 1 trong 2 hướng Chân Truyền. Mỗi hướng mở 1 thần thông (A06) và 1 công pháp (P03).
- Đổi hướng bằng `ITM_CHUYENCHANTRUYEN` (Chuyển Chân Truyền Lệnh): hoàn toàn bộ điểm kỹ năng đã cộng vào A06 và P03.
- Danh hiệu hiển thị theo hướng, ví dụ "Kiếm Tâm chân truyền".

### 2.3 Cấp kỹ năng

- Mỗi kỹ năng có cấp 1–10. Hệ số tăng đều từ cấp 1 đến cấp 10 (nội suy tuyến tính giữa 2 số ghi trong bảng).
- **Điểm kỹ năng:** +1 mỗi tầng, +3 mỗi lần đột phá đại cảnh giới. Tổng ở Vấn Đỉnh 9: 63 + 18 = **81 điểm**. Muốn đầy 12 kỹ năng đang dùng cần 120 điểm, nên người chơi phải chọn kỹ năng nào nâng trước.
- **Cấp tối đa theo cảnh giới:** `min(10, R + 3)`. Ngưng Khí: 4, Trúc Cơ: 5, Kết Đan: 6, Nguyên Anh: 7, Hóa Thần: 8, Anh Biến: 9, Vấn Đỉnh: 10.
- **Sách:**

| Mốc | Cần | Nguồn |
| --- | --- | --- |
| Học (cấp 1) | Bí tịch của kỹ năng đó | Đan phòng tông môn, đổi bằng cống hiến |
| Lên cấp 5 | 1 `ITM_TANQUYEN_TRUNG` (Tàn quyển trung, ghép từ 10 mảnh) | Mảnh rơi từ quái, truy nã, Thông Thiên Tháp |
| Lên cấp 8 | 1 `ITM_TANQUYEN_THUONG` (Tàn quyển thượng) | Boss thế giới, bí cảnh, tông chiến |

- Tẩy điểm kỹ năng: `PIL_TAYTUY` tẩy cả tiềm năng và kỹ năng (xem 01).

### 2.4 Quy ước tiêu hao và hồi chiêu

- Linh lực tiêu hao tính theo % Linh lực tối đa, để không phải chỉnh lại khi lên cấp: A01 2%, A02 4%, A03 3%, A04 5%, A05 6%, A06 8%, A07 10%, A08 12%.
- Hồi chiêu không giảm theo cấp kỹ năng (giữ nhịp PvP ổn định). Giảm hồi chiêu chỉ đến từ công pháp và trang bị, tối đa 30%.
- Khống chế (choáng, đóng băng, trói) lên boss: tự đổi thành làm chậm 50% cùng thời gian. Lên người chơi: dính khống chế cùng loại liên tiếp trong 10 giây thì thời gian giảm một nửa, lần ba miễn nhiễm (chi tiết ở file 20).

### 2.5 Cột trong bảng kỹ năng

`Mã` · `Tên` · `Mở` · `Dạng` (Đơn, Thẳng, Nón, Tròn quanh mình, Tròn tại điểm, Lướt, Buff, Hồi, Triệu hồi) · `Tầm` (ô) · `Vùng` · `Hệ số` cấp 1 → 10 (% Công) · `CD` (giây) · `Hiệu ứng thêm` · `VFX`.

### 2.6 Chọn mục tiêu, ngắt chiêu, va chạm

| Mục | Quy tắc |
| --- | --- |
| Tự chọn mục tiêu | Ưu tiên: mục tiêu đang chọn → kẻ đang đánh mình → kẻ gần nhất trong tầm của chiêu. Khi treo máy thêm luật ở file 20 |
| Chạm để chọn | Chạm vào quái hoặc người để khóa mục tiêu. Chạm ra chỗ trống để bỏ khóa |
| Chiêu vùng tại điểm | Mặc định đặt vào mục tiêu đang khóa. Giữ nút chiêu để kéo vòng ngắm, thả tay để dùng |
| Ngắt chiêu | Chỉ chiêu có vận chiêu (ví dụ Nhất Kiếm Phá Không) mới bị ngắt, do choáng, đóng băng hoặc đẩy lùi. Bị ngắt thì vào hồi chiêu một nửa, hoàn 50% Linh lực |
| Lướt gặp tường | Dừng ở ô trống cuối cùng trước tường. Không lướt xuyên tường, không lướt vào ô vật cản |
| Lướt vào vùng an toàn | Không gây sát thương trong vùng an toàn |
| Đẩy lùi | Không đẩy qua tường. Boss không bị đẩy lùi |
| Vật triệu hồi | Mỗi người tối đa 1 vật triệu hồi cùng loại. Vật triệu hồi nhận buff đội nhưng không nhận buff từ vật phẩm. Chủ chết thì vật triệu hồi biến mất |
| Hồi sinh (Khô Mộc Phùng Xuân) | Dùng được ở map thường, bí cảnh, boss. Trong tông chiến và Luận Kiếm Đài chỉ có hiệu ứng hồi bản thân |
| Khu an toàn | Không dùng được chiêu gây sát thương. Chiêu hồi và buff vẫn dùng được |

### 2.7 Phím tắt và thời điểm tính sát thương

- Thanh kỹ năng có **8 ô** chia 2 trang (người chơi vuốt để đổi trang) và 1 nút đánh thường lớn. Công pháp bị động không chiếm ô.
- 2 ô vật phẩm nhanh (thuốc HP, thuốc MP).
- Mỗi chiêu có cột `frame_trung` trong `skill.csv`: frame thứ mấy của animation thì server tính sát thương. Mặc định: đánh thường frame 3/4, chiêu thi triển frame 4/6. Số bay xuất hiện đúng lúc đó.
- Chiêu nhiều lần đánh (ví dụ 5 × 40%) chia đều thời gian hiệu lực.

### 2.8 Âm thanh

Mỗi chiêu có 2 âm: lúc bắt đầu thi triển và lúc trúng. Đặt tên theo mã: `SFX_<mã kỹ năng>_CAST`, `SFX_<mã kỹ năng>_HIT`. Danh sách đầy đủ và phong cách âm ở file 22.

## 3. Thiên Phong Kiếm Tông (Kim)

> Kiếm tu cận chiến. Lối chơi: áp sát, phá giáp, kết liễu một mục tiêu bằng đòn bạo kích lớn.
> Hai hướng Chân Truyền: **Kiếm Tâm** (dồn một mục tiêu) và **Kiếm Trận** (diện rộng, treo quái nhanh).

| Mã | Tên | Mở | Dạng | Tầm | Vùng | Hệ số | CD | Hiệu ứng thêm | VFX |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `SKL_KIM_A01` | Phong Nhận Trảm | LK1 | Đơn | 1,5 | — | 120 → 165% | 1,5 | — | Vệt chém vàng kim 3 frame |
| `SKL_KIM_A02` | Kiếm Khí Tung Hoành | LK1 | Thẳng | 3 | Rộng 1 | 140 → 200% | 5 | Xuyên qua mọi mục tiêu trên đường | Lưỡi kiếm khí bay thẳng, đuôi sáng |
| `SKL_KIM_A03` | Lưu Quang Bộ | LK5 | Lướt | 4 | — | 100 → 145% | 10 | Miễn khống chế khi lướt; gây sát thương mục tiêu đầu tiên chạm phải | Bóng mờ 3 ảnh theo sau |
| `SKL_KIM_A04` | Phá Giáp Kiếm | TC1 | Đơn | 1,5 | — | 180 → 260% | 12 | Giảm Thủ mục tiêu 15% → 25% trong 6 giây | Kiếm đâm, mảnh giáp vỡ bắn ra |
| `SKL_KIM_A05` | Vạn Kiếm Quy Tông | TC5 | Tròn tại điểm | 4 | Bán kính 2 | 5 × (40 → 58%) | 20 | 5 thanh kiếm rơi lần lượt trong 1 giây | Kiếm vàng rơi từ trên xuống |
| `SKL_KIM_A06a` | Kiếm Tâm Thông Minh | KĐ1 · Kiếm Tâm | Buff | — | Bản thân | — | 40 | 8 giây: +20% bạo kích; đánh thường chém 2 lần (lần 2 gây 50 → 80%) | Hào quang kiếm xoay quanh người |
| `SKL_KIM_A06b` | Thiên Phong Kiếm Trận | KĐ1 · Kiếm Trận | Tròn quanh mình | — | Bán kính 3 | 6 × (60 → 90%) | 30 | Trận tồn tại 6 giây, mỗi giây gây sát thương một lần | Vòng trận kiếm 8 thanh xoay dưới chân |
| `SKL_KIM_A07` | Nhất Kiếm Phá Không | NA1 | Đơn | 2 | — | 350 → 500% | 25 | Vận chiêu 0,8 giây; bỏ qua thêm 30% Thủ | Kiếm khí dài cả màn hình, rung màn hình nhẹ |
| `SKL_KIM_A08` | Kiếm Ý Thiên Phong | HT1 | Nón | 4 | 90° | 260 → 380% | 35 | Gây chảy máu 3% HP tối đa mỗi giây trong 5 giây (không áp lên boss) | Quạt kiếm khí hình rẻ quạt |
| `SKL_KIM_P01` | Kim Cốt Quyết | LK3 | Bị động | — | — | +2 → +12% Công | — | — | — |
| `SKL_KIM_P02` | Phong Hành Quyết | TC1 | Bị động | — | — | +1 → +8% Bạo kích | — | — | — |
| `SKL_KIM_P03a` | Kiếm Tâm Quyết | KĐ1 · Kiếm Tâm | Bị động | — | — | +20 → +40% Bạo thương | — | — | — |
| `SKL_KIM_P03b` | Kiếm Trận Quyết | KĐ1 · Kiếm Trận | Bị động | — | — | Kỹ năng diện rộng +10 → +25% sát thương | — | — | — |
| `SKL_KIM_P04` | Phá Phong Quyết | AB1 | Bị động | — | — | +3 → +15% Xuyên thủ | — | — | — |

## 4. Hậu Thổ Tông (Thổ)

> Tank cận chiến. Lối chơi: lao vào, khiêu khích, giữ quái và che chắn đồng đội.
> Hai hướng Chân Truyền: **Kim Cang** (chống chịu tối đa) và **Thạch Trận** (khống chế bằng trận pháp).

| Mã | Tên | Mở | Dạng | Tầm | Vùng | Hệ số | CD | Hiệu ứng thêm | VFX |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `SKL_THO_A01` | Phá Sơn Chùy | LK1 | Đơn | 1,5 | — | 110 → 150% | 1,5 | Khiêu khích quái 3 giây | Chùy đập, bụi đất tung |
| `SKL_THO_A02` | Địa Chấn | LK1 | Tròn quanh mình | — | Bán kính 2 | 130 → 180% | 6 | Làm chậm 30% trong 2 giây | Vết nứt đất tỏa tròn |
| `SKL_THO_A03` | Sơn Hà Xung | LK5 | Lướt | 4 | — | 120 → 170% | 14 | Đẩy lùi 1 ô và choáng 1 → 1,5 giây | Lao tới, đá vụn bay theo |
| `SKL_THO_A04` | Thạch Giáp Thuật | TC1 | Buff | — | Bản thân | — | 20 | +20 → +40% Thủ trong 8 giây | Lớp giáp đá bọc người |
| `SKL_THO_A05` | Hậu Thổ Kết Giới | TC5 | Tròn quanh mình | — | Bán kính 3 | — | 35 | Kết giới 8 giây: đồng đội bên trong giảm 10 → 20% sát thương nhận | Vòng sáng nâu vàng, hoa văn đất |
| `SKL_THO_A06a` | Kim Cang Bất Hoại | KĐ1 · Kim Cang | Buff | — | Bản thân + bán kính 4 | — | 45 | 6 giây: giảm 40 → 60% sát thương nhận; khiêu khích mọi quái trong bán kính 4 | Thân hóa vàng đồng, ánh kim |
| `SKL_THO_A06b` | Bát Môn Thổ Trận | KĐ1 · Thạch Trận | Tròn tại điểm | 4 | Bán kính 3 | 7 × (50 → 80%) | 30 | Kẻ địch trong trận bị chậm 40% | Trận bát quái bằng đá nổi lên |
| `SKL_THO_A07` | Liệt Địa Quyết | NA1 | Thẳng | 5 | Rộng 1,5 | 280 → 400% | 25 | Choáng 1 giây | Đất nứt thành đường, đá nhọn trồi lên |
| `SKL_THO_A08` | Thái Sơn Áp Đỉnh | HT1 | Tròn tại điểm | 5 | Bán kính 2,5 | 320 → 450% | 40 | Nhảy tới điểm chọn; choáng 1,5 giây | Bóng núi rơi xuống, rung màn hình |
| `SKL_THO_P01` | Hậu Thổ Thân | LK3 | Bị động | — | — | +3 → +15% Thủ | — | — | — |
| `SKL_THO_P02` | Bàn Thạch Quyết | TC1 | Bị động | — | — | +2 → +10% HP tối đa | — | — | — |
| `SKL_THO_P03a` | Kim Cang Quyết | KĐ1 · Kim Cang | Bị động | — | — | +5 → +15% Giảm sát thương nhận | — | — | — |
| `SKL_THO_P03b` | Thạch Trận Quyết | KĐ1 · Thạch Trận | Bị động | — | — | Thời gian khống chế +15 → +30%; trận +0,5 ô bán kính | — | — | — |
| `SKL_THO_P04` | Phản Chấn Quyết | AB1 | Bị động | — | — | Phản lại 5 → 20% sát thương cận chiến nhận | — | — | — |

## 5. Xích Viêm Môn (Hỏa)

> Cận chiến bùng nổ. Lối chơi: lao vào giữa đám quái, nổ diện rộng, thiêu đốt. Máu trung bình nên cần biết rút.
> Hai hướng Chân Truyền: **Liệt Diễm** (bùng nổ cận chiến) và **Phù Hỏa** (ném phù lửa tầm trung).

| Mã | Tên | Mở | Dạng | Tầm | Vùng | Hệ số | CD | Hiệu ứng thêm | VFX |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `SKL_HOA_A01` | Liệt Hỏa Quyền | LK1 | Đơn | 1,5 | — | 115 → 160% | 1,5 | — | Nắm đấm bốc lửa |
| `SKL_HOA_A02` | Viêm Bạo | LK1 | Tròn quanh mình | — | Bán kính 1,5 | 140 → 195% | 6 | Thiêu đốt 20 → 35% Công mỗi giây trong 3 giây | Vụ nổ lửa tròn |
| `SKL_HOA_A03` | Hỏa Vân Bộ | LK5 | Lướt | 4 | — | — | 12 | Để lại vệt lửa 3 giây, mỗi giây 30 → 45% | Vệt lửa trên đất |
| `SKL_HOA_A04` | Phần Thiên Chưởng | TC1 | Nón | 3 | 120° | 170 → 240% | 12 | — | Chưởng lửa hình quạt |
| `SKL_HOA_A05` | Xích Viêm Hộ Thể | TC5 | Buff | — | Bản thân | — | 35 | 10 giây: +10 → +20% Công; kẻ địch đánh cận chiến vào mình bị thiêu 40 → 60% Công mỗi giây | Lửa bao quanh người |
| `SKL_HOA_A06a` | Hỏa Thần Giáng Thế | KĐ1 · Liệt Diễm | Buff | — | Bản thân | — | 50 | 8 giây: +25 → +40% sát thương; đánh thường nổ bán kính 1 | Tóc và áo bốc lửa, hình bóng hỏa thần sau lưng |
| `SKL_HOA_A06b` | Thiên Hỏa Phù Trận | KĐ1 · Phù Hỏa | Tròn tại điểm | 5 | 3 phù, mỗi phù bán kính 1,5 | 3 × (150 → 220%) | 25 | Ba lá phù rơi ở 3 điểm quanh mục tiêu | Phù vàng chữ đỏ bay ra rồi nổ |
| `SKL_HOA_A07` | Hỏa Long Quyển | NA1 | Tròn quanh mình | — | Bán kính 2 | 8 × (50 → 70%) | 28 | Lốc lửa 4 giây, mỗi 0,5 giây gây sát thương, kéo nhẹ kẻ địch vào tâm | Lốc lửa xoáy hình rồng |
| `SKL_HOA_A08` | Phần Thiên Diệt Địa | HT1 | Tròn tại điểm | 4 | Bán kính 3 | 350 → 500% | 45 | Nhảy vọt tới điểm; để lại biển lửa 4 giây (mỗi giây 40%) | Thiên thạch lửa, rung màn hình |
| `SKL_HOA_P01` | Xích Hỏa Căn | LK3 | Bị động | — | — | +2 → +12% Công | — | — | — |
| `SKL_HOA_P02` | Viêm Tâm Quyết | TC1 | Bị động | — | — | Mục tiêu đang bị thiêu nhận thêm 5 → 15% sát thương từ mình | — | — | — |
| `SKL_HOA_P03a` | Liệt Diễm Quyết | KĐ1 · Liệt Diễm | Bị động | — | — | +3 → +12% Bạo kích, +10 → +25% Bạo thương | — | — | — |
| `SKL_HOA_P03b` | Phù Hỏa Quyết | KĐ1 · Phù Hỏa | Bị động | — | — | Kỹ năng tầm xa +1 ô; sát thương phù gây thiêu đốt 2 giây | — | — | — |
| `SKL_HOA_P04` | Bất Diệt Hỏa | AB1 | Bị động | — | — | +2 → +6% Hút huyết | — | — | — |

## 6. Huyền Băng Cung (Thủy)

> Tầm xa khống chế. Lối chơi: giữ khoảng cách, làm chậm và đóng băng, gom quái để đánh diện rộng.
> Hai hướng Chân Truyền: **Hàn Nguyệt** (sát thương diện rộng) và **Thủy Kính** (khống chế, hỗ trợ đội).

| Mã | Tên | Mở | Dạng | Tầm | Vùng | Hệ số | CD | Hiệu ứng thêm | VFX |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `SKL_THUY_A01` | Băng Phách Châm | LK1 | Đơn | 5 | — | 110 → 155% | 1,5 | — | Kim băng bay thẳng |
| `SKL_THUY_A02` | Hàn Băng Toàn | LK1 | Tròn tại điểm | 5 | Bán kính 1,5 | 130 → 180% | 6 | Làm chậm 25% trong 2 giây | Xoáy băng nhỏ |
| `SKL_THUY_A03` | Thủy Ảnh Độn | LK5 | Lướt | 4 (lùi lại) | — | — | 12 | Để lại vùng băng làm chậm 40% trong 3 giây | Bóng nước tan ra |
| `SKL_THUY_A04` | Băng Phong | TC1 | Đơn | 5 | — | 150 → 210% | 16 | Đóng băng 1,5 → 2,5 giây | Khối băng bọc mục tiêu |
| `SKL_THUY_A05` | Huyền Băng Thuẫn | TC5 | Buff | — | Bản thân | Khiên = 250 → 380% Công | 30 | Khiên 8 giây; khi vỡ, đóng băng kẻ địch trong 1,5 ô trong 1 giây | Khiên băng lục giác |
| `SKL_THUY_A06a` | Hàn Nguyệt Lưu Ly | KĐ1 · Hàn Nguyệt | Tròn tại điểm | 5 | Bán kính 3 | 5 × (70 → 105%) | 30 | Mưa băng 5 giây | Trăng lạnh trên cao, mưa mảnh băng |
| `SKL_THUY_A06b` | Kính Hoa Thủy Nguyệt | KĐ1 · Thủy Kính | Triệu hồi | 3 | — | — | 40 | Tạo 2 ảo ảnh hút quái 4 giây; đồng đội trong 4 ô hồi 3% Linh lực mỗi giây | 2 bản sao trong suốt như gương nước |
| `SKL_THUY_A07` | Băng Long Ngâm | NA1 | Thẳng | 6 | Rộng 2 | 300 → 430% | 28 | Làm chậm 50% trong 3 giây | Rồng băng lao thẳng |
| `SKL_THUY_A08` | Vạn Lý Băng Phong | HT1 | Tròn quanh mình | — | Bán kính 3,5 | 280 → 400% | 45 | Đóng băng 1,5 giây | Mặt đất đóng băng tỏa rộng, gai băng trồi lên |
| `SKL_THUY_P01` | Huyền Thủy Tâm | LK3 | Bị động | — | — | +3 → +15% Linh lực tối đa, +1 → +5% hồi Linh lực | — | — | — |
| `SKL_THUY_P02` | Hàn Khí Quyết | TC1 | Bị động | — | — | Mục tiêu đang bị chậm hoặc đóng băng nhận thêm 5 → 15% sát thương từ mình | — | — | — |
| `SKL_THUY_P03a` | Hàn Nguyệt Quyết | KĐ1 · Hàn Nguyệt | Bị động | — | — | Kỹ năng diện rộng +10 → +25% sát thương | — | — | — |
| `SKL_THUY_P03b` | Thủy Kính Quyết | KĐ1 · Thủy Kính | Bị động | — | — | Thời gian khống chế +15 → +30%; giảm 10% hồi chiêu | — | — | — |
| `SKL_THUY_P04` | Băng Tâm Quyết | AB1 | Bị động | — | — | Khi HP dưới 30%, tự tạo khiên 15 → 30% HP tối đa (hồi 90 giây) | — | — | — |

## 7. Thanh Mộc Cốc (Mộc)

> Tầm xa hỗ trợ. Lối chơi: hồi máu đội, rải độc, trói chân, triệu hồi Mộc linh. Treo một mình chậm hơn nhưng được mọi tổ đội săn đón.
> Hai hướng Chân Truyền: **Dược Vương** (hồi phục) và **Độc Tôn** (độc, sát thương theo thời gian).

| Mã | Tên | Mở | Dạng | Tầm | Vùng | Hệ số | CD | Hiệu ứng thêm | VFX |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `SKL_MOC_A01` | Thanh Đằng Tiễn | LK1 | Đơn | 5 | — | 110 → 155% | 1,5 | — | Mũi tên dây leo xanh |
| `SKL_MOC_A02` | Hồi Xuân Thuật | LK1 | Hồi | 5 | 1 đồng đội hoặc bản thân | Hồi 150 → 250% Công | 6 | — | Lá xanh xoay, hạt sáng bay lên |
| `SKL_MOC_A03` | Triền Đằng | LK5 | Đơn | 5 | — | 100 → 140% | 12 | Trói chân 2 → 3 giây | Dây leo quấn chân |
| `SKL_MOC_A04` | Vạn Độc Chướng | TC1 | Tròn tại điểm | 5 | Bán kính 2 | 6 × (35 → 55%) | 15 | Vùng độc 6 giây | Sương tím xanh, bong bóng độc |
| `SKL_MOC_A05` | Thanh Mộc Hộ Thể | TC5 | Buff | — | Cả đội trong 4 ô | Khiên = 200 → 320% Công | 30 | Khiên 8 giây | Vỏ cây trong suốt bọc người |
| `SKL_MOC_A06a` | Sinh Sinh Bất Tức | KĐ1 · Dược Vương | Hồi | — | Cả đội trong 5 ô | 10 × (40 → 65% Công) | 40 | Hồi mỗi giây trong 10 giây | Cây sinh mệnh mọc dưới chân |
| `SKL_MOC_A06b` | Vạn Cổ Phệ Tâm | KĐ1 · Độc Tôn | Đơn | 5 | — | Mỗi tầng 20 → 30% mỗi giây | 25 | Gắn 1 tầng độc, tối đa 5 tầng, kéo dài 8 giây; đánh thường cũng cộng tầng | Cổ trùng tím bám lên mục tiêu |
| `SKL_MOC_A07` | Mộc Linh Hóa Thân | NA1 | Triệu hồi | 2 | — | — | 45 | Triệu hồi Mộc linh 15 giây, chỉ số bằng 40 → 60% của bản thân, biết đánh và chịu đòn | Người cây cao 1,5 lần nhân vật |
| `SKL_MOC_A08` | Khô Mộc Phùng Xuân | HT1 | Hồi | 5 | 1 đồng đội | — | 120 | Hồi sinh 1 đồng đội đã ngã với 30 → 50% HP. Nếu không có ai ngã: hồi bản thân 30% HP | Cành khô nở hoa, cột sáng xanh |
| `SKL_MOC_P01` | Linh Căn Thanh Mộc | LK3 | Bị động | — | — | +3 → +15% hiệu quả hồi máu | — | — | — |
| `SKL_MOC_P02` | Sinh Cơ Quyết | TC1 | Bị động | — | — | Hồi thêm 0,3 → 1,5% HP mỗi 5 giây trong chiến đấu | — | — | — |
| `SKL_MOC_P03a` | Dược Vương Quyết | KĐ1 · Dược Vương | Bị động | — | — | +15 → +30% hiệu quả hồi máu | — | — | — |
| `SKL_MOC_P03b` | Độc Tôn Quyết | KĐ1 · Độc Tôn | Bị động | — | — | Sát thương độc +15 → +35%; mục tiêu trúng độc bị giảm 20% hồi máu | — | — | — |
| `SKL_MOC_P04` | Trường Sinh Quyết | AB1 | Bị động | — | — | +4 → +20% HP tối đa | — | — | — |

## 8. Ngoại hình nhân vật

### 8.1 Quy cách sprite chung

| Mục | Quy cách |
| --- | --- |
| Phong cách | Pixel art chibi, đầu to khoảng 1/2,5 chiều cao, viền tối 1 px. Bảng màu chung ở file 22 |
| Khung vẽ | 96×96 px (để chừa chỗ cho vũ khí, hào quang). Nhân vật cao khoảng 64 px, đứng chân ở dòng 88 |
| Hướng | **1 hướng nhìn ngang (phải)**. Trái = lật ngang. Đi lên, xuống, chéo giữ hướng ngang cuối cùng. Di chuyển 8 hướng |
| Giới tính | Nam và nữ cho mỗi phái |
| Lớp vẽ | **Ghép lớp (paperdoll, chốt 11/12/2026, file 40):** thân gốc `CHR_BODY` vẽ 1 lần cho 2 giới; trang phục cảnh giới là lớp `AO` riêng (41 bộ theo `outfit.csv`), vẽ đúng khung xương thân; mũ, mặt nạ, lưng, hào quang là lớp riêng. **Vũ khí vẽ riêng** và gắn vào tay bằng điểm neo theo từng frame (mục 8.5) |

| Animation | Số frame | Tốc độ (fps) | Lặp |
| --- | --- | --- | --- |
| Đứng (idle, thở nhẹ) | 4 | 6 | Có |
| Chạy | 6 | 10 | Có |
| Đánh thường | 4 | 12 | Không |
| Thi triển (cast) | 6 | 12 | Không |
| Bị đánh | 2 | 10 | Không |
| Ngã | 4 | 8 | Không, giữ frame cuối |
| Ngồi thiền | 2 | 3 | Có |
| Cưỡi tọa kỵ / phi kiếm | 2 | 4 | Có (chỉ phần thân trên) |

### 8.2 Trang phục theo cảnh giới

Trang phục tông môn đổi theo cảnh giới (khi người chơi không mặc thời trang). Đây là cách người khác nhìn vào là biết cảnh giới.

| Bậc | Cảnh giới | Kiểu trang phục chung |
| --- | --- | --- |
| 0 | Phàm nhân | Áo vải thô màu nâu xám, quần ống túm, dép cỏ. Mọi phái giống nhau |
| 1 | Ngưng Khí – Trúc Cơ | Áo vải trơn màu phái, đai vải, không họa tiết |
| 2 | Kết Đan – Nguyên Anh | Thêm viền màu phụ, đai có khóa kim loại, họa tiết hệ ở vạt áo |
| 3 | Hóa Thần – Anh Biến | Áo khoác dài, vai có giáp hoặc lông, họa tiết thêu kim tuyến, hạt sáng nhỏ bay quanh |
| 4 | Vấn Đỉnh | Áo choàng dài chấm đất, mũ hoặc trâm cài phức tạp, viền phát sáng màu hệ |

Bảng trên là phong cách chung theo cảnh giới; danh sách bậc thật (phàm nhân + T1–T8) và mã lớp áo ở file 40 mục 3 và `outfit.csv`. Trang phục chỉ thể hiện **cảnh giới**. **Chức vị trong tông** thể hiện bằng huy hiệu và dải đai riêng (mục 9).

### 8.3 Từng phái

| Phái | Màu chính / phụ / điểm nhấn | Nam | Nữ | Dáng đứng | Đặc trưng nhận diện |
| --- | --- | --- | --- | --- | --- |
| Kim | Trắng ngà `#F2EBD9` / Vàng kim `#E8C547` / Xanh thép `#5A6B7A` | Tóc đen buộc cao đuôi ngựa, băng trán trắng | Tóc đen dài buộc nửa, trâm kiếm nhỏ | Đứng nghiêng 3/4, kiếm cầm ngược sau lưng | Tua kiếm vàng bay nhẹ khi đứng |
| Thổ | Nâu đất `#8B5E34` / Vàng cát `#D9B26F` / Đồng `#B87333` | Đầu húi cua hoặc trọc, râu ngắn, vai rộng | Tóc nâu tết hai bím, băng tay da | Đứng dạng chân, thuẫn chống đất trước người | Vai giáp đá, thân hình to hơn các phái khác khoảng 10% |
| Hỏa | Đỏ son `#C8372D` / Cam `#F28C28` / Đen than `#2B2523` | Tóc đỏ dựng ngược, áo hở một vai | Tóc đỏ buộc đuôi cao, áo ngắn tay, băng quấn cổ tay | Đứng thủ thế quyền, nhún nhẹ theo nhịp | Đốm lửa nhỏ bay lên từ hộ thủ |
| Thủy | Xanh băng `#BFE3F2` / Lam `#3FA9F5` / Bạc `#D8DEE6` | Tóc bạc ngắn rủ, áo cổ cao | Tóc lam dài thẳng, mạng che nửa mặt mỏng | Đứng thẳng, quạt xòe che ngang ngực | Hơi lạnh trắng tỏa nhẹ dưới chân |
| Mộc | Xanh lá `#4CAF50` / Xanh rêu `#6B8E4E` / Vàng nhạt `#EADFA6` | Tóc nâu xõa ngang vai, vòng lá trên đầu | Tóc xanh rêu dài cài hoa trắng | Đứng chống trượng, hơi nghiêng đầu | Lá nhỏ rơi lả tả quanh người |

### 8.5 Gắn vũ khí bằng điểm neo

- Mỗi animation nhân vật kèm file dữ liệu `anchor` ghi cho **từng frame**: tọa độ tay cầm (x, y), góc xoay vũ khí (độ), vũ khí vẽ trước hay sau thân.
- Vũ khí vẽ riêng, nhìn ngang, điểm cầm ở gốc ảnh. Game đặt vũ khí theo điểm neo và xoay theo góc.
- Đánh dấu điểm neo: art chấm 1 pixel màu `#FF00FF` ở tay trên ảnh gốc từng frame; công cụ nhỏ đọc pixel đó ra tọa độ rồi xóa đi (Claude Code viết công cụ này).
- Điểm neo nằm ở thân `CHR_BODY` (2 giới) và dùng chung cho mọi lớp áo, vì lớp áo vẽ đúng khung xương thân (file 40). Kiểm bằng bài thử P1: chồng lớp áo lên thân lệch ≤ 1 px ở mọi frame.

### 8.4 Prompt PixelLab mẫu

Dùng cùng một khung câu cho mọi phái để asset đồng bộ. Thay phần trong ngoặc nhọn. Phần phong cách (outline, shading, palette) chỉnh theo quy định của dự án nếu khác (file 28 mục 3).

```
pixel art chibi character, 96x96 canvas, character about 64px tall,
side view facing right, {male|female} cultivator of the {Metal|Earth|Fire|Water|Wood} sect,
{mô tả tóc}, wearing {mô tả trang phục bậc N}, main color {màu chính}, secondary {màu phụ},
accent {màu nhấn}, empty hands, {dáng đứng}, 1px dark outline, soft shading,
limited palette, transparent background, no text
```

Ví dụ (Kim, nam, bậc 1, nhìn sang phải; vũ khí sinh riêng, không vẽ vào nhân vật):

```
pixel art chibi character, 96x96 canvas, character about 64px tall,
side view facing right, male cultivator of the Metal sect, black hair in a high ponytail with a white
headband, wearing a plain ivory outer-disciple robe with a cloth belt, main color #F2EBD9,
secondary #E8C547, accent #5A6B7A, empty hands in neutral pose,
standing upright, 1px dark outline, soft shading, limited palette,
transparent background, no text
```

Sinh theo thứ tự: tạo nhân vật nhìn ngang (phải) bằng `create_character`, chốt mẫu, rồi sinh các animation từ mẫu đó (`animate_character`) để giữ đồng nhất. Trang phục bậc khác: dùng chỉnh sửa (inpaint) trên mẫu đã chốt để giữ khuôn mặt và dáng.

## 9. Tông môn: chức vị, cống hiến, bảng vàng

Tông phái không chỉ là nơi học kỹ năng. Người chơi leo **chức vị** trong tông bằng cống hiến và khảo hạch, được ghi tên lên bảng vàng và nhận quyền lợi.

### 9.1 Chức vị

| Chức vị | Điều kiện | Khảo hạch | Số lượng mỗi tông (mỗi server) | Hiển thị | Quyền lợi |
| --- | --- | --- | --- | --- | --- |
| Đệ tử ký danh | Vừa vào tông (tân thủ bước 12) | — | Không giới hạn | Không huy hiệu | Học kỹ năng, nhiệm vụ tông |
| Đệ tử ngoại môn | Ngưng Khí 5, 500 cống hiến tổng | Nhiệm vụ "Nhập môn": hạ 30 quái được chỉ định | Không giới hạn | Huy hiệu đồng trên ngực | Shop tông giảm 5% |
| Đệ tử nội môn | Trúc Cơ 1, 3.000 cống hiến tổng | Đánh bại hình nhân của Truyền Công Trưởng Lão | Không giới hạn | Huy hiệu bạc + dải đai màu phái | Giảm 10%, bổng lộc tuần |
| Đệ tử chân truyền | Kết Đan 1, 15.000 cống hiến tổng | Khảo hạch Chân Truyền (file 07, `QST_MAIN_301`) | Không giới hạn | Huy hiệu vàng + dải đai thêu | Giảm 15%, bổng lộc tuần cao hơn, mua hàng bậc chân truyền |
| Hạch tâm đệ tử | Nguyên Anh 1, 50.000 cống hiến tổng, top 20 cống hiến tuần của tông | Thắng Đại hội tông môn vòng loại hoặc giữ top 20 cống hiến 2 tuần liền | 20 | Huy hiệu vàng có ngọc + áo choàng ngắn màu phái | Giảm 20%, danh hiệu "Hạch tâm [tên tông]" |
| Thủ tịch đệ tử | Hạch tâm đệ tử, hạng 1 cống hiến tuần **hoặc** vô địch Đại hội tông môn tháng | — | 1 | Hào quang tông + danh hiệu động "Thủ tịch [tên tông]" + tên hiện ở bảng vàng giữa sân tông | Giảm 25%, bổng lộc lớn, được thông báo khi online |
| Trưởng lão khách khanh | Vấn Đỉnh 1, 200.000 cống hiến tổng | Nhiệm vụ "Hộ tông" (thủ hộ sơn môn đạt 20 đợt) | 5 | Áo choàng trưởng lão + ghế ở điện chưởng môn (NPC hiển thị tên) | Mở shop riêng, nhận bổng lộc ngày, giao "nhiệm vụ chỉ điểm" cho đệ tử thấp (đệ tử làm xong cả hai nhận thưởng) |

- **Cống hiến tổng** (không tiêu, chỉ tăng) dùng để xét chức vị; **cống hiến** (tiêu được) dùng mua shop. Mỗi lần nhận cống hiến thì cả hai cùng tăng.
- Chức vị Hạch tâm, Thủ tịch, Trưởng lão xét lại **mỗi tuần** (Chủ nhật 23h). Rớt khỏi điều kiện thì về chức thấp hơn liền kề, giữ danh hiệu "cựu" một tuần.
- Rời tông: GĐ1 không cho đổi phái nên không có trường hợp này.

### 9.2 Bảng vàng tông môn

- Bia đá lớn giữa sân mỗi tông (`NPC_TONG_BANGVANG`). Bấm vào xem:
  - **Thủ tịch** hiện tại (tên, cảnh giới, lực chiến, ảnh nhân vật).
  - **20 Hạch tâm đệ tử.**
  - **Top cống hiến tuần** và **top cống hiến mọi thời đại**.
  - **Lịch sử**: các đời Thủ tịch, vô địch Đại hội tông môn.
- Tên Thủ tịch còn hiện trên tấm biển ở cổng tông.

### 9.3 Bổng lộc

Mỗi tuần (Thứ Hai 0h) gửi qua thư theo chức vị: cống hiến, linh thạch khóa, Tụ Khí Đan, đá cường hóa. Trưởng lão nhận thêm mỗi ngày.

### 9.4 Đại hội tông môn (mỗi tháng)

- Giải đấu 1 đấu 1 nội bộ từng tông, Chủ nhật tuần cuối tháng 20h. Đăng ký từ Trúc Cơ, chia 2 bảng theo cảnh giới (Trúc Cơ–Nguyên Anh, Hóa Thần–Vấn Đỉnh).
- Loại trực tiếp, mỗi trận 3 phút, xem trực tiếp được.
- Vô địch bảng cao nhận chức **Thủ tịch** cả tháng sau (ưu tiên hơn cống hiến tuần), danh hiệu vĩnh viễn "Đại hội [tháng/năm] Quán quân".

## 10. Đề xuất bảng dữ liệu

| Bảng | Cột chính |
| --- | --- |
| `sect` | `sect_id`, `ten`, `he`, `kieu_danh` (CAN/XA), `vu_khi`, `tiem_nang_chinh`, `chan_truyen_a`, `chan_truyen_b` |
| `skill` | Khớp `data/skill.csv` |
| `player_skill` | `player_id`, `skill_id`, `cap`, `o_phim_tat` |
| `player_sect` | `player_id`, `sect_id`, `chan_truyen` (A/B/null) |


## Trường hợp biên

Xem file 33 mục 1.5 (v6) và file 00 mục 12.

## 11. Tiêu chí hoàn thành (cho Claude Code)

- [ ] Nạp toàn bộ kỹ năng từ `skill.csv`. Hệ số theo cấp tính bằng nội suy tuyến tính, không hard-code.
- [ ] Mỗi dạng kỹ năng (Đơn, Thẳng, Nón, Tròn quanh mình, Tròn tại điểm, Lướt, Buff, Hồi, Triệu hồi) có một bộ xử lý chung ở lớp server, kỹ năng chỉ là dữ liệu.
- [ ] Chặn cấp kỹ năng theo cảnh giới và theo sách (cấp 5, cấp 8).
- [ ] Chọn và đổi Chân Truyền hoàn điểm đúng.
- [ ] Khống chế lên boss tự đổi thành làm chậm; giảm dần khống chế trong PvP.
- [ ] Trang phục tự đổi theo bậc cảnh giới khi không mặc thời trang.
- [ ] Đủ 8 animation cho mỗi phái, 1 hướng (lật cho hướng trái), nam và nữ.
- [ ] Điểm neo tay cho vũ khí theo từng frame.
- [ ] Chức vị tông 7 bậc, khảo hạch, xét lại hằng tuần, bảng vàng, bổng lộc, Đại hội tông môn.
