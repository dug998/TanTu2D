# 17 – Lộ trình làm game và cách dùng GDD với Claude Code

> Đọc file này để biết **làm gì trước, làm gì sau**. Mỗi mốc chỉ bắt đầu khi mốc trước đạt tiêu chí hoàn thành.

## 1. Cách dùng bộ GDD với Claude Code

0. Dự án đã có base: làm bước T0–T2 ở `28_tich_hop_du_an_hien_co.md` trước (tương ứng M0). Từ v6, bước T2 gồm importer CSV theo file 32 và chạy `tools/validate_data.py`.
1. Chép thư mục `gdd/` vào repo thành `docs/gdd/`.
2. Tạo file `CLAUDE.md` ở gốc repo theo mẫu ở mục 4.
3. Mỗi lần giao việc cho Claude Code, ghi rõ **mốc** và **file GDD** liên quan, ví dụ: "Làm M2, mục Cường hóa trong `docs/gdd/04_vat_pham.md`, xong thì chạy test và đánh dấu tiêu chí hoàn thành".
4. Khi thiết kế đổi: sửa file GDD trước, rồi mới bảo Claude Code sửa code theo.
5. Tiêu chí hoàn thành ở cuối mỗi file là danh sách để Claude Code tự kiểm tra.

## 2. Các mốc

| Mốc | Tên | Nội dung | File GDD | Kết quả chơi được |
| --- | --- | --- | --- | --- |
| **M0** | Nền móng | 3 assembly (Shared, Server, Client), transport InMemory, công cụ nhập CSV, lưu SQLite, text ID, RNG có seed, lệnh GM cơ bản, log | 00, 21 | Chưa có gameplay mới, nhưng mọi thứ sau đều dựa vào đây |
| **M1** | Chiến đấu và cảnh giới | Chỉ số, tiềm năng, hàm sát thương 8 bước, trạng thái, khóa chung; level 0–63, bảng tu vi, phá bình cảnh, Thiên Kiếp 6 đợt, thọ nguyên | 01, 02, 20 (mục 1) | Đánh quái thử, lên tầng, độ kiếp |
| **M2** | Phái và kỹ năng | 5 phái, 70 kỹ năng (9 bộ xử lý dạng kỹ năng), Chân Truyền, cấp kỹ năng, sách | 03 | Chọn phái, dùng đủ chiêu |
| **M3** | Vật phẩm và kinh tế cơ bản | Bảng item, hạn sử dụng, trang bị, dòng phụ, cường hóa, đá, linh văn, đan, tiền tệ, shop NPC | 04, 05 (mục 1–3) | Mặc đồ, cường hóa, mua bán NPC |
| **M4** | Thế giới GĐ1 phần đầu | Tilemap 7 lớp, map Phàm → Trúc Cơ, quái, spawn, đồ rơi, AI quái, NPC, tân thủ, chính tuyến tới Trúc Cơ, nhiệm vụ ngày, bản đồ, tự đi tới | 06, 07, 12, 20 | **Bản chơi được đầu tiên: tân thủ → Trúc Cơ** |
| **M5** | UI đầy đủ và treo máy | HUD, các màn hình, thành phần dùng chung, chấm đỏ, hướng dẫn; treo máy và tiết kiệm pin; bế quan offline | 11, 20 (mục 3), 22 | Chơi trọn vẹn trên mobile |
| **M6** | Hoạt động và xã hội | Tổ đội, Ngũ Hành Trận, ghép đội, bạn bè, Linh Huyệt, tháp, boss thế giới, Luận Kiếm Đài, Ngũ Hành Huyễn Cảnh; chat, thư, xếp hạng, thành tựu | 08, 14, 19 | Vòng lặp ngày đầy đủ |
| **M7** | Phần còn lại của GĐ1 | Map Kết Đan → Vấn Đỉnh, nghề phụ, động phủ, gia tộc, tông chiến, gia tộc chiến, tu chân quốc, PK, map VIP, Tiên Duyên, sư đồ, đạo lữ, chợ, giao dịch | 05, 06, 08, 09, 18, 19 | Đủ nội dung 6 tháng |
| **M8** | Sự kiện, nạp, vận hành | Khung sự kiện + sự kiện sắp tới, nạp, thẻ tháng, Tu Tiên Lệnh, VIP, cốt truyện gợi mở, mô phỏng kinh tế, bảng theo dõi | 10, 15, 16, 23 | Sẵn sàng test |
| **M9** | Online | Server độc lập, transport Socket, DB MySQL, đăng nhập, chống gian lận, trang quản trị, giới hạn thời gian dưới 18 | 21, 24 | Test kín |

Asset làm song song theo thứ tự ưu tiên ở file 13, mục 3. Dùng ảnh tạm cho asset chưa có.

## 2b. Thực tế với đội 1 lập trình + 1 mỹ thuật

Bộ GDD mô tả game đầy đủ 6 tháng nội dung. Với 2 người (có Claude Code và PixelLab hỗ trợ), nên **ra mắt theo đợt nội dung** thay vì làm hết rồi mới ra:

| Đợt | Nội dung | Vì sao đủ |
| --- | --- | --- |
| Ra mắt (bản test) | M0–M6 + map và quái tới **Kết Đan** (khoảng 15 map), 5 phái đủ kỹ năng tới A06, tông môn, tổ đội, Linh Huyệt, tháp, boss Kết Đan, 1 sự kiện | Người chơi chuẩn mất **24 ngày** để qua Kết Đan (file 02) |
| +1 tháng | Nguyên Anh: 4 map, A07, tông chiến, gia tộc chiến, Ngũ Hành Huyễn Cảnh | Người nhanh nhất mới tới Nguyên Anh khoảng ngày 25 |
| +2 tháng | Hóa Thần: 3 map, A08, map VIP U Minh, Chiến Vực, tu chân quốc | Tới Hóa Thần khoảng ngày 45 |
| +3, +4 tháng | Anh Biến, Vấn Đỉnh, Tiên Duyên | Tới Anh Biến ngày 75, Vấn Đỉnh ngày 120 |

- Cách này cho người chơi luôn có nội dung mới và cho đội thời gian làm tiếp. Map chưa mở hiện mây và ghi "Sắp mở".
- **Cắt giảm ở bản đầu** (thêm sau): đạo lữ, sư đồ, tinh luyện, nghề luyện khí, đấu giá gia tộc, Đại hội tông môn, 3 trong 7 sự kiện năm.
- **Asset bản đầu** (ước lượng): 10 bộ nhân vật bậc 0–2 (30 bộ), 15 vũ khí, khoảng 20 quái, 3 boss, 20 NPC, 2 tileset, khoảng 250 icon. PixelLab sinh nhanh, phần tốn thời gian là duyệt, ép bảng màu và dọn pixel.
- **Lập trình:** M0–M4 là phần nặng nhất (nền móng, chiến đấu, kỹ năng, vật phẩm, map). Ưu tiên dùng Claude Code viết theo tiêu chí hoàn thành của từng file, lập trình viên tập trung duyệt và kiểm tra.
- Thời gian thực tế phụ thuộc nhiều vào kinh nghiệm và số giờ làm mỗi ngày; nên đo tốc độ sau M1 rồi mới lập lịch các mốc sau.

## 2c. Lịch phát hành đã chốt (bản v5)

| Mốc | Ngày | Phạm vi | Dạng |
| --- | --- | --- | --- |
| Bản test Tết Dương | 1/1/2027 | 3 phái hiện có, tân thủ → Trúc Cơ, 5–6 map, chiêu đầu mỗi phái, độ kiếp lần đầu | Offline, Android gửi file cài trực tiếp |
| Bản chơi nội bộ Tết Âm | khoảng 6/2/2027 (mùng 1) | Thêm 2 phái, tới Kết Đan, tổ đội, Linh Huyệt, khoảng 15 map, sự kiện Tết nhỏ | **1 máy chủ nhỏ 50–100 người** (file 21 mục 9c) |
| Sau Tết Âm | Theo góp ý | Nâng cấp máy chủ, mở thêm cảnh giới theo mục 2b | |

- Mốc kiểm tra tiến độ: **6/12** và **20/12**. Nếu tới 20/12 Thiên Kiếp chưa chạy đủ 6 đợt thì đổi "test Tết Dương" thành "công bố clip + mở đăng ký trước" và dời test sang đầu tháng 1.
- Clip quảng bá quay song song, lịch ở file 31.

## 2d. Chia lớp v11.3 (13/12/2026, Q100)

- Thứ tự làm chi tiết theo 5 lớp: `chia_lop.md`. Lớp của từng asset và nội dung: `data/lop_asset.csv`, `data/lop_noi_dung.csv`.
- Lớp 1 = bản test đầu (offline) ở §2c; lớp 2 = bản nội bộ có máy chủ; lớp 3–4 = các đợt ở §2b.
- **Sửa §2b:** dòng "Cắt giảm ở bản đầu" đọc thành **"làm ở lớp sau"**, không bỏ tính năng nào (nguyên tắc khách hàng).

## 3. Việc cần bạn chốt trước khi tới mốc

| Trước mốc | Việc |
| --- | --- |
| M0 | ~~Nơi lưu bản offline (SQLite)~~ → đã chốt MySQL 8, chỉ online (Q101) |
| M1 | Mức phạt độ kiếp thất bại `BAR_70` hay `DROP_1`; có nhân tu vi lên 10 hoặc 100 lần để số đẹp hơn không |
| M2 | Duyệt tên 5 phái và 70 kỹ năng |
| M4 | 3 map demo hiện có ứng với map nào trong file 06 |
| Ra mắt | Danh sách cắt giảm bản đầu ở mục 2b |
| Trước 4/1 | Máy chủ nhỏ Tết Âm: C# (đề xuất) hay Java |
| M9 | Server online viết bằng Java + MySQL hay C# |
| Trước ra mắt | Tên Anh Biến, Vấn Đỉnh (giữ hay đổi); giá nạp; pháp lý (file 24) |

## 4. Mẫu `CLAUDE.md`

```markdown
# Dự án: Game tu tiên 2D top-down pixel (Unity, C#)

## Tài liệu thiết kế
- Toàn bộ thiết kế nằm trong `docs/gdd/`. Đọc `docs/gdd/00_tong_quan.md` trước.
- Lộ trình và mốc: `docs/gdd/17_lo_trinh.md`.
- Bảng số liệu: `docs/gdd/data/*.csv`. Không hard-code số có trong CSV.
- Khi thiết kế và code mâu thuẫn: tài liệu thắng (sổ quyết định → GDD → data); sửa code, ghi `docs/TU_QUYET.md`, làm tiếp. Không hỏi khách hàng (Q101).

## Kiến trúc bắt buộc (docs/gdd/21_ky_thuat.md)
- `Game.Shared`, `Game.Server`: C# thuần, KHÔNG dùng UnityEngine.
- Mọi luật game, số ngẫu nhiên, kết quả chạy trong `Game.Server`.
- `Game.Client` chỉ gửi lệnh và hiển thị.
- Mọi chữ hiển thị dùng text ID.

## Quy ước
- Mã đối tượng theo `docs/gdd/00_tong_quan.md` mục 5.1 (MAP_, MOB_, ITEM…).
- Tỉ lệ lưu dạng số nguyên 1/100% (25% = 2500).
- Tu vi, tiền: số nguyên 64 bit.
- Mỗi hệ thống phải xử lý đủ trường hợp biên ở `00_tong_quan.md` mục 12 và mục "Trường hợp biên" của file hệ thống.

## Khi làm xong một việc
- Viết test đơn vị cho công thức.
- Đánh dấu [x] các mục trong "Tiêu chí hoàn thành" của file GDD liên quan.
- Ghi log thay đổi vào `docs/CHANGELOG.md`.

## Asset
- Tạo bằng MCP PixelLab theo prompt trong `docs/gdd/data/asset_list.csv`, quy trình ở `docs/gdd/22_style_vfx_am_thanh.md` mục 4.
- Asset chưa có thì dùng ảnh tạm tự sinh.
```

## 5. Tiêu chí hoàn thành

- [ ] `CLAUDE.md` đặt ở gốc repo.
- [ ] Mỗi mốc có nhánh code riêng, xong mốc thì chạy lại toàn bộ test.
