# 43 – Phối hợp chiêu và hiệu ứng top-down

> Nguồn: `combo.csv`, `vfx_spec.csv`, effect `EF_CB_*` trong `effect.csv`. Luật kiểm: LT17 (VFX), LT18 (combo).

## 1. Nguyên tắc

- **Mỗi phái có ≥ 2 combo tự mình làm được**: chiêu A đặt trạng thái → chiêu B ăn trạng thái. Bấm đúng thì thêm khoảng 10% sát thương cả vòng chiêu (cấp 10) – đủ để thấy, không đủ để bắt buộc.
- **5 phản ứng tương sinh giữa hai người** (Thổ→Kim→Thủy→Mộc→Hỏa→Thổ): chỉ tính khi trạng thái do NGƯỜI KHÁC trong đội đặt → lý do lập đội nhiều hệ.
- Điều kiện mới trong effect: `SELF_HAS_BUFF`, `TARGET_HAS_BUFF_ALLY`; loại effect mới `CONSUME_BUFF` (xóa trạng thái sau đòn – kích nổ, vỡ băng).

## 2. Combo nội phái

| Mã | Tên | Thứ tự bấm | Thưởng (cấp 1→10, bp) | Tiêu hao | Lợi ích | Vì sao hay |
| --- | --- | --- | --- | --- | --- | --- |
| CB_KIM_1 | Phá Giáp – Phá Không | A04 Phá Giáp Kiếm → (≤6 giây) A07 Nhất Kiếm Phá Không | EF_CB_KIM_1 20000→33300 |  | +6.0% sát thương chiêu cả vòng khi luôn bấm đúng (cấp 10) | Kiếm tu mở giáp rồi lướt 6 ô kết liễu: đòn đơn mạnh nhất game rơi đúng lúc |
| CB_KIM_2 | Kiếm Tâm – Vạn Kiếm | A06a Kiếm Tâm Thông Minh → trong thời gian buff A05 Vạn Kiếm Quy Tông | EF_CB_KIM_2 21300→35500 |  | +4.0% sát thương chiêu cả vòng khi luôn bấm đúng (cấp 10) | Bật nội công rồi xả mưa kiếm: cửa sổ bùng nổ dọn bầy 8 con |
| CB_THO_1 | Địa Chấn – Thái Sơn | A02 Địa Chấn (chậm) → A08 Thái Sơn Áp Đỉnh nhảy vào giữa bầy | EF_CB_THO_1 29300→48900 |  | +10.0% sát thương chiêu cả vòng khi luôn bấm đúng (cấp 10) | Gom chậm rồi đè núi: Thổ có một lúc gây sát thương thật sự |
| CB_THO_2 | Thạch Giáp – Sơn Hà Xung | A04 Thạch Giáp → A03 Sơn Hà Xung lao vào | EF_CB_THO_2 800→1500 |  | Phòng thủ/độc chồng tầng – xem mô tả | Lao vào đám đông kèm khiên: tank mở giao tranh mà không chết ngay |
| CB_HOA_1 | Thiêu – Kích Nổ | A02 Viêm Bạo (thiêu) → A04 Phần Thiên Chưởng: nổ hết thiêu còn lại | EF_CB_HOA_1 7100→11800 | có | +6.0% sát thương chiêu cả vòng khi luôn bấm đúng (cấp 10) | Châm lửa rồi kích nổ: số sát thương to nhất bay lên cùng tiếng nổ |
| CB_HOA_2 | Hỏa Thần – Hỏa Long | A06a Hỏa Thần Giáng Thế → A07 Hỏa Long Quyển (hút quái lại) | EF_CB_HOA_2 19700→32800 |  | +4.0% sát thương chiêu cả vòng khi luôn bấm đúng (cấp 10) | Biến thân rồi hút cả bầy vào lốc lửa: farm nhanh nhất game |
| CB_THUY_1 | Băng Phong – Vỡ Băng | A04 Băng Phong (đóng băng) → A01 Băng Phách Châm: vỡ băng | EF_CB_THUY_1 8200→13600 | có | +6.0% sát thương chiêu cả vòng khi luôn bấm đúng (cấp 10) | Đông cứng rồi bắn vỡ: bù phần sát thương đơn yếu của Thủy bằng kỹ năng bấm |
| CB_THUY_2 | Hàn Băng – Băng Long | A02 Hàn Băng Toàn (chậm) → A07 Băng Long Ngâm đường thẳng | EF_CB_THUY_2 9500→15900 |  | +4.0% sát thương chiêu cả vòng khi luôn bấm đúng (cấp 10) | Kéo chậm cả hàng rồi rồng băng quét qua: dọn quái theo hàng |
| CB_MOC_1 | Vạn Độc – Vạn Cổ | A04 Vạn Độc Chướng (chậm) → A06b Vạn Cổ Phệ Tâm: cấy sẵn thêm 1 tầng Vạn Cổ | EF_CB_MOC_1 2000→3000 |  | Phòng thủ/độc chồng tầng – xem mô tả | Độc chồng tầng nhanh gấp đôi: Mộc thắng trận dài nhờ kiên nhẫn |
| CB_MOC_2 | Triền Đằng – Thanh Đằng | A03 Triền Đằng (trói) → A01 Thanh Đằng Tiễn | EF_CB_MOC_2 6200→10400 |  | +10.0% sát thương chiêu cả vòng khi luôn bấm đúng (cấp 10) | Trói rồi bắn: Mộc tự vệ được khi đi một mình |

## 3. Phản ứng ngũ hành tương sinh (2 người)

| Mã | Tên | Ai đặt → ai ăn | Trạng thái | Thưởng | Ghi chú |
| --- | --- | --- | --- | --- | --- |
| CB_NH_THO_KIM | Thạch Ma Kiếm | Đồng đội Hậu Thổ Tông đặt trạng thái → bạn (Thiên Phong Kiếm Tông) đánh | BUFF_CHOANG;BUFF_CHAM | +15% | Thổ khống chế, Kim chém: sát thương Kim +15% lên mục tiêu choáng/chậm do đồng đội Thổ gây. Chỉ tính khi trạng thái do NGƯỜI KHÁC đặt: thưởng việc đi đội nhiều hệ |
| CB_NH_KIM_THUY | Hàn Kim | Đồng đội Thiên Phong Kiếm Tông đặt trạng thái → bạn (Huyền Băng Cung) đánh | BUFF_PHAGIAP | +30% | Kim phá giáp, Thủy đóng băng: thời gian đóng băng/chậm của Thủy +30% lên mục tiêu bị Kim phá giáp. Chỉ tính khi trạng thái do NGƯỜI KHÁC đặt: thưởng việc đi đội nhiều hệ |
| CB_NH_THUY_MOC | Thủy Dưỡng Mộc | Đồng đội Huyền Băng Cung đặt trạng thái → bạn (Thanh Mộc Cốc) đánh | BUFF_CHAM;BUFF_DONGBANG | +20% | Thủy làm chậm, độc Mộc ngấm sâu: sát thương độc của Mộc +20% lên mục tiêu chậm/đóng băng. Chỉ tính khi trạng thái do NGƯỜI KHÁC đặt: thưởng việc đi đội nhiều hệ |
| CB_NH_MOC_HOA | Mộc Dẫn Hỏa | Đồng đội Thanh Mộc Cốc đặt trạng thái → bạn (Xích Viêm Môn) đánh | BUFF_DOC_TANG | +20% | Độc Mộc bén lửa: thiêu của Hỏa +20% lên mục tiêu đang trúng Vạn Cổ. Chỉ tính khi trạng thái do NGƯỜI KHÁC đặt: thưởng việc đi đội nhiều hệ |
| CB_NH_HOA_THO | Hỏa Luyện Thổ | Đồng đội Xích Viêm Môn đặt trạng thái → bạn (Hậu Thổ Tông) đánh | BUFF_THIEU | +25% | Lửa nung đất: choáng của Thổ +25% lên mục tiêu đang bị thiêu. Chỉ tính khi trạng thái do NGƯỜI KHÁC đặt: thưởng việc đi đội nhiều hệ |

Dạy người chơi: tooltip chiêu ăn có dòng vàng 'Phối hợp: …'; lần đầu kích hoạt hiện tên combo 1,5 giây giữa màn; bảng tổ đội ghi 'Tương sinh: x/5 cặp'.

## 4. Luật hiệu ứng top-down (đọc được giữa giao tranh)

1. **Vùng = hình thật**: VFX bằng hoặc nhỏ hơn vùng server (`kich_thuoc_o`, 1 ô = 64 px, khớp tile 64×64). Không vẽ hiệu ứng to hơn vùng trúng.
2. **Đỏ #FF3B3B chỉ dành cho cảnh báo của quái/boss**. Chiêu người chơi dùng màu hệ: Kim #E8E4D0 (viền vàng), Thổ #C89B4A, Hỏa #FF6A2A, Thủy #62C6FF, Mộc #5FD46A.
3. **Cảnh báo quái**: vùng đỏ 35% trong suốt tô đầy dần từ tâm ra viền trong `canh_bao_ms` (≥ 500 ms, boss 1.200 ms trở lên), luôn vẽ trên mọi hiệu ứng người chơi.
4. **Lớp vẽ**: vùng (tròn, chữ nhật, nón) là decal trên mặt đất dưới nhân vật; tia, đạn, nổ vẽ trên nhân vật.
5. **Độ rõ theo người nhìn**: hiệu ứng của mình 100%, đồng đội 45%, kẻ địch PvP 100% kèm viền đỏ khi vùng nhắm vào mình.
6. **Cảm giác đòn**: frame trúng = `frame_trung`; dừng hình (hit-stop) 30–110 ms theo cỡ chiêu; rung màn 2–6 px cho chiêu lớn và boss; chiêu nhiều nhịp (vùng tick) chỉ 20 ms để không giật.
7. **Số sát thương**: thường trắng; chí mạng/chiêu lớn chữ to vàng rung; tick nhỏ nhạt; hồi máu xanh lá; người chơi mất máu chữ đỏ; combo chữ to viền màu phản ứng.

## 5. Bảng VFX (rút gọn – đủ ở `vfx_spec.csv`)

| VFX | Nguồn | Hình | Cỡ (ô) | Cảnh báo ms | Màu | Hit-stop | Rung | Số |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| VFX_SKL_KIM_A01 | Phong Nhận Trảm | DAN_DON | 1.5 | 0 | #E8E4D0 | 40 | 0 | CHU_THUONG |
| VFX_SKL_KIM_A02 | Kiếm Khí Tung Hoành | HINH_CHU_NHAT | 3.0x1.0 | 0 | #E8E4D0 | 50 | 0 | CHU_THUONG |
| VFX_SKL_KIM_A03 | Lưu Quang Bộ | VET_LUOT | 4.0x1 | 0 | #E8E4D0 | 30 | 0 | CHU_THUONG |
| VFX_SKL_KIM_A04 | Phá Giáp Kiếm | DAN_DON | 1.5 | 0 | #E8E4D0 | 40 | 0 | CHU_THUONG |
| VFX_SKL_KIM_A05 | Vạn Kiếm Quy Tông | TRON_TAI_DIEM | r2.0 | 0 | #E8E4D0 | 110 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_KIM_A06a | Kiếm Tâm Thông Minh | HAO_QUANG_THAN | r0.75 | 0 | #E8E4D0 | 0 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_KIM_A06b | Thiên Phong Kiếm Trận | TRON_QUANH_NGUOI | r3.0 | 0 | #E8E4D0 | 20 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_KIM_A07 | Nhất Kiếm Phá Không | DAN_DON | 6.0 | 0 | #E8E4D0 | 80 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_KIM_A08 | Kiếm Ý Thiên Phong | HINH_NON | 4.0@90 | 0 | #E8E4D0 | 100 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_THO_A01 | Phá Sơn Chùy | DAN_DON | 1.5 | 0 | #C89B4A | 40 | 0 | CHU_THUONG |
| VFX_SKL_THO_A02 | Địa Chấn | TRON_QUANH_NGUOI | r2.0 | 0 | #C89B4A | 60 | 2 | CHU_THUONG |
| VFX_SKL_THO_A03 | Sơn Hà Xung | VET_LUOT | 4.0x1 | 0 | #C89B4A | 30 | 0 | CHU_THUONG |
| VFX_SKL_THO_A04 | Thạch Giáp Thuật | HAO_QUANG_THAN | r0.75 | 0 | #C89B4A | 0 | 0 | KHONG |
| VFX_SKL_THO_A05 | Hậu Thổ Kết Giới | TRON_QUANH_NGUOI | r3.0 | 0 | #C89B4A | 20 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_THO_A06a | Kim Cang Bất Hoại | HAO_QUANG_THAN | r0.75 | 0 | #C89B4A | 0 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_THO_A06b | Bát Môn Thổ Trận | TRON_TAI_DIEM | r3.0 | 0 | #C89B4A | 20 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_THO_A07 | Liệt Địa Quyết | HINH_CHU_NHAT | 5.0x1.5 | 0 | #C89B4A | 90 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_THO_A08 | Thái Sơn Áp Đỉnh | TRON_TAI_DIEM | r2.5 | 0 | #C89B4A | 110 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_HOA_A01 | Liệt Hỏa Quyền | DAN_DON | 1.5 | 0 | #FF6A2A | 40 | 0 | CHU_THUONG |
| VFX_SKL_HOA_A02 | Viêm Bạo | TRON_QUANH_NGUOI | r1.5 | 0 | #FF6A2A | 60 | 2 | CHU_THUONG |
| VFX_SKL_HOA_A03 | Hỏa Vân Bộ | VET_LUOT | 4.0x1 | 0 | #FF6A2A | 20 | 0 | CHU_NHO_NHAY |
| VFX_SKL_HOA_A04 | Phần Thiên Chưởng | HINH_NON | 3.0@120 | 0 | #FF6A2A | 60 | 0 | CHU_THUONG |
| VFX_SKL_HOA_A05 | Xích Viêm Hộ Thể | HAO_QUANG_THAN | r0.75 | 0 | #FF6A2A | 0 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_HOA_A06a | Hỏa Thần Giáng Thế | HAO_QUANG_THAN | r0.75 | 0 | #FF6A2A | 0 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_HOA_A06b | Thiên Hỏa Phù Trận | TRON_TAI_DIEM | r1.5 | 0 | #FF6A2A | 110 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_HOA_A07 | Hỏa Long Quyển | TRON_QUANH_NGUOI | r2.0 | 0 | #FF6A2A | 20 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_HOA_A08 | Phần Thiên Diệt Địa | TRON_TAI_DIEM | r3.0 | 0 | #FF6A2A | 20 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_THUY_A01 | Băng Phách Châm | DAN_DON | 5.0 | 0 | #62C6FF | 40 | 0 | CHU_THUONG |
| VFX_SKL_THUY_A02 | Hàn Băng Toàn | TRON_TAI_DIEM | r1.5 | 0 | #62C6FF | 70 | 2 | CHU_THUONG |
| VFX_SKL_THUY_A03 | Thủy Ảnh Độn | VET_LUOT | 4.0x1 | 0 | #62C6FF | 20 | 0 | KHONG |
| VFX_SKL_THUY_A04 | Băng Phong | DAN_DON | 5.0 | 0 | #62C6FF | 40 | 0 | CHU_THUONG |
| VFX_SKL_THUY_A05 | Huyền Băng Thuẫn | HAO_QUANG_THAN | r0.75 | 0 | #62C6FF | 0 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_THUY_A06a | Hàn Nguyệt Lưu Ly | TRON_TAI_DIEM | r3.0 | 0 | #62C6FF | 20 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_THUY_A06b | Kính Hoa Thủy Nguyệt | VONG_TRIEU_HOI | r0.75 | 0 | #62C6FF | 20 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_THUY_A07 | Băng Long Ngâm | HINH_CHU_NHAT | 6.0x2.0 | 0 | #62C6FF | 90 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_THUY_A08 | Vạn Lý Băng Phong | TRON_QUANH_NGUOI | r3.5 | 0 | #62C6FF | 100 | 4 | CHU_TO_VANG_RUNG |
| VFX_SKL_MOC_A01 | Thanh Đằng Tiễn | DAN_DON | 5.0 | 0 | #5FD46A | 40 | 0 | CHU_THUONG |
| VFX_SKL_MOC_A02 | Hồi Xuân Thuật | COT_SANG | r0.5 | 0 | #5FD46A | 0 | 0 | CHU_XANH_LA |
| VFX_SKL_MOC_A03 | Triền Đằng | DAN_DON | 5.0 | 0 | #5FD46A | 40 | 0 | CHU_THUONG |
| VFX_SKL_MOC_A04 | Vạn Độc Chướng | TRON_TAI_DIEM | r2.0 | 0 | #5FD46A | 20 | 2 | CHU_NHO_NHAY |
| VFX_SKL_MOC_A05 | Thanh Mộc Hộ Thể | HAO_QUANG_THAN | r0.75 | 0 | #5FD46A | 0 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_MOC_A06a | Sinh Sinh Bất Tức | COT_SANG | r0.5 | 0 | #5FD46A | 0 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_MOC_A06b | Vạn Cổ Phệ Tâm | DAN_DON | 5.0 | 0 | #5FD46A | 0 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_MOC_A07 | Mộc Linh Hóa Thân | VONG_TRIEU_HOI | r0.75 | 0 | #5FD46A | 0 | 0 | CHU_TO_VANG_RUNG |
| VFX_SKL_MOC_A08 | Khô Mộc Phùng Xuân | COT_SANG | r0.5 | 0 | #5FD46A | 0 | 0 | CHU_TO_VANG_RUNG |
| VFX_MSK_LAOTOI | Lao tới | HINH_CHU_NHAT | 4.0x1.0 | 800 | #FF3B3B | 30 | 2 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_VUNG_THULINH | Đập vùng | TRON_QUANH_NGUOI | r2.0 | 1000 | #FF3B3B | 30 | 2 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B001_DAPDAT | Đập đất | TRON_QUANH_NGUOI | r3.0 | 1000 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B001_NEMDA | Ném đá | TRON_TAI_DIEM | r1.5 | 1500 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B002_QUATDUOI | Quật đuôi | HINH_NON | 4.0@120 | 1000 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B002_PHUNDOC | Phun độc | TRON_TAI_DIEM | r2.0 | 1200 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B002_CUONMINH | Cuộn mình | TRON_QUANH_NGUOI | r4.0 | 1500 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B003_HOHOA | Hồ hỏa | TRON_TAI_DIEM | r1.0 | 1000 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B003_MEHOAC | Mê hoặc | TRON_QUANH_NGUOI | r3.0 | 1200 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B004_LOIVU | Lôi vũ | TRON_TAI_DIEM | r1.0 | 1500 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B004_LAOBO | Lao bổ | HINH_CHU_NHAT | 8.0x1.5 | 1000 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B005_DAMDAT | Đấm đất 3 lần | TRON_QUANH_NGUOI | r2.5 | 1000 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B005_NHAYDE | Nhảy đè | TRON_TAI_DIEM | r4.0 | 1500 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B006_THIENPHAT | Thiên phạt | TRON_TAI_DIEM | r1.5 | 1500 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B007_HOITHO | Hơi thở mục rữa | HINH_NON | 3.0@90 | 1000 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B008_LUOIHAI | Lưỡi hái quét | TRON_QUANH_NGUOI | r3.0 | 1000 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B008_HUTHON | Hút hồn | TRON_QUANH_NGUOI | r4.0 | 1200 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B008_MATROI | Ma trơi bao vây | TRON_TAI_DIEM | r1.0 | 1500 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B009_RUNGHANG | Rung hang | TRON_TAI_DIEM | r1.5 | 1500 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B009_RUNGHANG_NHANH | Rung hang dữ dội | TRON_TAI_DIEM | r1.5 | 1200 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_MSK_B010_CHEM | Ngũ hành trảm | HINH_NON | 3.0@90 | 1000 | #FF3B3B | 60 | 6 | CHU_DO_NGUOI_CHOI_MAT |
| VFX_CB_KIM_1 | Phá Giáp – Phá Không | NO_TAI_MUC_TIEU | r1 | 0 | #E8E4D0 | 70 | 3 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_KIM_2 | Kiếm Tâm – Vạn Kiếm | NO_TAI_MUC_TIEU | r1 | 0 | #E8E4D0 | 70 | 3 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_THO_1 | Địa Chấn – Thái Sơn | NO_TAI_MUC_TIEU | r1 | 0 | #C89B4A | 70 | 3 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_THO_2 | Thạch Giáp – Sơn Hà Xung | NO_TAI_MUC_TIEU | r1 | 0 | #C89B4A | 70 | 3 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_HOA_1 | Thiêu – Kích Nổ | NO_TAI_MUC_TIEU | r1 | 0 | #FF6A2A | 70 | 3 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_HOA_2 | Hỏa Thần – Hỏa Long | NO_TAI_MUC_TIEU | r1 | 0 | #FF6A2A | 70 | 3 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_THUY_1 | Băng Phong – Vỡ Băng | NO_TAI_MUC_TIEU | r1 | 0 | #62C6FF | 70 | 3 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_THUY_2 | Hàn Băng – Băng Long | NO_TAI_MUC_TIEU | r1 | 0 | #62C6FF | 70 | 3 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_MOC_1 | Vạn Độc – Vạn Cổ | NO_TAI_MUC_TIEU | r1 | 0 | #5FD46A | 70 | 3 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_MOC_2 | Triền Đằng – Thanh Đằng | NO_TAI_MUC_TIEU | r1 | 0 | #5FD46A | 70 | 3 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_NH_THO_KIM | Thạch Ma Kiếm | NO_TAI_MUC_TIEU | r1 | 0 | #E8E4D0 | 0 | 0 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_NH_KIM_THUY | Hàn Kim | NO_TAI_MUC_TIEU | r1 | 0 | #62C6FF | 0 | 0 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_NH_THUY_MOC | Thủy Dưỡng Mộc | NO_TAI_MUC_TIEU | r1 | 0 | #5FD46A | 0 | 0 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_NH_MOC_HOA | Mộc Dẫn Hỏa | NO_TAI_MUC_TIEU | r1 | 0 | #FF6A2A | 0 | 0 | CHU_TO_VIEN_MAU_PHAN_UNG |
| VFX_CB_NH_HOA_THO | Hỏa Luyện Thổ | NO_TAI_MUC_TIEU | r1 | 0 | #C89B4A | 0 | 0 | CHU_TO_VIEN_MAU_PHAN_UNG |

## 6. Hai rủi ro

- **Rối mắt khi 5 người cùng xả chiêu**: giải bằng độ rõ 45% cho hiệu ứng đồng đội và cảnh báo đỏ luôn trên cùng; cần thêm tùy chọn 'ẩn hiệu ứng người khác' trong cài đặt.
- **Hit-stop trong PvP gây cảm giác trễ mạng**: hit-stop chỉ áp ở client người đánh, server không dừng; tắt hit-stop khi ping > 150 ms.

## v11 (12/12/2026) – Cơ chế riêng của boss truyện (Q64)
- 13 VFX cơ chế boss (`VFX_BV11_*`), mỗi dòng gắn 1 boss trong `boss_v11.csv`. Ví dụ:
  - Huyết hải dâng;
  - Lục Dục đảo phím;
  - Thần Thức Tử Hải tắt bản đồ nhỏ;
  - Ma Đồng chiếm thân;
  - đan lô Yêu Đế;
  - Lôi Long sét theo hàng;
  - sương Vụ Thú;
  - Vọng Nguyệt 3 pha.
- Cảnh báo đều ≥ 1.000 ms; phong ấn Thác Sâm và Vọng Nguyệt 3.000 ms. Giữ luật cảnh báo đỏ cũ (LT17, KC_053).
