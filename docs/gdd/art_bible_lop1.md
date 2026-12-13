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
| Nhân vật | Nhận ra phái **chỉ qua dáng và màu** từ xa (khớp `sect.csv`, `outfit.csv` – sửa v12): Kim kiếm khách áo trắng bạc, cổ đứng, bao kiếm sau lưng; Hỏa võ sĩ áo đỏ đen, tay áo xắn, **hộ thủ (găng) lửa**; Thủy tu sĩ áo lam băng, tay áo dài như nước, **quạt ngọc**. Lớp 2 thêm: Thổ võ tăng áo nâu vàng, giáp ngực đá, **chùy + thuẫn**; Mộc dược sư áo xanh lục, khăn lá, túi thuốc, **trượng gỗ** (`art_design_lop1_2.md`) |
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
| Vũ khí | Ảnh rời, gắn ổ xương `O_VU_KHI` (thay chấm neo `#FF00FF` cũ – Q105) |
| Trang phục | 1 tờ 16 bộ phận trên khuôn `KHUON_NV` (`nhan_vat_ghep_xuong.md`) |
| Hoạt ảnh | 8 hoạt ảnh trên bộ xương (idle, run, attack, cast, hurt, die, meditate, ride), 12 fps – không vẽ frame (Q105) |
| Tên file | Đúng mã asset, ví dụ `CHR_KIM_M_T1.png` (1 tờ bộ phận); không có sheet hoạt ảnh |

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
| Vũ khí | 9 | Sprite rời gắn ổ `O_VU_KHI` | Kim: kiếm; Hỏa: hộ thủ (đôi găng, gắn 2 cổ tay); Thủy: quạt ngọc (sửa v12 theo `sect.csv`) |
| Quái | 10 | 96×96 | Theo `mob.csv._ngoai_hinh`; mỗi map một cặp quái, màu hợp tileset |
| Boss | 3 khuôn (B101, B102, B103) | Khuôn có sẵn, đổi màu + phụ kiện | B102 sói to gấp 2, bờm gió |
| NPC | 85 | 96×96, đứng 2 frame | Chưởng môn / trưởng lão mỗi phái có màu phái |
| Kiến trúc tông | 39 (3 phái × 13) | Theo `map_brief` | Kim: đá trắng, mái xám, kiếm cắm; Hỏa: đá đen, mái đỏ, lò lửa; Thủy: băng lam, mái bạc |
| Tileset | TS_DQ, TS_ND, TS_DL, TS_TM | Ô 64×64: 4 nền biến thể + 13 ô mép + 2 ô vách → Rule Tile (art_bible_lop2 §4) | **Vách cliff 2 ô có mặt tối + đỉnh sáng** (luật M1) |
| VFX chiêu | 18 (6 × 3 phái) | Particle System + bộ hạt `VFX_HAT_*` (art_bible_lop2 §3, v12) | Kim: lưỡi chém trắng vàng, mảnh kiếm; Hỏa: lửa cam đỏ, xoáy, nổ; Thủy: băng lam, vòng sóng, tinh thể |
| VFX hệ thống | 31 | | Lên tầng (cột sáng), đồ rơi (cột màu phẩm), độ kiếp (mây, sét tím trắng, vòng trận vàng), trúng đòn, chí mạng |
| UI kit | 16 | Khung, nút, thẻ ngọc giản, hoa văn mây góc | Theo `ui_lop1.md` §1 |
| Icon | 302 | Vẽ 32×32, hiển thị ×2 | Một vật thể rõ ở giữa, nền trong, viền theo phẩm do game vẽ |

## 4. Bảng chấm asset (đạt khi mọi dòng "Có")

| # | Câu hỏi | Có / Không |
| --- | --- | --- |
| C1 | Đúng kích thước khung (và đủ ô bộ phận nếu là tờ bộ phận)? | |
| C2 | Nhìn sang phải, không có hướng khác? | |
| C3 | Chỉ dùng màu trong bảng 40 màu? | |
| C4 | Viền 1 px, không khử răng cưa, không nửa pixel? | |
| C5 | Ánh sáng từ trên trái, tối đa 3 sắc độ / vùng? | |
| C6 | Nền trong suốt, không chữ? | |
| C7 | Nhân vật / quái thu nhỏ còn 64 px vẫn nhận ra (phái, loài)? | |
| C8 | Cùng phong cách với mẫu chuẩn (đặt cạnh nhau không lệch)? | |
| C9 | Ghép lên bộ xương chạy 8 hoạt ảnh không lộ khe hở / pixel trôi giữa các bộ phận? | |
| C10 | Chấm khớp của bộ phận lệch ≤ 2 px so với khuôn; vũ khí gắn đúng ổ `O_VU_KHI`? | |
| C11 | VFX đúng màu hệ, dễ thấy trên cả nền sáng và nền tối? | |
| C12 | Không giống hình phim, logo, nhân vật có bản quyền (Q51)? | |

## 5. Công cụ nào làm gì (đánh giá của studio)

| Việc | Hợp với | Lý do |
| --- | --- | --- |
| **Nhân vật, quái, NPC, tọa kỵ:** chỉ vẽ **tờ bộ phận tĩnh** theo khuôn | **Gemini** (ảnh tĩnh) | Q105: hoạt ảnh do bộ xương chung, không vẽ frame. Khách hàng thử PixelLab, hoạt ảnh không đồng nhất nên bỏ |
| Icon, khung UI, vật thể map, tileset | **Gemini**, rồi máy chuẩn hóa | Đợt 0 chứng minh Gemini vẽ ảnh tĩnh tốt. PixelLab chỉ thử cho tileset nếu tiện |
| Key art, ảnh bìa, nền đăng nhập, concept tham khảo (không vào game dạng pixel) | Gemini, **chế độ tạo ảnh**. Không bắt buộc | Ảnh minh họa lớn. Không dùng cho sprite, icon |
| ~~Sprite có animation bằng PixelLab~~ | **Bỏ (Q105)** | Hoạt ảnh làm bằng bộ xương chung trong Unity (`nhan_vat_ghep_xuong.md`) |
| VFX chiêu, hệ thống, hào quang | **Claude Code** (Particle System) + Gemini vẽ 8 bộ hạt tĩnh | v12: không vẽ sprite sheet VFX (art_bible_lop2 §3) |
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
