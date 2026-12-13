# 36 – Tông môn: thiết kế đầy đủ

> **v9:** Tông bào chân truyền (bậc trang phục 8, `OUTFIT_<PHÁI>_T8`) trao khi lên Đệ tử chân truyền – file 40.
>
> Phụ thuộc: 03, 08, 12, 34, 38. Dữ liệu: `sect_profile.csv`, `sect_zone.csv`, `sect_relation.csv`, `npc.csv` (vai trò THUSON, HINHNHAN, DAODIA, TOSU, HOSON, TRUONGLAO), `quest.csv` (QST_SECT_*), `map_gate.csv` (GATE_36–40), `map_brief.csv` (tầng 0–3). Ảnh: `ref/tong_mon_khu_v8.png`, `ref/ban_do_the_gioi_v8.png`.

## 1. Vấn đề của bản cũ và quyết định

| Vấn đề v7 | Quyết định v8 | Lý do |
| --- | --- | --- |
| Tông chỉ là 1 map 3 tầng chép nhau, chỉ có NPC dịch vụ | 13 khu chức năng trên 4 tầng, mỗi khu có cơ chế bằng số | Người chơi phải thấy 'nhà mình' có thứ để làm và để phấn đấu |
| Tông không nối với thế giới (chỉ truyền tống) | Mỗi tông 1 cổng hậu môn sang 1 bãi, **cùng mở level 10** | Vị trí tông có nghĩa; mở cùng level để không phái nào có đường tắt sớm hơn |
| Chức vị chỉ giảm giá shop | Chức vị mở tầng: tầng 2 cần Nội môn, tầng 3 cần Chân truyền trở lên | Quyền lợi nhìn thấy được trên map: người mới thấy tầng trên bị khóa |
| 5 tông giống nhau trừ màu | Mỗi tông có tổ sư, bí mật, hệ đạo thân thuộc, đạo địa, nghề sở trường, linh thú hộ sơn | Bản sắc nằm ở cơ chế, không chỉ ở màu |
| Thủ hộ sơn môn chỉ có trong file 08, không có dữ liệu | `ACT_THUHO` vào `activity.csv`, gắn khu Trận Nhãn Hộ Sơn | Tài liệu có thì dữ liệu phải có |

**Phản biện chính (Lead GD):** 5 tông **dùng chung một lưới tọa độ khu**. Tôi không vẽ 5 bố cục khác nhau vì: (1) nhiệm vụ `SECT_HOME` dùng một tọa độ cho cả 5 tông; (2) dev viết một lần; (3) art làm 5 bộ tileset khác hình khối là đủ khác. Khác biệt nằm ở **địa hình** (viền vách, nước, dung nham, rễ cây – `map_brief`) và **kiến trúc** (`sect_profile.kien_truc`). Nếu map demo của bạn đã có bố cục khác, chạy lệnh 2c để đối chiếu rồi sửa `sect_zone.csv` cho khớp map thật, không sửa map theo tài liệu.

## 2. Hồ sơ 5 tông

| Tông | Vị trí | Tổ sư (năm lập) | Triết lý | Hệ thân thuộc | Đạo địa | Hậu môn → | Linh thú hộ sơn |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Thiên Phong Kiếm Tông | Đỉnh Thiên Phong, phía tây Hằng Nhạc Trấn; gió thổi quanh năm | Phong Vô Trần (1200) | Kiếm không hỏi trời | DAO_YCANH | Kiếm Trủng | MAP_201 | Phong Ưng |
| Hậu Thổ Tông | Lòng núi Hậu Thổ, tây bắc Hằng Nhạc, giáp Thiên Thủy Cương | Thạch Kiên (1500) | Đất chở muôn loài, trận giữ muôn năm | DAO_CAMCHE | Trận Đài Cửu Cung | MAP_202 | Thạch Quy |
| Xích Viêm Môn | Miệng núi lửa ngủ phía đông Hắc Phong Cốc | Viêm Liệt Tử (900) | Lửa thử vàng, lò thử người | DAO_PHAPBAO | Địa Hỏa Lô | MAP_104 | Hỏa Tê |
| Huyền Băng Cung | Hồ băng vĩnh cửu phía bắc Đằng Gia Hoang Nguyên | Băng Tâm Tiên Tử (1000) | Nước tĩnh soi lòng người | DAO_THANTHUC | Băng Kính Hồ | MAP_203 | Băng Ngư |
| Thanh Mộc Cốc | Thung lũng cổ thụ phía đông Mê Vụ Lâm | Mộc Linh Bà Bà (2000) | Một cây chết, ngàn mầm sống | DAO_PHANTHAN | Vạn Mộc Linh Thụ | MAP_103 | Thanh Lộc |

| Tông | Màu | Kiến trúc | Âm nhạc | Bí mật (cốt truyện) | Nhập Môn (Nội môn, QST_SECT_*_1) |
| --- | --- | --- | --- | --- | --- |
| Thiên Phong Kiếm Tông | Bạc trắng + lam nhạt | Đình mái cong trên mỏm đá, cầu đá treo giữa các mỏm, cờ gió trắng | Sáo trúc, tiếng gió rít | Tổ sư từng chém đôi một đạo Thiên Kiếp rồi mất tích; Kiếm Trủng giữ nửa thanh kiếm gãy còn vết sét chưa tắt | Kiếm Ý Sơ Ngộ: +3% sát thương thần thông A01; vệt kiếm ý mờ sau mỗi đòn A01 |
| Hậu Thổ Tông | Vàng nâu đất + xanh rêu | Hang đá khoét vách mở trời, cột đá khắc trận văn phát sáng nhẹ, cửa đá trượt | Trống da trầm, tiếng đá lăn | Tông giữ một góc Địa Mạch Đại Trận phong ấn cả Vân Châu; trong sổ tổ sư ghi: 'không rõ trận phong thứ bên ngoài hay giam thứ bên trong' | Trận Văn Sơ Thức: mở được rương cấm chế cấp 1 trong bí cảnh Linh Huyệt (rương phụ, +1 rương mỗi lượt) |
| Xích Viêm Môn | Đỏ son + đen than | Lò cao ống khói đá, sàn đá đen viền dung nham, mái ngói đỏ | Trống trận, tiếng búa rèn | Lõi Địa Hỏa Lô là mảnh giáp trắng rơi từ trời 900 năm trước – cùng chất liệu với giáp Thiên Khiển Sứ Giả | Hỏa Luyện Sơ Pháp: cường hóa vũ khí mọi mức giảm 8% phí linh thạch; luyện đan cấp 1–2 +5% thành công |
| Huyền Băng Cung | Lam băng + trắng tuyết | Cung băng trên đảo giữa hồ, cầu băng trong suốt, đèn băng xanh | Đàn tranh, tiếng nước đóng băng | Mặt Băng Kính Hồ hiện bóng người áo trắng vào đêm giông – cùng bóng trong Mảnh gương cổ (ITM_MANH_GUONG) | Băng Tâm Sơ Thức: +2 ô bán kính nhặt đồ tự động và thấy cấp của quái tinh anh từ xa 10 ô |
| Thanh Mộc Cốc | Xanh lục + nâu gỗ | Nhà gỗ trên rễ khổng lồ, cầu dây leo, đèn đom đóm | Sáo nứa, tiếng chim rừng | Vạn Mộc Linh Thụ giữ hồn mọi đệ tử đã khuất; chi Độc Tôn từng bị cấm vì muốn luyện những hồn ấy | Mộc Linh Sơ Hóa: triệu 1 Mộc Khôi 60 giây (HP 20% chủ, khiêu khích quái quanh 3 ô), hồi 5 phút |

## 3. Lưới khu chức năng (chung 5 tông, map 56×44 ô)

Tầng 0 thấp nhất (phía nam), tầng 3 cao nhất (phía bắc). Khu Hậu Môn đặt theo hướng cổng của từng tông.

| Khu | Tầng | Ô (x,y) cỡ | Ai vào | Khách | Cơ chế |
| --- | --- | --- | --- | --- | --- |
| SONMON | 0 | (22,38) 12×6 | Mọi người | Có | Màn sáng hộ sơn chặn người ngoài; khách cần Khách Khanh Lệnh (2.000 LT, 24 giờ); tên đỏ (sát khí ≥ 100) không vào được |
| QUANGTRUONG | 0 | (8,33) 13×7 | Mọi người | Có | Điểm đến của truyền tống tông (miễn phí cho đệ tử, 1 lượt/5 phút); bảng vàng cống hiến tuần; Nhiệm Vụ Đường 10 lượt/ngày |
| DIENVO | 1 | (2,23) 14×8 | RANK_KYDANH | Không | Hình nhân đo sát thương 60 giây (bảng ghi kỷ lục tông); tỉ thí đồng môn không tính sát khí, không rơi đồ |
| TRUYENCONG | 1 | (18,23) 9×6 | RANK_KYDANH | Không | Học và nâng thần thông bằng cống hiến (skill.hoc_phi_conghien); khảo hạch nội môn (thắng hình nhân Truyền Công) |
| CHINHDIEN | 1 | (29,22) 10×8 | RANK_KYDANH | Không | Chưởng môn giao nhiệm vụ chính tuyến chương tông; lễ phong chức vị Chủ nhật 23h |
| DANPHONG | 1 | (41,23) 13×7 | RANK_KYDANH | Không | Luyện khí vũ khí tại Kiếm Lư: +5% tỉ lệ thành công (chỉ đệ tử Kim) |
| TANGKINH | 2 | (4,12) 12×8 | RANK_NOIMON | Không | Đổi mảnh tàn quyển, đọc 5 trang lore tông (mở dần theo nhiệm vụ tông), Vấn Đáp Tông Môn 12h30 |
| DONGPHU | 2 | (19,13) 10×6 | RANK_NOIMON | Không | Vào Động Phủ riêng (MAP_905); thiền ở đây được +10% tu vi (Nội môn), +15% (Chân truyền), +20% (Hạch tâm trở lên) |
| DAODIA | 2 | (33,11) 18×10 | RANK_NOIMON | Không | Ngộ đạo: ngồi thiền 30 phút/ngày (Nội môn) hoặc 60 phút/ngày (Chân truyền trở lên) cộng 1 điểm tiến độ hệ đạo thân thuộc mỗi 10 phút; trước khi mở hệ đạo, hoàn QST_SECT_KIM_1 để nhận Nhập Môn; hệ thân thuộc DAO_YCANH: chi phí nâng cấp −20%, +1 cấp miễn phí khi mở |
| TOSU | 3 | (6,1) 12×8 | RANK_CHANTRUYEN | Không | Nhiệm vụ tông chương 2–3 (bí mật tổ sư); lễ nhậm chức Thủ tịch; 5 linh vị tổ sư đọc được lore |
| HOSON | 3 | (22,0) 12×9 | RANK_HACHTAM | Không | Trận nhãn Hộ Sơn Đại Trận của Thủ Hộ Sơn Môn (ACT_THUHO, thứ Tư 21h, 20 đợt, file 08 mục 4.2): Hạch tâm trở lên đứng trận nhãn hồi HP Đại Trận 0,5%/giây mỗi người (tối đa 5 người); mọi đệ tử từ Ngưng Khí 5 đánh yêu thú ở tầng 0–1 |
| TRUONGLAO | 3 | (38,2) 12×7 | RANK_TRUONGLAO | Không | Shop trưởng lão (SHOP_TRUONGLAO), bổng lộc ngày, giao nhiệm vụ 'chỉ điểm' cho đệ tử dưới Kết Đan (+20% tu vi khi làm cùng) |
| HAUMON | 0 | (45,31) 11×7 | RANK_KYDANH | Có | Cổng sang bãi Trúc Cơ của vùng, mở level 10; chỉ đệ tử hoặc khách cầm Khách Khanh Lệnh của tông tương sinh |

Tên riêng từng tông (Diễn Võ, Đan Phòng, Hậu Môn, Đạo địa): xem cột `_ten` trong `sect_zone.csv`.

## 4. Vòng lặp tông môn

| Tần suất | Việc | Khu | Thưởng |
| --- | --- | --- | --- |
| Mỗi ngày | Nhiệm vụ tông 10 lượt | Quảng Trường | Cống hiến, tu vi |
| Mỗi ngày | Ngộ đạo 30–60 phút (`ACT_NGODAO`) | Đạo địa | Tiến độ hệ đạo thân thuộc |
| Mỗi ngày | Thiền Động Phủ | Động Phủ Môn | +10–20% tu vi theo chức vị |
| Mỗi tuần | Thủ hộ sơn môn (`ACT_THUHO`, thứ Tư 21h) | Toàn map, trận nhãn tầng 3 | Tu vi, đá, cống hiến; top 1 Hào quang Hộ Sơn |
| Mỗi tuần | Tông chiến (`ACT_TONGCHIEN`, thứ Ba, Năm) | MAP_902 | Buff tông +5%/+3% tu vi cả tuần |
| Chủ nhật 23h | Xét chức vị | Chính Điện | Mở tầng khu mới |
| Theo cảnh giới | Chuỗi bí mật tổ sư QST_SECT_*_1 → 3 | Đạo địa, Tổ Sư Đường | Nhập Môn, lore, danh hiệu Truyền nhân, +1 cấp hệ thân thuộc |

## 5. Quan hệ ngũ hành

| Tông A | Quan hệ | Tông B | Hiệu ứng | Lore |
| --- | --- | --- | --- | --- |
| Thiên Phong Kiếm Tông | SINH | Huyền Băng Cung | Đệ tử Thiên Phong Kiếm Tông dùng đạo địa Huyền Băng Cung 30 phút/ngày bằng Khách Khanh Lệnh; Tông Chiến được lập liên minh chung điểm cờ 1 trận/tuần | Kiếm Tông rèn kiếm bằng nước Băng Kính Hồ |
| Huyền Băng Cung | SINH | Thanh Mộc Cốc | Đệ tử Huyền Băng Cung dùng đạo địa Thanh Mộc Cốc 30 phút/ngày bằng Khách Khanh Lệnh; Tông Chiến được lập liên minh chung điểm cờ 1 trận/tuần | Băng Cung tưới Linh Thụ mỗi trăm năm |
| Thanh Mộc Cốc | SINH | Xích Viêm Môn | Đệ tử Thanh Mộc Cốc dùng đạo địa Xích Viêm Môn 30 phút/ngày bằng Khách Khanh Lệnh; Tông Chiến được lập liên minh chung điểm cờ 1 trận/tuần | Thanh Mộc cấp gỗ linh cho lò Xích Viêm |
| Xích Viêm Môn | SINH | Hậu Thổ Tông | Đệ tử Xích Viêm Môn dùng đạo địa Hậu Thổ Tông 30 phút/ngày bằng Khách Khanh Lệnh; Tông Chiến được lập liên minh chung điểm cờ 1 trận/tuần | Lửa Xích Viêm nung đá trận Hậu Thổ |
| Hậu Thổ Tông | SINH | Thiên Phong Kiếm Tông | Đệ tử Hậu Thổ Tông dùng đạo địa Thiên Phong Kiếm Tông 30 phút/ngày bằng Khách Khanh Lệnh; Tông Chiến được lập liên minh chung điểm cờ 1 trận/tuần | Hậu Thổ dâng quặng cho Kiếm Tông |
| Thiên Phong Kiếm Tông | KHAC | Thanh Mộc Cốc | Tông Chiến: hạ đệ tử Thanh Mộc Cốc được ×1,5 cống hiến; sự kiện tuần Ngũ Hành Tranh Phong ghép cặp hai tông; không cấp Khách Khanh Lệnh vào đạo địa | Kiếm Tông chặt cây Linh Thụ năm xưa – mối thù 300 năm |
| Thanh Mộc Cốc | KHAC | Hậu Thổ Tông | Tông Chiến: hạ đệ tử Hậu Thổ Tông được ×1,5 cống hiến; sự kiện tuần Ngũ Hành Tranh Phong ghép cặp hai tông; không cấp Khách Khanh Lệnh vào đạo địa | Rễ Linh Thụ xuyên thủng trận Hậu Thổ |
| Hậu Thổ Tông | KHAC | Huyền Băng Cung | Tông Chiến: hạ đệ tử Huyền Băng Cung được ×1,5 cống hiến; sự kiện tuần Ngũ Hành Tranh Phong ghép cặp hai tông; không cấp Khách Khanh Lệnh vào đạo địa | Hậu Thổ đắp đê chặn mạch nước Băng Cung |
| Huyền Băng Cung | KHAC | Xích Viêm Môn | Tông Chiến: hạ đệ tử Xích Viêm Môn được ×1,5 cống hiến; sự kiện tuần Ngũ Hành Tranh Phong ghép cặp hai tông; không cấp Khách Khanh Lệnh vào đạo địa | Băng Cung từng dập lò Xích Viêm |
| Xích Viêm Môn | KHAC | Thiên Phong Kiếm Tông | Tông Chiến: hạ đệ tử Thiên Phong Kiếm Tông được ×1,5 cống hiến; sự kiện tuần Ngũ Hành Tranh Phong ghép cặp hai tông; không cấp Khách Khanh Lệnh vào đạo địa | Xích Viêm nung chảy kiếm tổ sư Thiên Phong |

## 6. Nhiệm vụ tông 3 chương

| Mã | Level | Tên | Mô tả |
| --- | --- | --- | --- |
| QST_SECT_KIM_1 | 10 | Nhập Kiếm Trủng | Lần đầu được vào Kiếm Trủng khi lên Nội môn; ngồi ngộ đạo để nhận Nhập Môn: Kiếm Ý Sơ Ngộ: +3% sát thương thần thông A01; vệt kiếm ý mờ sau mỗi đòn A01 |
| QST_SECT_KIM_2 | 19 | Bí mật tổ sư | Từ Đường Lão Bộc kể về Phong Vô Trần; tìm trang di cảo trong bãi Kết Đan. Hé lộ: Tổ sư từng chém đôi một đạo Thiên Kiếp rồi mất tích; Kiếm Trủng giữ nửa thanh kiếm gãy còn vết sét chưa tắt |
| QST_SECT_KIM_3 | 37 | Di nguyện tổ sư | Ngộ đạo dưới Kiếm Trủng khi đã mở DAO_YCANH, nhận di nguyện tổ sư. Mở mạch 'trời có thể bị chém' – người chơi Kim được dẫn tới Thiên Khiển sớm nhất (QST_SECT_KIM_3) |
| QST_SECT_THO_1 | 10 | Nhập Trận Đài Cửu Cung | Lần đầu được vào Trận Đài Cửu Cung khi lên Nội môn; ngồi ngộ đạo để nhận Nhập Môn: Trận Văn Sơ Thức: mở được rương cấm chế cấp 1 trong bí cảnh Linh Huyệt (rương phụ, +1 rương mỗi lượt) |
| QST_SECT_THO_2 | 19 | Bí mật tổ sư | Từ Đường Lão Bộc kể về Thạch Kiên; tìm trang di cảo trong bãi Kết Đan. Hé lộ: Tông giữ một góc Địa Mạch Đại Trận phong ấn cả Vân Châu; trong sổ tổ sư ghi: 'không rõ trận phong thứ bên ngoài hay giam thứ bên trong' |
| QST_SECT_THO_3 | 46 | Di nguyện tổ sư | Ngộ đạo dưới Trận Đài Cửu Cung khi đã mở DAO_CAMCHE, nhận di nguyện tổ sư. Gieo nghi vấn 'thế giới là cái lồng' (GĐ3) – lời giải nằm ở Cấm chế cấp 10 |
| QST_SECT_HOA_1 | 10 | Nhập Địa Hỏa Lô | Lần đầu được vào Địa Hỏa Lô khi lên Nội môn; ngồi ngộ đạo để nhận Nhập Môn: Hỏa Luyện Sơ Pháp: cường hóa vũ khí mức +1 tới +6 giảm 10% phí linh thạch |
| QST_SECT_HOA_2 | 19 | Bí mật tổ sư | Từ Đường Lão Bộc kể về Viêm Liệt Tử; tìm trang di cảo trong bãi Kết Đan. Hé lộ: Lõi Địa Hỏa Lô là mảnh giáp trắng rơi từ trời 900 năm trước – cùng chất liệu với giáp Thiên Khiển Sứ Giả |
| QST_SECT_HOA_3 | 37 | Di nguyện tổ sư | Ngộ đạo dưới Địa Hỏa Lô khi đã mở DAO_PHAPBAO, nhận di nguyện tổ sư. Cho người chơi bằng chứng vật chất đầu tiên rằng Thiên Khiển là 'người', không phải thiên tai |
| QST_SECT_THUY_1 | 10 | Nhập Băng Kính Hồ | Lần đầu được vào Băng Kính Hồ khi lên Nội môn; ngồi ngộ đạo để nhận Nhập Môn: Băng Tâm Sơ Thức: +2 ô bán kính nhặt đồ tự động và thấy cấp của quái tinh anh từ xa 10 ô |
| QST_SECT_THUY_2 | 19 | Bí mật tổ sư | Từ Đường Lão Bộc kể về Băng Tâm Tiên Tử; tìm trang di cảo trong bãi Kết Đan. Hé lộ: Mặt Băng Kính Hồ hiện bóng người áo trắng vào đêm giông – cùng bóng trong Mảnh gương cổ (ITM_MANH_GUONG) |
| QST_SECT_THUY_3 | 37 | Di nguyện tổ sư | Ngộ đạo dưới Băng Kính Hồ khi đã mở DAO_THANTHUC, nhận di nguyện tổ sư. Nối trực tiếp mạch Mảnh gương cổ: đệ tử Thủy là người đầu tiên thấy chủ cũ của gương |
| QST_SECT_MOC_1 | 10 | Nhập Vạn Mộc Linh Thụ | Lần đầu được vào Vạn Mộc Linh Thụ khi lên Nội môn; ngồi ngộ đạo để nhận Nhập Môn: Mộc Linh Sơ Hóa: triệu 1 Mộc Khôi 60 giây (HP 20% chủ, khiêu khích quái quanh 3 ô), hồi 5 phút |
| QST_SECT_MOC_2 | 19 | Bí mật tổ sư | Từ Đường Lão Bộc kể về Mộc Linh Bà Bà; tìm trang di cảo trong bãi Kết Đan. Hé lộ: Vạn Mộc Linh Thụ giữ hồn mọi đệ tử đã khuất; chi Độc Tôn từng bị cấm vì muốn luyện những hồn ấy |
| QST_SECT_MOC_3 | 55 | Di nguyện tổ sư | Ngộ đạo dưới Vạn Mộc Linh Thụ khi đã mở DAO_PHANTHAN, nhận di nguyện tổ sư. Đặt câu hỏi đạo đức cho hệ Luyện Hồn (Phiên Đạo hay Độ Đạo) và mở đường Phân Thân |

## 7. Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Nhiệm vụ chính tuyến cần khu chưa đủ chức vị (QST_MAIN_204 lên Tàng Kinh ở Trúc Cơ 9) | Được dẫn vào khu đó khi đang làm mục tiêu; xong thì màn sáng khóa lại |
| Khách đứng trong tông khi Khách Khanh Lệnh hết hạn | Dịch chuyển ra Sơn Môn, không mất đồ |
| Người tên đỏ (sát khí ≥ 100) | Không qua Sơn Môn, kể cả đệ tử; dùng truyền tống tông vẫn được về Quảng Trường |
| Thủ hộ sơn môn lúc tông chỉ có vài người online | HP Đại Trận và số quái mỗi đợt nhân theo số người tham gia lúc bắt đầu (file 08 mục 4.2) |
| Mất chức Thủ tịch | Mất Pháp tướng Thủ tịch, giữ bản 'cựu' mờ 7 ngày |

## 8. Tiêu chí hoàn thành

- [ ] 5 map tông 56×44, 4 tầng, khu đúng `sect_zone.csv`, NPC đứng trong khu.
- [ ] Màn sáng khóa theo `rank_yc`; nhiệm vụ chính tuyến được miễn.
- [ ] Hậu môn GATE_36–40 chỉ cho đệ tử hoặc khách có Khách Khanh Lệnh của tông tương sinh.
- [ ] Ngộ đạo, Nhập Môn, bonus Động Phủ tính ở server.
- [ ] `ACT_THUHO` chạy 20 đợt, trận nhãn hồi HP Đại Trận.
