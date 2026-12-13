# 01 – Chỉ số và công thức chiến đấu

> **v9:** luật PvP mới ở mục 'PvP (v9)' cuối file: khắc hệ ±15%, hồi máu/khiên ×0,5, tự hồi ×0,6, vòng bo 45 giây, hệ số sát thương PvP theo phái × level (`pvp_he_so.csv`). Mô phỏng ở file 42.
>
> **v6:** số liệu và luật chuẩn nằm trong CSV theo file 32 (`data/base_stats.csv, effect.csv, buff.csv`). Bảng trong file này để đọc và giải thích; khi khác CSV thì CSV đúng. Luồng xử lý và trường hợp biên: file 33 mục 1, 7.


> Phụ thuộc: 00. Được dùng bởi: 02, 03, 04, 06, 09.
> Dữ liệu: `data/base_stats.csv`.
> Ký hiệu: `L` = level nội bộ (0–63), `R` = chỉ số cảnh giới lớn (0 = Phàm nhân, 1 = Ngưng Khí … 7 = Vấn Đỉnh).

## 1. Danh sách chỉ số

### 1.1 Tiềm năng (người chơi tự cộng điểm, giống NSO)

| Mã | Tên | Mỗi điểm cho | Ghi chú |
| --- | --- | --- | --- |
| `POT_LUC` | Lực Đạo | +3 Công (phái cận chiến: Kim, Thổ, Hỏa), +1 Công (phái tầm xa) | |
| `POT_THAN` | Ngộ Tính | +3 Công (phái tầm xa: Thủy, Mộc), +1 Công (phái cận chiến), +15 Linh lực | |
| `POT_THANPHAP` | Thân Pháp | +3 Chính xác, +2 Né tránh, +0,02% Bạo kích | |
| `POT_CANCOT` | Căn Cốt | +25 HP, +1,5 Thủ | Làm tròn xuống khi tính tổng |

Nguồn điểm tiềm năng:

| Nguồn | Điểm |
| --- | --- |
| Khởi đầu (Phàm nhân) | 20 |
| Mỗi tầng lên (63 tầng) | +5 |
| Mỗi lần đột phá đại cảnh giới thành công (6 lần) | +10 |
| **Tổng ở Vấn Đỉnh tầng 9** | **395** |

- Tẩy điểm: dùng `PIL_TAYTUY` (Tẩy Tủy Đan), hoàn toàn bộ điểm. Lần đầu miễn phí.
- Chặn: một tiềm năng không vượt quá 60% tổng điểm đã có, để tránh build lệch cực đoan.

### 1.2 Chỉ số chiến đấu

| Mã | Tên | Kiểu | Mặc định |
| --- | --- | --- | --- |
| `HP` | Khí huyết | số | bảng gốc |
| `MP` | Linh lực | số | bảng gốc |
| `ATK` | Công | số | bảng gốc |
| `DEF` | Thủ | số | bảng gốc |
| `HIT` | Chính xác | số | bảng gốc |
| `EVA` | Né tránh | số | bảng gốc |
| `CRIT` | Bạo kích | % | 5% |
| `CRIT_DMG` | Bạo thương | % | 50% (đòn bạo kích gây 150%) |
| `CRIT_RES` | Kháng bạo | % | 0% |
| `PEN` | Xuyên thủ | % | 0%, tối đa 50% |
| `LIFESTEAL` | Hút huyết | % | 0%, tối đa 15% |
| `ELEM_ATK` | Ngũ hành công | số | 0 |
| `ELEM_RES_KIM` … `ELEM_RES_THO` | Kháng từng hệ (5 chỉ số) | số | 0 |
| `DMG_UP` | Tăng sát thương | % | 0% |
| `DMG_DOWN` | Giảm sát thương nhận | % | 0%, tối đa 40% |
| `MOVE_SPD` | Tốc chạy | % | 100% |
| `HP_REGEN`, `MP_REGEN` | Hồi phục mỗi 5 giây | % HP/MP tối đa | xem mục 5 |

### 1.3 Chỉ số gốc theo level

Công thức (làm tròn xuống). Bảng đầy đủ 0–63 ở `data/base_stats.csv`.

```
HP_base(L)  = 200 + 60·L + 3·L²
MP_base(L)  = 100 + 20·L + L²
ATK_base(L) = 20 + 6·L + 0,3·L²
DEF_base(L) = 10 + 3·L + 0,15·L²
HIT_base(L) = 100 + 5·L
EVA_base(L) = 50 + 3·L
```

| Mốc | L | HP | MP | Công | Thủ |
| --- | --- | --- | --- | --- | --- |
| Phàm nhân | 0 | 200 | 100 | 20 | 10 |
| Ngưng Khí 9 | 9 | 983 | 361 | 98 | 49 |
| Trúc Cơ 9 | 18 | 2.252 | 784 | 225 | 112 |
| Kết Đan 9 | 27 | 4.007 | 1.369 | 400 | 200 |
| Nguyên Anh 9 | 36 | 6.248 | 2.116 | 624 | 312 |
| Hóa Thần 9 | 45 | 8.975 | 3.025 | 897 | 448 |
| Anh Biến 9 | 54 | 12.188 | 4.096 | 1.218 | 609 |
| Vấn Đỉnh 9 | 63 | 15.887 | 5.329 | 1.588 | 794 |

### 1.4 Thứ tự cộng chỉ số

```
Chỉ số cuối = (Gốc + Tiềm năng + Trang bị phẳng + Linh văn + Linh thú phẳng + Tọa kỵ phẳng)
              × (1 + Tổng % từ công pháp, buff, bộ trang bị, danh hiệu, hào quang)
```

Mọi % cộng dồn theo kiểu cộng, không nhân chồng. Ví dụ +10% và +15% thành +25%.

## 2. Công thức sát thương

Áp dụng cho mọi đòn đánh (người → quái, quái → người, người → người).

### Bước 1 – Trúng hay trượt

```
tỉ_lệ_trúng = clamp( 90% + (HIT_công − EVA_thủ) / (10 × (L_công + 10)), 60%, 100% )
```

Kỹ năng có cờ `luôn_trúng = true` bỏ qua bước này.

### Bước 2 – Sát thương thô

```
thô = ATK_công × hệ_số_kỹ_năng% + sát_thương_cộng_thêm_kỹ_năng
```

Đánh thường có hệ số 100%. Hệ số của từng kỹ năng ghi ở file 03.

### Bước 3 – Giảm theo Thủ

```
Thủ_hiệu_lực = DEF_thủ × (1 − PEN_công)
K            = 300 + 50 × L_công
giảm_thủ     = Thủ_hiệu_lực / (Thủ_hiệu_lực + K)
sau_thủ      = thô × (1 − giảm_thủ)
```

Ví dụ: Thủ 2.000 bị đánh bởi người L63 (K = 3.450) thì giảm 36,7%.

### Bước 4 – Ngũ hành tương khắc

Vòng khắc: Kim → Mộc → Thổ → Thủy → Hỏa → Kim.

| Quan hệ | Hệ số `E` |
| --- | --- |
| Hệ người đánh khắc hệ người nhận | 1,25 |
| Hệ người nhận khắc hệ người đánh | 0,75 |
| Còn lại | 1,00 |

Quái cũng có hệ (ghi ở file 06). Quái không hệ thì `E = 1,00`.

```
bonus_hệ = clamp( 1 + (ELEM_ATK_công − ELEM_RES_[hệ_công]_thủ) / 1000, 0,8, 1,5 )
```

### Bước 5 – Áp chế cảnh giới

`d = R_công − R_thủ` (chênh lệch đại cảnh giới, không tính tầng).

| d | Hệ số `A` |
| --- | --- |
| d < 0 (đánh người cảnh giới cao hơn) | max(0,4; 1 + 0,15 × d) |
| d = 0 | 1,0 |
| d > 0 (đánh người cảnh giới thấp hơn) | min(1,3; 1 + 0,10 × d) |

Ví dụ: Trúc Cơ đánh Nguyên Anh (d = −2) chỉ gây 70% sát thương.

### Bước 6 – Bạo kích

```
tỉ_lệ_bạo = clamp(CRIT_công − CRIT_RES_thủ, 0%, 75%)
nếu bạo: hệ_số_bạo = 1 + CRIT_DMG_công   (mặc định 1,5)
không bạo: hệ_số_bạo = 1
```

### Bước 7 – Tổng hợp

```
cuối = sau_thủ × E × bonus_hệ × A × hệ_số_bạo
       × (1 + DMG_UP_công) × (1 − DMG_DOWN_thủ)
       × hệ_số_PvP × ngẫu_nhiên(0,95; 1,05)
cuối = max(1, làm_tròn_xuống(cuối))
```

- `hệ_số_PvP` = 0,5 khi người đánh người, 1,0 trong mọi trường hợp khác.
- Hút huyết: hồi `cuối × LIFESTEAL` HP cho người đánh. Trong PvP chỉ tính một nửa.

### Bước 8 – Hiển thị

| Loại | Màu số bay |
| --- | --- |
| Thường | Trắng |
| Bạo kích | Vàng, cỡ chữ ×1,5 |
| Khắc hệ (E = 1,25) | Viền màu của hệ người đánh |
| Bị khắc (E = 0,75) | Xám |
| Trượt | Chữ "Né" |
| Hồi máu | Xanh lá |

Màu hệ: Kim `#E8C547`, Mộc `#4CAF50`, Thủy `#3FA9F5`, Hỏa `#F0533A`, Thổ `#A0703C`.

## 2b. Các loại tác động khác (bổ sung)

### Sát thương theo thời gian (thiêu, độc, chảy máu)

- Tính một lần lúc gắn hiệu ứng: `mỗi_lần = ATK_công × hệ_số` rồi qua **bước 3 (Thủ)**, **bước 4 (ngũ hành)** và **bước 5 (áp chế)**. Không bạo kích, không ngẫu nhiên.
- Mỗi giây gây `mỗi_lần`. Hút huyết không kích hoạt từ sát thương theo thời gian.
- Cùng một hiệu ứng từ cùng một người: gắn lại thì làm mới thời gian, không cộng dồn (trừ kỹ năng ghi rõ "tầng", ví dụ Vạn Cổ Phệ Tâm). Từ hai người khác nhau: tồn tại song song.
- Chảy máu tính theo % HP tối đa: không áp lên boss, PvP chỉ tính một nửa.

### Hồi máu

```
hồi = ATK_người_hồi × hệ_số × (1 + tăng_hiệu_quả_hồi_người_hồi) × (1 − giảm_hồi_người_nhận)
```

- Hồi máu có thể bạo kích với tỉ lệ bằng một nửa Bạo kích của người hồi, hệ số bạo cố định ×1,5.
- Trong PvP (tông chiến, Luận Kiếm Đài, PK tự do), lượng hồi nhân 0,7.
- Hồi không vượt HP tối đa. Phần dư không thành khiên.

### Khiên

- Sát thương trừ vào khiên trước, hết khiên mới trừ HP.
- Nhiều khiên cùng lúc: trừ khiên sắp hết hạn trước. Tổng khiên tối đa bằng 50% HP tối đa.
- Khiên không chặn sát thương theo thời gian của Thiên Kiếp.

### Phản đòn và hút huyết

- Sát thương phản đòn là sát thương thật: bỏ qua Thủ, không bạo kích, **không kích hoạt** phản đòn hay hút huyết của bất kỳ ai. Không thể tạo vòng lặp.
- Hút huyết chỉ kích hoạt từ đòn đánh trực tiếp (bước 7).

### Cộng dồn buff và debuff

- Cùng mã buff: không cộng dồn, lấy giá trị cao nhất, thời gian lấy cái còn lâu hơn.
- Khác mã nhưng cùng chỉ số: cộng dồn theo kiểu cộng (xem 1.4), chịu giới hạn tối đa của chỉ số.
- Giới hạn tổng: tăng Thủ từ buff tối đa +60%, giảm Thủ của mục tiêu tối đa −40%, làm chậm tối đa 70%.

### Nhịp đánh

- **Khóa chung (global cooldown):** sau mỗi thần thông, 0,5 giây mới dùng được thần thông khác. Đánh thường không chịu khóa chung.
- **Đánh thường:** 1 đòn mỗi 0,8 giây. Tầm 1,5 ô (phái cận) hoặc 5 ô (phái xa).
- **Đường nhìn:** đòn tầm xa và vùng tại điểm bị tường và vật cản cao chặn. Đòn cận chiến và vùng quanh mình không bị chặn. Ô vật cản đánh dấu trong tilemap (file 06).

### Làm tròn

- Mọi phép tính dùng số thực, chỉ làm tròn xuống ở kết quả cuối trước khi trừ máu hoặc hiển thị.
- Hiển thị số lớn: từ 10.000 trở lên rút gọn (12,5K; 3,2M) trên số bay; bảng nhân vật hiện đủ.

## 2c. Uy áp cường giả và áp chế của Thiên Đạo

Trong thế giới tu tiên, người cảnh giới cao tỏa ra **uy áp** khiến người thấp hơn khó cử động. Cơ chế này cho người chơi mục tiêu để vươn lên và giữ cân bằng giữa các cảnh giới.

### Uy áp (khi thù địch)

| Điều kiện | Hiệu ứng lên người cảnh giới thấp hơn |
| --- | --- |
| Hai bên đang thù địch (đánh được nhau theo luật PK file 09, hoặc ở tông chiến, Chiến Vực, map VIP U Minh), hoặc là boss/quái với người chơi | Áp dụng khi người cao hơn đứng trong **6 ô** |
| Chênh `d` đại cảnh giới (d = R_cao − R_thấp) | d = 1: không có. d ≥ 2: `BUFF_UYAP` |
| `BUFF_UYAP` | −10% tốc chạy và **−10% tốc thi triển** (thời gian vận chiêu và animation đánh dài hơn, hồi chiêu +10%) cho mỗi mức chênh từ 2 trở lên. Tối đa −30% |
| Thêm khi d ≥ 3 | Mỗi 10 giây có 20% bị "Khí huyết ngưng trệ" 1 giây (không dùng được thần thông) |
| Hiển thị | Viền tối mờ quanh màn hình người bị uy áp, chữ "Uy áp" trên đầu, khí tức màu hệ tỏa quanh người cao cảnh giới |
| Chống | `PIL_DINHTHAN` (Định Thần Đan) giảm 50% uy áp trong 5 phút. Công pháp và trang bị GĐ2 có thể thêm "kháng uy áp" |

**Không bao giờ áp uy áp** lên đồng đội cùng tổ đội, người cùng gia tộc (đồng đội được bảo hộ), và không áp trong Luận Kiếm Đài (đã ghép theo nhóm cảnh giới).

Uy áp cộng dồn với áp chế sát thương ở bước 5 (người thấp hơn vốn đã gây ít sát thương hơn). Ngoài thù địch (cùng đội, cùng gia tộc, ở thành), người cao cảnh giới chỉ có **khí tức hiển thị** (hào quang nhẹ theo cảnh giới) để người khác nhận ra, không có hiệu ứng xấu.

### Áp chế của Thiên Đạo (người cao về map thấp)

Khi người chơi ở map có cảnh giới **thấp hơn cảnh giới mình từ 2 đại cảnh giới trở lên** (ví dụ Hóa Thần vào bãi Trúc Cơ):

| Hiệu ứng `BUFF_THIENDAO_APCHE` | Lý do |
| --- | --- |
| Chỉ số bị ép về mức chỉ số gốc của **cảnh giới cao nhất của map + 1** (trang bị vẫn cộng nhưng tổng không vượt mức đó) | Không vào map thấp "dọn sạch" quái |
| Tu vi từ quái = 0 (đã có luật chênh level, file 06) | |
| Đồ rơi chỉ còn 10%, không rơi đồ phẩm Linh trở lên, không rơi vật phẩm sự kiện | Không cướp tài nguyên của người mới |
| Không hưởng linh mạch; không tham gia tranh thủ lĩnh bãi | Nhường chỗ cho người đúng cảnh giới |
| Boss thế giới thấp hơn mình 2 cảnh giới: không nhận rương | |
| Ngoại lệ | Đi cùng đội có đồ đệ (sư đồ, file 19), làm nhiệm vụ cần đến map đó, sự kiện ghi rõ cho phép: không bị áp chế chỉ số, nhưng vẫn không nhận đồ rơi hiếm |

Thông báo khi vào map: "Thiên Đạo áp chế: tu vi của ngươi quá cao so với nơi này."

## 3. Điều kiện chiến đấu

- Vào trạng thái chiến đấu khi gây hoặc nhận sát thương. Thoát sau 6 giây không có sát thương.
- Thời gian hồi kỹ năng và đánh thường giữ theo khung NSO hiện tại. Giá trị cụ thể ghi ở file 03.
- Tiêu hao Linh lực theo từng kỹ năng (file 03). Hết Linh lực thì chỉ đánh thường được.

## 4. Chết và hồi sinh

| Tình huống | Hình phạt | Hồi sinh |
| --- | --- | --- |
| Chết vì quái (PvE) | Mất 1% tu vi của tầng hiện tại (không tụt tầng) | Về điểm hồi sinh của map, đầy 50% HP |
| Chết trong hoạt động (bí cảnh, boss, tông chiến) | Không mất tu vi | Theo luật của hoạt động (file 08) |
| Chết vì PK | Theo luật PK (file 09) | |
| Hồi sinh tại chỗ | Dùng `ITM_HOISINH` (Hoàn Hồn Phù) | Đầy HP, MP |

## 5. Hồi phục

| Trạng thái | HP mỗi 5 giây | MP mỗi 5 giây |
| --- | --- | --- |
| Ngoài chiến đấu | 2% HP tối đa | 3% MP tối đa |
| Trong chiến đấu | 0,5% | 1% |
| Ngồi thiền (giữ nút, ngoài chiến đấu) | 5% | 6% |

## 6. Lực chiến

Một con số để xếp hạng và so sánh, không ảnh hưởng chiến đấu.

```
Lực_chiến = ATK×2 + DEF×1,5 + HP×0,2 + MP×0,1 + HIT + EVA
          + (CRIT + CRIT_DMG×0,5 + CRIT_RES + PEN + DMG_UP + DMG_DOWN) × 1000
          + ELEM_ATK×2 + Tổng_ELEM_RES×0,5
```

Các chỉ số % trong công thức dùng giá trị thập phân (5% = 0,05).

## 7. Đề xuất bảng DB

| Bảng | Nội dung |
| --- | --- |
| `base_stats` | Khớp `data/base_stats.csv` |
| `element_relation` | 5 dòng: `elem`, `khac`, `bi_khac_boi` |
| `player_potential` | `player_id`, `luc`, `than`, `thanphap`, `cancot`, `diem_con_lai` |


## Trường hợp biên

Xem file 33 mục 1.5, 7 (v6) và file 00 mục 12.

## 8. Tiêu chí hoàn thành (cho Claude Code)

- [ ] Gom tính sát thương về một hàm duy nhất, chạy đúng 8 bước ở mục 2 và các luật ở mục 2b.
- [ ] Khóa chung 0,5 giây, đánh thường 0,8 giây, đường nhìn bị tường chặn.
- [ ] Viết test đơn vị cho từng bước, có ví dụ số ở mục 2.
- [ ] Cộng điểm tiềm năng đúng chặn 60%, Tẩy Tủy Đan hoàn điểm.
- [ ] Số bay hiển thị đúng màu theo mục 2, bước 8.
- [ ] Lực chiến hiện trên bảng nhân vật và cập nhật khi thay đồ.


## PvP (v9)

Sát thương PvP = sát thương PvE × 0,5 × hệ số khắc × hệ số PvP của phái người đánh.

| Luật | Giá trị | Vì sao |
| --- | --- | --- |
| Khắc hệ (Kim→Mộc→Thổ→Thủy→Hỏa→Kim) | +15% đánh phái bị khắc, −15% khi đánh phái khắc mình | Vòng khắc rõ, chọn phái có ý nghĩa |
| Hồi máu, khiên trong PvP | ×0,5 | Mộc không bất tử khi đấu tay đôi |
| Tự hồi máu (hút máu, hồi theo % gây ra) | ×0,6 | Hỏa/Mộc tự hồi không lật mọi trận |
| Vòng bo Luận Kiếm | Sau 45 giây, mất 3% máu tối đa/giây | Trận diều không kéo dài vô hạn |
| Hệ số PvP theo phái × level | `pvp_he_so.csv` (mốc 18/36/54, giữa mốc nội suy tuyến tính) | Mỗi phái thắng trung bình 40–60% ở mọi mốc (mô phỏng file 42) |

| Phái | Level 18 | Level 36 | Level 54 |
| --- | --- | --- | --- |
| SECT_KIM | 8870 | 9200 | 9680 |
| SECT_THO | 9710 | 9190 | 8920 |
| SECT_HOA | 7440 | 8690 | 9310 |
| SECT_THUY | 12480 | 13600 | 11620 |
| SECT_MOC | 10370 | 9830 | 10070 |

<!-- v10.1 -->
## v10.1 – PvP
Khắc hệ trong PvP ±15% → **±10%** (PvE giữ ±25%). Chiêu Văn trong PvP ×0,5 → **×0,3**. Lý do: kiểm chéo thấy 45/60 kèo ≥ 90%; mô phỏng 1D còn 42/60 – cần PvP người thật.
