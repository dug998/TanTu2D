# Thiết kế lớp 2 – Tán Tu: Bên Lề Thiên Đạo (13/12/2026, Q108)

> **Lớp 2 = bản chơi nội bộ Tết Âm** (file 17 §2c): cấp 10–27 (Trúc Cơ → Kết Đan), thêm 2 phái Thổ (Hậu Thổ Tông) và Mộc (Thanh Mộc Cốc), toàn bộ xã hội và kinh tế tuần đầu, máy chủ 50–100 người.
> **File này thắng GDD `00`–`49` khi lệch** (CLAUDE.md §1). File đi cùng: `thiet_ke_map_lop2.md`, `ui_lop2.md`, `art_bible_lop2.md`, `art_design_lop1_2.md`, `GOI_LOP1/NHIEM_VU_LOP2.md`, `GOI_LOP1/CAM_GIAC_LOP2.md`.
> **Dữ liệu sinh bằng** `tools/v12/gen_lop2_*.py` (studio chạy). Claude Code không chạy các bộ sinh này; chỉ đọc CSV.

## 0. Lớp 2 gồm gì (đo từ dữ liệu)

| Nhóm | Số | Nguồn |
| --- | --- | --- |
| Map | 25 (17 cũ + 8 mới: Vực Ngoại Chiến Trường, 6 phó bản / bí cảnh, Hỏa Phần Hỏa Sơn). Lớp 1 thêm 1 map: Đan Phòng Hậu Viện `MAP_910` (B101) | `lop_noi_dung.csv` lop = 2 |
| Quái | 18 (14 bãi + Du Hồn, Hắc Phong Linh, 2 quái map vé) | `mob.csv` |
| Boss truyện | 13 (B201–B207, B301–B306) + sửa B101–B103 của lớp 1 | `boss.csv`, `boss_phase.csv`, `boss_co_che.csv`, `boss_dat.csv` |
| Nhiệm vụ | 32 (chính tuyến 25 bước (`QST_L2_00`…`QST_L2_15` + 9 bước cũ; nhánh tông, tàn hồn 2, Đoạt Cơ) | `quest*.csv` |
| Kỹ năng | 37 (A05–A06, P03 của 3 phái cũ + đủ bộ phái Thổ, Mộc) | `skill.csv` |
| Hệ thống | §1 | GDD + bảng v12 |

## 1. Hệ thống lớp 2 – đọc ở đâu, dữ liệu nào, chốt gì

| Hệ thống | GDD | Dữ liệu | Chốt v12 (thắng GDD cũ khi lệch) |
| --- | --- | --- | --- |
| 2 phái mới Thổ, Mộc | 03, 36, 42 | `sect*.csv`, `skill.csv`, `outfit.csv` | Vào được từ lớp 2. Người chơi lớp 1 muốn sang phái mới: đổi phái theo Q58 (1 lần/30 ngày, lần đầu miễn phí) |
| Kết Đan, phẩm Kết Đan | 02, 47 | `realm.csv`, `ket_dan_pham.csv`, `thien_kiep*.csv` | Như GDD |
| **Đạo tâm Thuận / Nghịch Tu** | §2 file này | `tu_dao.csv` | GDD cũ chưa có đặc tả: §2 là đặc tả duy nhất |
| Hồng Lôi Cực Cảnh | §2 | `tu_dao.csv`, `EF_HONGLOI_*`, `VFX_HONGLOI` | Chỉ Nghịch Tu, từ Kết Đan 1 |
| Phi kiếm, linh thú, khí linh | 04 | `toa_ky_v11.csv`, `pet_story.csv`, `dong_hanh_loi.csv` | Khí linh lấy từ B302 (`QST_L2_12`) |
| Trang bị thú bậc 1 | 04 v11 | `trang_bi_thu.csv` | Bậc 1 rơi ở map Kết Đan + boss lớp 2 (Q89) |
| Thời trang tông | 40 | `fashion_*.csv` | Hiệu ứng gắn ổ xương (`hieu_ung_ngoai_hinh.csv`), không vẽ frame |
| Chợ, giao dịch | 05, 16 | `co_giao_dich.csv`, `server_config.giao_dich` | Chợ **mua** mở từ lv 5 (`FEAT_CHO`); **bán / giao dịch** từ Trúc Cơ 1 (Q56) |
| Lệnh bài Linh Ngọc, đổ thạch | 05 v11 | `server_config.giao_dich`, `do_thach` | Như Q57, Q86, Q94 |
| Nghề phụ | 18 | `recipe.csv`, `nghe_bac.csv` | **Bậc 1–9** (thay bảng 1–10). Nghề chính chọn ở `QST_MAIN_303` (Kết Đan 2), tới bậc 9; nghề phụ tới bậc 6; lớp 2 dùng tới bậc 3 |
| Động phủ, linh điền | 18 §5 | `dong_phu_cap.csv`, `seed.csv`, `MAP_905` | Mở Kết Đan 2 |
| Gia tộc | 09 §1 | `gia_toc_cap.csv`, `gia_toc_kynang.csv`, `MAP_906` | Lập từ **Trúc Cơ 5** (Q99) ở **Gia Tộc Điện Phân Đường** (`NPC_GIATOC_002`, Hằng Nhạc Trấn) hoặc Lạc Hà Thành. `QST_MAIN_302` dời về lv 14. `FEAT_GIATOC` = lv 14 |
| PK, sát khí | 09 §3 | `map_luat.csv` | Mở từ **Trúc Cơ 3 = lv 12** (`FEAT_PK`). Luật từng map ở `map_luat.csv` (§3) |
| Tổ đội, ghép đội, bạn bè, thư, kênh Tông | 19, 14 | – | Như GDD |
| Hoạt động | 08 | `activity.csv` | Thêm 17 hoạt động lớp 2 (§5) |
| Sự kiện mở server + Tết | 15 | `event.csv`, `event_drop.csv`, `shop.csv` | Tết 2027: 30/1 – 15/2/2027 |
| Nạp: gói Trúc Cơ, thẻ tháng, Tu Tiên Lệnh | 23 | `shop.csv` | Chỉ bật khi có cổng thanh toán hợp pháp (Q45); máy nội bộ: nạp thử bằng lệnh GM |
| 12 chỉ số giữ chân, đổi nóng | 25, Q99 | `server_config.json` | Như GDD |
| Mật khẩu cấp 2, khóa món, tìm lại đồ, mời bạn | 14, Q58 | – | Như Q58 |

## 2. Đạo tâm Thuận / Nghịch Tu + Hồng Lôi (đặc tả duy nhất)

- **Chọn:** nhiệm vụ `QST_L2_00` (lv 11, ngay sau phi kiếm). Mục tiêu `CHOOSE_DAOTAM` mở màn `UI_DAOTAM` (2 thẻ, §9 luật màn chức năng). Chưa chọn thì mặc định **Thuận**, không chặn chuỗi chính.
- **Đổi:** 1 lần duy nhất, ở Truyền Công trưởng lão, mất 50% tu vi tầng hiện tại (Q95).
- **Số liệu** ở `tu_dao.csv`:

| | Thuận Tu | Nghịch Tu |
| --- | --- | --- |
| Tu vi nhận | ×1,0 | ×0,8 |
| Đánh người **cùng đại cảnh giới** | ×1,0 | chỉ số ×1,08 |
| Thiên kiếp | 6 đợt | 7 đợt (thêm đợt "Thiên Khiển", dùng hình Thiên Khiển Sứ Giả thu nhỏ) |
| Lôi phạt | – | Đứng yên > 3 phút ở map ngoài vùng an toàn: mỗi phút 3% bị 1 tia lôi (cảnh báo 1,5 giây, né được, mất 10% HP) |
| Nhánh riêng | – | `QST_NGHICH_1` Đoạt Cơ (Q34: chỉ là nhiệm vụ trong nhánh) |
| Thần thông | – | **Hồng Lôi Cực Cảnh** từ Kết Đan 1 (`FEAT_HONGLOI`) |

- **Hồng Lôi:** ô kỹ năng riêng cạnh ô chiêu 4 (trang 1 vòng cung). 1 mục tiêu, tầm 6 ô, hồi 180 giây. `EF_HONGLOI_1`: 400% Công, sát thương chuẩn; **lên người chơi tối đa 25% HP tối đa mục tiêu** (bộ xử lý DAMAGE đọc `tham_chieu = TRAN_HP_MUC_TIEU_BP=2500`). `EF_HONGLOI_2`: phản phệ 8 giây. VFX: sét đỏ lõi trắng, 1 khung chớp trắng (Q51).
- **Trần chung Q39:** tổng lợi thế vượt cảnh (đấu ý + Nghịch Tu + báo thù) ≤ 20%. Server cộng các hệ số rồi kẹp trần.
- Số là **khởi điểm**: chỉ chỉnh qua `tt-can-bang` + quyết định studio.

## 3. Luật vùng mọi map (`map_luat.csv`)

| Vùng | PK | Sát khí | Chết | Map lớp 1–2 |
| --- | --- | --- | --- | --- |
| `AN_TOAN` | Không (chỉ tỉ thí) | – | Thường | Thôn, trấn, thành, 5 tông, map vé V01, mọi phó bản / sự kiện |
| `CO_DIEU_KIEN` | Theo chế độ PK, từ lv 12 | Có | File 09 §3.2 | Mọi bãi lớp 1–2 trừ Tu Ma Ngoại Hải |
| `TU_DO` | Mọi người từ lv 12 | Không | 20% rơi 1 món túi không khóa | **Tu Ma Ngoại Hải** `MAP_304` (Q21; bù tu vi +15%, rơi +20%) |
| `PHE` | Khác phe | Không | Về doanh trại phe | **Vực Ngoại Chiến Trường** `MAP_802` |

**Vực Ngoại – phe:** lần đầu vào chọn Hỏa Phần hoặc Tuyên Vũ (nhận `ITM_LENH_PHE`). Đổi phe 1 lần/tuần ở `SHOP_PHE` (50 Du Hồn Tinh). Server tự gợi ý phe ít người hơn (+10% Du Hồn Tinh cho phe ít người khi chênh > 20%). Rơi khỏi đảo đá = về doanh trại, không chết.

## 4. Boss: 17 module cơ chế (`boss_co_che.csv`)

Pha và chiêu chạy bằng hệ có sẵn (`boss_phase`, `mob_skill`, `effect`, `boss_object`). Phần hệ đó **không biểu diễn được** viết thành module server riêng, mỗi mã một lớp C# nhỏ, đọc `tham_so`:

| Mã | Boss | Server làm gì |
| --- | --- | --- |
| `DANH_DAN` | B101 | Thua: trừ `thua_mat_bp` số vật phẩm nhiệm vụ đang giữ |
| `QUA_DEU` | B102 | Hồi sinh theo chu kỳ; thông báo trước; rương cho mọi người đạt `nguong_st_bp` |
| `DANH_DU` | B103 | Vòng 1:1 bán kính 8 ô; thua về 1 HP, không mất gì |
| `PHUC_KICH` | B201 | Trạng thái "nấp" khi đứng trong vật `OBJ_911_BUI_NAP`; đòn đầu từ nấp: buff + choáng hộ vệ; bị phát hiện: boss +công |
| `DOT_VAT_THE` | B202 | Mỗi vật thể còn sống: boss hồi `hoi_bp` mỗi `chu_ky_ms` |
| `NUOT_HON` | B203 | Chu kỳ xóa mob chỉ định trong bán kính, cộng tầng công cho boss |
| `DAY_RA` | B203 | Đẩy lùi theo hướng chiêu; ra ngoài đảo = về doanh trại |
| `PHE` | B204 | 2 chỗ đặt theo phe; hạ tướng phe địch: buff cả phe (kể cả offline) + rương người tham gia |
| `NUI_LUA` | B205 | Đổi `cd_ms` của chiêu phun theo pha |
| `KENH_PHA` | B206 | Kênh 3 giây trong vòng; bị đánh / di chuyển thì ngắt; hết giờ còn mắt trận: tắt Truyền Tống Trận Hằng Nhạc Trấn 60 phút |
| `CHAY_THOAT` | B207 | Cảnh riêng có đồng hồ; boss bất tử đuổi theo; tới đích = xong |
| `HUT_MAU_DAY` | B301 | Dây nối boss → mục tiêu; có người đứng trên đoạn dây (cách ≤ 0,5 ô) thì đứt + boss choáng |
| `THU_PHUC` | B302 | HP ≤ ngưỡng: boss ngừng đánh, hiện nút kênh cho người làm nhiệm vụ chỉ định |
| `SONG_DANG` | B303 | Bán kính sân theo pha; ngoài vòng mất %HP mỗi giây |
| `TRUY_SAT` | B304 | Chọn mục tiêu sát khí cao nhất; hiện vị trí; chu kỳ đòn; thưởng sống / thưởng hạ |
| `O_SUP` | B305 | Lưới ô, cảnh báo, sụp, liền lại |
| `ME_CUNG` | B306 | Màn cấm chế đổi chỗ theo chu kỳ; boss miễn sát thương tới khi vật thể trận nhãn vỡ hết |

**Loại effect mới:** `DAMAGE_MAXHP_PCT` (sát thương = % HP tối đa mục tiêu, bỏ qua thủ) cho B207, B304. **Loại boss mới:** `KHIEU_CHIEN`, `SONG_SOT`, `TRUY_THUONG` (`_schema.json`).
**Chỉ số:** `boss.csv` là chỉ số chạy; `boss_v11.khuon_chi_so` của 16 boss lớp 1–2 trỏ về chính nó. Phó bản nhân HP theo số người `server_config.pho_ban_so_nguoi`.
**Mọi chiêu boss cảnh báo ≥ 1 giây** (KC_053).

## 5. Hoạt động lớp 2 (`activity.csv`)

| Mã | Giờ | Ai |
| --- | --- | --- |
| `ACT_PB_B201`, `_B202`, `_B301`, `_B302` | Cả ngày, 2 lượt | 1–3 / 2–5 người |
| `ACT_PB_B305`, `_B306` | Cả ngày, 1 lượt | 2–5 |
| `ACT_VUCNGOAI` | Cả ngày | Theo phe |
| `ACT_VUCNGOAI_DUHON` | 10h, 13h, 16h, 19h, 22h | Cả map |
| `ACT_VUCNGOAI_TUONG` | Chủ nhật 20h | Theo phe |
| `ACT_HOATHU` | 12h00, 20h00 | Cả server |
| `ACT_HAIYEU` | 14h00, 18h30 | Cả server |
| `ACT_TOAQUOC` | Thứ Năm 20h | Cả server |
| `ACT_TRUYSAT` | Thứ Bảy 20h (100 phút) | Cả server |
| `ACT_B102`, `ACT_B103`, `ACT_B207`, `ACT_PB_B101` | Theo lịch / nhiệm vụ | Lớp 1 và cảnh riêng |

Không trùng khung 21h của hoạt động tuần cũ (Q48).

## 6. Chuỗi chính tuyến lớp 2 (truyện ch.72–200)

| # | Mã | Lv | Việc | Truyện |
| --- | --- | --- | --- | --- |
| 1 | `QST_MAIN_201` | 10 | Phi kiếm (lớp 1) | |
| 2 | `QST_L2_00` | 11 | Chọn đạo tâm | Q22, Q34 |
| 3 | `QST_MAIN_202` | 12 | Linh thú đầu | |
| 4 | `QST_L2_01` | 13 | Tin dữ đường Thiên Thủy | ch.73 |
| 5 | `QST_MAIN_302` | 14 | Gia tộc (dời từ lv 19) | Q99 |
| 6 | `QST_MAIN_203` | 14 | Thông Thiên Tháp tầng 10 | |
| 7–9 | `QST_L2_02`–`_04` | 15–16 | Đằng gia, phục kích Đằng Lệ (B201), huyết thù | ch.78, 103–104 |
| 10 | `QST_L2_05` | 16 | Thoát Quyết Minh (B207) | |
| 11 | `QST_L2_06` | 16 | Vực Ngoại, chọn phe, tướng hồn | ch.118 |
| 12 | `QST_L2_07` | 17 | Thi Âm cổ mộ (B202) | ch.92–94 |
| 13 | `QST_MAIN_204` | 18 | Tàng Kinh Các, đan Kết Đan | |
| 14 | `QST_L2_08` | 18 | Hỏa Thú lão tổ (B205) | ch.127–133 |
| 15 | `QST_L2_09` | 18 | Tỏa Quốc, đột phá Kết Đan | ch.137–140 |
| 16 | `QST_MAIN_301` | 19 | Khảo hạch Chân Truyền | |
| 17 | `QST_L2_10` | 19 | Bờ Tu Ma Hải (Lạc Hà) | ch.140–141 |
| 18 | `QST_L2_11` | 20 | Đấu Tà Phái (B301) | ch.141 |
| 19 | `QST_MAIN_303` | 20 | Lò đan đầu, động phủ, chọn nghề chính | |
| 20 | `QST_L2_12` | 23 | Kiếm linh → khí linh (B302) | ~ch.160 ⚠ |
| 21 | `QST_MAIN_304` | 23 | Boss thế giới | |
| 22 | `QST_L2_13` | 24 | Vạn Ma truy sát lệnh | ch.151 |
| 23–24 | `QST_L2_14`, `_15` | 25–26 | Cổ Thần Chi Địa: Thổ Hành (B305), Cấm Chế Sơn (B306) | ch.168–179 |
| 25 | `QST_MAIN_305` | 27 | Hóa Anh Đan → lớp 3 mở bằng B405 (lão quái bỏ rơi) | |

Nhánh: `QST_NGHICH_1` (Nghịch Tu), `QST_TH_2` (tàn hồn 2), `QST_SECT_*_2`, `QST_DAO_2`.
**Lớp 1 bổ sung** (thiếu nhiệm vụ dẫn tới boss): `QST_L1_01` Đan phòng mất trộm → B101 (lv 6), `QST_L1_02` Trận danh dự → B103 (lv 9). Chuỗi lớp 1 thành 26 nhiệm vụ.
Cảnh phim: `cutscene.csv` (≤ 30 giây, bỏ qua được, Q42).

## 7. Điểm nối sang lớp 3–5 (hợp đồng, không được phá)

| Chỗ nối | Lớp 2 phải để sẵn | Lớp sau dùng |
| --- | --- | --- |
| Cảnh giới | Đọc `realm.csv` + `server_config.canh_gioi.cap_toi_da`; không viết cứng 27 hay 63 | Lớp 3 nâng `realm_mo_toi_da` |
| Map chưa mở | Map lớp ≥ 3 hiện mây "Sắp mở" (file 17 §2b); cổng `GATE_17`, `GATE_18` khóa bằng `level` + cờ `realm_mo_toi_da` | Mở bằng cấu hình, không build lại client |
| Boss | 17 module §4 là thư viện chung; boss lớp 3–5 dùng lại mã, thêm mã mới khi cần | `boss_co_che.csv` |
| Cổ Thần Chi Địa | `ITM_BANGTINH_KYUC` khối đầu; lão quái `NPC_COTHAN_304` | Lớp 3: B405 bỏ rơi, tầng sâu Hóa Thần (Q65) |
| Hệ đạo Cấm Chế | `ITM_CAMCHE_TANTHIEN` lưu cờ | Lớp 4 (`QST_DAO_5`, Anh Biến): +1 cấp khởi đầu |
| Khí linh | `PET_KHILINH`, 34 câu thoại | Lớp 3: nhiệm vụ riêng đồng hành (Q83) |
| Đạo tâm | `tu_dao.csv` có cột dành cho thần thông | Lớp 3–4: Ý Cảnh, Tiên Lực cộng vào trần Q39 |
| Cờ Bước 2 | `co_buoc2.csv` (10 tuyến) – không kết thúc dứt tuyến nào | Lớp 5 |
| Tên phát hành | Mọi chữ qua `text.csv`, ID không đổi | Bộ tên A trước công khai (Q29, Q101) |
