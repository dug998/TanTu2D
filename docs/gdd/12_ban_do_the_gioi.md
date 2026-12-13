# 12 – Bản đồ thế giới

> **v8:** 5 tông môn có vị trí thật và cổng hậu môn (GATE_36–40, cùng mở level 10); Xích Viêm Môn dời tới (27, 23) cạnh Hắc Phong Cốc. Map tông 56×44, 4 tầng. Hình mới: `ref/ban_do_the_gioi_v8.png`, `ref/tong_mon_khu_v8.png`.
>
> Phụ thuộc: 06. Được dùng bởi: 07, 11.
> Thế giới GĐ1 là **Vân Châu Quốc**, một tu chân quốc cấp 3 (lên cấp 4 khi có gia tộc tọa trấn đủ điều kiện, file 09).

## 1. Vùng và hướng đi

Người chơi đi dần từ tây nam (thôn quê) lên đông bắc (đỉnh núi trời). Mỗi cảnh giới là một vùng, có một thành làm trung tâm.

| Vùng | Cảnh giới | Trung tâm | Bãi quái | Màu vùng trên bản đồ |
| --- | --- | --- | --- | --- |
| Tây Nam – Vương Gia | Phàm nhân | Vương Gia Thôn (MAP_001) | MAP_101 | Xanh lá nhạt |
| Hằng Nhạc | Ngưng Khí, Trúc Cơ | Hằng Nhạc Trấn (MAP_002) | MAP_102–104, MAP_201–204 | Xanh lá |
| Lạc Hà | Kết Đan, Nguyên Anh | Lạc Hà Thành (MAP_008) | MAP_301–304, MAP_401–404 | Vàng đất |
| Thiên Đô | Hóa Thần → Vấn Đỉnh | Thiên Đô (MAP_009) | MAP_501–503, MAP_601–603, MAP_701–703 | Tím |
| Tông môn | Mọi cảnh giới | 5 tông (MAP_003–007) | — | Màu từng hệ |
| Vùng đặc biệt | Theo map | — | MAP_V01, MAP_V02, MAP_801 | Đỏ (PK), xám (VIP) |

## 2. Bản đồ thế giới v7 – nhánh, vòng, đường tắt

> v5 nối map thành từng chuỗi thẳng nên vẽ lên canvas trông một chiều. v7 thiết kế lại theo **đồ thị**: mỗi thành là ngã ba, mỗi cảnh giới có vòng quay về thành, có đường tắt mở bằng phi kiếm/thuyền và lối ẩn. Hình: `ref/ban_do_the_gioi_v8.png`. Dữ liệu: `data/world_map.csv` (vị trí trên lưới 64 × 40), `data/map_gate.csv` (35 cổng, hai chiều, tọa độ ô hai đầu, level mở).

**Nguyên tắc bố cục**
- Đi từ tây nam (Vương Gia) lên đông bắc (Thiên Đô), mỗi vùng có màu riêng trên bản đồ.
- **Thành = ngã ba:** Hằng Nhạc Trấn tỏa 2 nhánh (Ngưng Khí phía đông, Trúc Cơ phía bắc); Lạc Hà Thành tỏa 2 nhánh có vòng (Kết Đan phía nam quay về cổng đông; Nguyên Anh phía bắc); Thiên Đô tỏa 4 hướng (Hóa Thần vòng phía nam, Anh Biến phía bắc nối sang Vấn Đỉnh, Vấn Đỉnh vòng phía đông, Chiến Vực phía tây).
- **Vòng:** người chơi đi hết nhánh thì quay về đúng thành mà không phải đi ngược (Kết Đan: 008→301→302→303→304→008; Hóa Thần: 009→501→502→503→009; Vấn Đỉnh: 603→701→702→703→009).
- **Đường tắt mở theo cảnh giới:** Hắc Phong Cốc ↔ Quyết Minh Cốc bằng phi kiếm (Trúc Cơ 1); Tu Ma Ngoại Hải ↔ Hàn Băng Nguyên bằng thuyền (Nguyên Anh 1); khe núi ẩn Hàn Băng Nguyên → Bách Thảo Cốc.
- **Tông môn, map VIP, instance:** không có đường bộ, vào bằng Truyền Tống / NPC (mục 3). Trên bản đồ vẫn có vị trí để người chơi biết thế giới.

| Cổng | Đầu A (ô, hướng) | Đầu B (ô, hướng) | Kiểu | Mở từ level | Ghi chú |
| --- | --- | --- | --- | --- | --- |
| `GATE_01` | Vương Gia Thôn (39,14) dong | Ngoại Ô Vương Gia (0,14) tay | đi bộ | 0 | Đồng cỏ đông thôn |
| `GATE_02` | Vương Gia Thôn (20,0) bac | Hằng Nhạc Trấn (24,35) nam | đi bộ | 1 | Mở sau QST_TT_12 (đã vào tông) |
| `GATE_03` | Hằng Nhạc Trấn (47,18) dong | Hằng Nhạc Hậu Sơn (0,22) tay | đi bộ | 1 |  |
| `GATE_04` | Hằng Nhạc Hậu Sơn (59,22) dong | Mê Vụ Lâm (0,22) tay | đi bộ | 4 |  |
| `GATE_05` | Mê Vụ Lâm (30,0) bac | Hắc Phong Cốc (30,44) nam | đi bộ | 7 | Bậc đá dẫn lên hẻm gió |
| `GATE_06` | Hằng Nhạc Trấn (24,0) bac | Quyết Minh Cốc (30,44) nam | đi bộ | 10 | Đường núi Trúc Cơ |
| `GATE_07` | Hắc Phong Cốc (0,22) tay | Quyết Minh Cốc (59,22) dong | phi kiếm | 10 | Đường tắt bay qua vực (cần phi kiếm, Trúc Cơ 1) – tạo vòng Hằng Nhạc |
| `GATE_08` | Quyết Minh Cốc (30,0) bac | Thiên Thủy Cương (30,44) nam | cầu treo | 13 | Cầu treo Quyết Minh |
| `GATE_09` | Thiên Thủy Cương (59,22) dong | Đằng Gia Hoang Nguyên (0,22) tay | đi bộ | 15 |  |
| `GATE_10` | Đằng Gia Hoang Nguyên (59,22) dong | Thi Âm Lĩnh (0,22) tay | đi bộ | 17 |  |
| `GATE_11` | Thi Âm Lĩnh (59,22) dong | Lạc Hà Thành (0,20) tay | đi bộ | 19 | Đèo Lạc Hà, mở ở Kết Đan 1 |
| `GATE_12` | Lạc Hà Thành (26,39) nam | Vạn Độc Đầm (32,0) bac | đi bộ | 19 |  |
| `GATE_13` | Vạn Độc Đầm (63,24) dong | Thiên Xà Cốc (0,24) tay | đi bộ | 22 | Cầu gỗ qua đầm |
| `GATE_14` | Thiên Xà Cốc (32,0) bac | Lưu Hỏa Nguyên (32,47) nam | đi bộ | 24 |  |
| `GATE_15` | Lưu Hỏa Nguyên (0,24) tay | Tu Ma Ngoại Hải (63,24) dong | đi bộ | 26 |  |
| `GATE_16` | Tu Ma Ngoại Hải (0,24) tay | Lạc Hà Thành (51,20) dong | đi bộ | 26 | Vòng Kết Đan quay về thành |
| `GATE_17` | Lạc Hà Thành (26,0) bac | Hàn Băng Nguyên (32,47) nam | đi bộ | 28 |  |
| `GATE_18` | Tu Ma Ngoại Hải (32,0) bac | Hàn Băng Nguyên (63,24) dong | thuyền | 28 | Thuyền phu Lão Hà chở qua hồ (NPC_080, 10 LT) |
| `GATE_19` | Hàn Băng Nguyên (63,19) dong | U Lâm Cổ Mộ (0,24) tay | đi bộ | 31 |  |
| `GATE_20` | U Lâm Cổ Mộ (63,24) dong | Lôi Minh Sơn (0,24) tay | đi bộ | 33 |  |
| `GATE_21` | Lôi Minh Sơn (32,47) nam | Thiên Trì Cảnh (32,0) bac | đi bộ | 35 |  |
| `GATE_22` | Thiên Trì Cảnh (63,24) dong | Thiên Đô (0,22) tay | đi bộ | 37 | Đường lên kinh đô, mở ở Hóa Thần 1 |
| `GATE_23` | Hàn Băng Nguyên (0,24) tay | Bách Thảo Cốc (55,28) dong | lối ẩn | 28 | Khe núi ẩn tới Bách Thảo Cốc (map VIP, cần vé ngày) |
| `GATE_24` | Thiên Đô (30,43) nam | Tử Vụ Sâm Lâm (34,0) bac | đi bộ | 37 |  |
| `GATE_25` | Tử Vụ Sâm Lâm (67,24) dong | Toái Tinh Hạp (0,24) tay | đi bộ | 40 |  |
| `GATE_26` | Toái Tinh Hạp (34,49) nam | Viêm Ma Hỏa Vực (67,24) dong | đi bộ | 43 |  |
| `GATE_27` | Viêm Ma Hỏa Vực (0,24) tay | Thiên Đô (59,22) dong | đi bộ | 43 | Vòng Hóa Thần quay về kinh đô |
| `GATE_28` | Thiên Đô (30,0) bac | Thiên Thạch Hải (34,49) nam | đi bộ | 46 |  |
| `GATE_29` | Thiên Thạch Hải (67,24) dong | Cửu U Hàn Uyên (0,24) tay | đi bộ | 49 |  |
| `GATE_30` | Cửu U Hàn Uyên (67,24) dong | Cổ Thần Phế Tích (0,24) tay | đi bộ | 52 |  |
| `GATE_31` | Cổ Thần Phế Tích (34,49) nam | Vân Đỉnh Thiên Lộ (34,0) bac | cầu mây | 55 | Cầu mây lên Thiên Lộ |
| `GATE_32` | Vân Đỉnh Thiên Lộ (34,49) nam | Hư Không Liệt Cốc (34,0) bac | đi bộ | 58 |  |
| `GATE_33` | Hư Không Liệt Cốc (0,24) tay | Thái Cổ Chiến Trường (67,24) dong | đi bộ | 61 |  |
| `GATE_34` | Thái Cổ Chiến Trường (0,24) tay | Thiên Đô (59,17) dong | đi bộ | 61 | Vòng Vấn Đỉnh quay về kinh đô |
| `GATE_35` | Thiên Đô (0,17) tay | Huyết Hoang Chiến Vực (71,26) dong | đi bộ | 37 | Chiến Vực (PK tự do) |

### 2.1 Map nhiều tầng cao (`data/map_brief.csv`)

Mỗi map có 2–4 tầng cao (tầng 0 thấp nhất). Bảng `map_brief` ghi cho từng map: địa hình, mô tả từng tầng, số đảo nhỏ, số lối nối tầng (dốc, thang, cầu), tầng có linh mạch, khu quái ở tầng nào, thủ lĩnh bãi và tầng của nó, cặp tileset PixelLab (lower → upper, dùng **Terrain height** trong Create Tiles Pro). Khu quái trong `spawn.csv` có cột `tang`.

Luật chung:
- Hai tầng chỉ nối qua dốc, thang, cầu hoặc trận truyền tống nhỏ; không nhảy xuống vách.
- Tầng 0 không đi được (vực, nước độc, dung nham, biển mây, khe nứt) thì mọi khu quái nằm ở tầng 1–2.
- Đòn đánh không vượt tầng, trừ chiêu vùng tại điểm và đòn của quái bay.
- Linh mạch đặt ở tầng có ý nghĩa với bố cục (đỉnh núi, đáy vực, đảo giữa hồ).
- Thủ lĩnh bãi ở tầng cao nhất có khu quái, có lối nối riêng để người chơi thấy từ xa.

## 3. Truyền Tống Trận

| Nơi đặt | Đi được tới | Phí |
| --- | --- | --- |
| Hằng Nhạc Trấn (24,18) | 5 tông môn, Vương Gia Thôn, Lạc Hà Thành (từ Kết Đan), Thiên Đô (từ Hóa Thần) | Miễn phí về tông của mình; nơi khác 50 × (R+1) LT |
| Lạc Hà Thành (26,20) | 5 tông môn, Hằng Nhạc Trấn, Thiên Đô (từ Hóa Thần) | Như trên |
| Thiên Đô (30,22) | Mọi thành, 5 tông môn | Như trên |
| Mỗi tông môn (22,33) | Hằng Nhạc Trấn, Lạc Hà Thành, Thiên Đô | Miễn phí |
| Mỗi bãi quái | Không có trận. Dùng Truyền Tống Phù hoặc đi bộ | — |

- Người chơi chỉ vào được tông môn của **phái mình**, trừ ngày tông chiến (khu doanh trại riêng) và khi được mời làm khách (file 19).
- Truyền Tống Phù đưa tới bất kỳ map đã từng đến (lưu danh sách map đã khám phá).

## 3b. Trận pháp truyền tống thượng cổ (`NPC_COTRAN`, bản v5)

Trận cổ do tiền nhân để lại, đưa thẳng tới **bãi quái** xa (Truyền Tống Trận thường không đi tới bãi quái). Mục đích: tạo cảm giác tu tiên, và là chỗ tiêu linh thạch phẩm cao.

| Đích | Phí mỗi lượt (gợi ý, chưa chốt) | Mở từ |
| --- | --- | --- |
| Bãi Trúc Cơ, Kết Đan | 1 linh thạch trung phẩm (100 LT) | Trúc Cơ 1 |
| Bãi Nguyên Anh, Hóa Thần | 1 linh thạch thượng phẩm (10.000 LT) | Nguyên Anh 1 |
| Bãi Anh Biến, Vấn Đỉnh | 3 linh thạch thượng phẩm | Anh Biến 1 |
| Cổ trận ẩn (map bí mật, sau này) | 1 `MAT_CUCPHAM_LT` | Chưa mở ở GĐ1 |
| Vùng GĐ3 | Tiên ngọc | GĐ3 |

- Đặt ở Hằng Nhạc Trấn, Lạc Hà Thành, Thiên Đô (cạnh Truyền Tống Trận thường). Trừ linh thạch khóa trước.
- Chỉ đưa tới map người chơi **đã khám phá** và đủ cảnh giới. Đội trưởng đứng trong trận có thể đưa cả đội, mỗi người tự trả phí.
- Phí đọc từ `truyen_tong_co` trong `server_config.json` (file 25).
- VFX: vòng trận cổ màu đồng xanh sáng dần 1,5 giây rồi cột sáng.
- Trường hợp biên: thiếu phí thì nút xám và ghi thiếu bao nhiêu; map đích bảo trì/đóng thì báo và không trừ phí; đang trong trạng thái chiến đấu hoặc có sát khí đỏ thì không dùng được.

## 4. Khám phá

- Lần đầu vào một map: +tu vi bằng 5% tầng hiện tại, ghi vào **Sổ Khám Phá** (thành tựu, file 14).
- Mỗi bãi quái có 1–2 **điểm bí ẩn** ẩn trong góc khuất (ô `deco` có hiệu ứng lấp lánh nhẹ). Bấm vào nhận rương khám phá một lần duy nhất mỗi nhân vật. Tọa độ ghi trong dữ liệu map (`bi_an_x`, `bi_an_y`), không hiện trên bản đồ.
- Khám phá đủ mọi map của một vùng: danh hiệu "Du hành [tên vùng]".

## 5. Giao diện bản đồ

| Màn hình | Nội dung |
| --- | --- |
| `UI_MINIMAP` (góc trên phải HUD) | Map hiện tại thu nhỏ: chấm trắng là mình, xanh lá là đồng đội, vàng là NPC nhiệm vụ, đỏ là boss hoặc thủ lĩnh, xanh lam là cổng, vòng xanh là linh mạch |
| `UI_BANDO_MAP` (bấm minimap) | Map hiện tại cỡ lớn, có tên khu quái, NPC; chạm một điểm để **tự đi tới** |
| `UI_BANDO_THEGIOI` | Toàn Vân Châu Quốc chia vùng theo màu ở mục 1; map chưa đến thì phủ mây; map chưa đủ cảnh giới hiện ổ khóa; chạm map đã đến để tự đi tới hoặc dùng Truyền Tống Phù |

**Tự đi tới:** server tính đường ngắn nhất qua các cổng (đồ thị ở mục 2), nhân vật tự chạy, tự cưỡi tọa kỵ nếu có. Bị đánh hoặc bấm di chuyển thì dừng.

## 6. Tiêu chí hoàn thành

- [ ] Đồ thị kết nối map đúng mục 2, dùng chung cho cổng và tự đi tới.
- [ ] Truyền Tống Trận đúng điểm đến, phí, điều kiện cảnh giới và phái.
- [ ] Sổ Khám Phá, điểm bí ẩn mỗi nhân vật nhận 1 lần.
- [ ] Minimap, bản đồ map, bản đồ thế giới có mây và ổ khóa.
