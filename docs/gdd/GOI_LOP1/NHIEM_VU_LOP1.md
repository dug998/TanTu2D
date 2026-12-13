# Nhiệm vụ lớp 1 – thứ tự làm, file cần đọc, tiêu chí xong

> **Phạm vi:** `chia_lop.md` lớp 1 (Q100, Q101):
> - cấp 1–10, 3 phái Kim / Hỏa / Thủy;
> - 12 map (thêm Đan Phòng Hậu Viện `MAP_910` cho B101 – v12), 10 quái, 3 boss, 18 chiêu, 26 nhiệm vụ (thêm `QST_L1_01` → B101, `QST_L1_02` → B103 – v12);
> - online qua server .NET + MySQL.
>
> **Nội dung lớp 1 lấy từ đâu:** `data/lop_noi_dung.csv` (lop = 1), `data/lop_asset.csv`.
> **Mỗi bước:** đọc file → làm → test → chạy server + 2 client → quay video ngắn → commit.

| Bước | Việc | Đọc | Xong khi |
| --- | --- | --- | --- |
| **T0** | Soát dự án cũ (chỉ đọc, không sửa). Phân loại mọi module / asset: ĐỘI_VIẾT (dùng lại), NSO (không dùng), CHƯA_RÕ (**coi như NSO**, không hỏi). Ứng viên dùng lại: map demo nhiều tầng cao, mẫu nhân vật, quy định style, bản HTML phái Kiếm. **UI cũ dựng tạm từ NSO: không dùng (Q102)** | 28 | Có `docs/PHAN_TICH_HIEN_TRANG.md` + danh sách dùng lại |
| **M0** | **Nền móng online.** 3 assembly; server .NET console; socket TCP + khung gói tin; MySQL: chạy `sql/schema.sql`, `tools/load_sql.py`, `sql/player_schema.sql`; đăng nhập, tạo nhân vật; text ID; RNG có seed; lệnh GM; log; tự nối lại | 21, 27, 32, `sql/`, `GOI_LOP1/CLAUDE.md` | Server chạy; 2 client trên 1 máy đăng nhập, tạo nhân vật (lưu DB), **thấy nhau đi lại** ở Vương Gia Thôn |
| **A0** (song song M1) | **Nhân vật ghép xương** (`nhan_vat_ghep_xuong.md`): bộ xương người + 8 hoạt ảnh; khuôn `KHUON_NV` + tờ khuôn bộ phận; `tools/cat_bo_phan.py`; ổ gắn + 3 hiệu ứng lớp 1 (`hieu_ung_ngoai_hinh.csv` lop = 1); Pixel Perfect Camera bật Upscale Render Texture. Dùng bộ phận xám tạm. Dựng **7 khuôn** (người nam, nữ, 4 chân, 2 chân, rắn, bay, khối) và chép ra `ref/khuon/`. Báo khách hàng gửi `gemini/lop1/1_nhan_vat/lan_01.md` (yêu cầu soạn sẵn) để Gemini vẽ thử bộ áo đầu | `nhan_vat_ghep_xuong.md`, `art_bible_lop1.md`, `mau_chuan/`, 22 §1 | Video 10 giây: 3 nhân vật xám khác màu chạy + chém đồng bộ, không pixel trôi lộ rõ (trượt → phương án dự phòng §7); vũ khí +8 sáng đúng tay |
| **M1** | **Chiến đấu + cảnh giới.** Chỉ số, hàm sát thương 8 bước, trạng thái; AI quái cơ bản; cấp 1–10; phá bình cảnh; **Thiên Kiếp 6 đợt + thẻ** (`thien_kiep*.csv`, `thien_kiep_the.csv`) | 01, 02, 20, 33, 47 | Checklist A1–A5, A8, A9; D4 (độ kiếp Trúc Cơ quay clip được) |
| **M2** | **3 phái, 6 chiêu mỗi phái.** Bộ xử lý theo `effect.loai`; VFX chiêu; chọn phái ở bàn tuyển đệ tử | 03, 43, 22 §2b | A6; D2 |
| **M3** | **Vật phẩm.** Túi, trang bị T0–T2, dòng phụ, **độ tinh 90–100 / Hoàn Mỹ**, cường hóa tới +8 (`cuong_hoa.csv`), đan Trúc Cơ, shop NPC, đồ rơi (`drop_pool`, `drop_map`) | 04, 05 §1–3 | A7; D7; cường hóa +8 vũ khí phát sáng |
| **M4** | **Thế giới lớp 1.** 11 map theo `thiet_ke_map_lop1.md` + Đan Phòng Hậu Viện `MAP_910` theo `thiet_ke_map_lop2.md` (§12 cân bằng: `can_bang_map_lop1.py` phải mã thoát 0; §14: dựng đủ trang trí theo bảng thông số `map_thong_so_lop1.csv`, landmark `OBJ_*`, bảng màu 40 + 6 màu môi trường); spawn; NPC; 26 nhiệm vụ; tân thủ (07 §3b.2, kỳ ngộ 3 phút); Lừa xám; boss B101–B103 theo `boss.csv` + `boss_phase` + `boss_co_che` + `boss_dat` (v12) | 06, 07, 12, `thiet_ke_map_lop1.md`, `thiet_ke_lop2.md` §4 (module DANH_DAN, QUA_DEU, DANH_DU) | B1–B3; D1, D3, D6 |
| **M5** | **UI 12 màn + treo máy + bế quan offline** | 11, `ui_lop1.md`, mockup Design, 20 §3 | C1–C4 |
| **M6** | **Xã hội lớp 1.** Chat (Thế giới, Tông, Đội, Riêng); tổ đội; ghép đội; Linh Huyệt 3 phòng; boss B102 nhiều người | 19, 08, 14 | D5; 5 client cùng đánh B102 không lỗi |
| **M7** | **Test nội bộ.** Ghi phễu `funnel_event` mỗi bước tân thủ; trang GM xem online; chạy 5–10 người trên LAN; video 60 giây | 24, 25, `mo-phong-ban-2` §3 | D8; báo cáo phễu (bao nhiêu % tới từng bước) |

**Mốc kiểm tra kỹ thuật** (file 17 §2c): Thiên Kiếp chạy đủ 6 đợt trên server, qua kiếp lưu đúng DB.
