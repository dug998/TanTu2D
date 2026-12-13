# 37 – Sáu hệ đạo chất Tiên Nghịch

> Phụ thuộc: 02, 03, 10, 36, 38. Dữ liệu: `dao_he.csv`, `dao_cap.csv`, `skill_dao.csv`, `story_arc.csv`, vật phẩm `ITM_DUONGTHAN_HUONG`, `ITM_BANMENH_PHOI`, `ITM_DIAHOA_TINH`, `ITM_HONPHIEN`, `ITM_HONPHACH_1..3`, `ITM_NGODAO_TRA`, `ITM_TRANKY`, `ITM_CAMCHE_NGOCGIAN`, `ITM_PHANTHAN_PHOI`.

## 1. Quyết định của Lead GD

Bạn chọn cả 6. Tôi đồng ý làm cả 6 nhưng **không mở cùng lúc**: người chơi 15–35 tuổi không đọc nổi 6 hệ mới trong một buổi. Mỗi đại cảnh giới mở đúng 1 hệ, mỗi hệ là trọng tâm của 1 chương truyện. Hai điều tôi phản đối và đã sửa theo:

1. **Không để hệ nào làm tụt cấp, mất đồ khi đổi lựa chọn** (đổi dạng pháp bảo, đổi Phiên/Độ). Người chơi phổ thông bỏ game khi chọn sai mất công.
2. **Tiềm năng `POT_THAN` đổi tên hiển thị thành 'Ngộ Tính'** (mã giữ nguyên) để không trùng hệ Thần Thức. Hai thứ cùng tên sẽ làm người chơi và Claude Code nhầm.

Lệch thời điểm giữa các phái (Thủy có hệ thân thuộc ở Trúc Cơ, Mộc phải đợi Vấn Đỉnh) được bù bằng **Nhập Môn** ở Nội môn (file 36): mỗi phái có một mẩu nhỏ của hệ mình từ level 10.

| Hệ | Mở | Phái thân thuộc | Tài nguyên | Vòng lặp |
| --- | --- | --- | --- | --- |
| Thần Thức | Trúc Cơ (QST_DAO_1) | SECT_THUY | ITM_DUONGTHAN_HUONG | KHAM_PHA |
| Luyện Hóa Pháp Bảo | Kết Đan (QST_DAO_2) | SECT_HOA | ITM_DIAHOA_TINH | TRANG_BI |
| Luyện Hồn | Nguyên Anh (QST_DAO_3) | Không | ITM_HONPHACH_1 | THU_THAP |
| Ý Cảnh | Hóa Thần (QST_DAO_4) | SECT_KIM | ITM_NGODAO_TRA | TU_VI |
| Cấm Chế & Trận Pháp | Anh Biến (QST_DAO_5) | SECT_THO | ITM_TRANKY | XA_HOI |
| Phân Thân | Vấn Đỉnh (QST_DAO_6) | SECT_MOC | ITM_PHANTHAN_PHOI | TIEN_ICH |

## 2. Thần Thức (`DAO_THANTHUC`)

**Bản chất nguyên tác.** Sau Trúc Cơ, tu sĩ có thần thức – giác quan của hồn, quét được xung quanh, dò vật ẩn, đối kháng hồn với hồn

**Chuyển thành gameplay.** Bán kính quét quanh nhân vật: tự nhặt đồ, thấy cấp/HP, thấy vật ẩn và lối ẩn, kỹ năng ngắt vận chiêu; PvP so cấp thần thức

**Cốt truyện.** Mảnh gương cổ phản ứng với thần thức: trong gương còn một sợi thần thức của chủ cũ

**Bảng dữ liệu** (`dao_cap.csv`):

| Cấp | Level | Chi phí | LT | Hiệu ứng | Mở khóa | Hình ảnh |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 10 | ITM_DUONGTHAN_HUONG:2 | 1440 | Bán kính thần thức 7 ô: tự nhặt đồ khi treo máy, thấy cấp và HP quái/người trong bán kính |  | Vòng gợn sóng trong suốt lan ra khi bấm Dò |
| 2 | 16 | ITM_DUONGTHAN_HUONG:4 | 2080 | Bán kính thần thức 8 ô: tự nhặt đồ khi treo máy, thấy cấp và HP quái/người trong bán kính |  | Vòng gợn sóng trong suốt lan ra khi bấm Dò |
| 3 | 21 | ITM_DUONGTHAN_HUONG:6 | 6800 | Bán kính thần thức 9 ô: tự nhặt đồ khi treo máy, thấy cấp và HP quái/người trong bán kính; thấy vật ẩn (rương ẩn, linh dược ẩn, lối AN) trong bán kính | Thấy vật ẩn | Vòng gợn sóng trong suốt lan ra khi bấm Dò |
| 4 | 27 | ITM_DUONGTHAN_HUONG:8 | 8400 | Bán kính thần thức 10 ô: tự nhặt đồ khi treo máy, thấy cấp và HP quái/người trong bán kính; thấy vật ẩn (rương ẩn, linh dược ẩn, lối AN) trong bán kính |  | Vòng gợn sóng trong suốt lan ra khi bấm Dò |
| 5 | 32 | ITM_DUONGTHAN_HUONG:10 | 25000 | Bán kính thần thức 11 ô: tự nhặt đồ khi treo máy, thấy cấp và HP quái/người trong bán kính; thấy vật ẩn (rương ẩn, linh dược ẩn, lối AN) trong bán kính; kỹ năng Thần Thức Thứ: ngắt vận chiêu + choáng 0,5 giây, hồi 30 giây (PvP chỉ trúng nếu cấp thần thức ≥ đối thủ) | Kỹ năng Thần Thức Thứ | Vòng gợn sóng trong suốt lan ra khi bấm Dò; mắt sáng lam khi dùng Thần Thức Thứ |
| 6 | 38 | ITM_DUONGTHAN_HUONG:12 | 69600 | Bán kính thần thức 12 ô: tự nhặt đồ khi treo máy, thấy cấp và HP quái/người trong bán kính; thấy vật ẩn (rương ẩn, linh dược ẩn, lối AN) trong bán kính; kỹ năng Thần Thức Thứ: ngắt vận chiêu + choáng 0,6 giây, hồi 30 giây (PvP chỉ trúng nếu cấp thần thức ≥ đối thủ) |  | Vòng gợn sóng trong suốt lan ra khi bấm Dò; mắt sáng lam khi dùng Thần Thức Thứ |
| 7 | 43 | ITM_DUONGTHAN_HUONG:14 | 79200 | Bán kính thần thức 13 ô: tự nhặt đồ khi treo máy, thấy cấp và HP quái/người trong bán kính; thấy vật ẩn (rương ẩn, linh dược ẩn, lối AN) trong bán kính; kỹ năng Thần Thức Thứ: ngắt vận chiêu + choáng 0,7 giây, hồi 30 giây (PvP chỉ trúng nếu cấp thần thức ≥ đối thủ); dò linh mạch ẩn trong bãi: thiền tại điểm đó +30% tu vi 10 phút (1 lần/điểm/ngày) | Dò linh mạch | Vòng gợn sóng trong suốt lan ra khi bấm Dò; mắt sáng lam khi dùng Thần Thức Thứ |
| 8 | 49 | ITM_DUONGTHAN_HUONG:16 | 222000 | Bán kính thần thức 14 ô: tự nhặt đồ khi treo máy, thấy cấp và HP quái/người trong bán kính; thấy vật ẩn (rương ẩn, linh dược ẩn, lối AN) trong bán kính; kỹ năng Thần Thức Thứ: ngắt vận chiêu + choáng 0,8 giây, hồi 30 giây (PvP chỉ trúng nếu cấp thần thức ≥ đối thủ); dò linh mạch ẩn trong bãi: thiền tại điểm đó +30% tu vi 10 phút (1 lần/điểm/ngày) |  | Vòng gợn sóng trong suốt lan ra khi bấm Dò; mắt sáng lam khi dùng Thần Thức Thứ |
| 9 | 54 | ITM_DUONGTHAN_HUONG:18 | 245999 | Bán kính thần thức 15 ô: tự nhặt đồ khi treo máy, thấy cấp và HP quái/người trong bán kính; thấy vật ẩn (rương ẩn, linh dược ẩn, lối AN) trong bán kính; kỹ năng Thần Thức Thứ: ngắt vận chiêu + choáng 0,9 giây, hồi 30 giây (PvP chỉ trúng nếu cấp thần thức ≥ đối thủ); dò linh mạch ẩn trong bãi: thiền tại điểm đó +30% tu vi 10 phút (1 lần/điểm/ngày) |  | Vòng gợn sóng trong suốt lan ra khi bấm Dò; mắt sáng lam khi dùng Thần Thức Thứ |
| 10 | 60 | ITM_DUONGTHAN_HUONG:20 | 630000 | Bán kính thần thức 16 ô: tự nhặt đồ khi treo máy, thấy cấp và HP quái/người trong bán kính; thấy vật ẩn (rương ẩn, linh dược ẩn, lối AN) trong bán kính; kỹ năng Thần Thức Thứ: ngắt vận chiêu + choáng 1,0 giây, hồi 30 giây (PvP chỉ trúng nếu cấp thần thức ≥ đối thủ); dò linh mạch ẩn trong bãi: thiền tại điểm đó +30% tu vi 10 phút (1 lần/điểm/ngày); Thần Thức Hóa Hình: thấy người tàng hình, miễn 1 lần khống chế mỗi 60 giây | Thần Thức Hóa Hình | Vòng gợn sóng trong suốt lan ra khi bấm Dò; mắt sáng lam khi dùng Thần Thức Thứ; vòng thần thức mờ thường trực |

## 3. Luyện Hóa Pháp Bảo (`DAO_PHAPBAO`)

**Bản chất nguyên tác.** Kết Đan rồi mới nuôi được bản mệnh pháp bảo trong đan điền; pháp bảo mạnh lên theo thời gian ôn dưỡng và số lần luyện hóa

**Chuyển thành gameplay.** Một pháp bảo bản mệnh duy nhất, chọn 1 trong 3 dạng (Phi Kiếm / Hộ Thân Ấn / Trấn Hồn Chung); ô kỹ năng thứ 9; nâng cấp bằng Địa Hỏa Tinh + giờ ôn dưỡng online; không bao giờ tụt cấp

**Cốt truyện.** Lõi lò Địa Hỏa của Xích Viêm Môn là giáp trời rơi xuống: pháp bảo luyện từ đó 'nhớ' chủ cũ của nó

**Bảng dữ liệu** (`dao_cap.csv`):

| Cấp | Level | Chi phí | LT | Hiệu ứng | Mở khóa | Hình ảnh |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 19 | ITM_DIAHOA_TINH:3 | 3600 | Phi Kiếm: tế kiếm đánh 1 mục tiêu 300% Công, hồi 20 giây, Công +1%; Hộ Thân Ấn: lá chắn 15% HP tối đa 6 giây, hồi 30 giây, HP +1,5%; Trấn Hồn Chung: choáng vùng 3 ô 1,0 giây (boss: chậm 50%), hồi 25 giây, kháng khống chế +1,5% | Ô kỹ năng 9 (tế pháp bảo) | Pháp bảo bay sau lưng cỡ 16 px; hào quang lam |
| 2 | 24 | ITM_DIAHOA_TINH:6 | 5200 | Phi Kiếm: tế kiếm đánh 1 mục tiêu 360% Công, hồi 20 giây, Công +2%; Hộ Thân Ấn: lá chắn 18% HP tối đa 6 giây, hồi 30 giây, HP +3%; Trấn Hồn Chung: choáng vùng 3 ô 1,1 giây (boss: chậm 50%), hồi 25 giây, kháng khống chế +3% |  | Pháp bảo bay sau lưng cỡ 17 px; hào quang lam |
| 3 | 28 | ITM_DIAHOA_TINH:9 | 17000 | Phi Kiếm: tế kiếm đánh 1 mục tiêu 420% Công, hồi 20 giây, Công +3%; Hộ Thân Ấn: lá chắn 21% HP tối đa 6 giây, hồi 30 giây, HP +4,5%; Trấn Hồn Chung: choáng vùng 3 ô 1,2 giây (boss: chậm 50%), hồi 25 giây, kháng khống chế +4,5% |  | Pháp bảo bay sau lưng cỡ 19 px; hào quang lam |
| 4 | 33 | ITM_DIAHOA_TINH:12 | 21000 | Phi Kiếm: tế kiếm đánh 1 mục tiêu 480% Công, hồi 20 giây, Công +4%; Hộ Thân Ấn: lá chắn 23% HP tối đa 6 giây, hồi 30 giây, HP +6%; Trấn Hồn Chung: choáng vùng 3 ô 1,3 giây (boss: chậm 50%), hồi 25 giây, kháng khống chế +6% | Hào quang tím | Pháp bảo bay sau lưng cỡ 21 px; hào quang tím |
| 5 | 37 | ITM_DIAHOA_TINH:15 | 60000 | Phi Kiếm: tế kiếm đánh 1 mục tiêu 540% Công, hồi 20 giây, Công +5%; Hộ Thân Ấn: lá chắn 26% HP tối đa 6 giây, hồi 30 giây, HP +7,5%; Trấn Hồn Chung: choáng vùng 3 ô 1,4 giây (boss: chậm 50%), hồi 25 giây, kháng khống chế +7,5% |  | Pháp bảo bay sau lưng cỡ 23 px; hào quang tím |
| 6 | 42 | ITM_DIAHOA_TINH:18 | 69600 | Phi Kiếm: tế kiếm đánh 1 mục tiêu 600% Công, hồi 20 giây, Công +6%; Hộ Thân Ấn: lá chắn 29% HP tối đa 6 giây, hồi 30 giây, HP +9%; Trấn Hồn Chung: choáng vùng 3 ô 1,6 giây (boss: chậm 50%), hồi 25 giây, kháng khống chế +9% |  | Pháp bảo bay sau lưng cỡ 24 px; hào quang tím |
| 7 | 46 | ITM_DIAHOA_TINH:21 | 198000 | Phi Kiếm: tế kiếm đánh 1 mục tiêu 660% Công, hồi 20 giây, Công +7%; Hộ Thân Ấn: lá chắn 32% HP tối đa 6 giây, hồi 30 giây, HP +10,5%; Trấn Hồn Chung: choáng vùng 3 ô 1,7 giây (boss: chậm 50%), hồi 25 giây, kháng khống chế +10,5% | Hào quang vàng | Pháp bảo bay sau lưng cỡ 26 px; hào quang vàng |
| 8 | 51 | ITM_DIAHOA_TINH:24 | 222000 | Phi Kiếm: tế kiếm đánh 1 mục tiêu 720% Công, hồi 20 giây, Công +8%; Hộ Thân Ấn: lá chắn 34% HP tối đa 6 giây, hồi 30 giây, HP +12%; Trấn Hồn Chung: choáng vùng 3 ô 1,8 giây (boss: chậm 50%), hồi 25 giây, kháng khống chế +12% |  | Pháp bảo bay sau lưng cỡ 28 px; hào quang vàng |
| 9 | 55 | ITM_DIAHOA_TINH:27 | 574000 | Phi Kiếm: tế kiếm đánh 1 mục tiêu 780% Công, hồi 20 giây, Công +9%; Hộ Thân Ấn: lá chắn 37% HP tối đa 6 giây, hồi 30 giây, HP +13,5%; Trấn Hồn Chung: choáng vùng 3 ô 1,9 giây (boss: chậm 50%), hồi 25 giây, kháng khống chế +13,5% |  | Pháp bảo bay sau lưng cỡ 30 px; hào quang vàng |
| 10 | 60 | ITM_DIAHOA_TINH:30 | 630000 | Phi Kiếm: tế kiếm đánh 1 mục tiêu 840% Công, hồi 20 giây, Công +10%; Hộ Thân Ấn: lá chắn 40% HP tối đa 6 giây, hồi 30 giây, HP +15%; Trấn Hồn Chung: choáng vùng 3 ô 2,0 giây (boss: chậm 50%), hồi 25 giây, kháng khống chế +15% | Pháp bảo hiển hình khi đứng yên | Pháp bảo bay sau lưng cỡ 32 px; hào quang vàng có tia sét |

## 4. Luyện Hồn (`DAO_LUYENHON`)

**Bản chất nguyên tác.** Nguyên Anh là hồn đã thành hình; tu sĩ thu hồn phách yêu thú vào hồn phiên để sai khiến, hoặc siêu độ để tích công đức

**Chuyển thành gameplay.** Thu hồn phách từ thủ lĩnh bãi và boss; chọn Phiên Đạo (triệu hồn thú đánh cùng, mạnh khi đánh boss) hoặc Độ Đạo (đổi hồn lấy tu vi, giảm sát thương Thiên Kiếp)

**Cốt truyện.** Hồn phách boss thì thầm cùng một câu: 'chúng ta bị thu hoạch' – manh mối đầu tiên về Thiên Khiển

**Bảng dữ liệu** (`dao_cap.csv`):

| Cấp | Level | Chi phí | LT | Hiệu ứng | Mở khóa | Hình ảnh |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 28 | ITM_HONPHACH_1:5 | 9000 | Phiên Đạo: triệu 1 hồn thú, mỗi hồn đánh 20% Công mỗi 2 giây trong 15 giây, hồi 45 giây; +0,5% sát thương lên boss. Độ Đạo: siêu độ hồn phách đổi tu vi (hạ 10, trung 60, thượng 300 phút treo); giảm 1% sát thương Thiên Kiếp; +0.5% tu vi treo máy | Chọn Phiên Đạo hoặc Độ Đạo (đổi miễn phí 1 lần mỗi cảnh giới, giữ cấp) | Phiên Đạo: lá cờ đen phấp phới sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng xoay quanh cổ tay, hồn bay lên thành đốm sáng |
| 2 | 32 | ITM_HONPHACH_1:10 | 13000 | Phiên Đạo: triệu 1 hồn thú, mỗi hồn đánh 24% Công mỗi 2 giây trong 15 giây, hồi 45 giây; +1% sát thương lên boss, Độ Đạo: siêu độ hồn phách đổi tu vi (hạ 10, trung 60, thượng 300 phút treo); giảm 2% sát thương Thiên Kiếp; +1% tu vi treo máy |  | Phiên Đạo: lá cờ đen phấp phới sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng xoay quanh cổ tay, hồn bay lên thành đốm sáng |
| 3 | 35 | ITM_HONPHACH_1:15 | 17000 | Phiên Đạo: triệu 1 hồn thú, mỗi hồn đánh 29% Công mỗi 2 giây trong 15 giây, hồi 45 giây; +1,5% sát thương lên boss. Độ Đạo: siêu độ hồn phách đổi tu vi (hạ 10, trung 60, thượng 300 phút treo); giảm 3% sát thương Thiên Kiếp; +1.5% tu vi treo máy |  | Phiên Đạo: lá cờ đen phấp phới sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng xoay quanh cổ tay, hồn bay lên thành đốm sáng |
| 4 | 39 | ITM_HONPHACH_1:20 | 50400 | Phiên Đạo: triệu 2 hồn thú, mỗi hồn đánh 33% Công mỗi 2 giây trong 15 giây, hồi 45 giây; +2% sát thương lên boss, Độ Đạo: siêu độ hồn phách đổi tu vi (hạ 10, trung 60, thượng 300 phút treo); giảm 4% sát thương Thiên Kiếp; +2% tu vi treo máy | Hồn thú thứ 2 | Phiên Đạo: lá cờ đen phấp phới sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng xoay quanh cổ tay, hồn bay lên thành đốm sáng |
| 5 | 42 | ITM_HONPHACH_2:3 | 60000 | Phiên Đạo: triệu 2 hồn thú, mỗi hồn đánh 38% Công mỗi 2 giây trong 15 giây, hồi 45 giây; +2,5% sát thương lên boss. Độ Đạo: siêu độ hồn phách đổi tu vi (hạ 10, trung 60, thượng 300 phút treo); giảm 5% sát thương Thiên Kiếp; +2.5% tu vi treo máy |  | Phiên Đạo: lá cờ đen phấp phới sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng xoay quanh cổ tay, hồn bay lên thành đốm sáng |
| 6 | 46 | ITM_HONPHACH_2:6 | 174000 | Phiên Đạo: triệu 2 hồn thú, mỗi hồn đánh 42% Công mỗi 2 giây trong 15 giây, hồi 45 giây; +3% sát thương lên boss, Độ Đạo: siêu độ hồn phách đổi tu vi (hạ 10, trung 60, thượng 300 phút treo); giảm 6% sát thương Thiên Kiếp; +3% tu vi treo máy |  | Phiên Đạo: lá cờ đen phấp phới sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng xoay quanh cổ tay, hồn bay lên thành đốm sáng |
| 7 | 49 | ITM_HONPHACH_2:9 | 198000 | Phiên Đạo: triệu 2 hồn thú, mỗi hồn đánh 47% Công mỗi 2 giây trong 15 giây, hồi 45 giây; +3,5% sát thương lên boss. Độ Đạo: siêu độ hồn phách đổi tu vi (hạ 10, trung 60, thượng 300 phút treo); giảm 7% sát thương Thiên Kiếp; +3.5% tu vi treo máy |  | Phiên Đạo: lá cờ đen phấp phới sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng xoay quanh cổ tay, hồn bay lên thành đốm sáng |
| 8 | 53 | ITM_HONPHACH_2:12 | 222000 | Phiên Đạo: triệu 3 hồn thú, mỗi hồn đánh 51% Công mỗi 2 giây trong 15 giây, hồi 45 giây; +4% sát thương lên boss, Độ Đạo: siêu độ hồn phách đổi tu vi (hạ 10, trung 60, thượng 300 phút treo); giảm 8% sát thương Thiên Kiếp; +4% tu vi treo máy | Hồn thú thứ 3 | Phiên Đạo: lá cờ đen phấp phới sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng xoay quanh cổ tay, hồn bay lên thành đốm sáng |
| 9 | 56 | ITM_HONPHACH_3:1 | 574000 | Phiên Đạo: triệu 3 hồn thú, mỗi hồn đánh 56% Công mỗi 2 giây trong 15 giây, hồi 45 giây; +4,5% sát thương lên boss. Độ Đạo: siêu độ hồn phách đổi tu vi (hạ 10, trung 60, thượng 300 phút treo); giảm 9% sát thương Thiên Kiếp; +4.5% tu vi treo máy |  | Phiên Đạo: lá cờ đen phấp phới sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng xoay quanh cổ tay, hồn bay lên thành đốm sáng |
| 10 | 60 | ITM_HONPHACH_3:2 | 630000 | Phiên Đạo: triệu 3 hồn thú, mỗi hồn đánh 60% Công mỗi 2 giây trong 15 giây, hồi 45 giây; +5% sát thương lên boss, Độ Đạo: siêu độ hồn phách đổi tu vi (hạ 10, trung 60, thượng 300 phút treo); giảm 10% sát thương Thiên Kiếp; +5% tu vi treo máy |  | Phiên Đạo: lá cờ đen phấp phới sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng xoay quanh cổ tay, hồn bay lên thành đốm sáng |

## 5. Ý Cảnh (`DAO_YCANH`)

**Bản chất nguyên tác.** Hóa Thần đòi lĩnh ngộ ý cảnh – ý của trời đất ngưng trong chiêu thức; cùng một chiêu, người có ý cảnh đánh ra khác hẳn

**Chuyển thành gameplay.** Điểm ngộ từ đánh thần thông, ngộ đạo ở đạo địa và Ngộ Đạo Trà; mỗi cấp +2% sát thương mọi thần thông phái; mốc 3/6/9 biến hóa 3 thần thông chủ lực (skill_dao.csv)

**Cốt truyện.** Kiếm ý của tổ sư Thiên Phong vẫn chém được sét: trời không phải bất khả xâm phạm

**Bảng dữ liệu** (`dao_cap.csv`):

| Cấp | Level | Chi phí | LT | Hiệu ứng | Mở khóa | Hình ảnh |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 37 | ITM_NGODAO_TRA:1 | 21600 | +2% sát thương mọi thần thông của phái |  | VFX thần thông đổi theo mốc 3/6/9 (thêm vệt ý cảnh màu hệ) |
| 2 | 40 | ITM_NGODAO_TRA:2 | 31200 | +4% sát thương mọi thần thông của phái |  | VFX thần thông đổi theo mốc 3/6/9 (thêm vệt ý cảnh màu hệ) |
| 3 | 42 | ITM_NGODAO_TRA:3 | 40800 | +6% sát thương mọi thần thông của phái; biến hóa thần thông mốc 1 (skill_dao.csv) | Biến hóa mốc 1 | VFX thần thông đổi theo mốc 3/6/9 (thêm vệt ý cảnh màu hệ) |
| 4 | 45 | ITM_NGODAO_TRA:4 | 50400 | +8% sát thương mọi thần thông của phái; biến hóa thần thông mốc 1 (skill_dao.csv) |  | VFX thần thông đổi theo mốc 3/6/9 (thêm vệt ý cảnh màu hệ) |
| 5 | 47 | ITM_NGODAO_TRA:5 | 150000 | +10% sát thương mọi thần thông của phái; biến hóa thần thông mốc 1 (skill_dao.csv) |  | VFX thần thông đổi theo mốc 3/6/9 (thêm vệt ý cảnh màu hệ) |
| 6 | 50 | ITM_NGODAO_TRA:6 | 174000 | +12% sát thương mọi thần thông của phái; biến hóa thần thông mốc 1 (skill_dao.csv); mốc 2 | Biến hóa mốc 2 | VFX thần thông đổi theo mốc 3/6/9 (thêm vệt ý cảnh màu hệ) |
| 7 | 52 | ITM_NGODAO_TRA:7 | 198000 | +14% sát thương mọi thần thông của phái; biến hóa thần thông mốc 1 (skill_dao.csv); mốc 2 |  | VFX thần thông đổi theo mốc 3/6/9 (thêm vệt ý cảnh màu hệ) |
| 8 | 55 | ITM_NGODAO_TRA:8 | 518000 | +16% sát thương mọi thần thông của phái; biến hóa thần thông mốc 1 (skill_dao.csv); mốc 2 |  | VFX thần thông đổi theo mốc 3/6/9 (thêm vệt ý cảnh màu hệ) |
| 9 | 57 | ITM_NGODAO_TRA:9 | 574000 | +18% sát thương mọi thần thông của phái; biến hóa thần thông mốc 1 (skill_dao.csv); mốc 2; mốc 3 | Biến hóa mốc 3 | VFX thần thông đổi theo mốc 3/6/9 (thêm vệt ý cảnh màu hệ) |
| 10 | 60 | ITM_NGODAO_TRA:10 | 630000 | +20% sát thương mọi thần thông của phái; biến hóa thần thông mốc 1 (skill_dao.csv); mốc 2; mốc 3 |  | VFX thần thông đổi theo mốc 3/6/9 (thêm vệt ý cảnh màu hệ) |

## 6. Cấm Chế & Trận Pháp (`DAO_CAMCHE`)

**Bản chất nguyên tác.** Cấm chế là luật lệ tu sĩ khắc vào không gian; trận pháp là cấm chế lớn nhiều người cùng giữ

**Chuyển thành gameplay.** Phá cấm: mở rương cấm chế ở bí cảnh, tháp, động phủ cổ theo cấp. Bố trận: trận đội 3–5 người (Tụ Linh, Kim Cang, Sát Trận) tốn Trận Kỳ; giữ trận nhãn hộ sơn

**Cốt truyện.** Học tới cấm chế cấp 10, người chơi nhận ra bầu trời Vân Châu có vân cấm chế: thế giới là một cái lồng (mở GĐ3)

**Bảng dữ liệu** (`dao_cap.csv`):

| Cấp | Level | Chi phí | LT | Hiệu ứng | Mở khóa | Hình ảnh |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 46 | ITM_TRANKY:2;ITM_CAMCHE_NGOCGIAN:1 | 54000 | Phá cấm chế rương cấp ≤ 1; Tụ Linh Trận đội +10% tu vi 10 phút (cần 3 người đứng trận nhãn, tốn 1 Trận Kỳ); 4 người trên trận nhãn +10% hiệu lực, 5 người +20% | Tụ Linh Trận | Trận đồ bát quái sáng dưới chân đội theo màu hệ người bố trận; Trận Kỳ cắm 4 góc |
| 2 | 48 | ITM_TRANKY:4;ITM_CAMCHE_NGOCGIAN:1 | 78000 | Phá cấm chế rương cấp ≤ 2; Tụ Linh Trận đội +12% tu vi 10 phút (cần 3 người đứng trận nhãn, tốn 1 Trận Kỳ); 4 người trên trận nhãn +10% hiệu lực, 5 người +20% |  | Trận đồ bát quái sáng dưới chân đội theo màu hệ người bố trận; Trận Kỳ cắm 4 góc |
| 3 | 49 | ITM_TRANKY:6;ITM_CAMCHE_NGOCGIAN:1 | 102000 | Phá cấm chế rương cấp ≤ 3; Tụ Linh Trận đội +14% tu vi 10 phút (cần 3 người đứng trận nhãn, tốn 1 Trận Kỳ); 4 người trên trận nhãn +10% hiệu lực, 5 người +20% |  | Trận đồ bát quái sáng dưới chân đội theo màu hệ người bố trận; Trận Kỳ cắm 4 góc |
| 4 | 51 | ITM_TRANKY:8;ITM_CAMCHE_NGOCGIAN:2 | 126000 | Phá cấm chế rương cấp ≤ 4; Tụ Linh Trận đội +17% tu vi 10 phút (cần 3 người đứng trận nhãn, tốn 1 Trận Kỳ); Kim Cang Trận giảm 8% sát thương nhận 15 giây, hồi 120 giây; 4 người trên trận nhãn +10% hiệu lực, 5 người +20% | Kim Cang Trận | Trận đồ bát quái sáng dưới chân đội theo màu hệ người bố trận; Trận Kỳ cắm 4 góc |
| 5 | 52 | ITM_TRANKY:10;ITM_CAMCHE_NGOCGIAN:2 | 150000 | Phá cấm chế rương cấp ≤ 5; Tụ Linh Trận đội +19% tu vi 10 phút (cần 3 người đứng trận nhãn, tốn 1 Trận Kỳ); Kim Cang Trận giảm 10% sát thương nhận 15 giây, hồi 120 giây; 4 người trên trận nhãn +10% hiệu lực, 5 người +20% |  | Trận đồ bát quái sáng dưới chân đội theo màu hệ người bố trận; Trận Kỳ cắm 4 góc |
| 6 | 54 | ITM_TRANKY:12;ITM_CAMCHE_NGOCGIAN:2 | 174000 | Phá cấm chế rương cấp ≤ 6; Tụ Linh Trận đội +21% tu vi 10 phút (cần 3 người đứng trận nhãn, tốn 1 Trận Kỳ); Kim Cang Trận giảm 12% sát thương nhận 15 giây, hồi 120 giây; 4 người trên trận nhãn +10% hiệu lực, 5 người +20% |  | Trận đồ bát quái sáng dưới chân đội theo màu hệ người bố trận; Trận Kỳ cắm 4 góc |
| 7 | 55 | ITM_TRANKY:14;ITM_CAMCHE_NGOCGIAN:2 | 462000 | Phá cấm chế rương cấp ≤ 7; Tụ Linh Trận đội +23% tu vi 10 phút (cần 3 người đứng trận nhãn, tốn 1 Trận Kỳ); Kim Cang Trận giảm 14% sát thương nhận 15 giây, hồi 120 giây; Sát Trận vùng 5 ô 100% Công mỗi giây 8 giây, hồi 90 giây; 4 người trên trận nhãn +10% hiệu lực, 5 người +20% | Sát Trận | Trận đồ bát quái sáng dưới chân đội theo màu hệ người bố trận; Trận Kỳ cắm 4 góc |
| 8 | 57 | ITM_TRANKY:16;ITM_CAMCHE_NGOCGIAN:3 | 518000 | Phá cấm chế rương cấp ≤ 8; Tụ Linh Trận đội +26% tu vi 10 phút (cần 3 người đứng trận nhãn, tốn 1 Trận Kỳ); Kim Cang Trận giảm 16% sát thương nhận 15 giây, hồi 120 giây; Sát Trận vùng 5 ô 167% Công mỗi giây 8 giây, hồi 90 giây; 4 người trên trận nhãn +10% hiệu lực, 5 người +20% |  | Trận đồ bát quái sáng dưới chân đội theo màu hệ người bố trận; Trận Kỳ cắm 4 góc |
| 9 | 58 | ITM_TRANKY:18;ITM_CAMCHE_NGOCGIAN:3 | 574000 | Phá cấm chế rương cấp ≤ 9; Tụ Linh Trận đội +28% tu vi 10 phút (cần 3 người đứng trận nhãn, tốn 1 Trận Kỳ); Kim Cang Trận giảm 18% sát thương nhận 15 giây, hồi 120 giây; Sát Trận vùng 5 ô 233% Công mỗi giây 8 giây, hồi 90 giây; 4 người trên trận nhãn +10% hiệu lực, 5 người +20% |  | Trận đồ bát quái sáng dưới chân đội theo màu hệ người bố trận; Trận Kỳ cắm 4 góc |
| 10 | 60 | ITM_TRANKY:20;ITM_CAMCHE_NGOCGIAN:3 | 630000 | Phá cấm chế rương cấp ≤ 10; Tụ Linh Trận đội +30% tu vi 10 phút (cần 3 người đứng trận nhãn, tốn 1 Trận Kỳ); Kim Cang Trận giảm 20% sát thương nhận 15 giây, hồi 120 giây; Sát Trận vùng 5 ô 300% Công mỗi giây 8 giây, hồi 90 giây; 4 người trên trận nhãn +10% hiệu lực, 5 người +20% | Thấy vân cấm chế trên bầu trời (cốt truyện GĐ3) | Trận đồ bát quái sáng dưới chân đội theo màu hệ người bố trận; Trận Kỳ cắm 4 góc |

## 7. Phân Thân (`DAO_PHANTHAN`)

**Bản chất nguyên tác.** Vấn Đỉnh tách được thân ngoại hóa thân: một phần thần hồn ở trong thân thứ hai, đi được nơi khác, đánh cùng bản thể

**Chuyển thành gameplay.** Phân thân 30%→75% chỉ số chủ, dùng 2→4 thần thông; hoặc Ủy Thác treo máy offline ở bãi đã mở (30%→60% thu nhập online, tối đa 8 giờ/ngày, không nhặt đồ phẩm Linh trở lên)

**Cốt truyện.** Gương nói 'Chưa đến lúc' – phân thân là thứ duy nhất đi được nửa bước vào Tinh Hải (mở GĐ2)

**Bảng dữ liệu** (`dao_cap.csv`):

| Cấp | Level | Chi phí | LT | Hiệu ứng | Mở khóa | Hình ảnh |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 55 | ITM_PHANTHAN_PHOI:1 | 126000 | Phân thân 30% chỉ số chủ, dùng 2 thần thông, tồn tại 60 giây hồi 180 giây; Ủy Thác offline 30% thu nhập online, tối đa 8 giờ/ngày | Phân thân chiến đấu | Bóng nửa trong suốt của chính nhân vật, viền màu phái; cấp 10 có pháp bảo riêng |
| 2 | 56 | ITM_PHANTHAN_PHOI:1 | 182000 | Phân thân 35% chỉ số chủ, dùng 2 thần thông, tồn tại 60 giây hồi 180 giây; Ủy Thác offline 33% thu nhập online, tối đa 8 giờ/ngày |  | Bóng nửa trong suốt của chính nhân vật, viền màu phái; cấp 10 có pháp bảo riêng |
| 3 | 56 | ITM_PHANTHAN_PHOI:1;ITM_HONPHACH_3:1 | 238000 | Phân thân 40% chỉ số chủ, dùng 2 thần thông, tồn tại 60 giây hồi 180 giây; Ủy Thác offline 37% thu nhập online, tối đa 8 giờ/ngày | Ủy Thác treo offline | Bóng nửa trong suốt của chính nhân vật, viền màu phái; cấp 10 có pháp bảo riêng |
| 4 | 57 | ITM_PHANTHAN_PHOI:1;ITM_HONPHACH_3:1 | 294000 | Phân thân 45% chỉ số chủ, dùng 2 thần thông, tồn tại 60 giây hồi 180 giây; Ủy Thác offline 40% thu nhập online, tối đa 8 giờ/ngày |  | Bóng nửa trong suốt của chính nhân vật, viền màu phái; cấp 10 có pháp bảo riêng |
| 5 | 57 | ITM_PHANTHAN_PHOI:1;ITM_HONPHACH_3:1 | 350000 | Phân thân 50% chỉ số chủ, dùng 3 thần thông, tồn tại 60 giây hồi 180 giây; Ủy Thác offline 43% thu nhập online, tối đa 8 giờ/ngày | Thần thông thứ 3 | Bóng nửa trong suốt của chính nhân vật, viền màu phái; cấp 10 có pháp bảo riêng |
| 6 | 58 | ITM_PHANTHAN_PHOI:1;ITM_HONPHACH_3:2 | 406000 | Phân thân 55% chỉ số chủ, dùng 3 thần thông, tồn tại 60 giây hồi 180 giây; Ủy Thác offline 47% thu nhập online, tối đa 8 giờ/ngày |  | Bóng nửa trong suốt của chính nhân vật, viền màu phái; cấp 10 có pháp bảo riêng |
| 7 | 58 | ITM_PHANTHAN_PHOI:1;ITM_HONPHACH_3:2 | 462000 | Phân thân 60% chỉ số chủ, dùng 3 thần thông, tồn tại 60 giây hồi 180 giây; Ủy Thác offline 50% thu nhập online, tối đa 8 giờ/ngày |  | Bóng nửa trong suốt của chính nhân vật, viền màu phái; cấp 10 có pháp bảo riêng |
| 8 | 59 | ITM_PHANTHAN_PHOI:1;ITM_HONPHACH_3:2 | 518000 | Phân thân 65% chỉ số chủ, dùng 3 thần thông, tồn tại 60 giây hồi 180 giây; Ủy Thác offline 53% thu nhập online, tối đa 8 giờ/ngày |  | Bóng nửa trong suốt của chính nhân vật, viền màu phái; cấp 10 có pháp bảo riêng |
| 9 | 59 | ITM_PHANTHAN_PHOI:1;ITM_HONPHACH_3:3 | 574000 | Phân thân 70% chỉ số chủ, dùng 4 thần thông, tồn tại 60 giây hồi 180 giây; Ủy Thác offline 57% thu nhập online, tối đa 8 giờ/ngày | Thần thông thứ 4 | Bóng nửa trong suốt của chính nhân vật, viền màu phái; cấp 10 có pháp bảo riêng |
| 10 | 60 | ITM_PHANTHAN_PHOI:1;ITM_HONPHACH_3:3 | 630000 | Phân thân 75% chỉ số chủ, dùng 4 thần thông, tồn tại 60 giây hồi 180 giây; Ủy Thác offline 60% thu nhập online, tối đa 8 giờ/ngày |  | Bóng nửa trong suốt của chính nhân vật, viền màu phái; cấp 10 có pháp bảo riêng |

## 8. Thần thông biến hóa theo Ý Cảnh

| Thần thông | Phái | Ý Cảnh | Biến hóa | VFX mới |
| --- | --- | --- | --- | --- |
| SKL_KIM_A02 Kiếm Khí Tung Hoành | SECT_KIM | 3 | Kiếm Khí Tung Hoành xuyên thêm 1 mục tiêu | VFX_SKL_KIM_A02_YC3 |
| SKL_KIM_A04 Phá Giáp Kiếm | SECT_KIM | 6 | Phá Giáp Kiếm giảm thủ thêm 10% trong 5 giây | VFX_SKL_KIM_A04_YC6 |
| SKL_KIM_A08 Kiếm Ý Thiên Phong | SECT_KIM | 9 | Kiếm Ý Thiên Phong để lại vết kiếm 3 giây gây 40% Công/giây | VFX_SKL_KIM_A08_YC9 |
| SKL_THO_A03 Sơn Hà Xung | SECT_THO | 3 | Sơn Hà Xung đẩy lùi thêm 2 ô | VFX_SKL_THO_A03_YC3 |
| SKL_THO_A05 Hậu Thổ Kết Giới | SECT_THO | 6 | khiên phòng thủ +10% thời gian | VFX_SKL_THO_A05_YC6 |
| SKL_THO_A08 Thái Sơn Áp Đỉnh | SECT_THO | 9 | Thái Sơn Áp Đỉnh để lại vùng đá chậm 30% 4 giây | VFX_SKL_THO_A08_YC9 |
| SKL_HOA_A02 Viêm Bạo | SECT_HOA | 3 | đòn lửa lan sang 1 mục tiêu gần | VFX_SKL_HOA_A02_YC3 |
| SKL_HOA_A04 Phần Thiên Chưởng | SECT_HOA | 6 | thiêu đốt kéo dài thêm 2 giây | VFX_SKL_HOA_A04_YC6 |
| SKL_HOA_A08 Phần Thiên Diệt Địa | SECT_HOA | 9 | tuyệt kỹ nổ thêm 1 lần 50% sát thương | VFX_SKL_HOA_A08_YC9 |
| SKL_THUY_A02 Hàn Băng Toàn | SECT_THUY | 3 | làm chậm thêm 10% | VFX_SKL_THUY_A02_YC3 |
| SKL_THUY_A05 Huyền Băng Thuẫn | SECT_THUY | 6 | đóng băng +0,5 giây | VFX_SKL_THUY_A05_YC6 |
| SKL_THUY_A08 Vạn Lý Băng Phong | SECT_THUY | 9 | tuyệt kỹ tạo băng kính phản 20% sát thương 4 giây | VFX_SKL_THUY_A08_YC9 |
| SKL_MOC_A02 Hồi Xuân Thuật | SECT_MOC | 3 | hồi máu thêm 10% | VFX_SKL_MOC_A02_YC3 |
| SKL_MOC_A04 Vạn Độc Chướng | SECT_MOC | 6 | độc lan sang 2 mục tiêu | VFX_SKL_MOC_A04_YC6 |
| SKL_MOC_A08 Khô Mộc Phùng Xuân | SECT_MOC | 9 | tuyệt kỹ triệu thêm 1 dây leo trói 1,5 giây | VFX_SKL_MOC_A08_YC9 |

## 9. Cốt truyện 8 chương gắn hệ

| Chương | Cảnh giới | Tên | Xung đột | Hệ mở | Hé lộ | Boss | Tông góp phần |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 0 | REALM_00 | Đêm giông Vương Gia | Một đứa trẻ thôn quê nhặt Mảnh gương cổ dưới suối sau đêm sét |  | Gương lóe khi có sấm |  | Năm sứ giả tông môn tới thôn chọn đệ tử |
| 1 | REALM_01 | Bái nhập sơn môn | Ngũ hành tương khắc: tông mình có kẻ thù truyền kiếp |  | Mỗi tông giữ một bí mật tổ sư |  | Chọn phái, lên Nội môn, mở đạo địa |
| 2 | REALM_02 | Thần thức sơ khai | Gương phản ứng với thần thức mới mở | DAO_THANTHUC | Trong gương có thần thức của người khác |  | Huyền Băng Cung thấy cùng bóng áo trắng |
| 3 | REALM_03 | Bản mệnh | Pháp bảo luyện từ giáp trời 'nhớ' chủ cũ | DAO_PHAPBAO | Thiên Khiển là người, có giáp | BOSS_001 | Xích Viêm Môn chứng minh bằng lõi Địa Hỏa |
| 4 | REALM_04 | Hồn và Nguyên Anh | Hồn phách boss nói cùng một câu | DAO_LUYENHON | 'Chúng ta bị thu hoạch' | BOSS_002 | Thanh Mộc Cốc đặt câu hỏi Phiên hay Độ |
| 5 | REALM_05 | Ý cảnh – kiếm chém trời | Triều đình giấu chuyện Thiên Khiển giáng xuống kinh đô 300 năm trước | DAO_YCANH | Trời chém được: kiếm ý tổ sư còn vết sét | BOSS_003 | Thiên Phong Kiếm Tông dẫn tới Kiếm Trủng |
| 6 | REALM_06 | Cấm chế trên đầu | Địa Mạch Đại Trận giam bên trong, không phải chặn bên ngoài | DAO_CAMCHE | Bầu trời có vân cấm chế | BOSS_004 | Hậu Thổ Tông mở sổ tổ sư |
| 7 | REALM_07 | Thân ngoại hóa thân | Thiên Khiển Sứ Giả xuống trận | DAO_PHANTHAN | Gương: 'Chưa đến lúc' – mở GĐ2 Tinh Hải | BOSS_006 | Thanh Mộc Cốc trao Hóa Thân Mộc |

## 10. Hai rủi ro cân bằng

1. **Phân thân ủy thác offline** là nguồn tu vi/LT không cần online: nếu trần 8 giờ × 60% quá cao, khoảng cách người cày và người bận sẽ thu hẹp quá mức và giá LT giảm. Theo dõi `money_log` tuần đầu mở Vấn Đỉnh; chỉnh % trong `dao_cap.csv`.
2. **Phiên Đạo + boss**: +5% sát thương boss và 3 hồn thú cộng dồn với ý cảnh có thể làm boss thế giới chết quá nhanh, người yếu không kịp gây 1% để nhận rương Đồng. Nếu thời gian giết < 8 phút, tăng HP boss theo số người tham gia (giống Thiên Khiển).


## v11 (12/12/2026, đã gộp dữ liệu) – Ý Cảnh 3 nhánh + Thuật Đạo, Phàm Tâm (Q82, Q68)

> Thay mục 5 và mục 8. Dữ liệu: `data/y_canh_nhanh.csv`, `data/thuat_dao.csv`, `data/pham_tam.csv`.
> Sửa 18:00 sau G7. Bản 13:25 ghi 5 nhánh Ý Cảnh (Q67); G7 xác nhận Lôi, Huyễn, Hồn ở Bước 1 chỉ là thuật.

- **Ý Cảnh** (3 nhánh thật của Bước 1). Chọn 1 nhánh chính ở Hóa Thần, sau Hóa Phàm:

  | Nhánh | Vai |
  | --- | --- |
  | Sát Lục | Dồn sát thương |
  | Sinh Tử (Hoàng Tuyền) | Hút máu, hỗ trợ |
  | Tuế Nguyệt | Làm chậm, giảm hồi chiêu |

  - Đổi nhánh chính thì mất 30% tiến độ.
  - Cuối Vấn Đỉnh ai cũng **chạm** Nhân Quả (đạo của Thiên Vận Tử).
- **Thuật Đạo** (mở ở Anh Biến, hiệu lực 50%):

  | Thuật | Vai |
  | --- | --- |
  | Lôi | Khống chế, đánh lan |
  | Huyễn (Chân Giả) | Né, ảo ảnh |
  | Hồn | Triệu hồi, sát thương theo thời gian |

- 3 Ý Cảnh × 3 Thuật Đạo × 5 phái = 45 lối chơi.
- **Hạt bản nguyên chừa cho Bước 2** (LT41), mỗi nhánh 1 hạt riêng:
  - từ Ý Cảnh: Sát Lục, Sinh Tử, Tuế Nguyệt;
  - từ Thuật Đạo: Lôi, Chân Giả, Hồn.
- **Hóa Phàm** (Q68):
  - 3 đoạn ngắn trong 3 ngày.
  - Xong nhận **Phàm Tâm**: 3 dòng ngẫu nhiên từ 8 loại.
  - Tẩy được khi còn Nguyên Anh, khóa khi lên Hóa Thần.
  - Sinh Tử và Tuế Nguyệt đều nảy sinh từ Hóa Phàm (G7).

## v11 (12/12/2026, sửa 18:35) – Ba hệ tu (Q90)
- **Tu chân là hệ chính.**
- **Tiên:** Tiên Lực từ Anh Biến (Q51).
- **Cổ tộc Thần / Ma / Yêu** đi qua bộ cải trang:
  - **Cổ Thần:** HP + Thủ (nhục thân mạnh).
  - **Cổ Ma:** Công + hút máu nhỏ.
  - **Cổ Yêu:** Né + tốc.
- Mỗi bộ có sao 1–3. Dấu hiện trên nhân vật: sao giữa trán, ma khí hoặc yêu văn.
- Mặc 1 bộ Cổ tộc một lúc. Trần chỉ số riêng 10% (`server_config.co_toc`).
- Sao 3 mở 1 bộc phát (Cổ Thần hóa khổng lồ…): hồi chiêu 600 giây, tính trần Q39.
- Sao 4–9 cờ đóng (Bước 2).

### v11.1 (12/12 20:45) – Hệ số PvP của bộ Cổ tộc (Q93)
- Khi đánh người: chỉ số và bộc phát của bộ ×0,5 (`server_config.co_toc.pvp_he_so`).
- Căn cứ: mô phỏng `tools/sim/sim_co_toc_pvp.py`, 1v1 cùng Vấn Đỉnh, 4.000 trận mỗi kèo, tỉ lệ thắng trước người không mặc bộ.

| Bộ (sao 3) | Để nguyên: thụ động | Để nguyên: bộc phát | ×0,5: thụ động | ×0,5: bộc phát |
| --- | --- | --- | --- | --- |
| Cổ Thần | 82,6% | 96,5% | 68,5% | 82,6% |
| Cổ Ma | 78,0% | 92,6% | 69,2% | 77,2% |
| Cổ Yêu | 65,9% | 83,0% | 59,0% | 65,3% |
| Tiên | 69,2% | 77,1% | 60,4% | 69,2% |

- **Tham chiếu:**
  - Nghịch Tu + Hồng Lôi, không mặc bộ: 82,4%.
  - Người hơn 20% Công và HP: 99,0%.
- **Giới hạn mô hình:**
  - Mô hình không có chiêu khống chế và không có thả diều, nên giá trị tốc của Cổ Yêu và giảm hồi chiêu của Tiên bị tính thấp.
  - Trận 1v1 ít ngẫu nhiên, nên tỉ lệ thắng nhạy với chênh lệch nhỏ.
