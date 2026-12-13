# CHANGELOG GDD

## v12.0 – 13/12/2026 19:00 (Q108) – lớp 1 + lớp 2 đủ bàn giao

- Skill thật: 13 skill + 5 subagent (`GOI_LOP1/skills`, `GOI_LOP1/agents`); công cụ chạy được trong dự án.
- Lớp 2: map theo truyện (4 đổi tên, 9 map mới), bãi thiết kế riêng, `map_luat.csv`; 16 boss thành dữ liệu chạy + 17 module; chuỗi chính tuyến theo truyện; Thuận / Nghịch Tu + Hồng Lôi; bảng gia tộc, nghề, động phủ, linh điền, sự kiện.
- Art: art design lớp 1–2, art bible lớp 2, sửa vũ khí phái ở art bible lớp 1, VFX bằng Particle System, 180 yêu cầu Gemini soạn sẵn.
- Tài liệu mới: `thiet_ke_lop2.md`, `thiet_ke_map_lop2.md`, `ui_lop2.md`, `art_bible_lop2.md`, `art_design_lop1_2.md`, `GOI_LOP1/NHIEM_VU_LOP2.md`, `CAM_GIAC_LOP2.md`, `lich_lop3_5.md`.
- Kiểm lúc đóng gói: validate_data 0 lỗi (19 cảnh báo, 11.809 dòng); validate_v11 0 lỗi; kiem_cheo 50/50; parity 15/15; cân bằng map lớp 1+2 mã thoát 0 (0 bãi trượt, 0 lỗi vị trí); khóa style 10/10; SQL 158 bảng, 113 khóa ngoại, kiểm khóa trên dữ liệu 0 lỗi; thẻ tồn tại đủ (0 thẻ thiếu).

## v11.11 – 13/12/2026 17:30 (Q107) – bản gửi kiểm độc lập

- 3 màn UI v2 + luật màn chức năng (§9); `ui_mockup/` (mã + ảnh).
- Sửa tham chiếu dữ liệu sai tên; thêm `error_code.csv`, `palette_master.png`; danh sách bảng chưa có theo lớp (`chia_lop.md`).
- Xóa sót "bản offline" ở 00, 14, 17; ghi file 44 chưa cập nhật v11.
- `nguon/` (G15, G17), `GOI_LOP1/DANH_MUC_GOI.md`.

## v11.10 – 13/12/2026 11:20 (Q106)

- Map lớp 1 theo truyện / phim (G17): đổi tên 5 map (ID giữ); `doi_chieu_g17.md`; `thiet_ke_map_lop1.md` §2–10, §13, §14; `data/map_thong_so_lop1.csv`; `map_brief`; B103 = Huyền Đạo Tông.
- 31 vật thể map `OBJ_*` + 6 công trình `BLD_*` mới; `gen_chia_lop.py` xếp lớp cho `OBJ_<map>`; `gen_v11_art.py` giữ cột frame ghép xương (Q105).
- Bảng màu môi trường 6 màu (22 §1.2); `khoa_style.py` áp cho TS_, BLD_, OBJ_; `test_khoa_style.py` 10/10.

## v11.9 – 13/12/2026 10:55 (Q105)

- Nhân vật ghép xương: `nhan_vat_ghep_xuong.md`; `data/hieu_ung_ngoai_hinh.csv`; `asset_list` cột frame (nhân vật, quái, NPC, boss, tọa kỵ, thú: tờ bộ phận); `art_spec` (CHR, MOB, NPC); file 40 ghi chú; art bible; CLAUDE §7; NHIEM_VU A0.
- Đợt 0: `doi_chieu_g15_dot0.md`, thư mục `mau_chuan/` (khung UI + 2 icon dùng thật).
- `khoa_style.py` dò lưới tỉ lệ lẻ, UI bỏ luật viền tối, đo chiều cao chỉ với ảnh toàn thân; `test_khoa_style.py` 9/9.

## v11.8 – 13/12/2026 10:30 (Q104)

- Ảnh pixel vào game do Claude Code làm bằng PixelLab MCP; Gemini chỉ key art. NHIEM_VU thêm A0 khóa phong cách.
- Bảng UI 45 màu (22 §1.3). Đợt 0 sửa thành áo phái T1.
- `khoa_style.py`: sửa dò lưới, chèn nền khung nhỏ, đo chiều cao nhân vật; thêm `tools/test_khoa_style.py`.

## v11.7 – 13/12/2026 09:20 (Q103)

- Bàn giao bằng git (lệnh gửi / nhận viết lại; mẫu `.gitignore`, `.gitattributes` ở `GOI_LOP1/khung/`).
- Map: sửa `spawn.csv` 5 map lớp 1 (hết tọa độ mẫu; 16 quái, hồi 6 giây); thêm `map_duong.csv`; công cụ `tools/v11/can_bang_map_lop1.py`; `thiet_ke_map_lop1.md` §12 cân bằng, §13 gốc truyện / phim; NHIEM_VU M4 dựng khối xám tới khi có G17.
- Asset: `tools/khoa_style.py` khóa style bằng máy; `ban_giao.py asset` chạy khóa style trước khi đưa ảnh vào game; art bible §2b; lệnh cập nhật asset có mẫu chuẩn + ảnh so sánh.

## v11.6 – 13/12/2026 09:10 (Q102)

- Thêm `phan_tich_ui_ux_lop1.md`: quy trình UI/UX studio, thước đo, chấm bản cũ, HUD v3. `ui_lop1.md` §6–7, file 11 §2 theo v3. Canvas UI cũ (dựng tạm từ NSO) không còn là tham chiếu.
- Bốn câu lệnh của khách hàng: `GOI_LOP1/lenh/` (4 file), `tools/ban_giao.py`, `GOI_LOP1/MAU_TIEN_DO.md`, `BAT_DAU_O_DAY.md`, CLAUDE §8 (cấu trúc thư mục).
- Bỏ mọi chỗ bắt khách hàng chọn / duyệt: file 02 §3.7, 17, 21 §10–11, 26, 28, 32, 33, art bible, CLAUDE §1, §7.

## v11.4 – 13/12/2026 09:40 (gói bàn giao lớp 1)
- **Q101:** lớp 1 chạy online (server .NET + MySQL); 3 phái Kim / Hỏa / Thủy; tên hiển thị theo truyện, ID cố định; luật tự quyết cho Claude Code; dùng lại code đội tự viết.
- **SQL:**
  - `sql/schema.sql` (142 bảng tĩnh, 101 khóa ngoại, sinh bởi `tools/gen_sql.py`);
  - `sql/player_schema.sql` (13 bảng);
  - `sql/khoa.json`;
  - `tools/load_sql.py`.
  - Kiểm bằng cách nạp toàn bộ CSV vào SQLite: 0 lỗi khóa.
- **Thêm:** schema bảng `realm`.
- **Tài liệu mới:**
  - `thiet_ke_map_lop1.md` (11 map, luật M1–M9);
  - `ui_lop1.md` (12 màn + thông báo theo canvas UI cũ);
  - `art_bible_lop1.md`;
  - `GOI_LOP1/` (CLAUDE.md, NHIEM_VU, CAM_GIAC, TU_QUYET_MAC_DINH, README).
- **CLAUDE.md thay mới:** bỏ "hỏi lại khi lệch". **File 28:** bỏ mục "Câu hỏi", thay bằng tự quyết. **File 21:** chỉ còn một đường online.
- `chia_lop`: lớp 1 có 11 map (thêm Thanh Vân Trấn, Linh Huyệt).

## v11.3 – 13/12/2026 08:15
- **Q99** (G14): lịch mở tính năng D1–D7 (file 07 §3b); PK từ Trúc Cơ 3; lập gia tộc từ Trúc Cơ 5; kênh Tông từ ngày 1; 12 chỉ số giữ chân.
- **Q100:** chia 5 lớp làm.
  - Tài liệu: `chia_lop.md`; file 17 thêm §2d.
  - Dữ liệu: `data/lop_asset.csv`, `data/lop_noi_dung.csv`.
  - Tool: `tools/v11/gen_chia_lop.py`.

## v11.2 – 12/12/2026 21:45
- **Áp Q94–Q97** (sau soát độc lập G11, kiểm truyện G12, atlas + phim G13).
- **Kho chung SĐT:** chỉ nhận đồ giao dịch được và đồ khóa phát sinh; trần theo SĐT; tài khoản phụ bỏ qua tân thủ.
- **Boss:** `boss_v11` có 64 boss.
  - Bỏ B715.
  - Thêm B103, B207, B513.
  - B405 về Kết Đan; B407 về Hóa Thần.
  - B717 Vọng Nguyệt có 2 pha.
- **Thú:**
  - Lôi Oa thuần phục ở Hóa Thần (B513), tiến hóa ở B711.
  - Xạ Thần Xa yêu cầu Vấn Đỉnh.
- **Cổ Thần sao:** sao 1 Hóa Thần, sao 2 Anh Biến, sao 3 Vấn Đỉnh.
- **Bước 2:** còn 10 tuyến (bỏ Tôn Thái); LT45.
- **Tài liệu mới:** `doi_chieu_g11.md`, `doi_chieu_g12.md`, `doi_chieu_g13.md`, `tham_chieu_phim_art.md`.
- **Cây truyện:** thêm §13, §14.

## v11.1 – 12/12/2026 20:50
- Áp quyết định Q89–Q93:
  - tọa kỵ có cấp và sao 0–9;
  - 4 ô trang bị thú;
  - ba hệ tu (tu chân là chính);
  - bộ Cổ tộc / Tiên;
  - cải trang phe;
  - danh hiệu truyện;
  - hệ số PvP ×0,5.
- **Bảng mới:** `toa_ky_v11` (20), `trang_bi_thu` (20), `toa_ky_sao` (9), `co_toc_bo` (12), `cai_trang_phe` (11), `danh_hieu` (29).
- **server_config thêm:** `toa_ky`, `co_toc`.
- **Tool:** `tools/v11/gen_v11_toaky.py`, `tools/sim/sim_co_toc_pvp.py`.
- **Đối chiếu G9 / G10:** `doi_chieu_g9_g10.md`.

## v11 – 12/12/2026 ("Tán Tu: Bên Lề Thiên Đạo")
- Áp sổ quyết định Q01–Q88 (`claude/so-quyet-dinh.md`). Đổi tên game; cảnh giới 1 "Luyện Khí" → "Ngưng Khí" (Q78).
- **Dữ liệu mới:**
  - `boss_v11` (62), `pet_story` (10), `y_canh_nhanh` (3), `thuat_dao` (3);
  - `phap_bao_bac` (20), `phap_bao` (20), `do_tinh_luat`, `pham_tam`;
  - `co_buoc2` (11), `realm_buoc2` (6);
  - `tan_hon` + `tan_hon_loi`, `dong_hanh_loi` (66);
  - `ten_rieng` (92), `co_giao_dich`.
  - Vật phẩm mới: `ITM_LENHBAI_LN`, `ITM_SUCDIA_7/30`, `ITM_NGUYENTHACH`.
- **server_config thêm:** giao_dich, bua, tai_khoan (5 acc/SĐT), pho_ban_so_nguoi, ti_le_roi_chinh_nong, canh_gioi, do_thach, luyen_v11, di_bao, suc_dia_lenh, trận cổ Cổ Thần Chi Địa.
- **item.csv:** 44 món đổi cờ khóa theo Q53/Q79 (`tools/v11/ap_giao_dich.py`).
- **vfx_spec** +24, **art_spec** +2, **asset_list** 1.334 dòng (lấp TSP_09 ảnh), **dev_spec** +6.
- **Tool mới:** `tools/v11/gen_v11_dot1.py`, `gen_v11_art.py`, `ap_giao_dich.py`, `validate_v11.py` (LT35, LT36, LT38–LT46); `tools/sim/sim_v11_xa_hoi.py` (bản 1 + 2).
- File 04, 05, 06, 07, 09, 13, 14, 16, 18, 19, 22, 25, 37, 41, 43, 47 có mục v11.
- **Kiểm:** validator 0 lỗi (8.890 dòng), kiểm chéo 50/50, parity 15/15, v11 0 lỗi.

# Nhật ký thay đổi bộ GDD

## v10.1 – 11/12/2026 (sửa kiểm chéo Gemini, trang bị cuối game, chống lạm phát, gift code)
- Mới: file 49. Tinh luyện dòng phụ mở ở Hóa Thần (file 04 §5 trước để bản sau) + phí theo giờ thu nhập; dòng phụ vào `dong_phu.csv`; Tẩy Luyện Phù giá ×1,12 mỗi phù trong tuần; gift code 5 loại, trần 6 giờ thu nhập/tháng, đồ khóa.
- **Đổi số:** PvP khắc ±15% → ±10%; Chiêu Văn PvP ×0,5 → ×0,3; Phân Quang 20–40% → 10–20%; Bạo PvP = 0; Nhập Môn Xích Viêm −10% phí +1..+6 → −8% mọi mức + luyện đan cấp 1–2 +5%; Rương Đồng Đoạt Bảo khóa Cấm Chế → phá 8 giây.
- Sửa: DA_VE/XONG; 1 ô = 64 px ở VFX; QST_MAIN_402 → ACT_PHOBAN_NH; QST_MAIN_301 → ACT_KHAOHACH (mới); QST_TAYDAN đủ 3 bảng; `boss_object.csv`; `dev_spec` EQ_ID; quyền lợi Hóa Thần; KC_007; Vấn Đáp trong bí cảnh; tách cột Đoạt Bảo (1,3–1,5 lần cày, không phải 20).
- Luật Tâm Ma tâm cảnh: bóng không chép hồi máu/khiên, hồi máu người chơi ×0,5, Tâm Hỏa từ giây 20, hòa so sát thương. Hệ số Mộc chốt bằng chơi thử thật.
- Kết quả: Vấn Đỉnh tiêu/kiếm 0,36–0,63 → ≈ 0,99 (chuẩn, cày); cấp 63 ngày 140–145 (chuẩn), 87–90 (cày). Validator LT1–LT32 0 lỗi; kiểm chéo 50/50; parity 15/15.

## v10 – 09/12/2026 (cẩm nang người chơi, sự kiện giữ chân, agent skill, chơi thử)
- Mới: file 44 Cẩm nang (web hướng dẫn, luật ngôn phong, mẫu patch note), 45 Sự kiện (deco theo mùa, chỉ số ngẫu nhiên, thuê 3/7/30/90 ngày/vĩnh viễn), 46 Agent skill + checklist quay video, 47 Hệ thống mới (Tâm Ma, phẩm Kết Đan, Chiêu Văn, Đoạt Bảo, lịch, trang phục giai đoạn 1), 48 Số liệu chơi thử.
- **Đổi số:** sét Thiên Kiếp theo máu gốc người chơi, bỏ qua Thủ (cũ: theo Thủ – Kim qua 24%, Thổ 100%); Hộ Mạch Đan +12% → +6% máu; Hộ Tâm Đan 2% → 1%/đợt; Tị Lôi Phù 2 → 1 lá; ngẫu nhiên sét 0,6–1,8. Kết quả: có chuẩn bị 66–70%, không chuẩn bị 16–20%.
- Bảng mới: `tam_ma_phai`, `ket_dan_pham`, `kiep_sim`, `chieu_van`, `chieu_khieu`, `chieu_van_pvp_test`, `doat_bao_rule`, `doat_bao_pool`, `lich_ngay`, `han_su_dung`, `fashion_roll`, `su_kien_xu`, `deco_theme`, `deco_prop`, `deco_quota`, `agent_skill`, `cam_nang_trang`, `playtest_*`. Cột mới: `shop.han_ngay`, `thien_kiep.tam_ma*`, `outfit.trang_thai_art/du_phong/giai_doan`, `dao_cap.xung_*`.
- Công cụ: `tools/sim/` (mô phỏng chạy lại được, chế độ ĐO không sửa số), engine chơi thử Python = JS (15/15 khớp). Validator LT21–LT28: 0 lỗi. Kiểm chéo 45/45 (KC_056–063).
- Chưa chốt: luật tâm cảnh cho phái Mộc (file 47 §2) – chốt bằng chơi thử thật.

## v9 – 08/12/2026 (thời trang ghép lớp, kinh tế, 5 phái, combo + VFX, câu 7 riêng 100%)
Bối cảnh: người dùng yêu cầu (1) 40 bộ trang phục và nhiều hơn (mặt nạ, đồ sự kiện có buff), thêm về sau phải dễ; (2) mô phỏng kinh tế đầy đủ; (3) 100% thẻ trả lời riêng, hết lý do chung theo nhóm; (4) giả định 5 hướng phát triển theo 5 tông, mô phỏng PvP/solo/đi ải để thấy mạnh yếu (như NSO); (5) combo chiêu hay, VFX top-down rõ.
- Mới: file 40 Thời trang ghép lớp, 41 Mô phỏng kinh tế, 42 Năm phái mô phỏng, 43 Phối hợp chiêu + VFX. Thẻ tồn tại 1060 (từ 970): +15 phối hợp, +11 gói nội dung, +6 bộ, +5 mốc sưu tầm, +9 ô thời trang, +27 món ngoại hình, trang phục 25 → 41.
- Bảng mới: `fashion_slot`, `fashion_piece`, `fashion_set`, `fashion_collection`, `fashion_cap`, `content_pack`, `combo`, `vfx_spec`, `bo_di_mat_gi`, `item_effect`, `cuong_hoa_bac`, `pvp_he_so`, `sect_identity`, `pvp_matrix`, `team_sim`, `econ_*`.
- Sửa dữ liệu theo mô phỏng: kỹ năng 5 phái (ghi chú 'v9:' trong effect), hệ số đánh thường và tốc chạy từng phái, quái thường yếu đi theo cảnh giới, tinh anh/thủ lĩnh mạnh hơn, phí cường hóa theo bậc (đơn điệu), thuốc có effect thật.
- Lỗi tìm được: (a) mọi phái gây sát thương gần như nhau – không có bản sắc; (b) tiền thuốc khi treo gấp ~11 lần thu nhập; (c) phí cường hóa × (bậc+1) làm tiêu/kiếm lệch 0,7–1,2; (d) thuốc chỉ có trong văn, không có effect; (e) chỉ 1 combo trong toàn bộ dữ liệu.
- Kết quả: người chơi chuẩn tiêu/kiếm Trúc Cơ 0.863 → Vấn Đỉnh 0.944; thuốc ≤ 14% thu nhập; PvP mỗi phái thắng 45–56% ở level 18/36/54.
- Công cụ: `validate_data.py` thêm LT14–LT20; `run_all_v9.sh`. 0 lỗi; kiểm chéo tự động 37/37 đạt (thêm 10 khẳng định v9, KC_046–055).

## v8 – 08/12/2026 (làm hết, tông môn, 6 hệ đạo, ba lăng kính, kiểm chéo)
Bối cảnh: người dùng chốt (1) làm hết danh sách hoãn, (2) tông môn phải thiết kế kỹ, (3) chọn cả 6 chất Tiên Nghịch nhưng hợp cốt truyện dài, (4) thêm luật cho art, dev, người chơi, (5) tài liệu để 2–3 AI kiểm chéo, (6) cây phát triển chơi thử được, (7) Lead GD phải tự quyết và phản biện, không hỏi nhiều.
- Mới: file 36 Tông môn, 37 Sáu hệ đạo, 38 Luật ba lăng kính, 39 Kiểm chéo. Thẻ tồn tại 970 (từ 711), 12 câu + `art_id`, `dev_id`.
- Bảng mới: `sect_profile`, `sect_zone` (65 khu), `sect_relation`, `dao_he`, `dao_cap` (60 cấp), `skill_dao`, `story_arc` (8 chương), `dao_lu_cap`, `cosmetic`, `art_spec`, `art_ref`, `dev_spec`, `realm_quyen_loi`, `boss_value`, `kiem_cheo`.
- Tông môn: map 56×44, 4 tầng, 13 khu khóa theo chức vị; hậu môn GATE_36–40 cùng mở level 10; Xích Viêm Môn dời vị trí; 30 NPC tông mới; nhiệm vụ tông 3 chương mỗi phái; Nhập Môn ở Nội môn.
- Làm hết danh sách hoãn v7: đạo lữ, boss 003–008, sự kiện Hè/Trung Thu/Bách Quỷ/Tuyết Linh, 23 món phô diễn, 25 NPC trạm.
- Sửa lỗi tìm được khi rà v8: (a) **Thủ hộ sơn môn** đã có trong file 08 nhưng không có trong dữ liệu – đưa 6 hoạt động tuần vào `activity.csv`; (b) `ACT_NGUHANH` (văn bản) ≠ `ACT_PHOBAN_NH` (dữ liệu) – thống nhất theo dữ liệu; (c) thẻ kỹ năng ghi icon 48 px, file 13 và 22 ghi 32×32 – sửa về 32×32; (d) rương boss dùng chung một bảng cho boss level 27 và 63 – tính lại theo cảnh giới; (e) tiềm năng 'Thần Thức' trùng tên hệ mới – đổi hiển thị thành Ngộ Tính.
- Công cụ: `validate_data.py` thêm LT7–LT13; mới `kiem_cheo_auto.py` (28 khẳng định tự kiểm). Kết quả: 0 lỗi; 28/28 đạt.
- Ảnh: `ref/ban_do_the_gioi_v8.png`, `ref/tong_mon_khu_v8.png`. Web cây phát triển chơi thử: `NghichThien_cay_phat_trien_v8.html`.

## v7 – 08/12/2026 (luật tồn tại, bản đồ thế giới)
Bối cảnh: người dùng chỉ ra v5/v6 "chỉ vẽ bề ngoài": map phẳng, item và mọi thứ không trả lời được trông ra sao, ở đâu, lấy thế nào, để làm gì; Claude Code hỏi rất nhiều; map và quái lộn xộn, bản đồ một chiều.
- Mới: file 34 Luật tồn tại (10 câu, LT1–LT6, quy trình thêm thứ mới), file 35 Sổ tồn tại (711 thẻ), `ton_tai.csv`.
- Mới: `item_source.csv` (1.144 nguồn), `item_use.csv`, `recipe.csv` (111 công thức), `activity.csv`, `daily_task.csv` (11 mẫu), `outfit.csv` (25), `sect_rank.csv` (7), `event_drop.csv`, `world_map.csv`, `map_gate.csv` (35 cổng), `map_brief.csv` (47 map, tầng cao).
- `item.csv` +86 vật phẩm (linh văn, rương, nguyên liệu phụ, sự kiện Tết/Giỗ Tổ/Trung Thu); `shop.csv` +55 dòng; `drop_pool.csv` bỏ dòng giữ chỗ EVT_*, thêm rơi cho vật phẩm mồ côi và bảng rơi rương.
- Bỏ "bí tịch" (học kỹ năng bằng cống hiến, `skill.hoc_phi_conghien`). Cắt 5 trạng thái không ai dùng. Thêm 5 NPC bảng vàng tông.
- Bản đồ thế giới vẽ lại: nhánh, vòng, đường tắt phi kiếm/thuyền/lối ẩn; `ref/ban_do_the_gioi_v8.png`. Khu quái gán tầng (`spawn.tang`).
- `validate_data.py` thêm kiểm tra Luật tồn tại, đồ thị map, tầng khu quái: 0 lỗi.

## v6 – 07/12/2026 (độ thực thi)
Rút kinh nghiệm v5: markdown chi tiết nhưng CSV có nhiều câu văn, Claude Code chỉ dựng được phần đầu.
- Mới: file 32 Chuẩn dữ liệu (CSV là nguồn sự thật, bp/ms/×100, nội suy lv1–lv10, hệ effect dùng chung, schema mọi bảng, `data/_schema.json`).
- Mới: file 33 Máy trạng thái + trường hợp biên: kỹ năng (11 bước kiểm tra, mã lỗi), tu vi, phá bình cảnh, Thiên Kiếp, nhiệm vụ, AI quái, chết.
- Mới: `tools/validate_data.py` (0 lỗi trên bộ v6).
- Bảng mới: effect (169), buff (41), summon, ai_profile (9), mob_rank, mob_skill (24), boss_phase, quest_objective, quest_reward, unlock (36), tutorial_step (17), text (793 khóa).
- Viết lại: skill (70, hết câu văn), thien_kiep_the (12, theo effect), mob (thêm AI), boss (hệ số, trạng thái DUYET/NHAP), quest (36, mục tiêu + thưởng dạng mã), npc (69, tọa độ số, mã ASCII, thêm 30 NPC tông môn với vai trò dùng chung NPCR_*), map (level, kích thước dạng số).
- Sửa lỗi dữ liệu v5: dòng lệch cột ở quest.csv (chính tuyến thiếu cột thưởng) và npc.csv (NPC_080, NPC_081); mã NPC có dấu (`NPC_TKIM_CHƯỞNG`…); CRLF ở item.csv, material.csv; hướng NPC "Xuống/Lên" không hợp với sprite 1 hướng.
- File 01, 02, 03 có mục "Trường hợp biên" trỏ tới file 33. File 01, 02, 03, 06, 07, 20 ghi rõ CSV nào là chuẩn.
- Đề xuất chờ duyệt: mất kết nối giữa Thiên Kiếp không còn tính thất bại (file 33 mục 4.4).

## v5 – 07/12/2026
- Tiền tệ: HUD chỉ 3 loại (Linh thạch, Linh Ngọc, Cống hiến); điểm gia tộc, vinh dự, xu sự kiện chỉ hiện trong màn hình riêng (file 05).
- Mới: trận pháp truyền tống thượng cổ, phí bằng linh thạch phẩm cao, cực phẩm, tiên ngọc cho GĐ3 (file 12 mục 3b; NPC_COTRAN, OBJ_COTRAN).
- Thọ nguyên phạt nhẹ: −5% / −10% tu vi, −5% phá bình cảnh, −5% kháng lôi, ±3% khi đánh người cùng cảnh giới; bỏ mức −40%/−15% (file 02 mục 4.4).
- Chat: bản test và máy chủ nhỏ chỉ mở 4 kênh (file 14).
- Khu mở theo nhu cầu, mặc định 3 khu mỗi map (file 25 mục 3).
- Cấu hình mới: tho_nguyen, chat_kenh_mo, truyen_tong_co, khu_mo_san (file 25 mục 3b, server_config.json).
- Máy chủ nhỏ Tết Âm 50–100 người (file 21 mục 9c); lịch phát hành Tết Dương / Tết Âm (file 17 mục 2c).
- File mới: 29 Kinh doanh, 30 Người chơi mục tiêu, 31 Marketing và video.

## v4 – 29/11/2026
- Sprite 1 hướng, điểm neo vũ khí, file 27 giao thức, 28 tích hợp dự án, vấn đáp, thành tựu, lời chào NPC.
