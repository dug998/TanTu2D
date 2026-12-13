# 06 – Map, quái, boss, đồ rơi

> **v9:** sát thương quái thường nhân hệ số theo cảnh giới 0,08–0,20 (`econ_quai_nguy_hiem.csv`) để treo máy không lỗ tiền thuốc; tinh anh ×4, thủ lĩnh ×6 sát thương (`mob_rank.cong_bp`). Mọi chiêu quái/boss có cảnh báo ≥ 500 ms trong `vfx_spec.csv` (file 43).
>
> **v8:** boss 003–008 đã chốt số theo công thức mục 5 và gán map (`boss.csv`). Rương boss **tính theo cảnh giới boss**: dòng `POOL_CHEST_BOSS_*` có `dieu_kien = BOSS=<id>`; Đồng = 1 giờ, Bạc = 2 giờ, Vàng = 4 giờ thu nhập (file 38 mục 5). Mỗi bãi có 1 NPC trạm (`NPC_TRAM_*`).
>
> **v7:** cổng nối map theo `data/map_gate.csv` và file 12 mục 2 (dòng "Cổng:" của từng map bên dưới là bản cũ, khi khác thì theo CSV). Tầng cao và khu quái theo tầng: `data/map_brief.csv`, cột `tang` trong `spawn.csv`. Mọi quái, boss có thẻ tồn tại ở file 35.


> **v6:** số liệu và luật chuẩn nằm trong CSV theo file 32 (`data/map.csv, mob.csv, ai_profile.csv, mob_rank.csv, mob_skill.csv, boss.csv, boss_phase.csv, spawn.csv`). Bảng trong file này để đọc và giải thích; khi khác CSV thì CSV đúng. Luồng xử lý và trường hợp biên: file 33 mục 6.


> Phụ thuộc: 00, 01, 02, 04, 05. Được dùng bởi: 07, 08, 12, 13, 15, 18, 20.
> Dữ liệu: `data/map.csv`, `data/mob.csv`, `data/boss.csv`, `data/spawn.csv`, `data/drop_pool.csv`, `data/drop_map.csv`, `data/material.csv`.
> Tọa độ tính theo ô (tile 64 px), gốc (0,0) ở góc trên trái. Kích thước map ghi rộng × cao.

## 1. Tổng quan

| Loại | Số map | Ghi chú |
| --- | --- | --- |
| Thôn khởi đầu | 1 | |
| Thành / trấn (khu an toàn) | 3 | |
| Tông môn (5 phái) | 5 | |
| Bãi quái | 25 | |
| Map VIP (vé, giới hạn giờ) | 2 | |
| Map PK tự do | 1 | |
| Đấu trường | 1 | |
| Tông chiến | 1 | |
| Instance (bí cảnh, tháp, động phủ, lãnh địa, phó bản) | 5 | |
| Map sự kiện | 1 | |
| **Tổng** | **45** | Mục tiêu ban đầu khoảng 40; phần instance dùng lại tileset nên tốn ít công vẽ |

**4 bộ tileset** (64×64 px):

- `TS_DQ` – Đồng quê – rừng
- `TS_ND` – Núi đá – hang
- `TS_DL` – Đầm lầy – hoang mạc
- `TS_TM` – Tông môn – thành (đá lát)

Mỗi map có thể đổi tông màu (tint) và vật trang trí riêng trên cùng tileset để không bị lặp.

### 1.1 Quy ước chung của mọi map

| Mục | Quy tắc |
| --- | --- |
| Lớp tilemap | `ground` (nền), `deco` (trang trí không chặn), `block` (vật cản chặn đi và chặn đòn tầm xa), `low` (vật cản thấp: chặn đi bộ, phi kiếm bay qua được), `water` (nước: chặn đi bộ, phi kiếm bay qua), `hazard` (ô gây hiệu ứng: độc, dung nham…), `safe` (vùng an toàn) |
| Điểm hồi sinh | Mỗi map 1 điểm. Chết ở map PK/VIP thì hồi sinh ở thành gần nhất |
| Kênh (khu) | Bãi quái **30 khu (khu 1–30)**, mỗi khu 30 người; thành và tông môn 30 khu, 50 người; số khu chỉnh trong `server_config.json` (file 25, mục 3). Tự vào khu ít người nhất, đổi khu bằng nút trên HUD (hồi 10 giây, không đổi khi đang chiến đấu). Khu trống tạm dừng để tiết kiệm server |
| Cổng chuyển map | Ô cổng 2×2 có hiệu ứng xoáy sáng. Đi vào là chuyển, giữ hướng di chuyển |
| Linh mạch | Vòng sáng xanh bán kính 2 ô. Đứng trong: +30% tu vi từ quái và treo; cho phép PK để giành chỗ (kể cả ở map thường); tối đa 5 người cùng hưởng |
| Khu an toàn | Thôn, thành, tông môn, quanh điểm hồi sinh 3 ô, quanh cổng 2 ô |
| Nhạc nền | Mỗi map 1 bản (mã `BGM_<map_id>`, file 22) |

## 2. Danh sách map

| Mã | Tên | Loại | Cảnh giới | Level | Tileset | Kích thước |
| --- | --- | --- | --- | --- | --- | --- |
| `MAP_001` | Vương Gia Thôn | Thôn khởi đầu | Phàm nhân | 0 | `TS_DQ` | 40×30 |
| `MAP_002` | Hằng Nhạc Trấn | Thành / trấn (khu an toàn) | Ngưng Khí | 1–18 | `TS_TM` | 48×36 |
| `MAP_003` | Thiên Phong Kiếm Tông | Tông môn (5 phái) | Ngưng Khí | 1–63 | `TS_TM` | 44×34 |
| `MAP_004` | Hậu Thổ Tông | Tông môn (5 phái) | Ngưng Khí | 1–63 | `TS_TM` | 44×34 |
| `MAP_005` | Xích Viêm Môn | Tông môn (5 phái) | Ngưng Khí | 1–63 | `TS_TM` | 44×34 |
| `MAP_006` | Huyền Băng Cung | Tông môn (5 phái) | Ngưng Khí | 1–63 | `TS_TM` | 44×34 |
| `MAP_007` | Thanh Mộc Cốc | Tông môn (5 phái) | Ngưng Khí | 1–63 | `TS_TM` | 44×34 |
| `MAP_008` | Lạc Hà Thành | Thành / trấn (khu an toàn) | Kết Đan | 19–36 | `TS_TM` | 52×40 |
| `MAP_009` | Thiên Đô | Thành / trấn (khu an toàn) | Hóa Thần | 37–63 | `TS_TM` | 60×44 |
| `MAP_101` | Ngoại Ô Vương Gia | Bãi quái | Phàm nhân | 0 | `TS_DQ` | 40×30 |
| `MAP_102` | Hằng Nhạc Hậu Sơn | Bãi quái | Ngưng Khí | 1–3 | `TS_DQ` | 60×45 |
| `MAP_103` | Mê Vụ Lâm | Bãi quái | Ngưng Khí | 4–6 | `TS_DQ` | 60×45 |
| `MAP_104` | Hắc Phong Cốc | Bãi quái | Ngưng Khí | 7–9 | `TS_ND` | 60×45 |
| `MAP_201` | Quyết Minh Cốc | Bãi quái | Trúc Cơ | 10–12 | `TS_ND` | 60×45 |
| `MAP_202` | Thiên Thủy Cương | Bãi quái | Trúc Cơ | 13–14 | `TS_ND` | 60×45 |
| `MAP_203` | Đằng Gia Hoang Nguyên | Bãi quái | Trúc Cơ | 15–16 | `TS_DL` | 60×45 |
| `MAP_204` | Thi Âm Lĩnh | Bãi quái | Trúc Cơ | 17–18 | `TS_DL` | 60×45 |
| `MAP_301` | Vạn Độc Đầm | Bãi quái | Kết Đan | 19–21 | `TS_DL` | 64×48 |
| `MAP_302` | Thiên Xà Cốc | Bãi quái | Kết Đan | 22–23 | `TS_ND` | 64×48 |
| `MAP_303` | Lưu Hỏa Nguyên | Bãi quái | Kết Đan | 24–25 | `TS_ND` | 64×48 |
| `MAP_304` | Tu Ma Ngoại Hải | Bãi quái | Kết Đan | 26–27 | `TS_DQ` | 64×48 |
| `MAP_401` | Hàn Băng Nguyên | Bãi quái | Nguyên Anh | 28–30 | `TS_ND` | 64×48 |
| `MAP_402` | U Lâm Cổ Mộ | Bãi quái | Nguyên Anh | 31–32 | `TS_DQ` | 64×48 |
| `MAP_403` | Lôi Minh Sơn | Bãi quái | Nguyên Anh | 33–34 | `TS_ND` | 64×48 |
| `MAP_404` | Thiên Trì Cảnh | Bãi quái | Nguyên Anh | 35–36 | `TS_DQ` | 64×48 |
| `MAP_501` | Tử Vụ Sâm Lâm | Bãi quái | Hóa Thần | 37–39 | `TS_DQ` | 68×50 |
| `MAP_502` | Toái Tinh Hạp | Bãi quái | Hóa Thần | 40–42 | `TS_ND` | 68×50 |
| `MAP_503` | Viêm Ma Hỏa Vực | Bãi quái | Hóa Thần | 43–45 | `TS_DL` | 68×50 |
| `MAP_601` | Thiên Thạch Hải | Bãi quái | Anh Biến | 46–48 | `TS_DL` | 68×50 |
| `MAP_602` | Cửu U Hàn Uyên | Bãi quái | Anh Biến | 49–51 | `TS_ND` | 68×50 |
| `MAP_603` | Cổ Thần Phế Tích | Bãi quái | Anh Biến | 52–54 | `TS_TM` | 68×50 |
| `MAP_701` | Vân Đỉnh Thiên Lộ | Bãi quái | Vấn Đỉnh | 55–57 | `TS_ND` | 68×50 |
| `MAP_702` | Hư Không Liệt Cốc | Bãi quái | Vấn Đỉnh | 58–60 | `TS_ND` | 68×50 |
| `MAP_703` | Thái Cổ Chiến Trường | Bãi quái | Vấn Đỉnh | 61–63 | `TS_DL` | 68×50 |
| `MAP_V01` | Cổ Thôn Hoang Phế | Map VIP (vé, giới hạn giờ) | Trúc Cơ | 10–36 (chia 3 tầng) | `TS_DQ` | 50×50 |
| `MAP_V02` | U Minh Quỷ Vực | Map VIP (vé, giới hạn giờ) | Hóa Thần | 37–63 (chia 3 tầng) | `TS_DL` | 56×56 |
| `MAP_801` | Huyết Hoang Chiến Vực | Map PK tự do | Hóa Thần | 37–63 | `TS_DL` | 72×54 |
| `MAP_901` | Luận Kiếm Đài | Đấu trường | Trúc Cơ | 10–63 | `TS_TM` | 20×20 |
| `MAP_902` | Ngũ Hành Chiến Trường | Tông chiến | Nguyên Anh | 28–63 | `TS_TM` | 80×60 |
| `MAP_903` | Bí Cảnh Linh Huyệt | Instance (bí cảnh, tháp, động phủ, lãnh địa, phó bản) | Ngưng Khí | 7–63 | `TS_ND` | 40×40 |
| `MAP_904` | Thông Thiên Tháp | Instance (bí cảnh, tháp, động phủ, lãnh địa, phó bản) | Trúc Cơ | 14–63 | `TS_TM` | 20×20 |
| `MAP_905` | Động Phủ | Instance (bí cảnh, tháp, động phủ, lãnh địa, phó bản) | Kết Đan | 19–63 | `TS_DQ` | 24×20 |
| `MAP_906` | Gia Tộc Lãnh Địa | Instance (bí cảnh, tháp, động phủ, lãnh địa, phó bản) | Kết Đan | 19–63 | `TS_TM` | 40×30 |
| `MAP_907` | Ngũ Hành Huyễn Cảnh | Instance (bí cảnh, tháp, động phủ, lãnh địa, phó bản) | Kết Đan | 19–63 | `TS_TM` | 48×48 |
| `MAP_908` | Map sự kiện | Map sự kiện | Ngưng Khí | 1–63 | `TS_DQ` | 48×36 |

## 3. Bố cục từng map

### `MAP_001` Vương Gia Thôn

- **Bố cục:** Thôn nhỏ ven suối. Giữa thôn là giếng (20,15) làm điểm hồi sinh. Nhà trưởng thôn phía bắc, ruộng phía đông, suối chảy từ bắc xuống nam ở cột 30.
- **Cổng:** Đông (39,15) → MAP_101; Nam (20,29) → MAP_002 (mở khi vào tông)

### `MAP_002` Hằng Nhạc Trấn

- **Bố cục:** Trấn chính cho Ngưng Khí và Trúc Cơ. Quảng trường giữa (24,18) có Truyền Tống Trận. Phố chợ phía tây, khu tông môn tuyển đệ tử phía bắc, cổng ra bãi quái phía đông và nam.
- **Cổng:** Bắc (24,0) → 5 tông môn qua Truyền Tống; Đông (47,18) → MAP_102; Nam (24,35) → MAP_201; Tây (0,18) → MAP_001

### `MAP_003` Thiên Phong Kiếm Tông

- **Bố cục:** Tông Kim trên đỉnh núi gió. Kiếm Bình (luyện kiếm) giữa sân (22,17), Tàng Kinh Các phía bắc, Đan Phòng phía tây, Nhiệm Vụ Đường phía đông. Cờ trắng vàng, tượng kiếm khổng lồ giữa sân.
- **Cổng:** Nam (22,33) → Truyền Tống về MAP_002/MAP_008/MAP_009

### `MAP_004` Hậu Thổ Tông

- **Bố cục:** Tông Thổ xây trong lòng núi đá. Sân đá lớn (22,17) có tượng rùa đá, cột đá khắc văn. Bố cục chức năng giống MAP_003.
- **Cổng:** Nam (22,33) → Truyền Tống

### `MAP_005` Xích Viêm Môn

- **Bố cục:** Tông Hỏa cạnh miệng núi lửa đã ngủ. Lò luyện đan lớn giữa sân (22,17) luôn cháy, dung nham chảy thành rãnh ở mép phía bắc (không đi vào được).
- **Cổng:** Nam (22,33) → Truyền Tống

### `MAP_006` Huyền Băng Cung

- **Bố cục:** Tông Thủy trên hồ băng. Cung điện băng phía bắc, mặt hồ đóng băng giữa (22,17) đi lại được, tuyết rơi nhẹ quanh năm.
- **Cổng:** Nam (22,33) → Truyền Tống

### `MAP_007` Thanh Mộc Cốc

- **Bố cục:** Tông Mộc trong thung lũng cây cổ thụ. Cây Linh Mộc khổng lồ giữa cốc (22,17), nhà gỗ trên rễ cây, vườn dược thảo phía tây.
- **Cổng:** Nam (22,33) → Truyền Tống

### `MAP_008` Lạc Hà Thành

- **Bố cục:** Thành lớn cho Kết Đan và Nguyên Anh. Thành có tường bao, 4 cổng. Giữa thành là Truyền Tống Trận (26,20). Phía bắc là Gia Tộc Điện (đăng ký gia tộc), phía tây là chợ, phía đông là Luận Kiếm Đài.
- **Cổng:** 4 cổng → MAP_301, MAP_401, MAP_302, MAP_402

### `MAP_009` Thiên Đô

- **Bố cục:** Kinh đô Vân Châu Quốc. Hoàng cung phía bắc (NPC triều đình, tọa trấn quốc gia), Vạn Bảo Lâu chính giữa (30,22), Thiên Cơ Các (sự kiện) phía đông, cổng ra Chiến Vực phía tây.
- **Cổng:** Tây (0,22) → MAP_801; Bắc, Đông, Nam → bãi Hóa Thần trở lên

### `MAP_101` Ngoại Ô Vương Gia

- **Bố cục:** Đồng cỏ và bìa rừng thưa ngay đông thôn. 2 khu quái nhỏ, không có linh mạch.
- **Cổng:** Tây → MAP_001
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (10,9) | 6 | MOB_001 Thỏ hoang | 12 | 8 giây |
| Khu B | (29,9) | 6 | MOB_002 Sói xám con | 12 | 8 giây |
- **Nguyên liệu đặc trưng:** `MAT_001` Cỏ Thỏ Tai

### `MAP_102` Hằng Nhạc Hậu Sơn

- **Bố cục:** Đồi thấp có rừng trúc. 3 khu quái nối bằng đường mòn hình chữ S. Linh mạch ở (45,10).
- **Cổng:** Tây → MAP_002; Đông → MAP_103
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (15,14) | 6 | MOB_003 Linh Hầu | 12 | 8 giây |
| Khu B | (43,14) | 6 | MOB_004 Thanh Xà | 12 | 8 giây |
| Khu C | (17,34) | 6 | MOB_003 Linh Hầu | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_002` Lá Trúc Linh

### `MAP_103` Mê Vụ Lâm

- **Bố cục:** Rừng sương mù, tầm nhìn bị giảm (lớp sương phủ mép màn hình). 4 khu quái quanh một hồ nhỏ giữa rừng. Linh mạch ở (30,22) cạnh hồ.
- **Cổng:** Tây → MAP_102; Bắc → MAP_104
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (15,14) | 6 | MOB_005 Mộc Tinh | 12 | 8 giây |
| Khu B | (43,14) | 6 | MOB_006 Vụ Phong | 12 | 8 giây |
| Khu C | (17,34) | 6 | MOB_005 Mộc Tinh | 12 | 8 giây |
| Khu D | (43,32) | 6 | MOB_006 Vụ Phong | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_003` Ngưng Lộ Thảo

### `MAP_104` Hắc Phong Cốc

- **Bố cục:** Hẻm núi gió đen, đường đi hẹp chạy dọc. 3 khu quái ở 3 bậc đá. Linh mạch ở đỉnh hẻm (30,5).
- **Cổng:** Nam → MAP_103; Đông → MAP_201
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (15,14) | 6 | MOB_007 Phong Lang | 12 | 8 giây |
| Khu B | (43,14) | 6 | MOB_008 Thạch Quỷ | 12 | 8 giây |
| Khu C | (17,34) | 6 | MOB_007 Phong Lang | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_004` Hắc Phong Thạch

### `MAP_201` Quyết Minh Cốc

- **Bố cục:** Vách núi cao có nhiều bậc, cầu treo nối 2 bên (ô cầu: phi kiếm bay qua được). 4 khu quái. Linh mạch (50,8).
- **Cổng:** Bắc → MAP_002; Đông → MAP_202
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (15,14) | 6 | MOB_009 U Hồn | 12 | 8 giây |
| Khu B | (43,14) | 6 | MOB_010 Cốt Ưng | 12 | 8 giây |
| Khu C | (17,34) | 6 | MOB_009 U Hồn | 12 | 8 giây |
| Khu D | (43,32) | 6 | MOB_010 Cốt Ưng | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_005` U Hồn Châu

### `MAP_202` Thiên Thủy Cương

- **Bố cục:** Đồi đá xanh lô nhô, có hang nhỏ giữa map (hang là khu quái tinh anh). Linh mạch (12,35).
- **Cổng:** Tây → MAP_201; Nam → MAP_203
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (15,14) | 6 | MOB_011 Thanh Thạch Hầu | 12 | 8 giây |
| Khu B | (43,14) | 6 | MOB_012 Nham Thử | 12 | 8 giây |
| Khu C | (17,34) | 6 | MOB_011 Thanh Thạch Hầu | 12 | 8 giây |
| Khu D | (43,32) | 6 | MOB_012 Nham Thử | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_006` Thanh Thạch Tủy

### `MAP_203` Đằng Gia Hoang Nguyên

- **Bố cục:** Hoang mạc đá đỏ, cát bay. 4 khu quái rộng, ít vật cản (dễ treo đông người). Linh mạch (30,30). Rơi trứng linh thú.
- **Cổng:** Bắc → MAP_202; Đông → MAP_204
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (15,14) | 6 | MOB_013 Huyết Nha Ngưu | 12 | 8 giây |
| Khu B | (43,14) | 6 | MOB_014 Sa Mạc Yêu | 12 | 8 giây |
| Khu C | (17,34) | 6 | MOB_013 Huyết Nha Ngưu | 12 | 8 giây |
| Khu D | (43,32) | 6 | MOB_014 Sa Mạc Yêu | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_007` Huyết Nha Giác

### `MAP_204` Thi Âm Lĩnh

- **Bố cục:** Rừng cây chết khô trên đồi, xương thú rải rác. 3 khu quái. Linh mạch (48,40). Rơi trứng linh thú.
- **Cổng:** Tây → MAP_203; Bắc → MAP_008 (qua đèo)
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (15,14) | 6 | MOB_015 Khô Lâu Binh | 12 | 8 giây |
| Khu B | (43,14) | 6 | MOB_016 Thi Nha | 12 | 8 giây |
| Khu C | (17,34) | 6 | MOB_015 Khô Lâu Binh | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_008` Khô Mộc Tâm

### `MAP_301` Vạn Độc Đầm

- **Bố cục:** Đầm lầy độc, ô nước độc gây −1% HP mỗi giây (đánh dấu trong tilemap). 4 khu quái trên các gò đất. Linh mạch (32,24) giữa đầm, phải đi qua cầu gỗ.
- **Cổng:** Tây → MAP_008; Đông → MAP_302
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (16,14) | 6 | MOB_017 Độc Giải | 12 | 8 giây |
| Khu B | (46,14) | 6 | MOB_018 Yêu Xà | 12 | 8 giây |
| Khu C | (18,36) | 6 | MOB_017 Độc Giải | 12 | 8 giây |
| Khu D | (46,35) | 6 | MOB_018 Yêu Xà | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_009` Độc Giải Xác

### `MAP_302` Thiên Xà Cốc

- **Bố cục:** Thung lũng có những tảng đá hình rắn cuộn. 4 khu quái. Linh mạch (10,10).
- **Cổng:** Tây → MAP_301; Nam → MAP_303
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (16,14) | 6 | MOB_019 Xà Nhân | 12 | 8 giây |
| Khu B | (46,14) | 6 | MOB_020 Thạch Mãng | 12 | 8 giây |
| Khu C | (18,36) | 6 | MOB_019 Xà Nhân | 12 | 8 giây |
| Khu D | (46,35) | 6 | MOB_020 Thạch Mãng | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_010` Xà Lân

### `MAP_303` Lưu Hỏa Nguyên

- **Bố cục:** Đồng bằng có khe dung nham nguội, khói bốc lên. 4 khu quái. Linh mạch (54,20).
- **Cổng:** Bắc → MAP_302; Đông → MAP_304
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (16,14) | 6 | MOB_021 Hỏa Linh | 12 | 8 giây |
| Khu B | (46,14) | 6 | MOB_022 Nham Tương Thú | 12 | 8 giây |
| Khu C | (18,36) | 6 | MOB_021 Hỏa Linh | 12 | 8 giây |
| Khu D | (46,35) | 6 | MOB_022 Nham Tương Thú | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_011` Hỏa Linh Tinh

### `MAP_304` Tu Ma Ngoại Hải

- **Bố cục:** Hồ lớn có đảo giữa (đảo là khu tinh anh, đi bằng thuyền NPC hoặc phi kiếm). 4 khu quái ven hồ. Linh mạch trên đảo (32,24).
- **Cổng:** Tây → MAP_303; Bắc → MAP_401
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (16,14) | 6 | MOB_023 Thủy Quái | 12 | 8 giây |
| Khu B | (46,14) | 6 | MOB_024 Long Quy | 12 | 8 giây |
| Khu C | (18,36) | 6 | MOB_023 Thủy Quái | 12 | 8 giây |
| Khu D | (46,35) | 6 | MOB_024 Long Quy | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_012` Long Quy Giáp

### `MAP_401` Hàn Băng Nguyên

- **Bố cục:** Đồng tuyết, gió tuyết từng đợt giảm tầm nhìn. 4 khu quái. Linh mạch (16,40).
- **Cổng:** Nam → MAP_008; Đông → MAP_402
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (16,14) | 6 | MOB_025 Tuyết Lang | 12 | 8 giây |
| Khu B | (46,14) | 6 | MOB_026 Băng Tinh Nhân | 12 | 8 giây |
| Khu C | (18,36) | 6 | MOB_025 Tuyết Lang | 12 | 8 giây |
| Khu D | (46,35) | 6 | MOB_026 Băng Tinh Nhân | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_013` Tuyết Lang Nha

### `MAP_402` U Lâm Cổ Mộ

- **Bố cục:** Rừng tối có khu lăng mộ cổ giữa map (lối vào mộ là khu tinh anh). 4 khu quái. Linh mạch (50,12).
- **Cổng:** Tây → MAP_401; Nam → MAP_403
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (16,14) | 6 | MOB_027 Cổ Mộ Thi | 12 | 8 giây |
| Khu B | (46,14) | 6 | MOB_028 U Linh Hồ | 12 | 8 giây |
| Khu C | (18,36) | 6 | MOB_027 Cổ Mộ Thi | 12 | 8 giây |
| Khu D | (46,35) | 6 | MOB_028 U Linh Hồ | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_014` Cổ Mộ Hương

### `MAP_403` Lôi Minh Sơn

- **Bố cục:** Núi có sét đánh ngẫu nhiên (vòng cảnh báo 1,5 giây, trúng mất 5% HP). 4 khu quái. Linh mạch (32,6) trên đỉnh.
- **Cổng:** Bắc → MAP_402; Đông → MAP_404
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (16,14) | 6 | MOB_029 Lôi Ưng | 12 | 8 giây |
| Khu B | (46,14) | 6 | MOB_030 Lôi Thú | 12 | 8 giây |
| Khu C | (18,36) | 6 | MOB_029 Lôi Ưng | 12 | 8 giây |
| Khu D | (46,35) | 6 | MOB_030 Lôi Thú | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_015` Lôi Ưng Vũ

### `MAP_404` Thiên Trì Cảnh

- **Bố cục:** Cao nguyên có nhiều hồ nhỏ trong vắt, mây thấp. 4 khu quái. Linh mạch (40,30).
- **Cổng:** Tây → MAP_403; Bắc → MAP_009
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (16,14) | 6 | MOB_031 Vân Hạc | 12 | 8 giây |
| Khu B | (46,14) | 6 | MOB_032 Thiên Trì Ngư Yêu | 12 | 8 giây |
| Khu C | (18,36) | 6 | MOB_031 Vân Hạc | 12 | 8 giây |
| Khu D | (46,35) | 6 | MOB_032 Thiên Trì Ngư Yêu | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_016` Thiên Trì Thủy

### `MAP_501` Tử Vụ Sâm Lâm

- **Bố cục:** Rừng sương tím, cây phát sáng. 4 khu quái. Linh mạch (34,25).
- **Cổng:** Nam → MAP_009; Đông → MAP_502
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (17,15) | 6 | MOB_033 Tử Vụ Hồ Ly | 12 | 8 giây |
| Khu B | (49,15) | 6 | MOB_034 Huỳnh Quang Thụ Yêu | 12 | 8 giây |
| Khu C | (19,38) | 6 | MOB_033 Tử Vụ Hồ Ly | 12 | 8 giây |
| Khu D | (49,36) | 6 | MOB_034 Huỳnh Quang Thụ Yêu | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_017` Tử Vụ Hoa

### `MAP_502` Toái Tinh Hạp

- **Bố cục:** Hẻm núi rải đầy mảnh tinh thể tím (vật cản phát sáng). 4 khu quái. Linh mạch (60,8).
- **Cổng:** Tây → MAP_501; Nam → MAP_503
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (17,15) | 6 | MOB_035 Tinh Thể Ma Tượng | 12 | 8 giây |
| Khu B | (49,15) | 6 | MOB_036 Toái Tinh Bức | 12 | 8 giây |
| Khu C | (19,38) | 6 | MOB_035 Tinh Thể Ma Tượng | 12 | 8 giây |
| Khu D | (49,36) | 6 | MOB_036 Toái Tinh Bức | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_018` Toái Tinh Sa

### `MAP_503` Viêm Ma Hỏa Vực

- **Bố cục:** Vùng đất cháy, cột lửa phun định kỳ (vòng cảnh báo). 4 khu quái. Linh mạch (10,40).
- **Cổng:** Bắc → MAP_502; Tây → MAP_009
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (17,15) | 6 | MOB_037 Viêm Ma | 12 | 8 giây |
| Khu B | (49,15) | 6 | MOB_038 Hỏa Phượng Non | 12 | 8 giây |
| Khu C | (19,38) | 6 | MOB_037 Viêm Ma | 12 | 8 giây |
| Khu D | (49,36) | 6 | MOB_038 Hỏa Phượng Non | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_019` Viêm Ma Giác

### `MAP_601` Thiên Thạch Hải

- **Bố cục:** Bãi thiên thạch giữa biển cát đen. 4 khu quái. Linh mạch (34,10).
- **Cổng:** Nam → MAP_009; Đông → MAP_602
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (17,15) | 6 | MOB_039 Thiên Thạch Cự Nhân | 12 | 8 giây |
| Khu B | (49,15) | 6 | MOB_040 Hắc Sa Trùng | 12 | 8 giây |
| Khu C | (19,38) | 6 | MOB_039 Thiên Thạch Cự Nhân | 12 | 8 giây |
| Khu D | (49,36) | 6 | MOB_040 Hắc Sa Trùng | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_020` Thiên Thạch Tinh

### `MAP_602` Cửu U Hàn Uyên

- **Bố cục:** Vực băng sâu, nhiều tầng bậc xuống dần. 4 khu quái. Linh mạch ở đáy vực (34,46).
- **Cổng:** Tây → MAP_601; Bắc → MAP_603
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (17,15) | 6 | MOB_041 Hàn Uyên Ma Long Non | 12 | 8 giây |
| Khu B | (49,15) | 6 | MOB_042 Cửu U Băng Hồn | 12 | 8 giây |
| Khu C | (19,38) | 6 | MOB_041 Hàn Uyên Ma Long Non | 12 | 8 giây |
| Khu D | (49,36) | 6 | MOB_042 Cửu U Băng Hồn | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_021` Hàn Uyên Băng Tủy

### `MAP_603` Cổ Thần Phế Tích

- **Bố cục:** Phế tích đền thờ cổ khổng lồ, tượng đổ nát. 4 khu quái. Linh mạch (34,25) giữa điện chính.
- **Cổng:** Nam → MAP_602; Đông → MAP_701
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (17,15) | 6 | MOB_043 Cổ Thần Vệ | 12 | 8 giây |
| Khu B | (49,15) | 6 | MOB_044 Phế Tích Ma Linh | 12 | 8 giây |
| Khu C | (19,38) | 6 | MOB_043 Cổ Thần Vệ | 12 | 8 giây |
| Khu D | (49,36) | 6 | MOB_044 Phế Tích Ma Linh | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_022` Cổ Thần Văn Thạch

### `MAP_701` Vân Đỉnh Thiên Lộ

- **Bố cục:** Đường mây trên đỉnh núi cao nhất, các đảo đá nổi nối bằng cầu mây (phi kiếm bay qua được). 4 khu quái. Linh mạch (10,10).
- **Cổng:** Tây → MAP_603; Đông → MAP_702
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (17,15) | 6 | MOB_045 Vân Đỉnh Kim Bằng | 12 | 8 giây |
| Khu B | (49,15) | 6 | MOB_046 Thiên Lộ Thủ Vệ | 12 | 8 giây |
| Khu C | (19,38) | 6 | MOB_045 Vân Đỉnh Kim Bằng | 12 | 8 giây |
| Khu D | (49,36) | 6 | MOB_046 Thiên Lộ Thủ Vệ | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_023` Kim Bằng Vũ

### `MAP_702` Hư Không Liệt Cốc

- **Bố cục:** Thung lũng nứt toác, khe nứt lộ ra bầu trời sao. 4 khu quái. Linh mạch (58,40).
- **Cổng:** Tây → MAP_701; Nam → MAP_703
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (17,15) | 6 | MOB_047 Hư Không Ảnh Ma | 12 | 8 giây |
| Khu B | (49,15) | 6 | MOB_048 Liệt Cốc Cự Thú | 12 | 8 giây |
| Khu C | (19,38) | 6 | MOB_047 Hư Không Ảnh Ma | 12 | 8 giây |
| Khu D | (49,36) | 6 | MOB_048 Liệt Cốc Cự Thú | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_024` Hư Không Tinh Trần

### `MAP_703` Thái Cổ Chiến Trường

- **Bố cục:** Chiến trường cổ đầy vũ khí cắm đất, xương khổng lồ. 4 khu quái. Linh mạch (34,25). Nơi Thiên Khiển giáng xuống (sự kiện Chủ nhật).
- **Cổng:** Bắc → MAP_702; Tây → MAP_009
- **Khu quái:**

| Khu | Tâm | Bán kính (ô) | Quái | Số con | Hồi sinh |
| --- | --- | --- | --- | --- | --- |
| Khu A | (17,15) | 6 | MOB_049 Thái Cổ Chiến Hồn | 12 | 8 giây |
| Khu B | (49,15) | 6 | MOB_050 Cự Cốt Ma | 12 | 8 giây |
| Khu C | (19,38) | 6 | MOB_049 Thái Cổ Chiến Hồn | 12 | 8 giây |
| Khu D | (49,36) | 6 | MOB_050 Cự Cốt Ma | 12 | 8 giây |

- **Tinh anh:** 3 con (1 mỗi loại quái + 1 ngẫu nhiên), xuất hiện ngẫu nhiên trong các khu, hồi 30 phút. HP ×8, Công ×1,5, to hơn 1,3 lần, viền đỏ.
- **Thủ lĩnh bãi:** 1 con ở khu cuối, hồi 2 giờ, HP ×40, Công ×2, to hơn 1,6 lần, có 1 kỹ năng vùng. Báo cả map khi xuất hiện.
- **Nguyên liệu đặc trưng:** `MAT_025` Thái Cổ Cốt

### `MAP_V01` Cổ Thôn Hoang Phế

- **Bố cục:** Thôn cổ bị bỏ hoang, nhà đổ, giếng cạn, sương xám (giống Làng cổ NSO). Vào bằng vé, mỗi lượt 60 phút. Quái tự đổi cấp theo tầng vé (Trúc Cơ, Kết Đan, Nguyên Anh). Rơi nhiều đá, Tinh Luyện Thạch, mảnh tàn quyển.
- **Cổng:** Lối ra bất kỳ lúc nào ở (25,49) → về thành

### `MAP_V02` U Minh Quỷ Vực

- **Bố cục:** Vùng đất ma quỷ (giống NSO): đất đen, lửa xanh ma trơi, cây khô hình người. Vào bằng vé, mỗi lượt 60 phút, **cho phép PK**. Quái đổi cấp theo tầng vé (Hóa Thần, Anh Biến, Vấn Đỉnh). Rơi cực phẩm linh thạch, đồ Bảo, Tinh Luyện Thạch.
- **Cổng:** Lối ra (28,55)

### `MAP_801` Huyết Hoang Chiến Vực

- **Bố cục:** Chiến trường biên giới, PK tự do không bị phạt điểm PK. Quái đông và giàu (rơi gấp 1,5 lần bãi cùng cấp). 3 cứ điểm có thể chiếm (cờ) cho gia tộc: chiếm được thì cả gia tộc +10% tu vi ở map này.
- **Cổng:** Đông → MAP_009

### `MAP_901` Luận Kiếm Đài

- **Bố cục:** Đài đá tròn bán kính 8 ô, khán đài xung quanh. Instance 1 đấu 1.
- **Cổng:** —

### `MAP_902` Ngũ Hành Chiến Trường

- **Bố cục:** Map tông chiến: 5 doanh trại 5 tông ở 5 góc hình ngôi sao, 1 cờ trung tâm (40,30), 5 cờ phụ. Chi tiết luật ở file 08.
- **Cổng:** —

### `MAP_903` Bí Cảnh Linh Huyệt

- **Bố cục:** Hang động linh khí cho tổ đội 5 người, 30 phút. 3 phòng quái nối tiếp và 1 phòng boss. Tự đổi bộ quái và màu theo bậc cảnh giới đội trưởng.
- **Cổng:** —

### `MAP_904` Thông Thiên Tháp

- **Bố cục:** Mỗi tầng một phòng vuông, đánh hết quái thì mở cầu thang. 100 tầng.
- **Cổng:** —

### `MAP_905` Động Phủ

- **Bố cục:** Động phủ cá nhân: linh điền 6 ô, lò đan, Tụ Linh Trận giữa (12,10), ổ ấp trứng. Chi tiết file 18.
- **Cổng:** —

### `MAP_906` Gia Tộc Lãnh Địa

- **Bố cục:** Sân gia tộc: đại sảnh, cây gia tộc (nâng cấp), sân tập, kho. Chi tiết file 09.
- **Cổng:** —

### `MAP_907` Ngũ Hành Huyễn Cảnh

- **Bố cục:** Phó bản tổ đội 5 người, 5 phòng theo 5 hệ, boss cuối Ngũ Hành Yêu Tướng. Đội càng đủ hệ càng dễ (xem buff Ngũ Hành Trận, file 19).
- **Cổng:** —

### `MAP_908` Map sự kiện

- **Bố cục:** Một map dùng chung cho mọi sự kiện mùa, thay tileset trang trí theo sự kiện (file 15).
- **Cổng:** —

## 4. Quái thường

Chỉ số quái tính bằng công thức để luôn khớp với nhân vật cùng level (file 01):

```
Công_người_chuẩn(L) = ATK_base(L) × 2,6
HP_quái  = 3 × Công_người_chuẩn × 1,3 × (1 − giảm_thủ_quái)   → người chơi chuẩn hạ trong khoảng 3 đòn
Công_quái = 3% × HP_người_chuẩn / (1 − giảm_thủ_người)          → mỗi đòn mất khoảng 3% HP
Thủ_quái = DEF_base(L)
Tu vi mỗi con = 50% × Tu_vi_GQĐ(cảnh giới) / 360 × (1 + 4% × tầng trong cảnh giới)
Linh thạch trung bình = 40% × LT_GQĐ(cảnh giới) / 360
```

360 là số con người chơi chuẩn hạ được trong 1 giờ quy đổi (1 con mỗi 10 giây, đã tính thời gian di chuyển). Treo quái đóng góp 50% tu vi, đúng mục tiêu ở file 00.

Chênh level làm giảm tu vi: quái thấp hơn người chơi từ 3 tầng trở lên thì mỗi tầng chênh thêm giảm 20%, thấp hơn 8 tầng thì 0. Quái cao hơn người chơi không cho thêm tu vi.

| Mã | Tên | Map | Level | Hệ | Hành vi | HP | Công | Thủ | Tu vi | LT TB | Đá rơi | Ngoại hình |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `MOB_001` | Thỏ hoang | `MAP_101` | 0 | Không | Bị động | 196 | 16 | 10 | 1 | 1 | Cấp 1 | Thỏ nâu tai dài, nhảy lóc cóc |
| `MOB_002` | Sói xám con | `MAP_101` | 0 | Không | Chủ động | 196 | 16 | 10 | 1 | 1 | Cấp 1 | Sói nhỏ lông xám, đuôi cụp |
| `MOB_003` | Linh Hầu | `MAP_102` | 2 | Mộc | Chủ động | 323 | 27 | 16 | 3 | 1 | Cấp 1 | Khỉ lông vàng cầm cành trúc |
| `MOB_004` | Thanh Xà | `MAP_102` | 2 | Mộc | Bị động | 323 | 27 | 16 | 3 | 1 | Cấp 1 | Rắn xanh lá dài khoảng 1 ô |
| `MOB_005` | Mộc Tinh | `MAP_103` | 5 | Mộc | Bị động | 554 | 48 | 28 | 3 | 1 | Cấp 1 | Gốc cây nhỏ biết đi, mắt vàng |
| `MOB_006` | Vụ Phong | `MAP_103` | 5 | Kim | Chủ động | 554 | 48 | 28 | 3 | 1 | Cấp 1 | Ong độc to bằng nắm tay, cánh mờ sương |
| `MOB_007` | Phong Lang | `MAP_104` | 8 | Kim | Chủ động | 832 | 75 | 43 | 4 | 1 | Cấp 1 | Sói đen mắt xanh, lông bay như gió |
| `MOB_008` | Thạch Quỷ | `MAP_104` | 8 | Thổ | Bị động | 832 | 75 | 43 | 4 | 1 | Cấp 1 | Quỷ đá thấp lùn, tay to |
| `MOB_009` | U Hồn | `MAP_201` | 11 | Thủy | Chủ động | 1.156 | 108 | 61 | 9 | 1 | Cấp 2 | Hồn ma trắng mờ trôi lơ lửng |
| `MOB_010` | Cốt Ưng | `MAP_201` | 11 | Kim | Chủ động | 1.156 | 108 | 61 | 9 | 1 | Cấp 2 | Chim ưng xương trắng |
| `MOB_011` | Thanh Thạch Hầu | `MAP_202` | 13 | Thổ | Bị động | 1.398 | 133 | 74 | 9 | 1 | Cấp 2 | Khỉ đá xanh lớn |
| `MOB_012` | Nham Thử | `MAP_202` | 14 | Thổ | Chủ động | 1.526 | 146 | 81 | 10 | 1 | Cấp 2 | Chuột đá to như chó, răng sắc |
| `MOB_013` | Huyết Nha Ngưu | `MAP_203` | 15 | Hỏa | Bị động | 1.659 | 161 | 88 | 10 | 1 | Cấp 2 | Trâu đỏ sừng cong, mắt đỏ |
| `MOB_014` | Sa Mạc Yêu | `MAP_203` | 16 | Hỏa | Chủ động | 1.797 | 176 | 96 | 10 | 1 | Cấp 2 | Bọ cạp cát lớn, đuôi phát sáng đỏ |
| `MOB_015` | Khô Lâu Binh | `MAP_204` | 17 | Kim | Chủ động | 1.940 | 192 | 104 | 11 | 1 | Cấp 2 | Bộ xương cầm giáo gỉ |
| `MOB_016` | Thi Nha | `MAP_204` | 18 | Thủy | Chủ động | 2.087 | 208 | 112 | 11 | 1 | Cấp 2 | Quạ đen to, mắt đỏ, bay thấp |
| `MOB_017` | Độc Giải | `MAP_301` | 20 | Thủy | Bị động | 2.396 | 243 | 130 | 22 | 2 | Cấp 3 | Cua độc tím mai gai |
| `MOB_018` | Yêu Xà | `MAP_301` | 21 | Mộc | Chủ động | 2.558 | 262 | 139 | 22 | 2 | Cấp 3 | Rắn hai đầu xanh tím |
| `MOB_019` | Xà Nhân | `MAP_302` | 22 | Thủy | Chủ động | 2.724 | 282 | 148 | 23 | 2 | Cấp 3 | Người nửa rắn cầm đinh ba |
| `MOB_020` | Thạch Mãng | `MAP_302` | 23 | Thổ | Bị động | 2.895 | 302 | 158 | 24 | 2 | Cấp 3 | Trăn đá to cuộn tròn |
| `MOB_021` | Hỏa Linh | `MAP_303` | 24 | Hỏa | Chủ động | 3.070 | 323 | 168 | 25 | 2 | Cấp 3 | Đốm lửa có mặt, bay lượn |
| `MOB_022` | Nham Tương Thú | `MAP_303` | 25 | Hỏa | Bị động | 3.250 | 345 | 178 | 26 | 2 | Cấp 3 | Thú dung nham bốn chân, lưng nứt sáng |
| `MOB_023` | Thủy Quái | `MAP_304` | 26 | Thủy | Chủ động | 3.434 | 368 | 189 | 27 | 2 | Cấp 3 | Quái cá đứng hai chân cầm giáo |
| `MOB_024` | Long Quy | `MAP_304` | 27 | Thủy | Bị động | 3.623 | 391 | 200 | 28 | 2 | Cấp 3 | Rùa lớn mai có vằn rồng |
| `MOB_025` | Tuyết Lang | `MAP_401` | 29 | Thủy | Chủ động | 4.013 | 441 | 223 | 58 | 6 | Cấp 5 | Sói trắng to, hơi lạnh tỏa ra |
| `MOB_026` | Băng Tinh Nhân | `MAP_401` | 30 | Thủy | Bị động | 4.215 | 467 | 235 | 60 | 6 | Cấp 5 | Người băng tinh thể, tay như lưỡi đao |
| `MOB_027` | Cổ Mộ Thi | `MAP_402` | 31 | Thổ | Bị động | 4.421 | 494 | 247 | 62 | 6 | Cấp 5 | Xác ướp quấn vải vàng ố |
| `MOB_028` | U Linh Hồ | `MAP_402` | 32 | Mộc | Chủ động | 4.631 | 522 | 259 | 64 | 6 | Cấp 5 | Cáo ma xanh lam, đuôi mờ |
| `MOB_029` | Lôi Ưng | `MAP_403` | 33 | Kim | Chủ động | 4.846 | 551 | 272 | 67 | 6 | Cấp 5 | Chim ưng lông bạc, tia sét quanh cánh |
| `MOB_030` | Lôi Thú | `MAP_403` | 34 | Kim | Bị động | 5.065 | 580 | 285 | 69 | 6 | Cấp 5 | Thú bốn chân có sừng phóng điện |
| `MOB_031` | Vân Hạc | `MAP_404` | 35 | Kim | Chủ động | 5.288 | 611 | 298 | 71 | 6 | Cấp 5 | Hạc trắng to, mỏ dài |
| `MOB_032` | Thiên Trì Ngư Yêu | `MAP_404` | 36 | Thủy | Bị động | 5.515 | 642 | 312 | 73 | 6 | Cấp 5 | Cá chép yêu đứng hai chân, vảy vàng |
| `MOB_033` | Tử Vụ Hồ Ly | `MAP_501` | 38 | Mộc | Chủ động | 5.981 | 708 | 340 | 144 | 13 | Cấp 6 | Hồ ly tím ba đuôi |
| `MOB_034` | Huỳnh Quang Thụ Yêu | `MAP_501` | 39 | Mộc | Bị động | 6.220 | 742 | 355 | 150 | 13 | Cấp 6 | Cây yêu phát sáng tím, rễ quất |
| `MOB_035` | Tinh Thể Ma Tượng | `MAP_502` | 41 | Thổ | Bị động | 6.710 | 814 | 385 | 161 | 13 | Cấp 6 | Tượng đá gắn tinh thể tím |
| `MOB_036` | Toái Tinh Bức | `MAP_502` | 42 | Kim | Chủ động | 6.962 | 851 | 400 | 167 | 13 | Cấp 6 | Dơi tinh thể, cánh lấp lánh |
| `MOB_037` | Viêm Ma | `MAP_503` | 44 | Hỏa | Bị động | 7.476 | 929 | 432 | 178 | 13 | Cấp 6 | Quỷ lửa sừng cong, cầm chùy |
| `MOB_038` | Hỏa Phượng Non | `MAP_503` | 45 | Hỏa | Chủ động | 7.738 | 969 | 448 | 183 | 13 | Cấp 6 | Chim lửa nhỏ đuôi dài |
| `MOB_039` | Thiên Thạch Cự Nhân | `MAP_601` | 47 | Thổ | Bị động | 8.275 | 1.052 | 482 | 361 | 33 | Cấp 8 | Người khổng lồ đá đen, mắt sao |
| `MOB_040` | Hắc Sa Trùng | `MAP_601` | 48 | Thổ | Chủ động | 8.549 | 1.096 | 499 | 375 | 33 | Cấp 8 | Sâu cát đen khổng lồ chui lên từ đất |
| `MOB_041` | Hàn Uyên Ma Long Non | `MAP_602` | 50 | Thủy | Chủ động | 9.109 | 1.185 | 535 | 403 | 33 | Cấp 8 | Rồng băng nhỏ không cánh |
| `MOB_042` | Cửu U Băng Hồn | `MAP_602` | 51 | Thủy | Bị động | 9.394 | 1.232 | 553 | 417 | 33 | Cấp 8 | Hồn băng cầm đèn lồng xanh |
| `MOB_043` | Cổ Thần Vệ | `MAP_603` | 53 | Kim | Bị động | 9.975 | 1.328 | 590 | 444 | 33 | Cấp 8 | Tượng hộ vệ đền cổ, cầm kích |
| `MOB_044` | Phế Tích Ma Linh | `MAP_603` | 54 | Hỏa | Chủ động | 10.272 | 1.378 | 609 | 458 | 33 | Cấp 8 | Linh hồn quỷ bám vào tượng vỡ |
| `MOB_045` | Vân Đỉnh Kim Bằng | `MAP_701` | 56 | Kim | Chủ động | 10.874 | 1.481 | 648 | 867 | 78 | Cấp 10 | Chim bằng vàng sải cánh rộng |
| `MOB_046` | Thiên Lộ Thủ Vệ | `MAP_701` | 57 | Kim | Bị động | 11.181 | 1.534 | 668 | 900 | 78 | Cấp 10 | Kỵ sĩ giáp mây cầm thương |
| `MOB_047` | Hư Không Ảnh Ma | `MAP_702` | 59 | Thủy | Chủ động | 11.805 | 1.643 | 709 | 967 | 78 | Cấp 10 | Bóng đen hình người, mắt sao |
| `MOB_048` | Liệt Cốc Cự Thú | `MAP_702` | 60 | Thổ | Bị động | 12.122 | 1.700 | 730 | 1.000 | 78 | Cấp 10 | Thú khổng lồ lưng nứt lộ sao trời |
| `MOB_049` | Thái Cổ Chiến Hồn | `MAP_703` | 62 | Kim | Chủ động | 12.767 | 1.817 | 772 | 1.067 | 78 | Cấp 10 | Hồn chiến binh cổ, giáp rách, kiếm gãy |
| `MOB_050` | Cự Cốt Ma | `MAP_703` | 63 | Hỏa | Bị động | 13.094 | 1.877 | 794 | 1.100 | 78 | Cấp 10 | Bộ xương khổng lồ bò bốn chân |

- **Chủ động:** tự tấn công người chơi đi vào bán kính 4 ô. **Bị động:** chỉ đánh lại khi bị đánh. Luật đuổi, bỏ đuổi, reset ở file 20.
- Quái ở map VIP dùng lại sprite quái bậc tương ứng, thêm hiệu ứng "quỷ hóa" (mắt tím, khói đen), chỉ số ×1,3, tu vi và đồ rơi ×1,5.

### 4.1 Quy cách sprite quái

| Loại | Khung | Kích thước nhân vật | Animation |
| --- | --- | --- | --- |
| Quái nhỏ (thỏ, chuột, ong) | 64×64 | 24–32 px | Đứng 4, chạy 4, đánh 4, chết 4 |
| Quái vừa (sói, khỉ, người) | 96×96 | 40–56 px | Đứng 4, chạy 6, đánh 4, chết 4 |
| Quái lớn (trâu, rùa, cự nhân) | 128×128 | 64–96 px | Đứng 4, chạy 6, đánh 6, chết 6 |
| Boss | 192×192 hoặc 256×256 | 128–200 px | Đứng 6, chạy 6, 3 kỹ năng × 8, chết 8 |

Mọi quái và boss vẽ **1 hướng nhìn ngang**, lật cho hướng còn lại.

Prompt PixelLab mẫu:

```
pixel art monster, {64x64|96x96|128x128} canvas, side view facing right, {ngoại hình},
{màu theo hệ}, cute but threatening chibi style, 1px dark outline, soft shading,
transparent background, no text
```

## 5. Boss

| Mã | Tên | Level | Hệ | Loại | Ngoại hình | Kỹ năng |
| --- | --- | --- | --- | --- | --- | --- |
| `BOSS_001` | Thạch Giáp Hùng Vương | 27 | Thổ | Boss thế giới bậc Kết Đan | Gấu khổng lồ giáp đá, cao gấp 3 nhân vật | Đập đất (vòng 3 ô, choáng 1 giây) · Ném đá (3 điểm rơi có cảnh báo) · Dưới 30% HP: giáp đá giảm 50% sát thương 10 giây |
| `BOSS_002` | Huyết Văn Mãng Hoàng | 36 | Mộc | Boss thế giới bậc Nguyên Anh | Trăn khổng lồ vằn đỏ, mào vàng | Quật đuôi (nón 120°) · Phun độc (vùng độc 5 giây) · Cuộn mình hút người gần vào tâm |
| `BOSS_003` | Cửu Vĩ Yêu Hồ | 45 | Hỏa | Boss thế giới bậc Hóa Thần | Hồ ly chín đuôi lửa | Hồ hỏa (9 cầu lửa đuổi người) · Mê hoặc (người gần bị đổi hướng 2 giây) · Phân thân 3 ảo ảnh |
| `BOSS_004` | Lôi Dực Bằng Điểu | 54 | Kim | Boss thế giới bậc Anh Biến | Chim bằng cánh sét xanh trắng | Lôi vũ (sét rơi ngẫu nhiên toàn sân) · Lao bổ (đường thẳng) · Bay lên miễn sát thương 5 giây, phải đánh lông vũ rơi xuống |
| `BOSS_005` | Thái Cổ Ma Viên | 63 | Thổ | Boss thế giới bậc Vấn Đỉnh | Vượn ma khổng lồ lông đen, mắt đỏ | Đấm đất 3 lần · Nhảy đè (vòng lớn) · Cuồng nộ dưới 20% HP: tốc đánh ×2 |
| `BOSS_006` | Thiên Khiển Sứ Giả | 63 | Đổi theo pha | Boss vượt giới, Chủ nhật 21h, cả server | Thiên binh áo giáp trắng vàng, mặt nạ không mặt, cánh ánh sáng | 5 pha theo 5 hệ (đổi hệ mỗi 20% HP) · Thiên phạt (cột sáng có cảnh báo) · Triệu thiên binh |
| `BOSS_007` | Cổ Thôn Thi Vương | 36 | Thổ | Boss map VIP Cổ Thôn (mỗi 30 phút) | Xác ướp vua đội mũ miện gỉ | Triệu xác chết · Hơi thở mục rữa (giảm hồi máu 50%) |
| `BOSS_008` | U Minh Quỷ Vương | 63 | Thủy | Boss map VIP U Minh (mỗi 30 phút) | Quỷ vương lửa xanh, áo choàng rách, lưỡi hái | Lưỡi hái quét 360° · Hút hồn (kéo HP người gần) · Ma trơi bao vây |
| `BOSS_009` | Linh Huyệt Thủ Hộ | Theo đội | Đổi theo pha | Boss bí cảnh Linh Huyệt (cấp theo đội) | Linh thú đá phát sáng màu theo bậc | Đổi hệ theo bậc · Triệu tinh thể hồi máu (phải phá) · Rung hang (đá rơi) |
| `BOSS_010` | Ngũ Hành Yêu Tướng | Theo đội | Đổi theo pha | Boss phó bản tổ đội Ngũ Hành Huyễn Cảnh | Tướng yêu 5 đầu, mỗi đầu một màu hệ | Mỗi 20% HP đổi hệ; chỉ người hệ khắc mới phá được khiên của pha đó |

**Chỉ số boss:** HP = HP_quái(L) × 600 (boss thế giới) hoặc × 150 (boss phó bản, VIP); Công = Công_quái(L) × 3; Thủ = Thủ_quái × 1,5. Boss miễn khống chế (đổi thành làm chậm), không bị đẩy lùi.

**Chia thưởng boss thế giới:**

| Hạng sát thương | Thưởng |
| --- | --- |
| Đòn kết liễu | Rương Boss Vàng + danh hiệu tuần |
| Top 1–3 | Rương Boss Vàng |
| Top 4–10 | Rương Boss Bạc |
| Mọi người gây ít nhất 1% HP boss | Rương Boss Đồng |
| Gia tộc gây nhiều sát thương nhất | Mỗi thành viên có mặt +1 Rương Boss Bạc |

Rương boss mở ra theo bảng rơi ở mục 6.3.

## 6. Đồ rơi

> Bảng rơi chi tiết từng map (map thường, tinh anh, thủ lĩnh, map VIP theo tầng vé) nằm ở `data/drop_map.csv` + `data/drop_pool.csv` và chỉnh được theo file 25. Các bảng dưới đây là nguyên tắc để sinh ra các pool đó.

### 6.1 Quái thường (mỗi con)

| Vật phẩm | Tỉ lệ | Ghi chú |
| --- | --- | --- |
| Linh thạch | 100% | Trung bình theo bảng quái, dao động ±30%. 40% không khóa, 60% khóa (theo file 05) |
| Đá cường hóa (cấp theo bãi) | 8% | |
| Nguyên liệu đặc trưng của map | 10% | Dùng luyện đan (file 18) |
| Thuốc HP hoặc MP cấp theo cảnh giới | 3% | |
| Trang bị bậc của map, phẩm Phàm | 3% | |
| Phẩm Pháp | 0,8% | |
| Phẩm Linh | 0,15% | |
| Phẩm Bảo | 0,02% | |
| Mảnh tàn quyển trung | 1% | Từ map Trúc Cơ trở lên |
| Trứng linh thú | 0,2% | Chỉ MAP_203, MAP_204 |
| Vật phẩm sự kiện | Theo file 15 | Chỉ trong sự kiện |

### 6.2 Tinh anh và thủ lĩnh bãi

| Vật phẩm | Tinh anh | Thủ lĩnh |
| --- | --- | --- |
| Linh thạch | ×10 | ×50 |
| Đá cường hóa | 2 viên + 30% thêm 1 viên cấp cao hơn | 5 viên + 2 viên cấp cao hơn |
| Nguyên liệu đặc trưng | 3 | 10 |
| Trang bị Pháp / Linh / Bảo / Tiên | 20% / 5% / 0,5% / 0 | 100% Linh / 10% Bảo / 0,5% Tiên |
| Mảnh tàn quyển trung | 20% | 100% (2 mảnh) |
| Tàn quyển thượng | 0 | 3% |
| Trứng linh thú (MAP_203, 204) | 5% | 30% |
| Phá Chướng Đan cấp theo map | 1% | 10% |
| Yêu hạch cấp theo cảnh giới (`MAT_HACH_R`, dùng luyện đan, file 18) | 50% | 100% (3 viên) |
| Hạt giống linh dược (file 18) | 1% từ quái thường bãi Kết Đan trở lên | 10% |

Người được nhặt: tinh anh thuộc người hoặc tổ đội gây nhiều sát thương nhất; đồ rơi khóa cho người đó 30 giây rồi ai cũng nhặt được.

### 6.3 Rương boss

| Vật phẩm | Rương Đồng | Rương Bạc | Rương Vàng |
| --- | --- | --- | --- |
| Linh thạch | 100 × LT TB quái cùng level | 300 × | 1.000 × |
| Cực phẩm linh thạch | 10% (1 viên) | 50% (1 viên) | 100% (2 viên) |
| Đá cường hóa cấp theo bậc | 3 | 6 | 12 |
| Đan độ kiếp của cảnh giới boss | 2% | 8% | 25% |
| Diên Thọ Đan trung phẩm | 1% | 5% | 15% |
| Tàn quyển thượng | 1% | 5% | 15% |
| Món bộ tông phái (phái của người nhận) | 2% | 8% | 25% |
| Trứng linh thú hiếm | 0,5% | 2% | 8% |
| Tọa kỵ Bạch Hạc | 0 | 0,1% | 1% |

### 6.4 Quy tắc chung

- Hệ số "Tỉ lệ rơi đồ" (dòng phụ trang bị, buff) nhân vào mọi tỉ lệ trừ linh thạch, tối đa ×1,5.
- Đồ rơi hiện trên đất 60 giây. 15 giây đầu chỉ người có quyền nhặt (người hạ hoặc tổ đội) mới nhặt được.
- Tổ đội chia đồ theo luật ở file 19.
- Rương may mắn và rương boss đều có nút xem tỉ lệ.

## 7. Map VIP

| | Cổ Thôn Hoang Phế (`MAP_V01`) | U Minh Quỷ Vực (`MAP_V02`) |
| --- | --- | --- |
| Lấy ý từ NSO | Làng cổ | Vùng đất ma quỷ |
| Vào | Vé `ITM_VE_MAPVIP_V01_T1/T2/T3` (Trúc Cơ / Kết Đan / Nguyên Anh) | Vé `ITM_VE_MAPVIP_V02_T1/T2/T3` (Hóa Thần / Anh Biến / Vấn Đỉnh) |
| Thời gian mỗi vé | 60 phút, đếm cả khi offline | 60 phút |
| Lượt mỗi ngày | Tối đa 2 vé | Tối đa 2 vé |
| PK | Không | Có, không tính điểm PK |
| Quái | Quỷ hóa: chỉ số ×1,3, tu vi và đồ rơi ×1,5 | Quỷ hóa ×1,3, đồ rơi ×2 |
| Đồ rơi thêm | Tinh Luyện Thạch 2%, mảnh tàn quyển 3% | Cực phẩm linh thạch 0,5%, đồ Bảo 0,1%, Tinh Luyện Thạch 4% |
| Boss | Cổ Thôn Thi Vương mỗi 30 phút | U Minh Quỷ Vương mỗi 30 phút |
| Nguồn vé | Nhiệm vụ ngày (1 vé/ngày), shop gia tộc, Trân Bảo Các (giới hạn 1/ngày), sự kiện | Như bên trái |

## 7b. Thiên tài địa bảo

Linh dược, khoáng thạch quý hiếm xuất hiện ngẫu nhiên, cả khu cùng tranh. Tạo khoảnh khắc "cơ duyên" đúng chất tu tiên.

### Nơi xuất hiện

| Nơi | Điều kiện vào | Tần suất |
| --- | --- | --- |
| Bãi quái Kết Đan → Anh Biến (MAP_301–MAP_603) | Như bãi thường | Mỗi map 1 lần ngẫu nhiên trong mỗi 2 giờ, ở 1 khu ngẫu nhiên |
| **Bách Thảo Cốc** (`MAP_V03`, map mới tầm trung) | Tối thiểu **Nguyên Anh 1** (cao hơn chút so với vùng Kết Đan); mở 2 lần/ngày 13h–14h và 21h30–22h30 | Mỗi 10 phút 3–5 cây trong cốc |

Bách Thảo Cốc: thung lũng nhiều tầng, sương mỏng, 20 khu, **cho phép PK không tính sát khí**, quái canh giữ là yêu thú bậc Nguyên Anh – Hóa Thần. Người cao hơn Hóa Thần vào bị Thiên Đạo áp chế (file 01) như map thấp.

### Cách hoạt động

1. Báo trước 1 phút: hào quang sáng dựng đứng ở vị trí (thấy trên minimap người trong khu), kênh khu hiện "Linh khí dồn tụ ở …".
2. Cây xuất hiện kèm **1 yêu thú canh giữ** (tinh anh mạnh ×2). Phải hạ thú canh mới hái được.
3. **Hái:** giữ nút 5 giây, bị đánh thì ngắt. Ai hái xong trước thì nhận. Cây biến mất sau 5 phút nếu không ai hái.
4. Người đang bị Thiên Đạo áp chế không hái được.

### Bảng thiên tài địa bảo

| Mã | Tên | Tỉ lệ xuất hiện | Nhận được |
| --- | --- | --- | --- |
| `TTDB_01` | Huyết Linh Chi ngàn năm | 40% | 3–5 `HERB_HUYETSAM`, 1 `MAT_HACH_4` |
| `TTDB_02` | Tuyết Liên trăm năm | 30% | 3–5 `HERB_TUYETLIEN`, 1 Diên Thọ Đan hạ phẩm |
| `TTDB_03` | Tử Kim Thạch | 15% | 5 đá cường hóa cấp bậc map + 1 Tinh Luyện Thạch |
| `TTDB_04` | Long Tiên Thảo | 10% | 1 cực phẩm linh thạch, 3 `HERB_TUTINH` |
| `TTDB_05` | Thiên Niên Thần Quả | 5% | 1 Hộ Mạch Đan, 1 Hộ Tâm Đan, danh hiệu "Cơ Duyên" (lần đầu) |

Thông báo cả server khi có người hái được Thiên Niên Thần Quả.

## 7c. Ngày đêm (chỉ ở map cao)

- Bật từ **map Hóa Thần trở lên** (MAP_501–MAP_703, Huyết Hoang Chiến Vực), khi người chơi đã quen game.
- Chu kỳ 2 giờ thật: 80 phút ngày, 40 phút đêm. Ban đêm map tối dần, có ánh trăng và đom đóm.
- Ban đêm: quái hệ Thủy và quái ma (U Hồn, Cửu U Băng Hồn…) +15% sát thương, rơi thêm `MAT_DACH_DEM` (Nguyệt Hoa Lộ, nguyên liệu đan cao cấp); tầm nhìn giảm (viền tối màn hình).
- Ban ngày: quái hệ Hỏa và Kim +10% sát thương.
- Đồng hồ ngày đêm hiện cạnh minimap. Thời điểm bắt đầu chu kỳ giống nhau cả server để dễ hẹn đi đêm.

## 8. Đề xuất bảng dữ liệu

| Bảng | Cột chính |
| --- | --- |
| `map` | `map_id`, `ten`, `loai`, `canh_gioi`, `level`, `tileset`, `rong`, `cao`, `hoi_sinh_x`, `hoi_sinh_y`, `so_khu`, `nguoi_moi_khu`, `pk` |
| `spawn` | `map_id`, `khu`, `tam_x`, `tam_y`, `ban_kinh`, `mob_id`, `so_con`, `hoi_sinh_giay` |
| `mob` | Khớp `data/mob.csv` |
| `boss` | `boss_id`, `ten`, `level`, `he`, `loai`, `lich`, `he_so_hp`, `ky_nang` |
| `drop` | `nguon` (mob/tinh anh/thủ lĩnh/rương), `item_id`, `ti_le_bp`, `so_luong_min`, `so_luong_max` |
| `material` | `mat_id`, `ten`, `map_id` |

## 9. Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Nhiều người đánh 1 quái thường | Người gây sát thương đầu tiên có quyền nhặt; nếu người đó chết hoặc rời đi thì người gây nhiều sát thương nhất |
| Quái bị kéo ra khỏi khu | Ra quá 10 ô khỏi tâm khu thì quái quay về, hồi đầy máu (file 20) |
| Khu đông người quá | Hệ thống gợi ý đổi khu khi khu có hơn 20 người trong cùng khu quái |
| Boss thế giới xuất hiện khi map đầy | Boss chỉ xuất hiện ở khu 1; khu 1 tạm nâng giới hạn lên 100 người trong 30 phút |
| Vé VIP hết giờ khi đang đánh boss | Bị đưa ra ngoài, vẫn nhận thưởng nếu boss chết trong 10 giây sau đó và đã gây ít nhất 1% HP |
| Rớt mạng trong map VIP | Thời gian vẫn chạy; vào lại trong thời hạn thì quay lại đúng chỗ |

## 10. Tiêu chí hoàn thành

- [ ] Tilemap đủ 7 lớp, đọc ô `block`, `low`, `water`, `hazard`, `safe`.
- [ ] Nạp map, spawn, quái, boss, đồ rơi từ dữ liệu.
- [ ] Kênh/khu, đổi khu, chuyển map qua cổng.
- [ ] Linh mạch +30%, cho PK giành chỗ, tối đa 5 người.
- [ ] Tinh anh 30 phút, thủ lĩnh 2 giờ, báo cả map.
- [ ] Giảm tu vi theo chênh level.
- [ ] Quyền nhặt đồ 15 giây, đồ tồn tại 60 giây.
- [ ] Boss thế giới chia thưởng theo hạng sát thương.
- [ ] Map VIP: vé, giờ, PK, quái quỷ hóa.

## v11 (12/12/2026, đã gộp dữ liệu) – Boss theo truyện (Q64, Q65)

> Đã gộp (Phần 3). `boss.csv` cũ (BOSS_001–010) **giữ làm khuôn chỉ số**: mỗi boss truyện trỏ tới 1 dòng qua cột `khuon_chi_so`.

- Nguồn: `data/boss_v11.csv`, có **61 boss** đủ 7 cảnh giới. Mô tả, cơ chế và chương truyện ở `claude/phan-tich-sau-noi-dung.md` §2. Kiểm bằng `tools/v11/validate_v11.py`, luật LT38–LT40.
- **8 loại boss:**

  | Mã loại | Loại |
  | --- | --- |
  | `THE_GIOI` | Thế giới |
  | `PHO_BAN` | Phó bản |
  | `BI_CANH` | Bí cảnh |
  | `KHIEU_CHIEN` | Khiêu chiến 1:1 |
  | `SONG_SOT` | Sự kiện sống sót, boss không giết được |
  | `TRUY_THUONG` | Boss chạy trốn |
  | `SU_KIEN` | Sự kiện |
  | `RAID` | Raid |

- **Hình boss** dùng chung 11 khuôn (`khuon`): 6 nhóm hình (người, hồn, thú, khôi lỗi, cự thể, sự kiện) × 2 cỡ (thường/lớn). Chỉ số lấy theo khuôn, dựa trên BOSS_001–010 cũ.
- **Boss không giết được** (`giet_duoc=0`) bắt buộc có cờ Bước 2 (LT39).
- **Cổ Thần Chi Địa 2 lớp (Q65):**
  - Lớp Kết Đan là nhiệm vụ chính tuyến.
  - Lớp Hóa Thần vào qua trận cổ (mục 3b file 12, ô "cổ trận ẩn" mở ở v11), mỗi lượt 1 `MAT_CUCPHAM_LT`, 2 lượt/tuần.

## v11.2 (12/12/2026 21:25) – Boss sau G12 (Q96)
- `boss_v11.csv` có **64 boss**.
  - Bỏ B715.
  - Thêm B103 (Ngưng Khí), B207 (Trúc Cơ), B513 (Hóa Thần: thuần phục Lôi Oa).
  - B407 chuyển sang Hóa Thần.
  - B717 Vọng Nguyệt có 2 pha: tháo chạy, rồi phong ấn.
- Chi tiết: `claude/doi-chieu-g12.md`.
