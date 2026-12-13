# 40 – Thời trang ghép lớp, 40 bộ trang phục cảnh giới, gói nội dung

> Nguồn sự thật: `fashion_slot.csv`, `outfit.csv`, `fashion_piece.csv`, `fashion_set.csv`, `fashion_collection.csv`, `fashion_cap.csv`, `content_pack.csv`. Luật kiểm: LT16 (`validate_data.py`).

> **Q105 (13/12): cách làm hoạt ảnh đổi sang ghép xương: `nhan_vat_ghep_xuong.md`.** Bảng lớp, z, 40 bộ trang phục, mốc ở file này vẫn giữ. Cột "Hoạt ảnh", "Cách làm" và giờ vẽ dưới đây là của cách cũ (vẽ từng frame): mỗi bộ áo giờ chỉ là 1 tờ 16 bộ phận tĩnh. Vũ khí gắn ổ `O_VU_KHI` thay cho chấm `#FF00FF`.

## 1. Quyết định của Lead GD

- **Nhân vật vẽ theo lớp (paperdoll), không vẽ nguyên người cho mỗi món.** Thân gốc `CHR_BODY` vẽ 1 lần cho 2 giới tính; trang phục là lớp `AO`; mặt nạ, mũ, vũ khí, đeo lưng, hào quang là lớp riêng gắn điểm neo. Thêm 1 mặt nạ = 1 ảnh 24×24, không vẽ lại 8 hoạt ảnh.
- **40 bộ trang phục cảnh giới = 5 phái × 8 bậc** (7 bậc theo cảnh giới + 1 Tông bào chân truyền), cộng 1 bộ phàm nhân dùng chung. Không cắt bộ nào; giảm công bằng cách chỉ vẽ dáng mới ở 5/8 bậc, 3 bậc còn lại là bộ gốc + phụ kiện.
- **Món rẻ nhiều, món đắt ít.** Mỗi sự kiện có 1 trang phục (đắt, vẽ đủ hoạt ảnh) + 3–4 món lớp nhỏ (mặt nạ, vũ khí, lưng, mũ: 1–3 giờ vẽ). Ghép đủ bộ có buff → người chơi có lý do mua món rẻ.
- **Thêm sự kiện mới không sửa code**: 1 dòng `content_pack.csv` + dòng món trong `item.csv`/`fashion_piece.csv`/`shop.csv` + ảnh đặt đúng tên file. Server đọc lịch gói, client tải ảnh theo bundle.
- **Buff thời trang có trần** (`fashion_cap.csv`): tổng Công/HP từ thời trang, bộ, sưu tầm ≤ 5%; tu vi ≤ 10%; rơi đồ ≤ 5%. Người nạp không vượt người cày quá 5% chỉ số.

## 2. Các lớp ghép (thứ tự vẽ từ dưới lên)

| Ô | Tên | z | Neo | Hoạt ảnh | Cách làm | Giờ/món |
| --- | --- | --- | --- | --- | --- | --- |
| HAO_QUANG_CHAN | Hào quang chân | 1 | Tâm chân | Lặp 8 frame riêng | Vẽ 1 lần, không theo hoạt ảnh nhân vật | 2 |
| LUNG | Đeo lưng / pháp tướng / cánh | 5 | Lưng (48,50) | Lặp 6 frame riêng + lệch theo frame chạy | Ảnh riêng gắn neo lưng | 3 |
| BODY | Thân gốc (giới tính) | 10 | Chân (48,92) | 8 hoạt ảnh chuẩn (art_spec CHR_BODY) | Vẽ 1 lần cho 2 giới tính – không đổi | 0 |
| AO | Trang phục (áo + quần liền 1 lớp) | 20 | Chân (48,92) | Đủ 8 hoạt ảnh, cùng khung xương BODY | Vẽ mới hoặc đổi màu từ bộ gốc | 10 |
| TOC | Mũ / tóc / khăn | 40 | Đầu (48,30) | Theo frame đầu của BODY (dịch theo bảng lệch đầu) | Ảnh 1–3 frame, dịch theo neo đầu | 2 |
| MAT_NA | Mặt nạ | 45 | Mặt (48,34) | 1 frame, dịch theo neo đầu | Ảnh 1 frame 24×24 | 1 |
| VU_KHI | Ngoại hình vũ khí | 50 | #FF00FF trên tay | 1 frame, xoay theo góc tay từng frame | Ảnh 1 frame theo loại vũ khí của phái | 2 |
| HAO_QUANG_THAN | Hào quang thân | 60 | Tâm thân | Lặp 8 frame riêng | Hạt hiệu ứng | 2 |
| TOA_KY | Tọa kỵ | 0 | Điểm ngồi (64,40) | idle4, run6 | Nhân vật ngồi lên, che phần chân | 12 |

Luật vẽ từng lớp: `art_spec.csv` dòng `CHR_BODY`, `CHR_FASHION`, `FAS_MASK`, `FAS_WEAPON`, `FAS_BACK`, `FAS_HAIR`, `MOUNT`, `AURA`. Ngoại hình vũ khí theo loại vũ khí phái (kiếm/chùy/găng/quạt/trượng); phái khác mặc vào thấy ô xám.

## 3. 40 bộ trang phục cảnh giới

| Bậc | Cảnh giới | Level | Kiểu vẽ | Gốc | Cần xong trước |
| --- | --- | --- | --- | --- | --- |
| PHAM | Áo vải thô nâu xám, quần ống túm, dép cỏ | 0 | NEW |  | TEST_TET_DUONG |
| T1 | Ngưng Khí | 1 | NEW |  | TEST_TET_DUONG |
| T2 | Trúc Cơ | 10 | ACC | T1 | TEST_TET_DUONG |
| T3 | Kết Đan | 19 | NEW |  | TEST_TET_DUONG |
| T4 | Nguyên Anh | 28 | ACC | T3 | NOI_BO_TET_AM |
| T5 | Hóa Thần | 37 | NEW |  | NOI_BO_TET_AM |
| T6 | Anh Biến | 46 | ACC | T5 | MO_CUM_R6 |
| T7 | Vấn Đỉnh | 55 | NEW |  | MO_CUM_R7 |
| T8 | Tông bào chân truyền | 19 | NEW |  | NOI_BO_TET_AM |

Mỗi phái giống bảng trên (thay `KIM` bằng mã phái). Dáng riêng của từng phái ở cột `_mo_ta` (ví dụ Kim: kiếm khách áo trắng bạc, cổ đứng, bao kiếm sau lưng; Thổ: võ tăng áo nâu vàng, giáp ngực đá). Bậc 8 Tông bào: điều kiện `RANK_CHANTRUYEN`, mặc thay trang phục cảnh giới.

### Khối lượng vẽ (1 họa sĩ)

| Hạng mục | Giờ ước tính |
| --- | --- |
| 40 bộ cảnh giới + phàm nhân (2 giới tính) | 506 |
| Thời trang sự kiện, mặt nạ, vũ khí, lưng, mũ, hào quang, tọa kỵ | 426 |
| Tổng | 932 |

| Mốc | Giờ trang phục cảnh giới phải xong |
| --- | --- |
| TEST_TET_DUONG | 206 |
| NOI_BO_TET_AM | 190 |
| MO_CUM_R6 | 30 |
| MO_CUM_R7 | 80 |

> ⚠ Q105: thời trang là **tờ bộ phận tĩnh** gắn vào bộ xương chung (`nhan_vat_ghep_xuong.md`), không vẽ frame. Giờ công dưới là ước cũ theo cách vẽ frame.

Kiểu vẽ (cũ): NEW = 8 giờ/giới tính (PixelLab Create Character → Animate, sửa tay); ACC = 3 giờ (vẽ thêm vai/khăn/áo khoác lên từng frame bộ gốc); RECOLOR = 1 giờ (script đổi palette). Không cắt bộ nào – thứ tự vẽ theo mốc người chơi chạm tới.

## 4. Món ngoại hình và gói nội dung

| Gói | Loại | Lịch | Số món | Bộ | Shop |
| --- | --- | --- | --- | --- | --- |
| PACK_TET | EVENT | 01-20→02-15 | 10 | SET_TET | SHOP_SUKIEN_TET |
| PACK_GIOTO | EVENT | 04-05→04-20 | 6 | SET_GIOTO | SHOP_SUKIEN_GIOTO |
| PACK_HE | EVENT | 06-15→07-15 | 8 | SET_HE | SHOP_SUKIEN_HE |
| PACK_TRUNGTHU | EVENT | 09-01→09-20 | 8 | SET_TRUNGTHU | SHOP_SUKIEN_TRUNGTHU |
| PACK_HALLOWEEN | EVENT | 10-25→11-05 | 7 | SET_HALLOWEEN | SHOP_SUKIEN_HALLOWEEN |
| PACK_NOEL | EVENT | 12-18→12-31 | 8 | SET_NOEL | SHOP_SUKIEN_NOEL |
| PACK_LUANKIEM | SEASON | thường trực | 1 |  | SHOP_VINHDU |
| PACK_BOSS | PERMANENT | thường trực | 3 |  |  |
| PACK_TONG | PERMANENT | thường trực | 3 |  | SHOP_TONGMON |
| PACK_COBAN | PERMANENT | thường trực | 8 |  |  |
| PACK_CANHGIOI | PERMANENT | thường trực | 41 |  |  |

### Bộ sự kiện (buff khi mặc cùng lúc)

| Bộ | Món | 2 món | 3 món | 4 món |
| --- | --- | --- | --- | --- |
| Bộ Tân Xuân | FAS_TANXUAN, MASK_LANSU, WSK_KIM_HOADAO, LUNG_CHUONGGIO | TU_VI:200 | ROI_DO:200 | ATK:100 |
| Bộ Văn Lang | FAS_THANHGIONG, MASK_LACVIET, WSK_THO_TRONGDONG, ACC_TRONGDONG | TU_VI:200 | ROI_DO:200 | ATK:100 |
| Bộ Hải Đảo | FAS_HAIDAO, MASK_CA, WSK_MOC_SEN, LUNG_CANHBUOM | TU_VI:200 | ROI_DO:200 | HP:100 |
| Bộ Nguyệt Cung | FAS_HANGNGA, MASK_THO, WSK_THUY_TRANG, ACC_LONGMATRANG | TU_VI:200 | ROI_DO:200 | HP:100 |
| Bộ Bách Quỷ | FAS_QUYMON, MASK_QUY, WSK_HOA_QUYHOA, LUNG_QUYHOA | TU_VI:200 | ROI_DO:200 | ATK:100 |
| Bộ Tuyết Linh | FAS_TUYETLINH, MASK_TUYET, WSK_THUY_TUYET, LUNG_TUYETTINH | TU_VI:200 | ROI_DO:200 | HP:100 |

### Sưu tầm (đếm món vĩnh viễn khác nhau)

| Mốc | Buff | Danh hiệu |
| --- | --- | --- |
| 5 | HP:100 | Sưu tầm sơ cấp |
| 10 | ATK:100 | Sưu tầm trung cấp |
| 20 | HP:200 | Nhà sưu tầm |
| 35 | ATK:200 | Đại sưu tầm |
| 50 | TU_VI:300 | Vạn Tượng Các chủ |

| Chỉ số | Trần (bp) |
| --- | --- |
| ATK | 500 |
| HP | 500 |
| TU_VI | 1000 |
| ROI_DO | 500 |

Nguồn món: shop sự kiện bằng xu (người cày đủ sự kiện mua được bộ), shop tông (cống hiến), shop Vinh dự (Luận Kiếm), rương Bạc/Vàng của boss (ngoại hình chỉ boss đó rơi – ai đeo là người đã hạ boss). Tọa kỵ sự kiện vĩnh viễn có thêm đường 1.800 xu.

## 5. Quy trình thêm sự kiện mới (art + dev + designer)

1. Designer thêm 1 dòng `content_pack.csv` (`PACK_<MA>`, lịch MM-DD, `event_id`, `shop_id`).
2. Thêm món: `item.csv` (loại THOI_TRANG/PHU_KIEN/TOA_KY), `fashion_piece.csv` (ô, gói, buff), `shop.csv` hoặc `drop_pool.csv`, thêm vào `fashion_set.csv` nếu thành bộ.
3. Viết phần tay của món trong `items_spec_v9.py` (hình dạng, cách dùng, tác dụng, mục đích, gặp lần đầu) → `ton_tai.py` sinh thẻ.
4. Art vẽ theo `art_spec.csv` của ô đó, đặt tên file đúng cột `sprite`; chạy thử 5 phái × 2 giới tính.
5. Chạy `run_all_v9.sh`: `validate_data.py` báo lỗi nếu thiếu dòng ghép lớp, thiếu thẻ, buff không có trần, món trong bộ không tồn tại (LT16).
6. Dev không sửa code: server đọc lịch gói; client tải bundle ảnh mới.

## 6. Hai rủi ro

- **Khối lượng art**: 932 giờ ≈ 5.8 tháng toàn thời gian của 1 họa sĩ chỉ riêng ngoại hình. Giảm thiểu: vẽ theo mốc (`can_truoc`), 3/8 bậc là ACC, món sự kiện ưu tiên lớp nhỏ. Nếu chậm, bậc T6–T7 dời theo lúc mở cụm bãi – không cắt.
- **Bán sức mạnh qua thời trang**: thời trang vĩnh viễn mua được bằng Linh Ngọc có Công +3%. Trần 5% giữ khoảng cách nhỏ; mọi món vĩnh viễn sự kiện đều có đường xu để người không nạp lấy được.
