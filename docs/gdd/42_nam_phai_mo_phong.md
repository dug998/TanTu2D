# 42 – Năm hướng phát triển theo 5 tông môn: mô phỏng PvP, đánh quái, đi ải

> Nguồn: `v9_combat.py`. Kết quả: `sect_identity.csv`, `pvp_matrix.csv`, `pvp_he_so.csv`, `team_sim.csv`, `sect_balance_log.csv`, `pvp_balance_log.csv`. Luật kiểm: LT20.

## 1. Cách mô phỏng

- Nhân vật dựng từ dữ liệu thật: chỉ số gốc + tiềm năng (20 + 5×level + 10 mỗi lần đột phá, chia theo phái) + trang bị bậc khuyến nghị (phẩm Linh, cường hóa khuyến nghị) + bị động theo cấp kỹ năng (cấp = 1 + (level − level mở) / 4).
- Sát thương: Công × hệ số chiêu × (1 − Thủ/(Thủ + 300 + 50×level)) × chí mạng × khắc hệ; PvP × 0,5.
- **Đánh quái**: bầy 8 quái + 5 giây di chuyển giữa bầy, đo quái/phút, máu mất/phút. **Boss**: 1 mục tiêu HP ×400, đo sát thương/giây.
- **PvP**: đấu tay đôi trên trục khoảng cách 1D: cận chiến áp sát (Kim, Hỏa chạy nhanh hơn 10%), tầm xa lùi diều (tốc lùi 75%), khống chế khóa hành động, vòng bo co lại sau 45 giây (mất 3% máu tối đa/giây).
- **Đi ải 5 người**: đội 5 cùng phái so với đội đủ 5 hệ (Ngũ Hành Viên Mãn +12%).

## 2. Bản sắc 5 phái (thang 0–10 so với phái cao nhất)

| Phái | Đơn mục tiêu | Dọn quái | Sống sót | Khống chế | Hỗ trợ | Sát thương boss/giây | Quái/phút |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Kim – Thiên Phong Kiếm Tông | 10.0 (mục tiêu 10) | 8.3 (7) | 5.3 (4) | 0.0 (1.5) | 0.0 (1) | 5507 | 38.1 |
| Thổ – Hậu Thổ Tông | 7.4 (mục tiêu 5.5) | 7.4 (6) | 10.0 (10) | 9.2 (9) | 2.9 (3) | 3383 | 33.6 |
| Hỏa – Xích Viêm Môn | 9.2 (mục tiêu 8) | 10.0 (10) | 5.6 (5) | 0.0 (2) | 0.0 (1) | 6108 | 45.7 |
| Thủy – Huyền Băng Cung | 8.4 (mục tiêu 6.5) | 8.0 (8.5) | 6.5 (7) | 10.0 (10) | 0.0 (3) | 4899 | 36.5 |
| Mộc – Thanh Mộc Cốc | 6.7 (mục tiêu 5.5) | 6.4 (5) | 8.9 (7) | 8.2 (6) | 10.0 (10) | 3499 | 29.3 |

Thứ hạng đúng ý đồ: Kim cao nhất đơn mục tiêu, Hỏa cao nhất dọn quái, Thổ cao nhất sống sót, Thủy cao nhất khống chế, Mộc cao nhất hỗ trợ. Từng con số còn lệch mục tiêu tới ±2 (Thổ, Thủy đơn mục tiêu cao hơn mục tiêu) – chấp nhận vì thứ hạng mới là thứ người chơi cảm nhận.

Để đạt bản sắc, v9 sửa dữ liệu kỹ năng (ghi chú 'v9:' trong `effect.csv`): Thổ Thủ +8→25%, HP +8→20%; Thủy đóng băng 2–3 giây, chậm 4 giây; Kim thêm giảm hồi máu 30→40% (khắc Mộc) và lướt 6 ô trước Nhất Kiếm Phá Không; Mộc chậm 10→15%; hệ số sát thương đơn/diện rộng và đánh thường từng phái (`sect.danh_thuong_bp`).

## 3. Hướng phát triển và NSO tương ứng

| Phái | Giống NSO | Mạnh | Yếu | Vai trong đội |
| --- | --- | --- | --- | --- |
| Kim – Thiên Phong Kiếm Tông | Kiếm (NSO): chí mạng, dồn sát thương đơn, máu mỏng | Đòn đơn mạnh nhất (Phá Giáp → Nhất Kiếm Phá Không), lướt áp sát, giảm hồi máu đối thủ – khắc Mộc | Máu mỏng, không khống chế; bị Hỏa khắc; cần chọn lúc vào | Kết liễu, săn healer |
| Thổ – Hậu Thổ Tông | Không có trong NSO: tank thật – khiêu khích, choáng, chịu đòn | Chịu đòn tốt nhất, khống chế nhiều nhất cả đội, khiên khi lao vào | Sát thương thấp; diều không được; bị Mộc khắc (độc xuyên giáp) | Đỡ đòn, gom quái, mở giao tranh |
| Hỏa – Xích Viêm Môn | Đao/Tiêu (NSO): thiêu đốt, nổ diện rộng, dọn bầy nhanh nhất | Dọn bầy nhanh nhất (Hỏa Thần + Hỏa Long hút quái), kích nổ thiêu | Máu vừa, không khống chế; bị Thủy khắc; tốn linh lực | Sát thương diện rộng |
| Thủy – Huyền Băng Cung | Cung/Kunai (NSO): đóng băng, làm chậm, sát thương đơn yếu | Khống chế mềm mạnh nhất (đóng băng, chậm), giữ khoảng cách, vỡ băng | Sát thương đơn thấp khi không bấm combo; bị Thổ khắc | Khống chế, giữ khoảng cách |
| Mộc – Thanh Mộc Cốc | Quạt (NSO): hồi máu, khiên, độc chồng tầng | Hồi máu, khiên đội, hồi sinh; độc thắng trận dài; trói | Tự đánh quái chậm nhất; bị Kim khắc (giảm hồi máu) | Hồi máu, khiên, hồi sinh |

## 4. PvP: tỉ lệ thắng (hàng thắng cột)

### Level 18

|  | KIM | THO | HOA | THUY | MOC | Trung bình |
| --- | --- | --- | --- | --- | --- | --- |
| KIM | – | 0.92 | 0.0 | 0.17 | 1.0 (khắc) | 0.52 |
| THO | 0.08 | – | 1.0 | 0.67 (khắc) | 0.0 | 0.44 |
| HOA | 1.0 (khắc) | 0.04 | – | 0.0 | 0.83 | 0.47 |
| THUY | 0.79 | 0.5 | 1.0 (khắc) | – | 0.0 | 0.57 |
| MOC | 0.0 | 1.0 (khắc) | 0.17 | 1.0 | – | 0.54 |

### Level 36

|  | KIM | THO | HOA | THUY | MOC | Trung bình |
| --- | --- | --- | --- | --- | --- | --- |
| KIM | – | 0.67 | 0.17 | 0.21 | 1.0 (khắc) | 0.51 |
| THO | 0.5 | – | 0.96 | 0.79 (khắc) | 0.0 | 0.56 |
| HOA | 0.92 (khắc) | 0.04 | – | 0.0 | 0.92 | 0.47 |
| THUY | 0.75 | 0.29 | 1.0 (khắc) | – | 0.0 | 0.51 |
| MOC | 0.0 | 0.96 (khắc) | 0.0 | 1.0 | – | 0.49 |

### Level 54

|  | KIM | THO | HOA | THUY | MOC | Trung bình |
| --- | --- | --- | --- | --- | --- | --- |
| KIM | – | 0.38 | 0.0 | 0.38 | 1.0 (khắc) | 0.44 |
| THO | 0.46 | – | 1.0 | 0.29 (khắc) | 0.0 | 0.44 |
| HOA | 0.96 (khắc) | 0.0 | – | 0.0 | 1.0 | 0.49 |
| THUY | 0.38 | 0.92 | 1.0 (khắc) | – | 0.0 | 0.57 |
| MOC | 0.0 | 1.0 (khắc) | 0.0 | 1.0 | – | 0.5 |

Luật PvP (file 01 mục PvP): khắc hệ ±15%; hồi máu và khiên ×0,5; tự hồi ×0,6; vòng bo sau 45 giây. Hệ số sát thương PvP theo phái × level ở `pvp_he_so.csv` (giữa mốc nội suy tuyến tính):

| Phái | Level 18 | Level 36 | Level 54 |
| --- | --- | --- | --- |
| KIM | 8170 | 9160 | 9510 |
| THO | 10020 | 9430 | 8910 |
| HOA | 7540 | 8510 | 8650 |
| THUY | 12390 | 13410 | 11500 |
| MOC | 10940 | 9380 | 10870 |

Kết quả: mọi phái thắng trung bình 45–56% ở cả 3 mốc. Vòng khắc ngũ hành rõ: Kim → Mộc → Thổ → Thủy → Hỏa → Kim. Ngoài cặp khắc còn vài cặp lệch mạnh do kiểu đánh: Mộc thắng Thủy (độc + hồi máu thắng người diều không đủ sát thương), Thổ thắng Hỏa (chịu được đợt nổ rồi khóa), Kim thắng Thổ ở level thấp (xuyên giáp trước khi Thổ đủ bị động).

## 5. Đi ải đội 5 người

| Level | Đội | Sát thương boss/giây | Sống sót tương đối | Quái/phút cả đội |
| --- | --- | --- | --- | --- |
| 36 | 5 x KIM | 28967 | 0.55 | 204.0 |
| 36 | 5 x THO | 16784 | 1.0 | 181.0 |
| 36 | 5 x HOA | 21331 | 0.55 | 216.0 |
| 36 | 5 x THUY | 18763 | 0.55 | 173.0 |
| 36 | 5 x MOC | 15844 | 1.0 | 153.0 |
| 36 | Đủ 5 hệ (Ngũ Hành Viên Mãn +12%) | 22778 | 1.0 | 207.6 |
| 54 | 5 x KIM | 45935 | 0.55 | 204.0 |
| 54 | 5 x THO | 28683 | 1.0 | 184.0 |
| 54 | 5 x HOA | 62988 | 0.55 | 272.0 |
| 54 | 5 x THUY | 50085 | 0.55 | 240.0 |
| 54 | 5 x MOC | 31935 | 1.0 | 158.0 |
| 54 | Đủ 5 hệ (Ngũ Hành Viên Mãn +12%) | 49196 | 1.0 | 237.0 |

Đội 5 Hỏa có sát thương thô cao nhất nhưng sống 55% thời gian → sát thương thực ≈ 0,55 × số trên, thấp hơn đội đủ 5 hệ. Đội đủ hệ còn có 5 phản ứng tương sinh (file 43) không tính trong bảng.

## 6. Hai rủi ro

- **Kèo quá tuyệt đối**: mô phỏng cho 42/60 lượt cặp (3 mốc) thắng ≥ 90% hoặc ≤ 10% (oẳn tù tì). Trung bình cân nhưng từng trận có thể thấy 'chọn phái là biết kết quả'. Game thật có né, trang bị, thao tác nên mềm hơn; nếu test người thật vẫn thấy kèo không lật được thì giảm khắc từ ±15% xuống ±10% và tăng thời gian giải khống chế PvP (giảm dần hiệu lực đã có ở `buff.giam_dan_pvp`).
- **Mô phỏng 1D, chưa tính combo**: PvP thật 2D có né vùng, combo cộng thêm ~10% sát thương mỗi phái (đều nhau nên tỉ lệ thắng ít đổi). Chạy lại `v9_combat.py` sau mỗi lần sửa kỹ năng; test người thật ở bản nội bộ.
