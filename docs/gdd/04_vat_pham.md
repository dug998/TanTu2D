# 04 – Vật phẩm, trang bị, cường hóa, hệ phụ trợ

> **v9:** phí cường hóa = `phi_x_bac_cong_1` × `cuong_hoa_bac.he_so_phi_x10` / 10 (thay công thức × (bậc+1); số từ mô phỏng kinh tế file 41). Thuốc có tác dụng bằng effect ở `item_effect.csv`. Thời trang, mặt nạ, ngoại hình vũ khí, đeo lưng, mũ theo hệ ghép lớp file 40 (`fashion_piece.csv`).
>
> **v8:** đồ phô diễn mục 10b có danh sách cụ thể ở `data/cosmetic.csv` (thẻ nhóm `PHO_DIEN`); thời trang, tọa kỵ, hào quang sự kiện Hè, Trung Thu (Hằng Nga, Chú Cuội, Thỏ Ngọc), Bách Quỷ Dạ Hành, Tuyết Linh đã có mã và thẻ.
>
> **v7:** mọi vật phẩm phải có thẻ tồn tại (file 34, 35), nguồn (`item_source.csv`) và nơi dùng (`item_use.csv`). Rương là vật phẩm `loai = RUONG` (`CHEST_*`, bảng rơi `POOL_CHEST_*`). Linh văn là vật phẩm `STN_VAN_<HE>_<CAP>`.


> Phụ thuộc: 00, 01, 02, 03. Được dùng bởi: 05, 06, 08, 13, 15, 18.
> Dữ liệu: `data/item.csv` (mọi vật phẩm), `data/equip_base.csv`, `data/cuong_hoa.csv`, `data/linh_van.csv`.
> Mọi hệ thống trong file theo mẫu 10 mục (xem 00, mục 11).

## 1. Thuộc tính chung của mọi vật phẩm

### 1.1 Cột của bảng `item`

| Cột | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `item_id` | chuỗi | Mã, ví dụ `PIL_TRUCCO` |
| `ten` | chuỗi | Tên hiển thị (lấy từ bảng text ID, file 21) |
| `loai` | enum | `TRANG_BI`, `DAN`, `DA`, `NGUYEN_LIEU`, `CHUC_NANG`, `RUONG`, `THOI_TRANG`, `TOA_KY`, `LINH_THU`, `HAO_QUANG`, `DANH_HIEU`, `SU_KIEN`, `TIEN` |
| `pham` | 0–4 | Trắng, Xanh, Vàng, Tím, Cam. Quyết định màu viền icon và màu tên |
| `canh_gioi_yc` | 0–7 | Cảnh giới tối thiểu để dùng |
| `phai_yc` | enum/null | Phái được dùng (trang bị, sách) |
| `stack_max` | số | Số lượng tối đa một ô. Trang bị, linh thú, tọa kỵ luôn = 1 |
| `khoa` | enum | `KHONG` (giao dịch được), `KHI_NHAN` (khóa ngay khi vào túi), `KHI_DUNG` (khóa khi mặc hoặc dùng lần đầu) |
| `ban_npc` | số | Giá bán lại cho NPC (linh thạch hạ phẩm). 0 = không bán được |
| `vut_duoc` | bool | Có cho vứt hoặc hủy không |
| `kieu_han` | enum | Xem mục 1.2 |
| `thoi_han` | số giờ / ngày giờ | Tùy `kieu_han` |
| `su_kien_id` | chuỗi/null | Gắn với sự kiện nào (nếu `kieu_han = SU_KIEN`) |
| `het_han_thanh` | `item_id`/null | Hết hạn thì hóa thành vật phẩm này (null = biến mất) |
| `icon` | mã `ICO_` | |
| `mo_ta` | text ID | |

### 1.2 Hạn sử dụng

| `kieu_han` | Cách tính | Ví dụ |
| --- | --- | --- |
| `VINH_VIEN` | Không hết hạn | Trang bị thường, thời trang vĩnh viễn |
| `TU_KHI_NHAN` | Đếm từ lúc vào túi, kể cả offline | Quà đăng nhập dùng trong 3 ngày |
| `TU_KHI_DUNG` | Đếm từ lúc mặc, cưỡi, triệu hồi hoặc kích hoạt lần đầu, kể cả offline | Linh thú VIP 7 ngày, tọa kỵ 30 ngày, thời trang 7 ngày |
| `NGAY_CO_DINH` | Hết vào một ngày giờ cố định | Vé map VIP hết hạn cuối tháng |
| `SU_KIEN` | Tồn tại đến khi sự kiện `su_kien_id` kết thúc | Bánh trung thu, lồng đèn, xu sự kiện |

Quy tắc:

- Icon vật phẩm có hạn có **đồng hồ nhỏ** ở góc. Tooltip hiện "Còn 6 ngày 4 giờ" hoặc "Hết hạn khi sự kiện Trung Thu kết thúc".
- Còn dưới 24 giờ: chữ hạn chuyển đỏ, thư nhắc gửi 1 lần.
- Hết hạn khi đang mặc hoặc đang cưỡi: tự tháo, chỉ số mất ngay. Đồ biến mất hoặc hóa thành `het_han_thanh`.
- Hết hạn khi offline: xử lý lúc đăng nhập lại.
- Hết hạn khi nằm trong thư, kho, chợ: vẫn hết hạn. Món đang bày bán trên chợ thì tự gỡ xuống trước 1 giờ.
- Vật phẩm có hạn **không giao dịch được**, trừ vật phẩm sự kiện có ghi rõ cho giao dịch.
- Gia hạn: một số vật phẩm (thời trang, tọa kỵ) có thẻ gia hạn ở shop (file 05). Không gia hạn được vật phẩm sự kiện.
- Cùng mã nhưng khác hạn thì **không chồng chung ô**.

### 1.3 Màu phẩm

| Phẩm | Tên | Màu tên và viền | Ghi chú |
| --- | --- | --- | --- |
| 0 | Phàm | Trắng `#E6E6E6` | |
| 1 | Pháp | Xanh lá `#5BD15B` | |
| 2 | Linh | Lam `#4AA8FF` | Có 1 lỗ khảm |
| 3 | Bảo | Tím `#B66BFF` | Có 2 lỗ khảm |
| 4 | Tiên | Cam `#FF9A2E` | Có 2 lỗ khảm, viền icon có ánh sáng chạy |

## 2. Trang bị

### 2.1 Ô trang bị

| Mã ô | Ô | Chỉ số chính | Hiển thị trên nhân vật |
| --- | --- | --- | --- |
| `VK` | Vũ khí | Công | Có (lớp vũ khí, theo phái) |
| `MU` | Mũ | HP, Thủ | Không (trang phục cảnh giới hoặc thời trang quyết định) |
| `AO` | Áo | HP, Thủ | Không |
| `QU` | Quần | HP, Thủ | Không |
| `GI` | Giày | Thủ, Né tránh | Không |
| `HU` | Hộ uyển | Công, Chính xác | Không |
| `DA` | Đai | HP, Linh lực | Không |
| `DC` | Dây chuyền | Công | Không |
| `NH` | Nhẫn | Công | Không |
| `NB` | Ngọc bội | Linh lực | Không |

Ô phụ (file này, mục 7–9): pháp bảo (GĐ2), thời trang, hào quang, tọa kỵ, linh thú, danh hiệu.

### 2.2 Bậc trang bị theo cảnh giới

Mỗi cảnh giới có một bậc trang bị. Bậc T dùng được từ cảnh giới T.

| Bậc | Cảnh giới | Level tham chiếu | Tên bậc (tiền tố tên đồ) |
| --- | --- | --- | --- |
| 0 | Phàm nhân | 0 | Phàm Thiết |
| 1 | Ngưng Khí | 5 | Thanh Đồng |
| 2 | Trúc Cơ | 14 | Hàn Thiết |
| 3 | Kết Đan | 23 | Tinh Ngân |
| 4 | Nguyên Anh | 32 | Huyền Kim |
| 5 | Hóa Thần | 41 | Tử Tinh |
| 6 | Anh Biến | 50 | Thiên Thạch |
| 7 | Vấn Đỉnh | 59 | Thái Cổ |

### 2.3 Chỉ số chính

```
chỉ_số_chính = gốc_theo_level(level_tham_chiếu) × hệ_số_ô × hệ_số_phẩm
```

| Ô | Công | HP | Thủ | Khác |
| --- | --- | --- | --- | --- |
| Vũ khí | 0,70 × ATK_base | | | |
| Hộ uyển | 0,20 × ATK_base | | | Chính xác 0,25 × HIT_base |
| Nhẫn | 0,15 × ATK_base | | | |
| Dây chuyền | 0,15 × ATK_base | | | |
| Mũ | | 0,30 × HP_base | 0,40 × DEF_base | |
| Áo | | 0,35 × HP_base | 0,60 × DEF_base | |
| Quần | | 0,35 × HP_base | 0,30 × DEF_base | |
| Giày | | | 0,20 × DEF_base | Né tránh 0,30 × EVA_base |
| Đai | | 0,20 × HP_base | | Linh lực 0,20 × MP_base |
| Ngọc bội | | | | Linh lực 0,40 × MP_base |

Hệ số phẩm: Phàm 1,00 · Pháp 1,10 · Linh 1,20 · Bảo 1,35 · Tiên 1,50.

Một bộ đủ 10 món phẩm Phàm cộng khoảng: Công +120%, HP +120%, Thủ +150% so với chỉ số gốc. Bảng số đầy đủ theo bậc và ô ở `data/equip_base.csv`.

Ví dụ (phẩm Phàm, chưa cường hóa):

| Bậc | Vũ khí (Công) | Áo (HP) | Áo (Thủ) |
| --- | --- | --- | --- |
| 1 Thanh Đồng | 40 | 201 | 17 |
| 3 Tinh Ngân | 221 | 1.108 | 95 |
| 5 Tử Tinh | 539 | 2.696 | 231 |
| 7 Thái Cổ | 992 | 4.964 | 425 |

### 2.4 Dòng phụ (chỉ số ngẫu nhiên)

- Số dòng phụ theo phẩm: Phàm 0, Pháp 1, Linh 2, Bảo 3, Tiên 4. Đồ Tiên có thêm 1 **dòng đặc biệt** (mục 2.5).
- Mỗi dòng rút từ bảng dòng của ô đó, không trùng loại trên cùng một món.
- Giá trị dòng = `giá_trị_tối_đa_bậc × ngẫu_nhiên(40%, 100%)`. Tooltip hiện thanh nhỏ cho biết dòng đó đạt bao nhiêu % tối đa.

| Dòng | Ô có thể ra | Tối đa ở bậc 1 | Tối đa ở bậc 7 |
| --- | --- | --- | --- |
| Công % | VK, HU, NH, DC | 3% | 8% |
| HP % | MU, AO, QU, DA | 3% | 8% |
| Thủ % | MU, AO, QU, GI | 3% | 8% |
| Bạo kích | VK, DC, NH, HU | 1,5% | 4% |
| Bạo thương | VK, DC | 5% | 15% |
| Kháng bạo | AO, QU, MU | 1,5% | 4% |
| Xuyên thủ | VK, NH | 1,5% | 5% |
| Hút huyết | VK | 0,5% | 1,5% |
| Ngũ hành công | VK, NH, DC, NB | 15 | 120 |
| Kháng một hệ (ngẫu nhiên hệ) | NB, DA, AO | 20 | 160 |
| Tăng sát thương | DC, NH | 1% | 4% |
| Giảm sát thương nhận | AO, DA | 1% | 4% |
| Tốc chạy | GI | 3% | 8% |
| Giảm hồi chiêu | NB, DC | 1% | 4% |
| Hiệu quả hồi máu | NB, HU | 3% | 8% |
| Tu vi nhận khi treo | DA, NB | 2% | 5% |
| Tỉ lệ rơi đồ | GI, NH | 2% | 5% |

Bậc 2–6 nội suy tuyến tính giữa bậc 1 và bậc 7.

### 2.5 Dòng đặc biệt (chỉ đồ Tiên)

| Dòng | Hiệu ứng |
| --- | --- |
| Thiên Phạt | Đòn đánh có 3% gọi sét gây 150% Công quanh mục tiêu (hồi 5 giây) |
| Bất Động | Giảm 30% thời gian bị khống chế |
| Huyết Ma | Hạ gục mục tiêu thì hồi 5% HP |
| Ngũ Hành Quy Nhất | +10% sát thương lên mục tiêu bị mình khắc |
| Trường Thanh | Hồi 1% HP mỗi 5 giây kể cả khi chiến đấu |

### 2.6 Bộ trang bị tông phái

- Mỗi bậc từ 2 trở lên có 1 bộ tông phái cho mỗi phái, gồm 6 món: mũ, áo, quần, giày, hộ uyển, đai. Phẩm cố định là Bảo.
- Nguồn: boss thế giới, bí cảnh, đổi bằng cống hiến tông.
- Hiệu ứng bộ:

| Số món | Kim | Thổ | Hỏa | Thủy | Mộc |
| --- | --- | --- | --- | --- | --- |
| 2 | +4% Bạo kích | +6% Thủ | +5% Công | +6% Linh lực | +6% hiệu quả hồi |
| 4 | +12% Bạo thương | +8% HP | Thiêu đốt +15% | Khống chế +10% thời gian | Hồi máu +10% |
| 6 | Phá Giáp Kiếm giảm thêm 10% Thủ | Kim Cang/Bát Môn hồi chiêu −15% | Viêm Bạo nổ 2 lần | Băng Phong lan sang 1 mục tiêu gần | Hồi Xuân hồi thêm 1 người gần |

### 2.7 Không có độ bền

Trang bị không có độ bền, không phải sửa. Lý do: game treo máy 9 giờ mỗi ngày, độ bền chỉ gây phiền.

### 2.8 Phân giải

- Trang bị không dùng có thể phân giải ở NPC Luyện Khí Sư (file 07).
- Kết quả: đá cường hóa theo bậc và phẩm, cộng hoàn 70% đá đã dùng để cường hóa món đó.
- Đồ Bảo, Tiên hoặc đã cường hóa từ +8 hỏi xác nhận 2 lần.

## 3. Cường hóa (+1 đến +16)

### 3.1 Tỉ lệ, vật liệu, phí

| Lên mức | Tỉ lệ gốc | Đá cần | Phí (linh thạch hạ phẩm) | Thất bại thì |
| --- | --- | --- | --- | --- |
| +1 | 100% | 1 đá cấp 1 | 50 × (bậc+1) | — |
| +2 | 100% | 1 đá cấp 1 | 100 × (bậc+1) | — |
| +3 | 100% | 1 đá cấp 2 | 200 × (bậc+1) | — |
| +4 | 100% | 1 đá cấp 2 | 300 × (bậc+1) | — |
| +5 | 100% | 1 đá cấp 3 | 500 × (bậc+1) | — |
| +6 | 70% | 1 đá cấp 4 | 800 × (bậc+1) | Giữ nguyên |
| +7 | 60% | 1 đá cấp 4 | 1.000 × (bậc+1) | Giữ nguyên |
| +8 | 50% | 1 đá cấp 5 | 1.500 × (bậc+1) | Giữ nguyên |
| +9 | 40% | 1 đá cấp 6 | 2.000 × (bậc+1) | Tụt 1 mức |
| +10 | 33% | 1 đá cấp 7 | 3.000 × (bậc+1) | Tụt 1 mức |
| +11 | 26% | 1 đá cấp 8 | 4.000 × (bậc+1) | Tụt 1 mức |
| +12 | 20% | 1 đá cấp 9 | 6.000 × (bậc+1) | Tụt 1 mức |
| +13 | 15% | 1 đá cấp 10 + 1 cực phẩm linh thạch | 8.000 × (bậc+1) | Về +12 |
| +14 | 11% | 1 đá cấp 11 + 2 cực phẩm linh thạch | 10.000 × (bậc+1) | Về +12 |
| +15 | 8% | 1 đá cấp 12 + 3 cực phẩm linh thạch | 15.000 × (bậc+1) | Về +12 |
| +16 | 5% | 1 đá cấp 12 + 5 cực phẩm linh thạch | 20.000 × (bậc+1) | Về +12 |

Trúc Cơ 5 mới cường hóa được trên +8 (file 02, mốc mở khóa). Dữ liệu ở `data/cuong_hoa.csv`.

### 3.2 Chỉ số tăng theo mức

Cường hóa tăng **chỉ số chính** của món theo % cộng dồn:

| Mức | +1 | +2 | +3 | +4 | +5 | +6 | +7 | +8 | +9 | +10 | +11 | +12 | +13 | +14 | +15 | +16 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Tổng % | 4 | 8 | 12 | 16 | 20 | 25 | 30 | 36 | 43 | 50 | 58 | 66 | 76 | 86 | 98 | 110 |

### 3.3 Cộng tỉ lệ và bảo hộ

| Vật phẩm | Tác dụng | Giới hạn |
| --- | --- | --- |
| `ITM_BUA_MAYMAN` Bùa May Mắn | +10% tỉ lệ (cộng thẳng, ví dụ 20% thành 30%) | 1 lá mỗi lần |
| `ITM_BUA_MAYMAN_CAO` Bùa May Mắn cao cấp | +20% tỉ lệ | 1 lá mỗi lần, không dùng chung với bùa thường |
| `ITM_BUA_BAOHO` Bùa Bảo Hộ | Mức +9 đến +12: thất bại không tụt | 1 lá |
| `ITM_BUA_BAOHO_CAO` Bùa Bảo Hộ cao cấp | Mức +13 đến +16: thất bại chỉ tụt 1 mức thay vì về +12 | 1 lá |
| **Tích lũy cường hóa** | Mỗi lần thất bại trên cùng món ở cùng mức: +2% cho lần sau | Tối đa +20%. Về 0 khi thành công hoặc đổi mức |
| Sự kiện Ngưng Khí Thịnh Hội | +5% tỉ lệ, giảm 30% phí | Theo lịch sự kiện (file 15) |

Tỉ lệ cuối tối đa 100%.

### 3.4 Đá cường hóa

- 12 cấp: `STN_CH_01` đến `STN_CH_12`. Không khóa, giao dịch được.
- Nguồn: quái thường (cấp theo bãi), truy nã, bí cảnh, boss, phân giải.
- **Luyện đá** ở NPC Luyện Khí Sư: 4 đá cấp N + phí → 1 đá cấp N+1, thành công 100%. Phí = 100 × N² linh thạch.
- Đá khóa ghép với đá không khóa thì ra đá khóa.

### 3.5 Hiệu ứng sáng vũ khí

| Mức vũ khí | Hiệu ứng trên nhân vật |
| --- | --- |
| +8 đến +11 | Viền sáng mảnh màu hệ quanh vũ khí, nhấp nháy chậm |
| +12 đến +15 | Thêm hạt sáng bay quanh vũ khí, vệt sáng khi chém hoặc thi triển |
| +16 | Vũ khí phát sáng mạnh, thêm hào quang nhỏ quanh tay, mọi chiêu có vệt màu hệ. Thông báo toàn server khi lên +16 |

Mức cường hóa của mọi ô trang bị cộng lại (tổng tối đa 160) mở **Hào quang cường hóa** dưới chân: tổng 80 (bạc), 120 (vàng), 160 (cầu vồng).

### 3.6 Chuyển cường hóa

- Chuyển mức cường hóa từ món cũ sang món mới **cùng ô**, bậc cao hơn hoặc bằng.
- Món mới nhận mức cũ trừ 1 (ví dụ +12 thành +11). Món cũ về +0.
- Phí = phí cường hóa của mức đích × 2. Không mất đá.

### 3.7 Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Mất kết nối sau khi bấm Cường hóa | Kết quả đã có ở server. Vào lại thấy kết quả và thư thông báo |
| Bấm liên tục | Mỗi lần phải đợi kết quả lần trước (khóa nút 0,5 giây) |
| Cường hóa đồ có hạn | Không cho phép |
| Cường hóa đồ đang bày bán chợ | Không cho phép, phải gỡ xuống |
| Không đủ đá hoặc phí khi bấm | Báo thiếu gì, không trừ gì |
| Đồ không khóa sau khi cường hóa | Vẫn không khóa (giao dịch được, giữ mức cường hóa) |

## 4. Linh văn (khảm)

- Đồ Linh có 1 lỗ, Bảo và Tiên có 2 lỗ. Từ Anh Biến 1 mở thêm lỗ thứ 3 bằng `ITM_DUC_LO` (Đục Lỗ Chùy).
- Linh văn có 5 hệ × 10 cấp. Mỗi hệ cho một loại chỉ số:

| Linh văn | Chỉ số | Cấp 1 | Cấp 10 |
| --- | --- | --- | --- |
| Kim văn | Công | +10 | +400 |
| Mộc văn | HP | +60 | +2.400 |
| Thủy văn | Linh lực | +40 | +1.600 |
| Hỏa văn | Bạo kích | +0,3% | +3% |
| Thổ văn | Thủ | +6 | +240 |

- Ghép: 3 linh văn cùng hệ cùng cấp + phí → 1 cấp cao hơn, 100%.
- Tháo linh văn: dùng `ITM_THAO_VAN` thì giữ nguyên linh văn; tháo không có vật phẩm thì linh văn bị vỡ.
- Một món không khảm 2 linh văn cùng hệ.

## 5. Tinh luyện (mở ở bản cập nhật sau, dự kiến khi đạt Hóa Thần)

Lấy ý tưởng từ NSO. Thiết kế sẵn để code dữ liệu từ đầu, bật bằng config khi ra bản cập nhật.

- Mỗi dòng phụ có **cấp tinh luyện 0–5**. Mỗi cấp tăng giá trị dòng thêm 10% (cấp 5: +50%).
- Vật liệu: `STN_TINHLUYEN` (Tinh Luyện Thạch), nguồn từ map VIP, boss, sự kiện.

| Lên cấp | Tỉ lệ | Thất bại |
| --- | --- | --- |
| 1 | 80% | Giữ nguyên |
| 2 | 60% | Giữ nguyên |
| 3 | 40% | Giữ nguyên |
| 4 | 25% | Tụt 1 cấp |
| 5 | 15% | Tụt 1 cấp |

- **Tẩy luyện**: dùng `ITM_TAYLUYEN` rút lại loại và giá trị 1 dòng phụ. Dùng thêm `ITM_KHOA_DONG` để khóa giữ các dòng còn lại.

## 6. Vũ khí từng phái

| Bậc | Kim – Kiếm | Thổ – Chùy + thuẫn | Hỏa – Hộ thủ | Thủy – Quạt ngọc | Mộc – Trượng gỗ |
| --- | --- | --- | --- | --- | --- |
| 0 | Kiếm sắt gỉ | Gậy gỗ + nắp thùng | Băng vải quấn tay | Quạt giấy | Cành cây khô |
| 1 | Kiếm đồng lưỡi thẳng | Chùy đồng tròn + khiên gỗ bọc đồng | Găng da có đinh đồng | Quạt tre nan | Trượng gỗ đào |
| 2 | Kiếm sắt lạnh, chuôi quấn dây | Chùy gai sắt + khiên tròn sắt | Găng sắt, đốt ngón tay đỏ | Quạt lụa xanh có tua | Trượng gỗ có quả cầu lá |
| 3 | Kiếm bạc khắc văn | Chùy bạc + thuẫn hình mai rùa | Hộ thủ bạc có ngọc đỏ ở mu bàn tay | Quạt ngọc bích | Trượng gỗ quấn dây leo sống |
| 4 | Kiếm vàng đen, lưỡi có rãnh sáng | Chùy kim loại đen + thuẫn có mặt thú | Hộ thủ đen viền vàng, lửa liếm quanh | Quạt băng tinh, nan trong suốt | Trượng gỗ nở hoa trắng |
| 5 | Kiếm tím, lưỡi như tinh thể | Chùy tinh thể tím + thuẫn lục giác | Hộ thủ dung nham, khe nứt phát sáng | Quạt pha lê lam, hơi lạnh bốc lên | Trượng có tinh linh lá bay quanh |
| 6 | Kiếm thiên thạch đen sao, lưỡi lấp lánh | Chùy thiên thạch + thuẫn có vết nứt sao | Hộ thủ đá thiên thạch, lõi lửa xanh | Quạt có trăng khuyết lơ lửng | Trượng cổ thụ, rễ quấn tay |
| 7 | Kiếm cổ phát sáng vàng, hư ảnh kiếm bay sau lưng | Chùy núi thu nhỏ + thuẫn bát quái | Hộ thủ thần hỏa, tàn lửa thành hình chim | Quạt băng long, rồng băng quấn cán | Trượng thế giới thụ, cánh hoa phát sáng |

Quy cách vẽ vũ khí:

- Vẽ riêng 1 ảnh **nhìn ngang**, gắn vào tay theo điểm neo từng frame (file 03, mục 8.5); không vẽ lại theo từng frame.
- Kích thước: kiếm, trượng dài khoảng 40 px; chùy khoảng 28 px + thuẫn 24×28 px; quạt mở khoảng 24 px; hộ thủ vẽ trên tay, không tách xa.
- Vũ khí vẽ trước hay sau thân theo cờ trong dữ liệu điểm neo của từng frame. Thứ tự lớp đầy đủ ở mục 10.

Prompt PixelLab mẫu cho icon vũ khí (32×32):

```
pixel art item icon, 32x32, {mô tả vũ khí}, {màu chủ đạo}, centered, 1px dark outline,
soft shading, transparent background, no text
```

## 7. Tọa kỵ và phi kiếm

### 7.1 Quy tắc chung

- Một ô tọa kỵ. Cưỡi bằng nút trên HUD hoặc tự cưỡi khi chạy xa quá 8 ô (bật/tắt trong cài đặt).
- Bị đánh thì **tự xuống** tọa kỵ. Không cưỡi trong tông chiến, Luận Kiếm Đài, bí cảnh, vòng độ kiếp.
- Tọa kỵ cho **tốc chạy** và **chỉ số phụ** (cộng cả khi không cưỡi).
- Phi kiếm mở ở Trúc Cơ 1, bay được qua nước và vật cản thấp (ô đánh dấu `bay_qua` trong tilemap). Tọa kỵ đất không đi qua nước.

### 7.2 Danh sách GĐ1

| Mã | Tên | Loại | Tốc chạy | Chỉ số phụ | Nguồn | Hạn |
| --- | --- | --- | --- | --- | --- | --- |
| `MNT_001` | Lừa xám | Đất | +20% | — | Nhiệm vụ Ngưng Khí 5 | Vĩnh viễn |
| `MNT_002` | Ngựa nâu tông môn | Đất | +30% | HP +2% | Đổi cống hiến | Vĩnh viễn |
| `MNT_003` | Phi kiếm gỗ | Phi kiếm | +35% | — | Nhiệm vụ Trúc Cơ 1 | Vĩnh viễn |
| `MNT_004` | Phi kiếm theo phái (màu hệ) | Phi kiếm | +45% | Công +2% | Nhiệm vụ Kết Đan | Vĩnh viễn |
| `MNT_005` | Bạch Hạc | Bay | +50% | Né tránh +3% | Boss thế giới (hiếm) | Vĩnh viễn |
| `MNT_006` | Hỏa Lân | Đất | +55% | Công +4% | Trân Bảo Các | 7 ngày / 30 ngày / vĩnh viễn |
| `MNT_007` | Mây Cân Đẩu | Bay | +55% | Tốc chạy thêm +5% | Sự kiện | 30 ngày |
| `MNT_008` | Ngựa Sắt Phun Lửa (Thánh Gióng) | Đất | +60% | Công +5%, HP +3% | Shop sự kiện Giỗ Tổ | 7 ngày / vĩnh viễn |

- Mỗi tọa kỵ có **sao 0–5**, nâng bằng thức ăn `ITM_THUCAN_TK`. Mỗi sao: chỉ số phụ +20% giá trị gốc.
- Tọa kỵ có hạn vẫn nâng sao được nhưng hết hạn là mất cả sao.

### 7.3 Quy cách vẽ

- Tọa kỵ đất và bay: khung 128×96 px, **1 hướng nhìn ngang** (lật cho trái), 2 animation (đứng 4 frame, chạy 6 frame).
- Nhân vật khi cưỡi chỉ vẽ phần thân trên (animation "Cưỡi"). Điểm ngồi của từng tọa kỵ ghi trong dữ liệu (`yen_x`, `yen_y` theo từng hướng).
- Phi kiếm: thanh kiếm 48×12 px dưới chân, nhân vật đứng thẳng trên kiếm, có vệt sáng phía sau.

## 8. Linh thú

### 8.1 Quy tắc

- Mở ở Trúc Cơ 1. Một linh thú xuất chiến, tối đa 6 linh thú trong chuồng (mở rộng đến 12 bằng vật phẩm).
- Linh thú đi theo chủ, tự đánh mục tiêu chủ đang đánh, có kỹ năng nhặt đồ trong bán kính.
- Linh thú **không chết**: hết HP thì về nghỉ 30 giây rồi tự ra lại.

### 8.2 Chỉ số và tư chất

- Chỉ số linh thú = `chỉ_số_gốc_loài × (cấp linh thú / 63) × tư_chất`.
- **Tư chất** 1,0–2,0 (ngẫu nhiên khi bắt hoặc ấp). Tư chất cao giá trị cao trên chợ.
- Cấp linh thú tối đa bằng level chủ. Linh thú nhận 50% tu vi chủ nhận khi treo.
- Linh thú cộng cho chủ **20% chỉ số của nó** (gọi là "linh thú hộ thể").
- Tiến hóa 3 lần ở cấp 18, 36, 54 bằng `ITM_TIENHOA_LT`. Mỗi lần đổi hình và tư chất +0,1.
- Mỗi linh thú có 2 ô kỹ năng (mở ô thứ 3 sau tiến hóa lần 2). Học bằng sách kỹ năng thú, ví dụ: nhặt đồ xa, tăng tu vi treo cho chủ +3%, hồi máu chủ, đánh lan.

### 8.3 Nguồn

| Cách | Mô tả |
| --- | --- |
| Bắt | Dùng `ITM_NGUTHUPHU` (Ngự Thú Phù) lên quái tinh anh đang dưới 10% HP. Tỉ lệ 30% |
| Ấp trứng | Trứng rơi từ bãi Trúc Cơ 6–9 và boss. Ấp trong động phủ mất 2 giờ |
| Shop / sự kiện | Linh thú VIP |

### 8.4 Linh thú VIP có hạn

- Ví dụ: `PET_VIP_001` Kỳ Lân Con, **7 ngày**, tư chất cố định 2,2 (vượt trần thường), kỹ năng riêng "+10% tu vi treo cho chủ".
- Hạn tính từ lúc **xuất chiến lần đầu**. Hết hạn thì biến mất cùng sách kỹ năng đã học vào nó (có cảnh báo trước khi học).
- Không giao dịch được, không tiến hóa được.
- Có bản vĩnh viễn với tư chất 2,0 bán ở shop sự kiện.

### 8.5 Quy cách vẽ

- Khung 64×64 px, 1 hướng nhìn ngang, đứng 4 frame, chạy 6 frame, đánh 4 frame. 3 hình dạng theo 3 lần tiến hóa (to dần: 32, 40, 48 px).

## 9. Thời trang, hào quang, danh hiệu

### 9.1 Thời trang

- Một ô thời trang, mặc vào thì **ghi đè** trang phục cảnh giới (file 03, mục 8.2). Có nút "Ẩn thời trang" để hiện lại trang phục cảnh giới.
- Thời trang có chỉ số nhỏ (tối đa +3% một chỉ số) để không ép phải mua.
- **Bộ trang phục VIP theo sự kiện** gồm: thời trang + tọa kỵ + hào quang hoặc danh hiệu cùng chủ đề. Mặc đủ bộ có hiệu ứng ngoại hình riêng, không tăng thêm chỉ số. Danh sách theo sự kiện ở file 15. Ví dụ Giỗ Tổ Hùng Vương:

| Bộ | Thời trang | Tọa kỵ | Hiệu ứng đủ bộ |
| --- | --- | --- | --- |
| Thánh Gióng | Giáp sắt, nón sắt, roi tre | Ngựa Sắt Phun Lửa | Vệt lửa sau ngựa, cụm tre bật lên khi dùng chiêu |
| Sơn Tinh | Áo núi rừng xanh, mũ lông chim | Voi chín ngà (chú voi trắng có ngà) | Núi đá nhỏ nhô lên quanh chân khi đứng yên |
| Thủy Tinh | Áo vảy cá xanh lam, mũ sóng | Rồng nước nhỏ | Sóng nước lăn tăn dưới chân |

- Bản có hạn 7 ngày và bản vĩnh viễn. Bản vĩnh viễn chỉ bán trong thời gian sự kiện.

### 9.2 Hào quang

| Loại | Vị trí | Kích thước | Ví dụ |
| --- | --- | --- | --- |
| Hào quang chân | Dưới chân, vẽ sau nhân vật | Elip 96×32 px, 8 frame lặp | Hào quang cường hóa, vòng trận ngũ hành |
| Hào quang thân | Quanh thân, hạt bay | Hạt 2–4 px, tối đa 12 hạt | Hào quang sự kiện, top server |

- Đeo cùng lúc 1 hào quang chân và 1 hào quang thân.
- Chỉ số nhỏ (tối đa +2% một chỉ số). Hào quang top (đua top, mở server) có thời hạn theo mùa.

### 9.3 Danh hiệu

- Ảnh 64×16 px (có loại động 4 frame) hiện trên đầu nhân vật, phía trên tên.
- Đeo 1 danh hiệu hiển thị. Chỉ số của **mọi** danh hiệu đã có đều cộng (mỗi danh hiệu tối đa +1% một chỉ số), để người chơi muốn sưu tầm.
- Nguồn: thành tựu, top, sự kiện, Thiên Kiêu (file 02), Chân Truyền (file 03), đột phá đầu server.
- Danh hiệu có hạn (ví dụ top tuần) hết hạn thì mất chỉ số.

## 10. Thứ tự lớp vẽ và vị trí trên đầu

Thứ tự từ sau ra trước. Lớp có dấu (↕) đổi chỗ theo hướng nhìn.

| # | Lớp | Ghi chú |
| --- | --- | --- |
| 1 | Bóng đổ | Elip mờ 40×12 px dưới chân |
| 2 | Hào quang chân | |
| 3 | Tọa kỵ phần sau | Khi cưỡi |
| 4 | Vũ khí (↕) | Khi cờ điểm neo là "sau" |
| 5 | Áo choàng, cánh | Nếu có |
| 6 | Thân + mặt | |
| 7 | Trang phục (cảnh giới hoặc thời trang) | |
| 8 | Tóc / mũ | |
| 9 | Vũ khí (↕) | Khi cờ điểm neo là "trước" |
| 10 | Tọa kỵ phần trước | Đầu ngựa, cổ hạc… |
| 11 | Hiệu ứng vũ khí cường hóa | |
| 12 | Hào quang thân (hạt) | |
| 13 | Hiệu ứng chiêu và buff trên người | |

Phía trên đầu, từ dưới lên (tính từ đỉnh đầu nhân vật):

| Thành phần | Khoảng cách | Quy cách |
| --- | --- | --- |
| Thanh HP | 4 px trên đỉnh đầu | 32×3 px. Chỉ hiện khi đang chiến đấu, khi cùng đội, hoặc khi được chọn |
| Tên | 10 px | Font pixel 8 px, viền đen. Màu: trắng (thường), xanh lá (cùng đội), vàng (cùng gia tộc), đỏ (đang PK, file 09) |
| Biểu tượng gia tộc + cảnh giới | Cùng dòng tên, bên trái | Icon 8×8 |
| Danh hiệu | 22 px | Ảnh 64×16 |

Cài đặt hiệu năng (file 21): ẩn hào quang và hiệu ứng của người khác, chỉ hiện tên, giới hạn số người hiển thị.

## 10b. Phô diễn: đồ hiển thị cùng nhân vật trên map

Mục tiêu: người mới **nhìn thấy** người mạnh và có động lực; người đeo thấy **oai phong**. Mọi thứ dưới đây ai đứng gần cũng thấy (trừ khi người xem bật ẩn hiệu ứng trong cài đặt).

### 10b.1 Các ô phô diễn

| Ô | Hiển thị ở đâu | Nguồn chính | Cấp độ hiếm |
| --- | --- | --- | --- |
| **Danh hiệu** | Trên đầu, trên tên | Thành tựu, top, sự kiện, chức vị tông, Thủ tịch, VIP | 6 bậc (mục 10b.2) |
| **Khung tên** | Viền quanh tên trên đầu | VIP, top Luận Kiếm Đài, sự kiện | 4 bậc |
| **Hiệu ứng tên** | Chữ tên đổi màu chuyển sắc hoặc lấp lánh | VIP 6+, top server | 3 bậc |
| **Hào quang chân** | Dưới chân | Cường hóa tổng, sự kiện, top | 5 bậc |
| **Hào quang thân** | Hạt bay quanh người | Sự kiện, Thiên Kiêu, Hộ Quốc | 5 bậc |
| **Cánh / pháp tướng sau lưng** | Sau lưng (lớp 5 ở mục 10) | Mốc cảnh giới cao, sự kiện lớn, Thủ tịch, Tiên Duyên | 4 bậc, có animation vỗ cánh 6 frame |
| **Vệt di chuyển** | Dấu chân hoặc vệt sáng khi chạy, vệt phi kiếm | Sự kiện, Tu Tiên Lệnh | 3 bậc |
| **Vũ khí sáng** | Theo mức cường hóa (mục 3.5) | Cường hóa +8 / +12 / +16 | 3 mức |
| **Tọa kỵ, phi kiếm, linh thú** | Đi cùng | Mục 7, 8 | |
| **Huy hiệu chức vị tông** | Ngực nhân vật | Chức vị tông (file 03, mục 9) | 6 bậc |
| **Khung chat, khung avatar** | Trong chat, bảng xếp hạng, khung đội | VIP, sự kiện | |

### 10b.2 Bậc danh hiệu

| Bậc | Khung | Hiệu ứng | Ví dụ |
| --- | --- | --- | --- |
| 1 Thường | Viền xám, chữ trắng | Không | "Du Hành Hằng Nhạc" |
| 2 Hiếm | Viền lam | Ánh sáng chạy 1 lần mỗi 4 giây | "Vạn Yêu Sát" |
| 3 Quý | Viền tím, 2 góc trang trí | Ánh sáng chạy liên tục | "Hạch tâm Huyền Băng Cung" |
| 4 Sử thi | Viền vàng, hoa văn mây | Chữ chuyển sắc, hạt sáng nhỏ | "Thiên Kiêu Đệ Nhất", top 10 cảnh giới |
| 5 Truyền thuyết | Viền cam lửa, rồng nhỏ hai bên | Chữ cháy sáng, khung động 8 frame | "Thủ tịch …", "Hộ Quốc", quán quân Đại hội |
| 6 Độc nhất | Viền cầu vồng, khung đặc biệt riêng từng danh hiệu | Hiệu ứng riêng, có tiếng khi xuất hiện trong thành | Người đầu tiên đạt Vấn Đỉnh của server, top 1 Tiên Duyên |

Danh hiệu bậc 5–6 khi người đeo vào thành: dòng chạy kênh khu "‹Thủ tịch Thiên Phong Kiếm Tông› [tên] đã đến Hằng Nhạc Trấn" (tối đa 1 lần mỗi 30 phút mỗi người).

### 10b.3 Soi thông tin

- Bấm vào người chơi khác → `UI_SOI`: hình nhân vật xoay được với đủ đồ phô diễn, trang bị (mức cường hóa, phẩm), cảnh giới, lực chiến, danh hiệu đang đeo và **bộ sưu tập danh hiệu** (số lượng theo bậc), chức vị tông, gia tộc.
- Nút "Kết bạn", "Mời đội", "Tỉ thí", "Xem nguồn" (bấm vào một món phô diễn thì hiện nó lấy từ đâu, để người xem biết cách đạt được).

### 10b.4 Giữ cân bằng và hiệu năng

- Đồ phô diễn chủ yếu là ngoại hình; chỉ số nhỏ có trần (thời trang +3%, hào quang +2%, danh hiệu +1% mỗi cái).
- Cài đặt hiển thị (file 14): ẩn cánh, hào quang, vệt của người khác; giới hạn số người hiển thị.
- Bậc 6 không bán bằng tiền thật.

## 10c. Phụ kiện sự kiện (vật cầm tay)

Ô **phụ kiện** mới: vật cầm trên tay hoặc đeo theo người, có hiệu ứng nhỏ vui. Hiện trên nhân vật (tay không cầm vũ khí, hoặc lơ lửng cạnh vai).

| Mã | Tên | Sự kiện | Hiệu ứng | Hạn |
| --- | --- | --- | --- | --- |
| `ACC_LONGDEN` | Lồng đèn ông sao | Trung Thu | Hồi 20 HP mỗi 5 giây (ở cảnh giới cao đổi thành 0,2% HP tối đa), ánh sáng ấm quanh người ban đêm | Sự kiện |
| `ACC_LONGMATRANG` | Lồng Mặt Trăng | Trung Thu | **Phong ấn tu vi**: không nhận tu vi từ mọi nguồn, đồng thời **tuổi ngừng tăng**. Dùng khi muốn đứng yên cảnh giới (đi cùng bạn yếu hơn, giữ nhóm Luận Kiếm Đài) | Vĩnh viễn (đổi bằng xu sự kiện) |
| `ACC_BANHCHUNG` | Bánh chưng đeo lưng | Tết | +3% tốc chạy | Sự kiện |
| `ACC_PHAOHOA` | Que pháo hoa | Tết, Noel | Ngồi yên 3 giây thì bắn pháo hoa nhỏ trên đầu | Sự kiện |
| `ACC_TRONGDONG` | Trống đồng mini | Giỗ Tổ | Khi đánh boss sự kiện: +5% sát thương | Sự kiện |
| `ACC_QUATGIAY` | Quạt mo | Hè | Giảm 10% thời gian bị làm chậm | Sự kiện |
| `ACC_BINGO` | Đèn bí ngô | Halloween | Quái ma (U Hồn…) gây ít hơn 5% sát thương | Sự kiện |
| `ACC_NGUOITUYET` | Người tuyết nhỏ theo sau | Noel | Không chỉ số, ngồi thiền thì người tuyết vẫy tay | Sự kiện |

Quy tắc:
- Một ô phụ kiện; đổi phụ kiện hồi 10 giây; không dùng trong Luận Kiếm Đài và tông chiến (trừ loại không chỉ số).
- **Phong ấn tu vi** (Lồng Mặt Trăng và các vật phẩm cùng loại): bật/tắt bằng cách mặc/tháo; khi bật, HUD hiện biểu tượng ổ khóa cạnh thanh tu vi để người chơi không quên. Không ảnh hưởng tiến độ nhiệm vụ.

## 11. Đan dược và vật phẩm tiêu hao

| Mã | Tên | Tác dụng | Hồi chiêu dùng | Nguồn chính | Hạn |
| --- | --- | --- | --- | --- | --- |
| `PIL_HP_1`…`_5` | Hồi Huyết Đan cấp 1–5 | Hồi 300 / 1.200 / 3.500 / 8.000 / 15.000 HP | 10 giây | Shop, rơi | Vĩnh viễn |
| `PIL_MP_1`…`_5` | Hồi Linh Đan cấp 1–5 | Hồi 150 / 600 / 1.800 / 4.000 / 7.500 Linh lực | 10 giây | Shop, rơi | Vĩnh viễn |
| `PIL_TUKHI` | Tụ Khí Đan | Tu vi ×2 trong 1 giờ (thời gian chỉ trôi khi online) | — | Nhiệm vụ ngày, shop | Vĩnh viễn |
| `PIL_DAITUKHI` | Đại Tụ Khí Đan | Tu vi ×3 trong 1 giờ, không cộng dồn với Tụ Khí Đan | — | Sự kiện, Trân Bảo Các | 7 ngày từ khi nhận |
| `PIL_TRUCCO` … `PIL_VANDINH` | 6 đan độ kiếp | Bắt buộc để độ kiếp (file 02) | — | Luyện đan, boss, bí cảnh | Vĩnh viễn |
| `PIL_PHACHUONG_1`…`_7` | Phá Chướng Đan | Phá bình cảnh (file 02) | — | Luyện đan, nhiệm vụ tông | Vĩnh viễn |
| `PIL_NGUNGKHI` | Ngưng Khí Đan | +10% tỉ lệ phá bình cảnh | — | Luyện đan | Vĩnh viễn |
| `PIL_HOMACH` | Hộ Mạch Đan | +20% HP trong Thiên Kiếp | — | Luyện đan, bí cảnh | Vĩnh viễn |
| `PIL_HOTAM` | Hộ Tâm Đan | Hồi 4% HP đầu mỗi đợt kiếp | — | Luyện đan, boss | Vĩnh viễn |
| `PIL_DIENTHO_1`…`_3` | Diên Thọ Đan | +20 / +50 / +100 năm | — | Xem file 02 | Vĩnh viễn |
| `PIL_TAYTUY` | Tẩy Tủy Đan | Tẩy tiềm năng và kỹ năng | — | Trân Bảo Các, sự kiện | Vĩnh viễn |

## 12. Vật phẩm chức năng

| Mã | Tên | Tác dụng |
| --- | --- | --- |
| `ITM_HOISINH` | Hoàn Hồn Phù | Hồi sinh tại chỗ đầy HP/MP |
| `ITM_TRUYENTONG` | Truyền Tống Phù | Dịch chuyển tới một map đã từng đến |
| `ITM_TRUVAT` | Trữ Vật Phù | Mở cửa hàng NPC từ xa để bán đồ trong 10 phút |
| `ITM_TILOIPHU` | Tị Lôi Phù | Chặn 1 tia sét trong Thiên Kiếp |
| `ITM_NGUTHUPHU` | Ngự Thú Phù | Bắt linh thú |
| `ITM_CHUYENCHANTRUYEN` | Chuyển Chân Truyền Lệnh | Đổi hướng Chân Truyền |
| `ITM_DOITEN` | Thẻ Đổi Tên | Đổi tên nhân vật (theo luật đặt tên ở 00, mục 12) |
| `ITM_MORONG_TUI` | Càn Khôn Đại | Mở thêm 6 ô hành trang |
| `ITM_MORONG_KHO` | Trữ Vật Rương | Mở thêm 10 ô kho đồ |
| `ITM_MORONG_CHUONG` | Linh Thú Lồng | Mở thêm 1 ô chuồng linh thú |
| `ITM_VE_MAPVIP_*` | Vé map VIP | Vào map VIP (file 06) |
| `ITM_GIAHAN_*` | Thẻ gia hạn | Gia hạn thời trang, tọa kỵ có hạn |

### 12.1 Hành trang và kho

| | Mặc định | Mỗi lần mở rộng | Tối đa |
| --- | --- | --- | --- |
| Hành trang | 30 ô | +6 ô | 120 ô |
| Kho đồ (NPC Thủ Kho, riêng từng nhân vật) | 30 ô | +10 ô | 150 ô |
| Chuồng linh thú | 6 | +1 | 12 |

Mở rộng hành trang lần 1–5 có thể nhận từ nhiệm vụ và mốc cảnh giới. Các lần sau mua bằng Linh Ngọc hoặc nhận từ sự kiện (file 05).

## 13. Rương

- Rương (`loai = RUONG`) mở ra theo bảng rơi riêng (`data/item_use.csv` trỏ tới bể rơi trong `data/drop_pool.csv`).
- Rương may mắn có **tỉ lệ công khai**: bấm vào rương hiện danh sách vật phẩm và tỉ lệ (yêu cầu minh bạch, xem file 24).
- Mở nhiều rương một lần: tối đa 50, nếu túi không đủ chỗ thì phần dư vào thư.

## 14. Gói tin client ↔ server

| Lệnh client | Server trả | Lỗi có thể trả |
| --- | --- | --- |
| `EQUIP(slot_tui)` | Trang bị mới, chỉ số mới | `CANH_GIOI_THAP`, `SAI_PHAI`, `HET_HAN` |
| `UNEQUIP(o)` | Đồ vào túi | `TUI_DAY` |
| `ENHANCE(item_uid, bua_list)` | Mức mới, kết quả, tích lũy | `THIEU_DA`, `THIEU_TIEN`, `CHUA_MO`, `DO_CO_HAN` |
| `TRANSFER_ENHANCE(tu, den)` | Mức mới hai món | `KHAC_O`, `BAC_THAP_HON` |
| `SOCKET(item_uid, van_uid, lo)` | Đồ đã khảm | `LO_DA_CO`, `TRUNG_HE` |
| `MERGE_STONE(cap, so_lan)` | Đá mới | `THIEU_DA` |
| `USE_ITEM(item_uid, so_luong)` | Kết quả dùng | `DANG_HOI_CHIEU`, `KHONG_DUNG_DUOC_O_DAY` |
| `DISMANTLE(list_uid)` | Vật phẩm nhận | `CAN_XAC_NHAN` |
| `RIDE(bat_tat)` | Trạng thái cưỡi | `DANG_CHIEN_DAU`, `MAP_CAM` |

## 15. Log

Ghi: mọi lần cường hóa (món, mức, tỉ lệ, bùa, kết quả), luyện đá, khảm/tháo, phân giải, dùng đan độ kiếp, vật phẩm hết hạn bị xóa, mở rương (rương gì, ra gì).

## 16. Tiêu chí hoàn thành

- [ ] Bảng `item` đủ cột ở mục 1.1. Hạn sử dụng chạy đúng 5 kiểu, xử lý cả khi offline.
- [ ] Sinh trang bị đúng công thức chỉ số chính, dòng phụ, dòng đặc biệt.
- [ ] Cường hóa đúng bảng tỉ lệ, bùa, tích lũy; chuyển cường hóa; hiệu ứng sáng.
- [ ] Luyện đá, linh văn, phân giải.
- [ ] Tinh luyện có sẵn trong code, tắt bằng config.
- [ ] Tọa kỵ, phi kiếm, linh thú (tư chất, tiến hóa, hạn VIP), thời trang, hào quang, danh hiệu.
- [ ] Thứ tự lớp vẽ và vị trí trên đầu đúng mục 10, có tùy chọn ẩn hiệu ứng người khác.
- [ ] Mở rộng hành trang, kho, chuồng.
- [ ] Rương hiện tỉ lệ công khai.
- [ ] Ô phô diễn (cánh, khung tên, hiệu ứng tên, vệt di chuyển, huy hiệu), 6 bậc danh hiệu, soi thông tin, xem nguồn.
- [ ] Ô phụ kiện sự kiện, phong ấn tu vi dừng cả tuổi.

<!-- v10 -->
## v10 – vật phẩm mới
- Chiêu Văn (`CV_*`, 8 loại × 5 cấp), Tàn hồn (`ITM_TANHON_TU`), mặt nạ/vũ khí sự kiện có dòng ngẫu nhiên (`fashion_roll.csv`). File 45, 47.
- Hạn sử dụng là cột `shop.han_ngay` (0 = vĩnh viễn), không tạo item riêng cho bản thuê.

<!-- v10.1 -->
## v10.1 – tinh luyện vào GĐ1, dòng phụ vào CSV
- Mục 5 Tinh luyện **mở ở Hóa Thần ngay GĐ1** (không đợi bản sau), thêm phí linh thạch = giờ thu nhập cảnh giới × hệ số (`tinh_luyen.csv`).
- Bảng dòng phụ mục 2.4 nay ở `dong_phu.csv` (nguồn sự thật). Tẩy Luyện Phù giá tăng 12% mỗi phù trong tuần (`dong_phu_luat.csv`).
- Mã `EQ_T{bậc}_PHAM{phẩm}` là trang bị sinh động – cố ý không có dòng trong item.csv (`dev_spec` EQ_ID). Chi tiết file 49.

## v11 (12/12/2026, đã gộp dữ liệu) – Pháp bảo 5 bậc, độ tinh, thú truyện (Q66, Q69, Q75, Q76)

> Dữ liệu ở `data/` (gộp Phần 3, 12/12), schema trong `_schema.json`. Kiểm bằng `tools/v11/validate_v11.py`.

- **Pháp bảo** (`phap_bao_bac.csv`):
  - Ô pháp bảo đưa về Bước 1 (Q27).
  - 5 bậc, mỗi bậc 4 phẩm. Hệ số phẩm: hạ ×1,00 · trung ×1,15 · thượng ×1,30 · cực ×1,50.
  - Bản mệnh lên phẩm bằng **ôn dưỡng** (tích khi treo máy), không ăn pháp bảo khác (LT42).
  - Bậc 5 đóng, chừa cho Bước 2.
- **Độ tinh 90–100%** (`do_tinh_luat.csv`, Q69):
  - Mỗi món tung độ tinh khi rơi hoặc khi chế.
  - Tỉ lệ ra 100 ("Hoàn Mỹ") là 2%, trần 3% (LT43).
  - Luyện khí sư trùng luyện được (file 18).
  - Áp cho cả trang bị và pháp bảo.
- **Thú truyện** (`pet_story.csv`, Q66, Q76): 10 thú.
  - Thuần phục cần cảnh giới + Thần Thức.
  - Treo ở map cùng hệ thì nhận ×2 kinh nghiệm (`he_so_moi_truong_bp=20000`).
  - Có thanh no: đói chỉ mất phần cộng thêm, không bị phạt.
  - Linh trùng ăn trang bị/pháp khí thừa để tiến hóa.
  - Tọa kỵ chung ở mục 7.2 giữ cho đầu game và sự kiện.
- **Độn quang** từ Nguyên Anh: chỉ cho tốc độ, màu theo phái (Q76).

### v11 bổ sung (12/12 18:08) – Dị bảo (Q87)
- Dòng **"Dị"** hiếm (`server_config.di_bao`, tỉ lệ 0,5%) chỉ ra trên **pháp bảo phụ**, không ra trên bản mệnh.
- Dòng Dị cho chỉ số cao kèm **1 tác dụng phụ cố định**. Ví dụ: tự choáng 1 giây khi chí mạng; bị lộ vị trí trên bản đồ khu vực khi PK; mất 1% máu mỗi lần dùng chiêu.
- Tính vào trần tổng lợi thế vượt cảnh ≤ 20% (Q39).
- **Thú truyện có 1 kỹ năng tiện ích theo hệ** (Q88). Ví dụ: Lôi Oa nuốt 1 đòn lôi mỗi 60 giây; Văn Thú dò linh thảo trên bản đồ; Vụ Thú ẩn thân 3 giây.
- **Lời thoại đồng hành** khí linh và Lôi Oa: `dong_hanh_loi.csv`, mỗi con ≥ 30 câu theo tình huống (Q83). Lôi Oa không nói, chỉ có hành động và tiếng kêu.

### v11 bổ sung (12/12 18:30) – Tọa kỵ cấp, sao, trang bị thú; cải trang và danh hiệu truyện (Q89, Q91)
- **Tọa kỵ** có thêm **cấp** (không vượt cấp chủ) và **sao 0–9** (thay 0–5 ở §7.2).
  - Lên cấp: ăn `ITM_THUCAN_TK`; treo ở map cùng hệ được ×2 kinh nghiệm.
  - Lên sao: nguyên liệu theo loài. Thất bại mất nguyên liệu, **không tụt sao**.
  - Sao 3 mở vệt chân, sao 6 mở hào quang thú, sao 9 mở **hình thái uy**.
- **Hình thái uy:**
  - Vào thành có dòng thông báo, tối đa 1 lần mỗi 30 phút.
  - **Uy áp:** quái thường thấp hơn từ 10 cấp trở lên không chủ động đánh.
  - Lôi thú từ sao 6, kèm danh hiệu Lôi Tiên Điện: lính điện hành lễ, mở khu nội điện có thời trang và nguyên liệu lôi.
- **4 ô trang bị thú:** Yên, Cương, Giáp thú, Linh đang.
  - 5 bậc, từ Kết Đan đến Vấn Đỉnh.
  - Rơi ở map VIP, map Hóa Thần trở lên và boss truyện. Giao dịch được.
- **Trần:** tọa kỵ (sao + trang bị thú) cộng tối đa 5% mỗi chỉ số; tốc chạy tối đa +80% (`server_config.toa_ky`).
- **Cải trang** dùng hệ thời trang có sẵn. Gói `PACK_TRUYEN` gồm các bộ theo phe và chủng tộc; không làm bộ đồ nhân vật chính.
- **Danh hiệu truyện:** `danh_hieu.csv`.
- Danh sách tọa kỵ truyện, bộ cải trang và danh hiệu chốt sau G9.

### v11.1 (12/12 20:30) – Danh sách tọa kỵ, trang bị thú, bộ Cổ tộc, cải trang phe, danh hiệu (Q92)

**Tọa kỵ** (`toa_ky_v11.csv`, 20 con)
- Tọa kỵ cũ và tọa kỵ shop: tối đa 5 sao.
- Tọa kỵ săn được: tối đa 9 sao, mỗi cảnh giới từ Kết Đan có ít nhất 1 con.
  - **Kết Đan:** Huyết Lang (sói), Hắc Giao (đi trên nước), Huyết Vụ.
  - **Nguyên Anh:** Thanh Loan.
  - **Hóa Thần:** Bạch Hổ (map VIP), mây Hồn Phiên.
  - **Anh Biến:** Cửu Đầu Sư Tử, Xạ Thần Xa.
  - **Vấn Đỉnh:** Ngân Giác Lôi Thú (sao 9 kéo Lôi Xa), Thái Cổ Lôi Long, Lôi Oa hóa lớn.
- Phi chu gia tộc hoãn.

**Trang bị thú** (`trang_bi_thu.csv`): 4 ô × 5 bậc.

**Lên sao tọa kỵ** (`toa_ky_sao.csv`)
- Tỉ lệ thành công 100% ở sao 1, giảm dần còn 20% ở sao 9.
- Mỗi lần hỏng +5% may mắn.

**Bộ cải trang Cổ tộc + Tiên** (`co_toc_bo.csv`)
- **Cổ Thần:** HP + Thủ.
- **Cổ Ma:** Công + hút máu.
- **Cổ Yêu:** Né + tốc.
- **Tiên:** linh lực + giảm hồi chiêu.
- Mỗi bộ có 3 sao; sao 3 mở 1 bộc phát.

**Cải trang phe** (`cai_trang_phe.csv`, 11 bộ): chỉ 2 bộ bán ở shop.

**Danh hiệu** (`danh_hieu.csv`, 29 cái): bậc 1–6.
