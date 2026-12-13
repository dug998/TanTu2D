# Lịch làm việc studio – GDD v10.2

> Lập 11/12/2026, sửa lần 2 lúc 15:35 theo góp ý của khách hàng: lịch cũ quá thiên về sửa lỗi tài liệu. Phải **nghiên cứu kỹ tác phẩm tu tiên và các game thành công trước**, để lối chơi được xây từ thứ đã được chứng minh. **Âm thanh bàn sau**, khi test nghe thực tế. **VFX làm trước.**
> Không gắn mốc phát hành. Giờ ghi dưới đây là giờ phiên làm việc tự chạy, không phải hạn chót.

## Quyết định khách hàng ngày 11/12

1. **Chỉ người chơi từ 18 tuổi.** Vẫn xác thực bằng số điện thoại và có cổng tuổi (Nghị định 147). Đồng hồ 60/180 phút là cờ cấu hình, mặc định tắt.
2. **Server viết bằng C#** (dùng chung `Game.Shared` và `Game.Server`).
3. **Base NSO:** khách hàng có code client, server và dữ liệu SQL. Lần trước cho Claude Code học từ base, nhưng thiếu tài liệu nên dự án dừng. Studio áp dụng mặc định "tham khảo, không kế thừa" (mục cuối), cho tới khi có giấy phép.
4. **Âm thanh:** hoãn, bàn sau khi test nghe thực tế. Không làm `audio_list` ở v10.2; giữ nguyên các mã SFX đang có.
5. **VFX làm trước** các phần art khác.

## Các phiên

| Phiên | Giờ chạy (giờ VN) | Việc | Đầu ra |
| --- | --- | --- | --- |
| 1 | 11/12 16:00 | Ghi 5 quyết định vào tổng hợp + nhật ký; áp 18+ và C# vào file 00, 21, 24, 29, 30; viết lại file 28 theo hướng tham khảo NSO; thêm luật sạch bản quyền vào `CLAUDE_BO_SUNG` và `PROMPT_CLAUDE_CODE`; TSP_01 chốt ghép lớp | Validator 0 lỗi; TSP_01 = 0 |
| 2 | 11/12 21:00 | **Nghiên cứu tác phẩm, phần 1:** Tiên Nghịch, Phàm Nhân Tu Tiên | `claude/nghien-cuu-tac-pham.md` phần 1 |
| 3 | 12/12 02:00 | **Nghiên cứu tác phẩm, phần 2:** Mục Thần Ký, Vạn Cổ Chí Tôn, Đấu Phá Thương Khung, Già Thiên / Thế Giới Hoàn Mỹ, Tru Tiên; trọng tâm là chiêu thức và khoảnh khắc hình ảnh (bản phim hoạt hình) | `nghien-cuu-tac-pham.md` phần 2 |
| 4 | 12/12 07:00 | **Nghiên cứu game:** các game tu tiên khách hàng từng gửi + game tu tiên mobile đang có; game thành công: Võ Lâm Chi Mộng, Võ Lâm Truyền Kỳ (PC, mobile), Kiếm Thế, NSO, Ngọc Rồng Online. Phân tích vòng chơi, giữ chân, xã hội, sự kiện, nạp. So với GDD: đã có / thiếu / nên đổi | `claude/nghien-cuu-game.md` |
| 5 | 12/12 12:00 | **Tổng hợp nghiên cứu → đề xuất lối chơi v10.2** (giữ gì, thêm gì, đổi gì, mỗi điểm kèm bằng chứng và chi phí Dev/Art) → **HỌP CHỐT LỚN số 1** | `claude/de-xuat-loi-choi-v10-2.md` + thông báo |
| 6 | 12/12 17:00 | **VFX trước:** VFX v10.2 cho 70 chiêu theo nghiên cứu (khoảnh khắc đặc trưng, đánh lan, chấn phái nếu được chốt); cách làm 14 VFX > 256 px; `vfx_spec` + file 22, 43; cập nhật bản thử chiêu | `vfx_spec` mới, bản thử cập nhật |
| 7 | 12/12 22:00 | Art còn lại (chỉ ảnh): sinh lại `asset_list` (TSP_09 phần ảnh), kiến trúc ghép mảnh (TSP_11), ảnh mẫu từng nhóm (TSP_12) | TSP_09 ảnh / 11 / 12 = 0 |
| 8 | 13/12 03:00 | Hệ online: khoảng 13 dòng `dev_spec` + đủ lệnh ở file 27 + `error_code.csv` (TSP_02, 03, 08); TSP_04–07; luật LT33–37 | TSP_02–08 = 0 |
| 9 | 13/12 08:00 | Áp các quyết định họp số 1 vào GDD (qua generator, chạy lại mô phỏng); chạy toàn bộ kiểm tra; **XUẤT TÀI LIỆU v10.2**; **BÀN GIAO** → **HỌP CHỐT số 2** (duyệt v10.2) | 2 zip + thông báo |

**Luật nghiên cứu (phiên 2–5):**
- Mỗi chủ đề theo đúng 3 phần: bản chất nguyên tác → chuyển thành lối chơi (người chơi bấm gì, thấy gì) → bảng dữ liệu.
- Mỗi điểm phải ghi rõ so với GDD hiện tại là **đã có** (file/bảng nào), **thiếu**, hay **nên đổi**.
- Có nguồn cho mọi dữ kiện về game và thị trường.
- Không lấy tên riêng của truyện và game vào thiết kế.
- Mỗi chủ đề có đúng 2 rủi ro và 3 hướng tiếp.

**Luật gọi khách hàng (khách hàng đặt 11/12, 15:40):** khi cần khách hàng thì gửi **PushNotification lên điện thoại** (dưới 200 ký tự, một dòng, nói rõ việc cần làm), kèm SendUserMessage ghi đủ chi tiết. Các trường hợp cần khách hàng: một quyết định chặn việc, báo cáo đã xong, có lỗi làm dừng phiên. Không gửi thông báo cho tiến độ thường.

**Luật nghỉ và làm tiếp:** mỗi phiên làm tới điểm an toàn. Nếu sắp hết lượt dùng hoặc phiên chưa xong, ghi phần dở vào mục Tiến độ rồi đặt một phiên làm tiếp sau 5 giờ. Phiên sau luôn làm nốt phần dở trước.

## Họp chốt lớn (thông báo đẩy + tin trong cuộc trò chuyện)

**Họp số 1 – sau phiên 5.** Gồm:
- Đề xuất lối chơi v10.2 rút ra từ nghiên cứu;
- Giấy phép NSO;
- Chia vai phái + lượt 1 bộ chiêu v2 (Kim mạnh boss, Hỏa mạnh dọn quái);
- Lập trường nạp (gồm Khóa Dòng Phù);
- Tốc độ lên cấp.

**Họp số 2 – sau phiên 9.** Duyệt GDD v10.2. Chọn thời điểm test nghe để bàn âm thanh.

## Base NSO: tham khảo, không kế thừa (mặc định đến khi có giấy phép)

- Có bản code không đồng nghĩa có quyền dùng thương mại; NSO vẫn đang phát hành. Đây là đánh giá của studio, không phải ý kiến luật sư.
- NSO chỉ dùng để tham khảo cảm giác chơi và cách chia hệ thống. Không chép code, ảnh, âm thanh, dữ liệu SQL, tên, giao thức.
- `Game.Shared` / `Game.Server` viết mới từ GDD. Client Unity chỉ giữ phần đội tự viết; báo cáo T0 (file 28) phân loại từng module "đội tự viết" hay "từ NSO".
- Code NSO để ở repo riêng, chỉ đọc, không nằm trong repo mới.

## Tiến độ

- 11/12 15:20 – Lập lịch lần 1 (5 phiên).
- 11/12 15:30 – Khách hàng trả lời nguồn gốc base NSO.
- 11/12 15:35 – Khách hàng góp ý lịch. Xóa 5 phiên cũ, lập 9 phiên mới: nghiên cứu trước, VFX trước, âm thanh hoãn.
- 11/12 15:33 – Hạn mức tuần đã dùng quá 90%. Gửi gói bàn giao `NghichThien_ban_giao_danh_gia_1112.zip` để khách hàng nhờ bên khác đánh giá.
- 11/12 15:38 – Khách hàng chốt: **chạy phiên 1–4, rồi báo cáo** (12/12 12:00: gói `..._sau_4_phien.zip` + thông báo). **Phiên 5–9 tạm dừng**, chỉ làm tiếp khi khách hàng nhắn sau khi có đánh giá bên ngoài. Nội dung phiên 5–9 giữ nguyên như bảng trên.
- 11/12 16:00–16:20 – **Phiên 1 xong** (module mới `v10build/v102.py`, gắn vào `run_all_v10.sh`):
  - 18+ áp vào file 24, 29, 30, 21 và `server_config.tai_khoan` (tuổi tối thiểu 18, xác thực số điện thoại; cờ dưới 18 tắt).
  - C# áp vào file 00 và 21 (mục 9c).
  - File 28 viết lại theo "tham khảo NSO, không kế thừa": mục 1b Luật sạch bản quyền, báo cáo T0 có mục 10 phân loại nguồn, T1/T3 làm trong repo mới; luật sạch bản quyền thêm vào `CLAUDE.md` và `PROMPT_CLAUDE_CODE.md`.
  - TSP_01: file 03 mục 8.1 và 8.5 đổi sang ghép lớp; `art_spec` CHR_BODY + CHR_AO; `asset_list` thay 50 sprite vẽ liền bằng 1 thân `CHR_BODY` + 82 lớp áo đúng mã `outfit.csv`; luật LT33.
  - Kết quả kiểm: validator 0 lỗi, kiểm chéo 50/50, parity 15/15, TSP_01 = 0 mã thiếu.
  - 11/12 20:41–21:07: khách hàng dời phiên 2 sang 22:00.
  - **11/12 21:16 – Khách hàng giao yêu cầu concept** (nguyên văn ở `claude/yeu-cau-concept.md`). Phiên 2–4 đổi nội dung thành 3 phần concept: phiên 2 (22:00) phân tích Tiên Nghịch dưới góc độ làm game → `claude/concept-phan-1-tien-nghich.md`; phiên 3 (02:00) thị trường game và truyện tu tiên → `claude/concept-phan-2-thi-truong.md`; phiên 4 (07:00) concept tổng thể + bảng áp vào GDD hiện tại + câu hỏi duyệt → `claude/concept-phan-3-de-xuat.md`. Báo cáo 12/12 12:00: gói `NghichThien_concept_danh_gia_1212.zip`. Các phiên VFX, art, hệ online, xuất v10.2 làm sau khi khách hàng duyệt concept.
  - **Dời sang bước báo cáo** (để tiết kiệm hạn mức, gộp làm một lần): cập nhật `nghich-thien-tong-hop.md` và `nhat-ky-ban-giao.md` với 5 quyết định ngày 11/12. Bước báo cáo lúc 12/12 12:00 phải làm việc này.
- **11/12 21:35–22:00 – Phiên 2 xong sớm** (khách hàng nhắn "tiếp tục công việc" lúc 21:31): `claude/concept-phan-1-tien-nghich.md`. Phân tích 14 yếu tố, hệ Đại Năng Giáng Thế, đánh giá 4 ý tưởng, bảng tên B/A, xếp hạng, 2 rủi ro, 3 hướng. Lịch hẹn 22:00 vẫn tự chạy (không tắt được) → **khi nó đến, không làm lại phiên 2**; ghi nhận rồi chờ phiên 3 lúc 02:00.
  - Đề nghị chuyển cho phiên 4 (đề xuất + câu hỏi chốt): chiến trường 3 Giới mâu thuẫn quyết định dừng ở Vấn Đỉnh; trần chung "tổng lợi thế vượt cảnh"; luật LT34 (Nghịch Tu) và LT35 (tên riêng không viết cứng).
- **11/12 21:52 – Khách hàng góp ý phần 1: còn qua loa.** Thiếu đồ vật cụ thể (áo Cổ Thần, côn…), chiêu tiên thuật, tàn tích Tiên Giới, các bí cảnh theo cảnh giới (Hóa Thần/Anh Biến đi tàn tích tiên giới, Anh Biến/Vấn Đỉnh đi Chu Tước mộ…). Phải phân tích sâu theo cốt truyện và kết hợp truyện khác. Báo cáo 12/12 phải có **CÂY rõ ràng** để khách hàng soát độ bám truyện. Khách hàng có Gemini Pro, có thể nhờ tóm tắt truyện (prompt ở `claude/prompt-gemini-tom-tat-truyen.md`).
  - **Lịch sửa (thay nội dung các phiên còn lại):**
    - **22:00 – Phiên 2b:** dựng *Cây cốt truyện Tiên Nghịch Bước 1* theo từng arc (chương 1 → Vấn Đỉnh): địa danh, thế lực, kẻ thù, pháp bảo, thần thông/tiên thuật, bí cảnh/tàn tích, khoảnh khắc fan nhớ → mỗi nút gắn tính năng game. Viết `claude/cay-cot-truyen-tien-nghich.md`; sửa phần 1 thành v2 (thêm mục pháp bảo, tiên thuật, bí cảnh theo cảnh giới). Dữ kiện nào chưa chắc thì ghi "chưa kiểm", không bịa.
    - **02:00 – Phiên 3:** truyện khác (Phàm Nhân Tu Tiên, Mục Thần Ký, Vạn Cổ Chí Tôn) – thứ đáng mượn, mỗi thứ ghép vào nút nào của cây; thị trường làm gọn.
    - **07:00 – Phiên 4:** concept tổng thể + **cây hoàn chỉnh** (nhánh Truyện → Cảnh giới → Arc/Map → Nội dung → Tính năng game; mỗi nút đánh dấu TN bám sát / lai truyện khác / tự tạo) + câu hỏi duyệt.
    - **12:00 – Báo cáo:** như cũ, thêm bản HTML cây gập/mở đọc trên điện thoại.
    - Mỗi phiên: nếu khách hàng đã gửi kết quả Gemini thì đối chiếu và dùng trước; dữ kiện lệch nhau ghi cả hai, đánh dấu cần khách hàng xác nhận.
- **11/12 21:59 – Khách hàng chốt thêm:** (1) đào sâu truyện là bắt buộc để có tài liệu chuẩn; **cân đối Dev/Art làm sau**, cây không cần lọc theo chi phí (vẫn ghi chi phí nếu có, không cắt nội dung). (2) Cây được phép dài nhưng phải **mạch lạc, nhìn là hiểu**: mỗi tầng một ý, thứ tự theo thời gian truyện, mỗi nút ngắn gọn, có nhãn bám sát / lai / tự tạo. (3) Khách hàng đã gửi Prompt 1 cho Gemini, sẽ gửi kết quả vào cuộc trò chuyện. Phiên 2b chạy ngay bằng nguồn tiếng Anh, có kết quả Gemini thì ghép vào.
- **11/12 22:00–22:25 – Phiên 2b (khung):** `claude/cay-cot-truyen-tien-nghich.md` v0.1. Bước 1 = quyển 1–7, chương 1–851. 7 nhánh cảnh giới gắn quyển/chương, mỗi nhánh có địa danh, kẻ thù, pháp bảo, thuật, khoảnh khắc fan nhớ → tính năng game. Có Côn Cực Tiên (363), Cổ Thần Bì Giáp (754, 812), Tiên Giới/mảnh Tiên Giới (295, 304), Chu Tước Mộ (444), tiên thuật (485–590). Phát hiện có **game Tiên Nghịch chính thức** → phiên 3 phân tích như đối thủ.
  - **Sửa lỗi:** phần 1 bản đầu ghi nhầm bộ A là tên gốc. Đúng theo khách hàng: **bộ A = tự đặt** khi phát hành. Đã sửa phần 1 (cột `goc_truyen` tách riêng, `ten_a` để trống).
  - Còn dở cho phiên sau: đọc nội dung các nút ⚠; ghép Gemini khi khách hàng gửi; Hán Việt do studio phiên âm từ tên chương cần đối chiếu.
- **11/12 22:17–22:45 – Nhận 4 file Gemini, ghép vào cây v0.2.** Lưu gốc ở `nguon/gemini-tien-nghich-*.md`. Luật ghép: thứ tự và số chương theo mục lục Khởi Điểm, tên người và chi tiết theo Gemini, chỗ lệch ghi ở mục 9 của cây (9 điểm cần khách hàng xác nhận). Sửa đề xuất phần 1: server **khởi đầu quốc cấp 3** (Triệu Quốc cấp 3 trong truyện, khớp GDD file 09), Hóa Thần đầu tiên → cấp 4, Anh Biến đầu tiên → cấp 5. Phiên 4 phải áp sửa này vào concept phần 3.
- **11/12 22:31 – Khách hàng xác nhận:** Anh Biến trước Chu Tước Mộ; đột phá Vấn Đỉnh ở Yêu Linh Chi Địa rồi mới sang Lôi Tiên Giới (bị Thiên Vận Tử truy sát, Tham Lang được đưa sang Lôi Tiên Giới tìm Vương Lâm); thêm **Tham Lang** làm NPC/boss giàu cơ duyên. Cây lên v0.3. Thêm Prompt 4 (nhân vật/boss + 5 điểm lệch còn lại) và Prompt 5 (game Tiên Nghịch chính thức) vào `claude/prompt-gemini-tom-tat-truyen.md`.
- **11/12 23:19–23:45 – Nhận đủ 6 file Gemini còn lại** (nhân vật Bước 1 + 5 điểm xác minh, Phàm Nhân Tu Tiên, Mục Thần Ký, Vạn Cổ Chí Tôn, game Tiên Nghịch H5). Lưu ở `nguon/`. Cây lên **v0.4**: mục 9 gỡ 7/9 điểm lệch (còn ⚠: Mã Lương có Trúc Cơ lại không; Tư Đồ Nam đoạt xá Tôn Thái); mục 10 ghép 18 cơ chế lai đã bẻ tông; mục 11 thị trường.
  - **Phát hiện lớn:** Tiên Nghịch Mobile (bản quyền, JoyPlay) **đã phát hành ở Việt Nam 2026**. Rủi ro tên tăng; tên game "Nghịch Thiên" đảo chữ "Tiên Nghịch" → đề nghị khách hàng kiểm nhãn hiệu. Đưa vào câu hỏi chốt phiên 4.
  - **Phiên 3 (02:00) đổi việc:** phần ghép đã xong. Phiên 3 chỉ cần viết `claude/concept-phan-2-thi-truong.md` từ `nguon/gemini-thi-truong-tien-nghich-h5.md` + 3 file truyện khác (kiểm lại vài dữ kiện chính bằng web, không làm lại), cộng mục "khoảng trống thị trường" và bài học vận hành.
- **11/12 23:34 – Khách hàng chốt:** (1) đoạt xá Mã Lương → Trúc Cơ hậu kỳ; (2) Tư Đồ Nam thức tỉnh lúc Vương Lâm Anh Biến, đoạt xá Ma Đồng Tôn Thái, về sau gặp lại Tôn Thái ở La Thiên → cây v0.5, 9/9 điểm lệch đã gỡ; (3) **đổi tên game thành "Tán Tu"** (đổi trong GDD ở đợt xuất v10.2: 16 file đang ghi "Nghịch Thiên"; tài liệu mới ghi "Tán Tu"); (4) **phải xây gốc cho Âm Hư – Dương Thực – Bước 2** dù bản đầu dừng ở Vấn Đỉnh → `claude/goc-buoc-2.md` (7 lớp chừa chỗ + chỉ số Căn Cơ Vấn Đỉnh + LT36/LT37). Phiên 4 phải đưa vào concept phần 3 và câu hỏi chốt.
- **11/12 23:43 – Khách hàng:** yêu cầu Bước 1 đủ cứng để mở rộng Bước 2–3 **không đập đi xây lại**; chỉ ra chỗ hổng cần khách hàng chốt, sau đó **studio tự lên kế hoạch và làm**. → `claude/cho-hong-can-chot.md` (12 điểm khách hàng chốt, có mặc định; 8 việc studio tự sửa).
  - **Kế hoạch sau báo cáo 12:00 (studio tự làm, không chờ thêm):** phiên báo cáo 12/12 12:00 vẫn đóng gói gửi đánh giá ngoài, đồng thời áp các câu trả lời (mục nào chưa trả lời dùng mặc định), rồi **tự đặt lịch các phiên tiếp**: (1) đề xuất lối chơi v11 từ cây + concept; (2) chừa gốc Bước 2 vào dữ liệu (LT36/LT37, REALM_08+, trường năng lượng, quốc cấp tới 9, tầng thế giới); (3) Ý Cảnh nhánh + Căn Cơ + mô phỏng Nghịch Tu; (4) VFX v10.2 theo cây (tiên lực, hồng lôi, tiên thuật); (5) online/dev_spec theo kiến trúc mục 1; (6) đổi tên Tán Tu + xuất bản v11 + họp chốt. Cách 5 giờ một phiên; hết hạn mức thì ghi phần dở và đặt lịch làm tiếp; chỉ gọi khách hàng khi chặn việc hoặc có bản cần duyệt.
- **12/12 00:00 – Khách hàng chốt mục 3 (nạp):** Linh Ngọc mua bùa x2/x3 kinh nghiệm, vé bảo hiểm cường hóa, vé map tu luyện rơi đồ tốt hơn. Studio thêm 3 rào (bùa không chạm ý cảnh/căn cơ, x3 chỉ sự kiện; đồ map vé là đồ khóa + trần ngày; có lối miễn phí chậm hơn) → `claude/cho-hong-can-chot.md` mục C. Khách hàng nhớ thêm: Tiên Giới ở Hóa Thần để tìm Tiên Ngọc đột phá Anh Biến, gặp Chu Dật, rồi Kiếm Tôn Lăng Thiên Hầu (Bước 2) tới cướp Tiên Kiếm – lần đầu gặp đại năng Bước 2 → cây v0.6: đây là lần ra mắt đầu tiên của hệ Đại Năng Giáng Thế.
- **12/12 00:10 – Khách hàng chốt chi tiết nạp:** bùa x2 = 2 giờ/lá, x3 = 1 giờ/lá; vé map: đồ hiếm tỉ lệ rất thấp, chủ yếu nhiều tài nguyên hơn và **được giao dịch** để tạo trao đổi. Studio bỏ rào đồ khóa cho tài nguyên thường; giữ: x2/x3 không cộng dồn, đồ hiếm từ vé vẫn khóa, thuế chợ + chỗ tiêu hao, mô phỏng kinh tế 30 ngày (cho-hong mục C.1).
- **12/12 00:15 – Khách hàng chốt:** bùa x2/x3 dùng từ Nguyên Anh; map VIP vào từ Hóa Thần; mỗi mốc cảnh giới mở thêm map/đồ dùng (cho-hong mục C.2, kèm gợi ý map VIP theo cây).
- **12/12 00:17 – Khách hàng:** người nạp đi trước là chuyện bình thường của game online; studio **không thêm rào 'công bằng'** (bỏ hướng 3 ở trả lời trước). Mô phỏng chỉ đo **giữ chân người không nạp** (họ còn ở lại để làm đối thủ, người bán, đám đông cho người nạp không), không đo công bằng.
- **12/12 00:22 – Khách hàng hỏi trang bị (đồ theo cấp, mặt nạ, cải trang, hào quang, thú cưỡi…).** GDD v10.1 **đã có** (file 04 + data): 10 ô trang bị, 8 bậc theo cảnh giới (Phàm Thiết → Thái Cổ), cường hóa +1–16, khảm linh văn, vũ khí theo phái, tọa kỵ/phi kiếm (8 con GĐ1, sao 0–5), linh thú, thời trang, hào quang, danh hiệu, 9 lớp ngoại hình (có mặt nạ, cánh). **Chỗ lệch với concept, đưa vào phiên đề xuất lối chơi v11:** (1) ô **pháp bảo** đang để GĐ2 → kéo về Bước 1 (1 bản mệnh + 1–2 phụ, theo cây: Cấm Phiên, Hồn Phiên, Tiên Kiếm, Côn Cực Tiên…); (2) chừa **bậc đồ 8+** cho Bước 2; (3) thú cưỡi/linh thú theo cây (Văn Thú, Lôi Thú/Lôi Long, chiến xa Xạ Thần Xa); (4) **cải trang** = mặt nạ danh tính giả gắn Sổ Nhân Quả; (5) set **Cổ Thần Bì Giáp** (luyện thể) cuối Vấn Đỉnh; (6) Tiên Ngọc làm nguyên liệu đồ Tiên.
- **12/12 00:25 – Khách hàng:** tài liệu thiếu, sai hoặc không thống nhất là studio kém. → Lập **`claude/so-quyet-dinh.md`** (nguồn sự thật duy nhất, 16 quyết định) + luật **kiểm nhất quán cuối mỗi phiên**. Đã sửa ngay 2 chỗ lệch (cho-hong mục 3; concept phần 1 gắn ⚠ trỏ về sổ).
- **12/12 00:29 – Khách hàng (Q31):** studio phải tự nhận định và tự chốt sau khi đã phân tích truyện và game; khách hàng là khách và người chơi. → Studio chốt Q17–Q30 trong sổ quyết định. **Đổi việc phiên 4 (07:00):** concept phần 3 **không có danh sách câu hỏi cho khách hàng**; thay bằng bảng 'Studio đã chốt + căn cứ' và mục 'khách hàng có thể phản đối'. Báo cáo 12:00 cũng vậy. Từ giờ chỉ gọi khách hàng khi bị chặn bởi thứ chỉ khách hàng có (giấy phép, tiền, tài khoản, quyết định pháp lý).
- **12/12 02:00–02:30 – Phiên 3 xong:** `claude/concept-phan-2-thi-truong.md`. Kiểm lại bằng web: Tiên Nghịch Mobile (Google Play: ACE JOY GAMES, giấy phép 24/04/2026, 4,9 sao, bị chê nạp ít giá trị/nerf/tính sai); vụ khởi tố game nhái NSO (~2,5 tỷ) → củng cố Q18; báo cáo ĐNA 2026 (tải giảm, doanh thu tăng). Bảng lấy/tránh/chiếm ở mục 7. Kiểm nhất quán: không có quyết định mới; mục 3 tài liệu ghi rõ VLTK/Kiếm Thế/VLCM dựa trên GDD cũ, chưa kiểm lại.
- **12/12 07:00–07:40 – Phiên 4 xong:** `claude/concept-phan-3-de-xuat.md` (định vị + phụ đề "Tán Tu: Bên Lề Thiên Đạo", 3 trụ cột, vòng chơi, hành trình theo cây, 11 hệ trụ cột có luật/chống lạm dụng/chi phí, bảng giữ-đổi-thêm theo từng file GDD, bảng tên B/A, mục 11 "studio đã chốt" thay cho câu hỏi theo Q31). Đo tác động bùa theo mô hình GQĐ: người cày nạp nhiều tới Hóa Thần sớm ~7 ngày (ngày ~17 thay ~24); không đặt rào theo Q14. Cây lên **v1.0**. Kiểm nhất quán: Q29 cập nhật phụ đề; không mâu thuẫn mới.
- **12/12 10:05 – Luật làm việc mới (khách hàng):** mỗi lần studio nhờ Gemini hỗ trợ, phải **tạo file .md tạm gửi thẳng trong cuộc trò chuyện** (SendUserFile), trong file có sẵn **YÊU CẦU ở đầu + tài liệu cần đính kèm đã gộp**; khách hàng chỉ đính kèm file vào Gemini và gõ "Làm theo YÊU CẦU ở đầu file". Không bắt khách hàng vào project tìm file. Đã làm cho G1–G4.
- **12/12 10:07 – Bổ sung luật Gemini:** mỗi YÊU CẦU gửi Gemini phải kèm phần 'CÁCH TRẢ KẾT QUẢ': Gemini xuất 1 file .md tên rõ ràng (G?_KET_QUA_...md; không tạo được file thì 1 khối code) + 1 khối 'TIN NHẮN GỬI CLAUDE' để khách hàng dán nguyên văn. Đã cập nhật G1–G4.
- **12/12 10:30–11:10 – Nhận G1 (đánh giá độc lập của Gemini).** Kiểm lại ý truyện bằng tên chương: Lăng Thiên Hầu có ở Tiên Giới (ch.323–324) → G1 sai, giữ Q15; Tư Đồ Nam đoạt xá **Ma Đồng** của Tôn Thái (ch.428, 512) → sửa Q10; Lý Mộ Uyển mất thân ch.338 (Hóa Thần), Thiên Đạo Sứ Giả ch.407–408 (Anh Biến). Nhận phần lớn ý về phạm vi/lạm dụng/bỏ sót → sổ Q32–Q46; Q17 bị Q35 thay. Sửa cây v1.1, concept 1–3. Đối chiếu đủ ở `claude/doi-chieu-g1.md`. **Phiên v11 bắt đầu bằng cắt MVP** (G1 chấm khả thi 3/10).
- **12/12 10:52 – Nhận G2 (kiểm trùng tên).** Không game/app/nhãn hiệu nào trùng 4 phương án; "Tán Tu" đứng một mình rủi ro cao (từ chung + fandom Toàn Chức Cao Thủ). Studio kiểm lại cụm "Bên Lề Thiên Đạo": không ra sản phẩm trùng. Chốt Q29: tên chính thức "Tán Tu: Bên Lề Thiên Đạo", công khai luôn dùng đủ tên. Tra nhãn hiệu thủ công + nộp đơn là việc khách hàng (Q45).
- **12/12 10:55–11:20 – Nhận G3 (5 game thành công).** Khớp Q14 (chỉ bán tiện ích). GDD đã có chia tiền đấu giá gia tộc (09 §1.8) và phái hỗ trợ Mộc (42). Thêm Q47 chống lừa đảo giao dịch, Q48 lịch 2–3 khung giờ vàng, Q49 chỉ 4 trục sức mạnh chính, Q50 dòng hiếm rơi từ quái thường. Phần 2 mục 3 cập nhật nguồn G3.
- **12/12 11:02–11:15 – Nhận G4 (VFX anime).** Lưu `nguon/gemini-G4-vfx-anime.md`. Chốt Q51 luật VFX (bảng màu từng nhóm, Tiên Lực là lớp phủ giữ màu phái, đổi màu chừa cho bản nguyên để không trùng Hồn Phiên, nhịp khung hình, Thiên Nghịch Châu chỉ NPC). Sửa concept 3 mục 7 và goc-buoc-2 theo Q51. Số tập anime Gemini ghi 'không chắc' → chỉ dùng mô tả, không dẫn số tập. Đủ G1–G4.
- **12/12 11:08 – Khách hàng:** muốn game hướng tới giao lưu, trao đổi, tích trữ (đồ có hạn kiểu NSO, rương/hành trang mở rộng bằng vật phẩm). Studio rà GDD: có đủ hạn sử dụng (04 §1.2), thời trang có hạn, Càn Khôn Đại/Trữ Vật Rương (05 §3.5), xu sự kiện (45) – **nhưng khóa quá nhiều** (đồ có hạn không giao dịch, phần thưởng sự kiện là LT/LN khóa). Ghi Q52; gửi G5 cho Gemini (file G5_kinh_te_giao_luu.md).
- **12/12 11:16 – Khách hàng:** "hỏi phần nào cũng hổng là không được" → lập **`claude/cay-goc-san-pham.md`**: 17 nhánh toàn game từ góc người chơi/khách hàng, mỗi nút ✅ có (file) / 🔁 đổi (Q) / ➕ mới / ⏸ hoãn / ❗ hổng; **5 chỗ hổng** H1–H5 có người làm và hạn. Gửi G6 cho Gemini soát cây từ góc người chơi lâu năm.
  - **Luật hỗ trợ Gemini:** khách hàng chuyển giúp **8:00–23:00 hằng ngày**. Studio báo sớm, mỗi yêu cầu kèm file G?.md gửi trong chat; việc cần Gemini dồn vào khung này, không để phiên đêm phụ thuộc Gemini.
  - **Luật mới:** mỗi khi thêm/đổi hệ, cập nhật cây gốc sản phẩm (cùng sổ quyết định) trong bước kiểm nhất quán cuối phiên.
- **12/12 11:25–11:50 – Nhận G5 (kinh tế giao lưu).** Lập `claude/kinh-te-giao-luu.md`: bảng cờ giao dịch, 3 chuỗi nguyên liệu chéo, vật chứa theo truyện. Bỏ ý G5 dùng Thiên Nghịch Châu làm kho (trái luật vật của nhân vật chính); sửa tên tiền nạp (Linh Ngọc, không phải Tiên Ngọc); thay thanh Thể Lực bằng trần đồ không khóa/ngày. Sổ Q53–Q57. Cây gốc: lấp H1–H3, còn H4 (chỉ số giữ chân), H5 (bộ tên B).
- **12/12 11:31–11:55 – Nhận G6 (soát cây gốc).** 15 ý 'thiếu' G6 nêu thật ra đã có trong GDD (chuyển cường hóa, pity, auto nhặt/bán, mua lại, xóa nhân vật, ghép đội, lôi đài, tự chuyển tộc trưởng, Hòa bình mặc định, thọ nguyên chỉ tính online…) – lỗi do cây gốc viết quá gọn → thêm nhánh 18. Thiếu thật 6 (Q58), lỗ lạm dụng 6 (Q59). File `claude/doi-chieu-g6.md`.
- **12/12 11:39 – Khách hàng (Q60):** RMT, PK, acc phụ là rủi ro chung, chấp nhận; làng/tông môn/thành không PK, chỉ tỉ thí (GDD 09 đã có). Studio không liệt kê các rủi ro chung này làm 'rủi ro' trong báo cáo nữa; chỉ nêu rủi ro riêng của dự án.
- **12/12 11:56 – Khách hàng:** không nhắc phạm vi so với đội 1 dev + 1 art cho tới khi tài liệu đủ; mô phỏng 100–500 người chơi (tổ đội, giao thương…). Studio viết `tools/sim/sim_v11_xa_hoi.py`, chạy 206 lượt; báo cáo `claude/mo-phong-nguoi-choi.md`.
- **12/12 12:01 – Khách hàng:** chơi NSO 3–5 acc (chính + phụ) để trao đổi, thử nhiều phái, tổ đội 2–3 người tự chủ. Studio thêm kiểu đa tài khoản vào mô phỏng → không hại người 1 acc, làm chợ dày → chốt Q61 (5 acc/SĐT, kho chung, phó bản 2–3 người). Sau mô phỏng chốt Q62 trần bùa, Q63 tham số kinh tế.
- **12/12 12:00–12:15 – Bước báo cáo concept xong:** cập nhật `nghich-thien-tong-hop.md` (mục 00 + nhãn ⚠ cho phần v10.1) và `nhat-ky-ban-giao.md` (lần 8); gói `NghichThien_concept_danh_gia_1212.zip` (00_DOC_TRUOC, 0_concept gồm bản gộp + HTML điện thoại, 1_gdd, 2_phan_tich chạy lại 12/12, 3_studio, 4_ban_thu_chieu, 5_mo_phong). Câu lệnh đánh giá bỏ phần khả thi theo đội (khách hàng 11:56) và bỏ rủi ro chung (Q60, Q61).
  - **Tạm dừng sau báo cáo concept, chờ khách hàng duyệt và đánh giá bên ngoài.** Không đặt phiên mới. Khi khách hàng nhắn: làm đợt v11 (áp Q01–Q63 vào GDD, mô phỏng bản 2, H4, H5, sửa goc-buoc-2 §2.5).
- **12/12 13:15 – Khách hàng góp ý sau khi đọc báo cáo** (mở dần + web, vé đi nhanh, đồ 90–100, thêm nhánh Ý Cảnh, Hóa Phàm gọn + tẩy, tàn hồn dẫn đường, Vấn đạo dễ, boss truyện còn thiếu, Cổ Thần Chi Địa qua trận cổ, thú Lôi/Văn, chuẩn bị Bước 2). 13:16: khách hàng chỉ góp ý từ góc người đọc/người chơi, studio tự phân tích và làm.
- **12/12 13:20–13:45 – Studio:** rà thấy GDD chỉ có 10 boss chung và tọa kỵ/linh thú chung → `claude/phan-tich-sau-noi-dung.md` (61 boss theo truyện đủ 7 cảnh giới, Cổ Thần Chi Địa 2 lớp, hệ thú theo truyện, Ý Cảnh 5 nhánh, 3 tàn hồn, 11 tuyến truyện chừa cho Bước 2). Sổ Q64–Q74 (Q19 mở rộng, Q32 rõ hóa, Q40 thêm). "Loạn Tinh Hải" là Phàm Nhân Tu Tiên → lấy ý ghép Tu Ma Hải (Q73). Gửi **G7** cho Gemini: kiểm 9 điểm ⚠ + 3 bảng lột sạch Bước 1 + mạch Bước 2.

## Lịch v11 – 5 phần còn lại (lập 12/12 13:30, khách hàng 13:29: "tiếp tục lên kế hoạch làm tiếp")

Thay cho phiên 5–9 cũ. Studio tự chạy, chỉ gọi khách hàng khi cần Gemini (8:00–23:00) hoặc việc chỉ khách hàng làm được.

| Phần | Việc | Đầu ra | Cần Gemini |
| --- | --- | --- | --- |
| 1 | Học truyện tu tiên khác: thú cưỡi, phân cấp bảo vật, đan, nghề | `hoc-truyen-khac.md`, Q75–Q77 | G8 (6 truyện) |
| 2 | **Áp quyết định vào dữ liệu GDD đợt 1:** boss truyện (61), thú truyện, Ý Cảnh 5 nhánh, pháp bảo 5 bậc, độ tinh, Phàm Tâm, cờ Bước 2; validator LT34+ | `data/*.csv` mới + file 04, 06, 37 sửa | G7 (kiểm ⚠) |
| 3 | **Áp đợt 2 + tên:** kinh tế giao lưu (cờ giao dịch, trần, lệnh bài), đa tài khoản, tàn hồn dẫn đường, đổi tên Tán Tu 16 file, `ten_rieng.csv` bộ B (lấp H5) | GDD v11 bản nháp | — |
| 4 | **VFX + art:** vfx_spec theo Q51 + 5 nhánh Ý Cảnh + 61 boss (12 khuôn) + thú; asset_list sinh lại | `vfx_spec`, `asset_list` | — |
| 5 | **Online + mô phỏng bản 2 + xuất bản:** dev_spec (Q35, tham số chỉnh nóng Q63), mô phỏng kinh tế bản 2 (chỗ tiêu mới), H4 chỉ số giữ chân, kiểm nhất quán, xuất **GDD v11** + báo cáo | 2 zip v11 + báo cáo | — |

- 12/12 13:30 – **Phần 1 xong** (`claude/hoc-truyen-khac.md`, Q75–Q77; gửi G8). Bắt đầu Phần 2.
- 12/12 13:30–13:35 – **Phần 2 xong (đợt 1, bản nháp):** `tools/v11/gen_v11_dot1.py` sinh `data_v11/` (boss_v11 61, pet_story 10, y_canh_nhanh 5, phap_bao_bac 20, do_tinh_luat 11, pham_tam 8, co_buoc2 11, tan_hon 3); `tools/v11/validate_v11.py` luật LT38–LT45: **0 lỗi**, 8 mục ⚠ chờ G7. Validator v10.1 vẫn **0 lỗi** (data_v11 chưa gộp, gộp ở Phần 3). File 04, 06, 37 thêm mục "v11 (nháp)". Kiểm nhất quán bắt lệch Luyện Khí/Ngưng Khí → Q78.
  - Tiếp: **Phần 3** (gộp data_v11 vào data/ + kinh tế giao lưu + đa tài khoản + đổi tên Tán Tu, Ngưng Khí + `ten_rieng.csv` bộ B). Chạy khi khách hàng quay lại hoặc khi có G7.
- 12/12 13:37–13:41 – **Phần 3 (a–d) xong** (tự chạy theo lịch, khách hàng đang ngủ):
  - (a) **Tên game → "Tán Tu: Bên Lề Thiên Đạo"** ở file 00, 26, 29, 31, 39, 44, 48, CLAUDE.md, bộ lệnh, generator cẩm nang + web cẩm nang; giữ "GĐ4 – Nghịch Thiên" (tên giai đoạn, không phải tên game) và "Thiên Nghịch Châu". **"Luyện Khí" → "Ngưng Khí"** (Q78): 1.377 chỗ trong 55 file, không đụng "Luyện Khí Sư", "Luyện Khí Các", nghề luyện khí.
  - (b) **Gộp dữ liệu v11 vào `data/`**: 8 bảng + schema trong `_schema.json`; generator ghi thẳng vào `data/`; bỏ thư mục nháp. Boss chung cũ BOSS_001–010 giữ làm **khuôn chỉ số** (`khuon_chi_so`). Bậc pháp bảo 5 để trống cảnh giới mở (REALM_08+ chưa có – LT36, Phần 5).
  - (c) **`ten_rieng.csv`**: 79 tên truyện (người, thế lực, địa danh, thú, bảo vật, thuật) có bộ B; bộ A trống, studio đặt trước thứ công khai đầu tiên. Luật LT35. **Lấp H5.**
  - (d) Kiểm: validator **0 lỗi** (8.702 dòng), kiểm chéo **50/50**, parity **15/15**, validator v11 (LT35, LT38–LT45) **0 lỗi**. Sổ cột "đã áp" cập nhật cho Q07, Q11, Q64, Q66–Q69, Q71, Q74, Q75, Q78; cây gốc đếm lại.
  - Còn của Phần 3 → **Phần 3b**: đưa kinh tế giao lưu vào dữ liệu (cờ giao dịch Q53, trần Q56/Q63, lệnh bài Q57, Lệnh Súc Địa Q70), đa tài khoản (Q61) vào `server_config`, lời thoại 3 tàn hồn, danh sách pháp bảo cụ thể theo 5 bậc.
- 12/12 13:45–13:49 – **Phần 3b xong** (tự chạy):
  - Cờ giao dịch Q53 → `co_giao_dich.csv` + `tools/v11/ap_giao_dich.py` (44 món đổi cờ, 121 thẻ tồn tại sửa câu 8; luật "khóa theo bản sao" → Q79).
  - `server_config`: `giao_dich` (dưới Trúc Cơ, trần 15, thuế, lệnh bài), `bua` (trần 2h x3 + 4h x2), `tai_khoan` (5 acc/SĐT, kho chung), `pho_ban_so_nguoi` (2–5 người), `ti_le_roi_chinh_nong`, trận cổ Cổ Thần Chi Địa, `suc_dia_lenh`.
  - Vật phẩm mới `ITM_LENHBAI_LN`, `ITM_SUCDIA_7`, `ITM_SUCDIA_30` đủ shop, nguồn, cách dùng, thẻ tồn tại, "bỏ đi mất gì".
  - `tan_hon_loi.csv` 16 câu gắn mốc mở tính năng + trang cẩm nang.
  - `phap_bao.csv` 20 pháp bảo theo 4 bậc (bậc 5 chừa Bước 2); thêm 8 tên bộ B (`ten_rieng.csv` 87 tên).
  - File 05, 07, 14, 19 thêm mục v11.
  - **Phát hiện ⚠:** "Tị Thiên Quan" (817–819) có thể là quan tài tránh trời (vật phẩm) chứ không phải quan ải → B715 và pháp bảo gắn ⚠, chờ G7.
  - Kiểm: validator **0 lỗi** (8.773 dòng), kiểm chéo **50/50**, validator v11 **0 lỗi**, 10 mục ⚠ chờ G7.
  - Tiếp: **Phần 4** (VFX theo Q51 + 5 nhánh Ý Cảnh + khuôn boss/thú; sinh lại asset_list). Chờ khách hàng quay lại hoặc tự chạy.
- 12/12 13:54–13:56 – **Phần 4 xong** (tự chạy): `tools/v11/gen_v11_art.py`.
  - `vfx_spec` +23: 5 nhánh Ý Cảnh, Tiên Lực lớp phủ, 5 độn quang, 13 cơ chế boss truyện (cảnh báo ≥ 1.000 ms).
  - `art_spec` +2: `BOSS_KHUON`, `PET_TRUYEN`.
  - `asset_list` +127 v11 (11 khuôn boss, 61 biến thể đổi màu, 10 thú, 20 icon pháp bảo, 2 icon, 23 VFX) và **+224 mã ảnh thiếu (lấp TSP_09)**. Còn 106 mã âm thanh, hoãn Q04.
  - Khoảng 9.284 frame (trước 7.349). File 13, 22, 43 thêm mục v11.
  - Kiểm: validator 0 lỗi (8.799 dòng), kiểm chéo 50/50, v11 0 lỗi.
  - Tiếp: **Phần 5** (online dev_spec + tham số đổi nóng, REALM_08+ cờ đóng LT36, mô phỏng kinh tế bản 2 có chỗ tiêu mới, H4 chỉ số giữ chân, kiểm nhất quán toàn bộ, xuất GDD v11 + báo cáo). Phần 5 có báo cáo cho khách hàng → làm khi khách hàng quay lại (khoảng 15:30) hoặc khi có G7/G8.
- 12/12 14:00–14:04 – **Phần 5a xong** (tự chạy):
  - `realm_buoc2.csv` REALM_08–13 cờ đóng + `server_config.canh_gioi.cap_toi_da` (LT36).
  - `dev_spec` +6 (`V11_*`: cấu hình nóng, kho chung, giao dịch, bùa, thuần phục, ôn dưỡng).
  - **Mô phỏng bản 2** (`claude/mo-phong-ban-2.md`):
    - chỗ tiêu ≥ 0,90 làm chợ lệnh bài sập, nên nhắm 0,80–0,85 và đặt khoảng giá 60–150 nghìn linh thạch/100 Linh Ngọc;
    - đan thú nấu từ linh thảo làm tỉ lệ tới Hóa Thần tụt 57% → 39%, nên đổi sang thú hồn;
    - trần nhóm không chặn được bot khôn (25–58%), nên dựa vào phát hiện hành vi.
    - → Q80.
  - **Lấp H4** (Q81: 10 chỉ số + ngưỡng + mốc tuần). **Cây gốc không còn chỗ hổng ❗.**
  - Kiểm: validator 0 lỗi (8.811 dòng), kiểm chéo 50/50, v11 0 lỗi.
  - Còn **Phần 5b**: đưa Q80/Q81 vào file 16, 41, 25 + `server_config` (khoảng giá lệnh bài, rơi thú hồn/khoáng); ghép G7/G8; kiểm nhất quán toàn bộ; xuất GDD v11 + báo cáo khách hàng. Làm khi khách hàng quay lại (~15:30).
- **12/12 17:51–17:57 – Khách hàng online**, gửi lại G7/G8 cho khách hàng; nhận **G7**.
- 12/12 17:57–18:00 – **Ghép G7** (`claude/doi-chieu-g7.md`):
  - Nhận nội dung, giữ số chương theo mục lục; không nhận các chỗ lệch (Tôn Đại Trụ, Tôn Thái).
  - **Q82:** Ý Cảnh còn 3 nhánh thật (Sát Lục, Sinh Tử, Tuế Nguyệt) + Thuật Đạo (Lôi, Huyễn, Hồn).
  - **Q83:** đầu tư 2 đồng hành biểu tượng.
  - **Q84:** bản mở rộng 1 = Âm Hư–Dương Thực + La Thiên.
  - Thêm boss B407 Lý Nguyên Phong (62 boss); 5 tên Tử hệ / Lý Nguyên Phong vào bộ B (92 tên).
  - Cây truyện thêm §12 Bước 2 định hướng.
  - Kiểm: validator 0 lỗi (8.819 dòng), kiểm chéo 50/50, v11 0 lỗi.
  - Còn ⚠: Tị Thiên Quan, chương Tuế Nguyệt, vai Tôn Thái ở Bước 2.
  - Chờ **G8**, sau đó Phần 5b (Q80/Q81 vào file 16, 41, 25; lời thoại 2 đồng hành Q83; kiểm nhất quán; xuất GDD v11 + báo cáo).
- 12/12 18:01–18:03 – **Nhận và ghép G8** (`claude/hoc-truyen-khac.md` §8):
  - Giữ Q75; G8 xác nhận bậc bảo vật + ôn dưỡng.
  - **Nhận:** Q85 đan lôi + bảo kê; Q86 đổ thạch (chỉ linh thạch, thay "đồ chưa giám định"); Q87 dị bảo có tác dụng phụ (chỉ pháp bảo phụ); Q88 ủy thác luyện, hỏa chủng điểm nóng, Chiêu Văn riêng của boss, trận nhãn gia tộc chiến, kỹ năng tiện ích của thú.
  - **Không nhận:** dung hợp ăn pháp bảo, khôi lỗi tự chế, hội kín ẩn danh, tọa kỵ liên server.
  - `server_config` thêm `luyen_v11`, `do_thach`, `di_bao`.
  - **Đã có đủ G7 + G8 → làm Phần 5b** (đưa Q80–Q88 vào file + dữ liệu vật phẩm, lời thoại 2 đồng hành Q83, kiểm nhất quán, xuất GDD v11 + báo cáo).
- 12/12 18:06–18:10 – **Phần 5b xong, xuất GDD v11:**
  - Q80–Q88 vào file 04, 05, 09, 16, 18, 25, 41, 47.
  - `ITM_NGUYENTHACH` (đổ thạch) đủ shop, nguồn, thẻ tồn tại.
  - `dong_hanh_loi.csv` (khí linh 34 câu, Lôi Oa 32 câu; LT46).
  - **Kiểm nhất quán:** 88 quyết định liên tục; cây gốc chỉ trỏ Q có thật; file nhắc trong sổ/cây đều tồn tại; không còn "Luyện Khí" cảnh giới, "data_v11", "5 nhánh Ý Cảnh" ở tài liệu hiện hành.
  - Validator 0 lỗi (8.890 dòng), kiểm chéo 50/50, parity 15/15, v11 0 lỗi.
  - Tổng hợp mục 000, nhật ký lần 9, CHANGELOG v11.
  - Gửi `TanTu_GDD_v11.zip` + `BAO_CAO_v11.md`.
- 12/12 18:22–18:32 – Góp ý thú cưỡi, ba hệ tu, cải trang, danh hiệu → Q89–Q91 (cơ chế, file 04/37 v11, server_config). Gửi G9; danh sách chờ G9.
- 12/12 18:35 – Khách hàng: tu chân chính, Tiên + Cổ tộc phụ; Cổ tộc qua cải trang có chỉ số (Cổ Thần HP/Thủ) → sửa Q90; gửi G10 (sáng tạo bộ Cổ tộc).
- 12/12 20:17–20:35 – Nhận G9, G10 → đối chiếu (doi_chieu_g9_g10.md), Q92; sinh 6 bảng (tools/v11/gen_v11_toaky.py); validator 0 lỗi, kiểm chéo 50/50.
- 12/12 20:34–20:50 – Mô phỏng PvP bộ Cổ tộc → Q93 (×0,5 khi đánh người); Lôi Oa 3 nguồn lệch → câu hỏi TikTok Tako; ghi nhớ: thông tin khách hàng là góc nhìn người đọc, studio tự kiểm. Xuất GDD v11.1.
- 12/12 21:06–21:20 – Nhận G11 → đối chiếu (doi_chieu_g11.md); 12 mâu thuẫn: nhận 11, nhận một phần 1; Q94 (kho chung SĐT, Cổ Thần sao, 62 boss, Xạ Thần Xa, B405, 2–5 người), Q95 (7 ngày đầu, tên map, Thuận/Nghịch, PvP ×0,5 in trên đồ, phường thị, thẻ thuật ngữ). Validator 0 lỗi, v11 0 lỗi, kiểm chéo 50/50.
- 12/12 21:10–21:30 – Nhận G12 → doi_chieu_g12.md, Q96: Lôi Oa Hóa Thần (B513), bỏ B715 (Tị Thiên Quan là quan tài), Chu Tước Tử đời 14 sửa, bỏ FLAG_TONTHAI (10 tuyến), B717 2 pha, B407 Hóa Thần, thêm B103/B207 → 64 boss. Kiểm: 0 lỗi, v11 0 lỗi, 50/50.
- 12/12 21:14–21:45 – Nhận G13 → doi_chieu_g13.md, Q97 (Cổ Thần sao 1 Hóa Thần/2 Anh Biến/3 Vấn Đỉnh; 5 địa điểm + 4 nhân vật vào cây §14; phim; tham_chieu_phim_art.md). Xuất GDD v11.2.
- 12/12 21:26–21:40 – 8 câu hỏi phim → Q98: Lôi Oa phim tập 63 (đóng ⚠), Văn Thú cưỡi (MNT_VANTHU), Tử hệ trắng+tím, phim đã sang Bước 2.
- 12/12 21:30–21:55 – Nhận G14 → doi_chieu_g14.md, Q99: ngưỡng giữ chân 2 lớp + chỉ số 11, 12; lịch D1–D7 (07 §3b); PK từ Trúc Cơ 3; lập gia tộc từ Trúc Cơ 5; kênh Tông ngày 1; 10 điểm chạm bắt buộc cho lớp 1.
- 13/12 07:35–08:15 – Chia lớp (Q100): chia_lop.md + tools/v11/gen_chia_lop.py + data/lop_asset.csv, lop_noi_dung.csv; phát hiện lớp 1 offline nên 10 điểm chạm Q99 áp đủ từ lớp 2; chờ khách hàng xác nhận 3 phái. Xuất v11.3.
- 13/12 08:05–09:30 – Khách hàng 10 điểm → Q101: lớp 1 online, 3 phái Kim/Hỏa/Thủy, tên truyện + ID cố định, SQL có khóa (tools/gen_sql.py, sql/), luật tự quyết, thiết kế map lớp 1, UI lớp 1 + Design, art bible + G15, GOI_LOP1. Xuất v11.4.
