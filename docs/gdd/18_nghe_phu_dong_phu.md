# 18 – Nghề phụ và động phủ

> **v7:** toàn bộ công thức ở `data/recipe.csv` (111 công thức: luyện đan, luyện khí, chế phù, ghép đá, ghép linh văn, ghép sự kiện). Nguyên liệu phụ có mã: `MAT_NUOC_LINHTUYEN`, `MAT_GIAY_PHU`, `MAT_MUC_CHUSA` (shop Dược Sư). Hạt giống → linh dược: nguồn `GATHER` trong `item_source.csv`.


> Phụ thuộc: 02, 04, 05, 06. Được dùng bởi: 08, 16.
> Dữ liệu: `data/recipe.csv`, `data/seed.csv`, `data/dong_phu_cap.csv`, `data/nghe_bac.csv`.
> **v12 (Q108):** cấp nghề thống nhất **bậc 1–9** (Q77, khớp `recipe.cap_nghe`). Bảng 1–10 ở §2.1 dưới đây đã thay bằng `nghe_bac.csv`: nghề chính tới bậc 9, hai nghề phụ tối đa bậc 6; lên bậc 3, 4, 5… phải thi ở công hội (luyện thành công 3 lần liên tiếp công thức bậc đó).

## 1. Mục đích

- Biến nguyên liệu săn được thành đan độ kiếp, Phá Chướng Đan, trang bị, phù. Đây là nguồn chính của các vật phẩm đột phá.
- Tạo **trao đổi giữa người chơi**: mỗi người chỉ tinh thông 1 nghề chính, nên phải mua bán với người làm nghề khác.

## 2. Ba nghề

| Nghề | Làm ra | Nơi làm |
| --- | --- | --- |
| Luyện đan | Đan dược (file 04, mục 11) | Lò đan trong động phủ |
| Luyện khí | Trang bị Pháp đến Bảo theo bản vẽ, đá linh văn cấp 1 | Lò rèn trong động phủ hoặc NPC Luyện Khí Sư |
| Chế phù | Truyền Tống Phù, Hoàn Hồn Phù, Tị Lôi Phù, Ngự Thú Phù, Trữ Vật Phù | Bàn phù trong động phủ |

### 2.1 Cấp nghề

- Mỗi nghề cấp 1–10, lên cấp bằng kinh nghiệm nghề (mỗi lần chế tạo thành công).
- Người chơi chọn **1 nghề chính** (lên tới cấp 10) ở Kết Đan 2 (nhiệm vụ `QST_MAIN_303`). Hai nghề còn lại tối đa cấp 6.
- Đổi nghề chính bằng `ITM_DOINGHE`, cấp nghề chính cũ hạ xuống 6.

| Cấp nghề | Kinh nghiệm cần | Mở công thức của cảnh giới |
| --- | --- | --- |
| 1–2 | 0 / 100 | Ngưng Khí, Trúc Cơ |
| 3–4 | 400 / 1.000 | Kết Đan |
| 5–6 | 2.500 / 5.000 | Nguyên Anh, Hóa Thần |
| 7–8 | 10.000 / 18.000 | Anh Biến |
| 9–10 | 30.000 / 50.000 | Vấn Đỉnh, công thức hiếm |

### 2.2 Tinh lực

- Mỗi lần chế tạo tốn tinh lực. Tinh lực tối đa 200, hồi 1 điểm mỗi 6 phút (240/ngày), không hồi khi vượt tối đa.
- Tinh lực chống lạm phát vật phẩm và chống chế tạo tự động vô hạn.
- Đan Hội (file 15): tinh lực luyện đan −30%.

### 2.3 Tỉ lệ thành công

```
tỉ_lệ = tỉ_lệ_gốc_công_thức + 3% × (cấp_nghề − cấp_yêu_cầu) + thưởng_lò (cấp lò × 2%) + Đan Hội 10%
tối đa 95%
```

Thất bại: mất 50% nguyên liệu (làm tròn lên), giữ lại phần còn, vẫn nhận 30% kinh nghiệm nghề.

**Phẩm của thành phẩm** (chỉ luyện đan và luyện khí): khi thành công, rút phẩm: thường 80%, tốt 17% (đan cho thêm 1 viên; trang bị thêm 1 dòng phụ), cực phẩm 3% (đan cho thêm 2 viên; trang bị lên phẩm kế tiếp). Cấp nghề 10 cộng thêm 5% vào cực phẩm.

## 3. Nguyên liệu

| Nguồn | Ví dụ |
| --- | --- |
| Nguyên liệu đặc trưng mỗi bãi | `MAT_001` Cỏ Thỏ Tai … `MAT_025` Thái Cổ Cốt (file 06) |
| **Yêu hạch** cấp R | `MAT_HACH_1`…`_7`, rơi từ tinh anh (50%) và thủ lĩnh bãi (100%, 3 viên) của cảnh giới R |
| Linh dược trồng | `HERB_*` từ linh điền (mục 5) |
| Shop Dược Sư | Giấy phù, dây lạt, nước linh tuyền (nguyên liệu phụ rẻ) |

## 4. Công thức chính

### 4.1 Luyện đan

| Thành phẩm | Nguyên liệu | Cấp nghề | Tỉ lệ gốc | Tinh lực | Số viên |
| --- | --- | --- | --- | --- | --- |
| Hồi Huyết Đan cấp R | 2 nguyên liệu bãi bậc R + 1 nước linh tuyền | 1 + R | 90% | 2 | 10 |
| Tụ Khí Đan | 3 `HERB_LINHCHI` + 1 nước linh tuyền | 2 | 80% | 5 | 1 |
| **Trúc Cơ Đan** | 5 `MAT_004` Hắc Phong Thạch + 5 `MAT_003` Ngưng Lộ Thảo + 3 `HERB_LINHCHI` + 1 `MAT_HACH_1` | 2 | 60% | 20 | 1 |
| **Ngưng Đan Hoàn** | 6 `MAT_007` Huyết Nha Giác + 6 `MAT_008` Khô Mộc Tâm + 3 `HERB_TRUCLINH` + 2 `MAT_HACH_2` | 3 | 55% | 25 | 1 |
| **Hóa Anh Đan** | 8 `MAT_011` Hỏa Linh Tinh + 8 `MAT_012` Long Quy Giáp + 4 `HERB_HUYETSAM` + 2 `MAT_HACH_3` | 5 | 50% | 30 | 1 |
| **Hóa Thần Đan** | 10 `MAT_015` Lôi Ưng Vũ + 10 `MAT_016` Thiên Trì Thủy + 4 `HERB_TUYETLIEN` + 3 `MAT_HACH_4` | 6 | 45% | 35 | 1 |
| **Biến Anh Đan** | 12 `MAT_019` Viêm Ma Giác + 12 `MAT_018` Toái Tinh Sa + 5 `HERB_TUTINH` + 3 `MAT_HACH_5` + 1 cực phẩm linh thạch | 8 | 40% | 40 | 1 |
| **Vấn Đỉnh Đan** | 15 `MAT_022` Cổ Thần Văn Thạch + 15 `MAT_021` Hàn Uyên Băng Tủy + 6 `HERB_THAICO` + 4 `MAT_HACH_6` + 2 cực phẩm linh thạch | 9 | 35% | 50 | 1 |
| Phá Chướng Đan cấp R | 4 nguyên liệu bãi bậc R (2 loại) + 1 `MAT_HACH_R` | 1 + R | 70% | 10 | 2 |
| Ngưng Khí Đan | 3 `HERB_LINHCHI` + 2 `MAT_HACH_2` | 3 | 65% | 10 | 1 |
| Hộ Mạch Đan | 4 `HERB_HUYETSAM` + 2 `MAT_HACH_3` | 4 | 55% | 15 | 1 |
| Hộ Tâm Đan | 4 `HERB_TUYETLIEN` + 2 `MAT_HACH_4` | 5 | 50% | 15 | 1 |
| Diên Thọ Đan trung phẩm | 5 `HERB_HUYETSAM` + 5 `HERB_TUYETLIEN` + 1 cực phẩm linh thạch | 6 | 45% | 30 | 1 |

### 4.2 Luyện khí

| Thành phẩm | Nguyên liệu | Cấp nghề |
| --- | --- | --- |
| Trang bị bậc T, ô chọn (ra phẩm Pháp, có thể lên Linh/Bảo theo phẩm thành phẩm) | Bản vẽ bậc T (rơi ở bãi bậc T, 0,5%) + đá cường hóa cấp T × 3 + nguyên liệu bãi bậc T × 10 | 1 + T |
| Linh văn cấp 1 (hệ chọn) | 5 nguyên liệu bãi hệ tương ứng + 1 `MAT_HACH_1` | 2 |

### 4.3 Chế phù

| Thành phẩm | Nguyên liệu | Cấp nghề | Số lá |
| --- | --- | --- | --- |
| Truyền Tống Phù | 1 giấy phù + 1 mực chu sa (shop) | 1 | 5 |
| Ngự Thú Phù | 1 giấy phù + 2 nguyên liệu bãi Trúc Cơ | 2 | 2 |
| Trữ Vật Phù | 1 giấy phù + 1 `MAT_HACH_2` | 3 | 1 |
| Hoàn Hồn Phù | 2 giấy phù + 1 `HERB_HUYETSAM` | 4 | 2 |
| Tị Lôi Phù | 2 giấy phù + 1 `MAT_015` Lôi Ưng Vũ + 1 `MAT_HACH_4` | 6 | 1 |

Toàn bộ công thức trong `recipe.csv` với cột: `recipe_id`, `nghe`, `thanh_pham`, `so_luong`, `nguyen_lieu` (JSON), `cap_nghe`, `ti_le_goc_bp`, `tinh_luc`, `kinh_nghiem`.

## 5. Động phủ (`MAP_905`)

### 5.1 Mở và nâng cấp

- Mở ở Kết Đan 2 (nhiệm vụ `QST_MAIN_303`). Vào từ nút trên HUD hoặc NPC ở thành.
- Mỗi người một động phủ riêng (instance). Bạn bè thân mật cấp 2 trở lên được mời vào thăm.

| Cấp động phủ | Chi phí | Linh điền | Lò đan / lò rèn / bàn phù | Tụ Linh Trận | Ổ ấp trứng |
| --- | --- | --- | --- | --- | --- |
| 1 | — | 2 ô | Cấp 1 | — | 1 |
| 2 | 200.000 LT + 20 `MAT_HACH_3` | 3 ô | Cấp 2 | Cấp 1 | 1 |
| 3 | 1.000.000 LT + 30 `MAT_HACH_4` | 4 ô | Cấp 3 | Cấp 1 | 2 |
| 4 | 5.000.000 LT + 40 `MAT_HACH_5` | 5 ô | Cấp 4 | Cấp 2 | 2 |
| 5 | 20.000.000 LT + 50 `MAT_HACH_6` + 5 cực phẩm linh thạch | 6 ô | Cấp 5 | Cấp 3 | 3 |

### 5.2 Tụ Linh Trận

| Cấp | Bế quan offline (thay cho mức 30% ở file 00) | Phá bình cảnh | Độ kiếp (kháng lôi) |
| --- | --- | --- | --- |
| 1 | 40% | +5% | +5% |
| 2 | 45% | +5% | +10% |
| 3 | 50% | +10% | +15% |

Để hưởng bế quan theo Tụ Linh Trận, người chơi phải **thoát game khi đang ở trong động phủ**.

### 5.3 Linh điền

| Hạt giống | Mua ở | Thời gian lớn | Thu | Cảnh giới |
| --- | --- | --- | --- | --- |
| `SEED_LINHCHI` Linh Chi | Dược Sư (100 LT) | 2 giờ | 3–5 `HERB_LINHCHI` | Ngưng Khí |
| `SEED_TRUCLINH` Trúc Linh | Dược Sư (500 LT) | 4 giờ | 3–5 `HERB_TRUCLINH` | Trúc Cơ |
| `SEED_HUYETSAM` Huyết Sâm | Rơi bãi Kết Đan 1% | 6 giờ | 2–4 | Kết Đan |
| `SEED_TUYETLIEN` Tuyết Liên | Rơi bãi Nguyên Anh 1% | 8 giờ | 2–4 | Nguyên Anh |
| `SEED_TUTINH` Tử Tinh Thảo | Rơi bãi Hóa Thần 1% | 10 giờ | 2–3 | Hóa Thần |
| `SEED_THAICO` Thái Cổ Linh Quả | Rơi bãi Anh Biến, Vấn Đỉnh 1% | 12 giờ | 1–3 | Anh Biến |

- **Tưới hộ:** bạn bè vào thăm được tưới mỗi ô 1 lần mỗi vụ: +10% sản lượng (tối đa +30%), người tưới +5 thân mật.
- Cây chín mà không thu trong 24 giờ thì héo, mất vụ.
- Không có trộm cây (tránh gây khó chịu).

### 5.4 Ổ ấp trứng

Đặt trứng linh thú vào ổ, ấp 2 giờ (trứng hiếm 6 giờ). Xong có thông báo, vào động phủ nhận linh thú.

## 6. Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Chế tạo hàng loạt | Chọn số lần (tối đa theo tinh lực và nguyên liệu). Server chạy từng lần, trả kết quả gộp |
| Túi đầy giữa lúc chế tạo hàng loạt | Dừng lại, thành phẩm đã làm vào thư |
| Dùng nguyên liệu khóa | Thành phẩm khóa nếu có bất kỳ nguyên liệu khóa nào |
| Đổi nghề chính | Không mất công thức đã học, nhưng công thức vượt cấp 6 bị khóa |
| Thoát game khi đang chế tạo | Kết quả đã tính ở server khi bấm |

## 7. Gói tin

`CRAFT(recipe_id, so_lan)`, `CRAFT_RESULT`, `DONGPHU_ENTER(chu_id)`, `DONGPHU_UPGRADE`, `FIELD_PLANT(o, seed_id)`, `FIELD_HARVEST(o)`, `FIELD_WATER(chu_id, o)`, `HATCH_START(egg_uid)`, `HATCH_CLAIM`, `PROFESSION_SET_MAIN(nghe)`.

## 8. Log

Mọi lần chế tạo (công thức, tỉ lệ, kết quả, phẩm), nâng động phủ, gieo, thu, tưới hộ, ấp trứng.

## 9. Tiêu chí hoàn thành

- [ ] 3 nghề, cấp nghề, nghề chính và nghề phụ tối đa cấp 6, đổi nghề.
- [ ] Tinh lực hồi theo thời gian.
- [ ] Công thức đọc từ dữ liệu, tỉ lệ theo công thức mục 2.3, phẩm thành phẩm.
- [ ] Động phủ 5 cấp, Tụ Linh Trận, linh điền, tưới hộ, ổ ấp.

## v11 (12/12/2026) – Nghề bậc 1–9, đan lôi, ủy thác (Q77, Q85, Q88)
- **Bậc nghề:** luyện đan và luyện khí có bậc 1–9, thi lên bậc ở công hội. Đan ra 4 phẩm (hạ/trung/thượng/cực); đan cực có vân, tác dụng +20%.
- **Đan lôi (Q85):**
  - Đan cực phẩm chỉ ra khi luyện ở **điểm địa hỏa** ngoài vùng an toàn.
  - Đan lôi đánh 60 giây, vị trí hiện trên bản đồ khu vực. Đội bảo kê chặn sét và chặn người tới cướp.
  - Luyện trong thành ra tối đa thượng phẩm.
  - Tham số ở `server_config.luyen_v11`.
- **Ủy thác (Q88):**
  - Bảng ủy thác ở chợ. Người đặt đơn gửi nguyên liệu + tiền công, đơn hết hạn sau 24 giờ.
  - Luyện sư nhận đơn, làm xong lấy công + điểm danh vọng nghề.
  - Phí đăng 2%.
- **Hỏa chủng cao cấp (Q88):** xuất hiện theo chu kỳ ở điểm nóng vùng PK tự do; tăng tỉ lệ luyện.
- **Trùng luyện độ tinh (Q69)** và **đan thú** (nấu từ thú hồn, Q80) thuộc nghề luyện khí và luyện đan.
