# 44 – Cẩm nang người chơi (web hướng dẫn + bản cập nhật)

> **Chưa cập nhật v11 (13/12):** còn tên cũ Nghịch Thiên, Thạch Khê Thôn, 5 phái từ đầu. Viết lại ở lớp 4 (trước phát hành) từ dữ liệu mới. Không dùng bản web cũ để kiểm. v10. Nguồn: `cam_nang_trang.csv`. Bản mẫu chạy được: `tools/sim/gen_camnang.py` → `web_camnang/index.html` (artifact "Cẩm nang Nghịch Thiên" – tên artifact cũ, nội dung đổi sang Tán Tu ở v11).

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
