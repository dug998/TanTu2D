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

- Trước v10.1: Vấn Đỉnh tiêu/kiếm 0,36–0,63 – linh thạch dồn lại không có chỗ tiêu. Sau: chuẩn và cày ≈ 0,99, tồn ≤ 1,5 ngày thu nhập. BẬN ở Vấn Đỉnh còn 0,53 vì đang để dành cường hóa bậc 7 trong 45 ngày cuối (chưa đạt +13 nên chưa mở tinh luyện/tẩy) – đó là tiết kiệm, không phải lạm phát.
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
