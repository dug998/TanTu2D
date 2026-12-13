# Nhiệm vụ lớp 2 – thứ tự làm, file cần đọc, tiêu chí xong (Q108)

> **Bắt đầu khi** lớp 1 xong M7 (test nội bộ). **Phạm vi:** `thiet_ke_lop2.md` §0 – cấp 10–27, 5 phái, 25 map mới, 13 boss, 32 nhiệm vụ, xã hội + kinh tế tuần đầu, máy chủ 50–100 người.
> **Mỗi bước:** đọc file → làm → test → server + 2 client (bước xã hội: 5 client) → quay clip → skill `tt-xong-viec`.
> **Nội dung lớp 2:** `data/lop_noi_dung.csv` (lop = 2), `data/lop_asset.csv`. Tài liệu lớp 2 thắng GDD cũ (CLAUDE.md §1).

| Bước | Việc | Đọc | Xong khi |
| --- | --- | --- | --- |
| **L2-A** (song song cả lớp) | Art lớp 2: gửi `gemini/lop2/` theo `gemini/DANH_SACH.md`; 2 khuôn mới nếu thiếu; 8 bộ hạt `VFX_HAT_*` nếu lớp 1 chưa xong | `art_bible_lop2.md`, `art_design_lop1_2.md`, skill `tt-asset-gemini` | Mỗi asset lớp 2 có ảnh thật hoặc ảnh tạm đúng cỡ; `docs/ASSET_BAO_CAO.md` cập nhật |
| **M8** | **Máy chủ thật:** VPS 2–4 vCPU; MySQL; sao lưu DB mỗi ngày; giới hạn 100 người; trang GM xem online, đá người, gửi thư; log chống gian lận cơ bản (file 21, 24) | 21, 24, 25 | 50 client giả lập (bot script) đăng nhập + đánh quái 30 phút, server ≤ 60% CPU, không lỗi |
| **M9** | **Hai phái Thổ, Mộc + cảnh giới tới Kết Đan:** 37 chiêu lớp 2 (bộ xử lý effect có sẵn); Kết Đan + phẩm Kết Đan; Chân Truyền; **đạo tâm Thuận / Nghịch Tu, Hồng Lôi** (`thiet_ke_lop2.md` §2, `tu_dao.csv`, effect `DAMAGE_MAXHP_PCT` + trần `TRAN_HP_MUC_TIEU_BP`) | 02, 03, 42, 47, `thiet_ke_lop2.md` §2 | Mô phỏng 5 phái (`tt-can-bang`) không lệch ngưỡng; clip Hồng Lôi; Nghịch Tu qua kiếp 7 đợt |
| **M10** | **Thế giới lớp 2:** 25 map theo `thiet_ke_map_lop2.md` + `map_thong_so_lop2.csv`; `map_luat.csv` (vùng PK, hệ số); quái, spawn, NPC, cổng; 32 nhiệm vụ + `cutscene.csv`; map vé V01 | 06, 07, 12, `thiet_ke_map_lop2.md`, skill `tt-dung-map` | `can_bang_map_lop1.py --lop 2` mã thoát 0; luật M1–M9 mọi map; chuỗi chính tuyến chạy hết lv 10 → 27 bằng lệnh GM tăng tốc |
| **M11** | **Boss lớp 2:** 17 module `boss_co_che` (`thiet_ke_lop2.md` §4), 13 boss + sửa B101–B103 theo dữ liệu mới; `boss_dat.csv`, 17 hoạt động mới | 06, 08, `thiet_ke_lop2.md` §4–5, skill `tt-quai-boss` | Mỗi boss có clip; mỗi module có test đơn vị; boss_value "ĐÁNG" |
| **M12** | **Xã hội + kinh tế:** gia tộc (lập Trúc Cơ 5), chợ (bán từ Trúc Cơ 1), giao dịch 2 bước, lệnh bài Linh Ngọc, đổ thạch, PK + sát khí theo `map_luat.csv`, Vực Ngoại 2 phe, bạn bè, thư, xếp hạng, thành tựu, kho chung SĐT, mật khẩu cấp 2 | 05, 09, 14, 16, 19, Q56–Q63, Q94 | 10 client: lập gia tộc, mua bán chợ, PK ở Tu Ma Ngoại Hải không mất sát khí, ở bãi khác có sát khí |
| **M13** | **Nghề + động phủ + đồng hành:** nghề bậc 1–3 (`nghe_bac.csv`), động phủ (`dong_phu_cap.csv`, `seed.csv`), linh thú, phi kiếm, khí linh (B302), trang bị thú bậc 1, thời trang tông, hiệu ứng ngoại hình lớp 2 | 04, 18, 40, `hieu_ung_ngoai_hinh.csv` | Luyện 1 đan cực có vân; thu hoạch 1 vụ; khí linh nói đủ 34 câu theo tình huống |
| **M14** | **UI lớp 2:** 21 màn `ui_lop2.md` + HUD thêm (ô Hồng Lôi, nút PK, HUD boss, HUD Vực Ngoại) | `ui_lop2.md`, skill `tt-ui-man` | Script kiểm thước đo 0 lỗi; thử 5 người đạt §4 `ui_lop2.md` |
| **M15** | **Sự kiện + vận hành + test nội bộ:** mở server 7 ngày, Tết 2027 (`event.csv`), 12 chỉ số Q99, đổi nóng tham số, nạp thử bằng lệnh GM (cổng thật chỉ khi có giấy phép, Q45), build `tt-phat-hanh-thu` | 15, 23, 25 | 30–100 người chơi thật 7 ngày; báo cáo D1 / D7, phễu, 12 chỉ số |

**Thứ tự gợi ý:** M8 → M9 → M10 → M11 → M12 → M13 → M14 → M15; L2-A chạy song song từ đầu.
