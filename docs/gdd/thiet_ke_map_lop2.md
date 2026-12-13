# Thiết kế map lớp 2 – Tán Tu (13/12/2026, Q108)

> Cùng luật với `thiet_ke_map_lop1.md` (§0 luật M1–M9, §11 cách Claude Code làm map). Tọa độ ô 64×64 px, gốc (0,0) góc trên trái.
> **Dữ liệu:** `map.csv`, `map_brief.csv`, `spawn.csv`, `map_duong.csv`, `map_gate.csv`, `npc.csv`, `boss_dat.csv`, `map_luat.csv`, **`map_thong_so_lop2.csv`** (bảng vẽ).
> **Đổi tên theo truyện (Q108):** Thanh Thạch Cương → **Thiên Thủy Cương**; Huyết Thạch Hoang Nguyên → **Đằng Gia Hoang Nguyên**; Khô Mộc Lĩnh → **Thi Âm Lĩnh**; Ẩn Long Hồ → **Tu Ma Ngoại Hải** (hồ thành vịnh biển). ID giữ nguyên.

## 1. Đường đi lớp 2

```
Quyết Minh Cốc (lớp 1) ──cầu treo──► Thiên Thủy Cương (13–14) ──► Đằng Gia Hoang Nguyên (15–16) ──► Thi Âm Lĩnh (17–18)
      │ khe nứt (NPC, lv 15)                                    │ phó bản Đằng gia              │ cổ mộ Thi Âm   │ đèo Lạc Hà (lv 19)
      ▼                                                         ▼                               ▼                ▼
Vực Ngoại Chiến Trường (PK phe, 15–27)                 Hỏa Phần Hỏa Sơn (world boss, qua NPC ở Hằng Nhạc / Lạc Hà)   Lạc Hà Thành (hub Kết Đan)
                                                                                                                   │
                     ┌──────────────── vòng Kết Đan ─────────────────────────────────────────────────────────────┘
                     ▼
Vạn Độc Đầm (19–21) ─► Thiên Xà Cốc (22–23) ─► Lưu Hỏa Nguyên (24–25) ─► Tu Ma Ngoại Hải (26–27, PK tự do) ─► về Lạc Hà
   │ Đấu Tà Ma Điện        │ Kiếm Mộ Cốc                                   │ Cổ Thần Chi Địa: Thổ Hành, Cấm Chế Sơn
                                                                           │ thuyền Lão Hà → Hàn Băng Nguyên (lớp 3, khóa)
```

## 2. Chuẩn bãi và cân bằng

- Mọi bãi lớp 2: **16 quái, hồi 6 giây, bán kính 6** (như lớp 1). Trước v12 bãi lớp 2 dùng chung 1 bộ tọa độ mẫu và 12 quái / 8 giây: đã thay.
- `python tools/v11/can_bang_map_lop1.py docs/gdd/data --lop 2` phải mã thoát 0. Kết quả lúc đóng gói ở §5.


## Thiên Thủy Cương – `MAP_202` (60×45, 3 tầng, lv 13–14, vùng CO_DIEU_KIEN)

- **Gốc:** Truyện ch.73 (đường tới Thiên Thủy Thành); tên đồi tự đặt ⚠
- **Bố cục:** Đường núi đá xanh từ Quyết Minh Cốc lên phía Bắc, nơi xa thấy Thiên Thủy Thành (ch.73). Map đầu tiên "đi ra thế giới" sau Hằng Nhạc.
- **Tầng:** 0 = Lòng hang (tinh anh); 1 = Đồi đá thấp, đường núi; 2 = Mỏm đá cao nhìn thấy Thiên Thủy Thành ở nền xa
- **Bãi quái:** A (12,34) tầng 1 – Thanh Thạch Hầu; B (12,12) tầng 2 – Nham Thử; C (48,34) tầng 1 – Thanh Thạch Hầu; D (47,9) tầng 2 – Nham Thử; thủ lĩnh **Thạch Hầu Đại Thánh** tầng 2
- **Cổng:** GATE_09 (59,22), GATE_08 (30,44), GATE_37 (30,0)
- **NPC:** Thạch Đồng (27,3)
- **Boss:** Mắt trận Tỏa Quốc Đại Trận (32,24, SU_KIEN)
- **Vẽ:** tileset TS_ND; màu #9A948A #6E6A63 #6B8E4E #9AB8CC #3FA9F5; lớp phủ Không; landmark `OBJ_202_THIENTHUY_XA`, `OBJ_202_HANG_DA`, `OBJ_202_COT_MOC`; tile cần vẽ: đồi đá xanh lô nhô; miệng hang; đường núi đá dăm; bụi cây thấp; không khí: Gió nhẹ, mây trôi; Thiên Thủy Thành mờ ở nền xa phía Bắc
- **Bí mật (M7):** Hang đá khuất dưới mỏm Tây Bắc (vào bằng bậc khuất sau bụi): rương nhỏ + mảnh truyện "tin Hằng Nhạc".

## Đằng Gia Hoang Nguyên – `MAP_203` (60×45, 2 tầng, lv 15–16, vùng CO_DIEU_KIEN)

- **Gốc:** Truyện ch.78, 103 (Đằng Gia Thành, phục kích Đằng Lệ)
- **Bố cục:** Hoang nguyên đá đỏ quanh Đằng Gia Thành (ch.78): trạm gác Đằng gia bỏ hoang ở giữa, rừng cột đá đỏ phía Đông nơi đoàn xe Đằng Lệ đi qua (cửa phó bản B201).
- **Tầng:** 0 = Lòng chảo cát; 1 = Cao nguyên đá đỏ, trạm gác Đằng gia bỏ hoang
- **Bãi quái:** A (14,10) tầng 1 – Huyết Nha Ngưu; B (45,10) tầng 1 – Sa Mạc Yêu; C (14,36) tầng 0 – Huyết Nha Ngưu; D (46,36) tầng 0 – Sa Mạc Yêu; thủ lĩnh **Huyết Ngưu Ma** tầng 1
- **Cổng:** GATE_10 (59,22), GATE_09 (0,22), GATE_39 (30,0)
- **NPC:** Sa Mạc Lạc Đà Khách (27,3), Vương gia thôn dân chạy nạn (52,8)
- **Boss:** Mắt trận Tỏa Quốc Đại Trận (30,20, SU_KIEN)
- **Vẽ:** tileset TS_DL; màu #C8372D #A0703C #D9B26F #6E6A63 #FFE08A; lớp phủ Nắng gắt 10%; landmark `OBJ_203_TRAM_GAC`, `OBJ_203_RUNG_DA`, `OBJ_203_CO_DANG`; tile cần vẽ: cát đỏ; đá đỏ bậc thấp; rừng cột đá đỏ; bụi gai; không khí: Bụi cát bay, hơi nóng rung nhẹ
- **Bí mật (M7):** Khe giữa hai cột đá đỏ phía Đông Bắc: bia khắc tên người Vương gia thôn (mảnh truyện).

## Thi Âm Lĩnh – `MAP_204` (60×45, 3 tầng, lv 17–18, vùng CO_DIEU_KIEN)

- **Gốc:** Truyện ch.92–94 (Thi Âm Tông)
- **Bố cục:** Đất Thi Âm Tông (ch.92–94): đồi cây khô ba bậc, thung xương thú, bia đá và cờ hồn. Cửa cổ mộ ở cuối đường gần cổng Đông.
- **Tầng:** 0 = Thung xương thú; 1 = Sườn cây khô, mộ đá; 2 = Đỉnh đồi gió, cổng cổ mộ
- **Bãi quái:** A (12,36) tầng 0 – Khô Lâu Binh; B (30,9) tầng 1 – Thi Nha; C (47,35) tầng 2 – Khô Lâu Binh; D (50,9) tầng 1 – Thi Nha; thủ lĩnh **Khô Lâu Tướng Quân** tầng 2
- **Cổng:** GATE_11 (59,22), GATE_10 (0,22)
- **NPC:** Thu Cốt Bà (3,25), Cửa Cổ Mộ Thi Âm (54,26)
- **Boss:** Mắt trận Tỏa Quốc Đại Trận (26,26, SU_KIEN)
- **Vẽ:** tileset TS_ND; màu #4A4741 #6E6A63 #3F1F66 #7A3FBF #C9C3B8; lớp phủ Tím xám 20%; landmark `OBJ_204_BIA_THIAM`, `OBJ_204_CO_HON`, `OBJ_204_CUA_MO`; tile cần vẽ: cây khô; thung xương thú; mộ đá; đất xám nứt; không khí: Quạ kêu, sương tím sát đất
- **Bí mật (M7):** Ngôi mộ nhỏ không bia trên đỉnh đồi gió: rương + mảnh truyện Thi Âm Tông.

## Vực Ngoại Chiến Trường – `MAP_802` (64×48, 3 tầng, lv 15–27, vùng PHE)

- **Gốc:** Truyện ch.118–125 (du hồn, hắc phong, xác pháp bảo)
- **Bố cục:** Không gian vỡ ngoài khe nứt Quyết Minh (ch.118–125): đảo đá trôi trên hư không, hắc phong thổi theo đợt 60 giây, du hồn khắp nơi, xác pháp bảo cắm đá. Hai doanh trại phe ở hai đầu, đài trung tâm là hang Du Hồn Vương.
- **Tầng:** 0 = Hư không (không đi, rơi = về doanh trại); 1 = Đảo đá lớn: doanh trại 2 phe, 4 bãi du hồn; 2 = Đài trung tâm: hang Du Hồn Vương, xác pháp bảo cắm đá
- **Bãi quái:** A (18,12) tầng 1 – Du Hồn; B (46,12) tầng 1 – Du Hồn; C (18,36) tầng 1 – Hắc Phong Linh; D (46,36) tầng 1 – Hắc Phong Linh
- **NPC:** Tướng hồn Vực Ngoại (32,30)
- **Boss:** Du Hồn Vương (32,22, LICH), Tướng quân Hỏa Phần / Tuyên Vũ (6,24, LICH), Tướng quân Hỏa Phần / Tuyên Vũ (58,24, LICH)
- **Vẽ:** tileset TS_ND; màu #1B1B24 #3F1F66 #6B4C9A #4E4A5E #D9B8FF; lớp phủ Tím tối 30%; landmark `OBJ_802_XAC_PHAP_BAO`, `OBJ_802_HANG_DU_HON`, `OBJ_802_CO_HOA_PHAN`, `OBJ_802_CO_TUYEN_VU`; tile cần vẽ: đảo đá trôi; vách hư không; cầu đá vỡ; không khí: Hắc phong theo đợt 60 giây, du hồn mờ trôi nền xa
- **Bí mật (M7):** Mảnh đảo nhỏ phía Bắc chỉ tới được khi hắc phong thổi đúng hướng (đứng ở mép đảo Bắc lúc gió): xác pháp bảo hiếm.

## Đằng Gia Phục Kích – `MAP_911` (40×30, 2 tầng, lv 15–18, vùng AN_TOAN)

- **Gốc:** Truyện ch.103
- **Bố cục:** Hẻm đá đỏ có đường xe chạy giữa; hai bên gờ đá có 8 bụi nấp. Đoàn xe Đằng Lệ đi từ Tây sang Đông.
- **Tầng:** 0 = Hẻm đá (đường xe); 1 = Gờ đá có bụi nấp hai bên
- **Boss:** Đằng Lệ (đích tôn Đằng gia) (20,15, PHO_BAN)
- **Vẽ:** tileset TS_DL; màu #C8372D #A0703C #6E6A63 #2E7D32 #FFE08A; lớp phủ Nắng chiều 15%; landmark `OBJ_911_XE_DANG`, `OBJ_911_BUI_NAP`; tile cần vẽ: hẻm đá; bụi rậm nấp; không khí: Tiếng xe ngựa, bụi

## Thi Âm Cổ Mộ – `MAP_912` (40×30, 2 tầng, lv 17–18, vùng AN_TOAN)

- **Gốc:** Truyện ch.92–94
- **Bố cục:** Cổ mộ dưới đất: hành lang quan tài dẫn vào sảnh thi vương có 4 quan tài đá ở 4 góc.
- **Tầng:** 0 = Hành lang mộ; 1 = Sảnh thi vương có 4 quan tài đá
- **Boss:** Thi vương Thi Âm Tông (20,10, PHO_BAN)
- **Vẽ:** tileset TS_ND; màu #1B1B24 #3F1F66 #4A4741 #C9C3B8 #7A3FBF; lớp phủ Tối 35%; landmark `OBJ_912_QUAN_TAI`, `OBJ_912_HON_DANG`; tile cần vẽ: sàn đá mộ; vách mộ; quan tài đá; không khí: Lửa hồn xanh tím chập chờn

## Hỏa Phần Hỏa Sơn – `MAP_920` (48×36, 2 tầng, lv 16–27, vùng AN_TOAN)

- **Gốc:** Truyện ch.127–133 (núi lửa, Hỏa Thú lão tổ)
- **Bố cục:** Miệng núi lửa Hỏa Phần: hồ dung nham giữa, vành đá là sân đấu, 6 miệng phun quanh vành.
- **Tầng:** 0 = Hồ dung nham (không đi); 1 = Vành miệng núi lửa – sân đấu
- **Boss:** Hỏa Thú lão tổ (24,14, LICH)
- **Vẽ:** tileset TS_DL; màu #1B1B24 #C8372D #F28C28 #FFE08A #4A4741; lớp phủ Đỏ 20%; landmark `OBJ_920_MIENG_LUA`, `OBJ_920_COT_NHAM`; tile cần vẽ: đá đen nứt đỏ; hồ dung nham (4 frame); không khí: Tro bay, mặt đất rung theo nhịp phun

## Lạc Hà Thành – `MAP_008` (52×40, 2 tầng, lv 19–36, vùng AN_TOAN)

- **Gốc:** Thành ven Ngoại Hải Tu Ma Hải; trận truyền tống cổ (ch.140); tên thành tự đặt ⚠
- **Bố cục:** Thành ven Ngoại Hải (tên tự đặt ⚠): phố lát đá, tường thành, bến cảng gỗ, **trận truyền tống cổ** (ch.140). Hub lớp 2 phần Kết Đan.
- **Tầng:** 0 = Hào nước và cổng thành; 1 = Nội thành
- **Cổng:** GATE_12 (26,39), GATE_17 (26,0), GATE_11 (0,20), GATE_16 (51,20)
- **NPC:** Truyền Tống Sứ (26,18), Gia Tộc Điện Quản Sự (26,6), Luận Kiếm Đài Quản Sự (44,20), Tạp hóa (8,22), Luyện Khí Sư (8,28), Thủ Kho (12,12), Vạn Bảo Lâu (6,18), Bảng Truy Nã (32,22), Ngũ Hành Huyễn Cảnh Sứ (40,30), Dược Sư Lạc Hà (16,30), Cổ Trận Thủ (28,18), Nguyệt Lão (36,10), Hỏa Phần Sứ (30,26)
- **Vẽ:** tileset TS_TM; màu #9A948A #7A2E2E #2F4858 #1F6FB2 #FFE08A; lớp phủ Hoàng hôn 10%; landmark `OBJ_008_TRAN_CO`, `OBJ_008_THAP_CANH`, `OBJ_008_BEN_CANG`; tile cần vẽ: phố lát đá; tường thành; bến cảng gỗ; không khí: Ráng chiều, chim biển
- **Bí mật (M7):** Tháp canh biển: leo bậc trong tháp, ngắm Tu Ma Hải, rương 1 lần.

## Vạn Độc Đầm – `MAP_301` (64×48, 3 tầng, lv 19–21, vùng CO_DIEU_KIEN)

- **Gốc:** Truyện ch.141 (Đấu Tà Phái, ma đạo Ngoại Hải); tên đầm tự đặt ⚠
- **Bố cục:** Đầm độc ven biển Ngoại Hải Tu Ma Hải; ma điện Đấu Tà Phái đen đỏ nổi giữa đầm, nối bằng cầu gỗ (ch.141). Nước độc −1% HP/giây.
- **Tầng:** 0 = Nước độc (−1% HP/giây); 1 = Gò đất (4 khu quái, 3 đảo); 2 = Gò lớn giữa đầm có linh mạch
- **Bãi quái:** A (12,12) tầng 1 – Độc Giải; B (12,37) tầng 2 – Yêu Xà; C (34,38) tầng 1 – Độc Giải; D (52,9) tầng 2 – Yêu Xà; thủ lĩnh **Vạn Độc Giải Vương** tầng 2
- **Cổng:** GATE_13 (63,24), GATE_12 (32,0)
- **NPC:** Độc Y Tán Nhân (29,3), Ma tu canh cửa Đấu Tà (38,27)
- **Vẽ:** tileset TS_DL; màu #2E473B #488B8F #6B8E4E #7A3FBF #4A4741; lớp phủ Xanh độc 15%; landmark `OBJ_301_CAU_GO`, `OBJ_301_MA_DIEN_XA`, `OBJ_301_BONG_DOC`; tile cần vẽ: nước độc (4 frame); bùn; gò cỏ; lau sậy; không khí: Bong bóng độc nổ lách tách, sương xanh
- **Bí mật (M7):** Gò đất nhỏ sau lau sậy phía Tây Nam: xác tu sĩ bị hút máu + mảnh truyện.

## Đấu Tà Ma Điện – `MAP_913` (40×30, 2 tầng, lv 20–27, vùng AN_TOAN)

- **Gốc:** Truyện ch.141
- **Bố cục:** Ma điện giữa đầm: sàn huyết trận tròn, 4 cột huyết ở 4 góc.
- **Tầng:** 0 = Đầm độc quanh điện (không đi); 1 = Sàn điện, 4 cột huyết trận
- **Boss:** Chưởng môn Đấu Tà Phái (20,15, PHO_BAN)
- **Vẽ:** tileset TS_DL; màu #2B2523 #7A2E2E #C8372D #3F1F66 #4A4741; lớp phủ Đỏ tối 25%; landmark `OBJ_913_COT_HUYET`, `OBJ_913_HUYET_TRAN`; tile cần vẽ: sàn đá đen huyết văn; bùn độc; không khí: Huyết khí bốc từ sàn

## Thiên Xà Cốc – `MAP_302` (64×48, 3 tầng, lv 22–23, vùng CO_DIEU_KIEN)

- **Gốc:** Ngoại Hải Tu Ma Hải (ma tu); kiếm linh ~ch.160 ⚠; tên cốc tự đặt
- **Bố cục:** Thung lũng đá rắn cuộn, ma tu qua lại; lối vào Kiếm Mộ Cốc có hai thanh kiếm đá bắt chéo. Thanh kiếm gãy biết nói chờ ở cửa.
- **Tầng:** 0 = Lòng thung; 1 = Bậc đá rắn cuộn; 2 = Đá cao hình đầu rắn
- **Bãi quái:** A (12,39) tầng 0 – Xà Nhân; B (42,38) tầng 1 – Thạch Mãng; C (52,14) tầng 2 – Xà Nhân; D (12,10) tầng 1 – Thạch Mãng; thủ lĩnh **Xà Nhân Tộc Trưởng** tầng 2
- **Cổng:** GATE_14 (32,0), GATE_13 (0,24)
- **NPC:** Xà Mẫu Đệ Tử Phản Bội (3,21), Thanh kiếm gãy biết nói (28,26)
- **Vẽ:** tileset TS_ND; màu #6E6A63 #4A4741 #2E473B #5A6B7A #9A948A; lớp phủ Không; landmark `OBJ_302_DA_DAU_RAN`, `OBJ_302_CUA_KIEM_MO`, `OBJ_302_XAC_RAN`; tile cần vẽ: đá xám rắn cuộn; bậc đá; vách thung; không khí: Gió rít qua khe đá
- **Bí mật (M7):** Hốc đá trong miệng tảng đầu rắn: rương + câu chửi ẩn của kiếm linh.

## Kiếm Mộ Cốc – `MAP_914` (40×30, 2 tầng, lv 23–27, vùng AN_TOAN)

- **Gốc:** ~ch.160 (kiếm linh kiểu Hứa Lập Quốc) ⚠
- **Bố cục:** Thung lũng mộ kiếm: nghìn kiếm gãy cắm đất, bệ kiếm lớn ở giữa.
- **Tầng:** 0 = Thung mộ kiếm; 1 = Bệ kiếm lớn giữa thung
- **Boss:** Ma hồn kiếm linh (20,12, PHO_BAN)
- **Vẽ:** tileset TS_ND; màu #6E6A63 #9A948A #5A6B7A #E8C547 #4A4741; lớp phủ Xám lạnh 15%; landmark `OBJ_914_KIEM_GAY`, `OBJ_914_KIEM_LON`; tile cần vẽ: đất xám; kiếm gãy cắm đất; không khí: Kiếm khẽ ngân khi đến gần

## Lưu Hỏa Nguyên – `MAP_303` (64×48, 3 tầng, lv 24–25, vùng CO_DIEU_KIEN)

- **Gốc:** Ngoại Hải (đảo núi lửa) ⚠; điểm địa hỏa Q85
- **Bố cục:** Đồng đá nứt có khe dung nham, gò đá núi lửa; **điểm địa hỏa** (luyện đan cực phẩm, Q85) ở giữa đường.
- **Tầng:** 0 = Khe dung nham (không đi); 1 = Đồng đá nứt; 2 = Gò đá núi lửa
- **Bãi quái:** A (48,38) tầng 1 – Hỏa Linh; B (50,12) tầng 2 – Nham Tương Thú; C (26,9) tầng 1 – Hỏa Linh; D (12,38) tầng 2 – Nham Tương Thú; thủ lĩnh **Nham Tương Cự Thú** tầng 2
- **Cổng:** GATE_15 (0,24), GATE_14 (32,47)
- **NPC:** Nham Thạch Lão Hán (29,44)
- **Vẽ:** tileset TS_DL; màu #1B1B24 #4A4741 #C8372D #F28C28 #FFE08A; lớp phủ Đỏ nóng 15%; landmark `OBJ_303_DIA_HOA`, `OBJ_303_MIENG_NUI`, `OBJ_303_COT_NHAM`; tile cần vẽ: đá đen nứt đỏ; khe dung nham (4 frame); gò đá núi lửa; không khí: Tro bay, hơi nóng
- **Bí mật (M7):** Bậc đá nguội dẫn xuống sát khe dung nham phía Đông Nam: hỏa chủng nhỏ (1 lần).

## Tu Ma Ngoại Hải – `MAP_304` (64×48, 3 tầng, lv 26–27, vùng TU_DO)

- **Gốc:** Truyện ch.140–151 (Tu Ma Hải, Vạn Ma truy sát lệnh); đảo chủ [LAI Q73]
- **Bố cục:** Vịnh biển Ngoại Hải: bờ cát, rạn đá, đảo giữa có miếu hải yêu (B303). **Vùng PK tự do đầu tiên** (Q21). Bến thuyền Lão Hà sang Hàn Băng Nguyên (lớp 3). Lão quái Nội Hải đứng ở đầu cầu đá ra đảo.
- **Tầng:** 0 = Mặt biển (không đi, thuyền/phi kiếm); 1 = Bờ cát và rạn đá (4 khu); 2 = Đảo giữa vịnh: miếu hải yêu, linh mạch
- **Bãi quái:** A (12,9) tầng 1 – Thủy Quái; B (55,38) tầng 1 – Long Quy; C (12,39) tầng 1 – Thủy Quái; D (55,9) tầng 1 – Long Quy; thủ lĩnh **Long Quy Lão Tổ** tầng 2
- **Cổng:** GATE_16 (0,24), GATE_18 (32,0), GATE_15 (63,24)
- **NPC:** Thuyền Phu Lão Hà (20,30), Ngư Ông Long Hồ (60,21), Lão Quái Nội Hải (34,28)
- **Boss:** Đảo chủ hải yêu (32,24, LICH), Bát Cực Ma Quân (hình chiếu truy sát) (0,0, THEO_NGUOI)
- **Vẽ:** tileset TS_DL; màu #1F6FB2 #3FA9F5 #D9B26F #6E6A63 #488B8F; lớp phủ Không; landmark `OBJ_304_MIEU_DAO`, `OBJ_304_BEN_THUYEN`, `OBJ_304_THUYEN_MA_TU`; tile cần vẽ: mặt biển (4 frame); bờ cát; rạn đá; đảo cỏ; không khí: Sóng vỗ, chim biển, thuyền ma tu trôi xa
- **Bí mật (M7):** Mộ tướng hồn ở bờ Tây (nhiệm vụ `QST_TH_2`).

## Thổ Hành Chi Địa – `MAP_921` (48×48, 2 tầng, lv 25–27, vùng AN_TOAN)

- **Gốc:** Truyện ch.168–172 (xác Cổ Thần Đồ Tư)
- **Bố cục:** Thổ Hành Chi Địa trong xác Cổ Thần: sàn ô đất 6×6 giữa map, cột xương khổng lồ quanh.
- **Tầng:** 0 = Vực sâu dưới ô sụp; 1 = Sàn ô đất 6×6
- **Boss:** Khôi lỗi Thổ Hành (24,24, PHO_BAN)
- **Vẽ:** tileset TS_ND; màu #A0703C #D9B26F #6B4423 #C9C3B8 #1B1B24; lớp phủ Vàng đất 15%; landmark `OBJ_921_COT_XUONG`, `OBJ_921_O_SUP`; tile cần vẽ: ô đất vuông; vực; cột xương khổng lồ; không khí: Bụi đất rơi từ trần

## Cấm Chế Sơn – `MAP_922` (48×48, 2 tầng, lv 26–27, vùng AN_TOAN)

- **Gốc:** Truyện ch.178–179
- **Bố cục:** Cấm Chế Sơn: mê cung 5 vòng màn cấm chế, 4 trận nhãn ở 4 góc, đài tâm.
- **Tầng:** 0 = Mê cung (vách cấm chế); 1 = Đài tâm
- **Boss:** Trận linh Cấm Chế Sơn (24,24, PHO_BAN)
- **Vẽ:** tileset TS_ND; màu #4E4A5E #6E6A63 #E8C547 #3FA9F5 #1B1B24; lớp phủ Xanh lam 15%; landmark `OBJ_922_MAN_CAM_CHE`, `OBJ_922_TRAN_TAM`; tile cần vẽ: đá xám; màn cấm chế (4 frame); không khí: Trận văn vàng chạy trên vách

## Hậu Thổ Tông – `MAP_004` (56×44, 4 tầng, lv 1–63, vùng AN_TOAN)

- **Gốc:** Tông ngũ hành (Q20); gốc Hằng Nhạc Phái phim tập 1–24
- **Bố cục:** Hậu Thổ Tông: lòng núi khoét bậc, các tầng là hang lớn mở trời; 13 khu chức năng theo `sect_zone.csv` (như 3 tông lớp 1).
- **Tầng:** 0 = Cửa đá trượt (sơn môn), quảng trường hang, cổng Thạch Đạo phía nam; 1 = Diễn Võ Trường hang đá, Truyền Công Điện, Thạch Phường, Chính Điện cột khắc trận văn; 2 = Tàng Kinh Các trong vách, cửa Động Phủ, Trận Đài Cửu Cung
- **Cổng:** GATE_37 (44,43)
- **Vẽ:** tileset TS_TM; màu #A0703C #6B4423 #6E6A63 #2F4858 #FFE08A; lớp phủ Vàng đất 10%; landmark `BLD_THO_LAUCHUONG`, `BLD_THO_TAPVU`; tile cần vẽ: sàn hang đá; bậc khoét núi; trận văn khắc; không khí: Bụi đá lơ lửng trong tia nắng
- **Bí mật (M7):** Theo `sect_zone.csv`.

## Thanh Mộc Cốc – `MAP_007` (56×44, 4 tầng, lv 1–63, vùng AN_TOAN)

- **Gốc:** Tông ngũ hành (Q20)
- **Bố cục:** Thanh Mộc Cốc: thung lũng cổ thụ, rễ khổng lồ tạo bậc, nhà gỗ trên rễ và tán; 13 khu chức năng theo `sect_zone.csv`.
- **Tầng:** 0 = Cổng rễ (sơn môn), quảng trường cỏ, lối Rễ Ẩn Lộ phía tây; 1 = Diễn Võ Trường bãi cỏ, Truyền Công Điện, Dược Viên (linh điền tông), Chính Điện gỗ; 2 = Tàng Kinh Các trong thân cây, cửa Động Phủ, Vạn Mộc Linh Thụ
- **Cổng:** GATE_40 (0,35)
- **Vẽ:** tileset TS_TM; màu #2E7D32 #4CAF50 #6B4423 #2F4858 #FFE08A; lớp phủ Xanh lá 10%; landmark `BLD_MOC_LAUCHUONG`, `BLD_MOC_TAPVU`; tile cần vẽ: cỏ thung; rễ khổng lồ; cầu dây leo; không khí: Lá rơi, đom đóm
- **Bí mật (M7):** Theo `sect_zone.csv`.

## Cổ Thôn Hoang Phế – `MAP_V01` (50×50, 2 tầng, lv 10–36, vùng AN_TOAN)

- **Gốc:** Map vé linh thạch (Q95), không có gốc truyện
- **Bố cục:** Thôn cổ hoang phế (map vé linh thạch, Q95), sương xám, quái quỷ hóa đổi cấp theo tầng vé (T1 Trúc Cơ, T2 Kết Đan, T3 Nguyên Anh: level quái = 14 / 23 / 32, chỉ số theo công thức file 06 §4 × 1,3).
- **Tầng:** 0 = Đường làng sụt lún; 1 = Nền nhà đổ, giếng cạn
- **Bãi quái:** A (12,12) tầng 1 – Quỷ Thôn Dân; B (38,12) tầng 1 – Quỷ Khuyển; C (12,36) tầng 0 – Quỷ Khuyển; D (38,36) tầng 0 – Quỷ Thôn Dân
- **Vẽ:** tileset TS_DQ; màu #6E6A63 #4A4741 #6B4423 #9AB8CC #3F1F66; lớp phủ Xám sương 25%; landmark `OBJ_V01_GIENG_CAN`, `OBJ_V01_MIEU_DO`; tile cần vẽ: nhà đổ; đường làng sụt; giếng cạn; không khí: Sương xám, đèn ma xa
- **Bí mật (M7):** Giếng cạn: thả dây xuống, rương 1 lần mỗi vé.

## Đan Phòng Hậu Viện – `MAP_910` (32×24, 1 tầng, lv 5–9, vùng AN_TOAN)

- **Gốc:** Truyện ch.1–71 (đệ tử ký danh, đan phòng Hằng Nhạc)
- **Bố cục:** Hậu viện đan phòng Hằng Nhạc: sân gạch, lò đan lớn, giá thuốc (lớp 1, B101).
- **Tầng:** 0 = Sân đan phòng; 1 = 
- **Boss:** Sư huynh ký danh tham đan (20,12, PHO_BAN)
- **Vẽ:** tileset TS_TM; màu #9A948A #7A2E2E #2F4858 #B8902A #E6E6E6; lớp phủ Không; landmark `OBJ_910_LO_DAN`, `OBJ_910_GIA_THUOC`; tile cần vẽ: sân gạch; bậc đá; chậu thuốc; không khí: Khói lò đan bốc nhẹ

## 5. Kết quả cân bằng lúc đóng gói

## Cân bằng map lớp 2 (9 map có bãi quái)

### 1. Cung quái mỗi bãi

| Map | Bãi | Quái | Hồi (giây) | Bán kính | Người khi khu đầy | Còn % tốc đánh một mình | Dồn ×1,5 | Đạt |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| MAP_202 | A | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_202 | B | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_202 | C | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_202 | D | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_203 | A | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_203 | B | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_203 | C | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_203 | D | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_204 | A | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_204 | B | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_204 | C | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_204 | D | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_301 | A | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_301 | B | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_301 | C | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_301 | D | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_302 | A | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_302 | B | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_302 | C | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_302 | D | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_303 | A | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_303 | B | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_303 | C | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_303 | D | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_304 | A | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_304 | B | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_304 | C | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_304 | D | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_V01 | A | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_V01 | B | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_V01 | C | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_V01 | D | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_802 | A | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_802 | B | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_802 | C | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |
| MAP_802 | D | 16 | 6 | 6 | 6 | 76% | 52% | ✓ |

### 1b. Luật vị trí

- ✓ Mọi bãi đạt 5 luật vị trí

### 2. Đi bộ (4 ô/giây; cổng↔cổng nhân 1,3 vì đường uốn)

| Map | Cổng | Bãi gần nhất | Giây tới bãi | Cổng xa nhất | Giây cổng↔cổng |
| --- | --- | --- | --- | --- | --- |
| MAP_202 | GATE_09 | C | 3 | GATE_08 | 12 |
| MAP_202 | GATE_08 | A | 4 | GATE_37 | 14 |
| MAP_202 | GATE_37 | D | 3 | GATE_08 | 14 |
| MAP_203 | GATE_10 | B | 3 | GATE_09 | 19 |
| MAP_203 | GATE_09 | A | 3 | GATE_10 | 19 |
| MAP_203 | GATE_39 | B | 3 | GATE_09 | 12 |
| MAP_204 | GATE_11 | D | 2 | GATE_10 | 19 |
| MAP_204 | GATE_10 | A | 3 | GATE_11 | 19 |
| MAP_301 | GATE_13 | D | 3 | GATE_12 | 13 |
| MAP_301 | GATE_12 | D | 4 | GATE_13 | 13 |
| MAP_302 | GATE_14 | D | 4 | GATE_13 | 13 |
| MAP_302 | GATE_13 | D | 3 | GATE_14 | 13 |
| MAP_303 | GATE_15 | D | 3 | GATE_14 | 13 |
| MAP_303 | GATE_14 | A | 3 | GATE_15 | 13 |
| MAP_304 | GATE_16 | A | 3 | GATE_15 | 20 |
| MAP_304 | GATE_18 | A | 4 | GATE_16 | 13 |
| MAP_304 | GATE_15 | B | 3 | GATE_16 | 20 |
| MAP_008 | GATE_12 | – | 0 | GATE_17 | 13 |
| MAP_008 | GATE_17 | – | 0 | GATE_12 | 13 |
| MAP_008 | GATE_11 | – | 0 | GATE_16 | 17 |
| MAP_008 | GATE_16 | – | 0 | GATE_11 | 17 |

### 3. Thời gian ở map

| Map | Level | Tu vi cần | GQĐ (2.000/GQĐ) | Quái phải hạ (50% tu vi) | Tu vi/con |
| --- | --- | --- | --- | --- | --- |
| MAP_202 Thiên Thủy Cương | 13–14 | 88.400 | 14.7 | 4.653 | 10 |
| MAP_203 Đằng Gia Hoang Nguyên | 15–16 | 116.900 | 19.5 | 5.845 | 10 |
| MAP_204 Thi Âm Lĩnh | 17–18 | 154.600 | 25.8 | 7.027 | 11 |
| MAP_301 Vạn Độc Đầm | 19–21 | 469.000 | 31.2 | 10.659 | 22 |
| MAP_302 Thiên Xà Cốc | 22–23 | 441.000 | 29.4 | 9.383 | 24 |
| MAP_303 Lưu Hỏa Nguyên | 24–25 | 585.000 | 39.0 | 11.471 | 26 |
| MAP_304 Tu Ma Ngoại Hải | 26–27 | 772.000 | 51.4 | 14.036 | 28 |

TỔNG: 0 bãi trượt cung quái, 0 lỗi vị trí


## 6. Bảng thông số vẽ (nguồn `data/map_thong_so_lop2.csv`)

Gồm 25 map lớp 2 + 3 tông lớp 1 còn thiếu (Kim, Hỏa, Thủy) + `MAP_910` lớp 1. Mọi landmark mới có dòng `OBJ_*` / `BLD_*` trong `asset_list.csv` (56 dòng v12). Màu chỉ trong bảng 40 + 6 màu môi trường (file 22 §1.2).
