# 34 – Luật tồn tại: mọi thứ trong game phải trả lời đủ 10 câu (v8: 12 câu + luật art/dev)

> **Quyết định của người dùng (07/12/2026):** không một thứ gì được thêm "cho có". Mọi thứ người chơi nhìn thấy, cầm, dùng, gặp hay đánh đều phải có **thẻ tồn tại** trả lời đủ 10 câu, càng rõ càng tốt. Thứ nào không trả lời được thì **không được code** và đưa vào danh sách bổ sung hoặc cắt.
>
> Dữ liệu: `data/ton_tai.csv` (1060 thẻ), `data/item_source.csv`, `data/item_use.csv`, `data/recipe.csv`. Bản đọc theo nhóm: `35_so_ton_tai.md`. Công cụ kiểm tra: `tools/validate_data.py` (mục "Luật tồn tại").

> **v8 (08/12/2026):** người dùng quyết định **làm hết, không cắt, không hoãn**. Thẻ có thêm câu 11 (giá trị lâu dài), câu 12 (chơi cùng ai), `art_id`, `dev_id` – xem file 38. Luật kiểm tra mới LT7–LT13. Không còn trạng thái `HOAN`, `NHAP`, `THIEU`.

## 1. Mười câu hỏi bắt buộc

| # | Cột | Câu hỏi | Trả lời phải có | Ví dụ đạt (`PIL_HP_1`) | Ví dụ không đạt |
| --- | --- | --- | --- | --- | --- |
| 1 | `q1_hinh_hai` | Trông ra sao trong game? | Hình, màu, kích thước asset, hiệu ứng khi xuất hiện/dùng | Viên đan đỏ trong lọ sứ nắp đỏ, icon 32 px, vệt sáng đỏ 0,5 giây khi uống | "Một viên đan" |
| 2 | `q2_xuat_hien` | Xuất hiện ở đâu? | Map, NPC, màn hình UI cụ thể | Túi đồ; shop Chưởng quỹ Hồ (Hằng Nhạc Trấn), Bà Tư Dược (Vương Gia Thôn); rơi ở bãi | "Trong game" |
| 3 | `q3_cach_co` | Có được bằng cách nào? | Từng nguồn có mã + giá/tỉ lệ | Mua 20 LT; rơi 1,5% ở 8 bãi; thưởng tân thủ bước 5 | "Mua hoặc rơi" |
| 4 | `q4_dieu_kien` | Cần điều kiện gì? | Cảnh giới, phái, giới hạn, chồng | Từ Phàm nhân; chồng tối đa 999 | (trống) |
| 5 | `q5_cach_dung` | Người chơi bấm gì? | Thao tác từng bước trên màn hình | Bấm ô thuốc nhanh, hoặc giữ trong túi → Dùng; treo máy tự uống | "Dùng" |
| 6 | `q6_tac_dung` | Tác dụng bằng số? | Con số, mã effect/buff, thời gian | Hồi ngay 300 HP; hồi chiêu 10 giây | "Hồi máu" |
| 7 | `q7_muc_dich` | Vì sao nó tồn tại? | Nhu cầu người chơi + vòng lặp nó phục vụ (`vong_lap`) | Cứu người chơi khỏi chết khi đánh/treo; chi phí chính của treo máy | "Cho đủ bộ" |
| 8 | `q8_vong_doi` | Sống bao lâu, mất đi thế nào? | Hạn dùng, khóa, giao dịch, bán, khi nào mất | Không hạn; giao dịch được; bán 5 LT; mất khi dùng | (trống) |
| 9 | `q9_lien_ket` | Nối với gì? | Danh sách **mã** (nguồn, nơi dùng, hệ thống) | `SHOP_TAPHOA;POOL_MAP_101_THUONG;QST_TT_05;RC_HP_1…` | (trống) |
| 10 | `q10_gap_lan_dau` | Người chơi gặp lần đầu khi nào, ai dạy? | Mốc cụ thể + cách được giới thiệu; `level_gap` | Tân thủ bước 5 nhận 3 viên, bước 7 được dạy bấm ô thuốc | "Khi chơi" |

**Vòng lặp (`vong_lap`)**: `SINH_TON` (sống sót), `TU_VI` (lên tu vi), `DOT_PHA` (qua điểm chặn), `TRANG_BI` (mạnh lên bằng đồ, kỹ năng), `KINH_TE`, `XA_HOI`, `PHO_DIEN` (khoe), `TIEN_ICH`, `CHE_TAO`, `KHAM_PHA`, `CO_TRUYEN`, `SU_KIEN`, `THU_THAP` (sưu tầm). Mỗi thứ phục vụ **ít nhất một** vòng lặp, không thì không có lý do tồn tại.

## 2. Luật kiểm tra (công cụ tự chạy)

| Mã | Luật | Hậu quả khi vi phạm |
| --- | --- | --- |
| LT1 | Mọi mã trong `item`, `material`, `skill`, `buff`, `mob`, `boss`, `npc`, `quest`, `daily_task`, `map`, `thien_kiep_the`, `activity`, `outfit`, `sect_rank`, `sect`, `realm`, `currency` đều có thẻ; thẻ `DU`/`NHAP` trả lời đủ 10 câu | LỖI, không được code |
| LT2 | Câu trả lời không mơ hồ: cấm "tùy", "sau này", "chưa rõ", "TBD", "…", "v.v", "vvv", "để sau", "xem sau"; câu 1, 6, 7 tối thiểu 12 ký tự | LỖI |
| LT3 | Vật phẩm và nguyên liệu có **ít nhất 1 nguồn** (`item_source`) và **ít nhất 1 nơi dùng** (`item_use`). Bán NPC **không** tính là nơi dùng | LỖI "thêm bừa" / "thêm cho có" |
| LT4 | Mọi mã trong shop, bảng rơi, công thức, sự kiện phải tồn tại | LỖI |
| LT5 | Bản đồ: mọi bãi và thành đi tới được từ `MAP_001` qua `map_gate`; cổng và NPC nằm trong map; khu quái nằm trên tầng có thật | LỖI |
| LT6 | Thứ có trạng thái `CAT` không còn nguồn nào trong shop/rơi/thưởng | LỖI |

Trạng thái thẻ: `DU` (đủ, được code) · `NHAP` (đủ 10 câu nhưng số chờ cân bằng, code được, chỉnh số sau) · `HOAN` (có trong thiết kế nhưng không làm ở bản này) · `CAT` (bỏ) · `THIEU` (chưa đủ, cấm code).

## 3. Quy trình thêm một thứ mới (bắt buộc từ v7)

1. Viết thẻ 10 câu vào `ton_tai.csv` (trạng thái `THIEU` nếu chưa đủ).
2. Thêm nguồn vào `item_source.csv`, nơi dùng vào `item_use.csv` (với vật phẩm), hoặc dữ liệu tương ứng (quái: `mob` + `spawn`; NPC: `npc` + tọa độ; map: `map` + `map_brief` + `map_gate` + `world_map`).
3. Chạy `python3 docs/gdd/tools/validate_data.py docs/gdd/data` → phải **0 lỗi**.
4. Đổi trạng thái thành `DU`. **Chỉ lúc này** mới được giao Claude Code làm.
5. Khi cắt một thứ: đổi `CAT`, xóa mọi nguồn và nơi dùng, chạy lại công cụ.

## 4. Kết quả rà bộ v6 theo luật này

| Phát hiện | Số lượng | Xử lý ở v7 |
| --- | --- | --- |
| Vật phẩm/nguyên liệu **không có nguồn** trong dữ liệu (chỉ có tên) | 55 / 162 | Thêm nguồn thật: shop (Luyện Khí Sư, Âm Dương Sư, Dược Sư, shop sự kiện, Trân Bảo Các), rơi theo bãi, công thức, linh điền, thưởng nhiệm vụ |
| Công thức luyện đan/khí/phù chỉ nằm trong văn bản (file 18) | ~40 | `recipe.csv` 111 công thức, mọi nguyên liệu đều có mã |
| Thứ được nhắc nhưng **không có mã**: nước linh tuyền, giấy phù, mực chu sa, dây lạt, rương (tân thủ, ngày, tuần, boss, tháp, Linh Huyệt), linh văn (50 viên), vật phẩm sự kiện Tết / Giỗ Tổ / Trung Thu | 86 | Thêm vào `item.csv` kèm thẻ, nguồn, nơi dùng |
| "Bí tịch" để học kỹ năng: 70 vật phẩm chưa từng được tạo | 70 | **Bỏ khái niệm**: học bằng cống hiến ở Truyền Công Trưởng Lão (`skill.hoc_phi_conghien`), không thêm 70 vật phẩm |
| `event_item.csv` được nhắc nhưng không tồn tại; bảng rơi dùng dòng giữ chỗ `EVT_*` | 25 dòng | Thay bằng `event_drop.csv` với vật phẩm thật |
| Trạng thái không ai gắn: Tăng Công, Tăng Bạo kích, Giảm sát thương, Trúng độc, Câm | 5 | **Cắt** khỏi `buff.csv` |
| NPC shop tân thủ (`SHOP_DUOC_THON`, `SHOP_THOREN_THON`) và Dược Sư được trỏ tới nhưng không có hàng | 3 | Thêm hàng vào `shop.csv` |
| Bia bảng vàng tông môn được nhắc (file 03 mục 9.2) nhưng không có NPC | 5 | Thêm `NPC_<PHAI>_BANGVANG` |
| Linh văn cấp 10 không có chỗ dùng (chỉ ghép tới, không đi đâu) | 5 | Ghi rõ nơi dùng: khảm vào lỗ trang bị |
| Map Lạc Hà: tài liệu nói 4 cổng tới 301/401/302/402 nhưng map 302/402 không có cổng ngược; Bách Thảo Cốc không nối đâu | 3 | Vẽ lại đồ thị thế giới (file 12, `map_gate.csv`) |
| Khu quái không biết nằm ở tầng cao nào (map đã chuyển sang nhiều tầng) | 95 khu | `spawn.tang` + `map_brief.khu_theo_tang`; bãi có tầng 0 không đi được thì khu ở tầng 1–2 |
| Nhiệm vụ ngày chỉ có mô tả | 3 loại | `daily_task.csv` 11 mẫu, có luật chọn mục tiêu và thưởng |

## 5. Danh sách hoãn của v7 – đã làm hết ở v8

| Mục v7 để hoãn | v8 làm thế nào | Dữ liệu |
| --- | --- | --- |
| Đạo lữ (`ITM_NHAN_DAOLU`) | Cấp Duyên 1–5, Nguyệt Lão, tiệc cưới, song tu chống AFK | `dao_lu_cap.csv`, thẻ `DAO_LU`, `NPC_NGUYETLAO`, `ITM_KEOCUOI` |
| Boss 003, 004, 005, 006, 008 (NHAP) | Chốt số theo công thức file 06 mục 5, gán map, rương theo cảnh giới boss | `boss.csv`, `drop_pool.csv` (`BOSS=`), `boss_value.csv` |
| Bộ đồ/tọa kỵ Hè, Halloween, Giáng sinh; Hằng Nga, Chú Cuội, Thỏ Ngọc; Quỷ Môn, Tuyết Linh | 10 thời trang (7 ngày + vĩnh viễn), 8 tọa kỵ, 4 hào quang, 3 loại xu | `item.csv`, `shop.csv`, `event_drop.csv` |
| Khung tên, hiệu ứng tên, cánh/pháp tướng, vệt, khung chat | 23 món phô diễn có nguồn cụ thể, không chỉ số | `cosmetic.csv`, thẻ `PHO_DIEN` |
| NPC phụ mỗi bãi | 25 tán tu trạm: thuốc giá ×1,25, Truyền Tống Phù, điểm hồi sinh | `npc.csv` `NPC_TRAM_*`, `shop.csv` `SHOP_TRAM_R*` |
| Danh hiệu ngoài thành tựu | Danh hiệu Truyền nhân tổ sư 5 tông, danh hiệu top theo `cosmetic.csv` | thẻ `TTL_TRUYENNHAN_*` |


## v9 – Luật kiểm tra LT14–LT20

| Mã | Luật | Lỗi khi |
| --- | --- | --- |
| LT14 | Câu 7 riêng từng thẻ, có phần **'Bỏ <tên> thì: …'** sinh từ đồ thị tham chiếu thật (`bo_di_mat_gi.csv`) | Câu 7 trùng nguyên văn thẻ khác, hoặc thiếu phần mất gì |
| LT15 | Câu 11 riêng từng thẻ | Trùng nguyên văn |
| LT16 | Mọi món ngoại hình có dòng ghép lớp; ô, gói, bộ, gốc tồn tại; buff có trần; mỗi phái đủ 8 bậc trang phục | Thiếu dòng, tham chiếu sai |
| LT17 | Mọi chiêu chủ động và chiêu quái/boss có `vfx_spec`; cảnh báo quái ≥ 500 ms; chiêu người chơi không dùng đỏ cảnh báo | Thiếu, cảnh báo ngắn, sai màu |
| LT18 | Combo trỏ tới chiêu/buff/effect có thật, effect thưởng đã gắn vào chiêu ăn; mỗi phái ≥ 2 combo; đủ 5 phản ứng tương sinh | Tham chiếu sai, thiếu combo |
| LT19 | Tiền thuốc ≤ 15% thu nhập (phái mất máu nhiều nhất); phí cường hóa không giảm theo bậc; người chơi chuẩn tiêu/kiếm 0,85–1,0 từ Trúc Cơ | Mô phỏng vượt ngưỡng |
| LT20 | PvP: mỗi phái thắng trung bình 25–75% ở mọi mốc level | Mô phỏng vượt ngưỡng |

**Cách viết câu 7 từ v9:** phần đầu nói ý đồ thiết kế; phần 'Bỏ … thì:' liệt kê (1) người chơi mất tác dụng gì, (2) thứ gì đang dựa vào nó (bảng rơi, shop, nhiệm vụ, combo, gói…), (3) nó nối tới thứ gì. Phần này do `v9_tontai.py` sinh từ dữ liệu, nên khi thêm/bớt tham chiếu thì câu 7 tự đổi theo – không còn lý do chung theo nhóm. Mức độ: CAO ≥ 5 phụ thuộc, VỪA 1–4, THẤP 0 (bỏ chỉ mất chính nó → cân nhắc gộp hoặc cắt).

## 6. Trường hợp biên

| Tình huống | Xử lý |
| --- | --- |
| Một thứ có 2 vai (ví dụ Cực phẩm linh thạch vừa cường hóa vừa luyện đan) | Liệt kê đủ trong `item_use`; câu 7 nêu vai chính |
| Vật phẩm thuần ngoại hình (thời trang, hào quang) | Nơi dùng là `EQUIP`; câu 7 phải nêu lý do khoe hoặc sưu tầm |
| Vật phẩm chỉ để đọc (LORE) | Nơi dùng là `COLLECT` (Sổ Thiên Cơ) kèm thành tựu; không được để trống |
| Số liệu còn chờ cân bằng | Trạng thái `NHAP`, vẫn phải đủ 10 câu |
| Hai thứ trùng mục đích, cùng bậc | Gộp hoặc cắt một (ví dụ 5 trạng thái tăng chỉ số trùng vai đã cắt) |

## 7. Tiêu chí hoàn thành

- [ ] `validate_data.py` báo 0 lỗi, kể cả mục Luật tồn tại.
- [ ] Mọi thứ trong bản test có thẻ `DU`.
- [ ] Claude Code chỉ nhận việc cho thứ có thẻ `DU` hoặc `NHAP` (ghi trong `CLAUDE.md`).
- [ ] Trước mỗi sự kiện mùa: viết thẻ cho mọi vật phẩm sự kiện đó.

<!-- v10 -->
## v10 – luật kiểm thêm (validator)
LT21 hạn dùng hợp lệ · LT22 tổng tỉ lệ phẩm = 100% · LT23 chuỗi dự phòng trang phục không vòng · LT24 Chiêu Văn PvP · LT25 Đoạt Bảo · LT26 lịch không trùng · LT27 trần khiếu chiêu · LT28 deco đủ điểm neo. Kiểm chéo tự động thêm KC_056–063 (45/45 đạt).

<!-- v10.1 -->
## v10.1 – luật kiểm thêm
LT29 đối tượng nhiệm vụ có thật · LT30 thực thể boss triệu hồi có khai báo · LT31 gift code trong trần · LT32 tinh luyện đơn điệu + Chiêu Văn quy đổi ≤ 4%. KC_064–068. Kiểm chéo tự động 50/50.
