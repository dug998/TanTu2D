# 47 – Hệ thống mới v10

> Nguồn: `thien_kiep.csv`, `kiep_sim.csv`, `ket_dan_pham.csv`, `chieu_van.csv`, `chieu_khieu.csv`, `doat_bao_rule.csv`, `lich_ngay.csv`, `outfit` (cột `trang_thai_art`, `du_phong`, `giai_doan`).

## 1. Thiên Kiếp – đổi công thức (v10)
- Sát thương sét = `k × máu gốc của chính bạn × ngẫu nhiên(0,6–1,8)`, **bỏ qua phòng thủ**. Lý do: công thức cũ theo phòng thủ làm Kim qua 24%, Thổ 100%.
- Đồ chuẩn bị nerf: Hộ Mạch Đan +12% → **+6% máu**; Hộ Tâm Đan 2% → **1%/đợt**; Tị Lôi Phù 2 → **1 lá**; linh mạch/hộ pháp −5% sét.
- `k` tìm bằng chia đôi cho tỉ lệ qua sét có chuẩn bị = 70% (83% ở kiếp có Tâm Ma) – bảng chỉnh: `kiep_tune_log.csv`.

## 2. Tâm Ma Kiếp (đợt 7, từ Nguyên Anh)
Đấu bóng của chính mình trong tâm cảnh: **máu đầy cả 2 bên**, bóng mạnh ×`tam_ma_hs` cộng thêm 30% phần máu bạn đã mất ở 6 đợt sét; không có vòng thu hẹp; 60 giây; hết giờ xử theo % máu còn (v10.1: hòa thì so % sát thương – xem dưới). AI: `AI_TAMMA` (dùng đúng bộ chiêu của bạn). Thẻ Định Tâm: bóng −8%.

Hệ số bóng riêng (phái, kiếp): `tam_ma_phai.csv` – chỉnh bằng mô phỏng để mọi phái thắng Tâm Ma ≈ 87%. Server: hệ số bóng = `tam_ma_hs_bp × he_so_bong_bp / 10000`.
**Luật tâm cảnh (v10.1, chốt thiết kế):** (1) hồi máu/khiên của người chơi ×0,5; (2) bóng chỉ chép chiêu gây sát thương và khống chế, **không chép hồi máu/khiên**; (3) từ giây 20 Tâm Hỏa đốt cả hai 1,5% máu tối đa/giây; (4) hết 60 giây: ai còn nhiều % máu hơn thắng, **hòa thì so % sát thương đã gây** – không còn "hòa = thắng".
Vì sao: gương phái Mộc trước kéo hết giờ với máu đầy nên luôn thắng (bóng chạm trần ×2,6). Mô phỏng 1D cho kết quả 0/1 theo ai ra khống chế trước nên **chưa dùng để chỉnh hệ số** – `tam_ma_phai.csv` giữ số v10; hệ số Mộc chốt bằng chơi thử thật ở kiếp Nguyên Anh (test Tết Dương), mục tiêu 80–90% như 4 phái kia.

| Lên | Có chuẩn bị | Không chuẩn bị | Thắng Tâm Ma khi qua sét | Có chuẩn bị Kim/Thổ/Hỏa/Thủy/Mộc |
|---|---|---|---|---|
| Trúc Cơ | 67% | 16% | – | 66% / 68% / 69% / 63% / 71% |
| Kết Đan | 67% | 16% | – | 66% / 68% / 69% / 63% / 71% |
| Nguyên Anh | 68% | 16% | 92% | 68% / 64% / 67% / 68% / 76% |
| Hóa Thần | 70% | 20% | 90% | 73% / 69% / 63% / 63% / 79% |
| Anh Biến | 66% | 18% | 87% | 71% / 62% / 56% / 63% / 79% |
| Vấn Đỉnh | 66% | 17% | 88% | 69% / 66% / 59% / 61% / 78% |

## 3. Phẩm Kết Đan
Phẩm theo % máu còn sau kiếp Kết Đan, ngưỡng theo phân vị mô phỏng.

| Phẩm | Máu còn ≥ % | Máu tối đa vĩnh viễn | Thiên tượng | Thông báo server | Độ lại |
|---|---|---|---|---|---|
| 1 | 41.9 | +3% | COS_TT_1 | 1 | 1 lần, nhiệm vụ QST_TAYDAN ở Nguyên Anh |
| 2 | 37.4 | +2.5% | COS_TT_2 | 0 | 1 lần, nhiệm vụ QST_TAYDAN ở Nguyên Anh |
| 3 | 33.5 | +2% | COS_TT_3 | 0 | 1 lần, nhiệm vụ QST_TAYDAN ở Nguyên Anh |
| 4 | 27.2 | +1.5% |  | 0 | 1 lần, nhiệm vụ QST_TAYDAN ở Nguyên Anh |
| 5 | 22.1 | +1% |  | 0 | 1 lần, nhiệm vụ QST_TAYDAN ở Nguyên Anh |
| 6 | 16.9 | +0.75% |  | 0 | 1 lần, nhiệm vụ QST_TAYDAN ở Nguyên Anh |
| 7 | 11.0 | +0.5% |  | 0 | 1 lần, nhiệm vụ QST_TAYDAN ở Nguyên Anh |
| 8 | 5.5 | +0.25% |  | 0 | 1 lần, nhiệm vụ QST_TAYDAN ở Nguyên Anh |
| 9 | 0 | +0% |  | 0 | 1 lần, nhiệm vụ QST_TAYDAN ở Nguyên Anh |

## 4. Khiếu chiêu + Chiêu Văn
| Khiếu | Điều kiện | Giá trị | Mô tả | Trần tổng (bp) | Ghép |
|---|---|---|---|---|---|
| 1 | SKILL_LV | 4 | Cấp chiêu 4 (trần tính trên tổng diem_suc_manh_bp của mọi Chiêu Văn đang khắc; vượt thì server co đều) | 1000 | 3 cùng loại cùng cấp + 2.000 LT × cấp → cấp + 1 |
| 2 | SKILL_LV | 8 | Cấp chiêu 8 (trần tính trên tổng diem_suc_manh_bp của mọi Chiêu Văn đang khắc; vượt thì server co đều) | 1000 | 3 cùng loại cùng cấp + 2.000 LT × cấp → cấp + 1 |
| 3 | DAO_CAMCHE | 5 | Cấm Chế cấp 5 (mở khiếu 3 cho mọi chiêu) (trần tính trên tổng diem_suc_manh_bp của mọi Chiêu Văn đang khắc; vượt thì server co đều) | 1000 | 3 cùng loại cùng cấp + 2.000 LT × cấp → cấp + 1 |

| Mã | Tên | Hiệu ứng | Cấp 1 | Cấp 5 | Hình dạng chiêu | PvP |
|---|---|---|---|---|---|---|
| CV_RONG | Chiêu Văn Khoáng | Vùng chiêu + | 6% | 20% | TRON_QUANH;TRON_DIEM;NON;THANG | ×0.3 |
| CV_HOI | Chiêu Văn Tốc | Hồi chiêu − | 3% | 10% | ALL | ×0.3 |
| CV_KEODAI | Chiêu Văn Trường | Thời gian trạng thái của chiêu + | 6% | 20% | ALL | ×0.3 |
| CV_TIA | Chiêu Văn Phân Quang | Thêm 1 tia, sát thương tia thêm = giá trị × chiêu gốc | 10% | 20% | DON;THANG | ×0.3 |
| CV_CHAM | Chiêu Văn Hàn | Thêm Chậm 2 giây, giá trị = % chậm | 8% | 20% | ALL | ×0.3 |
| CV_THIEU | Chiêu Văn Viêm | Thêm Thiêu 3 giây, giá trị = % Công mỗi giây | 2% | 6% | ALL | ×0.3 |
| CV_HUT | Chiêu Văn Huyết | Hút máu theo % sát thương chiêu | 1% | 4% | ALL | ×0.3 |
| CV_PHA | Chiêu Văn Phá | Xuyên thủ + | 3% | 10% | ALL | ×0.3 |
| CV_TIET | Chiêu Văn Tiết | Linh lực tiêu hao − | 8% | 25% | ALL | ×0.3 |
| CV_KHIEN | Chiêu Văn Thuẫn | Khiên theo % HP tối đa khi dùng chiêu | 1% | 4% | ALL | ×0.3 |
| CV_CHIMANG | Chiêu Văn Nhuệ | Chí mạng của chiêu + | 2% | 7% | ALL | ×0.3 |
| CV_NO | Chiêu Văn Bạo | Hạ quái: nổ r1,5 ô, sát thương = giá trị × chiêu (chỉ PvE) | 15% | 35% | ALL | ×0 |

Kiểm PvP (một phái max Chiêu Văn, phái kia không): nếu tính đủ giá trị, phái đó thắng tới **90%** – vì thế PvP chỉ tính ×0,3 (v10.1, trước ×0,5): thêm tối đa **+11 điểm %** tỉ lệ thắng (trần +12 điểm, LT24, KC_058; mô phỏng 1D rất nhạy: +3% sát thương đủ để Kim lv54 qua ngưỡng hạ gục trong 1 combo). Bảng `chieu_van_pvp_test.csv`.

Quy đổi sức mạnh (v10.1, kiểm chéo bắt trần +10% không đo được): mỗi Chiêu Văn có `he_so_quy_doi_bp` (chiêu chiếm ~25% sát thương; hiệu ứng phụ tính nửa) → `diem_suc_manh_bp` ở cấp 5 ≤ 400 (4%). Trần +10% tính trên tổng điểm; vượt thì server co đều. Phân Quang giảm 20–40% → 10–20% sát thương tia thêm. Bạo (chỉ đánh quái) PvP = 0.

## 5. Huyết Hoang Đoạt Bảo
| Khóa | Giá trị | Ý nghĩa |
|---|---|---|
| so_nguoi_phong | 40 | Người mỗi phòng; đủ người thì mở phòng mới |
| thoi_luong_phut | 20 | Thời lượng |
| tran_rut_1_phut | 8 | Trận rút lui thứ nhất mở (đứng 5 giây để rút) |
| tran_rut_2_phut | 14 |  |
| tran_rut_3_phut | 18 |  |
| di_hai_ti_le_bp | 5000 | Ngã xuống: Di Hài giữ 50% đồ NHẶT TRONG TRẬN; trang bị đang mặc không mất |
| ruong_1_so | 24 | Rương Gỗ mỗi phòng |
| ruong_2_so | 8 | Rương Đồng: chưa có Cấm Chế thì phá 8 giây (bị đánh là ngắt); Cấm Chế cấp 1 hoặc Nhập Môn Hậu Thổ thì 2 giây |
| ruong_3_so | 2 | Rương Huyết Ngọc, có tinh anh canh |
| ruong_3_cam_che_cap | 4 | Cấm Chế cấp để mở Rương Huyết Ngọc không tốn thời gian (thiếu thì mất 20 giây phá) |
| tan_hon_moi_ha | 1 | Hạ 1 người được 1 Tàn hồn tu sĩ (dùng cho Phiên Đạo – Luyện Hồn) |
| luot_ngay | 2 | Số lần vào có thưởng mỗi ngày |
| sat_khi | 0 | Không cộng sát khí trong Đoạt Bảo |
| level_mo | 37 | Hóa Thần 1 |
| map_mau | MAP_801 | Dùng lại Huyết Hoang Chiến Vực làm bản phòng |
| ruong_2_pha_giay | 8 | Giây phá Rương Đồng khi chưa có Cấm Chế (v10.1) |
| ruong_2_pha_giay_cam_che | 2 | Giây phá khi có Cấm Chế cấp 1 / Nhập Môn Hậu Thổ |

v10.1: Đoạt Bảo mở lv 37 nhưng Cấm Chế mở lv 46 – Rương Đồng không còn khóa cứng, chỉ phá chậm 8 giây (bị đánh là ngắt), có Cấm Chế cấp 1 hoặc Nhập Môn Hậu Thổ thì 2 giây.

## 6. Lịch ngày
| Ngày | Giờ | Phút | Hoạt động | Quy mô | Ghi chú |
|---|---|---|---|---|---|
| MOI_NGAY | 08:00 | 60 | ACT_LINHHUYET | PHONG |  |
| MOI_NGAY | 11:30 | 20 | ACT_BOSS_TG | SERVER |  |
| MOI_NGAY | 12:00 | 60 | ACT_LINHHUYET | PHONG |  |
| MOI_NGAY | 12:30 | 10 | ACT_VANDAP | SERVER | Trả lời được khi đang trong bí cảnh/Đoạt Bảo (bảng nổi, không rời bản đồ) |
| MOI_NGAY | 13:00 | 20 | ACT_DOATBAO | PHONG |  |
| MOI_NGAY | 18:00 | 60 | ACT_LINHHUYET | PHONG |  |
| MOI_NGAY | 19:30 | 20 | ACT_BOSS_TG | SERVER |  |
| MOI_NGAY | 20:00 | 30 | ACT_LUANKIEM | SERVER |  |
| T2 | 21:00 | 30 | ACT_GT_PHOBAN | GIA_TOC |  |
| T3 | 21:00 | 30 | ACT_TONGCHIEN | SERVER |  |
| T4 | 21:00 | 25 | ACT_THUHO | TONG |  |
| T5 | 21:00 | 30 | ACT_TONGCHIEN | SERVER |  |
| T6 | 21:00 | 30 | ACT_GT_DAUGIA | GIA_TOC |  |
| T7 | 21:00 | 40 | ACT_GT_CHIEN | GIA_TOC |  |
| CN | 21:00 | 30 | ACT_THIENKHIEN | SERVER |  |
| MOI_NGAY | 22:00 | 60 | ACT_LINHHUYET | PHONG |  |
| MOI_NGAY | 22:15 | 20 | ACT_DOATBAO | PHONG |  |

Luật: không 2 hoạt động quy mô SERVER trùng giờ; mỗi khung 2 giờ tối đa 1 hoạt động bắt buộc (validator LT26).

## 7. Trang phục giai đoạn 1 (10 bộ vẽ, 40 bộ dữ liệu)
- Cột `giai_doan` (1/2/3), `trang_thai_art` (CHUA_VE/DA_VE), `du_phong` (outfit_id dùng thay khi chưa vẽ).
- Client: nếu `trang_thai_art != DA_VE` → hiện `du_phong`, shop ẩn món. Thêm bộ mới = thêm dòng CSV + thả sprite đúng tên → không sửa code.
- LT23: chuỗi dự phòng không vòng, kết thúc ở bộ `DA_VE` (KC_061: hiện 11 bộ DA_VE / 41).

## v11 (12/12/2026) – Chiêu Văn riêng của boss truyện (Q88)

- Mỗi boss truyện (`boss_v11.csv`, 62 boss) rơi **1 Chiêu Văn riêng**.
  - Dùng đúng hệ Chiêu Văn ở mục 4: khắc vào khiếu, trần +10%, PvP ×0,3.
  - **Không thêm ô kỹ năng mới**, giữ luật 4 trục (Q49).
  - Giao dịch được (Q53).
- Hiệu ứng mô phỏng nhẹ cơ chế riêng của boss. Dữ liệu chi tiết (`chieu_van.csv` thêm dòng `CV_B*`) làm khi cân bằng.
- 13 boss có cơ chế VFX riêng làm trước:
  - `CV_B205` – Hỏa Thú lão tổ (Trúc Cơ)
  - `CV_B206` – Mắt trận Tỏa Quốc Đại Trận (Trúc Cơ)
  - `CV_B501` – Yêu Thần Huyết Hải – đại quân huyết hải (Hóa Thần)
  - `CV_B502` – Lục Dục Ma Quân (Hóa Thần)
  - `CV_B503` – Thần Thức Tử Hải (Hóa Thần)
  - `CV_B506` – Ma niệm Thác Sâm (Hóa Thần)
  - `CV_B601` – Thiên Đạo Sứ Giả (Anh Biến)
  - `CV_B606` – Ma Đồng (Anh Biến)
  - `CV_B702` – Tàn hồn Yêu Đế (di cung + đan lô; Yêu Đế đã chết) (Vấn Đỉnh)
  - `CV_B708` – Thái Cổ Lôi Long (Vấn Đỉnh)
  - `CV_B711` – Lôi chi Tiên Giới – Lôi Trì Tâm (Vấn Đỉnh)
  - `CV_B713` – Vụ Thú (Vấn Đỉnh)
  - `CV_B717` – Vọng Nguyệt (cổ thú tinh không bị phong ấn) (Vấn Đỉnh)
