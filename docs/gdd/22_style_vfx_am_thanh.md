# 22 – Style guide, VFX, âm thanh

> **v9:** luật hiệu ứng top-down (vùng = hình thật, đỏ chỉ dành cho cảnh báo quái, decal đất dưới nhân vật, độ rõ 100/45%, hit-stop, rung màn, kiểu số sát thương) ở file 43; từng chiêu ở `vfx_spec.csv`.
>
> **v8:** luật chi tiết từng loại hình ảnh (kích thước, frame, mẫu chuẩn, PixelLab, tiêu chí đúng/sai) ở `data/art_spec.csv` (file 38). Ảnh đầu tiên được duyệt của mỗi nhóm thành mẫu chuẩn trong `data/art_ref.csv`.
>
> Phụ thuộc: 00, 03, 04, 06. Được dùng bởi: 11, 13.
> Mục tiêu: mọi asset (kể cả sinh bằng PixelLab) trông như cùng một game.

## 1. Phong cách hình ảnh

| Mục | Quy tắc |
| --- | --- |
| Thể loại | Pixel art chibi, tươi sáng, hơi cổ trang Á Đông; bóng tối và quái chỉ "đáng sợ dễ thương", không máu me |
| Góc nhìn | Map top-down 3/4 (mặt đất nghiêng khoảng 30°). Nhân vật, quái, NPC vẽ **nhìn ngang 3/4 hướng phải**, lật cho hướng trái; không có sprite hướng lên, xuống |
| Tỉ lệ nhân vật | Đầu khoảng 1/2,5 chiều cao. Nhân vật cao khoảng 64 px trên khung 96 |
| Viền | 1 px, màu tối của chính vùng đó (không dùng đen tuyệt đối `#000`), trừ viền ngoài cùng của sprite được dùng `#1B1B24` |
| Ánh sáng | Nguồn sáng từ **trên bên trái**. Mặt sáng phía trên trái, bóng phía dưới phải |
| Đổ bóng | Tối đa 3 sắc độ cho một vùng màu (sáng, gốc, tối) + 1 điểm sáng cho kim loại, ngọc |
| Không dùng | Gradient mượt, khử răng cưa (anti-alias) tự động, pixel nửa ô, nhiều tỉ lệ pixel trong cùng màn hình |
| Phóng to | Vẽ ở kích thước gốc, game phóng **số nguyên** (×2, ×3, ×4) theo màn hình, lọc điểm (point filter) |
| Camera | Độ phóng mặc định ×3 trên màn 1920×1080 (thấy khoảng 10 × 5,6 ô); người chơi đổi ×2 / ×3 / ×4 trong cài đặt |

### 1.1 Bảng màu chủ

Bảng 40 màu dùng chung (`palette_master.png` ở gốc bộ tài liệu: 4 hàng đầu = 40 màu chung, hàng 5 = 5 màu UI, hàng 6 = 6 màu môi trường; ô 32 px). Mọi asset chỉ dùng màu trong bảng này; PixelLab sinh xong thì chạy bước **ép bảng màu** (map mỗi pixel sang màu gần nhất trong bảng).

| Nhóm | Mã màu |
| --- | --- |
| Tối, viền | `#1B1B24` `#2B2523` `#3A3A4A` `#4E4A5E` |
| Da | `#F6D3B3` `#E8B28F` `#C98E6B` `#8C5A43` |
| Đất, gỗ | `#A0703C` `#8B5E34` `#6B4423` `#D9B26F` |
| Cỏ, cây | `#9BD45A` `#4CAF50` `#2E7D32` `#6B8E4E` |
| Nước, băng | `#BFE3F2` `#3FA9F5` `#1F6FB2` `#D8DEE6` |
| Lửa | `#FFE08A` `#F28C28` `#F0533A` `#C8372D` |
| Kim, vàng | `#FFF2B3` `#E8C547` `#B8902A` `#5A6B7A` |
| Đá | `#C9C3B8` `#9A948A` `#6E6A63` `#4A4741` |
| Tím, ma | `#D9B8FF` `#B66BFF` `#7A3FBF` `#3F1F66` |
| Trắng, nhấn | `#FFFFFF` `#F2EBD9` `#E6E6E6` `#FF9A2E` |

Màu 5 hệ (dùng cho số bay, VFX, viền icon kỹ năng): Kim `#E8C547`, Mộc `#4CAF50`, Thủy `#3FA9F5`, Hỏa `#F0533A`, Thổ `#A0703C`.

### 1.2 Tileset

> **Bảng màu môi trường (Q106)** = 40 màu §1.1 **cộng 6 màu môi trường:** `#2F4858` (ngói xanh lam tông môn), `#7A2E2E` (cột đỏ sẫm), `#488B8F` (nước ngọc Linh Tuyền), `#2E473B` (thông tối, rêu), `#9AB8CC` (trời xa, sương xanh), `#6B4C9A` (tím khe nứt không gian). Lấy từ bảng màu phim tập 1–24 (G17): 40 màu chung thiếu đúng các màu này, ép vào sẽ mất ngói xanh và cột đỏ của tông môn. Áp cho ảnh mã `TS_`, `BLD_`, `OBJ_`. Nhân vật, quái, icon vẫn chỉ 40 màu.

- Ô 64×64. Mỗi bộ tileset có: nền (4 biến thể mỗi loại để tránh lặp), mép chuyển giữa 2 loại nền (bộ 47 ô autotile), vật cản (cây, đá, tường), vật cản thấp (bụi, hàng rào), nước có animation 4 frame, trang trí nhỏ.
- 4 bộ: `TS_DQ` đồng quê – rừng, `TS_ND` núi đá – hang, `TS_DL` đầm lầy – hoang mạc, `TS_TM` tông môn – thành.
- Mỗi map có thể áp **tint** (lớp màu phủ) và bộ trang trí riêng: ví dụ Mê Vụ Lâm phủ sương trắng 20%, U Minh phủ xanh tím 30%.

### 1.3 Giao diện (UI)

> **Bảng màu UI (Q104)** = 40 màu §1.1 **cộng 5 màu riêng của UI:** `#2E3A36` (nền khung), `#6B5A2A` (nút chính), `#6B2A2A` (nút nguy hiểm), `#2E4A44` (nút phụ), `#5A9A8A` (viền nút phụ). Ảnh có mã bắt đầu `UI_` được ép về bảng 45 màu này. Sprite, icon, tileset, VFX chỉ dùng 40 màu §1.1. Màu khác trong mockup Design chỉ để minh họa; code dùng 45 màu này.

Lấy cảm hứng từ ảnh tham khảo bạn gửi:

| Thành phần | Quy cách |
| --- | --- |
| Nền khung | Xanh xám đá tối `#2E3A36` độ mờ 92%, viền vàng đồng 2 px `#B8902A`, góc bo 6 px, họa tiết mây ở 4 góc |
| Tiêu đề khung | Chữ vàng `#E8C547`, font tiêu đề, gạch chân vàng mảnh |
| Nút chính | Nền vàng đồng tối `#6B5A2A`, viền `#E8C547`, chữ vàng nhạt |
| Nút nguy hiểm | Nền đỏ nâu `#6B2A2A`, viền `#F0533A` |
| Nút phụ | Nền xanh đá `#2E4A44`, viền `#5A9A8A` |
| Nhãn trạng thái | Viên thuốc bo tròn: "An toàn" xanh lá, "Chiến lược" lam, "Mạo hiểm" đỏ (như ảnh thẻ kiếp) |
| Thanh máu | Xanh lá > 50%, vàng 20–50%, đỏ < 20% |
| Icon | Khung vuông 64×64 (hiển thị), icon vẽ 32×32 phóng ×2, viền theo màu phẩm |
| Font tiêu đề | Serif có đủ dấu tiếng Việt (ví dụ Noto Serif) |
| Font nội dung | Sans-serif có đủ dấu tiếng Việt (ví dụ Be Vietnam Pro). Cỡ tối thiểu 24 px ở 1080p |
| Font số bay, tên trên đầu | Font pixel có đủ dấu tiếng Việt. Nếu không tìm được font pixel hỗ trợ đủ dấu, dùng font nội dung có viền đen 2 px |

Kiểm tra mọi font hiển thị đúng các chữ: ă â đ ê ô ơ ư và 5 dấu thanh trên chữ hoa và chữ thường (ví dụ "ĐỘ KIẾP", "Ngũ Hành Viên Mãn").

## 2. VFX

### 2.1 Quy cách

| Mục | Quy tắc |
| --- | --- |
| Kiểu | Sprite sheet pixel, cùng bảng màu; màu chủ đạo theo hệ của nguồn |
| Khung | 64, 96, 128 hoặc 192 px vuông tùy độ lớn |
| Tốc độ | 12–15 fps |
| Lớp vẽ | Hiệu ứng mặt đất dưới nhân vật; hiệu ứng thân trên nhân vật (file 04, mục 10) |
| Hòa trộn | Cộng sáng (additive) cho lửa, sét, ánh sáng; thường cho bụi, đá, nước |
| Rung màn hình | Chỉ chiêu A07, A08, boss, Thiên Kiếp. Biên độ 2–4 px, 0,2 giây. Tắt được trong cài đặt |
| Giảm hiệu ứng | Chế độ "Giảm hiệu ứng" (file 21): chỉ vẽ hiệu ứng của bản thân và đồng đội; người khác chỉ hiện vòng tròn mờ |

### 2.2 Danh sách VFX

| Nhóm | Mã | Mô tả | Khung | Frame |
| --- | --- | --- | --- | --- |
| Kỹ năng | `VFX_SKL_<mã kỹ năng>` | Mô tả ở cột VFX của `skill.csv` (70 kỹ năng, bị động không cần) | Theo tầm | 6–10 |
| Trúng đòn | `VFX_HIT_<HỆ>` (6 loại: 5 hệ + không hệ) | Tia sáng nhỏ màu hệ | 64 | 4 |
| Bạo kích | `VFX_CRIT` | Chớp vàng hình sao | 96 | 5 |
| Lên tầng | `VFX_LEVELUP` | Cột sáng mỏng quanh nhân vật | 96 | 8 |
| Đột phá thành công | `VFX_BREAKTHROUGH` | Cột sáng lớn, vòng ngũ sắc lan ra | 192 | 12 |
| Thiên Kiếp | `VFX_THIENKIEP_TRAN`, `_SET`, `_CANHBAO` | Vòng trận bát quái dưới chân; tia sét; vòng đỏ cảnh báo | 192 / 128 / 96 | 8 / 6 / 4 (lặp) |
| Phá chướng | `VFX_PHACHUONG_OK`, `_FAIL` | Màng sáng vỡ ra / khói xám | 96 | 8 |
| Cường hóa | `VFX_ENHANCE_OK`, `_FAIL`, `_GLOW_8`, `_GLOW_12`, `_GLOW_16` | Búa gõ tia lửa; vũ khí sáng theo mức | 64–96 | 6–8 |
| Hồi máu | `VFX_HEAL` | Hạt xanh bay lên | 64 | 6 |
| Khiên | `VFX_SHIELD_<HỆ>` | Vòng khiên quanh người | 96 | 6 (lặp) |
| Khống chế trên đầu | `VFX_STUN`, `VFX_FREEZE`, `VFX_ROOT` | Sao quay; khối băng; dây leo | 64 / 96 / 64 | 6 (lặp) |
| Trạng thái gây hại | `VFX_BURN`, `VFX_POISON`, `VFX_BLEED` | Lửa nhỏ, bọt tím, giọt đỏ sẫm (giữ nhẹ nhàng) | 64 | 4 (lặp) |
| Cổng map | `VFX_PORTAL` | Xoáy sáng xanh lam | 128 | 8 (lặp) |
| Linh mạch | `VFX_LINHMACH` | Vòng sáng xanh lá trên đất, hạt bay | 128 | 8 (lặp) |
| Truyền Tống | `VFX_TELEPORT_IN`, `_OUT` | Cột sáng xanh | 96 | 8 |
| Đồ rơi | `VFX_DROP_<PHẨM>` | Tia sáng màu phẩm dựng đứng trên đồ (Linh trở lên) | 32×96 | 4 (lặp) |
| Ngũ Hành Trận | `VFX_NGUHANH_TRAN_2…5` | Vòng dưới chân cả đội, càng nhiều hệ càng nhiều màu | 128 | 8 (lặp) |
| Hào quang | `VFX_AURA_<mã>` | Theo danh sách hào quang (file 04, 15) | 96×32 / hạt | 8 |
| Boss | `VFX_BOSS_<mã>_<kỹ năng>` | Theo kỹ năng boss (file 06) | 128–256 | 8–12 |
| Thời tiết | `VFX_RAIN`, `VFX_SNOW`, `VFX_FOG`, `VFX_SAND` | Lớp phủ toàn màn hình | Lặp liền | 8 |

## 2b. Cảm giác đánh (game feel)

Hiệu ứng quyết định cảm giác "đã tay". Mọi thông số dưới đây nằm trong `data/feel.csv` để chỉnh nhanh.

### 2b.1 Khi đòn trúng

| Hiệu ứng | Đòn thường | Bạo kích | Chiêu A07, A08, đòn kết liễu boss |
| --- | --- | --- | --- |
| **Khựng hình** (hit stop, chỉ trên màn hình người đánh) | 40 ms | 90 ms | 150 ms |
| Chớp trắng mục tiêu | 1 frame | 2 frame | 2 frame |
| Mục tiêu nhuộm màu hệ | 80 ms | 120 ms | 150 ms |
| Giật lùi quái (không đổi vị trí thật trên server) | 3 px | 6 px | 10 px |
| Rung màn hình | Không | 2 px, 0,1 giây | 4 px, 0,25 giây |
| Hạt văng | 4 hạt màu hệ | 10 hạt + vòng sáng sao (`VFX_CRIT`) | 16 hạt + sóng xung kích |
| Âm | `SFX_HIT` | `SFX_CRIT` (chát hơn, có tiếng vang) | Tiếng trầm + vỡ |

### 2b.2 Số bay

| Loại | Kiểu | Chuyển động |
| --- | --- | --- |
| Thường | Trắng, cỡ 1,0 | Bay lên 24 px, mờ dần 0,6 giây, lệch ngang ngẫu nhiên ±8 px để không chồng |
| **Bạo kích** | Vàng cam, cỡ 1,6 → thu về 1,2, viền đỏ, có chữ nhỏ "BẠO KÍCH" phía trên | Bật nảy (phóng to rồi thu), rung nhẹ, ở lâu hơn 0,9 giây |
| Khắc hệ | Viền màu hệ người đánh + icon hệ nhỏ bên trái số | Như thường |
| Bị khắc | Xám, cỡ 0,9 | |
| Sát thương theo thời gian | Cỡ 0,8; thiêu cam, độc tím, chảy máu đỏ sẫm | Bay lên chậm |
| Đánh lan, nổ lan | Cỡ 0,8, màu nhạt hơn đòn chính | |
| Nhiều lần đánh liên tiếp (5 × 40%) | Từng số nhỏ, cuối cùng hiện **"Tổng 12,3K"** to | |
| Hồi máu | Xanh lá có dấu "+" | |
| Né, Miễn, Chặn | Chữ trắng nghiêng | |
| Lên cấp, đột phá | Chữ vàng lớn giữa màn hình | |

**Liên kích:** đòn trúng liên tiếp không cách nhau quá 2 giây thì góc phải hiện "×N Liên kích", số càng lớn chữ càng sáng (mốc 10, 30, 50, 100 đổi màu). Chỉ để nhìn, không cộng chỉ số.

### 2b.3 Hiệu ứng trạng thái trên mục tiêu

| Trạng thái | Hình | Âm |
| --- | --- | --- |
| **Đóng băng** | Khối băng trong suốt bọc kín mục tiêu, mục tiêu nhuộm lam và **dừng animation**; hết băng thì băng **vỡ vụn** bắn mảnh (8 frame) | Tiếng băng kết, tiếng vỡ |
| Làm chậm (băng) | Sương lạnh dưới chân, hạt tuyết rơi quanh, animation chậm 30% | |
| **Thiêu đốt** | Ngọn lửa nhỏ nhảy trên thân, nhuộm cam nhấp nháy, khói mỏng | Lách tách |
| **Chết do thiêu** | Mục tiêu **nổ bùng** thành tàn lửa, để lại vết cháy trên đất 3 giây | Tiếng nổ nhỏ |
| **Nổ** (chiêu Hỏa, phù) | Quả cầu lửa nở tròn, sóng xung kích, vết cháy đất, rung màn hình nhỏ | Nổ trầm |
| Trúng độc | Bọt tím xanh sủi quanh, nhuộm tím | Sủi bọt |
| Chảy máu | Giọt đỏ sẫm nhỏ rơi (giữ nhẹ nhàng, không máu me) | |
| Choáng | Sao quay trên đầu | Tiếng "boong" |
| Trói | Dây leo quấn chân, mọc lên trong 3 frame | Tiếng lá xào xạc |
| Phá giáp | Mảnh giáp vỡ bay ra, icon khiên nứt trên đầu | Tiếng kim loại nứt |
| Khiêu khích | Dấu "!" đỏ trên đầu quái | |
| Uy áp | Viền tối màn hình người bị áp, hạt bụi rơi chậm xuống người | Tiếng ù trầm |

### 2b.4 Đánh lan và diện rộng

| Kiểu | Hình |
| --- | --- |
| Diện rộng tròn | Vòng sóng xung kích lan từ tâm ra mép vùng trong 0,2 giây, quái trong vùng chớp cùng lúc |
| Đường thẳng | Vệt năng lượng chạy qua, quái trúng theo thứ tự khoảng cách (cách nhau 30 ms) để thấy "quét qua" |
| Nón | Quạt sáng mở ra theo hướng |
| **Nổ lan** | Khi mục tiêu chết bởi chiêu diện rộng hoặc bạo kích: vụ nổ nhỏ màu hệ bán kính 1 ô (chỉ hình, trừ khi kỹ năng ghi có sát thương lan) |
| Lan xích (dòng Thiên Phạt, kỹ năng GĐ sau) | Tia sét nhảy từ mục tiêu này sang mục tiêu gần nhất, mỗi bước 80 ms |

### 2b.5 Quái chết và đồ rơi

| Đối tượng | Hiệu ứng chết |
| --- | --- |
| Quái thường | Bật lùi nhẹ, nhấp nháy 2 lần, tan thành hạt sáng màu hệ |
| Bị bạo kích kết liễu | Bay lùi xa hơn, xoay nửa vòng rồi tan |
| Tinh anh | Vỡ thành nhiều mảnh sáng, chớp đỏ |
| Thủ lĩnh | Như tinh anh + rung màn hình nhỏ + thông báo |
| Boss | Chậm hình 0,5 giây (slow motion), cột sáng, rung màn hình, mưa đồ rơi |
| Đồ rơi | Nảy lên rồi rơi xuống đất; đồ phẩm Linh trở lên có cột sáng màu phẩm (`VFX_DROP_*`), đồ Tiên có thêm tiếng chuông |

### 2b.6 Giữ hiệu năng

- Số bay tối đa 40 cái cùng lúc trên màn hình; quá thì gộp.
- Hạt tối đa 400 cùng lúc. Chế độ "Giảm hiệu ứng" giảm còn 25%.
- Khựng hình và rung màn hình chỉ áp cho đòn của chính mình; tắt được trong cài đặt.

## 3. Âm thanh

### 3.1 Quy cách

| Mục | Quy tắc |
| --- | --- |
| Định dạng | OGG Vorbis. Nhạc nền 44,1 kHz stereo; tiếng động 44,1 kHz mono |
| Nhạc nền | 1,5–3 phút, có điểm lặp liền (ghi `loop_start`, `loop_end` trong dữ liệu) |
| Phong cách | Nhạc cụ dân tộc Á Đông (sáo trúc, đàn tranh, đàn bầu, trống) pha chiptune nhẹ để hợp pixel |
| Mức âm | Nhạc nền −16 LUFS, tiếng động −12 LUFS, UI −18 LUFS. 4 thanh âm lượng riêng trong cài đặt: tổng, nhạc, tiếng động, UI |
| Giới hạn | Tối đa 24 tiếng động cùng lúc; tiếng của người khác giảm 50% và chỉ nghe trong 10 ô |

### 3.2 Nhạc nền

| Mã | Dùng cho | Không khí |
| --- | --- | --- |
| `BGM_LOGIN` | Đăng nhập, tạo nhân vật | Hùng tráng nhẹ, sáo trúc mở đầu |
| `BGM_THON` | Vương Gia Thôn | Yên bình, đồng quê |
| `BGM_THANH` | Hằng Nhạc Trấn, Lạc Hà Thành | Nhộn nhịp, phố chợ |
| `BGM_KINHDO` | Thiên Đô | Trang nghiêm, cung đình |
| `BGM_TONG_<HỆ>` | 5 tông môn | Mỗi tông một nhạc cụ chủ đạo: Kim sáo, Mộc đàn tranh, Thủy đàn bầu, Hỏa trống, Thổ cồng chiêng |
| `BGM_BAI_<tileset>_<bậc>` | Bãi quái (4 tileset × 3 mức: thấp, trung, cao) | Phiêu lưu, căng dần theo bậc |
| `BGM_VIP_COTHON`, `BGM_VIP_UMINH` | Map VIP | U ám, bí ẩn |
| `BGM_PVP` | Chiến Vực, tông chiến, Luận Kiếm Đài | Gấp, trống dồn |
| `BGM_BOSS` | Boss thế giới, boss phó bản | Cao trào |
| `BGM_THIENKIEP` | Thiên Kiếp | Sấm, dây đàn căng |
| `BGM_DONGPHU` | Động phủ | Thư thái, tiếng suối |
| `BGM_SUKIEN_<mã>` | Mỗi sự kiện mùa | Theo chủ đề (Tết: nhạc xuân; Trung Thu: trống lân) |

### 3.3 Tiếng động

| Nhóm | Mã | Ghi chú |
| --- | --- | --- |
| Kỹ năng | `SFX_<mã kỹ năng>_CAST`, `_HIT` | 2 tiếng mỗi kỹ năng chủ động (cột trong `skill.csv`) |
| Đánh thường | `SFX_ATK_<phái>`, `SFX_HIT_<phái>` | 5 phái |
| Quái | `SFX_MOB_<cỡ>_ATK`, `_HURT`, `_DIE` | Theo cỡ quái (nhỏ, vừa, lớn) và loại (thú, người, ma, đá) |
| Nhân vật | `SFX_HURT_<giới tính>`, `SFX_DIE`, `SFX_FOOTSTEP_<nền>` | Bước chân theo nền: cỏ, đá, cát, nước, tuyết |
| Hệ thống | `SFX_LEVELUP`, `SFX_BREAKTHROUGH_OK`, `_FAIL`, `SFX_ENHANCE_OK`, `_FAIL`, `SFX_DROP_RARE`, `SFX_QUEST_DONE`, `SFX_COIN` | |
| Thiên Kiếp | `SFX_THUNDER_WARN`, `SFX_THUNDER_HIT`, `SFX_CARD_PICK` | |
| UI | `SFX_UI_CLICK`, `_OPEN`, `_CLOSE`, `_ERROR`, `_TAB`, `_NOTIFY` | |
| Môi trường | `AMB_<loại>` | Gió, suối, chim, mưa, dung nham, chợ đông người. Lặp, phát theo map |

## 4. Quy trình làm asset bằng PixelLab

> ⚠ **Đã thay (Q105):** nhân vật, quái, NPC, tọa kỵ làm bằng **ghép xương** (`nhan_vat_ghep_xuong.md`); Gemini vẽ tờ bộ phận tĩnh, icon, UI, tileset; mọi ảnh qua `tools/khoa_style.py` (`art_bible_lop1.md`). Mục này chỉ giữ làm lịch sử, Claude Code **không** làm theo.

1. **Ảnh mẫu phong cách:** dự án đã quy định phong cách và đã có 1 mẫu nhân vật duyệt. Quy định của dự án được ưu tiên hơn mục 1 và 1.1 của file này (file 28 mục 3). Ghi đường dẫn mẫu ở đây: `<đường dẫn mẫu nhân vật trong repo>`. Còn thiếu: 1 quái cỡ vừa, 1 ô cỏ mẫu.
2. Sinh bằng prompt trong `data/asset_list.csv` (file 13), luôn giữ đuôi chung (chỉnh theo quy định phong cách của dự án nếu khác): `1px dark outline, soft shading, limited palette, side view facing right, transparent background, no text` (tile và vật trang trí map dùng `top-down 3/4 view`).
3. Ép bảng màu chủ (mục 1.1), dọn pixel lẻ, kiểm tra viền.
4. Với nhân vật và quái: sinh 1 hướng nhìn ngang (phải), duyệt, rồi sinh animation từ ảnh đã duyệt; bậc trang phục khác dùng inpaint trên ảnh đã duyệt.
5. Đặt tên file đúng mã asset, ví dụ `CHR_KIM_M_T1_idle.png`; sprite sheet xếp ngang theo frame.
6. Ghi trạng thái vào cột `trang_thai` của `asset_list.csv`: `CHUA` → `DANG_LAM` → `DUYET` → `XONG`.

## 5. Tiêu chí hoàn thành

- [x] `palette_master.png` (40 + 5 UI + 6 môi trường); script ép bảng màu `tools/khoa_style.py` (Q103–Q106).
- [ ] Phóng số nguyên, lọc điểm, đổi độ phóng camera.
- [ ] Theme UI theo mục 1.3; font hiển thị đủ dấu tiếng Việt.
- [ ] Toàn bộ VFX ở mục 2.2, chế độ giảm hiệu ứng, tắt rung màn hình.
- [ ] Cảm giác đánh mục 2b: khựng hình, số bay theo loại, liên kích, hiệu ứng trạng thái, đánh lan, quái chết; thông số trong `feel.csv`.
- [ ] Nhạc nền theo map có điểm lặp, tiếng động theo danh sách, 4 thanh âm lượng.

## v11 (12/12/2026) – Màu VFX mới (Q51, Q67, Q76)
- Bảng màu **3 Ý Cảnh + 3 Thuật Đạo** (Q82, sửa sau G7; `VFX_YC_*`, `VFX_TD_*`):

  | Loại | Nhánh | Màu |
  | --- | --- | --- |
  | Ý Cảnh | Sát Lục | #7A0F1A / #1B1B24 |
  | Ý Cảnh | Sinh Tử | #F2F2EE / #8A8A8A |
  | Ý Cảnh | Tuế Nguyệt | #9FB7A0 / #E8DCC0 |
  | Thuật Đạo | Lôi | #6A5ACD / lõi trắng |
  | Thuật Đạo | Huyễn | #C8A2E8 / #C0C0C8 |
  | Thuật Đạo | Hồn | #1B1B24 / #5B3A7A (đốm xanh) |

- Sát Lục dùng đỏ thẫm, **không dùng đỏ cảnh báo #FF3B3B** (LT17).
- **Tiên Lực** (`VFX_SYS_TIENLUC`): lớp phủ lõi trắng, viền #FFF1B8, giữ màu hệ của phái. Làm bằng shader, không thêm frame.
- **Độn quang** (`VFX_DONQUANG_*`): vệt sáng theo màu phái, 4 frame lặp.
