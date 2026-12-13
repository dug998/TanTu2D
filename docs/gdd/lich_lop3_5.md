# Lịch làm tài liệu lớp 3 → lớp 5 (studio) – Tán Tu (13/12/2026, Q108)

> Lớp 1 và 2 đã đủ để bàn giao (v12). File này là **lịch của studio** để đưa lớp 3, 4, 5 về cùng chuẩn trước khi Claude Code làm tới.
> **Nguyên tắc:** tài liệu một lớp phải xong **≥ 3 tuần trước** khi Claude Code bắt đầu lớp đó. Lịch phát hành theo file 17 §2b–2c.

## 1. "Đủ một lớp" nghĩa là gì (chuẩn áp cho lớp 3, 4, 5 – giống lớp 2)

| # | Hạng mục | Đạt khi |
| --- | --- | --- |
| D1 | Map | Có thiết kế bố cục + gốc truyện từng map; bãi riêng từng map (không tọa độ mẫu); `map_duong`; `map_luat`; `map_thong_so_lopN.csv`; `can_bang_map_lop1.py --lop N` mã thoát 0 |
| D2 | Boss | Mỗi boss có dòng `boss.csv` riêng, 2–4 pha, chiêu có cảnh báo ≥ 1 giây, cơ chế → module `boss_co_che` (dùng lại 17 mã, thêm mã mới có đặc tả), `boss_dat`, hoạt động, rương, `boss_value` ĐÁNG |
| D3 | Nhiệm vụ | Chuỗi chính tuyến phủ hết cấp của lớp, bám chương truyện; mọi nhiệm vụ có mục tiêu + thưởng; cảnh phim ≤ 30 giây |
| D4 | Hệ thống | Mọi hệ của lớp (theo `chia_lop.md` §3) có đặc tả + bảng dữ liệu; mâu thuẫn với GDD cũ chốt trong `thiet_ke_lopN.md` |
| D5 | UI | `ui_lopN.md`: mọi màn mới theo 3 khuôn K1–K3, đủ số đo |
| D6 | Art | `art_design` cập nhật; `art_bible_lopN.md`; yêu cầu Gemini soạn sẵn (`gen_yeu_cau_gemini.py --lop N`) |
| D7 | Gói việc | `NHIEM_VU_LOPN.md`, `CAM_GIAC_LOPN.md`, skill thêm nếu cần |
| D8 | Kiểm | 7 bước kiểm máy sạch; thẻ tồn tại đủ; bên thứ 3 soát độc lập (G-request) và đã đối chiếu |
| D9 | Nối | Điểm nối sang lớp sau ghi trong `thiet_ke_lopN.md` §cuối |

## 2. Khối lượng còn lại (đo từ dữ liệu 13/12)

| | Lớp 3 (Nguyên Anh + Hóa Thần, cấp 28–45) | Lớp 4 (Anh Biến + Vấn Đỉnh, cấp 46–63) | Lớp 5 (Bước 2) |
| --- | --- | --- | --- |
| Map | 12 | 6 (+ bí cảnh Chu Tước Mộ, Yêu Linh, Lôi Tiên Giới chưa có map) | Chỉ cờ |
| Boss | 20 | 28 | – |
| Quái | 14 | 12 | – |
| Nhiệm vụ có sẵn | 12 (mỏng) | 8 (mỏng) | – |
| Asset | 226 | 141 | – |
| Hệ thống lớn | Ý Cảnh 3 nhánh, Hóa Phàm, Cổ Thần Chi Địa tầng sâu, tông chiến, map VIP U Minh, Chiến Vực, tu chân quốc, pháp bảo bậc 2–3, Lôi Oa, Văn Thú | Tiên Lực, Thuật Đạo, Cổ tộc sao 2–3, Tiên Duyên, Đại Năng Giáng Thế, Lôi Tiên Điện, đạo lữ / sư đồ đủ | Cấu trúc REALM_08–13, 10 tuyến `co_buoc2` |

## 3. Lịch

| Đợt | Thời gian | Việc studio | Gemini (khách hàng gửi) | Kết quả |
| --- | --- | --- | --- | --- |
| **S0** | 14–16/12/2026 | Đối chiếu kết quả bên thứ 3 soát gói v12 (lớp 1–2); sửa, ra v12.1 | – | Gói lớp 1–2 sạch |
| **S1** | 17–23/12 | Lớp 3 phần truyện: chuỗi chính tuyến Nguyên Anh + Hóa Thần (ch.201–393), B405 mở lớp, Hóa Phàm 3 đoạn, Hóa Phàm lần 2 (Q96), nhiệm vụ đồng hành khí linh + Lôi Oa | **G19** kiểm truyện ch.201–393: địa danh, thứ tự, nhân vật | `thiet_ke_lop3.md` §truyện, `quest*` |
| **S2** | 24–31/12 | Lớp 3 map + boss: 12 map, Cổ Thần Chi Địa tầng sâu, Vũ Chi Tiên Giới, Chu Tước Quốc; 20 boss thành dữ liệu chạy; module mới | **G20** địa hình map Nguyên Anh – Hóa Thần (như G17) | `thiet_ke_map_lop3.md`, `boss*` |
| **S3** | 2–10/1/2027 | Lớp 3 hệ thống + UI + art + gói việc (Ý Cảnh, tông chiến, U Minh, Chiến Vực, tu chân quốc); kiểm; **G21** soát độc lập lớp 3 | G21 | **Gói lớp 3 đủ (10/1)** |
| **S4** | 11–25/1 | Lớp 4 phần truyện + map (ch.394–851): Chu Tước Mộ, Thiên Vận, Yêu Linh, La Thiên, Lôi Tiên Giới; map bí cảnh còn thiếu | **G22** kiểm truyện + địa hình lớp 4 | `thiet_ke_lop4.md`, `thiet_ke_map_lop4.md` |
| **S5** | 26/1 – 5/2 | Lớp 4 boss (28) + hệ thống (Tiên Lực, Thuật Đạo, Cổ tộc, Tiên Duyên, Đại Năng) | – | `boss*`, bảng hệ thống |
| — | 6/2/2027 | **Bản nội bộ Tết Âm (lớp 2) chạy** – studio theo dõi 12 chỉ số, sửa theo phản hồi | – | Báo cáo D1 / D7 |
| **S6** | 10–28/2 | Lớp 4 UI + art + gói việc; kiểm; **G23** soát độc lập lớp 4 | G23 | **Gói lớp 4 đủ (28/2)** |
| **S7** | 1–31/3 | Lớp 5: đặc tả cấu trúc Bước 2 (REALM_08–13, Âm Hư → Dương Thực, 10 tuyến), chỉ khung + cờ, không nội dung (Q12, Q84); bộ tên A trước công khai (Q29) | **G24** tóm tắt Bước 2 | **Gói lớp 5 (khung) đủ (31/3)** |

**Dev (Claude Code, tham khảo):** lớp 1 test 1/1/2027 → lớp 2 nội bộ 6/2/2027 → lớp 3 khoảng tháng 3–4 → lớp 4 khoảng tháng 5–7 (file 17 §2b). Lịch dev đo lại sau M1 lớp 1 (file 17 §2b); nếu dev nhanh hơn, studio kéo S4–S6 lên sớm.

## 4. Khách hàng làm gì trong lịch này

Không chọn, không duyệt. Chỉ:
1. Gửi file G-request studio soạn cho Gemini (G19–G24) và dán kết quả lại.
2. Gửi gói cho bên thứ 3 khi studio báo "đủ lớp N".
3. 4 câu lệnh với Claude Code như cũ.
