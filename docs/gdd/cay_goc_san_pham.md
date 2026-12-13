# Cây gốc sản phẩm – Tán Tu: Bên Lề Thiên Đạo

> Studio · 12/12/2026 11:40 · cập nhật 11:45 (lấp H1–H3) · 13:41 (Phần 3 v11: gộp dữ liệu, lấp H5) · 13:49 (Phần 3b: giao dịch, đa tài khoản, tàn hồn, pháp bảo) · 13:56 (Phần 4: VFX, asset) · 14:04 (Phần 5a: lấp H4, REALM_08+) · Bản đồ **toàn bộ game nhìn từ phía người chơi và khách hàng**. Mỗi nút cho biết: đã có ở đâu, đổi theo quyết định nào, hay còn hổng.
> Dùng để: (1) khách hàng hỏi phần nào cũng tra được ngay; (2) thấy trước chỗ hổng thay vì bị hỏi mới lộ.
> **Ký hiệu:** ✅ đã có trong GDD v10.1 (số file) · 🔁 có nhưng phải đổi theo quyết định (Q..) · ➕ mới, đã chốt hướng, chưa vào GDD · ⏸ hoãn sau bản đầu · ❗ **còn hổng** – chưa có thiết kế đủ dùng.
> Nguồn sự thật: `so-quyet-dinh.md` (Q01–Q108) → `cay-cot-truyen-tien-nghich.md` → GDD v10.1 (thư mục gdd10).

---

## Tóm tắt trạng thái

| Nhánh | ✅ | 🔁 | ➕ | ⏸ | ❗ |
| --- | --- | --- | --- | --- | --- |
| 1 Vào game, tài khoản | 5 | 0 | 2 | 0 | 0 |
| 2 Nhân vật, phái, kỹ năng | 4 | 2 | 1 | 0 | 0 |
| 3 Tu luyện | 7 | 0 | 3 | 0 | 0 |
| 4 Trang bị, pháp bảo, đồng hành, ngoại hình | 9 | 3 | 5 | 0 | 0 |
| 5 Thế giới, map, bí cảnh, boss | 6 | 2 | 6 | 2 | 0 |
| 6 Nhiệm vụ, cốt truyện | 5 | 2 | 2 | 0 | 0 |
| 7 Hoạt động, sự kiện | 4 | 2 | 1 | 0 | 0 |
| 8 Xã hội | 7 | 0 | 0 | 0 | 0 |
| 9 PK, nhân quả, chiến trường | 3 | 2 | 3 | 0 | 0 |
| 10 Kinh tế, giao dịch, nghề | 6 | 4 | 5 | 0 | 0 |
| 11 Nạp | 6 | 0 | 1 | 0 | 0 |
| 12 Giao diện | 4 | 0 | 1 | 0 | 0 |
| 13 Vận hành | 5 | 1 | 3 | 0 | 0 |
| 14 Pháp lý, tên | 5 | 0 | 0 | 0 | 0 |
| 15 Kỹ thuật | 6 | 1 | 2 | 0 | 0 |
| 16 Hình ảnh, VFX, âm thanh | 6 | 0 | 0 | 1 | 0 |
| 17 Gốc Bước 2 | 3 | 0 | 5 | 0 | 0 |
| 18 Tiện ích, bảo vệ người chơi (thêm sau G6) | 12 | 1 | 6 | 0 | 0 |

**Không còn chỗ hổng (❗)** – H1–H5 đã lấp (H4, H5 ngày 12/12) – H1–H3 đã lấp lúc 11:45 bằng `kinh-te-giao-luu.md`. Danh sách ở cuối file.

---

## 1. Vào game, tài khoản

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Đăng ký, xác thực SĐT, cổng 18+ | ✅ | file 14 §1, 24; Q01 |
| Tạo nhân vật (giới tính, phái, tên) | ✅ | file 14 §1, 03 |
| Tân thủ phàm nhân ~30 phút | ✅ | file 07 §3 |
| Nhịp mở tính năng theo cấp | ✅ | file 07 §3b |
| 3 phút đầu phải có đánh nhau + rơi đồ + kỳ ngộ; đoạn phim ≤ 30 giây, bỏ qua được | ➕ | Q42 |
| Mở đầu "đi sau nhân vật chính": ký danh đệ tử, tông môn bị thôn tính, chọn 1 trong 5 tông | ➕ | cây nhánh 1–2; concept 3 mục 4 |
| Đa tài khoản (acc chính + acc phụ, tối đa 5/SĐT), kho chung cùng SĐT cho cả đồ khóa | ✅ | Q61; `server_config.tai_khoan`, file 14, 19 v11 |

## 2. Nhân vật, phái, kỹ năng

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| 5 phái ngũ hành, vai rõ (Kim boss, Hỏa dọn quái, Thổ sống sót, Thủy khống chế, Mộc hỗ trợ) | ✅ | file 03, 42; Q30 |
| Bộ chiêu, khắc hệ, PvP cân bằng 45–56% thắng | ✅ | file 03, 42, 01 |
| Ngoại hình ghép lớp (paperdoll) 9 lớp, 82 lớp áo theo cảnh giới | ✅ | file 03 §8, 40 |
| Chiêu có trường năng lượng (linh lực / tiên lực / bản nguyên) | ➕ | Q12, LT37 |
| Nhánh Thuận Tu / Nghịch Tu chọn lúc Trúc Cơ | 🔁 | Q22, Q34 |
| Cực Cảnh hồng lôi (bộc phát Nghịch Tu, không giết một đòn) | 🔁 | Q39 |
| Tông môn: chức vị, cống hiến, bảng vàng, 3 chương nhiệm vụ | ✅ | file 03 §9, 36 |

## 3. Tu luyện

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| 7 cảnh giới, 63 cấp, thiên kiếp 6 đợt, thử lại khi trượt | ✅ | file 02 |
| Tên cảnh giới 1 đổi "Luyện Khí" → **Ngưng Khí** theo truyện | ✅ | Q78; đã đổi 1.377 chỗ trong 55 file (12/12) |
| Thọ nguyên (không giết nhân vật, Diên Thọ Đan) | ✅ | file 02 §4; Q44 |
| Treo máy, bế quan offline, giờ quy đổi | ✅ | file 00 §5.6, 20 §3 |
| Động phủ | ✅ | file 18 §5 |
| Ngưng Khí tầng 10–15 "vượt mức" | ➕ | cây nhánh 1 |
| Ý Cảnh 3 nhánh (Sát Lục, Sinh Tử, Tuế Nguyệt) chọn ở Hóa Thần + Thuật Đạo (Lôi, Huyễn, Hồn) ở Anh Biến; chạm Nhân Quả cuối Vấn Đỉnh | ✅ | Q19, Q32, Q82 (sau G7); `y_canh_nhanh.csv`, `thuat_dao.csv`, file 37 v11 |
| Hóa Phàm: 3 đoạn ngắn trong 3 ngày, nhận Phàm Tâm 3 dòng ngẫu nhiên, tẩy được khi còn Nguyên Anh | ✅ | Q32, Q68; `pham_tam.csv`, file 37 v11 |
| Căn Cơ Vấn Đỉnh (gốc cho Bước 2) | ➕ | goc-buoc-2; Q28 |
| Bình cảnh tích tu vi khi chạm lv 63 | ➕ | Q23 |

## 4. Trang bị, pháp bảo, đồng hành, ngoại hình

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| 10 ô trang bị, 8 bậc theo cảnh giới, dòng phụ | ✅ | file 04 §2 |
| Cường hóa +1–16, bảo hộ, vũ khí phát sáng | ✅ | file 04 §3 |
| Khảm linh văn | ✅ | file 04 §4 |
| Tọa kỵ, phi kiếm (sao 0–9, cấp, trang bị thú – Q89) | 🔁 | file 04 §7 + v11.1; `toa_ky_v11`, `toa_ky_sao` |
| Linh thú | ✅ | file 04 §8 |
| Thời trang, hào quang, danh hiệu, mặt nạ, cánh | ✅ | file 04 §9, 40 |
| **Pháp bảo từ Bước 1** (1 bản mệnh + 1–2 phụ), có khí linh đồng hành | 🔁 | file 04 để GĐ2 → Q27, Q36 |
| Chỉ 4 trục sức mạnh chính (Cảnh giới, Ý Cảnh, Pháp bảo, Linh thú) + trang bị; trục phụ chỉ số nhỏ | 🔁 | Q49 |
| Thú theo truyện (Văn Thú, Lôi Thú/Lôi Long, chiến xa) | 🔁 | Q27 |
| Dòng hiếm rơi từ quái thường ("vé số") | ➕ | Q50 |
| Dị bảo: dòng "Dị" có tác dụng phụ trên pháp bảo phụ; mỗi boss truyện 1 Chiêu Văn riêng | ➕ | Q87, Q88 |
| Độ tinh trang bị 90–100%, "Hoàn Mỹ" ở 100, trùng luyện bằng nghề luyện khí | ✅ | Q69; `do_tinh_luat.csv`, file 04 v11 |
| Pháp bảo 5 bậc × 4 phẩm (pháp khí → pháp bảo → cổ bảo → tiên bảo → bản nguyên bảo chừa Bước 2); bản mệnh lớn lên bằng ôn dưỡng | ✅ | Q75; `phap_bao_bac.csv`, `phap_bao.csv` 20 món, file 04 v11 |
| Thú: thanh no, linh trùng ăn đồ thừa, độn quang từ Nguyên Anh | ➕ | Q76 |
| Thú theo truyện (Văn Thú, Lôi Thú, Lôi Long, Lôi Oa, hồn thú, Xạ Thần Xa…): thuần phục, môi trường nuôi ×2, tiến hóa theo truyện, chợ linh thú | ✅ | Q66; `pet_story.csv`, file 04 v11 |
| Bậc đồ 8+ chừa cho Bước 2 | ➕ | Q27 |
| Vật chứa theo truyện: túi/nhẫn trữ vật, kho Động phủ; bán được khi chưa dùng | ➕ | Q55 (đã lấp H3) |

## 5. Thế giới, map, bí cảnh, boss

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Danh sách map, bố cục, quái, boss, đồ rơi | ✅ | file 06 |
| Map VIP | ✅ | file 06 §7 → mốc Hóa Thần (Q14) |
| Thiên tài địa bảo, ngày đêm ở map cao | ✅ | file 06 §7b, 7c |
| Bản đồ thế giới, tông môn 5 khu | ✅ | file 12, 36 |
| Kênh (khu) | ✅ | file 25 §3 |
| Thế giới 3 vùng: Triệu Quốc–Tu Ma Hải (1–36), Chu Tước Tinh (37–49), Thiên Vận + La Thiên (50–63) | 🔁 | Q20; cây 8.5 |
| Quốc cấp server 3 → 5 (người đầu tiên Hóa Thần / Anh Biến) | 🔁 | file 09 §2 → Q26 |
| Bí cảnh theo truyện, dùng 2 khuôn mẫu: Cổ Thần Chi Địa, Vũ Chi Tiên Giới, Chu Tước Mộ, Tiên Di Chi Địa, Yêu Linh Chi Địa, Lôi chi Tiên Giới | ➕ | cây; Q36 |
| Cấm địa thử luyện cảnh giới thấp | ➕ | Q36 |
| Boss thiên mệnh bị treo thưởng (không chết) | ➕ | Q25 |
| **64 boss theo truyện** đủ 7 cảnh giới (boss chung cũ thành khuôn chỉ số) | ✅ | Q64; `boss_v11.csv`, file 06 v11 |
| Cổ Thần Chi Địa 2 lớp: Kết Đan tầng ngoài, Hóa Thần tầng sâu qua trận cổ (cực phẩm linh thạch) | ➕ | Q65 |
| Tu Ma Hải có ý biển đảo (đảo chủ, yêu thú biển, đấu giá thành đảo) | ➕ | Q73 |
| Đại năng giáng thế (ra mắt ở Vũ Chi Tiên Giới) | ➕ | Q28, Q40 |
| Đêm nguy hiểm, Hoàng Tuyền tự tìm đường về | ⏸ | Q36 |
| Vực Ngoại Chiến Trường liên server | ⏸ | Bước 2 (Q24) |

## 6. Nhiệm vụ, cốt truyện

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Hệ nhiệm vụ, NPC | ✅ | file 07 |
| Nhiệm vụ tông môn hằng ngày | ✅ | file 07 §5 |
| Nhiệm vụ tổ đội hằng ngày | ✅ | file 07 §7 |
| Truy nã | ✅ | file 07 §6 → gắn Lệnh truy sát trăm ngày |
| Chính tuyến: đi sau nhân vật chính một bước (Đằng gia, Tu Ma Hải, Cổ Thần, Tiên Giới…) | 🔁 | file 10 → cây; Q06 |
| Tên riêng bộ B/A, không viết cứng | 🔁 | Q07, LT35 |
| Chuỗi Hóa Phàm, chuỗi báo thù Đằng gia, chuỗi Thiên Vận Tử truy sát | ➕ | cây |
| 3 tàn hồn dẫn đường (dẫn tân thủ + nút mở cẩm nang web; 1 tàn hồn là bẫy đoạt xá) | ✅ | Q71; `tan_hon.csv`, `tan_hon_loi.csv` (16 câu), file 07 v11 |
| Mạch truyện bỏ ngỏ cuối Vấn Đỉnh (hook Bước 2) | ➕ | goc-buoc-2 §2.6 |

## 7. Hoạt động, sự kiện

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Điểm hoạt động ngày, hoạt động ngày/tuần, lịch tổng | ✅ | file 08 |
| Nội dung sau max (Tiên Duyên) | ✅ | file 08 §5 |
| Sự kiện mùa (Tết, Trung Thu, Giỗ Tổ…), shop sự kiện | ✅ | file 15 |
| Trang trí map, chỉ số ngẫu nhiên, xu sự kiện, mặc thử | ✅ | file 45 |
| Lịch gọn: 2–3 khung giờ vàng, 15–20 phút/hoạt động | 🔁 | Q48 |
| Đồ sự kiện giao dịch được + nguyên liệu chéo buộc trao đổi | 🔁 | file 15, 45 đang khóa → Q52 |
| Đại năng giáng thế 2 lần/tuần, Bước 3 1 lần/tháng; Vấn đạo câu dễ, đúng hết được danh hiệu + cơ duyên nhẹ | ➕ | Q28, Q40, Q72 |

## 8. Xã hội

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Tổ đội | ✅ | file 19 §1 |
| Bạn bè | ✅ | file 19 §2 |
| Sư đồ | ✅ | file 19 §3 |
| Đạo lữ (khế ước thực dụng) | ✅ | file 19 §4 |
| Chat, thư | ✅ | file 14 §3–4 |
| Gia tộc, đấu giá chia tiền cho người tham gia | ✅ | file 09 §1 |
| Xếp hạng, thành tựu | ✅ | file 14 §5–6 |

## 9. PK, nhân quả, chiến trường

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Chế độ PK, điểm, hậu quả | ✅ | file 09 §3 |
| Gia tộc chiến (Thứ Bảy) | ✅ | file 09 §1.9 |
| Boss tuần Thiên Khiển | ✅ | file 08 |
| 3 loại vùng PK; đồ rơi khi PK bị khóa | 🔁 | Q21, Q38 |
| Trần chung lợi thế vượt cảnh ≤ 20% | 🔁 | Q39 |
| Sổ Nhân Quả + Nghiệp + báo thù (chặn acc phụ) | ➕ | Q21, Q38 |
| Cấm chế bao thành trong gia tộc chiến; trận nhãn ẩn phe thủ đặt, phe công dò phá | ➕ | concept 1 mục 2.6; Q88 |
| Vực Ngoại Chiến Trường 1 server (mở ở quốc cấp 4) | ➕ | Q24 |

## 10. Kinh tế, giao dịch, nghề

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| 3 tiền trên HUD: Linh thạch, Linh Ngọc, Cống hiến | ✅ | file 05 §1 |
| Shop NPC, giao dịch trực tiếp, chợ Vạn Bảo Lâu | ✅ | file 05 §3–5 |
| Nguồn vào / ra, chống lạm phát, theo dõi; tiêu/kiếm mục tiêu 0,80–0,85, khoảng giá lệnh bài | 🔁 | file 16 → Q80 |
| Mô phỏng kinh tế | ✅ | file 41 |
| 3 nghề phụ, nguyên liệu, công thức | ✅ | file 18 |
| Hố tiêu cuối game | ✅ | file 49 |
| Giữ 2 nghề chính (luyện đan + luyện khí/cấm chế); bậc 1–9 thi ở công hội, đan 4 phẩm | 🔁 | Q36, Q77 |
| Đan lôi + đội bảo kê (đan cực phẩm ở điểm địa hỏa); ủy thác luyện ở chợ; hỏa chủng ở điểm nóng PK | ➕ | Q85, Q88 |
| Đổ thạch (chỉ linh thạch, có thể gọi tiểu boss ngoài thành) | ➕ | Q86 |
| Chống lừa đảo giao dịch (2 bước, khóa vài giây) | 🔁 | Q47 |
| Tiền tầng: Tiên Ngọc khan hiếm từ Hóa Thần | 🔁 | goc-buoc-2 §2.5 |
| Tài nguyên map VIP giao dịch được | ➕ | Q14 |
| Phường thị ẩn danh (Tu Ma Hải) | ➕ | Q36 |
| Bảng cờ giao dịch / khóa / có điều kiện; dưới Trúc Cơ không giao dịch; trần đồ không khóa/ngày; lệnh bài Linh Ngọc | ✅ | Q53, Q56, Q57, Q79; `co_giao_dich.csv`, item.csv, file 05 v11 |
| Nguyên liệu chéo 3 chuỗi (đan đột phá, pháp bảo bản mệnh, sự kiện tế lễ) | ➕ | Q54 (đã lấp H2) |

## 11. Nạp

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Gói Linh Ngọc, thẻ tháng | ✅ | file 23 §1–2 |
| Tu Tiên Lệnh (chiến lệnh 30 ngày) | ✅ | file 23 §3 |
| VIP theo tổng nạp, gói mốc, tích lũy | ✅ | file 23 §4–6 |
| Trân Bảo Các có giới hạn ngày | ✅ | file 05 §3.5 |
| Kênh thanh toán, quy định | ✅ | file 23 §7 |
| Bùa x2 (2h) / x3 (1h) từ Nguyên Anh, trần 2h x3 + 4h x2/ngày; vé bảo hiểm; vé map VIP từ Hóa Thần | ✅ | Q14, Q62; `server_config.bua` |
| Không gacha pháp bảo, không bán trang bị chỉ số chính | ➕ | Q14, file 05 |

## 12. Giao diện

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| HUD, danh sách màn hình, luồng thao tác | ✅ | file 11 |
| Thông báo, chấm đỏ | ✅ | file 11 §6 |
| Cẩm nang trong game + cẩm nang người chơi | ✅ | file 14 §8, 44 |
| Cài đặt, báo cáo, hỗ trợ | ✅ | file 14 §9–10 |
| Màn Căn Cơ, Sổ Nhân Quả, Ý Cảnh nhánh, pháp bảo | ➕ | v11 |

## 13. Vận hành

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Tỉ lệ server, bảng rơi theo map | ✅ | file 25 §1–2 |
| Bảo trì, đổi nóng không bảo trì | ✅ | file 25 §5–6 |
| Log, GM, xử lý gian lận | ✅ | file 21, 16 §4 |
| Test, phát hành | ✅ | file 24 |
| Kinh doanh, marketing | ✅ | file 29, 31 |
| Kênh / gộp server | 🔁 | file 25 §3 → Q43 |
| Bắt kịp cho người vào sau | ➕ | Q43 |
| Chống bot / giới hạn acc theo SĐT (tối đa 5, treo nhiều acc hợp lệ) | ➕ | Q37, Q61 |
| Chỉ số theo dõi giữ chân (12 chỉ số (Q99) + ngưỡng báo động) + mốc nhỏ hằng tuần cho người bận | ➕ | Q81; mo-phong-ban-2 §3–4 (lấp H4 12/12) |

## 14. Pháp lý, tên

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| 18+, Nghị định 147, giấy phép G1 | ✅ | file 24, 29; Q01, Q45 |
| NSO: viết mới 100% | ✅ | file 28; Q18 |
| Tên "Tán Tu: Bên Lề Thiên Đạo", công khai luôn đủ tên | ✅ | Q29; đã đổi trong file 00, 26, 29, 31, 39, 44, 48, CLAUDE.md, bộ lệnh, cẩm nang web (12/12) |
| Bộ tên B (test) / A (tự đặt, khi công khai) qua `ten_rieng.csv` | ✅ | Q07; `ten_rieng.csv` 79 tên truyện có bộ B; **bộ A còn trống – studio đặt trước thứ công khai đầu tiên** |
| ~~Bộ tên B còn thiếu~~ → đã lấp 12/12 (79 tên: người, thế lực, địa danh, thú, bảo vật, thuật) | ✅ | H5 lấp; `ten_rieng.csv`, luật LT35 |

## 15. Kỹ thuật

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Unity client, server C#, số 64 bit | ✅ | file 00, 21; Q02 |
| Giao thức gói tin | ✅ | file 27 |
| Chuẩn dữ liệu CSV, validator LT1–33, kiểm chéo | ✅ | file 32, 39; tools |
| Máy trạng thái, luật tồn tại | ✅ | file 33, 34, 35 |
| Mô phỏng chơi thử, parity | ✅ | file 48; tools/sim |
| Tích hợp dự án đang có (báo cáo T0) | ✅ | file 28 |
| 1 server khối liền đa kênh, module tách trong code | 🔁 | Q35 |
| LT34–37, `ten_rieng.csv`, REALM_08+, `tang_the_gioi` | ➕ | concept 3 mục 8 |
| Máy chủ quyết định mọi kết quả (không tin client) | ➕ | Q37 |

## 16. Hình ảnh, VFX, âm thanh

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Phong cách pixel, VFX, phối hợp chiêu | ✅ | file 22, 43 |
| Danh sách asset, icon, art_spec; khuôn boss + thú truyện + icon pháp bảo; lấp 224 mã ảnh thiếu (TSP_09) | ✅ | file 13 (+v11); `asset_list` 1.334 dòng |
| Marketing video | ✅ | file 31 |
| Chữ trên art tách lớp | ✅ | Q07 (v10.2 phiên 1) |
| Bảng màu theo nhóm thần thông, Tiên Lực là lớp phủ; 3 Ý Cảnh + 3 Thuật Đạo, độn quang | ✅ | Q51, Q82, Q76; `vfx_spec` v11, file 22 v11 |
| Khoảnh khắc VFX theo truyện (hồng lôi, cấm chế phủ trời, biển hồn…); 13 cơ chế boss truyện | ✅ | cây; G4; Q64; `VFX_BV11_*`, file 43 v11 |
| Âm thanh | ⏸ | Q04 – chờ test nghe |

## 17. Gốc Bước 2 (chừa cấu trúc, không làm nội dung)

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Số 64 bit | ✅ | file 00 |
| REALM_08–13 cờ đóng; cấp tối đa đọc cấu hình | ✅ | goc-buoc-2 §2.1; `realm_buoc2.csv`, `server_config.canh_gioi`, LT36 |
| Trường năng lượng chiêu | ➕ | §2.2 |
| Ý Cảnh → hạt bản nguyên | ➕ | §2.3 |
| Căn Cơ Vấn Đỉnh | ➕ | §2.4 |
| Tiền tầng Bước 2, bình cảnh | ➕ | §2.5 |
| Quốc cấp tới 9, tầng thế giới trên map | ➕ | §2.6 |
| 11 tuyến truyện để ngỏ cho Bước 2, có cờ dữ liệu chừa sẵn; 5 arc Bước 2 định hướng; bản mở rộng 1 = Âm Hư–Dương Thực + La Thiên | ✅ | Q74, Q84; `co_buoc2.csv`, cây truyện §12 |

## 18. Tiện ích và bảo vệ người chơi (thêm 12/12 sau G6)

| Nút | Trạng thái | Ở đâu / ghi chú |
| --- | --- | --- |
| Xóa nhân vật (chờ 72h), thẻ đổi tên, tẩy tủy | ✅ | file 14 §1, 05 §3.5 |
| Phó bản chỉnh độ khó theo 2–5 người, ít nhất 1 phó bản/ngày cho đội 2–3 người | ✅ | Q61; `server_config.pho_ban_so_nguoi`, file 19 v11 |
| Trần bùa/ngày, trần đồ giao dịch, tỉ lệ rơi là tham số chỉnh nóng trên server | ✅ | Q62, Q63; `server_config` (bua, giao_dich, ti_le_roi_chinh_nong) |
| Mã quà tặng, điểm danh, quà quay lại (vắng ≥ 7 ngày) | ✅ | file 14 §7 |
| Cài đặt treo máy: nhặt theo phẩm, túi đầy bán/phân giải, tiết kiệm pin | ✅ | file 20 §3, 14 §9 |
| Chuyển cường hóa; tích lũy +2%/lần thất bại (tối đa +20%) | ✅ | file 04 §3.3, §3.6 |
| Mua lại 10 món bán nhầm trong 30 phút | ✅ | file 05 §3.8 |
| Ghép đội tự động, đi theo đội trưởng | ✅ | file 07, 19 §1 |
| Lôi đài (không mất đồ, không nghiệp) | ✅ | file 35 (Lôi Đài Lạc Hà Thành) |
| Tộc trưởng vắng 7 ngày tự chuyển quyền | ✅ | file 09 §1 |
| Thọ nguyên chỉ tính giờ online | ✅ | file 02 §4 |
| Mật khẩu cấp 2, khóa từng món quý | ➕ | Q58 |
| Mời bạn | ➕ | Q58 |
| Tìm lại phần thưởng ngày bỏ lỡ | ➕ | Q58 |
| Lì xì, loa thế giới, tượng đài Top 1 | ➕ | Q58 |
| Nút "Nguồn" chỉ chỗ rơi vật phẩm | ➕ | Q58 |
| Đổi phái 1 lần/30 ngày | ➕ | Q58 |
| Lệnh Súc Địa (đi nhanh có hạn, tới map đã đến và tới đồng đội) cạnh Truyền Tống Phù | ✅ | Q70; `ITM_SUCDIA_7/30`, file 05 v11 |
| Luật chống lạm dụng: sư đồ, đấu giá AFK, câu PK, bao cửa map VIP, thông báo, OTP | 🔁 | Q59 |

---

## 5 chỗ còn hổng (❗) – việc và hạn

| # | Chỗ hổng | Ai làm | Khi nào |
| --- | --- | --- | --- |
| H1 | ~~Bảng cờ giao dịch~~ | ✅ đã lấp | Q53 |
| H2 | ~~Nguyên liệu chéo~~ | ✅ đã lấp | Q54 |
| H3 | ~~Vật chứa~~ | ✅ đã lấp | Q55 |
| H4 | ~~Chỉ số giữ chân + mốc tuần cho người bận~~ | ✅ đã lấp 12/12 | Q81, mo-phong-ban-2 |
| H5 | ~~Bộ tên B đầy đủ~~ | ✅ đã lấp 12/12 | `ten_rieng.csv` 79 tên |

**Bài học sau G6 (12/12):** bản đầu của cây gom quá gọn nên Gemini tưởng thiếu chuyển cường hóa, auto, lôi đài, quà quay lại… dù GDD đã có. Từ giờ cây ghi đủ tầng tiện ích.

**Lưu ý trung thực:** cột "Ở đâu" trỏ tới tài liệu đã có, nhưng nhiều hệ ✅ được viết **trước** concept; khi làm v11, mỗi hệ ✅ vẫn được rà theo sổ quyết định và luật kiểm nhất quán.

## v11.1 bổ sung (12/12 20:30) – Thú cưỡi, Cổ tộc, cải trang, danh hiệu

| Mục | Trạng thái | Quyết định / dữ liệu |
| --- | --- | --- |
| Tọa kỵ có cấp, sao 0–9, 4 ô trang bị thú, hình thái uy | ✅ | Q89, Q92; `toa_ky_v11`, `trang_bi_thu`, `toa_ky_sao` |
| Ba hệ tu: tu chân chính; Tiên + Cổ tộc qua bộ cải trang | ✅ | Q90, Q92; `co_toc_bo` |
| Cải trang phe phái + danh hiệu truyện | ✅ | Q91, Q92; `cai_trang_phe`, `danh_hieu` |
| Hệ số PvP ×0,5 bộ Cổ tộc / Tiên, ghi rõ 2 con số trên món đồ | ✅ | Q93, Q95; `server_config.co_toc.pvp_he_so` |
| Kho chung SĐT chỉ nhận đồ giao dịch được + đồ khóa phát sinh; trần chợ và đổ thạch theo SĐT; acc phụ bỏ qua tân thủ | ✅ | Q94; `server_config.tai_khoan`, `giao_dich`, `do_thach` |
| Cổ Thần sao 1 Kết Đan (lớp 1) / sao 2 Hóa Thần (lớp 2) / sao 3 Vấn Đỉnh | ✅ | Q94; `co_toc_bo` |
| Dòng item / thẻ tồn tại cho tọa kỵ và trang bị thú mới | ⚠ đợt chia lớp | — |
| Chốt sau G12: Lôi Oa ở Hóa Thần (B513), bỏ B715, 10 tuyến Bước 2, B717 hai pha, thêm B103 + B207 | ✅ | Q96; `boss_v11` (64), `pet_story`, `co_buoc2` |
| Chuỗi cảm xúc Hóa Phàm lần 2 (La Thiên, Tôn Thái) | ⚠ viết ở file 07 | Q96 |
| Cổ Thần sao 1 Hóa Thần / 2 Anh Biến / 3 Vấn Đỉnh (thay Q94) | ✅ | Q97; `co_toc_bo` |
| Tham chiếu tạo hình phim cho Art/VFX (nguyên lý, không chép) | ✅ | Q97; `tham-chieu-phim-art.md` |
| Bí cảnh đất Tiên Tuyển Tộc | ⚠ hoãn, chờ kiểm | Q97 |
| Lịch mở tính năng D1–D7 + 10 điểm chạm tuần đầu | ✅ | Q99; file 07 §3b |
| Ngưỡng giữ chân theo thị trường VN, 12 chỉ số | ✅ | Q99; mo-phong-ban-2 §3 |
| Chia 5 lớp làm, đo khối lượng từng lớp | ✅ | Q100; `chia-lop.md`, `lop_asset.csv`, `lop_noi_dung.csv` |
| 3 phái của lớp 1: Kim, Hỏa, Thủy | ✅ | Q101 |
| Lớp 1 online (server .NET + MySQL), SQL có khóa, luật tự quyết Claude Code | ✅ | Q101; `sql/`, `GOI_LOP1/` |
| Thiết kế map lớp 1 (11 map, luật chống phẳng M1–M9) | ✅ | `thiet_ke_map_lop1.md` |
| UI lớp 1 (12 màn, mockup 4 màn) | ✅ | `ui_lop1.md`, Design |
| Art bible lớp 1 + G15 | ✅ | `art_bible_lop1.md` |
