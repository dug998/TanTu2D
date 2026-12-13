# 02 – Cảnh giới, tu vi, đột phá, thọ nguyên

> **v6:** số liệu và luật chuẩn nằm trong CSV theo file 32 (`data/realm.csv, level_exp.csv, pha_chuong.csv, thien_kiep.csv, thien_kiep_the.csv, effect.csv`). Bảng trong file này để đọc và giải thích; khi khác CSV thì CSV đúng. Luồng xử lý và trường hợp biên: file 33 mục 2–4.


> Phụ thuộc: 00, 01. Được dùng bởi: 03, 04, 06, 07, 08.
> Dữ liệu: `data/level_exp.csv`, `data/realm.csv`, `data/thien_kiep.csv`, `data/thien_kiep_the.csv`, `data/pha_chuong.csv`.
> Ảnh tham khảo: `ref/thien_kiep_*.png`.

## 1. Danh sách cảnh giới GĐ1

| Mã | Cảnh giới | R | Level nội bộ | Số ngày dự kiến | Ngày tích lũy | Tu vi/GQĐ ở bãi phù hợp | Tổng tu vi cả cảnh giới |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `REALM_00` | Phàm nhân | 0 | 0 | ~30 phút (tân thủ) | 0 | — | Theo nhiệm vụ |
| `REALM_01` | Ngưng Khí | 1 | 1–9 | 3 | 3 | 2.000 | 64.820 |
| `REALM_02` | Trúc Cơ | 2 | 10–18 | 7 | 10 | 6.000 | 453.700 |
| `REALM_03` | Kết Đan | 3 | 19–27 | 14 | 24 | 15.000 | 2.267.000 |
| `REALM_04` | Nguyên Anh | 4 | 28–36 | 21 | 45 | 40.000 | 9.074.000 |
| `REALM_05` | Hóa Thần | 5 | 37–45 | 30 | 75 | 100.000 | 32.390.000 |
| `REALM_06` | Anh Biến | 6 | 46–54 | 45 | 120 | 250.000 | 121.530.000 |
| `REALM_07` | Vấn Đỉnh | 7 | 55–63 | 60 | 180 | 600.000 | 388.800.000 |

- Nhịp **nhanh lúc đầu, chậm dần**: Ngưng Khí 3 ngày để người chơi mới thấy mình lên liên tục; Vấn Đỉnh 60 ngày.
- Số ngày đã tính cho người chơi chuẩn 10,8 GQĐ/ngày (xem 00, mục 5.6), bao gồm thời gian luyện đan và thử đột phá lại.
- "Tu vi/GQĐ" là mục tiêu cân bằng. Exp của quái (file 06), nhiệm vụ (07) và hoạt động (08) phải được chỉnh để đạt con số này.

## 2. Tiểu tầng

- Mỗi cảnh giới có 9 tầng. Tầng 1–3 là **Sơ kỳ**, 4–6 **Trung kỳ**, 7–9 **Hậu kỳ**. Tầng 9 đầy thanh là **Đại viên mãn**.
- Tu vi cần cho tầng `t` trong một cảnh giới tăng theo hệ số 1,15 mỗi tầng. Số chính xác ở `data/level_exp.csv`.
- Đầy thanh tu vi thì **tự lên tầng**, trừ 3 điểm chặn:

| Điểm chặn | Điều kiện qua |
| --- | --- |
| Tầng 3 → 4 (bình cảnh Trung kỳ) | Dùng 1 `PIL_PHACHUONG_R`, có tỉ lệ thất bại (mục 2.1) |
| Tầng 6 → 7 (bình cảnh Hậu kỳ) | Dùng 1 `PIL_PHACHUONG_R`, có tỉ lệ thất bại (mục 2.1) |
| Tầng 9 → cảnh giới mới | Độ Thiên Kiếp (mục 3) |

- `PIL_PHACHUONG_R` (Phá Chướng Đan cấp R) có 7 cấp theo cảnh giới, lấy từ luyện đan, nhiệm vụ tông và bí cảnh (file 04).
- **Tu vi tích trữ**: khi bị chặn, tu vi vẫn được cộng vào kho tích trữ, tối đa bằng 100% tu vi của tầng kế tiếp. Vượt mức thì phần dư mất và màn hình báo "Tu vi tràn". Qua điểm chặn thì kho tích trữ đổ vào tầng mới.
- Phần thưởng mỗi lần lên tầng: +5 tiềm năng, +1 điểm kỹ năng, hồi đầy HP/MP, hiệu ứng sáng quanh nhân vật 1 giây.

### 2.2 Nhận tu vi lớn

- Một lần nhận tu vi có thể vượt nhiều tầng: server lên lần lượt từng tầng, cộng thưởng mỗi tầng, dừng ở điểm chặn đầu tiên. Phần dư vào kho tích trữ (tối đa 100% tầng kế), dư nữa thì mất và báo "Tu vi tràn".
- Vật phẩm cho tu vi (đan, quà) phải hiện cảnh báo nếu dùng lúc đang bị chặn và kho tích trữ sắp đầy.
- Tu vi khi đi tổ đội chia theo luật ở file 19.

### 2.1 Phá bình cảnh (có tỉ lệ thất bại)

Tỉ lệ thất bại tạo cảm giác tích lũy và kịch tính, đồng thời tạo nhu cầu vật phẩm hỗ trợ.

| Cảnh giới | Tỉ lệ gốc Sơ → Trung (3→4) | Tỉ lệ gốc Trung → Hậu (6→7) |
| --- | --- | --- |
| Ngưng Khí | 95% | 90% |
| Trúc Cơ | 90% | 85% |
| Kết Đan | 85% | 80% |
| Nguyên Anh | 80% | 75% |
| Hóa Thần | 75% | 70% |
| Anh Biến | 70% | 65% |
| Vấn Đỉnh | 65% | 60% |

| Cộng tỉ lệ | Giá trị |
| --- | --- |
| `PIL_NGUNGKHI` Ngưng Khí Đan (tối đa 1 viên) | +10% |
| Đứng ở linh mạch hoặc trong động phủ có Tụ Linh Trận | +5% (cấp trận 3: +10%) |
| **Tích lũy phá chướng**: mỗi lần thất bại ở cùng bình cảnh | +8%, tối đa +40%, về 0 khi thành công |

- Tỉ lệ cuối tối đa 100%.
- Thất bại: mất Phá Chướng Đan, thanh tu vi tầng hiện tại còn 90%, tích lũy phá chướng +8%. Không chết, không dính debuff.
- Popup `UI_PHACHUONG` hiện tỉ lệ gốc, từng dòng cộng, tích lũy hiện có, nút Xác nhận.

## 3. Đột phá đại cảnh giới – Độ Thiên Kiếp

### 3.1 Tổng quan

- Mỗi lần đột phá đại cảnh giới (từ Ngưng Khí → Trúc Cơ trở đi) đều phải **độ Thiên Kiếp 6 đợt sét**. Đợt sau mạnh hơn đợt trước.
- Trước mỗi đợt, người chơi **chọn 1 trong 4 thẻ kiếp** (hồi máu, chặn sét, tăng thủ, đặt cược…).
- Sống sót qua đợt 6 là thành công. Không có quay tỉ lệ ngẫu nhiên: con số "khả năng vượt kiếp" chỉ là dự báo.
- Ảnh tham khảo bố cục và cơ chế nằm ở `ref/thien_kiep_*.png`. Đây là ảnh từ game khác, chỉ dùng để tham khảo, không sao chép tên hay hình.

### 3.2 Bảng độ kiếp

| Từ → Đến | Đan độ kiếp (bắt buộc, mất khi bắt đầu) | Hệ số sét `k_R` | Tăng mỗi đợt `g_R` |
| --- | --- | --- | --- |
| Phàm nhân → Ngưng Khí | Không (hoàn thành nhiệm vụ vào tông phái) | — | — |
| Ngưng Khí → Trúc Cơ | `PIL_TRUCCO` Trúc Cơ Đan | 12% | 10% |
| Trúc Cơ → Kết Đan | `PIL_NGUNGDAN` Ngưng Đan Hoàn | 12,5% | 10% |
| Kết Đan → Nguyên Anh | `PIL_HOAANH` Hóa Anh Đan | 13% | 11% |
| Nguyên Anh → Hóa Thần | `PIL_HOATHAN` Hóa Thần Đan | 13,5% | 12% |
| Hóa Thần → Anh Biến | `PIL_BIENANH` Biến Anh Đan | 14% | 13% |
| Anh Biến → Vấn Đỉnh | `PIL_VANDINH` Vấn Đỉnh Đan | 15% | 14% |

Dữ liệu ở `data/thien_kiep.csv`.

**Mục tiêu cân bằng** (chỉnh `k_R`, `g_R` sau khi chạy thử):

- Người chơi chuẩn **có chuẩn bị** (đủ đan hỗ trợ, trang bị đúng cảnh giới, chọn thẻ hợp lý): khoảng **70%** vượt kiếp.
- Người chơi **không chuẩn bị**: khoảng **20%**.
- Với thông số trên, tổng sát thương 6 đợt (sau Thủ) xấp xỉ **1,0 lần HP của người chơi chuẩn**. Vì vậy cần ít nhất 1–2 thẻ hồi hoặc chặn mới qua được.

### 3.3 Sát thương sét

```
HP_chuẩn(R)  = HP tối đa của người chơi chuẩn ở tầng 9 cảnh giới R
               (tạm tính = HP_base(L_tầng9) × 2,5; chốt lại ở file 04 khi có bảng trang bị)

sét_thô(i)   = HP_chuẩn(R) × k_R × (1 + g_R)^(i − 1) × ngẫu_nhiên(1,0; 1,5)      i = 1..6
sét(i)       = sét_thô(i) × (1 − giảm_thủ) × (1 − kháng_lôi) × hệ_số_thẻ
```

- `giảm_thủ` tính theo bước 3 của file 01, với `L` = level tầng 9 của cảnh giới đang độ.
- Sét luôn trúng, không bạo kích, không có ngũ hành.
- Số tia mỗi đợt: đợt 1–2 có 1 tia, đợt 3–4 có 2 tia, đợt 5–6 có 3 tia. Sát thương của đợt chia đều cho các tia (để thẻ chặn 1 tia có ý nghĩa).
- `kháng_lôi` cộng từ vật phẩm, địa điểm, đồng môn, kinh nghiệm độ kiếp (mục 3.4). Tối đa 50%.
- **Trong kiếp không hồi máu tự nhiên.** Chỉ hồi bằng thẻ và vật phẩm kiếp.

Trước mỗi đợt, giao diện hiện **"Sét tới ≈ min–max"** (sau mọi giảm trừ) và mức nguy hiểm:

| Điều kiện | Nhãn | Màu |
| --- | --- | --- |
| max < 50% HP hiện tại | Tương đối an toàn | Xanh lá |
| 50% ≤ max < 100% HP hiện tại | Nguy hiểm: bạo phát có thể kết liễu | Cam |
| max ≥ HP hiện tại | Rất nguy hiểm: có thể tử vong | Đỏ |

### 3.4 Chuẩn bị trước kiếp

| Nguồn | Hiệu quả trong kiếp | Giới hạn |
| --- | --- | --- |
| `PIL_HOMACH` Hộ Mạch Đan | +20% HP tối đa trong suốt kiếp | 1 viên |
| `PIL_HOTAM` Hộ Tâm Đan | Đầu mỗi đợt hồi 4% HP tối đa | 1 viên |
| `ITM_TILOIPHU` Tị Lôi Phù | Tự chặn hoàn toàn 1 tia | 2 lá |
| Đứng ở linh mạch | Kháng lôi +5% | |
| Động phủ có Tụ Linh Trận cấp 1 / 2 / 3 | Kháng lôi +5% / +10% / +15% | Không cộng dồn với linh mạch, lấy giá trị cao hơn |
| Đồng môn hoặc thành viên gia tộc đứng trong trận hộ pháp | Mỗi người: kháng lôi +2% | Tối đa 5 người (+10%). Người hộ pháp nhận tu vi bằng 1% tầng hiện tại của họ |
| Kinh nghiệm độ kiếp | Mỗi lần thất bại ở cùng cảnh giới: kháng lôi +4% | Tối đa +20%. Về 0 khi thành công |
| Trang bị, tiềm năng Căn Cốt | Tăng HP và Thủ | |

Đan độ kiếp và vật phẩm hỗ trợ lấy từ luyện đan, bí cảnh, boss. Một số bán ở shop (chi tiết ở file 04, 05).

### 3.5 Thẻ kiếp

- Trước mỗi đợt hiện **4 thẻ** rút ngẫu nhiên từ bảng dưới, luôn có ít nhất 1 thẻ An toàn.
- Có **15 giây** để chọn. Hết giờ thì tự chọn thẻ có nhãn **Gợi ý**.
- Thẻ Gợi ý là thẻ mà mô phỏng cho tỉ lệ sống cao nhất.
- Thẻ có ngôi sao là thẻ hiếm (tỉ lệ rút thấp hơn).

| Mã | Tên | Loại | Hiệu ứng | Giới hạn | Trọng số rút |
| --- | --- | --- | --- | --- | --- |
| `TK_01` | Hồi Nguyên | An toàn | Hồi ngay 8% HP tối đa | | 20 |
| `TK_02` | Kim Cang Tráo ★ | An toàn | Chặn hoàn toàn 1 tia của đợt kế tiếp | | 8 |
| `TK_03` | Thạch Phu | An toàn | +4% Thủ đến hết kiếp | Cộng dồn tối đa +16% | 18 |
| `TK_04` | Đồng Môn Hộ Pháp | An toàn | 2 đợt kế: mỗi người hộ pháp giảm thêm 1,5% sát thương | Tối đa 7,5%. Chỉ xuất hiện khi có ít nhất 1 người hộ pháp | 12 |
| `TK_05` | Ngưng Thần | An toàn | Hồi 10% HP tối đa nếu HP dưới 50%, nếu không thì hồi 3% | | 15 |
| `TK_06` | Tụ Khí | Chiến lược | Lượt này không nhận gì. Thẻ chọn ở lượt sau hiệu quả ×1,5 | | 10 |
| `TK_07` | Chuyển Vận | Chiến lược | Mất 3% HP tối đa để rút lại 4 thẻ mới | 1 lần mỗi lượt | 10 |
| `TK_08` | Lôi Luyện ★ | Mạo hiểm | Đợt kế mạnh hơn 10%. Nếu vượt kiếp thành công: +1% HP tối đa vĩnh viễn | 1 lần mỗi cảnh giới | 5 |
| `TK_09` | Tử Chiến ★ | Mạo hiểm | Một lần: khi HP xuống dưới 15% thì hồi ngay 20% HP tối đa, nhưng đợt kế mạnh hơn 10% | 1 lần mỗi kiếp | 6 |
| `TK_10` | Huyết Tế | Mạo hiểm | Mất 10% HP hiện tại, +8% Thủ đến hết kiếp | Tối đa 2 lần | 10 |
| `TK_11` | Thiên Cơ Cược | Mạo hiểm | 50%: đợt kế giảm 25% sát thương. 50%: đợt kế tăng 25% | | 8 |
| `TK_12` | Nghịch Lôi | Mạo hiểm | Đợt kế mạnh hơn 15%, 2 đợt sau đó mỗi đợt giảm 12% | Không xuất hiện ở đợt 6 | 8 |

Dữ liệu ở `data/thien_kiep_the.csv`.

### 3.6 Popup dự báo và HUD trong kiếp

**Trước khi bắt đầu** – `UI_DOKIEP` (xem `ref/thien_kiep_1_popup_du_bao.png`):

- Dòng đan độ kiếp: có hoặc thiếu. Nếu thiếu thì hiện nút **Mua đan** (nếu shop có bán) hoặc **Đi luyện đan**.
- Danh sách hỗ trợ đang có (mục 3.4).
- **Khả năng vượt kiếp X%**: server mô phỏng 500 lần với chỉ số và vật phẩm hiện tại, mỗi lượt chọn thẻ Gợi ý.
- Nếu X < 30%: hiện cảnh báo "Khả năng vượt kiếp thấp" kèm 2 nút **Chuẩn bị thêm** và **Vẫn bắt đầu**.
- Nút **Hoãn** và **Bắt đầu độ kiếp**.

**Trong kiếp** – `UI_HUD_THIENKIEP` (xem `ref/thien_kiep_2…4`):

- Khung trên: "Thiên kiếp · Đợt n/6", 6 chấm tiến độ, thanh máu (xanh trên 50%, vàng 20–50%, đỏ dưới 20%), các hiệu ứng đang có (ví dụ "Đồng Môn: 1 đợt").
- Khung dưới: "Đợt n/6 sắp giáng · chọn 1", đếm ngược 15 giây, thanh máu, dòng "Sét tới ≈ min–max" kèm nhãn nguy hiểm, 4 thẻ (tên, nhãn loại, mô tả, nhãn Gợi ý).
- Dòng log chạy phía dưới, ví dụ: "Chọn Thạch Phu trước đợt sét 4: +4% thủ đến hết kiếp".
- Hiệu ứng: trời tối, mưa, vòng trận bát quái dưới chân, tia sét có vòng cảnh báo.
- Người chơi khác đứng trong bán kính trận có thể xem và hộ pháp.

### 3.7 Kết quả

| Kết quả | Hậu quả |
| --- | --- |
| **Thành công** (sống qua đợt 6) | Lên tầng 1 cảnh giới mới, +10 tiềm năng, +3 điểm kỹ năng, hồi đầy HP/MP. Nếu nằm trong 10 người đầu tiên của server đạt cảnh giới đó thì thông báo toàn server. Kinh nghiệm độ kiếp về 0. |
| **Thất bại** (HP về 0) | Mất đan độ kiếp và vật phẩm hỗ trợ đã dùng. Bị sét đánh chết, hồi sinh ở tông môn. Tụt tu vi theo tham số `kiep_fail_penalty`. Nhận `BUFF_CANCO_BATON` (−20% tu vi nhận trong 60 phút). Kinh nghiệm độ kiếp +4%. Xem `ref/thien_kiep_5_that_bai.png`. |
| Thoát game giữa kiếp | **(Q102: theo file 33 – server chờ 60 giây, quá thì tự chạy thẻ Gợi ý tới hết.)** Luật cũ: tính là thất bại nhưng không tụt tu vi. Nếu mất kết nối do lỗi phía server thì hoàn đan và ghi log. |

Tham số `kiep_fail_penalty` (chọn một, chốt sau khi chạy thử):

- `BAR_70` *(mặc định)*: thanh tu vi tầng 9 còn 70%.
- `DROP_1`: rớt 1 tầng (từ tầng 9 về tầng 8, thanh tầng 8 giữ 100%), giống ảnh tham khảo. Nặng hơn ở cảnh giới cao.

### 3.8 Nơi độ kiếp và các tình huống

| Tình huống | Quy tắc |
| --- | --- |
| Nơi được độ kiếp | Map an toàn (thôn, thành, tông môn), điểm linh mạch, động phủ. Không độ kiếp được ở map PK, trong bí cảnh, trong hoạt động |
| Không gian | Bấm Bắt đầu thì tạo một **vòng trận riêng** bán kính 3 ô tại chỗ đứng. Người khác vẫn thấy và đứng xem được, nhưng không ai đánh được người độ kiếp, quái không vào được vòng |
| Hộ pháp | Đồng môn hoặc thành viên gia tộc đứng trong vòng trước khi bắt đầu thì được tính hộ pháp. Rời vòng giữa chừng thì mất hiệu quả từ đợt kế |
| Hai người độ kiếp gần nhau | Vòng trận không được chồng lên nhau. Nếu chỗ đứng chồng vòng người khác thì báo "Nơi này đang có người độ kiếp" |
| Đang độ kiếp bị kéo vào hoạt động (tông chiến, boss…) | Không nhận lời mời, không bị dịch chuyển cho đến khi xong kiếp |
| Hủy sau khi đã dùng vật phẩm hỗ trợ | Vật phẩm hỗ trợ chỉ bị trừ khi bấm Bắt đầu. Bấm Hoãn trước đó thì không mất gì |
| Hết giờ chọn thẻ mà đang mất mạng | Server tự chọn thẻ Gợi ý, kiếp vẫn chạy bình thường |
| Mỗi ngày | Không giới hạn số lần độ kiếp, chỉ cần đủ đan và đủ tu vi |

## 4. Thọ nguyên

### 4.1 Mục đích

Thọ nguyên **không giết nhân vật**. Nó tạo áp lực nhẹ để người chơi không đứng yên quá lâu ở một cảnh giới, và tạo nhu cầu cho Diên Thọ Đan (kéo người chơi vào bí cảnh và boss).

Người chơi tiến bộ bình thường sẽ chỉ dùng hết 50–60% thọ nguyên. Chỉ ai bị kẹt (thất bại liên tục, treo sai bãi) mới chạm mức suy yếu.

### 4.2 Cách tính tuổi

- Khởi đầu 12 tuổi.
- +1 tuổi mỗi **2 giờ online**, tính cả treo máy. Không tính offline và bế quan.
- Người chơi chuẩn online 12 giờ/ngày nên già thêm 6 tuổi/ngày.
- Ở Vấn Đỉnh tầng 9 Đại viên mãn (trần GĐ1), tuổi **ngừng tăng** cho đến khi mở GĐ2.
- Khi đeo phụ kiện **phong ấn tu vi** (file 04, mục 10c), tuổi cũng ngừng tăng.

### 4.3 Giới hạn theo cảnh giới

| Cảnh giới | Thọ nguyên tối đa | Tuổi dự kiến khi qua cảnh giới | Dùng |
| --- | --- | --- | --- |
| Phàm nhân, Ngưng Khí | 60 | 30 | 50% |
| Trúc Cơ | 150 | 72 | 48% |
| Kết Đan | 300 | 156 | 52% |
| Nguyên Anh | 500 | 282 | 56% |
| Hóa Thần | 800 | 462 | 58% |
| Anh Biến | 1.200 | 732 | 61% |
| Vấn Đỉnh | 2.000 | 1.092 | 55% |

### 4.4 Trạng thái

| Tuổi / thọ nguyên | Trạng thái | Hiệu ứng |
| --- | --- | --- |
| < 50% khi đột phá thành công | **Thiên Kiêu** | Danh hiệu tạm và +5% tu vi nhận trong cả cảnh giới mới |
| 50–79% | Bình thường | — |
| 80–99% | `BUFF_KHIHUYET_SUY` Khí huyết suy | −5% tu vi nhận, tóc nhân vật hóa bạc |
| ≥ 100% | `BUFF_THO_TAN` Thọ tận (già yếu) | −10% tu vi nhận; −5% tỉ lệ phá bình cảnh; −5% kháng lôi trong Thiên Kiếp; khi đánh người **cùng đại cảnh giới**: −3% sát thương gây ra, +3% sát thương nhận |

- Bản v5 (chốt 29/11): thọ nguyên chỉ phạt **nhẹ**. Bỏ mức cũ (−40% tu vi, −15% chỉ số, mất tu vi bế quan). Nhân vật không chết, không mất đồ, vẫn bế quan bình thường.
- Các số nằm trong `server_config.json` mục `tho_nguyen` (file 25), chỉnh không cần sửa code.
- Khi vào mức Khí huyết suy và Thọ tận: hiện thông báo một lần, kèm gợi ý cách gỡ (đột phá, Diên Thọ Đan). Icon trạng thái có tooltip ghi rõ từng con số.

Đột phá thành công thì giới hạn tăng lên mức của cảnh giới mới và trạng thái được tính lại.

### 4.5 Diên Thọ Đan

| Mã | Tên | Thêm tuổi | Nguồn |
| --- | --- | --- | --- |
| `PIL_DIENTHO_1` | Diên Thọ Đan hạ phẩm | +20 năm | Bí cảnh Linh Huyệt, nhiệm vụ tông |
| `PIL_DIENTHO_2` | Diên Thọ Đan trung phẩm | +50 năm | Boss thế giới, luyện đan |
| `PIL_DIENTHO_3` | Diên Thọ Đan thượng phẩm | +100 năm | Boss Thiên Khiển, đấu giá |

Mỗi cảnh giới dùng tối đa 5 viên, để thọ nguyên vẫn còn ý nghĩa.

## 5. Mốc mở khóa

Bảng tổng của mọi tính năng mở theo cảnh giới. Các file khác lấy mốc từ đây.

| Mốc | Mở khóa | File chi tiết |
| --- | --- | --- |
| Phàm nhân | Tân thủ, thôn khởi đầu, nhiệm vụ vào tông phái | 07 |
| Ngưng Khí 1 | Vào tông phái, 2 thần thông đầu tiên, cộng tiềm năng, nhiệm vụ chính tuyến chương 1 | 03, 07 |
| Ngưng Khí 3 | Nhiệm vụ tông môn hàng ngày, treo máy | 07, 08, 20 |
| Ngưng Khí 5 | Chợ, giao dịch, truy nã | 05, 08 |
| Ngưng Khí 7 | Bí cảnh Linh Huyệt (tổ đội) | 08 |
| Trúc Cơ 1 | Phi kiếm, linh thú, Luận Kiếm Đài, PK tự do ở map thường | 04, 08, 09 |
| Trúc Cơ 5 | Thông Thiên Tháp, cường hóa trên +8 | 04, 08 |
| Kết Đan 1 | Chọn Chân Truyền, luyện đan cấp 2, động phủ (lập gia tộc chuyển về Trúc Cơ 5 – Q99) | 03, 04, 09 |
| Kết Đan 5 | Boss thế giới | 08 |
| Nguyên Anh 1 | Tông chiến, có thể làm trưởng lão gia tộc (gia tộc +10 slot) | 08, 09 |
| Hóa Thần 1 | Huyết Hoang Chiến Vực (vùng rủi ro cao), điều kiện gia tộc cấp 4 | 06, 09 |
| Anh Biến 1 | Map cao cấp, lỗ khảm linh văn thứ 3 | 04, 06 |
| Vấn Đỉnh 1 | Boss Thiên Khiển (vượt giới) | 08 |
| Vấn Đỉnh 9 | Trần GĐ1, tuổi ngừng tăng | — |

## 6. UI liên quan (chi tiết ở 11)

- `UI_HUD_TUVI`: thanh tu vi dưới màn hình, hiện "Kết Đan · Tầng 4 · 62,3%". Khi bị chặn, thanh chuyển màu vàng và hiện nút **Đột phá** hoặc **Phá chướng**.
- `UI_PHACHUONG`: popup phá bình cảnh (mục 2.1).
- `UI_DOKIEP`, `UI_HUD_THIENKIEP`: popup dự báo và HUD Thiên Kiếp (mục 3.6).
- `UI_NHANVAT`: hiện tuổi / thọ nguyên kèm trạng thái (mục 4.4).

## 7. Đề xuất bảng DB

| Bảng | Cột chính |
| --- | --- |
| `realm` | `realm_id`, `ten`, `R`, `level_tu`, `level_den`, `tho_nguyen_max`, `dan_dot_pha`, `ti_le_goc`, `kiep` |
| `level_exp` | Khớp `data/level_exp.csv` |
| `player_cultivation` | `player_id`, `level`, `tu_vi_hien_tai`, `tu_vi_tich_tru`, `tuoi`, `phut_online_du`, `tich_luy_pha_chuong`, `kinh_nghiem_do_kiep`, `so_dien_tho_da_dung` |
| `thien_kiep` | Khớp `data/thien_kiep.csv` |
| `thien_kiep_the` | Khớp `data/thien_kiep_the.csv` |
| `pha_chuong` | Khớp `data/pha_chuong.csv` |

## 8. `data/realm.csv`

```csv
realm_id,ten,R,level_tu,level_den,tho_nguyen_max,dan_dot_pha,ti_le_goc,kiep,phachuong_dan
REALM_00,Phàm nhân,0,0,0,60,,10000,,
REALM_01,Ngưng Khí,1,1,9,60,,10000,,PIL_PHACHUONG_1
REALM_02,Trúc Cơ,2,10,18,150,PIL_TRUCCO,,THIENKIEP,PIL_PHACHUONG_2
REALM_03,Kết Đan,3,19,27,300,PIL_NGUNGDAN,,THIENKIEP,PIL_PHACHUONG_3
REALM_04,Nguyên Anh,4,28,36,500,PIL_HOAANH,,THIENKIEP,PIL_PHACHUONG_4
REALM_05,Hóa Thần,5,37,45,800,PIL_HOATHAN,,THIENKIEP,PIL_PHACHUONG_5
REALM_06,Anh Biến,6,46,54,1200,PIL_BIENANH,,THIENKIEP,PIL_PHACHUONG_6
REALM_07,Vấn Đỉnh,7,55,63,2000,PIL_VANDINH,,THIENKIEP,PIL_PHACHUONG_7
```

`dan_dot_pha` và `kiep` của một dòng là điều kiện để **vào** cảnh giới đó. `ti_le_goc` chỉ dùng cho bước vào Ngưng Khí (100%), các cảnh giới sau dùng Thiên Kiếp nên để trống. Tỉ lệ lưu theo đơn vị 1/100%.


## Trường hợp biên

Xem file 33 mục 2.3, 3, 4.4 (v6) và file 00 mục 12.

## 9. Tiêu chí hoàn thành (cho Claude Code)

- [ ] Đổi hệ level NSO thành level nội bộ 0–63, hiển thị dạng cảnh giới + tầng.
- [ ] Nạp `level_exp`, `realm`, `pha_chuong`, `thien_kiep`, `thien_kiep_the` từ dữ liệu. Không hard-code số trong code.
- [ ] Tự lên tầng, chặn đúng 3 điểm, có kho tu vi tích trữ và báo tràn.
- [ ] Phá bình cảnh có tỉ lệ, cộng dồn tích lũy đúng mục 2.1.
- [ ] Thiên Kiếp 6 đợt: sát thương theo mục 3.3, thẻ theo mục 3.5, hỗ trợ theo mục 3.4.
- [ ] Popup dự báo chạy mô phỏng 500 lần ở server, cảnh báo khi dưới 30%.
- [ ] Tham số `kiep_fail_penalty` đọc từ config.
- [ ] Tuổi tăng theo phút online, trạng thái ở mục 4.4 tự áp và gỡ.
- [ ] Ghi log mọi lần phá chướng và độ kiếp: player, cảnh giới, tỉ lệ dự báo, thẻ đã chọn từng đợt, kết quả. Dùng để cân bằng sau này.

<!-- v10 -->
## v10 – Thiên Kiếp đổi công thức + Tâm Ma
- Sét theo **máu gốc của chính người chơi**, bỏ qua phòng thủ, ngẫu nhiên ×0,6–1,8. Đồ chuẩn bị nerf: Hộ Mạch +6%, Hộ Tâm 1%/đợt, Tị Lôi Phù 1 lá.
- Từ Nguyên Anh: đợt 7 Tâm Ma (đấu bóng chính mình 60 giây, máu đầy, hệ số bóng theo `thien_kiep.tam_ma_hs_bp × tam_ma_phai.he_so_bong_bp`).
- Phẩm Kết Đan 1–9 theo máu còn (`ket_dan_pham.csv`). Chi tiết + số: file 47 §1–3.
