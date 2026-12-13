# YÊU CẦU G18 – Soát độc lập gói tài liệu game "Tán Tu: Bên Lề Thiên Đạo" (v11.11, 13/12/2026)

## Bạn là ai, làm gì

Bạn là **kiểm định viên độc lập**, đóng vai **lập trình viên chính + QA** sắp nhận gói này để làm game. Bạn không thuộc studio viết ra nó.

**Mục tiêu:** tìm mọi chỗ khiến người làm **phải dừng lại hỏi** hoặc **làm sai**. Gồm: mâu thuẫn, thiếu, mơ hồ, số không khớp, luật không đo được, rủi ro kỹ thuật, rủi ro bản quyền.

- Đừng khen. Đừng viết lại tài liệu.
- Mỗi phát hiện phải chỉ đúng **file + mục / dòng** và **đề xuất sửa 1 câu**.
- Không chắc thì ghi "⚠ cần kiểm".

## Bối cảnh ngắn

- **Game:** MMORPG tu tiên 2D pixel, mobile màn ngang, dựa trên truyện Tiên Nghịch (Bước 1).
- **Kỹ thuật:** Unity client + server C# .NET 8 + MySQL 8, chỉ online.
- **Đội:** 1 dev + 1 art. Người làm chính là AI lập trình (Claude Code) theo `GOI_LOP1/CLAUDE.md`. Khách hàng chỉ gõ 4 câu lệnh, không trả lời câu hỏi kỹ thuật.
- **Làm ngay:** lớp 1 (cấp 1–10, 3 phái, 11 map). Các lớp sau có khung.

## Biết trước (không cần báo lại)

- GDD `00`–`49` viết trước 13/12. Chỗ còn nhắc PixelLab vẽ frame, bản offline, khung 1920×1080 hay canvas UI cũ là **đã thay**, theo luật ưu tiên ở `GOI_LOP1/CLAUDE.md` §1.
  - Chỉ báo nếu **file lớp 1** (`GOI_LOP1/`, `*_lop1.md`, `nhan_vat_ghep_xuong.md`, `chia_lop.md`) còn nói ngược.
  - Hoặc nếu luật ưu tiên đó bỏ sót một loại mâu thuẫn.
- File 44 (cẩm nang người chơi) là bản cũ v10.
- Bảng của lớp 2–3 chưa có. Danh sách ở `chia_lop.md`.
- Tên làng, tên trấn có ⚠ là tên tự đặt.

## Kiểm 10 nhóm (theo thứ tự quan trọng)

1. **Làm được không hỏi:** người làm đọc `GOI_LOP1/` có bắt đầu T0 → A0 → M0 ngay được không? Chỗ nào vẫn buộc phải hỏi?
2. **Mâu thuẫn giữa các file:** ví dụ sổ quyết định nói A, GDD nói B, dữ liệu nói C. Đặc biệt các quyết định mới Q95–Q107 (kèm bên dưới) có bị file cũ nói ngược không.
3. **Tiêu chí xong** của từng mốc (NHIEM_VU, CAM_GIAC) có đo được không?
4. **Kiến trúc online, giao thức, DB:** thiếu gì để dựng M0 (đăng nhập, tạo nhân vật, 2 client thấy nhau)?
5. **Map** (`thiet_ke_map_lop1.md`): cân bằng §12 có hợp lý? Bảng thông số §14 đủ để vẽ? Gốc truyện §13 có chỗ sai truyện Tiên Nghịch không?
6. **UI/UX** (`phan_tich_ui_ux_lop1.md`, `ui_lop1.md`): thước đo có hợp với điện thoại thật? Thiếu màn nào cho lớp 1?
7. **Nhân vật ghép xương + hiệu ứng trang bị** (`nhan_vat_ghep_xuong.md`): khả thi với Unity 2D Animation và pixel art không? Rủi ro gì chưa nêu?
8. **Asset và khóa style** (`art_bible_lop1.md`): quy trình Gemini → máy chuẩn hóa → chấm có lỗ hổng nào?
9. **Bàn giao 4 lệnh** (git / zip, 2 máy, 2 tài khoản AI): có tình huống nào làm mất việc hoặc xung đột?
10. **Bản quyền:** có chỗ nào chép NSO, ảnh phim, tên / đồ của nhân vật chính (luật Q18, Q27, Q51)?

## Nếu bạn có cả gói zip `TanTu_GDD_v11_11.zip`

Kiểm thêm, đối chiếu số trong tài liệu với `data/*.csv` (ví dụ: tỉ lệ cường hóa, thẻ kiếp, quái, spawn), và đọc lướt GDD `00`–`49`.

Nếu không có zip, kiểm trên phần đính kèm dưới đây.

## CÁCH TRẢ KẾT QUẢ (bắt buộc)

1. Trả **1 file markdown** tên `G18_ket_qua_soat_v11_11.md`, gồm:
   - **Bảng phát hiện:** `# | Mức (CHẶN / NẶNG / NHẸ) | Nhóm 1–10 | File + mục | Vấn đề | Đề xuất sửa`. CHẶN = người làm không đi tiếp được; NẶNG = sẽ làm sai hoặc tốn công làm lại; NHẸ = câu chữ, trình bày.
   - **Top 5** việc studio nên sửa trước.
   - **Kết luận 1 dòng:** "Đủ để bắt đầu lớp 1" hoặc "Chưa đủ vì …".
2. Cuối câu trả lời có **1 đoạn tin nhắn soạn sẵn 3–5 dòng** để người dùng dán gửi lại studio kèm file.
3. Không chắc thì ghi ⚠, không đoán thành chắc.

---

# ĐÍNH KÈM (gộp từ gói v11.11)

## Sổ quyết định – Q95 đến Q107 (bản đủ Q01–Q107 trong zip)

| # | Thời điểm | Chốt bởi | Quyết định | Đã áp | Còn phải áp |
| --- | --- | --- | --- | --- | --- |
| Q95 | 12/12 21:15 · **(1) chi tiết ở Q99** | **Studio** (sau G11) | **Làm rõ, không đổi hướng.** (1) **7 ngày đầu:** người chơi chuẩn tới Trúc Cơ khoảng ngày 3 (Ngưng Khí 32 giờ quy đổi, file 38), nên khóa giao dịch chỉ chạm 3 ngày đầu. Đã có sẵn: Mục tiêu 7 ngày + quà đăng nhập 7 ngày (file 15), map tu luyện vé linh thạch `MAP_V01` từ Trúc Cơ, Gói Trúc Cơ (file 23). Thêm: mỗi ngày 1–7 có 1 mốc nhỏ nhìn thấy được (Trúc Cơ, tọa kỵ đầu, boss Trúc Cơ đầu, phó bản đôi đầu…), theo cách lấp H4 của Q81. (2) **Tên map:** "map VIP" Linh Ngọc của Q14 = `MAP_V02` (từ Hóa Thần). `MAP_V01` / `MAP_V03` là **map tu luyện vé linh thạch**, không phải VIP nạp. (3) Đổi Thuận / Nghịch Tu **1 lần** (đã có ở concept phần 1 và doi-chieu-g6, nay ghi vào sổ). (4) Hệ số PvP Q93 **in rõ 2 con số trên món đồ** ("Đánh quái / Đánh người ×0,5"). (5) **Phường thị ẩn danh** = chợ chính thức ẩn tên người bán, vẫn qua luật chống lừa Q47. Khác "hội kín ẩn danh" (giao dịch ngoài luật) đã loại ở Q88. (6) Mỗi thuật ngữ có **thẻ giải thích 2 dòng trong game**; trang web chỉ là bản dài (bổ sung Q71) | file 15, 23, 38; sổ · 12/12 | Bảng mốc ngày 1–7 (đợt chia lớp) |
| Q96 | 12/12 21:25 | **Studio** (sau G12; khớp ý khách hàng) | **Chốt điểm treo theo G12.** (1) **Lôi Oa** thuần phục ở **Hóa Thần**, boss mới **B513** trong lớp 2 Cổ Thần Chi Địa. Căn cứ: G12 trích ch.344 và khách hàng nhớ giống (2 nguồn khớp), thắng G7. Lôi Oa **tiến hóa ở B711** (Vấn Đỉnh) thì mở hình thái hóa lớn. Đứng trên lưng là lựa chọn của game, ghi [TỰ]. (2) **Tị Thiên Quan là quan tài** (ch.768, 831): bỏ boss B715; `phap_bao` đổi tên + chương. (3) **Chu Tước Tử:** ở ch.366, Chu Tước Tử đương nhiệm là sư tôn của Càn Phong và Liễu Mi (G9 + G12). Vương Lâm thắng Chu Tước Mộ rồi **cũng thành Chu Tước Tử**, sau nhường vị cho Chu Vũ Thái (mục lục ch.894, cây truyện §9). Số "đời 14" thuộc ai còn ⚠. B602 đổi thành tàn niệm các đời trước; danh hiệu "Chu Tước Tử" cho người thắng Chu Tước Mộ giữ nguyên, đúng truyện. (4) **Tôn Thái** mất ở La Thiên (ch.669): bỏ `FLAG_TONTHAI` → **10 tuyến Bước 2**; thêm chuỗi cảm xúc **Hóa Phàm lần 2** cuối Bước 1 (người chơi chứng kiến). (5) **Vọng Nguyệt** ch.714–715 thức tỉnh + tháo chạy, ch.789 phong ấn: B717 thành 2 pha; B716 ⚠ thứ tự chương. (6) **B407** Lý Nguyên Phong → Hóa Thần (Tuyết Vực). (7) **B304** có mặt Bát Cực Ma Quân. (8) Thêm **B103** (Ngưng Khí, tông tân thủ bị ép sáp nhập – mốc ngày đầu Q95) và **B207** (Trúc Cơ, Quyết Minh Cốc sống sót). Tổng **64 boss**. (9) **Thiên Vận 7 màu** game tự đặt: Tử, Thanh, Hồng, Bạch, Hoàng, Lục, Hắc (nguồn arc 8; Tử chắc, 6 màu còn lại ⚠). (10) Giữ ⚠: Xạ Thần Xa (Yêu Linh hay Vũ Chi Tiên Giới), chương luyện lại Cấm Phiên, B509 Cự Ma (Vũ Chi Tiên Giới hay Chu Tước), B716. (11) **Không nhận:** Tử Mẫu Đạo Khô (đồ nhân vật chính, Q27 – chỉ để lore); Cực Thức/Thôn Hồn thành chuỗi riêng (đã có ở B203 + Nghịch Tu Q22); B102, B303, B406, B501–B506, B605 giữ vì là thiết kế có chủ ý ([TỰ] / [LAI] Q73 / Q65) | `boss_v11` (64), `pet_story`, `co_buoc2` (10), `ten_rieng`, `phap_bao`, `toa_ky_v11`, LT45; phan-tich; cây gốc; cây truyện §13 · 12/12 | Chuỗi Hóa Phàm lần 2 (file 07); NPC Vân Tước Tử |
| Q97 | 12/12 21:40 | **Studio** (sau G13) | **Chốt sau atlas G13.** (1) **Cổ Thần sao, thay mốc ở Q94 (2):** sao 1 ở **Hóa Thần** (máu Cổ Thần ở lớp 2 Cổ Thần Chi Địa, khớp mục lục ch.285 + G13); sao 2 ở **Anh Biến**; sao 3 ở **Vấn Đỉnh**. Lớp 1 (Kết Đan) chỉ cho mảnh bản vẽ, chưa có chỉ số. (2) **Lôi Oa**, **Tị Thiên Quan**: giữ như Q96. G13 cùng nguồn Gemini với G12 nên không tính là nguồn độc lập; căn cứ chính vẫn là ch.344 + trí nhớ khách hàng, và ch.768, 831. (3) **Thiên Vận 7 màu:** giữ bộ màu game tự đặt (Q96), ⚠. (4) **5 địa điểm thiếu:** Quyết Minh Cốc → B207 (đã có); Tiểu trấn Hóa Phàm → cảnh của chuỗi Hóa Phàm (Q68), không thêm map; Lạc Nguyệt Thôn → cảnh của chuỗi Hóa Phàm lần 2 (Q96), dùng lại khuôn Hóa Phàm; Tuyết Vực Quốc → chỉ bối cảnh + khiêu chiến B407 + cải trang `CT_TUYETVUC`; đất Tiên Tuyển Tộc → **hoãn ⚠** (chỉ G13 nói, chưa có chương), để dành bí cảnh Vấn Đỉnh sau. (5) **4 nhân vật thiếu:** Bát Cực Ma Quân (B304), Lý Nguyên Phong (B407), Vân Tước Tử (NPC), Chu Tước Tử đương nhiệm (NPC, bị Tư Đồ Nam dọa lui ch.425) → vào cây truyện §14; không thêm boss. (6) **Phim:** game bám nguyên tác; **độ tàn khốc hình ảnh theo mức phim** (đã có: tháp đầu lâu → cờ chiến thắng). Phim đang chiếu tới tập 170/180, arc La Thiên → clip quảng bá dùng khoảnh khắc có trong game sớm: Đằng gia báo thù, Hóa Phàm / Thiên Đạo Sứ Giả. (7) **Tạo hình 10 biểu tượng phim → `tham-chieu-phim-art.md`:** chỉ lấy nguyên lý nhận diện (màu, dáng), không chép hình (Q51). Lôi Oa của game: cóc tím đen, lôi văn trên lưng | `co_toc_bo`, cây truyện §14, `tham-chieu-phim-art.md`, phan-tich mục 3 · 12/12 | Bí cảnh Tiên Tuyển Tộc (sau kiểm) |
| Q98 | 12/12 21:35 | **Studio** (sau 8 câu hỏi phim khách hàng gửi) | **Phim xác nhận thêm.** (1) **Lôi Oa:** phim tập 63, Vương Lâm ở Hóa Thần quay lại Cổ Thần Chi Địa thu Lôi Oa. Đây là nguồn thứ ba, độc lập với Gemini → **Q96 đóng ⚠**. (2) **Văn Thú cưỡi được** (phim tập 84) → thêm `MNT_VANTHU`, hình thái nhỏ/lớn như Lôi Oa, mở ở Nguyên Anh. (3) **Thiên Vận Tử hệ = trắng + tím** (poster phim, khách hàng xem) → `CT_THIENVAN`; 6 hệ khác vẫn game tự đặt. (4) **Sao Cổ Thần:** phim cho hiện 1 sao ngay sau Cổ Thần Chi Địa (tập 36–37, Kết Đan), mục lục ghi ch.285 (Hóa Thần) → **game giữ theo truyện (Q97)**. Màu sao: phim tím sẫm theo nguồn này, G13 nói vàng kim → giữ **vàng đồng** theo luật màu Q51. (5) **Phim đã sang Bước 2:** tập 147 Vấn Đỉnh đại viên mãn, tập 170 Khuy Niết, địch Huyết Thần Tử (G13 ghi arc ~750–800 là cũ) → clip quảng bá vẫn dùng đoạn Bước 1. (6) Thêm 2 lời Lôi Oa tranh sủng Văn Thú | `pet_story`, `boss_v11`, `toa_ky_v11` (21), `cai_trang_phe`, `dong_hanh_loi`; cây truyện §14; `tham-chieu-phim-art.md` · 12/12 | — |
| Q99 | 12/12 21:45 | **Studio** (sau G14) | **Tuần đầu và ngưỡng giữ chân.** (1) **Ngưỡng Q81 sửa:** chỉ số giữ chân tách 2 lớp. Mọi lượt cài: báo động khi D1 < 25%, D7 < 8%, D30 < 3% (mục tiêu ≥ 30% / ≥ 10% / ≥ 4%; mặt bằng VN 19% / 5%, RPG toàn cầu 30,5% / 9,85% / 3,48% theo G14). Người đã qua D7: giữ ngưỡng mô phỏng cũ. Ngưỡng D30 35–50% của Q81 chỉ đúng cho nhóm đã ở lại, không phải mọi lượt cài – lỗi diễn đạt của studio. Thêm chỉ số 11 (tổ đội ngày 1 ≥ 60%) và 12 (vào gia tộc trước ngày 7 ≥ 40%). (2) **Lịch mở D1–D7** (file 07 §3b.2–3b.3), vẫn mở theo cấp cố định như NSO: kỳ ngộ 3 phút đầu (ngọc bội, tàn hồn 1); kênh Tông từ ngày 1; tọa kỵ + phó bản ghép đội 10 phút ở Ngưng Khí 5 (ngày 1); phi kiếm màu ngày 2 (quà đăng nhập); xin vào gia tộc ngày 2; Trúc Cơ + chợ bán + Thuận/Nghịch ngày 3; **PK từ Trúc Cơ 3** (thay Trúc Cơ 1) ngày 4; **lập gia tộc từ Trúc Cơ 5** (thay Kết Đan 1) ngày 5; boss thế giới cuối tuần + đấu giá gia tộc ngày 6–7. (3) Lý do kéo gia tộc sớm: ngày 2 server mới chưa ai Kết Đan, nên nếu giữ Kết Đan thì tuần đầu không có gia tộc nào – G14 không thấy điểm này. Ngày 1–2 dùng **kênh Tông** làm chỗ kết nối. (4) **Bác:** mở chợ bán ngay ngày 1 (giữ Q56), bùa trước Nguyên Anh (Q14 của khách hàng). (5) Lớp 1 MVP phải có đủ **10 điểm chạm tuần đầu** (G14 việc 3) | file 07 §3b, 09, 02, 14, 15; `mo-phong-ban-2` §3; `server_config.gia_toc_v11`, `pk_v11`; `shop` (Gia Tộc Lệnh) · 12/12 | Phễu tân thủ đo ở bản test |
| Q100 | 13/12 08:10 · **offline, 9 map thay bởi Q101** | **Studio** | **Chia 5 lớp làm** (không cắt tính năng; `chia-lop.md`, `lop_asset.csv`, `lop_noi_dung.csv`, tool `gen_chia_lop.py`). **Lớp 1** bản test đầu **offline**: cấp 1–10, 3 phái, 9 map, 10 quái, 3 boss, 18 kỹ năng, 24 nhiệm vụ, 568 asset. **Lớp 2** bản nội bộ có máy chủ: thêm 2 phái, tới hết Kết Đan, toàn bộ xã hội và kinh tế tuần đầu. **Lớp 3:** Nguyên Anh + Hóa Thần. **Lớp 4:** Anh Biến + Vấn Đỉnh. **Lớp 5:** cờ Bước 2. **Phát hiện:** bản test đầu chạy offline (file 17 §2c), nên lịch D1–D7 và 10 điểm chạm của Q99 chỉ áp đủ từ lớp 2; lớp 1 có 5 điểm chạm chơi một mình và đo cảm giác chơi + phễu tân thủ, không đo D7 | `chia-lop.md`, data `lop_*`, file 17 §2d · 13/12 | Khách hàng xác nhận 3 phái đang có |
| Q101 | 13/12 08:20 | **Khách hàng** (8:05) → **Studio** chốt chi tiết | (1) **Lớp 1 chạy online ngay từ đầu.** Chỉ có 1 đường: client Unity ↔ socket ↔ server .NET (`Game.Server` chạy như tiến trình riêng) ↔ **MySQL 8**. Test bằng server trên máy khách hàng hoặc mạng LAN (localhost / IP nội bộ). **Bỏ hẳn nhánh offline / InMemory** cho game; InMemory chỉ để chạy unit test. Lý do: kinh nghiệm cũ hai nhánh offline / online làm Claude Code hỏi mãi. Lớp 1 thêm phần có người khác mà rẻ: đăng nhập, chat (Thế giới, Tông, Đội), tổ đội + Linh Huyệt ghép đội, boss tân thủ B102 đông người → lớp 1 có **8/10 điểm chạm** (thiếu chợ, gia tộc, PK – vẫn ở lớp 2). (2) **3 phái lớp 1 chốt: Kim (Thiên Phong Kiếm Tông), Hỏa (Xích Viêm Môn), Thủy (Huyền Băng Cung).** (3) **Tên hiển thị dùng tên gốc theo truyện** trong giai đoạn làm và test nội bộ; đổi sang bộ tên A ở đợt phát hành bằng cách thay cột chữ, **không đổi ID**. Mọi bảng có khóa chính `*_id`, mọi tham chiếu là khóa ngoại (`sql/schema.sql`). Thay Q07 ở phần "bộ B cho test kín": bộ B thôi dùng. (4) **Luật tự quyết cho Claude Code** (`GOI_LOP1/CLAUDE.md`): không hỏi khách hàng về thiết kế, data, code. Thiếu thông tin thì tra theo thứ tự sổ quyết định → GDD → data → luật mặc định ghi sẵn; vẫn thiếu thì chọn phương án đơn giản nhất, ghi `docs/TU_QUYET.md` rồi làm tiếp. Chỉ dừng hỏi khi cần thứ chỉ khách hàng có (tài khoản, máy chủ, tiền, giấy phép). (5) **Dùng lại code cũ:** theo file 28 §1b. Phần đội tự viết (map nhiều tầng cao, mẫu nhân vật, quy định style, bản HTML phái Kiếm) → dùng lại sau khi soát. Code / ảnh / SQL của NSO → không chép, chỉ đọc để cảm cảm giác chơi. (6) **Trải nghiệm là ưu tiên số 1 của lớp 1:** combat đã tay, VFX, UI, icon, cốt truyện mở đầu – có checklist đo được trong gói bàn giao | `chia-lop.md`, file 17 §2d, 21 §1, 28 §1b–§2; `sql/` (142 bảng tĩnh + 13 bảng người chơi, nạp thử 0 lỗi khóa); `GOI_LOP1/`; `CLAUDE.md` thay mới; `thiet_ke_map_lop1.md`; `ui_lop1.md` + Design; `art_bible_lop1.md` · 13/12 | Khách hàng gửi ảnh mẫu style + G15 cho Gemini |
| Q102 | 13/12 09:10 | **Khách hàng** (8:33, 8:50) → **Studio** | (1) **UI/UX làm theo quy trình studio, không theo UI cũ.** Canvas UI cũ là bản dựng tạm từ NSO: không dùng làm tham chiếu. Bản phân tích `phan_tich_ui_ux_lop1.md` gồm: bối cảnh, quy ước dòng game, thước đo (nút chính ≥ 84 px ≈ 8,5 mm, nút đánh ≥ 120, vùng ngón cái, vùng an toàn), chấm 3 bản cũ (đều trượt), rồi chốt **HUD v3**: 4 ô chiêu vòng cung quanh nút Đánh, khung mục tiêu, thanh tu vi có %. Bản v2 08:45 bỏ. (2) **Dự án mới sạch hoàn toàn.** Khách hàng chỉ dùng **4 câu lệnh**: Gửi bàn giao tiến độ / Nhận bàn giao tiến độ / Cập nhật tài liệu / Cập nhật asset (`GOI_LOP1/lenh/`, `tools/ban_giao.py`, CLAUDE.md §8). (3) **Không bắt khách hàng chọn hay duyệt bất cứ gì**: đã soát và sửa file 02, 17, 21, 26, 28, 32, 33, art bible. Đợt 0 asset do studio chấm C1–C12. Lỗi mất kết nối giữa kiếp theo luật v6 (file 33). Chỉ dừng khi cần tài khoản, tiền, giấy phép, cài phần mềm | `phan_tich_ui_ux_lop1.md`, `ui_lop1.md` §6–7, file 11 §2, `GOI_LOP1/` (CLAUDE §1, §7, §8; lenh/; MAU_TIEN_DO; README), `BAT_DAU_O_DAY.md`, Design HUD v3 · 13/12 | Studio làm lại 3 màn chọn phái, độ kiếp, cường hóa theo cùng quy trình |
| Q103 | 13/12 09:20 | **Khách hàng** (9:01, 9:06) → **Studio** | (1) **Bàn giao bằng git** (khách hàng có 2 máy, 2 tài khoản Claude Pro, 1 Gemini Pro): "Gửi bàn giao" = commit + push, "Nhận bàn giao" = pull; zip chỉ dự phòng; `.gitignore` / `.gitattributes` (LFS) mẫu ở `GOI_LOP1/khung/`. (2) **Map phải có gốc truyện / phim và cân bằng tính được.** Bãi quái cũ dùng chung 1 bộ tọa độ mẫu, đã sửa theo sơ đồ. Thêm `map_duong.csv` (đường chính) và `tools/v11/can_bang_map_lop1.py` (5 luật C1–C5, mô phỏng tranh quái). Chuẩn bãi lớp 1: 16 quái, hồi 6 giây. Kết quả 0 lỗi. Gốc truyện đã xác minh: Hằng Nhạc (đỉnh núi, bậc đá, chính viện, 5 phó viện, tạp vụ xứ, đại điện, chuông), hang phong nhãn trên vách. Phần còn lại chờ G17; map dựng khối xám tới lúc đó. (3) **Khóa style bằng máy** (`tools/khoa_style.py`): ép lưới pixel, nền, 40 màu, viền, kích thước; mẫu chuẩn đợt 0 ở `ref/mau_chuan/`; Gemini làm mọi đợt trong 1 cuộc trò chuyện. Sprite có chuyển động: Gemini không làm được đồng nhất → Claude Code gọi PixelLab qua MCP (khách hàng đã có), tham chiếu mẫu chuẩn | `thiet_ke_map_lop1.md` §11–13, `data/spawn.csv`, `data/map_duong.csv`, `art_bible_lop1.md` §2b, `GOI_LOP1/lenh/` (gửi/nhận/asset), CLAUDE §7–8, NHIEM_VU M4, `tools/khoa_style.py`, `tools/ban_giao.py` · 13/12 | Kết quả G17 → đổi tên map theo truyện, sửa sơ đồ |
| Q104 | 13/12 10:30 · **(1) PixelLab thay bởi Q105** | **Gemini G15** (đợt 0, không có công cụ tạo ảnh) → **Studio** | (1) **Ảnh pixel vào game do Claude Code tự làm bằng PixelLab MCP**: nhân vật, quái, NPC, tileset, vật thể map, icon, khung UI. Một công cụ duy nhất để giữ một kiểu. Gemini chỉ làm key art, ảnh bìa (không bắt buộc). G15 thôi dùng cho ảnh game. Thêm bước **A0** (song song M1) trong NHIEM_VU. (2) Gemini chỉ ra đúng: **màu UI `#2E3A36` + 4 màu nút không nằm trong bảng 40 màu** → chốt **bảng UI 45 màu** (40 + 5, file 22 §1.3); `khoa_style.py` ép ảnh `UI_` về 45 màu. (3) Gemini chỉ ra đúng: **đợt 0 phải là áo phái T1**; T0 là áo chung `CHR_ALL_*_T0`. Đã sửa art bible §6. (4) `khoa_style.py` sửa lỗi dò lưới nhầm với hình đơn giản; thêm chèn nền khung PixelLab nhỏ hơn, đo chiều cao nhân vật 60–68 px; thêm bài kiểm `tools/test_khoa_style.py` (7/7) | 22 §1.3, `art_bible_lop1.md` §5–6, CLAUDE §7, NHIEM_VU A0, `ui_lop1.md`, `tools/khoa_style.py`, `tools/test_khoa_style.py` · 13/12 | Thiếu API token PixelLab trên máy làm → Claude Code báo 1 dòng |
| Q105 | 13/12 10:55 | **Khách hàng** (10:35 ảnh đợt 0; 10:40: thử PixelLab, hoạt ảnh không đồng nhất, đơ, sửa tốn thời gian; muốn đồ có hiệu ứng như NSO) → **Studio** | (1) **Nhân vật, quái, NPC, tọa kỵ đổi sang ghép xương** (`nhan_vat_ghep_xuong.md`): 1 bộ xương + 8 hoạt ảnh làm một lần; mỗi bộ áo / quái chỉ là 1 tờ 16 bộ phận tĩnh do Gemini vẽ theo khuôn; đổi đồ = Sprite Swap. Pixel Perfect Camera bật Upscale Render Texture. Có phương án dự phòng ghép bộ phận theo frame kiểu NSO nếu pixel trôi. Bỏ PixelLab cho hoạt ảnh; thay Q104 phần công cụ. (2) **Hiệu ứng ngoại hình theo trang bị** gắn ổ xương (tay, lưng, chân, thân, đầu, vũ khí): `data/hieu_ung_ngoai_hinh.csv` (9 dòng, lớp 1 làm 3). (3) **Đợt 0 Gemini:** phong cách đạt → `mau_chuan/`; khung UI + 2 icon dùng thật; nhân vật, quái quá cỡ (cao 94–101, chuẩn 60–68), Hỏa nhìn thẳng; 3 icon trượt màu; map chỉ tham khảo. Không dùng tự chấm của AI (`doi_chieu_g15_dot0.md`). (4) `khoa_style.py` dò được tỉ lệ phóng lẻ (13; 17,2…) của ảnh Gemini; bài kiểm 9/9 | `nhan_vat_ghep_xuong.md`, `doi_chieu_g15_dot0.md`, `mau_chuan/`, `data/hieu_ung_ngoai_hinh.csv`, `asset_list` (cột frame 418 dòng), `art_spec`, file 40, art bible §2b, §5, §6, CLAUDE §7, NHIEM_VU A0 · 13/12 | A0: video 3 nhân vật chạy + chém; Gemini vẽ thử tờ bộ phận Kim T1 |
| Q106 | 13/12 11:20 | **Gemini G17** (địa hình truyện ch.1–117 + phim tập 1–24) → **Studio** | Chốt tên và địa hình 11 map lớp 1 theo tiến trình truyện: `MAP_001` Vương Gia Thôn, `MAP_101` Ngoại Ô Vương Gia, `MAP_002` **Hằng Nhạc Trấn** (thi tuyển chân núi ch.2–4; bỏ đề xuất Thiên Thủy vì sai thứ tự ch.73), `MAP_102` Hằng Nhạc Hậu Sơn (+ hang Phong Nhãn làm bí mật, không có Thiên Nghịch Châu), `MAP_201` **Quyết Minh Cốc** (khe nứt → lớp 2 Vực Ngoại). Giữ tên Mê Vụ Lâm, Hắc Phong Cốc, Linh Huyệt, 3 tông (Q20). B103 = đệ tử Huyền Đạo Tông. Thêm **6 màu môi trường** (file 22 §1.2) cho tileset, kiến trúc, vật thể. Thêm 31 `OBJ_*` + 6 `BLD_*` (lầu chuông, Tạp Vụ Xứ) + `map_thong_so_lop1.csv`. Không dùng mốc phút:giây phim do Gemini ước | `doi_chieu_g17.md`, `thiet_ke_map_lop1.md` §2–10, §13–14, `map_brief`, `map.csv` (_ten), `boss_v11` B103, `asset_list`, `lop_asset`, 22 §1.2, `khoa_style.py` (bảng môi trường), 33 tệp đổi tên · 13/12 | Claude Code dựng map theo §14 ở M4 |
| Q107 | 13/12 17:30 | **Khách hàng** (17:04: kiểm đủ chưa, xuất cho bên thứ 3) → **Studio** | Soát đủ gói trước khi gửi bên thứ 3. (1) **3 màn chọn phái, độ kiếp, cường hóa làm lại** theo luật màn chức năng (`phan_tich_ui_ux_lop1.md` §9: chữ ≥ 16 px, nút chính ≥ 72 px dưới phải); sửa mô tả phái Hỏa / Thủy sai dữ liệu; mockup + ảnh trong `ui_mockup/`. (2) **Tham chiếu dữ liệu sai tên** sửa: `activity.csv`, `drop_pool` / `drop_map`, `quest_objective`, `text.csv`, `item_use` → `drop_pool` cho rương. (3) **Thêm** `data/error_code.csv` (31 mã, M0 cần) và `palette_master.png` (40 + 5 + 6). (4) **Bảng chưa có, chưa cần ở lớp 1** ghi rõ ở `chia_lop.md` (gia tộc, nghề phụ, sự kiện mùa; `tu_cam.txt` Claude Code lập ở M6). (5) **Còn sót bản offline:** 00 §kiến trúc, 17 M0, 14 sửa. File 44 (cẩm nang) ghi chưa cập nhật v11. `chia_lop.md` bỏ ghi "lớp 1 offline" còn sót (Q101), 9 → 11 map; `ui_lop1.md` + file 11 thống nhất khung 1280×720 / vùng an toàn 44–20 px, bỏ câu lấy canvas cũ làm nguồn (Q102). Artifact web "Cẩm nang Nghịch Thiên" là bản cũ, không gửi kiểm. (6) Thêm `nguon/` (G15, G17) và `GOI_LOP1/DANH_MUC_GOI.md`. (7) **Luật ưu tiên file lớp 1** (CLAUDE §1): GDD 00–49 cũ còn nhắc PixelLab vẽ frame, offline, khung 1920, canvas cũ → coi là đã thay theo Q101/Q102/Q105/Q107. Đã sửa trực tiếp `art_bible` (bỏ dòng PixelLab hoạt ảnh), file 22 §4, file 40, README | `phan_tich_ui_ux_lop1.md` §9, `ui_lop1.md`, `ui_mockup/`, `chia_lop.md`, 00, 04, 06, 07, 08, 14, 17, 21, 22, 25, 44, `TU_QUYET_MAC_DINH`, 11, `data/error_code.csv`, `palette_master.png`, `nguon/` · 13/12 | Gửi bên thứ 3 kiểm (G18) |


---

## FILE: `GOI_LOP1/DANH_MUC_GOI.md`

# Danh mục gói tài liệu Tán Tu – v11.11 (13/12/2026)

> Bản gửi kiểm độc lập. Gói có 90 file thiết kế (.md), 150 file dữ liệu (≈ 15.400 dòng CSV), 34 công cụ kiểm / sinh / mô phỏng, SQL, mockup UI, mẫu phong cách.
> **Phạm vi làm ngay: lớp 1** (cấp 1–10, Ngưng Khí → Trúc Cơ, 3 phái, 11 map, online qua server). Lớp 2–5 có thiết kế khung + dữ liệu, chưa làm.

## 1. Đọc gì trước (theo thứ tự)

| # | File | Nội dung |
| --- | --- | --- |
| 1 | `BAT_DAU_O_DAY.md`, `GOI_LOP1/README.md` | Cách dùng gói, 4 câu lệnh của khách hàng |
| 2 | `GOI_LOP1/CLAUDE.md` | Luật cho AI lập trình: tự quyết, kiến trúc online, dữ liệu, bản quyền, asset, bàn giao git |
| 3 | `chia_lop.md` | 5 lớp sản phẩm, lớp 1 gồm gì, bảng dữ liệu chưa có theo lớp |
| 4 | `GOI_LOP1/NHIEM_VU_LOP1.md`, `CAM_GIAC_LOP1.md`, `TU_QUYET_MAC_DINH.md` | Thứ tự làm T0, A0, M0–M7 + tiêu chí xong; checklist trải nghiệm; mặc định khi thiếu thông tin |
| 5 | `thiet_ke_map_lop1.md` | 11 map: sơ đồ, gốc truyện / phim, cân bằng (§12), bảng thông số vẽ (§14) |
| 6 | `phan_tich_ui_ux_lop1.md` → `ui_lop1.md` → `ui_mockup/` | UI: quy trình, thước đo, HUD v3, 3 màn chức năng v2, thông báo |
| 7 | `art_bible_lop1.md`, `nhan_vat_ghep_xuong.md`, `mau_chuan/`, `palette_master.png` | Phong cách, khóa style bằng máy, nhân vật ghép xương + hiệu ứng trang bị |
| 8 | `so_quyet_dinh.md` | Q01–Q107: mọi quyết định và lý do |
| 9 | `00`–`49_*.md` | GDD đầy đủ từng hệ thống (cả lớp 2–5) |

## 2. Dữ liệu và công cụ

| Nhóm | File | Kiểm bằng |
| --- | --- | --- |
| Dữ liệu trò chơi | `data/*.csv`, `_schema.json`, `server_config.json` | `tools/validate_data.py data`; `tools/v11/validate_v11.py`; `tools/kiem_cheo_auto.py` (50 khẳng định) |
| SQL | `sql/schema.sql` (146 bảng), `player_schema.sql` (13 bảng), `khoa.json` | `tools/gen_sql.py`, `tools/load_sql.py` |
| Cân bằng | `tools/sim/*` (mô phỏng chiến đấu, kinh tế, kiếp), `tools/v11/can_bang_map_lop1.py` (map) | `parity_playtest.js` 15/15; cân bằng map mã thoát 0 |
| Asset | `asset_list.csv`, `lop_asset.csv`, `art_spec.csv`, `map_thong_so_lop1.csv`, `hieu_ung_ngoai_hinh.csv` | `tools/khoa_style.py` + `tools/test_khoa_style.py` 10/10 |
| Bàn giao | `tools/ban_giao.py`, `GOI_LOP1/lenh/*.md`, `GOI_LOP1/khung/` | Chạy thử đủ 4 lệnh |

## 3. Trạng thái kiểm lúc đóng gói

- `validate_data`: **0 lỗi**, 16 cảnh báo (cảnh báo là ghi chú thiết kế, không chặn).
- `validate_v11`: 0 lỗi.
- `kiem_cheo_auto`: 50/50.
- `parity_playtest`: 15/15.
- `can_bang_map_lop1`: 0 bãi trượt, 0 lỗi vị trí.
- `test_khoa_style`: 10/10.
- SQL sinh: 146 bảng.
- Tham chiếu file trong tài liệu: đã soát. Còn lại chỉ là (a) file Claude Code tạo khi làm, như `docs/TIEN_DO.md`, `tools/cat_bo_phan.py`, khuôn nhân vật; (b) tài liệu trong Project claude.ai (`claude/…`, `nguon/…`), có bản tương ứng trong gói, tên dùng `_` thay `-`; (c) bảng của lớp 2–3 ghi ở `chia_lop.md`.

## 4. Biết trước, không chặn lớp 1

| Mục | Vì sao chưa | Khi nào |
| --- | --- | --- |
| Khuôn bộ phận nhân vật, bộ xương, `cat_bo_phan.py` | Claude Code dựng ở bước A0 | Tuần đầu làm |
| Tờ bộ phận nhân vật / quái do Gemini vẽ | Cần khuôn A0 trước | Sau A0 |
| Bảng gia tộc, nghề phụ, sự kiện mùa | Thuộc lớp 2–3 | Trước khi mở lớp đó |
| Cẩm nang người chơi (file 44, web) | Bản v10 cũ tên Nghịch Thiên | Lớp 4, trước phát hành |
| Tên làng, tên trấn | Truyện không đặt tên ⇒ tên tự đặt ⚠ | Đổi chữ được bất cứ lúc nào, ID giữ |
| Kích thước nút UI | Mới tính trên giấy | Thử 5 người trên điện thoại ở M5 |



---

## FILE: `GOI_LOP1/README.md`

# GÓI BÀN GIAO LỚP 1 – Tán Tu: Bên Lề Thiên Đạo (13/12/2026, v11.11)

> Gói này đủ để Claude Code tự làm lớp 1 **từ một dự án mới, sạch**, không hỏi khách hàng.

## Khách hàng chỉ làm 4 việc

| Việc | Khách hàng làm | Rồi gõ trong Claude Code |
| --- | --- | --- |
| Bắt đầu / có tài liệu mới | Chép `TanTu_GDD_*.zip` vào thư mục dự án (lần đầu: thư mục trống) | **Cập nhật tài liệu** |
| Có ảnh Gemini vẽ theo yêu cầu Claude Code (file `docs/yeu_cau_gemini_*.md`) | Chép zip ảnh vào thư mục `ref/` | **Cập nhật asset** |
| Đổi máy / đổi tài khoản Claude | – | **Gửi bàn giao tiến độ** (Claude Code đẩy lên git) |
| Ở máy / tài khoản kia | Máy mới: mở thư mục trống, đưa link repo | **Nhận bàn giao tiến độ** |

Chi tiết từng lệnh: `GOI_LOP1/lenh/*.md` (được chép thành `.claude/commands/`). Công cụ: `tools/ban_giao.py`.

## Claude Code đọc theo thứ tự

1. `GOI_LOP1/CLAUDE.md` → chép ra gốc dự án làm `CLAUDE.md`. Gồm luật tự quyết, kiến trúc online, dữ liệu, bản quyền, 4 lệnh, cấu trúc thư mục.
2. `chia_lop.md`: lớp 1 gồm gì.
3. `GOI_LOP1/NHIEM_VU_LOP1.md`: thứ tự T0 → M7, tiêu chí xong.
4. `GOI_LOP1/CAM_GIAC_LOP1.md`: checklist trải nghiệm bắt buộc.
5. `GOI_LOP1/TU_QUYET_MAC_DINH.md`: thiếu thông tin thì chọn gì.
6. Thiết kế lớp 1:
   - `thiet_ke_map_lop1.md`;
   - `phan_tich_ui_ux_lop1.md` → `ui_lop1.md` (+ mockup Design "Tán Tu – UI lớp 1": https://claude.ai/artifact/RSe46ehih5SrYZhSjhQwLq);
   - `art_bible_lop1.md`, `nhan_vat_ghep_xuong.md`, `mau_chuan/`.
7. `sql/`:
   - `schema.sql`: 146 bảng tĩnh, 101 khóa ngoại;
   - `player_schema.sql`: 13 bảng người chơi;
   - `khoa.json`: thứ tự nạp.
8. `so_quyet_dinh.md`: khi cần biết vì sao (Q01–Q107).

## Dự án cũ

Không mở hay sửa trong thư mục dự án mới. Bước T0 chỉ đọc dự án cũ để phân loại.
- Phần đội tự viết: chép sang.
- Phần của NSO hoặc chưa rõ nguồn: bỏ. Gồm cả canvas UI cũ, vì UI cũ dựng tạm từ NSO, **không dùng làm tham chiếu**.

## Kiểm dữ liệu (chạy lúc đóng gói)

- `validate_data`: 0 lỗi.
- `validate_v11`: 0 lỗi.
- `kiem_cheo_auto`: 50/50.
- Nạp thử SQL: 0 lỗi khóa.
- `parity_playtest`: 15/15.
- `ban_giao.py`: chạy thử đủ 4 lệnh.
- `can_bang_map_lop1.py`: 0 bãi trượt, 0 lỗi vị trí.
- `test_khoa_style.py`: 10/10.

## Không có trong lớp 1

Chợ, gia tộc, PK, nạp, map Kết Đan trở lên: lớp 2–4 theo `chia_lop.md`.



---

## FILE: `GOI_LOP1/CLAUDE.md`

# CLAUDE.md – Tán Tu: Bên Lề Thiên Đạo · lớp 1 (bản 13/12/2026, thay CLAUDE.md cũ)

Game MMORPG tu tiên 2D pixel, màn ngang, mobile. Unity (client) + .NET (server) + MySQL 8.
Thiết kế: `docs/gdd/`. Gói việc lớp 1: `docs/gdd/GOI_LOP1/`.

## 1. LUẬT TỰ QUYẾT – không hỏi khách hàng (Q101, quan trọng nhất)

Khách hàng **không trả lời câu hỏi kỹ thuật, data hay thiết kế**. Hỏi là dừng việc. Khi thiếu thông tin, làm theo đúng thứ tự:

1. Tra `docs/gdd/so_quyet_dinh.md` (quyết định mới nhất thắng).
2. Tra file GDD hệ thống liên quan + `GOI_LOP1/`.
3. Tra `docs/gdd/data/*.csv` (số liệu) và `sql/khoa.json` (khóa).
4. Tra bảng **mặc định** ở `GOI_LOP1/TU_QUYET_MAC_DINH.md`.
5. Vẫn thiếu: chọn phương án **đơn giản nhất chạy được, dễ sửa sau**. Ghi 1 dòng vào `docs/TU_QUYET.md` (ngày, việc, chọn gì, vì sao, file liên quan) rồi **làm tiếp**.

**Chỉ được dừng hỏi** khi cần thứ chỉ khách hàng có: tài khoản, mật khẩu, tiền, giấy phép, cài phần mềm lên máy. Không bao giờ bắt khách hàng chọn phương án, duyệt thiết kế, duyệt ảnh hay trả lời câu hỏi kỹ thuật (Q102).

Thiết kế và code cũ lệch nhau: **theo GDD**, ghi `TU_QUYET.md`, không hỏi.

**File cũ nói khác file lớp 1:** file lớp 1 thắng. File lớp 1 gồm `GOI_LOP1/`, `*_lop1.md`, `nhan_vat_ghep_xuong.md`, `chia_lop.md`. File cũ là GDD `00`–`49`, viết trước 13/12. Các chỗ đã biết trong file cũ, coi là **đã thay**, không làm theo:
- PixelLab vẽ frame / hoạt ảnh → ghép xương + Gemini vẽ ảnh tĩnh (Q105).
- Bản test offline, lưu máy → chỉ online (Q101).
- Khung UI 1920×1080, vùng an toàn 88 px, bố cục HUD file 11 §2, canvas UI cũ → khung 1280×720, HUD v3, luật §9 (Q102, Q107).
- Tên map Thạch Khê, Thanh Vân → Vương Gia, Hằng Nhạc (Q106).

## 2. Kiến trúc – chỉ một đường online

- `Game.Shared` (C# thuần): kiểu dữ liệu, gói tin, công thức.
- `Game.Server` (.NET 8 console, C# thuần): mọi luật, số ngẫu nhiên, AI, lưu trữ. Chạy tiến trình riêng: `dotnet run` trên máy hoặc LAN.
- `Game.Client` (Unity): gửi lệnh, vẽ, âm thanh. **Không quyết định kết quả.**
- Kết nối: **socket TCP** theo `docs/gdd/27_giao_thuc.md`.
  - Không làm bản offline.
  - Transport InMemory chỉ dùng trong unit test.
- DB: **MySQL 8**, database `tantu`.
  - Dữ liệu tĩnh: `sql/schema.sql` + `tools/load_sql.py`.
  - Dữ liệu người chơi: `sql/player_schema.sql`.

## 3. Dữ liệu sạch

- CSV trong `docs/gdd/data/` là nguồn sự thật.
- Sửa CSV xong chạy theo thứ tự:
  1. `python3 tools/validate_data.py data` – phải 0 lỗi.
  2. `python3 tools/gen_sql.py`.
  3. `python3 tools/load_sql.py`.
- **ID không bao giờ đổi.** Tên hiển thị lấy từ cột tên (hiện dùng **tên gốc theo truyện**; đợt phát hành chỉ thay cột chữ – Q101).
- Không hard-code số có trong CSV. Tỉ lệ lưu số nguyên 1/100% (25% = 2500). Tu vi, tiền dùng int64.
- Kỹ năng, buff, thẻ kiếp là danh sách `effect_id`: viết **một bộ xử lý cho mỗi `effect.loai`**, không viết code riêng từng kỹ năng.

## 4. Trải nghiệm là ưu tiên số 1 (Q101)

Người chơi chấm game bằng **cảm giác tay, hình, UI, cốt truyện**, không phải code.

- **Mỗi mốc** phải qua checklist `GOI_LOP1/CAM_GIAC_LOP1.md` trước khi đánh dấu xong.
- **Map** theo `thiet_ke_map_lop1.md` (luật M1–M9).
- **UI** theo `ui_lop1.md` + mockup Design "Tán Tu – UI lớp 1".
- **Hình** theo `art_bible_lop1.md`.

## 5. Bản quyền (bắt buộc)

- Code, ảnh, âm thanh, SQL, tên đồ của NSO: **không chép, không dịch, không chuyển**. Chỉ đọc để hiểu cảm giác chơi (file 28 §1b).
- Phần đội tự viết trong dự án cũ được dùng lại sau khi soát (`GOI_LOP1/NHIEM_VU_LOP1.md`, bước T0).
- Không dùng ảnh phim; tham chiếu phim chỉ là nguyên lý (`tham_chieu_phim_art.md`).

## 6. Làm xong một việc

1. Test đơn vị cho công thức. Test chấp nhận theo `NHIEM_VU_LOP1.md`.
2. Chạy server + 2 client trên một máy, thử đúng việc vừa làm.
3. Chụp ảnh / quay 10–20 giây gửi kèm báo cáo.
4. Ghi `docs/CHANGELOG.md`. Mỗi bước một commit, game luôn mở và chơi được.

## 7. Asset

- Chuẩn hình: `art_bible_lop1.md` + bảng chấm C1–C12. Ảnh Gemini / PixelLab đạt bảng chấm thì dùng; không cần khách hàng duyệt.
- Import Unity: Point filter, không nén, **Pixels Per Unit = 64** (1 ô map 64 px = 1 unit), pivot nhân vật / quái ở giữa chân, sheet cắt theo cột `frame` của `asset_list.csv`.
- Sprite nhìn sang phải, vũ khí có điểm neo `#FF00FF`.
- **Nhân vật, quái, NPC, tọa kỵ ghép xương** (Q105, `docs/gdd/nhan_vat_ghep_xuong.md`):
  - Claude Code dựng bộ xương + 8 hoạt ảnh một lần, cùng khuôn bộ phận và ổ gắn hiệu ứng.
  - Mỗi bộ áo / con quái chỉ là 1 tờ bộ phận tĩnh do Gemini vẽ.
  - Không vẽ frame, không dùng PixelLab cho hoạt ảnh.
- **Cần ảnh:** Claude Code viết file yêu cầu `docs/yeu_cau_gemini/<mã>.md` (đủ khuôn, cỡ, màu, mẫu phong cách ở `docs/gdd/mau_chuan/`) và báo khách hàng 1 dòng: "Gửi file X cho Gemini kèm ảnh khuôn Y". Kết quả về qua lệnh "Cập nhật asset".
- Ảnh nào cũng chạy `python tools/khoa_style.py` trước khi vào game.
- `docs/gdd/mau_chuan/ui_kit_dot0.png`, `ICO_WPN_KIM_T0.png`, `ICO_MNT_001.png` **dùng thật**. Khung UI cắt 9 mảnh từ ảnh này.
- Chưa có ảnh thì dùng ảnh tạm **đúng kích thước**, tên đúng `asset_id`, để thay sau không sửa code.

## 8. Bốn câu lệnh của khách hàng (Q102)

Khách hàng chỉ gõ một trong 4 câu dưới (hoặc lệnh `/` tương ứng trong `.claude/commands/`). Gặp câu này thì làm đúng file lệnh, **không hỏi lại**.

| Khách hàng gõ | Lệnh | Khách hàng đã làm trước |
| --- | --- | --- |
| Gửi bàn giao tiến độ | `/gui-ban-giao` | – (Claude Code commit + push git) |
| Nhận bàn giao tiến độ | `/nhan-ban-giao` | Máy đã có repo: không làm gì. Máy mới: đưa link repo |
| Cập nhật tài liệu | `/cap-nhat-tai-lieu` | Chép `TanTu_GDD_*.zip` vào thư mục dự án |
| Cập nhật asset | `/cap-nhat-asset` | Chép zip ảnh (Gemini / PixelLab) vào `ref/` |

Câu khác của khách hàng (nhận xét, "chơi thấy chán", "nút khó bấm"…) là **phản hồi người chơi**: ghi vào `docs/PHAN_HOI.md`, tự phân tích và sửa nếu nằm trong tài liệu; nếu cần đổi thiết kế lớn thì ghi lại để studio xử lý ở bản tài liệu sau, rồi làm tiếp. Không hỏi lại.

**Git là cách bàn giao chính** (khách hàng có 2 máy, 2 tài khoản Claude, dùng được git). Lần đầu tạo dự án:
- Chép `docs/gdd/GOI_LOP1/khung/gitignore.txt` thành `.gitignore`, `gitattributes.txt` thành `.gitattributes`.
- Chạy `git init`, `git lfs install`, commit đầu.
- Khách hàng đưa link repo GitHub riêng tư thì `git remote add origin <link>` và `git push -u origin main`.

Zip trong `tools/ban_giao.py` chỉ là đường dự phòng.

**Đổi tài khoản Claude giữa chừng** (hết lượt dùng):
1. Tài khoản cũ: "Gửi bàn giao tiến độ".
2. Tài khoản mới, cùng máy hoặc máy khác: "Nhận bàn giao tiến độ".

Mọi trạng thái nằm trong repo (TIEN_DO, TU_QUYET, NHAT_KY), không nằm trong trí nhớ của phiên.

### Cấu trúc thư mục dự án

```
TanTu/                  ← thư mục dự án mới, sạch
  CLAUDE.md             ← chép từ docs/gdd/GOI_LOP1/CLAUDE.md
  .claude/commands/     ← 4 lệnh, chép từ docs/gdd/GOI_LOP1/lenh/
  docs/gdd/             ← bộ tài liệu (thay nguyên khối mỗi lần cập nhật)
  docs/TIEN_DO.md  docs/TU_QUYET.md  docs/NHAT_KY.md  docs/ASSET_BAO_CAO.md  docs/PHAN_HOI.md
  tools/                ← công cụ (ban_giao.py, validate_data.py, gen_sql.py, load_sql.py…)
  sql/                  ← schema sinh từ CSV + dump dữ liệu test
  server/               ← Game.Shared, Game.Server (.NET 8)
  client/               ← project Unity (Game.Client)
  ref/                  ← khách hàng bỏ zip ảnh vào đây; ảnh đã giải nén ở ref/asset/<đợt>/
  _nhan/ _gui/ _cu/     ← zip nhận, zip gửi, bản sao lưu (không nằm trong gói bàn giao)
```



---

## FILE: `GOI_LOP1/NHIEM_VU_LOP1.md`

# Nhiệm vụ lớp 1 – thứ tự làm, file cần đọc, tiêu chí xong

> **Phạm vi:** `chia_lop.md` lớp 1 (Q100, Q101):
> - cấp 1–10, 3 phái Kim / Hỏa / Thủy;
> - 11 map, 10 quái, 3 boss, 18 chiêu, 24 nhiệm vụ;
> - online qua server .NET + MySQL.
>
> **Nội dung lớp 1 lấy từ đâu:** `data/lop_noi_dung.csv` (lop = 1), `data/lop_asset.csv`.
> **Mỗi bước:** đọc file → làm → test → chạy server + 2 client → quay video ngắn → commit.

| Bước | Việc | Đọc | Xong khi |
| --- | --- | --- | --- |
| **T0** | Soát dự án cũ (chỉ đọc, không sửa). Phân loại mọi module / asset: ĐỘI_VIẾT (dùng lại), NSO (không dùng), CHƯA_RÕ (**coi như NSO**, không hỏi). Ứng viên dùng lại: map demo nhiều tầng cao, mẫu nhân vật, quy định style, bản HTML phái Kiếm. **UI cũ dựng tạm từ NSO: không dùng (Q102)** | 28 | Có `docs/PHAN_TICH_HIEN_TRANG.md` + danh sách dùng lại |
| **M0** | **Nền móng online.** 3 assembly; server .NET console; socket TCP + khung gói tin; MySQL: chạy `sql/schema.sql`, `tools/load_sql.py`, `sql/player_schema.sql`; đăng nhập, tạo nhân vật; text ID; RNG có seed; lệnh GM; log; tự nối lại | 21, 27, 32, `sql/`, `GOI_LOP1/CLAUDE.md` | Server chạy; 2 client trên 1 máy đăng nhập, tạo nhân vật (lưu DB), **thấy nhau đi lại** ở Vương Gia Thôn |
| **A0** (song song M1) | **Nhân vật ghép xương** (`nhan_vat_ghep_xuong.md`): bộ xương người + 8 hoạt ảnh; khuôn `KHUON_NV` + tờ khuôn bộ phận; `tools/cat_bo_phan.py`; ổ gắn + 3 hiệu ứng lớp 1 (`hieu_ung_ngoai_hinh.csv` lop = 1); Pixel Perfect Camera bật Upscale Render Texture. Dùng bộ phận xám tạm. Viết `docs/yeu_cau_gemini/CHR_KIM_M_T1.md` để Gemini vẽ thử 1 bộ áo | `nhan_vat_ghep_xuong.md`, `art_bible_lop1.md`, `mau_chuan/`, 22 §1 | Video 10 giây: 3 nhân vật xám khác màu chạy + chém đồng bộ, không pixel trôi lộ rõ (trượt → phương án dự phòng §7); vũ khí +8 sáng đúng tay |
| **M1** | **Chiến đấu + cảnh giới.** Chỉ số, hàm sát thương 8 bước, trạng thái; AI quái cơ bản; cấp 1–10; phá bình cảnh; **Thiên Kiếp 6 đợt + thẻ** (`thien_kiep*.csv`, `thien_kiep_the.csv`) | 01, 02, 20, 33, 47 | Checklist A1–A5, A8, A9; D4 (độ kiếp Trúc Cơ quay clip được) |
| **M2** | **3 phái, 6 chiêu mỗi phái.** Bộ xử lý theo `effect.loai`; VFX chiêu; chọn phái ở bàn tuyển đệ tử | 03, 43, 22 §2b | A6; D2 |
| **M3** | **Vật phẩm.** Túi, trang bị T0–T2, dòng phụ, **độ tinh 90–100 / Hoàn Mỹ**, cường hóa tới +8 (`cuong_hoa.csv`), đan Trúc Cơ, shop NPC, đồ rơi (`drop_pool`, `drop_map`) | 04, 05 §1–3 | A7; D7; cường hóa +8 vũ khí phát sáng |
| **M4** | **Thế giới lớp 1.** 11 map theo `thiet_ke_map_lop1.md` (§12 cân bằng: `can_bang_map_lop1.py` phải mã thoát 0; §14: dựng đủ trang trí theo bảng thông số `map_thong_so_lop1.csv`, landmark `OBJ_*`, bảng màu 40 + 6 màu môi trường); spawn; NPC; 24 nhiệm vụ; tân thủ (07 §3b.2, kỳ ngộ 3 phút); Lừa xám; boss B101–B103 | 06, 07, 12, `thiet_ke_map_lop1.md` | B1–B3; D1, D3, D6 |
| **M5** | **UI 12 màn + treo máy + bế quan offline** | 11, `ui_lop1.md`, mockup Design, 20 §3 | C1–C4 |
| **M6** | **Xã hội lớp 1.** Chat (Thế giới, Tông, Đội, Riêng); tổ đội; ghép đội; Linh Huyệt 3 phòng; boss B102 nhiều người | 19, 08, 14 | D5; 5 client cùng đánh B102 không lỗi |
| **M7** | **Test nội bộ.** Ghi phễu `funnel_event` mỗi bước tân thủ; trang GM xem online; chạy 5–10 người trên LAN; video 60 giây | 24, 25, `mo-phong-ban-2` §3 | D8; báo cáo phễu (bao nhiêu % tới từng bước) |

**Mốc kiểm tra kỹ thuật** (file 17 §2c): Thiên Kiếp chạy đủ 6 đợt trên server, qua kiếp lưu đúng DB.



---

## FILE: `GOI_LOP1/CAM_GIAC_LOP1.md`

# Checklist trải nghiệm lớp 1 (bắt buộc qua trước khi đánh dấu xong mốc)

> **Số liệu chi tiết:** file 22 §2b + `data/feel.csv`. Ở đây là bản đo được, Claude Code tự kiểm bằng video quay màn hình.

## A. Đánh (mốc M1–M2)

| # | Kiểm | Đạt khi |
| --- | --- | --- |
| A1 | Bấm đánh → thấy vung tay | ≤ 100 ms (đo trong log client) |
| A2 | Khựng hình khi trúng | Thường 40 ms, bạo kích 90 ms, đòn kết liễu boss 150 ms |
| A3 | Quái giật lùi, chớp trắng | 3 / 6 / 10 px; chớp 1–2 frame |
| A4 | Số bay | Thường trắng; bạo kích vàng to nảy + chữ "BẠO KÍCH"; lệch ngang để không chồng |
| A5 | Rung màn hình | Chỉ khi bạo kích / chiêu lớn; tắt được |
| A6 | Chiêu có hình riêng | 6 chiêu mỗi phái nhìn khác nhau rõ; màu hệ đúng |
| A7 | Quái chết | Tan thành hạt sáng; đồ rơi nảy lên; đồ phẩm cao có cột sáng |
| A8 | Đi lại mượt | Server 20 tick/s, client nội suy; không giật khi 5 người cùng map |
| A9 | Âm thanh | Có tiếng chém, trúng, chí mạng, chết, nhặt đồ (âm tạm cũng được) |

## B. Hình và map (M4)

| # | Kiểm | Đạt khi |
| --- | --- | --- |
| B1 | Luật M1–M9 (`thiet_ke_map_lop1.md`) | Đủ 9/9 cho mỗi map lớp 1 |
| B2 | Nhận ra phái từ xa | Người xem chỉ ra đúng phái qua ảnh chụp thu nhỏ |
| B3 | Điểm ảnh | Phóng số nguyên, lọc điểm, không nhòe |

## C. UI (M5)

| # | Kiểm | Đạt khi |
| --- | --- | --- |
| C1 | 12 màn `ui_lop1.md` | Đủ, theo khung "ngọc giản trên đá" |
| C2 | Mở màn bất kỳ | ≤ 2 chạm từ HUD; mở khung 160 ms |
| C3 | Phản hồi chạm | Mọi nút có tiếng + lún 4 px |
| C4 | Chữ tiếng Việt | "ĐỘ KIẾP", "Ngũ Hành Viên Mãn" hiển thị đúng |

## D. Khoảnh khắc (cả lớp 1)

| # | Khoảnh khắc | Đạt khi |
| --- | --- | --- |
| D1 | Kỳ ngộ 3 phút đầu (ngọc bội, tàn hồn) | Người mới tới được trong ≤ 3 phút |
| D2 | Chọn phái có diễn chiêu mẫu | Có |
| D3 | Tọa kỵ đầu (Lừa xám, Ngưng Khí 5) | Có cảnh 2 giây |
| D4 | Độ kiếp Trúc Cơ | Mây, 6 đợt sét, 4 thẻ, ánh vàng khi qua; quay clip được |
| D5 | Tổ đội Linh Huyệt | Ghép 2–5 người ≤ 2 phút trên server test |
| D6 | Boss B102 | 15 phút một lần, nhiều người cùng đánh, ai đánh cũng có quà |
| D7 | Đồ Hoàn Mỹ | Có thông báo kênh Thế giới |
| D8 | Video 60 giây tân thủ | Người không chơi game xem vẫn hiểu đang làm gì |



---

## FILE: `GOI_LOP1/TU_QUYET_MAC_DINH.md`

# Mặc định tự quyết – lớp 1 (Claude Code dùng thay cho việc hỏi)

| Gặp tình huống | Mặc định |
| --- | --- |
| Số liệu không có trong CSV | Thêm dòng / cột vào CSV với giá trị hợp lý nhỏ nhất chạy được, cột `_ghi_chu` = "TU_QUYET ngày…"; chạy validator |
| Thứ không có thẻ `ton_tai` (luật tồn tại) | Lớp 1 vẫn làm nếu nằm trong `chia_lop` lớp 1; tạo thẻ tối thiểu trạng thái `DU_TAM`, ghi `TU_QUYET.md` |
| Thiết kế và code cũ lệch | Theo GDD |
| Hai file GDD lệch nhau | File có quyết định mới hơn trong sổ thắng; không rõ thì file hệ thống (01–49) thắng file tổng hợp |
| Bố cục UI chưa có | Lấy khung `ui_lop1.md` §1 + bố cục gần nhất trong mockup; nút ≥ 96 px (1080p) |
| Map chưa có chi tiết | Theo `thiet_ke_map_lop1.md` + `map_brief.csv`; tự đặt trang trí theo luật M1–M9 |
| Ảnh chưa có | Ảnh tạm đúng kích thước, tên `asset_id`, màu theo phái / hệ |
| Âm thanh chưa có | Âm tạm miễn phí bản quyền (CC0) hoặc tạo bằng sfxr; tên đúng `SFX_*` |
| Chữ hiển thị chưa có | Text ID mới + câu tiếng Việt ngắn, ghi `data/text.csv` |
| Lỗi mạng, mất kết nối | Client tự nối lại 3 lần (1 s, 3 s, 5 s), giữ trạng thái server; quá thì về màn đăng nhập |
| Cân bằng (máu, sát thương) thấy sai | Không tự sửa số cân bằng (file 41, 42); ghi `TU_QUYET.md` mục "Cần Lead GD xem", làm tiếp với số hiện có |
| Thư viện bên ngoài | Chỉ dùng thư viện giấy phép MIT / Apache / BSD; ghi `docs/THU_VIEN.md` |
| Tên class, file, bảng | Theo mã ID (MAP_, MOB_, SKL_…) và tiếng Anh không dấu cho code; chữ hiển thị tiếng Việt |
| Không chắc một thao tác có phá dữ liệu người chơi | Viết migration có số phiên bản; không xóa dữ liệu cũ |



---

## FILE: `GOI_LOP1/lenh/gui-ban-giao.md`

---
description: Gửi bàn giao tiến độ – lưu toàn bộ tiến độ lên git để làm tiếp ở máy / tài khoản khác
---
Khách hàng vừa gõ "Gửi bàn giao tiến độ" (sắp đổi máy, hoặc đổi tài khoản Claude vì hết lượt). Làm hết, không hỏi:

1. Dừng ở điểm an toàn: code biên dịch được, test đang qua. Việc đang dở thì ghi rõ dở ở đâu.
2. Viết lại `docs/TIEN_DO.md` theo mẫu `docs/gdd/GOI_LOP1/MAU_TIEN_DO.md`. Bước tiếp theo phải cụ thể tới tên file / hàm.
3. MySQL đang chạy: xuất dữ liệu người chơi test ra `sql/dump_nguoi_choi.sql` (mysqldump các bảng trong `sql/player_schema.sql`).
4. **Git (cách chính):**
   ```
   git add -A
   git commit -m "Bàn giao <ngày giờ>: <mốc> – <bước tiếp theo>"
   git push
   ```
   - Repo chưa có remote: báo khách hàng 1 dòng "Cần tạo repo riêng tư trên GitHub và gửi link", rồi làm bước 5.
   - Push lỗi vì máy kia đã đẩy trước: `git pull --rebase` rồi push lại. Xung đột thì giữ bản mới nhất theo `docs/TIEN_DO.md`, ghi vào `docs/TU_QUYET.md`.
5. **Dự phòng** (chỉ khi không push được): `python tools/ban_giao.py gui` → file zip trong `_gui/`.
6. Báo khách hàng 2 dòng: "Đã đẩy lên git: <mã commit ngắn>" (hoặc tên file zip), "Ở máy / tài khoản kia gõ: Nhận bàn giao tiến độ".



---

## FILE: `GOI_LOP1/lenh/nhan-ban-giao.md`

---
description: Nhận bàn giao tiến độ – lấy tiến độ mới nhất từ git và làm tiếp đúng chỗ dừng
---
Khách hàng vừa gõ "Nhận bàn giao tiến độ". Làm hết, không hỏi:

1. Lấy bản mới nhất:
   - Thư mục đã là repo git: `git pull`.
   - Thư mục trống, khách hàng đưa link repo: `git clone <link> .`
   - Không có git mà có file `TanTu_bangiao_*.zip`: giải nén vào thư mục hiện tại. Đã có `tools/ban_giao.py` thì chạy `python tools/ban_giao.py nhan`.
   - Repo có Git LFS (`.gitattributes`): chạy `git lfs install` và `git lfs pull`.
2. Đọc theo thứ tự: `CLAUDE.md` → `docs/TIEN_DO.md` → `docs/TU_QUYET.md` → `docs/NHAT_KY.md` (20 dòng cuối).
3. Kiểm tra môi trường: Unity (đúng bản ghi trong TIEN_DO), .NET 8 SDK, MySQL 8, Python 3 + Pillow, Git LFS.
   - Thiếu phần mềm: báo **một danh sách cài đặt có link tải**. Đây là việc duy nhất cần khách hàng. Trong lúc đó làm tiếp phần không cần phần mềm đó.
4. Dựng lại DB:
   - Tạo database `tantu`.
   - Chạy `sql/schema.sql`, rồi `python tools/load_sql.py`, rồi `sql/player_schema.sql`.
   - Có `sql/dump_nguoi_choi.sql` thì nạp vào.
5. Build server + client, chạy test. Kết quả phải giống mục "Kết quả test" trong TIEN_DO; khác thì sửa trước.
6. Làm tiếp đúng "Bước tiếp theo" trong TIEN_DO.
7. Báo khách hàng 2 dòng:
   - "Đã nhận bàn giao <commit hoặc file>, đang ở mốc <...>"
   - "Đang làm: <bước>"



---

## FILE: `GOI_LOP1/lenh/cap-nhat-tai-lieu.md`

---
description: Cập nhật tài liệu – thay bộ GDD mới từ file TanTu_GDD_*.zip và điều chỉnh việc đang làm
---
Khách hàng vừa gõ "Cập nhật tài liệu" (đã bỏ file `TanTu_GDD_*.zip` vào gốc dự án hoặc `_nhan/`). Làm hết, không hỏi:

1. **Lần đầu** (thư mục chưa có `tools/ban_giao.py`): giải nén zip, chép thư mục `gdd10/` thành `docs/gdd/`, chép `docs/gdd/tools/` ra `tools/`, rồi làm tiếp bước 2.
   Các lần sau: chạy `python tools/ban_giao.py tailieu`. Công cụ tự:
   - thay `docs/gdd/`, cất bản cũ vào `_cu/`;
   - chép `GOI_LOP1/CLAUDE.md` ra `CLAUDE.md`, `GOI_LOP1/lenh/` ra `.claude/commands/`, `tools/` ra gốc;
   - in ra các quyết định Q mới.
2. Đọc lại `CLAUDE.md` mới. Đọc các dòng Q mới trong `docs/gdd/so_quyet_dinh.md` và mục mới nhất của `docs/gdd/CHANGELOG_GDD.md`.
3. So với code và `docs/TU_QUYET.md`:
   - Tài liệu mới **luôn thắng**. Dòng TU_QUYET nào bị quyết định mới thay thì đánh dấu "thay bởi Qxx".
   - Code lệch tài liệu mới: thêm việc sửa vào `docs/TIEN_DO.md`, ưu tiên ngay sau việc đang dở.
4. Dữ liệu: `python tools/validate_data.py docs/gdd/data` → `python tools/gen_sql.py` → `python tools/load_sql.py`. Chạy lại test.
5. Lần đầu: bắt đầu từ bước T0 trong `docs/gdd/GOI_LOP1/NHIEM_VU_LOP1.md`.
6. Báo khách hàng tối đa 3 dòng: bản tài liệu, các Q mới ảnh hưởng gì, việc đang làm tiếp.



---

## FILE: `GOI_LOP1/lenh/cap-nhat-asset.md`

---
description: Cập nhật asset – đưa ảnh Gemini / PixelLab trong ref/ vào game, ảnh lệch thì giữ ảnh tạm
---
Khách hàng vừa gõ "Cập nhật asset" (đã bỏ file zip ảnh vào `ref/` hoặc `_nhan/`). Làm hết, không hỏi:

1. Chạy `python tools/ban_giao.py asset`. Công cụ tự:
   - giải nén vào `ref/asset/<ngày giờ>/`;
   - khớp tên file với `asset_id` trong `docs/gdd/data/asset_list.csv`;
   - **khóa style** (`tools/khoa_style.py`, art bible §2b): ép lưới pixel, nền, 40 màu, viền, kích thước;
   - chép ảnh đạt (đã chuẩn hóa) vào `client/Assets/Art/<tiền tố>/`;
   - ghi `docs/ASSET_BAO_CAO.md`.
2. Ảnh đạt:
   - Unity import: Point filter, không nén, Pixels Per Unit theo `art_bible_lop1.md`, pivot chân nhân vật.
   - Cắt sheet theo số frame trong cột `frame` của asset_list.
   - Thay ảnh tạm cùng `asset_id`, không sửa code.
3. Ảnh trượt khóa style: giữ ảnh tạm, ghi vào danh sách làm lại. Không tự vẽ đè để "cứu" ảnh.
   - **Đợt 0** (bảng phong cách): đạt thì chép 3 ảnh vào `ref/mau_chuan/`. Từ đây đó là mẫu chuẩn.
   - **Đợt sau:** ghép mỗi ảnh cạnh mẫu chuẩn thành 1 ảnh so sánh (`ref/asset/<đợt>/_so_sanh/`), chấm C1, C2, C8. Trượt thì làm lại.
4. **Ảnh tên ngẫu nhiên** (Gemini thường không đặt được tên file), khi trong zip có file `.md` kết quả (ví dụ `G15_ket_qua_asset.md`):
   - Mở từng ảnh, đối chiếu thứ tự và mô tả trong bảng của file `.md` để gán `asset_id`.
   - Đổi tên ảnh trong `ref/asset/<đợt>/`.
   - Chạy lại `python tools/ban_giao.py asset ref/asset/<đợt>`.
   - Không chắc ảnh nào là ảnh nào thì gán theo thứ tự trong bảng, ghi vào báo cáo.
5. Ảnh vẫn không khớp `asset_id` (concept, key art, ảnh tham khảo): để trong `ref/`.
   - Đọc như tham chiếu phong cách khi làm UI / VFX.
   - Không đưa vào build.
6. Chấm nhanh từng ảnh vào game theo bảng C1–C12 của `docs/gdd/art_bible_lop1.md`. Ảnh trượt tiêu chí bắt buộc thì vẫn giữ ảnh tạm.
7. Mở game, chụp 1 ảnh màn chơi có asset mới.
8. Báo khách hàng 2 dòng:
   - "Vào game X ảnh, giữ ảnh tạm Y ảnh."
   - Danh sách `asset_id` cần làm lại, gửi Gemini / PixelLab đợt sau.



---

## FILE: `chia_lop.md`

# Chia lớp làm trước / làm sau – Tán Tu: Bên Lề Thiên Đạo (13/12/2026)

> **Quyết định:** Q100. **Nguyên tắc của khách hàng:** làm hết mọi tính năng đã thiết kế, không cắt. Bảng này chỉ xếp **thứ tự làm**.
> **Không ước lượng thời gian** ở đây. Chỉ đo khối lượng: số asset, frame, map, quái, boss, kỹ năng, nhiệm vụ.
> **Dữ liệu máy đọc:**
> - `data/lop_asset.csv`: lớp của 1.349 asset;
> - `data/lop_noi_dung.csv`: lớp của map, quái, boss, kỹ năng, nhiệm vụ, NPC;
> - tool `tools/v11/gen_chia_lop.py`. Chạy lại mỗi khi `asset_list` đổi.
> **Căn cứ:** file 17 §2b–2c (phạm vi các bản), Q99 (lịch 7 ngày đầu, 10 điểm chạm), G14.

## 0. Phát hiện khi chia (lịch sử – **đã thay bởi Q101: lớp 1 chạy online**, có 8/10 điểm chạm)

> Đoạn dưới giữ để biết lý do. Từ Q101, lớp 1 có server, đăng nhập, chat, tổ đội; chỉ giữ chân D7 vẫn đo từ lớp 2.

File 17 §2c ghi **bản test đầu chạy offline** (gửi file cài Android), còn **bản nội bộ mới có máy chủ 50–100 người**. Hệ quả:

- (Trước Q101) Lịch mở 7 ngày đầu và 10 điểm chạm ở Q99 chỉ áp **đủ** khi có máy chủ.
- (Trước Q101) Lớp 1 offline chỉ có 5 điểm chạm chơi một mình:
  1. chọn phái + chiêu đầu;
  2. tọa kỵ đầu;
  3. đồ Hoàn Mỹ đầu;
  4. cường hóa phát sáng;
  5. độ kiếp Trúc Cơ.
- **5 điểm chạm cần người khác** dời sang lớp 2: tổ đội, bán món đầu, gia tộc, PK, đua top.
- **Lớp 1 dùng để đo:** cảm giác đánh, phái, độ kiếp, phễu tân thủ.
- **Lớp 1 không dùng để đo** giữ chân D7. Chỉ số D1 / D7 / D30 của Q99 bắt đầu đo ở lớp 2.

## 1. Năm lớp

| Lớp | Bản | Phạm vi nội dung | Chạy |
| --- | --- | --- | --- |
| **1** | Bản test đầu | Tân thủ → Trúc Cơ 1 (cấp 1–10, độ kiếp đầu); **3 phái Kim, Hỏa, Thủy** (Q101); 11 map (gồm Linh Huyệt); đăng nhập, chat, tổ đội | **Online**: server .NET + MySQL, chạy trên máy / LAN (Q101) |
| **2** | Bản chơi nội bộ | Thêm 2 phái; tới hết **Kết Đan** (cấp 27); toàn bộ xã hội tuần đầu (Q99); Cổ Thần Chi Địa lớp 1; Tu Ma Hải | Máy chủ 50–100 người |
| **3** | Mở rộng 1 | **Nguyên Anh + Hóa Thần**: Cổ Thần Chi Địa lớp 2, Lôi Oa (B513), Vũ Chi Tiên Giới, map VIP, Ý Cảnh, Hóa Phàm, bộ Cổ Thần sao 1 | Máy chủ |
| **4** | Mở rộng 2 | **Anh Biến + Vấn Đỉnh**: Tiên Lực, Thuật Đạo, Chu Tước Mộ, Thiên Vận, Yêu Linh, La Thiên, Lôi Tiên Giới, Vọng Nguyệt | Máy chủ |
| **5** | Bước 2 | Chỉ cờ và cấu trúc đã chừa (REALM_08–13, 10 tuyến); không làm nội dung | — |

## 2. Khối lượng đo được (từ dữ liệu, không phải ước)

| | Lớp 1 | Lớp 2 | Lớp 3 | Lớp 4 |
| --- | --- | --- | --- | --- |
| Map | 11 (gồm Hằng Nhạc Trấn, Linh Huyệt – Q101) | 17 | 12 | 6 |
| Quái thường | 10 | 14 | 14 | 12 |
| Boss truyện | 3 (B101, B102, B103) | 13 | 20 | 28 |
| Kỹ năng | 18 (6 × 3 phái) | 37 | 10 | 5 |
| Nhiệm vụ | 24 | 14 | 12 | 8 |
| NPC | 63 | 46 | 15 | 6 |
| Asset: icon | 302 | 182 | 77 | 41 |
| Asset: sprite / VFX | 266 | 236 | 145 | 100 |
| Frame sprite (ước từ cột frame) | ~2.065 | ~2.139 | ~1.907 | ~1.134 |

- **Map lớp 1:** Vương Gia Thôn, Hằng Nhạc Trấn, Ngoại Ô Vương Gia, Hằng Nhạc Hậu Sơn, Mê Vụ Lâm, Hắc Phong Cốc, Quyết Minh Cốc, Linh Huyệt, cùng 3 tông của 3 phái. Thiết kế: `thiet_ke_map_lop1.md`.
- **Map lớp 2:**
  - chợ ở Hằng Nhạc Trấn (map có từ lớp 1);
  - 2 tông còn lại;
  - các map Trúc Cơ còn lại và map Kết Đan;
  - Luận Kiếm Đài, Thông Thiên Tháp, Động Phủ, Gia Tộc Lãnh Địa, Ngũ Hành Huyễn Cảnh;
  - map vé linh thạch `MAP_V01`;
  - map sự kiện.
- **Icon** rẻ (1 frame). Phần nặng là sprite: nhân vật theo bậc, quái, boss, VFX chiêu.
- **Lớp 1 không cần vẽ boss mới:** B101–B103 dùng khuôn người / thú có sẵn.

## 3. Hệ thống theo lớp (theo nhánh cây gốc)

| Nhánh cây gốc | Lớp 1 (online, Q101) | Lớp 2 (máy chủ) | Lớp 3–4 |
| --- | --- | --- | --- |
| 1. Vào game, tài khoản | Đăng nhập, tạo nhân vật, lưu trên server | Đăng nhập, đa tài khoản + kho chung (Q61, Q94), mật khẩu cấp 2 | — |
| 2. Phái, kỹ năng | 3 phái, chiêu tới cấp 10 | 5 phái, chiêu tới Kết Đan, Chân Truyền | Chiêu cao, Thuật Đạo |
| 3. Tu luyện | Cấp 1–10, Thiên Kiếp 6 đợt, treo máy, bế quan | Kết Đan, Thuận / Nghịch Tu (Q22), Hồng Lôi, hệ đạo Cấm Chế | Ý Cảnh, Hóa Phàm, Tiên Lực, Cổ tộc |
| 4. Trang bị, đồng hành | Trang bị bậc 0–2, cường hóa, độ tinh / Hoàn Mỹ, Lừa xám | Phi kiếm, linh thú, khí linh, Huyết Lang / Hắc Giao, trang bị thú bậc 1, thời trang tông | Pháp bảo 5 bậc, Lôi Oa, Văn Thú, tọa kỵ sao cao |
| 5. Thế giới, boss | 11 map, 3 boss | +19 map, 13 boss, Cổ Thần Chi Địa lớp 1 | 48 boss còn lại |
| 6. Nhiệm vụ, cốt truyện | Tân thủ, tàn hồn 1, chính tuyến tới Trúc Cơ, B103 | Chính tuyến Kết Đan, tàn hồn 2, truy nã, nhiệm vụ ngày | Các chuỗi Hóa Phàm, Trở về Triệu Quốc… |
| 7. Hoạt động, sự kiện | — | Linh Huyệt, tháp, boss cuối tuần, sự kiện mở server 7 ngày | Sự kiện mùa |
| 8. Xã hội | Chat, tổ đội (Q101) | Tổ đội, ghép đội, kênh Tông, gia tộc (lập từ Trúc Cơ 5), bạn bè, thư | Sư đồ, đạo lữ |
| 9. PK | — | PK từ Trúc Cơ 3, Vực Ngoại Chiến Trường, nghiệp | Chiến trường lớn, gia tộc chiến |
| 10. Kinh tế | Shop NPC, linh thạch | Chợ (Q56), trần theo SĐT, lệnh bài Linh Ngọc, đổ thạch, nghề bậc 1–3 | Đan lôi, ủy thác, dị bảo |
| 11. Nạp | — (chưa mở) | Gói Trúc Cơ, thẻ tháng, Tu Tiên Lệnh | Bùa (từ Nguyên Anh), map VIP (từ Hóa Thần) |
| 12. Giao diện | HUD, túi, nhân vật, kỹ năng, độ kiếp, thẻ thuật ngữ | Chợ, gia tộc, tổ đội, chat | Màn của hệ lớp 3–4 |
| 13. Vận hành | Phễu tân thủ (log server) | 12 chỉ số (Q99), tham số đổi nóng | — |
| 14. Pháp lý, tên | Bộ tên B (test kín) | Bộ tên B | **Bộ tên A trước khi công khai** |
| 15. Kỹ thuật | M0–M5 (file 17) | M6 + phần xã hội của M7 + M9 (máy chủ) | Phần còn lại M7, M8 |
| 16. Hình, VFX | VFX chiêu 3 phái, độ kiếp, hệ thống | VFX 2 phái còn lại, Hồng Lôi | VFX Ý Cảnh, Thuật Đạo, boss lớn |
| 17. Gốc Bước 2 | Cấu trúc cấp tối đa đọc từ cấu hình (LT36) | — | Lớp 5 |
| 18. Tiện ích, bảo vệ | Tự đi, ẩn nút chưa mở | Tìm lại đồ, mời bạn, khóa món | — |

## 4. Thứ tự trong lớp 1 (làm trước cái gì)

1. **Lõi chiến đấu + cảnh giới** (M0–M1): đánh, chỉ số, cấp, Thiên Kiếp 6 đợt. File 17 §2c đặt mốc kiểm "Thiên Kiếp chạy đủ 6 đợt".
2. **3 phái, 6 chiêu mỗi phái** (M2) + VFX chiêu.
3. **Vật phẩm cơ bản** (M3): trang bị bậc 0–2, cường hóa, độ tinh / Hoàn Mỹ, đan Trúc Cơ.
4. **11 map + 10 quái + 3 boss + 24 nhiệm vụ** (M4); tân thủ có kỳ ngộ 3 phút đầu và tàn hồn 1.
5. **Giao diện + treo máy + bế quan** (M5); phễu tân thủ ghi log.

## 5. Còn chờ khách hàng

- ~~3 phái~~ → **đã chốt Kim, Hỏa, Thủy (Q101)**.

## 6. Hai rủi ro

1. **Lớp 1 chỉ có chat + tổ đội**, chưa có chợ, gia tộc, PK. G14 cho thấy xã hội là lý do chính để ở lại tuần đầu, nên bản test đầu giới thiệu là "thử cảm giác chơi", chưa đo giữ chân.
2. **Lớp 2 nặng nhất:** 19 map (Trúc Cơ còn lại, Kết Đan, map chức năng), 2 phái mới, máy chủ, xã hội, kinh tế. Khối lượng sprite ngang lớp 1 (~2.100 frame) nhưng thêm toàn bộ phần mạng.

## 7. Ba hướng tiếp

1. ~~Xác nhận 3 phái~~ → xong (Q101).
2. ~~Gói bàn giao lớp 1~~ → xong: `GOI_LOP1/`.
3. **Sau khi có gói bàn giao:** ước lượng thời gian lớp 1, dựa trên tốc độ đo được sau M1 (file 17 §2b).

## Dữ liệu GDD nhắc tới nhưng chưa có bảng (soát 13/12, Q107)

Lớp 1 không cần các bảng dưới. Studio làm trước khi mở lớp tương ứng; Claude Code **không** tự bịa khi chưa tới lớp đó.

| Bảng | File GDD | Lớp cần | Ghi chú |
| --- | --- | --- | --- |
| `gia_toc_cap.csv`, `gia_toc_kynang.csv` | 09 | 2 | Cấp gia tộc, kỹ năng gia tộc |
| `seed.csv`, `dong_phu_cap.csv` | 18 | 2–3 | Nghề phụ, cấp động phủ (có `dong_phu.csv`, `recipe.csv`) |
| `event.csv`, `event_item.csv`, `event_shop.csv`, `event_exchange.csv` | 15 | 3 | Sự kiện mùa (đã có `event_drop.csv`, `su_kien_xu.csv`) |
| `tu_cam.txt` | 14 | 1 (M6) | Claude Code tự lập ở M6 (danh sách từ cấm tiếng Việt công khai + từ lóng). Chưa có thì vẫn chặn link |



---

## FILE: `thiet_ke_map_lop1.md`

# Thiết kế map lớp 1 – Tán Tu: Bên Lề Thiên Đạo (13/12/2026)

> **Đọc cùng:**
> - `data/map.csv`: kích thước, tileset;
> - `data/map_brief.csv`: tầng cao, khu, lối nối;
> - `data/spawn.csv`, `data/npc.csv`;
> - file 06, 12.
>
> File này **thêm phần bố cục và trải nghiệm** mà dữ liệu chưa có: ai đứng đâu, nhìn thấy gì, đi đường nào, chỗ nào giấu bí mật. Tọa độ tính theo ô 64×64 px, gốc (0,0) ở góc trên trái.
>
> **Lớp 1 có 11 map:** Vương Gia Thôn, Hằng Nhạc Trấn, 3 tông (Kim, Hỏa, Thủy), Ngoại Ô Vương Gia, Hằng Nhạc Hậu Sơn, Mê Vụ Lâm, Hắc Phong Cốc, Quyết Minh Cốc, Linh Huyệt.

## 0. Luật chống "map phẳng" (bắt buộc cho mọi map, Claude Code tự kiểm)

| # | Luật | Cách kiểm |
| --- | --- | --- |
| M1 | Map vùng có **≥ 2 tầng cao** (theo `map_brief.so_tang`). Mỗi tầng cao hơn có **vách cliff cao 2 ô** nhìn rõ: mặt vách tối, đỉnh vách sáng, bóng đổ 1 ô xuống tầng dưới | Ảnh chụp map có thấy vách và bóng |
| M2 | Lên xuống tầng **chỉ qua lối nối**: dốc, bậc đá, cầu, thang dây. Số lối nối theo `so_loi_noi_tang`. Va chạm chặn ở mép vách | Thử đi xuyên vách: không được |
| M3 | Mỗi map có **≥ 3 điểm nhấn nhìn từ xa**: cây lớn, tượng, cổng, thác, tháp… cao ≥ 3 ô, phá đường chân trời | Đứng ở cổng vào phải thấy ít nhất 1 điểm nhấn |
| M4 | **Ba lớp trang trí:** nền (cỏ / đá biến thể ≥ 4 ô khác nhau, xoay ngẫu nhiên) + vật thể thấp (bụi, đá nhỏ, hoa) + vật thể cao che người (tán cây, mái hiên; nhân vật đi sau thì vật mờ 50%) | Không khối nền trơn nào lớn hơn 4×4 ô |
| M5 | **Đường chính có hình:** đường đất / đá dẫn mắt từ cổng vào tới điểm nhấn chính. Không đi thẳng một đường, uốn ≥ 2 lần | Nhìn bản đồ nhỏ thấy đường cong |
| M6 | **Ánh sáng và không khí riêng mỗi map:** 1 lớp màu phủ + 1 hiệu ứng nền (bụi sáng, sương, lá rơi, tro bay…) | Mỗi map một dòng ở cột "Không khí" |
| M7 | **Một góc bí mật / map vùng:** lối khuất sau vách hoặc thác, có rương nhỏ hoặc mảnh truyện. Không có mũi tên dẫn | Có trong bảng mỗi map |
| M8 | Quái **không đứng giữa đường chính** quá 30%. Khu quái nằm hai bên, để người đi ngang không bị kéo đánh liên tục | Đếm điểm spawn |
| M9 | Map hiển thị **≥ 3 tầng sâu thị giác:** nền xa (núi, trời, parallax chậm), map, tiền cảnh (lá, cành mờ ở mép màn hình) | Ảnh chụp có mép tiền cảnh |

## 1. Đường đi lớp 1

```
Vương Gia Thôn ──► Ngoại Ô Vương Gia ──► Hằng Nhạc Trấn ──► Tông (Kim / Hỏa / Thủy)
   (0–10 phút)        (10–30 phút)          (hub)             (chọn phái, chiêu đầu)
                                               │
                                               ▼
                    Hằng Nhạc Hậu Sơn (Ngưng Khí 1–3) ─► Mê Vụ Lâm (4–6) ─► Hắc Phong Cốc (7–9)
                                                                                │  B103 trận danh dự
                                                                                ▼
                                          Quyết Minh Cốc (Trúc Cơ 1, sau độ kiếp)
   Linh Huyệt (bí cảnh ghép đội, mở ở Ngưng Khí 5 – Q99) ◄── cổng ở Hằng Nhạc Trấn
```

## 2. Vương Gia Thôn – `MAP_001` (40×30, 2 tầng) – "nơi mọi thứ bắt đầu"

```
 N ┌────────────────────────────────────────┐
   │ ▲▲ rừng tre (tiền cảnh)      ◆Cây đa cổ │  tầng 1: nền thôn (nhà gỗ, giếng)
   │  🏠  🏠   ⛲Giếng cổ   🏠      │ dốc ↓    │
   │      🏠   [Trưởng thôn]  🏠    ▼         │
   │ ════ vách 2 ô ═══╗ dốc ╔════════════════│
   │ ~~~~ suối ~~~~~  ║ ↓ ║ ruộng lúa  ░░░░  │  tầng 0: bờ suối, ruộng
   │ [★ Ngọc bội vỡ]  cầu gỗ   ░░░░  ░░░░    │
   │  bãi đá ven suối ───────────► cổng Đông →│ Ngoại Ô
   └────────────────────────────────────────┘
```

- **3 phút đầu (Q99):** người chơi xuất hiện ở bờ suối tầng 0 → đánh 1 con quái nhỏ → nhặt **ngọc bội vỡ** ở bãi đá (★) → tàn hồn 1 tỉnh dậy.
- **Gốc:** làng họ Vương của Thiết Trụ (truyện ch.1–2; phim tập 1). Truyện không đặt tên làng; "Vương Gia Thôn" là tên mô tả.
- **Điểm nhấn:** cây cổ thụ đầu làng (`OBJ_001_CO_THU`), xưởng mộc nhà họ Vương với đống gỗ xẻ (`OBJ_001_XUONG_MOC`), cổng làng gỗ nhìn ra dãy Hằng Nhạc mờ sương (`OBJ_001_CONG_LANG` + nền xa `OBJ_BG_HANG_NHAC`).
- **Nhà:** tường bùn vàng nhạt, mái ngói âm dương xám có rêu (`OBJ_001_NHA_DAN`, phim tập 1).
- **Không khí:** nắng ấm ban ngày, khói bếp bay nhẹ.
- **Bí mật:** giếng cũ sau xưởng mộc (`OBJ_001_GIENG`), có rương nhỏ (bình máu) + mảnh truyện về "đứa trẻ nhà họ Vương đi thi tiên môn".
- **Luật Q27:** không có NPC Vương Lâm, không đồ của nhân vật chính. Nhà họ Vương chỉ là cảnh.
- **Lối nối tầng:** 1 dốc đất ở giữa.

## 3. Ngoại Ô Vương Gia – `MAP_101` (40×30, 2 tầng)

- **Bố cục:**
  - Khu A (tầng 0): bãi cỏ ven suối, có thỏ hoang.
  - Khu B (tầng 1): gò cỏ bìa rừng, có sói xám con. Nối bằng 1 dốc và 1 bậc đá.
  - Đường đất chữ S từ cổng Tây (thôn) tới cổng Đông (Hằng Nhạc Trấn).
- **Gốc:** đường núi từ làng tới chân Hằng Nhạc Sơn (truyện ch.2; phim tập 1).
- **Điểm nhấn:** đường đất uốn men ruộng bậc thang, cầu gỗ nhỏ qua suối cạn (`OBJ_101_CAU_GO`), dãy Hằng Nhạc cao vút ở nền xa phía Bắc (`OBJ_BG_HANG_NHAC`). Bỏ cối xay gió (không hợp cảnh cổ trang Triệu Quốc).
- **Không khí:** gió thổi cỏ, bồ công anh bay.
- **Bí mật:** lều săn bỏ hoang trên gò (`OBJ_101_LEU_SAN`), có mảnh truyện "đường lên núi thi tiên môn".

## 4. Hằng Nhạc Trấn – `MAP_002` (48×36, 2 tầng) – hub lớp 1

```
   ┌──────────────── tầng 1: Quảng trường Truyền Tống ───────────────┐
   │   [Truyền Tống Trận ◎]     [Khu tuyển đệ tử: 3 bàn tông]         │
   │          ⛩ Cổng cổng chào lớn (điểm nhấn)                       │
   ├════ bậc đá rộng 4 ô ═══════════════════ bậc đá ════════════════┤
   │ tầng 0: Phố chợ  [Tiệm thuốc][Tiệm đồ][Luyện Khí Sư][Tạp hóa]    │
   │   Bến xe ngựa ◄ cổng Tây (Ngoại Ô)       cổng Bắc (Hậu Sơn) ►    │
   │   [Cổng Linh Huyệt ◈] (mở Ngưng Khí 5)     Bảng truy nã          │
   └─────────────────────────────────────────────────────────────────┘
```

- Khu tuyển đệ tử có **3 bàn tông**, mỗi bàn mang màu và cờ của một phái. Người chơi đứng gần thì thấy **chiêu mẫu** của phái đó (VFX lặp). Đây là nơi chọn phái.
- **Gốc:** điểm tập kết phàm nhân dưới chân Hằng Nhạc Sơn, nơi thi tuyển đệ tử (truyện ch.2–4; phim tập 1–2). Tên trấn do game đặt (truyện không có).
- **Điểm nhấn:**
  - **chân Đăng Sơn Thạch Giai** ở rìa Bắc (`OBJ_002_THACH_GIAI`): bậc đá rêu, trụ đá, dây xích, mất hút vào mây;
  - đài tuyển đệ tử 3 cờ tông + 1 cờ Hằng Nhạc Phái cuộn lại (`OBJ_002_DAI_TUYEN`);
  - cổng chào gỗ đỏ đèn lồng (`OBJ_002_CONG_CHAO`).
- **Thạch Giai chỉ là cảnh:** Hằng Nhạc Phái là tông của truyện. Người chơi vào tông của game (Q20). Leo được 99 bậc rồi có rào "đã hết hạn thi".
- **Không khí:** đèn lồng đỏ, người qua lại (NPC đi bộ theo đường vòng), sương từ núi tràn xuống buổi sáng.
- **Bí mật:** hòm cũ ở bậc đá thứ 99 (`OBJ_002_HOM_BAC_99`), nhắc bài thử nghị lực.

## 5. Ba tông lớp 1 – `MAP_003` Kim, `MAP_005` Hỏa, `MAP_006` Thủy (56×44, 4 tầng)

Chung một khung, khác hình (theo `map_brief`):

| Tầng | Kim – Thiên Phong Kiếm Tông | Hỏa – Xích Viêm Môn | Thủy – Huyền Băng Cung |
| --- | --- | --- | --- |
| 0 | Sơn môn đá trắng, quảng trường truyền tống | Sơn môn đá đen, Cầu Đá Nham qua rãnh dung nham | Bến băng, quảng trường trên mặt hồ |
| 1 | Diễn Võ Trường, Truyền Công Điện, Chính Điện | Diễn Võ Trường đá than, Đan Lô lớn | Diễn Võ Trường mặt băng, Băng Tuyền |
| 2 | Tàng Kinh Các, cửa Động Phủ, **Kiếm Trủng** | Tàng Kinh Các, **Địa Hỏa Lô** | Tàng Kinh Các, **Băng Kính Hồ** |
| 3 | Tổ Sư Đường, Trận nhãn hộ sơn | Tổ Sư Đường trên vành miệng núi | Tổ Sư Đường trên đảo băng |
| **Nơi độ kiếp lớp 1** | Bậc đá trước Kiếm Trủng (tầng 2) | Sân trước Địa Hỏa Lô (tầng 2) | Mặt Băng Kính Hồ (tầng 2) |
| Không khí | Gió mạnh, lá vàng bay, kiếm khí lóe xa | Tro bay, khí nóng méo hình, ánh đỏ dưới chân | Tuyết rơi, mặt băng phản chiếu, hơi lạnh |

- **Khung kiến trúc chung lấy từ Hằng Nhạc Phái** (truyện ch.2–65; phim tập 2–12), vì tông của người chơi cũng là tông môn Triệu Quốc:
  - sơn môn cuối bậc đá;
  - đại điện + quảng trường đá + **lầu chuông đồng** (`BLD_<P>_LAUCHUONG`; chuông 5 tiếng triệu tập);
  - tàng kinh các 2–3 tầng;
  - **Tạp Vụ Xứ** khu ký danh: nhà gỗ thô, chum nước, kho củi (`BLD_<P>_TAPVU`). Có NPC kiểu quản sự tạp vụ giao việc gánh nước;
  - động bế quan khoét vách, cửa đá.
  - **Phim:** ngói xanh lam `#2F4858`, cột đỏ sẫm `#7A2E2E`, lan can đá trắng.
  - **Mỗi phái chỉ đổi** đá và yếu tố thiên nhiên: Kim đá trắng + kiếm đài; Hỏa đá đen đỏ + lò đan; Thủy băng + thác hồ.
  - **Không đổi tên 3 tông** (G17 đề xuất "Hằng Nhạc Tông / Xích Viêm Viện / Huyền Thủy Các"): Hằng Nhạc Phái là tông của truyện. Tên tông người chơi đã chốt ở Q20, Q101.
- **Độ kiếp đầu tiên** diễn ra ở chỗ đẹp nhất tông (02 §3.8 cho phép ở tông môn). Mây đen tụ trên đỉnh tông, đệ tử NPC đứng quanh xem. Đây là khoảnh khắc quay clip.
- **Hành trình trong tông** đi từ dưới lên: tầng 0 nhận phái → tầng 1 học chiêu → tầng 2 độ kiếp → tầng 3 chỉ mở sau Trúc Cơ (mồi cho lớp 2).

## 6. Hằng Nhạc Hậu Sơn – `MAP_102` (60×45, 3 tầng, Ngưng Khí 1–3)

```
 ┌───────────────────── tầng 2: đỉnh đồi trúc ─────────────────────┐
 │        ◆ Hầu Vương Trúc Lâm (thủ lĩnh)      🎋 rừng trúc dày     │
 ├══ vách ══╗ bậc ruộng ╔═════════════ vách ═════╗ dốc ╔══════════┤
 │ tầng 1: sườn trúc giữa – Linh Hầu (khu B)   ruộng bậc thang       │
 ├══════════╝    ↕      ╚════ thác nhỏ ◆ ════════╝  ↕  ╚══════════┤
 │ tầng 0: thung suối chân đồi – Thanh Xà (khu A)   ← cổng Nam (trấn)│
 └─────────────────────────────────────────────────────────────────┘
```

- **Boss tân thủ B102 (Yêu lang Hậu Sơn)** xuất hiện 15 phút một lần ở bãi trống giữa tầng 1. Có tiếng hú báo trước 30 giây, cả map thấy cột sáng.
- **Gốc:** Hậu Sơn Hằng Nhạc Phái (truyện ch.5–20; phim tập 3–5). Tông đang suy nên hậu sơn bỏ ngỏ, tu sĩ nào cũng vào săn được.
- **Điểm nhấn:** khe đá Linh Tuyền + thác nhỏ (`OBJ_102_LINH_TUYEN`), rừng trúc tầng 1 + rừng thông tầng 2, vách đá nhiều hang tự nhiên ở tầng 2.
- **Trang trí:** hồ lô gỗ trôi dập dềnh ở thượng nguồn Linh Tuyền (`OBJ_102_HO_LO`, nhắc ch.9; không nhặt được – Q27). Bỏ ruộng bậc thang (hậu sơn hoang).
- **Không khí:** sương sớm trên mặt suối, tia nắng xuyên tán cây (phim tập 4).
- **Bí mật:** hang Phong Nhãn lưng chừng vách tầng 2 (`OBJ_102_HANG_PHONG_NHAN`), đi bằng gờ khuất. Trong hang trống, chỉ có mảnh truyện "lão tu sĩ đầu tiên" (gợi ý tàn hồn 1). **Không có Thiên Nghịch Châu** (Q27).

## 7. Mê Vụ Lâm – `MAP_103` (60×45, 3 tầng, Ngưng Khí 4–6)

- **Bố cục:**
  - Hồ giữa map (tầng 0) có 2 đảo nhỏ nối bằng cầu tre.
  - Rừng sương bao quanh (tầng 1).
  - Gò cổ thụ phía Bắc (tầng 2), nơi đứng của thủ lĩnh **Mộc Tinh Lão Thụ**.
- **Luật sương:** tầm nhìn 6 ô quanh nhân vật, ngoài tầm mờ dần. Đây là map đầu tiên **nhìn không hết**.
- **Gốc:** rừng nguyên sinh hoang dã Triệu Quốc có yêu thú (truyện ch.65–90). Truyện không có địa danh "Mê Vụ Lâm"; tên do game đặt.
- **Điểm nhấn:** cây cổ thụ chết trắng giữa đảo (`OBJ_103_CO_THU_CHET`), miếu sơn thần đổ nát (`OBJ_103_MIEU_DO`, thay tượng hồ ly), đèn đá rêu (`OBJ_103_DEN_DA`).
- **Không khí:** sương xanh nhạt trôi ngang, đom đóm.
- **Bí mật:** đảo thứ hai, chỉ tới được theo bậc đá chìm (`OBJ_103_BAC_DA_CHIM`, hiện khi lại gần). Trên đảo có bia đá một tán tu tọa hóa (`OBJ_103_BIA_TAN_TU`): mảnh truyện + chút tu vi. Hợp tên game "Tán Tu".

## 8. Hắc Phong Cốc – `MAP_104` (60×45, 3 tầng so le, Ngưng Khí 7–9)

- **Bố cục:**
  - Đáy hẻm (tầng 0): Phong Lang.
  - Bậc đá giữa lệch trái (tầng 1): Thạch Quỷ.
  - Đỉnh hẻm gió (tầng 2): thủ lĩnh **Hắc Phong Lang Vương**.
  - Vách đá đen cao, cliff cao nhất lớp 1.
- **Gió:** cứ 20 giây có 1 đợt gió đẩy nhẹ người chơi về phía Đông (VFX cát bay). Quái không bị đẩy.
- **B103 – trận danh dự cuối Ngưng Khí:** sân đá trên đỉnh hẻm. Đệ tử tông lớn tới ép sáp nhập; người chơi đấu 1:1, NPC đồng môn đứng xem. Thắng thì mở đường tới Quyết Minh Cốc và độ kiếp.
- **Gốc:** Huyền Đạo Tông ép các tông nhỏ sáp nhập (truyện ch.58–68 ⚠; phim tập 12–14 ⚠). Trong truyện, trận diễn ra ở quảng trường Hằng Nhạc. Game đặt sân đấu ở đỉnh hẻm, **tiền đồn Huyền Đạo Tông chặn đường lên tông của người chơi**. Tên hẻm do game đặt.
- **Điểm nhấn:** cột đá gió khoét (`OBJ_104_COT_DA_KHOET`), cờ Huyền Đạo Tông cắm dọc đường lên đỉnh (`OBJ_104_CO_HUYEN_DAO`), sân đá đỉnh hẻm nứt toác + cột đá gãy + pháp bảo gãy (`OBJ_104_COT_GAY`, `OBJ_104_PHAP_BAO_GAY`).
- **B103:** đệ tử Huyền Đạo Tông (`boss_v11` đã đổi tên).
- **Không khí:** trời xám, gió rít, lá khô xoáy.
- **Bí mật:** hang sói con sau vách lệch (giữ như cũ, rơi trứng thú cưng hiếm tỉ lệ thấp).

## 9. Quyết Minh Cốc – `MAP_201` (60×45, 3 tầng, Trúc Cơ 1)

- **Bố cục:**
  - Tầng 0 là **vực sâu không đi được**: nền đen, sương tím, hồn ma bay trôi (chỉ là trang trí).
  - Người chơi đi trên các gờ đá tầng 1–2 hai bên vực.
  - **Cầu treo** dài 12 ô nối Tây – Đông.
  - Thủ lĩnh **U Hồn Quỷ Tướng** đứng giữa cầu.
- **Ý nghĩa:** map đầu tiên sau khi lên Trúc Cơ. Cảm giác "đã sang một cấp độ nguy hiểm khác".
- **Gốc:** Quyết Minh Cốc, nơi kết thúc giai đoạn Triệu Quốc (truyện ch.105–117; phim tập 21–24): hai vách dựng khép trời, sương xám, khe nứt không gian.
- **Điểm nhấn:**
  - hai vách đá dựng khép trời;
  - cầu treo gỗ mục (`OBJ_201_CAU_TREO`, game thêm cho lối chơi);
  - **khe nứt không gian tím xanh** lơ lửng ở nền xa phía Bắc (`OBJ_201_KHE_NUT`). Chưa vào được: mồi lớp 2 **Vực Ngoại Chiến Trường**, đúng thứ tự truyện (ch.118).
  - hồn đăng dọc vách (`OBJ_201_HON_DANG`, âm khí kiểu Thi Âm Tông).
- **Không khí:** sương xám, tím xanh từ khe nứt, cát đá bay.
- **Bí mật:** gờ đá dưới cầu (đi bằng bậc khuất), có mảnh truyện mở đầu lớp 2.
- **Không lấy hang Phong Nhãn** (G17 đề xuất): truyện đặt hang đó cạnh Hằng Nhạc, nên đã chuyển sang Hằng Nhạc Hậu Sơn.
- **Cuối lớp 1:** NPC truyền tin báo "Tu Ma Hải đang náo loạn" → hook lớp 2.

## 10. Linh Huyệt – `MAP_903` (40×40, sửa từ "phẳng" thành 3 phòng)

```
 [Cổng] → Phòng 1: sóng quái 2 đợt → Phòng 2: hành lang bậc đá (bẫy linh mạch phun, né) → Phòng 3: Huyệt Tâm – thủ lĩnh
          (tầng 0)                     (lên tầng 1)                                      (tầng 1, vòng sáng linh mạch)
```

- **Đội 2–5 người**, ghép đội tự động, 10 phút (Q99). Máu và sát thương quái theo số người (`server_config.pho_ban_so_nguoi`).
- **Thưởng cuối:** rương theo đóng góp. Lần đầu luôn rơi 1 món độ tinh cao (mồi đồ hiếm đầu – điểm chạm 4).
- **Gốc:** động bế quan khoét vách, cửa đá (truyện, Hằng Nhạc Phái); linh khí kiểu Linh Tuyền. Tên phó bản do game đặt.
- **Điểm nhấn:** cửa đá khắc trận văn ở lối vào (`OBJ_903_CUA_DA`), tinh thể mạch linh khí xanh ngọc dọc vách (`OBJ_903_MACH_LINH`), đài đá bế quan có suối linh khí ở phòng 3 (`OBJ_903_DAI_BE_QUAN`).
- **Không khí:** hang đá ngọc lam phát sáng, mạch linh khí chảy trên sàn.
- **Bí mật:** tường nứt ở phòng 2 (`OBJ_903_TUONG_NUT`), đánh vỡ mở kho nhỏ (linh thảo).

## 11. Cách Claude Code làm map

1. Dùng tileset theo `map.csv.tileset` + `map_brief.tileset_pixellab`.
2. Dựng theo sơ đồ ở trên + bảng `map_brief` (tầng, khu, lối nối) + **đường chính `map_duong.csv`** (đường đất / đá vẽ đúng các điểm này).
3. Điểm spawn đặt theo `spawn.csv`. Sửa vị trí, số quái hay đường thì chạy lại `python tools/v11/can_bang_map_lop1.py docs/gdd/data`: phải ra **0 bãi trượt, 0 lỗi vị trí** (mã thoát 0).
4. Chụp 1 ảnh toàn map + 1 ảnh ở cổng vào, tự kiểm 9 luật M1–M9. Map nào trượt thì sửa trước khi làm map kế.

## 12. Cân bằng map (Q103, tính bằng `tools/v11/can_bang_map_lop1.py`)

Trước 13/12 bãi quái ở 5 map **cùng một bộ tọa độ mẫu** (15,14 / 43,14 / 17,34 / 43,32). Đó là đặt bừa. Hậu Sơn còn đặt quái ngược với sơ đồ. Đã sửa. Mọi số dưới đây do công cụ tính, chạy lại được.

**Đầu vào:**
- Tốc chạy 4 ô/giây.
- Đánh thường 0,8 giây/đòn, quái thường chết sau 3 đòn (file 01, 06).
- Khu đầy = 24 người (30 người/khu × 80% ngưỡng mở khu mới, file 25).
- Mục tiêu 360 con/giờ quy đổi (file 06).

**Luật đạt:**

| # | Luật | Vì sao |
| --- | --- | --- |
| C1 | Khu đầy (24 người chia theo số quái), mỗi người còn **≥ 50%** tốc hạ quái so với lúc đánh một mình | Thời gian đứng chờ quái không quá một nửa |
| C2 | Dồn 1,5 lần người vào 1 bãi (nhiệm vụ cùng loại quái) vẫn còn **≥ 35%** | Giờ cao điểm, nhiệm vụ chính dồn người |
| C3 | Bãi cách mép map ≥ 3 ô, cách bãi khác ≥ 4 ô, cách cổng ≥ 6 ô | Vào map không bị quái vồ; các bãi không dính nhau |
| C4 | Đường chính (`map_duong.csv`) cách tâm bãi ≥ bán kính + 1; mọi cổng nằm trên đường chính | Luật M8: người đi ngang không bị kéo đánh |
| C5 | Từ cổng vào tới bãi gần nhất ≤ 8 giây chạy | Không phải đi lâu mới gặp việc |

**Kết quả** (cấu hình cũ 12 quái / 8 giây / bán kính 6: khu đầy còn 37–51%, dồn người 26%):

| Map | Bãi | Quái/bãi | Hồi | Bán kính | Khu đầy | Dồn ×1,5 |
| --- | --- | --- | --- | --- | --- | --- |
| Ngoại Ô `MAP_101` | 3 | 16 | 6 giây | 5 | 58% | 39% |
| Hậu Sơn `MAP_102` | 3 | 16 | 6 giây | 7 | 58% | 39% |
| Mê Vụ Lâm `MAP_103` | 4 | 16 | 6 giây | 6 | 76% | 52% |
| Hắc Phong Cốc `MAP_104` | 3 | 16 | 6 giây | 7 | 58% | 39% |
| Quyết Minh Cốc `MAP_201` | 4 | 16 | 6 giây | 6 | 76% | 52% |

- Luật vị trí C3–C5: **0 lỗi**.
- Đường đi: cổng → bãi gần nhất 2–4 giây; xuyên map cổng ↔ cổng ≤ 19 giây.

**Thời gian ở map** (từ `level_exp.csv`; quái góp 50% tu vi):

| Map | Level | GQĐ | Quái phải hạ |
| --- | --- | --- | --- |
| Hậu Sơn | 1–3 | 6,7 | ≈ 2.200 |
| Mê Vụ Lâm | 4–6 | 10,2 | ≈ 3.400 |
| Hắc Phong Cốc | 7–9 | 15,6 | ≈ 3.900 |
| Quyết Minh Cốc | 10–12 | 15,7 | ≈ 5.200 |

Hệ quả bố cục: Hắc Phong Cốc là map người chơi ở lâu nhất lớp 1 (khoảng ngày 2–3), nên phải có nhiều điểm nhấn và bí mật nhất.

## 13. Gốc truyện và phim của map (Q103 → chốt Q106 theo G17)

Nguồn: `nguon/gemini-G17-dia-hinh-map-lop1.md`, đối chiếu ở `doi_chieu_g17.md`.

| Map | Tên (Q101: tên theo truyện khi truyện có) | Gốc |
| --- | --- | --- |
| `MAP_001` | Vương Gia Thôn | Làng họ Vương, ch.1–2, phim tập 1. Tên mô tả vì truyện không đặt tên ⚠ |
| `MAP_101` | Ngoại Ô Vương Gia | Đường núi tới chân Hằng Nhạc, ch.2 |
| `MAP_002` | Hằng Nhạc Trấn | Điểm tập kết thi tuyển dưới chân núi, ch.2–4. Tên trấn tự đặt ⚠ |
| `MAP_003/005/006` | (giữ tên Q20) | Kiến trúc theo Hằng Nhạc Phái, ch.2–65, phim tập 2–12 |
| `MAP_102` | Hằng Nhạc Hậu Sơn | ch.5–20, phim tập 3–5 |
| `MAP_103` | Mê Vụ Lâm | Rừng hoang Triệu Quốc, ch.65–90. Tên tự đặt ⚠ |
| `MAP_104` | Hắc Phong Cốc | Huyền Đạo ép sáp nhập, ch.58–68 ⚠. Tên tự đặt |
| `MAP_201` | Quyết Minh Cốc | ch.105–117, phim tập 21–24. Khe nứt → lớp 2 Vực Ngoại |
| `MAP_903` | Linh Huyệt | Động bế quan + Linh Tuyền. Tên tự đặt |

**Thứ tự tiến trình khớp truyện:** làng (ch.1) → đường núi (ch.2) → chân núi thi tuyển (ch.2–4) → tông + hậu sơn (ch.5–20) → rừng hoang (ch.65–90) → Huyền Đạo ép sáp nhập (ch.58–68) → Quyết Minh Cốc (ch.105–117) → lớp 2 Vực Ngoại (ch.118).

Chỉ rừng hoang (Mê Vụ Lâm) đứng trước trận Huyền Đạo trong game. Đây là đảo thứ tự có chủ đích: trận ép sáp nhập là đỉnh cảm xúc cuối Ngưng Khí (B103), nên đặt sau cùng.

**Bảng màu:** lấy từ phim, ép về bảng 40 màu + 6 màu môi trường (file 22 §1.2).

**Ảnh hưởng thứ tự làm:** G17 đã có. Claude Code dựng map đủ trang trí theo §14, không cần đợi khối xám nữa.

## 14. Bảng thông số vẽ map lớp 1 (Q106) – nguồn `data/map_thong_so_lop1.csv`

| Map | Tileset | Màu chủ đạo (bảng 46 màu) | Lớp phủ | Landmark (asset) | Tile cần vẽ thêm |
| --- | --- | --- | --- | --- | --- |
| Vương Gia Thôn | TS_DQ | `#6B4423` gỗ, `#D9B26F` tường bùn, `#6E6A63` ngói, `#6B8E4E` lá, `#E8B28F` nắng | nắng ấm 10% | cổ thụ, xưởng mộc, cổng làng, nhà dân, giếng; nền xa Hằng Nhạc | đường đất, rào tre, ruộng lúa, bờ suối đá cuội |
| Ngoại Ô Vương Gia | TS_DQ | `#9BD45A` `#4CAF50` cỏ, `#A0703C` đất, `#D9B26F` lúa, `#BFE3F2` suối | – | cầu gỗ, lều săn; nền xa Hằng Nhạc | ruộng bậc thang, suối cạn, gò cỏ |
| Hằng Nhạc Trấn | TS_TM | `#9A948A` đá, `#E6E6E6` mây, `#2E473B` thông, `#4A4741` đất núi, `#9AB8CC` trời xa | sương sáng 10% | **Thạch Giai**, đài tuyển 3 cờ, cổng chào, hòm bậc 99, trận truyền tống | bậc đá rêu (autotile bậc), phố lát đá, quảng trường |
| 3 tông | TS_TM | `#2F4858` ngói, `#7A2E2E` cột, `#D8DEE6` đá trắng, `#5A6B7A` núi, `#FFE08A` nắng | theo phái | 13 công trình + lầu chuông + Tạp Vụ Xứ / phái | sân phiến đá, bậc nhiều tầng, lan can trắng, vách khoét động |
| Hằng Nhạc Hậu Sơn | TS_DQ | `#488B8F` nước ngọc, `#2E473B` rừng, `#6E6A63` đá cuội, `#E6E6E6` sương, `#B8902A` hồ lô | sương 15% + tia nắng | Linh Tuyền + thác, hồ lô trôi, hang Phong Nhãn | suối nước ngọc (4 frame), rừng trúc, rừng thông, vách có hang |
| Mê Vụ Lâm | TS_DQ | `#2E473B` `#6B8E4E` rừng, `#9AB8CC` `#D8DEE6` sương, `#4A4741` rễ | sương 20%, nhìn 6 ô | cổ thụ chết trắng, miếu đổ, đèn đá, bia tán tu, bậc đá chìm | mặt hồ, đảo nhỏ, cầu tre, rễ trồi |
| Hắc Phong Cốc | TS_ND | `#4E4A5E` đá xám, `#1F6FB2` cờ Huyền Đạo, `#E8C547` kim, `#7A2E2E` đỏ thẫm, `#2B2523` đen | xám lạnh 15% | cột đá khoét, cờ Huyền Đạo, sân nứt + cột gãy + pháp bảo gãy | vách đá đen cao 2 ô, đáy hẻm cát sỏi, bậc so le |
| Quyết Minh Cốc | TS_ND | `#4A4741` đá cằn, `#9A948A` sương, `#6B4C9A` tím khe nứt, `#3FA9F5` điện, `#1B1B24` vực | xám tím 25% | cầu treo, **khe nứt không gian** (nền xa), hồn đăng | gờ đá hẹp, mép vực, vực sương |
| Linh Huyệt | TS_ND | `#1B1B24` `#4E4A5E` đá, `#2E473B` rêu, `#488B8F` ngọc, `#D8DEE6` sáng | tối 30% | cửa đá trận văn, mạch linh khí, đài bế quan, tường nứt | sàn hang ướt, vách hang, mạch linh khí trên sàn (4 frame) |

Tổng asset mới: **31 vật thể map** (`OBJ_*`) + **6 công trình tông** (`BLD_<P>_LAUCHUONG`, `BLD_<P>_TAPVU`). Đã thêm vào `asset_list.csv`, lớp 1 tự xếp trong `lop_asset.csv`.



---

## FILE: `phan_tich_ui_ux_lop1.md`

# Phân tích UI/UX lớp 1 – Tán Tu (studio, 13/12/2026, Q102)

> Studio tự phân tích và tự chốt. **Không lấy UI cũ làm chuẩn:** canvas UI cũ là bản dựng tạm từ NSO (khách hàng xác nhận 13/12), chưa qua phân tích, và có rủi ro bản quyền. Bản HUD v1, v2 của studio sáng 13/12 cũng bị chấm lại ở §5.
> File này là **lý do**; `ui_lop1.md` là **quy định** Claude Code làm theo.

## 1. Quy trình studio dùng

1. Bối cảnh người chơi và thiết bị (§2).
2. Quy ước chung của dòng game: thứ người chơi đã quen tay, **không chép riêng game nào** (§3).
3. Thước đo đo được: kích thước, vùng ngón cái, thứ bậc thông tin (§4).
4. Chấm các bản hiện có theo thước đo (§5).
5. Chốt bố cục, có tọa độ (§6). Dựng mockup (Design "Tán Tu – UI lớp 1").
6. Thử trên điện thoại thật ở mốc M5. Có tiêu chí đạt (§7). Trượt thì sửa theo số đo, không theo cảm tính.

## 2. Bối cảnh

| Mục | Thực tế | Hệ quả cho UI |
| --- | --- | --- |
| Thiết bị | Điện thoại 6–6,7 inch, cầm ngang, 2 ngón cái | Chỉ có 2 vùng chạm thoải mái: góc dưới trái, góc dưới phải |
| Phiên chơi | 5–30 phút, nhiều lúc treo máy, xem lướt | Thông tin quan trọng phải **nhìn liếc 1 giây là đọc được** |
| Vòng lõi tu tiên | Đánh quái → tu vi → đột phá cảnh giới | **Thanh tu vi là thước tiến bộ chính**, phải luôn thấy, không giấu thành vòng nhỏ |
| Người chơi | Đã quen game nhập vai mobile (kiếm hiệp, tu tiên) | Đặt nút đúng chỗ họ quen thì không cần dạy |
| Màn hình | Tai thỏ / camera hai bên, thanh home ở đáy | Chừa vùng an toàn: trái / phải 44 px, đáy 20 px (khung 1280×720) |

## 3. Quy ước dòng game (MMO nhập vai mobile ngang)

Đây là quy ước **chung của cả dòng game**, không phải của riêng một game nào:

- **Tay trái di chuyển.** Cần điều khiển nổi ở nửa trái dưới.
- **Tay phải đánh.** Nút đánh to ở góc dưới phải. Các ô chiêu **xếp vòng cung quanh nút đánh**, để ngón cái chỉ xoay, không phải nhấc tay đi xa.
- **Trên trái: bản thân.** Gồm chân dung, cảnh giới, máu, mana, thanh tiến bộ, buff.
- **Trên phải: thế giới.** Gồm bản đồ nhỏ, lối vào hoạt động, nút menu gom các bảng.
- **Trên giữa: mục tiêu đang đánh** (tên, máu) và dòng thông báo hệ thống.
- **Trái giữa:** nhiệm vụ đang theo dõi, đội.
- **Dưới giữa:** chat thu nhỏ, thông báo nhặt đồ. Đây là vùng chỉ để nhìn, ít bấm.
- **Bảng chức năng** (túi, nhân vật, kỹ năng…) gom vào **một nút menu**, không trải thành hàng nút ở đáy màn hình.

## 4. Thước đo

### 4.1 Kích thước vật lý

Điện thoại 6,1 inch cầm ngang có chiều cao màn khoảng 7 cm. Khung thiết kế cao 720 px, nên **1 px ≈ 0,1 mm**.

Hướng dẫn chung của iOS và Android: vùng chạm tối thiểu khoảng 7–9 mm. Studio đặt:

| Loại nút | Tối thiểu (khung 1280×720) | ≈ mm | Ví dụ |
| --- | --- | --- | --- |
| Nút đánh | 120 | 12 | Đánh |
| Nút dùng liên tục khi đánh | 84 | 8,5 | Ô chiêu |
| Nút dùng thỉnh thoảng khi đánh | 72 | 7 | Bình máu, bình linh lực, đổi mục tiêu |
| Nút ngoài lúc đánh | 64 | 6,5 | Cưỡi, tự đánh, lối vào hoạt động, icon trong menu |
| Khoảng cách giữa 2 vùng chạm | ≥ 12 | 1,2 | |

### 4.2 Vùng ngón cái phải

- Điểm tựa của ngón cái phải khoảng (1230, 700).
- **Vùng thoải mái:** bán kính ≈ 350 px quanh điểm tựa (khoảng 3,5 cm). Mọi nút dùng khi đánh phải nằm trong vùng này.
- **Vùng với tới được:** 350–500 px. Dành cho nút thỉnh thoảng mới bấm.
- Ngoài 500 px: chỉ đặt thứ để nhìn hoặc thứ bấm khi không đánh.

### 4.3 Thứ bậc thông tin khi đang đánh

1. Máu bản thân.
2. Máu mục tiêu.
3. Hồi chiêu.
4. Tu vi tăng.
5. Thông báo rơi đồ.
6. Còn lại: chat, nhiệm vụ, hoạt động. Nhóm này không được tranh chỗ với nhóm 1–4.

## 5. Chấm các bản (U1–U8)

| # | Tiêu chí | Canvas cũ (NSO tạm) | v1 (sáng 13/12) | v2 (08:45) |
| --- | --- | --- | --- | --- |
| U1 | Ô chiêu nằm trong vùng thoải mái ngón cái phải | ✗ (hàng giữa đáy, xa 380–800 px) | ✗ (lưới, nút Đánh nằm trái lưới) | ✗ (hàng giữa đáy) |
| U2 | Ô chiêu ≥ 84 px | ✗ 64 | ✗ 64 | ✗ 64 |
| U3 | Nút đánh ≥ 120 px, sát góc phải | ✓ | ✗ lệch vào giữa | ✓ |
| U4 | Không có hàng nút chức năng ở đáy | ✓ | ✗ | ✓ |
| U5 | Tu vi luôn thấy, đọc được % | ✗ vòng nhỏ quanh avatar | ✓ thanh đáy | ✗ vòng nhỏ |
| U6 | Có khung mục tiêu (tên + máu) trên giữa | ✗ | ✗ | ✗ |
| U7 | Tôn trọng vùng an toàn 44 / 20 px | ✗ | ✗ | ✗ |
| U8 | Không chồng lấn, khoảng cách ≥ 12 px | ? | ✗ (2 px) | ✓ |

**Kết luận:** cả 3 bản đều trượt U1, U2, U6, U7. Studio làm **bản v3** từ §3–§4. Bản v2 bỏ, vì phần lớn chép bố cục canvas cũ.

## 6. HUD v3: bố cục chốt (khung 1280×720)

| Vùng | Thành phần | Tọa độ / cỡ | Thước đo đạt |
| --- | --- | --- | --- |
| A trên trái | Chân dung 88; tên, cảnh giới; thanh máu; thanh linh lực; **thanh tu vi vàng có %**; hàng buff có giờ còn lại | x 44–410, y 12–150 | U5 |
| B trái giữa | 2 tab Nhiệm vụ / Đội, tối đa 3 dòng, thu gọn | x 44–294, y 168–300 | |
| C trên giữa | Dải thông báo ① (y 12–42); **khung mục tiêu**: tên, cấp, thanh máu (y 52–100) | tâm x 640 | U6 |
| D trên phải | Bản đồ nhỏ 160×120 + tên map; lối vào Quà, Hoạt động (Ø 60, có đồng hồ đếm ngược); linh thạch; nút MENU 110×48. MENU mở **một hàng 8 icon Ø 64** | bản đồ x 1076–1236; menu y 198–300 | U4 |
| E dưới trái | Cần điều khiển nổi Ø 200 (tâm 180, 560); chạm đâu ở nửa trái dưới thì tâm dời tới đó | x 80–280 | |
| F dưới giữa | Dải thông báo ② (y ≈ 585); chat 2 dòng, chạm để mở | x 330–730, y 610–676 | |
| G dưới phải | Nút **Đánh Ø 132**, tâm (1120, 590). **4 ô chiêu Ø 84 trên vòng cung bán kính 140**, góc 180°/140°/100°/60°. Bình máu, bình linh lực Ø 72 bên trái vòng. Đổi mục tiêu Ø 72 tâm (945, 440). Cưỡi, Tự đánh Ø 68 phía trên vòng | toàn cụm trong bán kính 400 px quanh (1230, 700) | U1–U3 |

Ghi chú:
- **Lớp 2 trở đi:** chiêu 5–8 ở **trang 2**, vuốt trên vòng cung để đổi trang. Không thêm ô.
- **Khi đang đánh:** vùng D mờ 50%, vùng B thu còn 1 dòng.
- **Treo máy:** nút Tự đánh sáng viền xanh, vòng cung chiêu tự nháy theo chiêu đang dùng.

## 7. Thử trên máy thật (tiêu chí đạt ở mốc M5)

- 5 người chưa từng chơi, mỗi người 10 phút đánh quái và mở túi.
- **Chạm trượt** (bấm sai nút, hoặc bấm không ăn) < 5% số lần chạm.
- Mở được Túi lần đầu trong ≤ 5 giây, không cần hướng dẫn.
- Nói đúng "tu vi đang bao nhiêu %" khi được hỏi bất chợt: 5/5 người.
- Đánh 1 phút không có lần nào **nhìn xuống tay** để tìm ô chiêu. Quan sát bằng quay màn hình + camera.
- Trượt tiêu chí nào: sửa đúng số đo ở §4 (to nút hơn, dời vị trí), ghi `docs/TU_QUYET.md`.

## 8. Thông báo trên màn chơi

Các kiểu thông báo ở `ui_lop1.md` §6 là quy ước chung của dòng game, studio tự chọn. Gồm: dải chạy trên, dải dưới, khung tên map, bong bóng NPC, số bay. Canvas cũ chỉ là một ví dụ có cùng kiểu đó, **không phải nguồn**.

Thông số chốt:
- Thời gian hiện mỗi tin.
- Hàng đợi 11 tin.
- Gộp tin trùng.
- Thứ tự ưu tiên.

Kiểm lại ở mốc M5 cùng §7.

## 9. Màn chức năng (chọn phái, độ kiếp, cường hóa, túi…) – luật chung (Q107)

| Mục | Luật |
| --- | --- |
| Chữ | Thân ≥ 16 px (khung 1280×720 ≈ 1,6 mm), tiêu đề màn ≥ 28 px, tên mục ≥ 22 px. Một dòng tên không xuống hàng |
| Nút chính | Cao ≥ 72 px, đặt **dưới phải** (tầm ngón cái phải). Một màn chỉ một nút chính |
| Nút phụ | Cao ≥ 64 px, bên trái nút chính |
| Đóng / quay lại | Ø 64, góc trên (đóng: trên phải; quay lại: trên trái) |
| Thẻ chọn | Cả thẻ là vùng chạm, cao ≥ 160 px. Thẻ đang chọn nổi lên + viền màu |
| Vùng an toàn | Trái / phải 44 px, đáy 20 px |
| Nội dung | Chữ và số lấy từ dữ liệu, không viết tay. Mockup v1 mô tả phái Hỏa "pháp tầm xa" và Thủy "hồi máu" là **sai dữ liệu** (`sect.csv`: Hỏa cận chiến hộ thủ, Thủy khống chế quạt ngọc) – đã sửa |

**Chấm 3 màn:**
- v1 trượt chữ (12–13 px) và nút chính (cao 32–40 px).
- v2 đạt cả 7 luật: `ui_mockup/`.



---

## FILE: `ui_lop1.md`

# Giao diện lớp 1 – Tán Tu: Bên Lề Thiên Đạo (13/12/2026)

> **Bổ sung cho file 11.** File 11 có danh sách màn hình và chức năng; file này thêm phần **nhìn và cảm giác** cho các màn lớp 1. Mockup xem được nằm ở artifact Design "Tán Tu – UI lớp 1".
> **Màn hình:** ngang, **khung thiết kế 1280×720**, vùng an toàn trái / phải 44 px, đáy 20 px (Q102). Số đo trong file này đều theo khung đó.
> **Bảng màu, font:** theo file 22 §1.3.

## 1. Hướng thị giác: "ngọc giản trên đá"

| Thành phần | Quy cách |
| --- | --- |
| Khung | (Bảng màu UI 45 màu: file 22 §1.3) Đá xanh xám tối `#2E3A36` mờ 92%; viền vàng đồng `#B8902A` 2 px; 4 góc có hoa văn mây cuộn (sprite 24×24, lặp ở mọi khung) |
| Tiêu đề khung | Treo trên **thẻ ngọc giản** (dải tre vàng nhạt `#F2EBD9`, chữ `#2B2523`, font serif) đè lên mép trên khung 50% |
| Nút chính | Phiến đồng `#6B5A2A`, viền `#E8C547`, chữ `#FFF2B3`. Nhấn thì lún 4 px, sáng viền 120 ms |
| Ô vật phẩm | 80×80 (≥ 64), nền tối `#1B1B24`, viền theo phẩm. **Phẩm cao (Hoàn Mỹ):** viền vàng có 1 điểm sáng chạy vòng quanh (2 giây / vòng) |
| Thanh máu / pháp lực | Ống ngọc: viền đồng, lõi màu, vạch sáng chạy khi hồi. Mất máu thì phần mất **giữ màu trắng 300 ms rồi tụt** (thấy được cú đánh to) |
| Chuyển động | Khung mở: trượt 24 px + hiện dần 160 ms. Đóng: 120 ms. Không có hiệu ứng nào chặn thao tác quá 200 ms |
| Âm thanh UI | Có tiếng chạm, mở khung, nhận đồ, lên cấp (file 22 §3.3). Lớp 1 dùng âm tạm nhưng **phải có** |

## 2. Các màn lớp 1 (12 màn)

| # | Mã | Màn | Điểm "đã mắt" bắt buộc |
| --- | --- | --- | --- |
| 1 | `UI_LOGIN` | Đăng nhập + chọn máy chủ | Nền là cảnh Vương Gia Thôn chuyển động chậm (parallax 3 lớp), logo hiện bằng nét bút lông |
| 2 | `UI_TAONHANVAT` | Tạo nhân vật | Nhân vật đứng / chạy / vung tay xem trước; 6 màu tóc; tên kiểm trùng ngay khi gõ |
| 3 | `UI_HUD` | Màn chơi | Bố cục HUD v3 (§7, thay file 11 §2). **Lớp 1 ẩn:** Gia tộc, Nạp, Trân Bảo, Sự kiện (Q99, file 07 §3b.1). Nút hiện dần theo mốc mở |
| 4 | `UI_CHONPHAI` | Bàn tuyển đệ tử (3 phái) | 3 thẻ dọc như cờ tông; chạm thẻ thì nhân vật mẫu **diễn chiêu đặc trưng** + 3 dòng (vai trò, độ khó, lối đánh) |
| 5 | `UI_NHANVAT` | Nhân vật | Hình nhân vật giữa, 10 ô đồ quanh; lực chiến **nhảy số** khi đổi đồ |
| 6 | `UI_TUI` | Túi | Lưới 6 cột; đồ mới có chấm sáng; nhặt đồ hiếm thì icon bay từ màn chơi vào nút Túi |
| 7 | `UI_KYNANG` | Kỹ năng | Ô chiêu lớn, xem trước VFX lặp ở khung phải; kéo vào ô phím tắt |
| 8 | `UI_NHIEMVU` + `UI_HOITHOAI` | Nhiệm vụ, hội thoại | Chân dung NPC nửa người, chữ chạy theo từng chữ (chạm để hiện hết) |
| 9 | `UI_CUONGHOA` | Cường hóa | Đồ đặt giữa lò; thành công thì **sáng bùng + rung nhẹ**; thất bại thì khói xám + tiếng xèo. Từ +8 vũ khí phát sáng ngay trên nhân vật |
| 10 | `UI_DOKIEP` + `UI_HUD_THIENKIEP` | Chuẩn bị độ kiếp, trong kiếp | Mây đen tụ dần; mỗi đợt sét lớn hơn; **4 thẻ** chọn trong 5 giây; qua kiếp thì ánh vàng từ trời rọi xuống, chữ "TRÚC CƠ" bằng nét bút lông |
| 11 | `UI_DOI` + `UI_GHEPDOI` | Tổ đội, ghép đội Linh Huyệt | Khung 5 người bên trái HUD; ghép đội có vòng đếm và "Đã tìm thấy 3/5" |
| 12 | `UI_CHAT` | Chat (Thế giới, Tông, Đội, Riêng) | Kênh Tông có màu phái; tin hệ thống (đồ hiếm, qua kiếp) nổi bật trên kênh Thế giới |

## 3. Khoảnh khắc "lên tay" phải có trong lớp 1

| Khoảnh khắc | Phản hồi |
| --- | --- |
| Lên tầng | Cột sáng từ chân, chữ "Ngưng Khí · Tầng 4" giữa màn 1,2 giây, âm chuông |
| Nhặt đồ phẩm cao | Cột sáng màu phẩm trên đồ rơi (thấy từ xa); nhặt thì chậm thời gian 80 ms + tiếng ngân |
| Đồ Hoàn Mỹ | Thông báo toàn kênh Thế giới (lớp 1 có máy chủ – Q101) |
| Mở tính năng | Icon bay vào HUD (`UC_MOKHOA`) |
| Nhận tọa kỵ đầu | Cảnh ngắn 2 giây: con lừa chạy tới, nhân vật nhảy lên |
| Qua kiếp | Như dòng 10 ở trên. Cả kênh Tông được thông báo |

## 4. Phản hồi chiến đấu trên UI

Bổ sung file 22 §2b:

- **Số bay:** đánh thường trắng, chí mạng vàng to ×1,5 và nảy, chiêu theo màu hệ (Kim / Hỏa / Thủy), nhận sát thương màu đỏ.
- Gộp số khi > 6 số trong 0,5 giây.
- **Ô chiêu:**
  - vòng quét hồi chiêu;
  - 0,3 giây trước khi hồi xong thì viền lóe;
  - bấm lúc chưa hồi thì ô rung nhẹ (không hiện chữ lỗi).
- **Thanh máu quái** hiện trên đầu khi bị đánh. Boss có thanh lớn trên cùng màn hình, kèm tên và pha.

## 5. Tiêu chí xong

1. 12 màn có đủ trạng thái: rỗng, đầy, lỗi, đang tải.
2. Mọi nút đạt số đo §7 (HUD) và `phan_tich_ui_ux_lop1.md` §9 (màn chức năng): nút nhỏ nhất 64 px ở khung 1280×720.
3. Font hiện đúng "ĐỘ KIẾP", "Ngũ Hành Viên Mãn".
4. Quay video 60 giây chơi tân thủ: người xem không chơi game vẫn hiểu đang làm gì.

## 6. Thông báo trên màn chơi (quy ước chung của dòng game, studio chọn – `phan_tich_ui_ux_lop1.md` §8)

Các dạng dưới là quy ước chung của dòng game, studio tự chọn và tự đặt số. **Không lấy canvas UI cũ làm nguồn** (bản tạm dựng từ NSO, Q102). Màu theo §1.

| # | Dạng | Vị trí | Hành vi |
| --- | --- | --- | --- |
| ① | **Dải chữ chạy trên** | Sát mép trên, cao 30 px, nền tối mờ 55% | Trượt vào từ phải, đứng 2,7 giây (tin hệ thống 5 giây), chạy sang trái. Hàng đợi 11 tin; tin trùng 8 ký tự đầu thì gộp. Màu: vàng = hệ thống / boss, kem = kênh Thế giới |
| ② | **Dải chữ chạy dưới** | Giữa dưới, trên hàng nút, rộng 760 px | Như ① nhưng đứng 0,7 giây. Vàng = nhận đồ, đỏ = lỗi (túi đầy…), trắng = thường. Ẩn khi đang mở hộp thoại; không đè vùng nút cảm ứng |
| ③ | **Khung tên map** | Giữa trên | Hiện 5 giây khi vào map rồi ẩn: tên map + dòng nhỏ "Khu an toàn" / "Khu PK". **Nằm dưới cửa sổ** MENU / NPC (phương án C khách hàng chốt 26/11). Có kiểu "đang tải" với vòng quay |
| ⑨ | **Bong bóng lời thoại NPC** | Trên đầu NPC | Trồi lên 0,2 giây, mỗi NPC 1 bong bóng, tự mờ sau 4 giây |
| ⑩ | **Chữ nổi** | Trên đầu nhân vật | Theo §4 (số bay) và file 22 §2b.2 |
| ⑪ | **Hiệu ứng hình thay chữ** | Quanh nhân vật | Hồi máu: vòng sáng xanh lá thay cho chữ khi hồi nhỏ |
| ⑫ | **Menu hàng ô** | Đáy màn khi nói chuyện với NPC | Lớp 1 dùng nút trong khung hội thoại (như dự án đang làm); hàng ô để dự phòng |

**Ưu tiên khi nhiều thông báo cùng lúc:** cảnh báo boss > độ kiếp > đồ hiếm > nhiệm vụ > chat. Thông báo kênh Thế giới về đồ Hoàn Mỹ / qua kiếp (§3) đi vào dải ①.

**Các màn chức năng khác** (Túi, Trang bị, Kỹ năng, Cảnh giới, Shop, Lò rèn…): Claude Code dựng theo danh sách file 11 + luật `phan_tich_ui_ux_lop1.md` §9 + khung §1. **Không** dùng canvas UI cũ làm tham chiếu (Q102).

## 7. HUD màn chơi v3 (13/12, Q102 – thay bố cục file 11 §2)

Lý do và số đo: `phan_tich_ui_ux_lop1.md`. **Không dùng canvas UI cũ làm tham chiếu**, vì canvas đó dựng tạm từ NSO.

Bảng tọa độ chốt ở `phan_tich_ui_ux_lop1.md` §6. Mẫu: artboard "HUD – màn chơi (v3)" trong Design.

Luật bắt buộc:
- Nút đánh Ø ≥ 120. Ô chiêu Ø ≥ 84, **xếp vòng cung quanh nút đánh**. Nút dùng thỉnh thoảng Ø ≥ 72, nút ngoài lúc đánh Ø ≥ 64. Khoảng cách giữa 2 vùng chạm ≥ 12 px.
- Mọi nút dùng khi đánh nằm trong bán kính 400 px quanh điểm (1230, 700).
- Vùng an toàn: trái / phải 44 px, đáy 20 px. Không đặt nút trong vùng này.
- Thanh tu vi có % luôn hiện ở khung bản thân.
- Có khung mục tiêu trên giữa khi đang chọn mục tiêu.
- Chức năng gom vào MENU, không có hàng nút ở đáy.
- Khung 1280×720 là khung thiết kế. Unity dùng Canvas Scaler theo chiều cao 720, giữ tỉ lệ, neo từng vùng vào góc của nó.

> **Q107 (13/12):** 3 màn chọn phái, độ kiếp, cường hóa làm lại theo `phan_tich_ui_ux_lop1.md` §9. Ảnh và mã ở `ui_mockup/`. Mọi màn chức năng khác của lớp 1 theo cùng luật §9.



---

## FILE: `art_bible_lop1.md`

# Art bible lớp 1 – Tán Tu: Bên Lề Thiên Đạo (13/12/2026)

> **Gộp và làm rõ** file 22 §1–§4, 13, 40, 43 cho lớp 1. Danh sách asset lớp 1: `data/lop_asset.csv` (lop = 1), kèm prompt ở `data/asset_list.csv`.
> **Thứ tự ưu tiên khi lệch nhau:**
> 1. Mẫu nhân vật / quy định phong cách trong dự án cũ **nếu bước T0 xếp loại ĐỘI_VIẾT**; không có thì dùng bảng phong cách đợt 0 đã đạt bảng chấm C1–C12 (Q102). Gọi chung là **mẫu chuẩn**.
> 2. File này.
> 3. Prompt trong `asset_list.csv`.

## 1. Người chơi phải thấy gì (mục tiêu cảm xúc)

| Nhìn vào | Cảm giác muốn có |
| --- | --- |
| Màn hình bất kỳ | **Tươi sáng, cổ trang Á Đông, gọn**: không tối om, không rối |
| Nhân vật | Nhận ra phái **chỉ qua dáng và màu** từ xa: Kim áo trắng bạc + kiếm sau lưng; Hỏa áo đỏ cam + hồ lô / pháp ấn; Thủy áo lam nhạt + dải lụa bay |
| Chiêu | **Đã mắt**: mỗi chiêu có hình riêng (lưỡi, cột, vòng…) và màu hệ, chí mạng lóe to |
| Quái | "Đáng sợ dễ thương": mắt to, dáng tròn, không máu me |
| Map | Có tầng cao, có bóng, có vật che (thiết kế map lớp 1 §0) |
| Độ kiếp | Khoảnh khắc đẹp nhất lớp 1: mây đen, sét tím trắng, vòng trận vàng |

## 2. Luật kỹ thuật (không đổi)

| Mục | Quy tắc |
| --- | --- |
| Kiểu | Pixel art chibi, đầu ≈ 1/2,5 thân. Nhân vật cao ~64 px trong khung 96×96 |
| Hướng | **Chỉ 1 hướng: nhìn ngang 3/4 sang phải**, game tự lật cho bên trái |
| Viền | 1 px, màu tối của chính vùng; viền ngoài cùng `#1B1B24`. Không đen tuyệt đối |
| Ánh sáng | Từ **trên trái**. Tối đa 3 sắc độ mỗi vùng + 1 điểm sáng cho kim loại, ngọc |
| Bảng màu | **40 màu** (file 22 §1.1). Sinh xong phải ép về bảng này |
| Cấm | Gradient mượt, khử răng cưa, nửa pixel, trộn nhiều tỉ lệ pixel, chữ trong ảnh |
| Nền | Trong suốt (PNG), trừ tileset |
| Vũ khí | Sprite riêng, gắn vào tay bằng **chấm điểm neo `#FF00FF`** ở mọi frame (file 03 §8.5) |
| Trang phục | **Lớp áo vẽ đè lên thân gốc `CHR_BODY`**, cùng khung xương (file 40) |
| Frame | idle 4, run 6, attack 4, cast 6, hurt 2, die 4, meditate 2, ride 2 |
| Tên file | Đúng mã asset, ví dụ `CHR_KIM_M_T1_idle.png`; sprite sheet xếp ngang |

## 2b. Khóa style bằng máy (Q103 – bắt buộc, không dựa vào việc AI tự giữ kiểu)

Ảnh từ Gemini hay PixelLab **luôn** đi qua `tools/khoa_style.py` trước khi vào game. Lệnh "Cập nhật asset" tự chạy công cụ này. Công cụ xử lý từng ảnh:

| Bước | Máy làm | Trượt khi |
| --- | --- | --- |
| Lưới pixel | Dò "pixel giả" phóng to (mỗi pixel vẽ = k×k pixel thật), thu về đúng lưới gốc | Thu xong không ra kích thước của `asset_list` |
| Nền | Alpha về 0 hoặc 255, không có nửa trong suốt | – |
| Màu | Ép **mọi pixel** về bảng 40 màu (file 22 §1.1) | Hơn 20% pixel phải dời màu xa, tức ảnh đã trôi khỏi bảng màu |
| Viền | Đo pixel mép ngoài | Dưới 60% pixel mép là màu nhóm tối |
| Kích thước | Cao đúng khung, rộng là bội số khung. Lệch ≤ 4 px thì tự chèn hoặc cắt nền | Lệch hơn 4 px |

Kết quả:
- **Màu, cỡ pixel, nền, viền giống nhau tuyệt đối** giữa các đợt, vì máy ép chứ không nhờ AI nhớ.
- Phần máy không đo được (nét vẽ, tỉ lệ đầu thân, dáng) do **mẫu chuẩn** giữ:
  1. Đợt 0 đạt thì Claude Code chép 3 ảnh vào `ref/mau_chuan/`: bảng 3 nhân vật, 1 quái, 1 góc map.
  2. Mỗi ảnh đợt sau được ghép **cạnh mẫu chuẩn** thành 1 ảnh so sánh. Claude Code chấm C1–C12 trên ảnh so sánh đó; trượt C1, C2 hoặc C8 thì làm lại.
  3. Nhân vật: chiều cao trong khung 96 phải nằm trong 60–68 px, đo bằng máy.
- **Gemini làm mọi đợt trong cùng một cuộc trò chuyện** để giữ mẫu trong trí nhớ của nó. Phải mở cuộc trò chuyện mới thì đính kèm 3 ảnh trong `ref/mau_chuan/`. Claude Code báo đúng tên 3 file đó.

Giới hạn (nói thẳng):
- **Không AI nào vẽ được sprite sheet nhiều frame khớp nhau**: Gemini không, PixelLab cũng không (khách hàng đã thử). Vì vậy (Q105) không vẽ frame nữa: nhân vật, quái, NPC đều **ghép xương**. AI chỉ vẽ **tờ bộ phận tĩnh** theo khuôn (`nhan_vat_ghep_xuong.md`).

## 3. Từng nhóm asset lớp 1

| Nhóm | Số | Cách làm | Ghi chú cảm giác |
| --- | --- | --- | --- |
| Thân gốc `CHR_BODY` | 1 (nam + nữ) | Từ **mẫu chuẩn** (xem đầu file) | Mọi thứ khác dựa vào đây |
| Trang phục 3 phái, bậc T0–T2 | 18 | Lớp áo trên thân gốc | Bậc cao hơn thì **thêm chi tiết**: viền, đai, áo choàng; không đổi màu chủ |
| Vũ khí | 9 | Sprite rời + điểm neo | Kim: kiếm; Hỏa: quạt / hồ lô; Thủy: sáo / dải lụa |
| Quái | 10 | 96×96 | Theo `mob.csv._ngoai_hinh`; mỗi map một cặp quái, màu hợp tileset |
| Boss | 3 khuôn (B101, B102, B103) | Khuôn có sẵn, đổi màu + phụ kiện | B102 sói to gấp 2, bờm gió |
| NPC | 85 | 96×96, đứng 2 frame | Chưởng môn / trưởng lão mỗi phái có màu phái |
| Kiến trúc tông | 39 (3 phái × 13) | Theo `map_brief` | Kim: đá trắng, mái xám, kiếm cắm; Hỏa: đá đen, mái đỏ, lò lửa; Thủy: băng lam, mái bạc |
| Tileset | TS_DQ, TS_ND, TS_TM | Ô 64×64, autotile 47, nền 4 biến thể | **Vách cliff 2 ô có mặt tối + đỉnh sáng** (luật M1) |
| VFX chiêu | 18 (6 × 3 phái) | Sprite sheet 8–12 frame | Kim: lưỡi chém trắng vàng, mảnh kiếm; Hỏa: lửa cam đỏ, xoáy, nổ; Thủy: băng lam, vòng sóng, tinh thể |
| VFX hệ thống | 31 | | Lên tầng (cột sáng), đồ rơi (cột màu phẩm), độ kiếp (mây, sét tím trắng, vòng trận vàng), trúng đòn, chí mạng |
| UI kit | 16 | Khung, nút, thẻ ngọc giản, hoa văn mây góc | Theo `ui_lop1.md` §1 |
| Icon | 302 | Vẽ 32×32, hiển thị ×2 | Một vật thể rõ ở giữa, nền trong, viền theo phẩm do game vẽ |

## 4. Bảng chấm asset (đạt khi mọi dòng "Có")

| # | Câu hỏi | Có / Không |
| --- | --- | --- |
| C1 | Đúng kích thước khung và số frame? | |
| C2 | Nhìn sang phải, không có hướng khác? | |
| C3 | Chỉ dùng màu trong bảng 40 màu? | |
| C4 | Viền 1 px, không khử răng cưa, không nửa pixel? | |
| C5 | Ánh sáng từ trên trái, tối đa 3 sắc độ / vùng? | |
| C6 | Nền trong suốt, không chữ? | |
| C7 | Nhân vật / quái thu nhỏ còn 64 px vẫn nhận ra (phái, loài)? | |
| C8 | Cùng phong cách với mẫu chuẩn (đặt cạnh nhau không lệch)? | |
| C9 | Animation không giật: chân chạm đất cùng một dòng pixel giữa các frame? | |
| C10 | Vũ khí và trang phục khớp khung xương `CHR_BODY`, có điểm neo `#FF00FF`? | |
| C11 | VFX đúng màu hệ, dễ thấy trên cả nền sáng và nền tối? | |
| C12 | Không giống hình phim, logo, nhân vật có bản quyền (Q51)? | |

## 5. Công cụ nào làm gì (đánh giá của studio)

| Việc | Hợp với | Lý do |
| --- | --- | --- |
| **Nhân vật, quái, NPC, tọa kỵ:** chỉ vẽ **tờ bộ phận tĩnh** theo khuôn | **Gemini** (ảnh tĩnh) | Q105: hoạt ảnh do bộ xương chung, không vẽ frame. Khách hàng thử PixelLab, hoạt ảnh không đồng nhất nên bỏ |
| Icon, khung UI, vật thể map, tileset | **Gemini**, rồi máy chuẩn hóa | Đợt 0 chứng minh Gemini vẽ ảnh tĩnh tốt. PixelLab chỉ thử cho tileset nếu tiện |
| Key art, ảnh bìa, nền đăng nhập, concept tham khảo (không vào game dạng pixel) | Gemini, **chế độ tạo ảnh**. Không bắt buộc | Ảnh minh họa lớn. Không dùng cho sprite, icon |
| ~~Sprite có animation bằng PixelLab~~ | **Bỏ (Q105)** | Hoạt ảnh làm bằng bộ xương chung trong Unity (`nhan_vat_ghep_xuong.md`) |
| Ép bảng màu, dọn pixel, cắt sheet | Script / Aseprite | Bắt buộc với mọi ảnh trước khi vào game |

## 6. Thứ tự làm (theo đợt; Gemini vẽ tĩnh, Claude Code cắt, chấm, ghép xương – Q105)

1. **Đợt 0 – khóa phong cách:**
   - **Đã làm 13/12** (xem `doi_chieu_g15_dot0.md`, ảnh ở `mau_chuan/`): phong cách đạt; khung UI và 2 icon dùng thật; nhân vật, quái sai cỡ, chỉ là mẫu phong cách. Bước tiếp: Claude Code dựng khuôn + xương (A0) → Gemini vẽ tờ bộ phận Kim T1 thử.
   - 1 bảng phong cách: 3 nhân vật phái **bậc T1** đứng cạnh nhau (Kim nam, Hỏa nam, Thủy nữ: `CHR_KIM_M_T1`, `CHR_HOA_M_T1`, `CHR_THUY_F_T1`). **T0 là áo chung mọi phái** (`CHR_ALL_M_T0`, `CHR_ALL_F_T0`), không có màu phái;
   - 2 quái;
   - 1 góc map có vách cliff;
   - khung UI;
   - 5 icon.
   - Claude Code chấm theo bảng C1–C12 + `khoa_style.py`; đạt thì chép vào `ref/mau_chuan/`, khóa phong cách, làm đợt 1. Khách hàng không phải duyệt (Q102).
2. **Đợt 1:** thân gốc + áo chung T0 + 3 phái T1, 6 quái Ngưng Khí, tileset TS_DQ, VFX 6 chiêu đầu, VFX độ kiếp.
3. **Đợt 2:** T2, 4 quái còn lại, 3 boss, TS_ND, TS_TM, kiến trúc 3 tông, NPC.
4. **Đợt 3:** icon còn lại, VFX hệ thống còn lại, hào quang, tọa kỵ.



---

## FILE: `nhan_vat_ghep_xuong.md`

# Nhân vật ghép xương + hiệu ứng trang bị (Q105, 13/12/2026)

> Thay cách làm hoạt ảnh ở file 40 §2. Bảng lớp, z, bộ trang phục ở file 40 vẫn giữ.
> **Lý do đổi:** khách hàng thử PixelLab. Kết quả: 1 nhân vật làm hoạt ảnh không đồng nhất; từ 2 nhân vật trở lên thì động tác đơ, sửa tay rất lâu.
> Cách cũ bắt mỗi bộ áo vẽ lại đủ 8 hoạt ảnh (≈ 30 frame) và khớp từng frame với thân gốc. Với AI thì không giữ được đồng nhất; với người vẽ thì tốn 506 giờ (file 40).

## 1. Cách mới trong một câu

**Một bộ xương, 8 hoạt ảnh làm một lần cho mọi nhân vật.** Mỗi bộ áo chỉ là **1 tờ bộ phận tĩnh** (đầu, tóc, thân, tay áo, vạt áo, chân). Đổi đồ = đổi ảnh bộ phận. Hiệu ứng đồ (nhẫn sáng tay, áo choàng bay, hào quang) là hiệu ứng **gắn vào xương**, đi theo mọi động tác.

| | Cách cũ (vẽ từng frame) | Cách mới (ghép xương) |
| --- | --- | --- |
| Mỗi bộ áo cần vẽ | 8 hoạt ảnh ≈ 30 frame, khớp thân gốc | 1 tờ 16 bộ phận tĩnh |
| AI làm được không | Không đồng nhất (đã thử) | Được: ảnh tĩnh là việc AI làm tốt (đợt 0 chứng minh) |
| Động tác giữa các bộ | Mỗi bộ một kiểu, dễ lệch | **Giống hệt nhau**, vì cùng một bộ xương |
| Hiệu ứng theo đồ | Vẽ đè từng frame | Gắn vào xương tay / lưng / chân, tự đi theo |
| Thêm 1 bộ áo | 8–10 giờ | ≈ 1 giờ (AI vẽ + máy cắt + chấm) |

**Công nghệ:**
- Unity 2D Animation, Sprite Swap. Unity ghi rõ Sprite Swap là đổi ảnh nhưng **giữ nguyên bộ xương và hoạt ảnh**.
- Điều kiện: mọi bộ áo dùng **cùng một bộ xương** → khuôn cố định ở §3.
- Pixel giữ đều khi xoay bằng **Pixel Perfect Camera** bật "Upscale Render Texture": vẽ cảnh ở độ phân giải gốc rồi mới phóng to, nên bộ phận xoay vẫn ra pixel vuông, cùng cỡ.

## 2. Bộ xương người (chung nam / nữ, mọi phái)

| Xương | Bộ phận gắn | Ghi chú |
| --- | --- | --- |
| goc | – | Tâm chân (48,92) trong khung 96×96 |
| hong | than_duoi, dai | |
| nguc | than_tren | |
| co → dau | dau, mat, toc_truoc | Đầu ≈ 1/2,5 chiều cao (chibi) |
| toc_sau (2 đốt, lò xo) | toc_sau | Tóc tự đung đưa theo chuyển động |
| vai_T → khuyu_T → co_tay_T | tay_ao_tren_T, tay_ao_duoi_T, ban_tay_T | T = tay xa (sau) |
| vai_P → khuyu_P → co_tay_P | tay_ao_tren_P, tay_ao_duoi_P, ban_tay_P | P = tay gần (trước), cầm vũ khí |
| vat_truoc, vat_sau (2 đốt, lò xo) | vat_ao_truoc, vat_ao_sau | Vạt áo dài tung bay. Linh hồn của áo cổ trang |
| dui_T/P → ong_chan_T/P | chan_T, chan_P | |

**Tổng 16 bộ phận** = 1 tờ bộ phận cho mỗi bộ áo.

**Xương phụ không vẽ** (ổ gắn hiệu ứng, §4):

| Ổ gắn | Xương |
| --- | --- |
| `O_TAY_P`, `O_TAY_T` | cổ tay |
| `O_LUNG` | ngực, phía sau |
| `O_CHAN` | gốc |
| `O_THAN` | ngực |
| `O_DAU` | đỉnh đầu |
| `O_VU_KHI` | bàn tay P (thay chấm `#FF00FF` cũ) |

**8 hoạt ảnh** (idle, run, attack, cast, hurt, die, meditate, ride):
- Claude Code dựng **một lần** trên bộ xương, bằng keyframe.
- Tốc độ 12 fps, có rung vạt áo / tóc bằng xương lò xo.
- **Tiêu chí:** đặt 3 nhân vật 3 phái chạy cạnh nhau thì động tác giống hệt, không giật. Chạy (run) có nhịp nhún 2 px, vạt áo bay theo hướng ngược.

## 3. Khuôn bộ phận `KHUON_NV` (cố định, cho AI vẽ theo)

- Claude Code dựng ở bước A0:
  - `khuon_nv.png`: người gỗ xám đứng **chữ A** (tay dang 20°, chân hơi mở), cao 64 px, nhìn 3/4 sang phải. Mỗi bộ phận tô một màu riêng.
  - `khuon_nv_bo_phan.png`: tờ 16 ô, mỗi ô có tên bộ phận, viền ô và **chấm khớp** (điểm nối xương).
- **AI vẽ:** đè lên khuôn, đúng dáng chữ A, **từng bộ phận nằm trong ô của nó**. Đợt 0, Gemini đã tự tách được bộ khung UI thành 9 mảnh, nên việc này nằm trong khả năng của AI.
- **Máy cắt:** `tools/cat_bo_phan.py` (Claude Code viết ở A0) cắt theo tọa độ ô của khuôn, chạy `khoa_style.py`, đặt pivot theo chấm khớp, rồi nạp vào Sprite Library: Category = bộ phận, Label = mã bộ áo.
- **Chỗ bị che** (thân sau cánh tay) phải vẽ đủ, vì tay sẽ xoay để lộ ra. Khuôn tách riêng từng bộ phận nên không có chỗ che.
- Nữ dùng cùng xương, khuôn `KHUON_NV_F` khác hình (vai hẹp, tóc dài).

## 4. Hiệu ứng ngoại hình theo trang bị (như NSO: nhẫn sáng tay, áo choàng bay)

Bảng `data/hieu_ung_ngoai_hinh.csv`: **điều kiện → ổ gắn → hiệu ứng**. Server gửi danh sách hiệu ứng đang bật trong gói ngoại hình (file 27); client gắn vào ổ.

- Hiệu ứng là **hạt + sprite lặp** (file 22 §2), không vẽ đè lên nhân vật.
- Áo choàng (lớp LUNG) là **bộ phận có 3 đốt xương lò xo**: chạy thì bay ra sau, đứng thì rủ.

| Ví dụ | Điều kiện | Ổ | Thấy gì |
| --- | --- | --- | --- |
| Vũ khí +8 | cường hóa ≥ 8 | `O_VU_KHI` | Lưỡi sáng nhẹ màu hệ (đã có `VFX_ENHANCE_GLOW_8`) |
| Vũ khí +16 | cường hóa ≥ 16 | `O_VU_KHI` + `O_TAY_P` | Sáng mạnh + hào quang nhỏ quanh tay (file 04 đã ghi) |
| Nhẫn bậc cao | nhẫn (NH) bậc ≥ 3 | `O_TAY_P` | Vòng sáng xoay quanh cổ tay, màu theo phẩm |
| Nhẫn gia tộc | đeo nhẫn gia tộc (lớp 2) | `O_TAY_T` | Ấn gia tộc phát sáng trên mu bàn tay |
| Áo choàng thời trang | mặc món lớp LUNG | `O_LUNG` | Vải bay theo xương + hạt rơi theo chủ đề |
| Đủ bộ trang bị | 6 món cùng bậc | `O_CHAN` | Vòng hào quang chân nhạt màu bậc |
| Hào quang thời trang | mặc món HAO_QUANG | `O_CHAN` / `O_THAN` | Như file 40 |
| Đột phá vừa xong | 10 phút sau khi lên tầng | `O_THAN` | Khí bốc lên nhẹ (khoe) |

- Mỗi nhân vật bật **tối đa 3 hiệu ứng** cùng lúc, theo thứ tự ưu tiên của bảng. Chế độ "Giảm hiệu ứng" (file 21) chỉ giữ hiệu ứng của bản thân.
- **Lớp 1 làm:** vũ khí +8, đủ bộ T1, đột phá vừa xong. Các dòng còn lại có sẵn dữ liệu, mở ở lớp 2 trở đi.

## 5. Quái, boss, NPC

- **Quái:** cũng ghép xương, theo 5 khuôn thân:
  - `KHUON_4_CHAN`: thỏ, sói, hổ;
  - `KHUON_2_CHAN`: khỉ, quỷ đá, người;
  - `KHUON_RAN`: rắn, rết;
  - `KHUON_BAY`: chim, dơi;
  - `KHUON_KHOI`: mộc tinh, hồn ma, slime.
  Mỗi khuôn có bộ hoạt ảnh riêng làm một lần. Mỗi con quái = 1 tờ bộ phận theo khuôn của nó. Quái tinh anh / thủ lĩnh vẫn dùng shader viền đỏ + phóng to (art_spec).
- **NPC:** dùng xương người, chỉ cần idle (thở) + 1 động tác đặc biệt nếu có.
- **Boss lớn** (128–192): khuôn riêng hoặc chọn khuôn gần nhất + phóng to.
- **Tọa kỵ, linh thú, thú truyện:** khuôn 4 chân / bay. Người ngồi trên tọa kỵ dùng hoạt ảnh `ride` của bộ xương người, gắn vào xương lưng tọa kỵ.

## 6. Ai làm gì

| Việc | Ai | Ghi chú |
| --- | --- | --- |
| Bộ xương, 8 hoạt ảnh người, 5 bộ hoạt ảnh quái, ổ gắn, hiệu ứng | Claude Code | Một lần, ở A0 – M2 |
| Khuôn + tờ khuôn bộ phận | Claude Code | Ở A0 |
| Vẽ tờ bộ phận từng bộ áo / quái / NPC | Gemini (ảnh tĩnh) | Claude Code viết sẵn file yêu cầu `docs/yeu_cau_gemini/*.md`. Khách hàng gửi kèm ảnh khuôn, rồi bỏ zip kết quả vào `ref/` và gõ "Cập nhật asset" |
| Cắt, khóa style, chấm, nạp | Claude Code | `cat_bo_phan.py` + `khoa_style.py` |
| PixelLab | **Không bắt buộc** | Chỉ thử cho tileset nếu tiện |

## 7. Rủi ro và tiêu chí dừng

- **Pixel "trôi" khi xoay** (bộ phận xoay góc lẻ thì pixel lăn tăn):
  - Đã bật Upscale Render Texture.
  - Giới hạn góc xoay tay ±60°.
  - Động tác mạnh (chém) dùng thêm **đổi ảnh bàn tay / tay áo** ở frame đỉnh (Sprite Swap từng frame, Unity hỗ trợ).
  - **Mốc kiểm ở A0:** quay 10 giây 3 nhân vật chạy + chém. Nếu pixel trôi lộ rõ thì chuyển sang **phương án dự phòng** và ghi vào TU_QUYET.
- **Phương án dự phòng: ghép bộ phận theo frame, không xoay** (kiểu NSO).
  - Mỗi động tác là vài tư thế bộ phận vẽ sẵn: thân 6, chân 6, đầu 2.
  - Ghép theo bảng lệch.
  - AI vẽ thêm khoảng 10 ảnh nhỏ tĩnh mỗi bộ áo.
  - Vẫn không phải vẽ frame liền mạch.
- **AI vẽ bộ phận không khớp chấm khớp:** máy so vị trí chấm, lệch > 2 px thì trượt, ghi danh sách vẽ lại.



---

## FILE: `doi_chieu_g15_dot0.md`

# Đối chiếu G15 – Đợt 0 khóa phong cách (Gemini, 13/12/2026)

> Nguồn: 5 ảnh Gemini + bảng tự chấm (`nguon/gemini-G15-dot0-khong-co-anh.md` là bản báo nhầm trước đó). Studio đo bằng `tools/khoa_style.py`, không dựa vào tự chấm của Gemini (Gemini tự chấm cả 5 ảnh đạt 0 câu "Không").

## Kết quả đo

| Ảnh | Lưới pixel thật | Cỡ phần vẽ | Chuẩn | Lệch màu | Viền tối | Kết luận |
| --- | --- | --- | --- | --- | --- | --- |
| Kim | 1 pixel vẽ = 13 px ảnh | 51×101 | cao 60–68 | 0% | 88% | Đẹp, đúng phái. **Quá cỡ** (cao 101) |
| Hỏa | 13 | 47×94 | cao 60–68 | 3% | 92% | Quá cỡ. **Nhìn thẳng**, sai hướng 3/4 phải (C2) |
| Thủy | 13 | 57×94 | cao 60–68 | 24% | 39% | Quá cỡ; dải lụa và váy lệch màu, viền nhạt |
| Thỏ | 13 | 62×75 | 64×64 | 0% | 50% | Dễ thương, đúng hướng. Quá cỡ |
| Phong Lang | 13 | 100×93 | 96×96 | 11% | 66% | Ngầu, hơi lệch "đáng sợ dễ thương". Vừa sát khung |
| Khung UI | 6,5 | 383×255 (đã tách 9 mảnh) | bảng UI 45 màu | 0% | (UI viền đồng) | **ĐẠT, dùng thật.** Đã xóa logo Gemini ở góc |
| Bình máu | 17,2 | 16×22 | 32×32 | 30% | 36% | Trượt màu (kính, đỏ) |
| Trúc Cơ Đan | 17,25 | 17×15 | 32×32 | 0% | 0% | Trượt: không viền tối, hào quang mờ |
| Kiếm sắt | 17,2 | 22×22 | 32×32 | 0% | 90% | **ĐẠT, dùng thật** |
| Đá cường hóa | 17,2 | 13×22 | 32×32 | 32% | 48% | Trượt màu (tím lam) |
| Lừa xám | 17,15 | 23×22 | 32×32 | 0% | 83% | **ĐẠT, dùng thật** |
| Góc map | (không dò được) | – | tileset 64 | – | – | Chỉ tham khảo: lưới đen vẽ dính vào ảnh, logo Gemini, không cắt thành tileset được. Vách 2 ô, bóng, suối đúng tinh thần |

## Quyết định (Q105)

1. **Phong cách ĐẠT → khóa làm mẫu chuẩn** (`mau_chuan/`): màu phái, nét cổ trang, viền tối, độ chi tiết. Mọi ảnh sau so cạnh các ảnh này.
2. **Dùng thật ngay:** khung UI (`ui_kit_dot0.png`), icon kiếm sắt, icon lừa xám (đã đặt vào khung 32×32).
3. **Vẽ lại:**
   - Nhân vật và quái: vẽ thành **tờ bộ phận theo khuôn**, đúng cỡ (`nhan_vat_ghep_xuong.md`).
   - Bình máu, đan, đá: vẽ lại theo đúng bảng màu.
   - Map: tileset theo khuôn ô 64.
4. Gemini tự chấm "đạt hết" trong khi đo thấy 8/12 mục trượt → **không dùng tự chấm của AI**. Luôn đo bằng máy + chấm cạnh mẫu chuẩn.



---

## FILE: `doi_chieu_g17.md`

# Đối chiếu G17 – Địa hình map lớp 1 theo truyện và phim (13/12/2026, Q106)

Nguồn: `nguon/gemini-G17-dia-hinh-map-lop1.md`. Studio soát theo 3 câu hỏi: có đúng tiến trình truyện không, có khớp GDD (Q20, Q27, Q101, B103, lớp 2) không, có dựng được thành map 2D pixel nhìn từ trên xuống không.

## 1. Đề xuất của Gemini: nhận / sửa / bỏ

| Map | Gemini đề xuất | Studio chốt | Lý do |
| --- | --- | --- | --- |
| `MAP_001` | Vương Gia Thôn | **Nhận** | Đúng ch.1. Tên mô tả (⚠ truyện không đặt tên). Không đặt NPC Vương Lâm, không đồ của nhân vật chính (Q27) |
| `MAP_101` | "Ngoại Ô Triệu Bắc" | **Sửa** → Ngoại Ô Vương Gia | "Triệu Bắc" do AI tự bịa, không có trong truyện. Giữ 3 điểm nhấn (đường ruộng bậc thang, cầu gỗ, nền xa Hằng Nhạc), bỏ cối xay gió |
| `MAP_002` | Thiên Thủy Trấn (ch.~73) | **Bỏ** → Hằng Nhạc Trấn | **Sai tiến trình:** Thiên Thủy Thành xuất hiện ch.73, *sau khi* rời tông. Thi tuyển ở chân Hằng Nhạc Sơn (ch.2–4) mới đúng chỗ của trấn tân thủ. Thạch Giai là landmark chính |
| 3 tông | "Hằng Nhạc Tông / Xích Viêm Viện / Huyền Thủy Các" | **Bỏ đổi tên**, **nhận khung kiến trúc** | Hằng Nhạc Phái là tông của truyện. Tên tông người chơi đã chốt (Q20, Q101). Kiến trúc lấy từ Hằng Nhạc: thêm lầu chuông + Tạp Vụ Xứ |
| `MAP_102` | Hằng Nhạc Hậu Sơn | **Nhận** | Đúng ch.5–20. Thêm hang Phong Nhãn làm góc bí mật (truyện đặt hang cạnh Hằng Nhạc). Hồ lô chỉ trang trí |
| `MAP_103` | "Triệu Quốc Mê Lâm" | **Giữ tên Mê Vụ Lâm**, nhận gốc rừng hoang ch.65–90 | Truyện không có tên riêng ⇒ giữ tên game. Nhận miếu sơn thần; ghép ý "tán tu tọa hóa" vào bí mật đảo thứ hai |
| `MAP_104` | "Hằng Nhạc Chiến Trường" | **Giữ tên Hắc Phong Cốc**, nhận gốc Huyền Đạo ép sáp nhập | Trận trong truyện ở quảng trường Hằng Nhạc, không ở hẻm núi. Game đặt tiền đồn Huyền Đạo ở hẻm. B103 đổi thành "Đệ tử Huyền Đạo Tông" |
| `MAP_201` | Quyết Minh Cốc | **Nhận tên + khe nứt**, **bỏ hang Phong Nhãn** | Đúng ch.105–117 = cuối giai đoạn Triệu Quốc. Khe nứt dẫn tới Vực Ngoại Chiến Trường (ch.118), map lớp 2 đã có trong cây truyện. Phong Nhãn sai vị trí, đã chuyển sang `MAP_102` |
| `MAP_903` | "Bế Quan Linh Động" | **Giữ tên Linh Huyệt**, nhận cửa đá, mạch linh khí, đài bế quan, tường nứt | Truyện không có tên phó bản |

## 2. Các mục ⚠ đã chốt

| ⚠ | Chốt |
| --- | --- |
| Tên làng | "Vương Gia Thôn": tên mô tả, đổi được ở đợt phát hành (chỉ cột chữ, ID giữ) |
| Tên 5 Phó Viện Hằng Nhạc | Không cần: tông người chơi do game đặt. Ngũ hành chỉ là khung tông của game |
| Thời điểm trận Huyền Đạo | Ghi ch.58–68 ⚠ (Gemini) thay cho ~70–75 ⚠ cũ. Không ảnh hưởng lối chơi |
| Mốc phút:giây trong phim | **Không dùng** (Gemini tự ước theo nhịp tập). Chỉ dùng mô tả và bảng màu |
| Màu phim ngoài bảng 40 màu (ngói xanh lam, cột đỏ, nước ngọc, thông tối, trời xa, tím khe nứt) | Thêm **6 màu môi trường** (file 22 §1.2), chỉ cho tileset, kiến trúc, vật thể map |
| "Phác Nam Tử" (Gemini nêu tên người Huyền Đạo) | Không dùng: chưa kiểm chứng được |

## 3. Kết quả

- 5 map đổi tên hiển thị (ID giữ nguyên).
  - Thay ở mọi file dữ liệu, tài liệu, công cụ, trừ sổ quyết định và nhật ký lịch sử.
  - Riêng tên khung "Khung Thanh Vân" (mây xanh) giữ nguyên, vì không phải tên map.
- Thêm 31 vật thể map + 6 công trình tông vào `asset_list.csv`.
- Thêm `data/map_thong_so_lop1.csv` (bảng thông số vẽ).
- Sửa `map_brief.csv` (địa hình 7 map) và B103.
- `thiet_ke_map_lop1.md` §2–10, §13, §14.
