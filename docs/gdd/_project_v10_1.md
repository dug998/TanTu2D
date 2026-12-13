# Nghịch Thiên – GDD v10.1 (bản tóm cho Project: CHANGELOG v10–v10.1 + file 44–49)

> Bản đầy đủ 00–49 + CSV: zip v10.1 hoặc `NghichThien_GDD_v10_1_gop.md` / `NghichThien_data_v10_1.md` (người dùng tải lên).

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


# 44 – Cẩm nang người chơi (web hướng dẫn + bản cập nhật)

> v10. Nguồn: `cam_nang_trang.csv`. Bản mẫu chạy được: `tools/sim/gen_camnang.py` → `web_camnang/index.html` (artifact "Cẩm nang Nghịch Thiên").

## 1. Mục tiêu đo được
- Người chơi mới đọc **Tân thủ + Chọn phái** dưới 5 phút, chọn phái xong không phải hỏi lại trên kênh cộng đồng.
- Mọi số trên web (tỉ lệ, giá thuê, ngày lên cảnh giới, lịch) **sinh từ CSV** – không ai gõ tay số. Đổi CSV → chạy `gen_camnang.py` → web khớp.
- Mỗi bản cập nhật có patch note theo mẫu §4, đăng cùng ngày bảo trì.

## 2. Cây trang
| Trang | Tên | Nội dung | Lấy số từ |
|---|---|---|---|
| CN_TRANGCHU | Trang chủ | Game là gì, hôm nay có gì (lịch), tin mới | lich_ngay, content_pack |
| CN_TANTHU | Tân thủ 30 phút đầu | Tạo nhân vật → chọn phái → treo máy → nhiệm vụ tông | quest, tutorial_step |
| CN_7NGAY | 7 ngày đầu | Mỗi ngày làm gì, lên tới đâu (số từ thử chơi) | playtest_moc |
| CN_PHAI | Chọn phái | 5 phái: mạnh, yếu, hợp ai, giống NSO phái nào | sect_identity, sect_profile |
| CN_CANHGIOI | Cảnh giới và Thiên Kiếp | Lên cảnh giới được gì, mất bao lâu, chuẩn bị kiếp thế nào | realm_quyen_loi, kiep_sim, playtest_moc |
| CN_HOATDONG | Hoạt động và lịch | Lịch theo giờ, đáng làm gì nếu chỉ có 1 giờ | lich_ngay, activity |
| CN_SUKIEN | Sự kiện đang diễn ra | Lịch, quà, tỉ lệ chỉ số mặt nạ, giá thuê | content_pack, fashion_roll, han_su_dung |
| CN_CAPNHAT | Bản cập nhật | Bài cập nhật mới nhất, giọng người với người | CHANGELOG |
| CN_HOIDAP | Hỏi đáp | Câu hỏi người mới hay hỏi | viết tay |

## 3. Luật ngôn phong (bắt buộc, skill `nt-cam-nang` kiểm)
| # | Luật | Sai | Đúng |
|---|---|---|---|
| 1 | Nói "bạn", câu ngắn ≤ 25 chữ | "Người chơi cần tiến hành thu thập…" | "Bạn nhặt đủ 10 lá là đổi được." |
| 2 | Không lộ mã nội bộ (ID, tên cột, bp) | "ACT_BOSS_TG 11:30" | "Boss thế giới 11:30" |
| 3 | Số luôn kèm đơn vị và ý nghĩa | "+600 bp" | "+6% vùng chiêu" |
| 4 | Tỉ lệ ngẫu nhiên phải công khai đủ | "Có cơ hội ra Cực phẩm" | "Cực phẩm 2%" |
| 5 | Nói thẳng điều bất lợi | (giấu việc đổi phái không được) | "Không đổi phái được." |
| 6 | Mỗi trang có 1 hành động tiếp theo | — | "Đọc trang Chọn phái trước." |
| 7 | Không văn chương, không tên riêng truyện có sẵn | "Thiên địa chấn động…" | "6 đợt sét, chọn 1 trong 4 thẻ." |
| 8 | Nerf phải ghi số cũ → mới và lý do 1 câu | "Điều chỉnh Hộ Mạch Đan" | "Hộ Mạch Đan +12% → +6% máu: để may rủi có ý nghĩa." |

## 4. Mẫu patch note
```
# Bản cập nhật <số> – <ngày>
Tóm tắt 1 câu: bản này cho bạn <điều mới chính>.
## Mới
- <Tên>: <làm gì> – mở từ <cảnh giới>, <giờ nếu có>.
## Thay đổi
- <Tên>: <cũ> → <mới>. Vì: <1 câu>.
## Sửa lỗi
- <Hiện tượng người chơi thấy> – đã sửa.
## Bù
- <Quà bù nếu bảo trì quá giờ hẹn>.
```
Luật: mục "Thay đổi" **không được rỗng nếu CHANGELOG_GDD có dòng đổi số**; skill `nt-ban-cap-nhat` (S10) lấy diff CSV giữa 2 tag để sinh nháp.

## 5. Vận hành
| Việc | Ai | Khi |
|---|---|---|
| Sinh lại web từ CSV | `nt-cam-nang` (S11) | Mỗi lần CSV đổi, trước bảo trì |
| Nháp patch note từ diff | `nt-ban-cap-nhat` (S10) | Ngày bảo trì −1 |
| Đọc duyệt giọng văn | Dev/người viết | Trước đăng |
| Đăng web + kênh cộng đồng | Người vận hành | Giờ mở server sau bảo trì |

# 45 – Sự kiện: trang trí map, chỉ số ngẫu nhiên, hạn sử dụng

> v10. Nguồn: `deco_theme.csv`, `deco_prop.csv`, `deco_quota.csv`, `fashion_roll.csv`, `han_su_dung.csv`, `su_kien_xu.csv`. Kết quả chơi thử: `playtest_sukien.csv`.

## 1. Vòng giữ chân
Ngày tham gia → xu sự kiện → (a) đổi bản thuê/vĩnh viễn trang phục chính, (b) tẩy chỉ số mặt nạ/vũ khí → mốc ngày tặng 3 ngày mặc thử → thích bộ đó → cày tiếp để mua đứt. **120 ngày dùng cộng dồn cùng một món = vĩnh viễn** – người chỉ thuê vẫn có đích.

## 2. Xu sự kiện
| Khóa | Giá trị | Ý nghĩa |
|---|---|---|
| co_ban | 40 | Xu mỗi ngày tham gia sự kiện |
| moi_gio | 20 | Xu thêm mỗi giờ chơi chủ động |
| tran | 200 | Tối đa xu mỗi ngày |
| moc_3d | 1;3;5;7;10 | Ngày sự kiện nhận bản 3 ngày của trang phục chính |

Trần 200 xu/ngày chặn người cày 14 giờ bỏ xa người 1 giờ quá 5 lần (40+20×1 = 60 so với 200 = 3,3 lần).

## 3. Hạn sử dụng (cột `han_ngay` trong shop)
| Mã | Ngày | Giá so với vĩnh viễn | Có ở đâu |
|---|---|---|---|
| HAN_3D | 3 | 10% | Quà mốc ngày của sự kiện (ngày 1, 3, 5, 7, 10) – không bán |
| HAN_7D | 7 | 20% | Shop sự kiện, Trân Bảo |
| HAN_30D | 30 | 45% | Shop sự kiện, Trân Bảo |
| HAN_90D | 90 | 70% | Trân Bảo; shop sự kiện chỉ mở ở 3 ngày cuối |
| HAN_VV | 0 | 100% | Shop sự kiện (đủ xu cả mùa), Trân Bảo, tích đủ 120 ngày |

Luật: hết hạn món vẫn nằm trong tủ (xám), bấm Gia hạn; ngày đã dùng cộng vào mốc 120. Món thuê **không cộng chỉ số** (chỉ món vĩnh viễn hoặc món có dòng ngẫu nhiên mới cộng) → thuê là mua nhìn, không mua sức mạnh.

## 4. Chỉ số ngẫu nhiên (mặt nạ, vũ khí sự kiện)
Mỗi món 1 dòng; dòng chọn theo trọng số, phẩm chọn theo tỉ lệ công khai, giá trị đều trong khoảng phẩm × trần dòng.

| Loại | Phẩm | Tỉ lệ | Từ (% trần) | Đến (% trần) | Tẩy giá trị (xu) | Đổi dòng (xu) |
|---|---|---|---|---|---|---|
| ROLL_MAT_NA | Thường | 60% | 0.3% | 0.6% | 60 | 120 |
| ROLL_MAT_NA | Tốt | 28% | 0.6% | 0.98% | 60 | 120 |
| ROLL_MAT_NA | Hiếm | 10% | 0.98% | 1.35% | 60 | 120 |
| ROLL_MAT_NA | Cực phẩm | 2% | 1.35% | 1.5% | 60 | 120 |
| ROLL_VU_KHI | Thường | 60% | 0.3% | 0.6% | 80 | 160 |
| ROLL_VU_KHI | Tốt | 28% | 0.6% | 0.98% | 80 | 160 |
| ROLL_VU_KHI | Hiếm | 10% | 0.98% | 1.35% | 80 | 160 |
| ROLL_VU_KHI | Cực phẩm | 2% | 1.35% | 1.5% | 80 | 160 |

Trần dòng (bp): mặt nạ ATK/HP 150, Tu vi 300, Rơi đồ 200; vũ khí ATK 150, HP 100, Tu vi 200, Rơi đồ 150. Tẩy cho chọn giữ cũ/mới. **Không bán lượt tẩy bằng Linh Ngọc** (LT16/LT24 chặn trong validator).

## 5. Trang trí map theo mùa
| Chủ đề | Tên | Đồ trang trí | Thời tiết | Nhạc | Màu LUT | Giờ vẽ |
|---|---|---|---|---|---|---|
| DECO_TET | Tết | Mai vàng, đào, câu đối đỏ, đèn lồng đỏ, bánh chưng bày sạp | Cánh hoa mai bay | BGM_TET | #FFD54A | 41 |
| DECO_GIOTO | Giỗ Tổ | Trống đồng, cờ ngũ sắc, cổng tre | Khói hương mỏng | BGM_GIOTO | #C9A227 | 41 |
| DECO_HE | Hè | Thuyền, lưới, dừa, đèn cá | Bọt sóng, đom đóm tối | BGM_HE | #5BC0EB | 41 |
| DECO_TRUNGTHU | Trung Thu | Đèn ông sao, đèn kéo quân, cây đa, mâm cỗ | Đèn trời bay lên | BGM_TRUNGTHU | #FF9F1C | 41 |
| DECO_HALLOWEEN | Bách Quỷ | Đèn giấy đen, bí đỏ khắc mặt, mạng nhện, quỷ hỏa | Sương tím thấp | BGM_BACHQUY | #7B2CBF | 41 |
| DECO_NOEL | Tuyết Linh | Cây tùng phủ tuyết, chuông, người tuyết | Tuyết rơi | BGM_TUYETLINH | #E6FBFF | 41 |

Cách làm (không đụng tilemap): map có lớp `DECO_SLOT` gồm điểm neo theo 6 loại chỗ (đèn, cây, cổng, sạp, cờ, thảm nền). Khi pack sự kiện bật, client đặt prop của chủ đề vào điểm neo đúng loại; hết sự kiện gỡ. 1 prop dùng chung mọi map. Số điểm neo theo map: MAP_001 33, MAP_002 50, MAP_008 50, MAP_009 50, MAP_908 33, MAP_003 17, MAP_004 17, MAP_005 17, MAP_006 17, MAP_007 17.

Chi phí art: mỗi chủ đề 6 prop + 1 LUT ≈ 41 giờ vẽ. Server không đổi gì (prop chỉ client).

## 6. Kết quả chơi thử 260 ngày (4 sự kiện × 5 phái)
| Kiểu chơi | Có trang phục vĩnh viễn | Phẩm mặt nạ cuối | Lần tẩy TB | Ngày tham gia TB |
|---|---|---|---|---|
| BẬN 1h+4h treo | 15/20 | Tốt 13, Thường 4, Hiếm 2, Cực phẩm 1 | 0.6 | 24 |
| CHUẨN 3h+9h | 20/20 | Hiếm 16, Tốt 4 | 6.3 | 24 |
| CÀY 6h+14h | 20/20 | Hiếm 15, Cực phẩm 5 | 35.5 | 24 |

Đọc: người chơi 1 giờ vẫn có trang phục vĩnh viễn ở 3/4 sự kiện và mặt nạ phẩm Tốt; người cày có Cực phẩm khoảng 1/2 sự kiện. Mặt nạ Cực phẩm ATK +1,5% – đủ để săn, không đủ lệch PvP (trần thời trang chung 5%).

# 46 – Agent skill cho Claude Code (bảo vệ dự án)

> v10. Nguồn: `agent_skill.csv`. Mỗi skill là 1 thư mục `.claude/skills/<tên>/SKILL.md` + script trong `tools/`. Luật chung: skill **không bao giờ sửa CSV mà không chạy `tools/sim/run_sim.sh` (validator + kiểm chéo + parity)**; mọi kết quả ghi vào `CHANGELOG_GDD.md`.

## 1. Danh sách
| Mã | Tên | Loại | Dùng khi | Làm gì | Cổng kiểm | Đợt |
|---|---|---|---|---|---|---|
| S0 | nt-nen-tang | SKILL | Một lần, trước mọi skill | Đưa mô phỏng + bộ sinh vào tools/sim/, 1 lệnh run_all, CI | Kết quả mô phỏng trùng bản đang dùng | 1 |
| S1 | nt-the-ton-tai | SKILL | Thêm bất kỳ thứ gì | 12 câu + art_id + dev_id; câu 7 'Bỏ … thì' | LT1–LT15 | 1 |
| S2 | nt-trang-phuc | SKILL | Thêm trang phục, mặt nạ, vũ khí, lưng, mũ | PixelLab theo khung xương, ép palette, cắt sheet, neo, tên file, dòng dữ liệu | Neo, palette, chuỗi dự phòng; LT16, LT21 | 1 |
| S3 | nt-tao-chieu | SKILL | Tạo/sửa kỹ năng, combo, Chiêu Văn | Dòng skill/effect/combo/vfx_spec + mô phỏng 5 phái | Bản sắc giữ hạng, PvP 40–60%, LT17–LT20, LT24 | 2 |
| S4 | nt-vfx-chieu | SKILL | Có dòng vfx_spec chưa làm | Prefab Unity: decal đúng cỡ, cảnh báo, frame trúng, hit-stop, rung; quay GIF | Vùng VFX ≤ vùng server, không đỏ cảnh báo | 2 |
| S5 | nt-quai-boss | SKILL | Thêm quái, boss, NPC | Sprite, AI, chiêu quái + cảnh báo, spawn, bảng rơi, giá trị boss | Mô phỏng kinh tế (thuốc ≤ 15%) | 3 |
| S6 | nt-su-kien | SKILL | Thêm sự kiện / gói nội dung | content_pack, shop (hạn dùng), rơi, bộ, roll, trang trí, lịch; gọi S2, S12 | LT16, LT22, LT25–LT27, thử chơi | 3 |
| S7 | nt-can-bang | SKILL | Sau mọi thay đổi số | Chạy mô phỏng, so trước/sau, báo cáo; không tự sửa | – | 3 |
| S8 | nt-map | SKILL | Dựng map từ map_brief/sect_zone | Tilemap nhiều tầng, cổng, điểm quái, lớp DECO_SLOT | Đồ thị map, tầng khu quái, LT27 | 4 |
| S9 | nt-quay-video | SKILL | Cần clip quảng bá / thông báo bản cập nhật | Dựng cảnh quay theo file 31 + 46: build tag, seed, tài khoản thử, ẩn UI, Cinemachine, Recorder 1080×1920 30 fps + 1920×1080 60 fps, vùng an toàn, phụ đề | Checklist quay; soát bởi soat-video | 2 |
| S10 | nt-ban-cap-nhat | SKILL | Mỗi bản cập nhật | Đọc CHANGELOG + khác biệt CSV → bài cập nhật giọng người với người cho cẩm nang + bài mạng xã hội | soat-ngon-phong; mọi số khớp CSV | 1 |
| S11 | nt-cam-nang | SKILL | Dữ liệu đổi / thêm hệ mới | Sinh trang cẩm nang người chơi từ CSV + đoạn viết tay (file 44) | Không còn mã trong chữ; số khớp CSV | 1 |
| S12 | nt-deco-su-kien | SKILL | Mùa lễ mới | deco_theme/prop/quota + prompt PixelLab đạo cụ + LUT màu + hạt thời tiết | LT27; ảnh qua soat-art | 3 |
| S13 | nt-test-choi | SKILL | Sau mọi thay đổi số hoặc hệ mới | Chạy bộ máy thử chơi v10 (Python = web), xuất playtest_*.csv, so với ngưỡng file 48 | Parity Python/web; ngưỡng file 48 | 1 |
| S14 | nt-kiem-ten | SKILL | Đặt tên mới (phái, map, NPC, vật phẩm) | So với danh sách tên cấm (tên truyện, game cạnh tranh), báo trùng | Danh sách cấm 0 trùng | 1 |
| S15 | nt-phat-hanh | SKILL | Trước mỗi bản build gửi người chơi | Checklist build: phiên bản, CHANGELOG, cẩm nang, bài cập nhật, video, bảo trì | Đủ checklist | 2 |
| A1 | kiem-du-lieu | SUBAGENT | Cuối mọi skill | Chạy validate_data + kiem_cheo_auto, đổi lỗi thành danh sách sửa | Chỉ đọc + chạy script | 1 |
| A2 | soat-art | SUBAGENT | Có ảnh mới | So ảnh với art_spec/art_ref | Chỉ đọc | 1 |
| A3 | phan-tich-can-bang | SUBAGENT | Có số mới | Chạy mô phỏng, chấm, không sửa | Chỉ đọc + chạy | 2 |
| A4 | tra-gdd | SUBAGENT | Cần tra thiết kế | Tìm đúng file/mục | Chỉ đọc | 1 |
| A5 | soat-ngon-phong | SUBAGENT | Có chữ cho người chơi | Soát theo luật ngôn phong file 44: câu ngắn, xưng bạn, không mã, số có đơn vị | Chỉ đọc | 1 |
| A6 | soat-video | SUBAGENT | Có clip mới | Soát clip theo checklist file 46: độ phân giải, vùng an toàn, không lộ tài khoản/thông tin nội bộ, nhạc có quyền | Chỉ đọc | 2 |

## 2. Thứ tự xây
Đợt 1: S0 nền tảng (`tools/sim/run_sim.sh` đã có sẵn trong gói) + A1 kiểm dữ liệu → S1 thẻ tồn tại → S2 trang phục → S10, S11, S13, S14. Đợt 2: chiêu/VFX, quay video, phát hành. Đợt 3: quái/boss, sự kiện, cân bằng, deco. Đợt 4: map. Subagent (A*) chỉ đọc + báo cáo, không ghi file.

## 3. Checklist quay video (skill `nt-quay-video`)
| Hạng mục | Yêu cầu |
|---|---|
| Khung | Dọc 1080×1920 30fps (TikTok/Reels/Shorts) **và** ngang 1920×1080 60fps (YouTube, trang chủ) |
| Vùng an toàn dọc | Chữ và nhân vật chính trong khung giữa 1080×1420 (chừa 250px trên, 250px dưới cho UI nền tảng) |
| Camera | Zoom pixel nguyên (2× hoặc 3×), tắt làm mượt ảnh, khóa camera theo nhân vật, không rung quá 4px |
| Build | Build quay riêng: ẩn tên tài khoản, ẩn ID, ẩn panel debug, ẩn số server; chat giả lập bằng tên NPC |
| Kịch bản | 3 giây đầu là khoảnh khắc mạnh nhất (sét Thiên Kiếp, combo nổ); tổng 15–30 giây dọc, 60–90 giây ngang |
| Phụ đề | Tiếng Việt, cỡ ≥ 48px trên khung dọc, viền đen 3px; không dùng thuật ngữ nội bộ (luật 44 §3) |
| Âm thanh | Nhạc tự sáng tác hoặc có giấy phép ghi rõ trong `ref/am_nhac.md`; SFX game giữ ở −6 dB so với nhạc |
| Không được có | Số liệu chưa chốt (ghi "đang thử nghiệm"), vật phẩm nạp tiền chưa công bố, tên riêng truyện có sẵn |
| Đầu ra | `video/<ngày>_<chủ đề>_{doc,ngang}.mp4` + ảnh bìa 1080×1920 + file mô tả (tiêu đề ≤ 60 ký tự, 3 hashtag) |
| Cổng kiểm | Skill chạy ffprobe: đúng kích thước, fps, thời lượng; chụp 3 khung (0s, giữa, cuối) để người duyệt |

## 4. Rủi ro
- Skill sinh nhiều file nhanh → dự án phình. Chặn: S1 báo file không có `art_id`/`dev_id` hoặc không ai tham chiếu.
- Skill sửa số theo cảm tính. Chặn: mọi đổi số phải qua mô phỏng (`run_sim.sh` chế độ ĐO) và ghi kết quả trước/sau; bộ CHỈNH (`v9_combat`, `v9_econ`, `v10_kiep`) chỉ Lead GD chạy.

# 47 – Hệ thống mới v10

> Nguồn: `thien_kiep.csv`, `kiep_sim.csv`, `ket_dan_pham.csv`, `chieu_van.csv`, `chieu_khieu.csv`, `doat_bao_rule.csv`, `lich_ngay.csv`, `outfit` (cột `trang_thai_art`, `du_phong`, `giai_doan`).

## 1. Thiên Kiếp – đổi công thức (v10)
- Sát thương sét = `k × máu gốc của chính bạn × ngẫu nhiên(0,6–1,8)`, **bỏ qua phòng thủ**. Lý do: công thức cũ theo phòng thủ làm Kim qua 24%, Thổ 100%.
- Đồ chuẩn bị nerf: Hộ Mạch Đan +12% → **+6% máu**; Hộ Tâm Đan 2% → **1%/đợt**; Tị Lôi Phù 2 → **1 lá**; linh mạch/hộ pháp −5% sét.
- `k` tìm bằng chia đôi cho tỉ lệ qua sét có chuẩn bị = 70% (83% ở kiếp có Tâm Ma) – bảng chỉnh: `kiep_tune_log.csv`.

## 2. Tâm Ma Kiếp (đợt 7, từ Nguyên Anh)
Đấu bóng của chính mình trong tâm cảnh: **máu đầy cả 2 bên**, bóng mạnh ×`tam_ma_hs` cộng thêm 30% phần máu bạn đã mất ở 6 đợt sét; không có vòng thu hẹp; 60 giây; hết giờ xử theo % máu còn, **hòa tính thắng**. AI: `AI_TAMMA` (dùng đúng bộ chiêu của bạn). Thẻ Định Tâm: bóng −8%.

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

# 48 – Số liệu chơi thử (Cây tu luyện Nghịch Thiên)

> v10. Engine: `tools/sim/v10_playtest.py` (Python) = `playtest_engine.js` (web) – cùng RNG mulberry32, kiểm khớp 15/15 bằng `parity_playtest.js`. Mỗi ô = 1 nhân vật chơi 260 ngày từ ngày mở server.

## 1. Giả định
| Kiểu | Chơi chủ động/ngày | Treo/ngày | Hành vi |
|---|---|---|---|
| BẬN | 1 giờ | 4 giờ | Làm nhiệm vụ tông, 1 bí cảnh, không săn boss |
| CHUẨN | 3 giờ | 9 giờ | Đủ hoạt động lịch, chuẩn bị kiếp |
| CÀY | 6 giờ | 14 giờ | Mọi hoạt động, tẩy mặt nạ tới Cực phẩm |

Tu vi/giờ, thu nhập, giá cường hóa lấy đúng CSV (`realm`, `exp_rate`, `cuong_hoa`); độ kiếp dùng `kiep_sim`; sự kiện theo `content_pack` 2027.

## 2. Ngày đạt cảnh giới
| Kiểu | Phái | Trúc Cơ | Kết Đan | Nguyên Anh | Hóa Thần | Anh Biến | Vấn Đỉnh | Lv ngày 30 | Lv ngày 90 | Lần độ kiếp | Trượt |
|---|---|---|---|---|---|---|---|---|---|---|---|
| BẬN 1h+4h treo | Kim | 8 | 20 | 47 | 84 | 137 | 216 | 23 | 38 | 8 | 2 |
| BẬN 1h+4h treo | Thổ | 8 | 20 | 45 | 82 | 135 | 214 | 23 | 39 | 7 | 1 |
| BẬN 1h+4h treo | Hỏa | 8 | 20 | 45 | 82 | 135 | 214 | 23 | 39 | 7 | 1 |
| BẬN 1h+4h treo | Thủy | 8 | 20 | 47 | 85 | 140 | 223 | 23 | 38 | 13 | 7 |
| BẬN 1h+4h treo | Mộc | 8 | 20 | 45 | 82 | 135 | 214 | 23 | 39 | 7 | 1 |
| CHUẨN 3h+9h | Kim | 3 | 9 | 20 | 38 | 63 | 101 | 34 | 53 | 10 | 4 |
| CHUẨN 3h+9h | Thổ | 5 | 10 | 21 | 39 | 64 | 100 | 33 | 52 | 8 | 2 |
| CHUẨN 3h+9h | Hỏa | 3 | 9 | 21 | 38 | 62 | 97 | 33 | 53 | 7 | 1 |
| CHUẨN 3h+9h | Thủy | 3 | 9 | 21 | 38 | 64 | 100 | 33 | 52 | 9 | 3 |
| CHUẨN 3h+9h | Mộc | 3 | 9 | 20 | 37 | 61 | 97 | 34 | 53 | 6 | 0 |
| CÀY 6h+14h | Kim | 3 | 7 | 13 | 24 | 38 | 60 | 42 | 63 | 6 | 0 |
| CÀY 6h+14h | Thổ | 5 | 9 | 15 | 26 | 40 | 63 | 41 | 63 | 8 | 2 |
| CÀY 6h+14h | Hỏa | 3 | 7 | 14 | 25 | 42 | 64 | 41 | 63 | 11 | 5 |
| CÀY 6h+14h | Thủy | 3 | 7 | 13 | 24 | 38 | 60 | 42 | 63 | 6 | 0 |
| CÀY 6h+14h | Mộc | 3 | 7 | 15 | 25 | 40 | 62 | 41 | 63 | 9 | 3 |

Chênh giữa 5 phái cùng kiểu chơi ≤ 9 ngày ở Vấn Đỉnh → không phái nào bị bỏ lại vì công thức kiếp mới.

**Ngày chạm cấp 63 (tối đa GĐ1):** CHUẨN 3h+9h 140–145, CÀY 6h+14h 87–90; BẬN chưa tới cấp 63 ở ngày 260. Kế hoạch cũ ghi ~180 ngày cho 2 giờ + 8 giờ treo – người chơi chuẩn 3 + 9 nhanh hơn ~20%. Sau cấp 63 trang bị vẫn tiến (file 49): ngày 260 người chơi chuẩn mới đưa 107–117/150 cấp tinh luyện.

## 3. Số lần độ kiếp mỗi cảnh giới
| Kiểu | Lên | Lần TB | Nhiều nhất |
|---|---|---|---|
| BẬN 1h+4h treo | Trúc Cơ | 1.8 | 2 |
| BẬN 1h+4h treo | Kết Đan | 1.0 | 1 |
| BẬN 1h+4h treo | Nguyên Anh | 1.8 | 3 |
| BẬN 1h+4h treo | Hóa Thần | 1.2 | 2 |
| BẬN 1h+4h treo | Anh Biến | 1.2 | 2 |
| BẬN 1h+4h treo | Vấn Đỉnh | 1.4 | 3 |
| CHUẨN 3h+9h | Trúc Cơ | 1.0 | 1 |
| CHUẨN 3h+9h | Kết Đan | 1.0 | 1 |
| CHUẨN 3h+9h | Nguyên Anh | 1.4 | 2 |
| CHUẨN 3h+9h | Hóa Thần | 1.4 | 2 |
| CHUẨN 3h+9h | Anh Biến | 1.8 | 3 |
| CHUẨN 3h+9h | Vấn Đỉnh | 1.4 | 3 |
| CÀY 6h+14h | Trúc Cơ | 1.2 | 2 |
| CÀY 6h+14h | Kết Đan | 1.0 | 1 |
| CÀY 6h+14h | Nguyên Anh | 1.6 | 3 |
| CÀY 6h+14h | Hóa Thần | 1.2 | 2 |
| CÀY 6h+14h | Anh Biến | 1.6 | 4 |
| CÀY 6h+14h | Vấn Đỉnh | 1.4 | 2 |

## 4. Kinh tế theo cảnh giới (trung bình 5 phái)
| Kiểu | Cảnh giới | Tiêu / kiếm | Tiền thuốc | Cường hóa | Tinh luyện | Tẩy luyện | Tồn (ngày thu nhập) |
|---|---|---|---|---|---|---|---|
| BẬN 1h+4h treo | Luyện Khí | 0.89 | 9.2% | 48% | 0% | 0% | 0.7 |
| BẬN 1h+4h treo | Trúc Cơ | 0.92 | 12.7% | 57% | 0% | 0% | 1.0 |
| BẬN 1h+4h treo | Kết Đan | 0.82 | 10.2% | 53% | 0% | 0% | 4.1 |
| BẬN 1h+4h treo | Nguyên Anh | 0.76 | 9.9% | 47% | 0% | 0% | 10.4 |
| BẬN 1h+4h treo | Hóa Thần | 1.06 | 9.4% | 45% | 18% | 12% | 1.2 |
| BẬN 1h+4h treo | Anh Biến | 0.99 | 9.3% | 49% | 8% | 7% | 1.2 |
| BẬN 1h+4h treo | Vấn Đỉnh | 0.53 | 9.2% | 0% | 0% | 0% | 21.4 |
| CHUẨN 3h+9h | Luyện Khí | 0.81 | 6.7% | 47% | 0% | 0% | 0.4 |
| CHUẨN 3h+9h | Trúc Cơ | 0.88 | 4.0% | 59% | 0% | 0% | 0.7 |
| CHUẨN 3h+9h | Kết Đan | 0.80 | 2.6% | 55% | 0% | 0% | 2.0 |
| CHUẨN 3h+9h | Nguyên Anh | 0.80 | 4.3% | 41% | 0% | 0% | 3.8 |
| CHUẨN 3h+9h | Hóa Thần | 1.03 | 3.2% | 39% | 15% | 16% | 0.6 |
| CHUẨN 3h+9h | Anh Biến | 0.98 | 4.5% | 44% | 6% | 8% | 0.7 |
| CHUẨN 3h+9h | Vấn Đỉnh | 0.99 | 4.3% | 9% | 13% | 50% | 1.2 |
| CÀY 6h+14h | Luyện Khí | 0.83 | 6.8% | 56% | 0% | 0% | 0.3 |
| CÀY 6h+14h | Trúc Cơ | 0.85 | 13.1% | 53% | 0% | 0% | 0.5 |
| CÀY 6h+14h | Kết Đan | 0.97 | 10.1% | 66% | 0% | 0% | 0.3 |
| CÀY 6h+14h | Nguyên Anh | 0.88 | 9.2% | 40% | 0% | 0% | 1.1 |
| CÀY 6h+14h | Hóa Thần | 1.00 | 8.7% | 42% | 5% | 10% | 0.4 |
| CÀY 6h+14h | Anh Biến | 0.98 | 8.6% | 48% | 1% | 2% | 0.4 |
| CÀY 6h+14h | Vấn Đỉnh | 1.00 | 8.7% | 0% | 10% | 58% | 1.0 |

v10.1: thêm tinh luyện dòng phụ (từ Hóa Thần) và Tẩy Luyện Phù giá tăng dần làm hố tiêu cuối game (file 49). Trước v10.1, Vấn Đỉnh tiêu/kiếm chỉ 0,36–0,63 vì đồ cường hóa xong là hết chỗ tiêu. BẬN ở Vấn Đỉnh vẫn thấp vì đang để dành cường hóa bậc 7 (45 ngày cuối của 260 ngày), không phải lạm phát.

## 5. Huyết Hoang Đoạt Bảo
| Kiểu | Phái | Phiên | Rút ra kịp | Tàn hồn | Chiêu Văn | Linh thạch mỗi phiên (20 phút) | Gấp cày cùng 20 phút |
|---|---|---|---|---|---|---|---|
| CHUẨN 3h+9h | Kim | 222 | 54% | 148 | 82 | 25884 | 1.37 |
| CHUẨN 3h+9h | Thổ | 221 | 66% | 145 | 74 | 28222 | 1.49 |
| CHUẨN 3h+9h | Hỏa | 222 | 53% | 140 | 79 | 26386 | 1.38 |
| CHUẨN 3h+9h | Thủy | 222 | 62% | 138 | 69 | 27881 | 1.47 |
| CHUẨN 3h+9h | Mộc | 223 | 64% | 131 | 78 | 28380 | 1.49 |
| CÀY 6h+14h | Kim | 472 | 48% | 281 | 166 | 27976 | 1.34 |
| CÀY 6h+14h | Thổ | 468 | 65% | 278 | 151 | 30940 | 1.48 |
| CÀY 6h+14h | Hỏa | 470 | 56% | 277 | 159 | 29000 | 1.4 |
| CÀY 6h+14h | Thủy | 472 | 61% | 286 | 187 | 30455 | 1.45 |
| CÀY 6h+14h | Mộc | 470 | 65% | 286 | 159 | 30998 | 1.49 |

Đọc: Đoạt Bảo cho khoảng 1,4–1,8 lần cày bãi cùng thời gian (ngã mất một nửa đồ nhặt). v10 ghi nhầm cột "Linh thạch mỗi phiên" là số quy ra 1 giờ (×3) – kiểm chéo Gemini đọc thành ~20 lần cày; v10.1 tách 2 cột.

## 6. Sự kiện
Xem `45 §6` (cùng nguồn `playtest_sukien.csv`).

## 7. Giới hạn của mô phỏng
- Không mô phỏng chợ người chơi (giá do người chơi đặt) – thu nhập dùng giá NPC.
- Đoạt Bảo dùng tỉ lệ rút ra theo sức mạnh, không mô phỏng 40 người đánh nhau thật.
- Cần đối chiếu bằng log thật ở đợt test Tết Dương: so 3 cột ngày Trúc Cơ / Kết Đan / Nguyên Anh; lệch > 25% → chỉnh `exp_rate` trước khi mở nội bộ.

# 49 – Trang bị cuối game, chống lạm phát, gift code (v10.1)

> Nguồn: `tinh_luyen.csv`, `tinh_luyen_luat.csv`, `dong_phu.csv`, `dong_phu_luat.csv`, `gift_code_loai.csv`, `gift_code_luat.csv`, `playtest_kinhte.csv`. Người dùng hỏi 11/12: max cấp ~141 ngày thì đồ ra sao, kinh tế có lạm phát về sau, có gift code không.

## 1. Bản chất ở các game cày cuốc (tham khảo)
| Game | Cách giữ người chơi sau max cấp | Học gì |
|---|---|---|
| NSO | Đồ cấp + cường hóa +16, tinh luyện dòng, tẩy luyện bằng vật phẩm | Thiết kế gốc file 04 §5 đã lấy từ đây – v10.1 bật sớm ở GĐ1 |
| MU Origin | Tiến cấp đồ: 3 món thấp → 1 món cao, chỉ số cường hóa/gia cố **kế thừa** sang món mới | Đổi đồ không mất công (file 04 §3.6 chuyển cường hóa đã có) |
| Diablo III (Enchanter) | Đổi 1 dòng chỉ số, giá tăng mỗi lần trên cùng món | Hố tiêu không đáy, lợi ích giảm dần |
| Ultima Online, Runes of Magic | Hố tiêu bằng dịch vụ NPC, phí đổi màu, phí giao dịch | Tiêu không làm mạnh hơn: tốt cho cân bằng |
| VLTK Mobile, Yulgang (VN) | Gift code nhập ở web/Phúc lợi, quà vào hộp thư, có hạn và giới hạn lượt | Gift code là kênh kéo người về fanpage – phải có trần |

Nguyên lý: kinh tế MMO là **vòi** (quái, nhiệm vụ, boss, Đoạt Bảo, gift code) và **cống** (cường hóa, tinh luyện, tẩy, phí). Vòi chạy theo giờ chơi, không bao giờ tắt; cống của mình trước v10.1 tắt khi đồ cường hóa xong → linh thạch dồn lại → giá chợ tăng (lạm phát).

## 2. Đồ sau cấp 63: 4 tầng, đều đã có trong thiết kế
| Tầng | Mở | Bản chất | Hết việc khi |
|---|---|---|---|
| Bậc đồ 7 (Thái Cổ) | Vấn Đỉnh | Đổi đồ theo cảnh giới (file 04 §2.2) | Có đủ 10 ô phẩm Bảo/Tiên – săn phẩm Tiên (4 dòng) lâu |
| Cường hóa +13 → +16 | Trúc Cơ 5 trở lên | Tỉ lệ 15% → 5%, trượt về +12 (file 04 §3) | +16 cả 10 ô gần như không ai đạt |
| **Tinh luyện dòng phụ 0–5** | **Hóa Thần (v10.1)** | Mỗi cấp +10% giá trị dòng; cấp 4–5 trượt tụt | 30 dòng lên cấp 5 cần ~3,231 giờ thu nhập |
| **Tẩy luyện dòng phụ** | Có dòng phụ | Rút lại loại + giá trị 1 dòng; phù giá tăng 12%/lần trong tuần | Không đáy – dòng hoàn hảo trên 10 ô gần như không có |

### 2.1 Tinh luyện
| Lên cấp | Tỉ lệ | Trượt | Tinh Luyện Thạch | Phí (giờ thu nhập/lần) | Giá trị dòng | Kỳ vọng giờ để lên |
|---|---|---|---|---|---|---|
| 1 | 80% | Giữ nguyên | 1 | 0.5 | +10% | 0.62 |
| 2 | 60% | Giữ nguyên | 1 | 0.75 | +20% | 1.25 |
| 3 | 40% | Giữ nguyên | 2 | 1.0 | +30% | 2.5 |
| 4 | 25% | Tụt 1 cấp | 3 | 1.5 | +40% | 13.5 |
| 5 | 15% | Tụt 1 cấp | 5 | 2.0 | +50% | 89.83 |

| Khóa | Giá trị | Ý nghĩa |
|---|---|---|
| mo_tu_realm | REALM_05 | Mở ở Hóa Thần trong GĐ1 (file 04 §5 ghi 'bản sau' – v10.1 bật sớm làm hố tiêu) |
| tang_moi_cap_bp | 1000 | Mỗi cấp tinh luyện +10% giá trị dòng phụ (cấp 5: +50%) |
| dong_tham_chieu | 30 | Mô phỏng: 10 ô × 3 dòng (phẩm Bảo trung bình) |
| pvp_he_so_bp | 10000 | Dòng phụ đã có trần PvP riêng (dong_phu_luat.tran_tong_pvp_bp); tinh luyện không giảm thêm |
| phi | LT = giờ thu nhập cảnh giới hiện tại × gio_thu_nhap_moi_lan | Phí theo thu nhập nên luôn có ý nghĩa ở mọi cảnh giới |

Phí tính theo **giờ thu nhập của cảnh giới hiện tại** (không cố định) nên luôn có ý nghĩa: người Hóa Thần (12.000 LT/giờ) thử cấp 1 mất 6.000 LT, người Vấn Đỉnh (70.000 LT/giờ) mất 35.000 LT.

### 2.2 Dòng phụ (file 04 §2.4 – v10.1 đưa vào CSV)
| Mã | Dòng | Ô ra | Tối đa bậc 1 | Tối đa bậc 7 |  |
|---|---|---|---|---|---|
| ATK_PCT | Công % | VK;HU;NH;DC | 3% | 8% |  |
| HP_PCT | HP % | MU;AO;QU;DA | 3% | 8% |  |
| DEF_PCT | Thủ % | MU;AO;QU;GI | 3% | 8% |  |
| CRIT | Bạo kích | VK;DC;NH;HU | 1.5% | 4% |  |
| CRIT_DMG | Bạo thương | VK;DC | 5% | 15% |  |
| CRIT_RES | Kháng bạo | AO;QU;MU | 1.5% | 4% |  |
| PEN | Xuyên thủ | VK;NH | 1.5% | 5% |  |
| LIFESTEAL | Hút huyết | VK | 0.5% | 1.5% |  |
| ELEM_ATK | Ngũ hành công | VK;NH;DC;NB | 15 | 120 |  |
| ELEM_RES | Kháng một hệ | NB;DA;AO | 20 | 160 |  |
| DMG_UP | Tăng sát thương | DC;NH | 1% | 4% |  |
| DMG_RED | Giảm sát thương nhận | AO;DA | 1% | 4% |  |
| MOVE | Tốc chạy | GI | 3% | 8% |  |
| CDR | Giảm hồi chiêu | NB;DC | 1% | 4% |  |
| HEAL_UP | Hiệu quả hồi máu | NB;HU | 3% | 8% |  |
| TU_VI | Tu vi nhận khi treo | DA;NB | 2% | 5% | Chỉ PvE |
| DROP | Tỉ lệ rơi đồ | GI;NH | 2% | 5% | Chỉ PvE |

| Khóa | Giá trị | Ý nghĩa |
|---|---|---|
| so_dong_theo_pham | PHAM:0;PHAP:1;LINH:2;BAO:3;TIEN:4 | File 04 §2.4; Tiên thêm 1 dòng đặc biệt |
| gia_tri | max × ngẫu nhiên 40–100% | Bậc 2–6 nội suy tuyến tính bậc 1 → bậc 7 |
| tay_vat_pham | ITM_TAYLUYEN | Tẩy Luyện Phù rút lại loại + giá trị 1 dòng; ITM_KHOA_DONG khóa giữ dòng khác |
| gia_tay_gio | 0.5 | v10.1: Tẩy Luyện Phù ở Luyện Khí Sư giá = 0,5 giờ thu nhập cảnh giới × 1,12^(số phù đã mua trong tuần), tối thiểu 5.000 LT |
| tang_moi_luot | 1.12 | Giá tăng 12% mỗi phù trong tuần; reset 0:00 thứ Hai |
| giu_cu_moi | 1 | v10.1: sau mỗi lần tẩy được chọn giữ dòng cũ hay mới |
| tran_tong_pvp_bp | 1500 | Tổng Công%/HP%/Thủ%/Tăng ST/Giảm ST từ dòng phụ tính trong PvP tối đa +15% mỗi loại |

Khóa Dòng Phù: giữ dòng Linh Ngọc cũ (10 LN) và thêm đường linh thạch 20.000 LT – **chờ chốt lập trường nạp** (file 29).

## 3. Kết quả chống lạm phát (chơi thử 260 ngày)
| Kiểu | Phái | Tiêu/kiếm Vấn Đỉnh | Cường hóa | Tinh luyện | Tẩy luyện | Tồn (ngày thu nhập) |
|---|---|---|---|---|---|---|
| BẬN 1h+4h treo | Kim | 0.529 | 0.0% | 0.0% | 0.0% | 21.4 |
| CHUẨN 3h+9h | Kim | 0.994 | 9.5% | 11.5% | 47.2% | 1.2 |
| CHUẨN 3h+9h | Thổ | 0.994 | 9.4% | 14.7% | 53.1% | 1.2 |
| CHUẨN 3h+9h | Hỏa | 0.994 | 9.3% | 12.1% | 49.4% | 1.2 |
| CHUẨN 3h+9h | Thủy | 0.994 | 9.4% | 15.1% | 52.6% | 1.2 |
| CHUẨN 3h+9h | Mộc | 0.995 | 9.2% | 12.1% | 50.1% | 1.0 |
| CÀY 6h+14h | Kim | 0.996 | 0.5% | 9.9% | 58.4% | 1.0 |

- Trước v10.1: Vấn Đỉnh tiêu/kiếm 0,36–0,63, linh thạch tồn tới 128 ngày thu nhập (người cày). Sau: chuẩn và cày ≈ 0,99, tồn ≤ 1,5 ngày.
- Cấp 63: người chơi chuẩn ngày 140–145, cày ngày 87–90. Ngày 260 người chơi chuẩn mới có 107–117/150 cấp tinh luyện → còn việc tới GĐ2.
- Mô phỏng giả định Tinh Luyện Thạch đủ (không chặn). Thực tế đá từ Đoạt Bảo, boss, map VIP sẽ chặn trước – cần đối chiếu log test.

## 4. Gift code
| Loại | Tên | Lượt/tài khoản | Hạn (ngày) | Trần (giờ thu nhập) | Quà mẫu | Khi nào phát |
|---|---|---|---|---|---|---|
| GC_TANTHU | Quà tân thủ | 1 | 30 | 2 | PIL_HP_1:20;PIL_HOMACH:1;ITM_TRUYENTONG:3 | Đăng ký tài khoản / cẩm nang; nhập trong 30 ngày đầu của nhân vật |
| GC_SUKIEN | Code sự kiện | 1 | 7 | 2 | PIL_HOTAM:1;STN_CH_03:2 | Mỗi sự kiện mùa 1 code (file 45), đăng ở cẩm nang + kênh cộng đồng |
| GC_CONGDONG | Code cộng đồng | 1 | 7 | 2 | STN_TINHLUYEN:2;PIL_HP_2:20 | Mốc kênh cộng đồng (1k, 5k, 10k thành viên), livestream ra mắt |
| GC_BOITHUONG | Code bồi thường | 1 | 3 | 4 | PIL_HOMACH:1;STN_CH_04:2 | Bảo trì quá giờ hẹn: 1 giờ thu nhập mỗi giờ trễ, tối đa 4 giờ |
| GC_TEST | Code tri ân thử nghiệm | 1 | 30 | 3 | COS_TEST_HUYHIEU:1;PIL_HOTAM:1 | Người chơi đợt test Tết Dương / nội bộ Tết Âm – kèm danh hiệu không chỉ số |

| Khóa | Giá trị | Ý nghĩa |
|---|---|---|
| tran_thang_gio | 6 | Tổng quà gift code mỗi tài khoản mỗi tháng ≤ 6 giờ thu nhập (≈ 1,5% thu nhập tháng người chơi chuẩn) |
| khoa | KHI_NHAN | Mọi quà gift code là đồ khóa – không bán chợ, không giao dịch |
| cam | LINH_NGOC>50;TRANG_BI;CHIEU_VAN;THOI_TRANG_CHI_SO;DO_NAP_DOC_QUYEN | Không phát: Linh Ngọc quá 50, trang bị, Chiêu Văn, thời trang có chỉ số, món chỉ bán nạp |
| dinh_dang | 10 ký tự A–Z 2–9 (bỏ 0 O 1 I), không phân biệt hoa thường | Dễ gõ trên điện thoại |
| rang_buoc | server_id;tai_khoan | 1 lượt mỗi tài khoản mỗi server; code tạo theo server |
| chong_do | 5 lần sai / 10 phút → khóa nhập 30 phút | Chống dò mã |
| nhan_qua | HOP_THU | Quà vào hộp thư, hạn nhận 7 ngày |
| nhap_o | Phúc lợi → Gift code; trang cẩm nang (đăng nhập) | 2 chỗ nhập, cùng 1 API |

Trong mô phỏng: gift code ≈ 2 giờ thu nhập ngày đầu + 2 giờ mỗi 30 ngày (≈ 0,5% thu nhập) – không đổi tiến độ. Gift code là công cụ **kéo người về kênh chính thức**, không phải nguồn sức mạnh.

## 5. Sửa từ kiểm chéo Gemini (10/12)
| Lỗi | Sửa |
|---|---|
| File 47 ghi XONG, dữ liệu DA_VE | File 47 + file gộp dùng DA_VE |
| 1 ô = 32 px ở VFX, 64 px ở tileset | Thống nhất 64 px; khung VFX 64–384 px = kich_thuoc_o × 64 |
| QST_MAIN_402 trỏ ACT_NGUHANH | Đổi ACT_PHOBAN_NH; LT29 mới còn bắt QST_MAIN_301 trỏ DGN_KHAOHACH → thêm ACT_KHAOHACH |
| Thiếu nhiệm vụ Tẩy Đan | QST_TAYDAN đủ 3 bảng + thẻ |
| Chiêu Văn trần +10% không đo được | Cột quy đổi `diem_suc_manh_bp` (≤ 4%/món); Bạo PvP = 0; PvP ×0,3 |
| Đoạt Bảo "gấp 20 lần cày" | Đọc nhầm cột ×3; tách cột – thực tế 1,3–1,5 lần |
| Rương Đồng cần Cấm Chế chưa mở | Phá chậm 8 giây thay vì khóa |
| Thực thể boss triệu hồi chưa khai báo | `boss_object.csv` + LT30 |
| Mã EQ_T*_PHAM* không có trong item | `dev_spec` EQ_ID: mã sinh động, cố ý không có trong item.csv |
| PvP khắc ±15% quá tuyệt đối | ±10%; mô phỏng 1D vẫn còn 42/60 kèo ≥ 90% – cần PvP thật |
| Nhập Môn Hỏa yếu | Mọi mức cường hóa vũ khí −8% phí + luyện đan cấp 1–2 +5% |
| Quyền lợi Hóa Thần sót Đoạt Bảo, KC_007 sai chữ | Sửa |
| Vấn Đáp trùng giờ bí cảnh | Trả lời được trong bí cảnh/Đoạt Bảo |

Mỗi lỗi AI tìm ra thành 1 luật kiểm: LT29 (đối tượng nhiệm vụ), LT30 (thực thể boss), LT31 (gift code), LT32 (tinh luyện, quy đổi Chiêu Văn); KC_064–068.
