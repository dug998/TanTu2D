# Concept – Phần 3: Định hướng tổng thể "Tán Tu" (tới Vấn Đỉnh) và cách áp vào GDD

> Studio · phiên 4 · 12/12/2026 07:00 · Lead GD chủ trì; Dev/Art chỉ đánh giá khả thi.
> Tài liệu gốc khi lệch nhau: **`claude/so-quyet-dinh.md`** (Q01–Q31) → **`claude/cay-cot-truyen-tien-nghich.md` (v1.0)** → tài liệu này → GDD v10.1.
> Theo Q31 (khách hàng 00:29): **studio tự chốt thiết kế**; tài liệu này không có danh sách câu hỏi cho khách hàng, chỉ có mục 11 "studio đã chốt – khách hàng phản đối nếu thấy sai".
> Tên trong tài liệu: mã + tên gốc truyện (để soát); trong game dùng bộ B khi làm/test, **bộ A tự đặt** khi có thứ công khai đầu tiên.

> **⚠ SỬA SAU ĐÁNH GIÁ ĐỘC LẬP G1 (12/12 11:00)** – các mục dưới đây bị thay bởi sổ quyết định Q32–Q46, đối chiếu chi tiết ở `claude/doi-chieu-g1.md`:
> - Kiến trúc: **1 server khối liền đa kênh**, module tách trong code, không tách dịch vụ mạng ở Bước 1 (Q35, thay Q17).
> - **Cắt / hoãn:** Lão quái ký sinh (gộp vào khí linh pháp bảo), mặt nạ danh tính giả, đồ chưa giám định, khôi lỗi lắp ráp, nghề mở kỹ năng chiến đấu, đêm nguy hiểm, vết nứt ma hóa, Hoàng Tuyền tự tìm đường về; Điêu khắc → bảng thành tích; Phàm tục kiếp → chuỗi Hóa Phàm (Q36).
> - Hóa Phàm = chuỗi ngắn trải **nhiều ngày** (cổng thời gian không mua được) (Q32). Vấn Đỉnh không bắt đủ ngũ hành (Q33).
> - Chống bot/RMT, luật PK chặn lạm dụng, trần chung vượt cảnh, thưởng đại năng theo tham gia, Chu Tước Ấn chỉ là danh hiệu, 3 phút đầu có đánh nhau, cơ chế bắt kịp (Q37–Q43).
> - Ước lượng 50–60 ngày công **không đáng tin**; ước lại theo bản MVP ở phiên v11 (Q46).

---

## 1. Định vị

**Câu định vị:** *Tán Tu là MMO 2D pixel nhìn từ trên xuống, nơi bạn là một tán tu vô danh sống trong thế giới Tiên Nghịch, đi sau nhân vật chính một bước, tự tu từ phàm nhân tới Vấn Đỉnh.*

**Phụ đề (Q29):** **"Tán Tu: Bên Lề Thiên Đạo"**. Tiêu chí chọn: không chứa "Nghịch", "Tiên Nghịch", "Phàm Nhân"; nói đúng vai nhân vật phụ; ngắn. Phải kiểm trùng nhãn hiệu trước khi công khai. Hai phương án dự phòng: "Tán Tu: Kẻ Đi Sau", "Tán Tu: Phàm Thân Vấn Đỉnh".

**3 trụ cột khác biệt** (từ bảng "khoảng trống" ở phần 2, mục 7):

1. **Sống trong truyện:** các sự kiện lớn của Bước 1 (Đằng gia diệt môn, lệnh truy sát trăm ngày, Cổ Thần Chi Địa, Tiên Giới, Chu Tước Mộ, Lôi Tiên Giới) là map, boss, sự kiện mà người chơi đi qua. Game thẻ bài cùng IP không làm được việc này.
2. **Nghịch hay thuận:** từ Trúc Cơ chọn Thuận Tu hoặc Nghịch Tu (Đoạt Cơ); ý cảnh là đường đột phá, không mua được; Căn Cơ là gốc cho Bước 2.
3. **Nhân quả giữa người với người:** PK để lại nợ, báo thù công khai, treo thưởng bằng tiền của chính nạn nhân; server 18+.

## 2. Người chơi mục tiêu (18+, Q01)

| Nhóm | Cần gì | Có trong Tán Tu |
| --- | --- | --- |
| 25–35 tuổi, từng chơi NSO/NRO (nhóm chính, GDD file 30) | Phiên 15–30 phút vẫn có kết quả, hoài niệm, chơi với bạn cũ | Nhịp ngày kiểu NSO, treo máy có giới hạn, gia tộc |
| Người đọc truyện tu tiên | Thấy lại thế giới truyện, cảnh giới đúng, pháp bảo đúng | Cây cốt truyện v1.0, đại năng giáng thế |
| Người thích PK và cạnh tranh | Đối thủ thật, xếp hạng, hậu quả | Tu Ma Hải, Sổ Nhân Quả, chiến trường, server-first |

## 3. Vòng chơi

| Nhịp | Người chơi làm gì |
| --- | --- |
| **5 phút** | Đánh quái/nhặt đồ ở bãi hợp cảnh giới; hứng Sương linh trong Động phủ (khung sáng/tối); nhận nhiệm vụ ngày |
| **1 ngày** | Nhiệm vụ ngày tông môn; boss theo giờ; 1 lượt bí cảnh; treo máy + bế quan; chợ: bán tài nguyên, mua nguyên liệu |
| **1 tuần** | 2 lần đại năng Bước 2 giáng thế giảng đạo; chiến gia tộc (cấm chế bao thành); Vực Ngoại Chiến Trường (khi quốc cấp ≥ 4); bảng xếp hạng tuần |
| **1 mùa (khoảng 2–3 tháng)** | Mở bí cảnh lớn theo mùa (Vũ Chi Tiên Giới, Chu Tước Mộ – ai thắng giữ Chu Tước Ấn); đại năng Bước 3 (tháng); đua server-first nâng quốc cấp; sự kiện truyện (Sát tinh qua đường) |

## 4. Hành trình phàm nhân → Vấn Đỉnh (bám cây v1.0)

| Cảnh giới (lv) | Ngày **vào** cảnh giới, người chơi chuẩn (GDD file 48; viên mãn Vấn Đỉnh ≈ ngày 180, file 02) | Vùng / arc truyện | Mốc chính |
| --- | --- | --- | --- |
| Ngưng Khí (1–9; tầng 10–15 vượt mức) | 0 | Làng phàm nhân, tông môn nhỏ (Triệu Quốc) | Vào ký danh; tông môn bị thôn tính → chọn 1 trong 5 tông |
| Trúc Cơ (10–18) | 3–5 | Đằng gia, Vực Ngoại Chiến Trường, Hỏa Phần | **Chọn Thuận / Nghịch Tu**; cấm địa thử luyện |
| Kết Đan (19–27) | 9–10 | Tu Ma Hải, Cổ Thần Chi Địa | PK tự do đầu tiên; Lệnh truy sát trăm ngày; Cổ Thần luyện thể |
| Nguyên Anh (28–36) | 20–21 | Sở Quốc, trở về Triệu Quốc | Báo thù Đằng gia; **cảm ngộ Ý Cảnh** (truyện ch.259; cấp 1–3, chưa chọn nhánh); **bùa x2/x3 mở** |
| Hóa Thần (37–45) | 37–39 | Hóa Phàm, Vũ Chi Tiên Giới, Chu Tước Quốc | Hóa Phàm bắt buộc; **lần đầu gặp đại năng Bước 2** (kiếm tôn cướp Tiên Kiếm); **map VIP mở** |
| Anh Biến (46–54) | 61–64 | Chu Tước Tinh → Thiên Vận | **Tiên Lực** (chiêu đổi trắng/vàng); Thập Ức Hồn Phiên; Chu Tước Mộ |
| Vấn Đỉnh (55–63) | 97–101 | Yêu Linh Chi Địa (đột phá), Lôi Tiên Giới, La Thiên | Ý Cảnh viên mãn + Vấn Đỉnh chi tinh; Nhân Quả; Căn Cơ; **tường bản nguyên** |

**Lộ trình về sau (chỉ khung, Q12):** bản mở rộng 1 = Âm Hư – Dương Thực (quá độ, đổ tu vi đã tích ở bình cảnh); bản mở rộng 2 = Khuy Niết – Tịnh Niết – Toái Niết (bản nguyên từ ý cảnh, tinh vực La Thiên, chiến trường liên server, tên Giới Nội/Ngoại/Tiên Giới); kiếp Thiên Nhân Ngũ Suy dùng lại khung thiên kiếp. Chi tiết chừa chỗ: `claude/goc-buoc-2.md`.

## 5. Hệ trụ cột

Chi phí: XANH (rẻ, tái dùng) / VÀNG (vừa) / ĐỎ (đắt, rủi ro); số là ước lượng ngày công của ghế Dev, chưa qua QA.

| Hệ | Luật chính | Chống lạm dụng | Dev | Art | Q |
| --- | --- | --- | --- | --- | --- |
| Cảnh giới | 7 cảnh, 63 lv; Ngưng Khí tầng 10–15 vượt mức (danh hiệu); REALM_08+ chừa sẵn; cấp tối đa đọc từ cấu hình | Không viết cứng 63 (LT36) | XANH 2 | — | Q12 |
| Ý Cảnh | Cảm ngộ từ Nguyên Anh (cấp 1–3); **chọn nhánh và đột phá Hóa Thần cần Hóa Phàm** (chuỗi nhiều ngày, Q32); nhánh Sát Lục / Sinh Tử; chạm Nhân Quả cuối Vấn Đỉnh; đấu ý giảm chênh cảnh tối đa 30%; viên mãn = hạt bản nguyên | Trần chung "tổng lợi thế vượt cảnh"; không bán bằng tiền | VÀNG 4–5 | XANH | Q19 |
| Pháp bảo | Ô pháp bảo có từ Bước 1: 1 bản mệnh + 1–2 phụ; mẫu theo cây (Cấm Phiên, Hồn Phiên, Tiên Kiếm, Côn Cực Tiên…) | Không gacha pháp bảo | VÀNG 5 | VÀNG | Q27 |
| Nghịch / Thuận Tu | Chọn lúc Trúc Cơ (Đoạt Cơ = Nghịch); Nghịch: tu vi chậm hơn, thêm 1 đợt kiếp, mạnh hơn khi cùng đại cảnh; bộc phát Cực Cảnh hồng lôi | Hệ số chốt sau mô phỏng; đổi được 1 lần | VÀNG 3–4 | XANH | Q22 |
| Nhân Quả | Giết ngoài vùng tự do ghi nợ; nạn nhân 7 ngày báo thù + treo thưởng; Nghiệp làm kiếp khó hơn; mặt nạ danh tính giả | Thần Thức cao soi xuyên mặt nạ; rửa nghiệp bằng nhiệm vụ | VÀNG 5 | XANH | Q21 |
| Đoạt xá | **Giữ dạng PvE**: tàn hồn lão quái tấn công thần thức → thắng thì có Lão quái ký sinh (bạn đồng hành); có lão quái "bẫy" định chiếm thân | Không cho người chơi đoạt xá người chơi | VÀNG 5–6 | XANH–VÀNG | Q28 |
| Boss thiên mệnh bị treo thưởng | Nhân vật chính xuất hiện trong Lệnh truy sát trăm ngày (Tu Ma Hải); săn hoặc giúp ngầm; rời đi ở 10% máu | Thưởng theo đóng góp; không ai giết được | XANH–VÀNG 3 | VÀNG | Q25 |
| Đại năng giáng thế | Ra mắt ở Vũ Chi Tiên Giới (Hóa Thần); sau đó 2 lần/tuần Bước 2, 1 lần/tháng Bước 3; 5 pha (điềm báo → giáng thế → giảng đạo → khảo nghiệm → đạo ngân) | Tu vi tính vào trần ngày; thưởng chính là Đạo Chủng; câu Vấn Đạo chống treo | VÀNG 6–8 | VÀNG | Q28 |
| Chiến trường + đua Top | Vực Ngoại Chiến Trường mở ở quốc cấp 4, bản 1 server (5 tông là 5 phe); bảng xếp hạng cá nhân/gia tộc/tông | Liên server để Bước 2 | VÀNG 5 | VÀNG | Q24 |
| Quốc cấp | Server khởi đầu 3; Hóa Thần đầu tiên → 4; Anh Biến đầu tiên → 5; bảng tới 9 | — | XANH 2–3 | XANH | Q26 |
| Căn Cơ Vấn Đỉnh | Tổng hợp ý cảnh, ngũ hành, thần thức, sao Cổ Thần, tâm cảnh; đan đẩy tu vi bị trừ; bùa kinh nghiệm không trừ | Hiện "dày/mỏng", luôn có đường bù | XANH 2 | XANH | Q12, Q28 |

## 6. Xã hội, kinh tế, nạp

- **Xã hội:** tông môn 5 hệ (Q30: Kim mạnh boss, Hỏa dọn quái nhanh nhất), gia tộc, sư đồ (nhận đệ tử như Thập Tam), đạo lữ dạng khế ước thực dụng (không hậu cung), chiến gia tộc cấm chế bao thành.
- **Kinh tế:** chợ người chơi; tài nguyên giao dịch được; tiền tầng: linh thạch → Tiên Ngọc (khan hiếm từ Hóa Thần) → tiền Bước 2 (chừa). Chỗ tiêu hao: cường hóa, luyện đan, luyện khí, cấm chế, luyện hồn; thuế chợ.
- **Nạp (Q14, khách hàng chốt):** Linh Ngọc mua bùa x2 (2 giờ/lá) / x3 (1 giờ/lá) dùng từ Nguyên Anh; vé bảo hiểm cường hóa; vé map VIP từ Hóa Thần (đồ hiếm rất thấp, chủ yếu tài nguyên giao dịch được); thời trang, tiện ích. Không gacha pháp bảo.

**Đo tác động bùa lên mốc server-first Hóa Thần** (ước tính theo mô hình giờ quy đổi của GDD file 00 §5.6 và ngày đạt cảnh giới ở file 48; bùa nhân phần tu vi từ chơi chủ động/treo máy; chưa chạy bằng bộ mô phỏng đầy đủ):

| Kiểu người chơi | Dùng bùa | Hệ số tu vi | Nguyên Anh → Hóa Thần | Tới Hóa Thần sớm hơn |
| --- | --- | --- | --- | --- |
| Chuẩn (3h chơi + 9h treo) | 1 x3 + 1 x2/ngày | ×1,37 | 17,5 → 12,8 ngày | ~5 ngày |
| Chuẩn | x3 suốt giờ chơi và treo | ×2,56 | 17,5 → 6,8 ngày | ~11 ngày |
| Cày (6h + 14h) | 1 x3 + 1 x2/ngày | ×1,26 | 11,0 → 8,8 ngày | ~2 ngày |
| Cày | x3 suốt ngày | ×2,85 | 11,0 → 3,9 ngày | ~7 ngày |

→ Người cày có nạp nhiều sẽ tới Hóa Thần đầu tiên sớm hơn khoảng 1 tuần (ngày ~17 thay vì ~24). Theo Q14 và chỉ đạo 00:17, studio **không đặt rào**; chặn tự nhiên duy nhất là **Hóa Phàm + Ý Cảnh bắt buộc** để vào Hóa Thần (không mua được). Mô phỏng đầy đủ sẽ đo lại khi dev chạy (phiên v11).

## 7. Hình ảnh và VFX

- Giữ: pixel 2D, paperdoll ghép lớp (v10.2 phiên 1), 9 lớp ngoại hình, 82 lớp áo theo cảnh giới.
- Màu năng lượng theo tầng (sửa 12/12 theo Q51): **linh lực** (màu hệ) → **Tiên Lực** (lõi trắng + viền vàng nhạt **phủ lên màu hệ**, từ Anh Biến) → **bản nguyên** (chừa: lõi đen hư không + viền màu nhánh ý cảnh). Bảng màu từng nhóm thần thông: sổ Q51; tư liệu anime: `nguon/gemini-G4-vfx-anime.md`.
- Khoảnh khắc VFX ưu tiên (cây v1.0): hồng lôi Cực Cảnh; chiêu đổi màu khi lên Anh Biến; Thập Ức Hồn Phiên mở biển hồn; cấm chế phủ kín bầu trời; sao Cổ Thần giữa trán; biển sét Lôi Tiên Giới; đại năng hạ thế + trời đổi màu.
- Âm thanh: hoãn tới test nghe (Q04).

## 8. Bảng áp vào GDD v10.1 – giữ / đổi / thêm

Nguyên tắc: **không viết lại thứ đang dùng được nếu không có lý do đo được.**

| File / bảng | Giữ | Đổi | Thêm | Lý do |
| --- | --- | --- | --- | --- |
| 00, 21, 25 (tổng quan, kỹ thuật, cấu hình) | C#, 18+, số 64 bit | Kiến trúc tách dịch vụ (Q17) | `max_level`, `bo_ten` trong cấu hình | Q12, Q17 |
| 02 cảnh giới | 7 cảnh, ngày dự kiến, thiên kiếp 6 đợt | — | Ngưng Khí tầng 10–15 vượt mức; REALM_08–13 cờ đóng; bình cảnh tích tu vi | Cây nhánh 1; Q12 |
| 03 phái kỹ năng | 5 phái, bộ chiêu | — | Trường `nang_luong` mỗi chiêu (LT37); nhánh Nghịch Tu + Cực Cảnh | Q22, Q12 |
| 37 hệ đạo | 5 hệ, Phân Thân | **Ý Cảnh +2%/cấp → nhánh + đấu ý + hạt bản nguyên** | Cột `buoc` ở `dao_cap` | Sai bản chất truyện (phần 1 mục 2.3) |
| 04 vật phẩm | 10 ô, 8 bậc, cường hóa +16, tọa kỵ, thời trang | **Ô pháp bảo từ GĐ2 → Bước 1** | Bậc 8+ chừa; set Cổ Thần Bì Giáp; thú theo cây | Q27 |
| 05, 23 tiền tệ, nạp | Linh Ngọc, cửa hàng có giới hạn | Bùa x2/x3, vé map VIP theo Q14 | Mốc cảnh giới cho đồ nạp | Q14 |
| 06, 12 map, thế giới | Bãi quái theo cảnh giới, 5 tông | **Thế giới 3 vùng** | Trường `tang_the_gioi`; map VIP; bí cảnh theo cây | Q20 |
| 07, 10 nhiệm vụ, cốt truyện | Khung nhiệm vụ | Sợi chính = đi sau nhân vật chính | Chuỗi Đằng gia, Lệnh truy sát, Hóa Phàm, Lão quái | Q06 |
| 08 hoạt động | Nhịp ngày, boss giờ | — | Đại năng giáng thế, Sương linh | Q28 |
| 09 gia tộc PK | Gia tộc, chiến gia tộc | **Quốc cấp khởi đầu 3**; vùng PK 3 loại | Sổ Nhân Quả, cấm chế bao thành, Vực Ngoại Chiến Trường | Q21, Q24, Q26 |
| 13 asset, 40 thời trang | Paperdoll, 82 lớp | — | **Chữ trên art là lớp riêng**; mã lớp chừa cho Âm Hư+ | Q07 |
| 22, 43 VFX | Phối hợp chiêu | — | Màu Tiên Lực, hồng lôi, tiên thuật, đại năng | Mục 7 |
| data mới | — | — | **`ten_rieng.csv`** (`ma, loai, ten_b, ten_a, goc_truyen, rui_ro, dung_o`) + cờ `bo_ten = B|A`; mọi chữ hiển thị dùng mã | Q07 |
| tools/validate_data.py | LT1–LT33 | — | LT34 trần vượt cảnh / Nghịch Tu; LT35 không viết cứng tên riêng; LT36 không viết cứng lv 63; LT37 chiêu có `nang_luong` | Mục 5 |
| Toàn bộ | — | **"Nghịch Thiên" → "Tán Tu"** ở 16 file (đợt xuất v11) | — | Q11 |

## 9. Bảng tên B/A quan trọng

Bộ B = lái nhẹ, chỉ test kín. **Bộ A = tự đặt**, dùng từ thứ công khai đầu tiên (clip, cẩm nang công khai, trang cửa hàng, cộng đồng). Cột A để trống tới lúc đó (Q07, Q29).

| Mã | Gốc truyện | Bộ B | Rủi ro |
| --- | --- | --- | --- |
| NV_CHINH | Vương Lâm | Vương Ma Tử | CAO |
| NV_LAO_QUAI_1 | Tư Đồ Nam | Tư Khấu Nam | CAO |
| NV_THE_TU | Lý Mộ Uyển | Lý Mộ Vân | VỪA |
| NV_DANG_TO | Đằng Hóa Nguyên | Đằng Hóa Viễn | VỪA |
| NV_THAC_SAM | Thác Sâm | (đặt ở phiên dev) | CAO |
| NV_THIEN_VAN_TU | Thiên Vận Tử | (đặt ở phiên dev) | VỪA |
| NV_THAM_LANG | Tham Lang | (đặt ở phiên dev) | VỪA |
| TM_KHOI_DAU | Hằng Nhạc Phái | Hằng Sơn Phái | VỪA |
| QG_KHOI_DAU | Triệu Quốc | Vân Châu Quốc | VỪA |
| QG_CAP6 | Chu Tước Quốc / Tinh | Xích Tước Quốc / Tinh | VỪA |
| VP_HAT_CHAU | Thiên Nghịch Châu | Hắc Châu (không cho người chơi sở hữu) | CAO |
| VP_HON_PHIEN | Thập Ức Tôn Hồn Phiên | (đặt ở phiên dev) | CAO – game bản quyền đã dùng |
| VP_CON_CUC | Côn Cực Tiên | (đặt ở phiên dev) | CAO – game bản quyền đã dùng |

## 10. Rủi ro lớn nhất

1. **IP:** game Tiên Nghịch bản quyền đang phát hành ở VN; game bám sát truyện + tên lái nhẹ dễ bị nhận ra. Bộ A tự đặt trước mọi thứ công khai; hỏi luật sư trước khi công khai (không phải ý kiến pháp lý).
2. **Phạm vi so với 1 dev + 1 art:** tổng ước lượng các hệ mới ở mục 5 khoảng **50–60 ngày công dev** chưa kể nội dung map/boss. Khách hàng đã cho cân đối Dev/Art làm sau (Q08). Studio sẽ xếp thứ tự trong phiên đề xuất v11, ưu tiên: gốc kỹ thuật (LT36/37, `ten_rieng`, REALM_08+) → Ý Cảnh + pháp bảo → nhân quả + quốc cấp → đại năng → chiến trường.

## 11. Studio đã chốt – khách hàng phản đối nếu thấy sai

| Mã | Studio chốt | Căn cứ |
| --- | --- | --- |
| Q17 | 1 server nhiều kênh, C# tách dịch vụ | Bước 2 cần liên server |
| Q18 | Viết mới 100%, NSO chỉ tham khảo | Vụ khởi tố game nhái NSO (phần 2) |
| Q19 | Ý Cảnh nhánh → bản nguyên | Truyện ch.264, 670, 724 |
| Q20 | Thế giới 3 vùng | Cây mục 8.5 |
| Q21 | PK 3 loại vùng + Sổ Nhân Quả | Server 18+, chủ đề nhân quả |
| Q22 | Nghịch / Thuận Tu lúc Trúc Cơ | Đoạt Cơ ch.72–85 |
| Q23 | ≈ 6 tháng tới Vấn Đỉnh viên mãn | GDD file 02 |
| Q24 | Vực Ngoại Chiến Trường ở Bước 1 | ch.106 |
| Q25 | Boss nhân vật chính không chết | Đúng truyện |
| Q26 | Quốc cấp 3 → 5 | Triệu Quốc cấp 3 |
| Q27 | Pháp bảo từ Bước 1, chừa bậc 8+ | Cây; Q12 |
| Q28 | Đại năng, Lão quái, Căn Cơ, Sương linh, Điêu khắc, Hóa Phàm | Cây; goc-buoc-2 |
| Q29 | Phụ đề "Tán Tu: Bên Lề Thiên Đạo" (kiểm trùng trước khi công khai) | Mục 1 |
| Q30 | Kim mạnh boss, Hỏa dọn quái | GDD file 42 |

## Hai rủi ro (của tài liệu này)

1. Số ngày công và hệ số bùa là **ước tính**, chưa qua bộ mô phỏng đầy đủ; phiên v11 phải đo lại.
2. Phụ đề và tên bộ B chưa kiểm trùng nhãn hiệu.

## Ba hướng (studio tự làm)

1. Báo cáo 12:00: đóng gói sổ quyết định + cây v1.0 + concept 3 phần cho đánh giá ngoài.
2. Phiên v11-1: gốc kỹ thuật (LT34–37, `ten_rieng.csv`, REALM_08+, `nang_luong`, `tang_the_gioi`).
3. Phiên v11-2: Ý Cảnh nhánh + pháp bảo Bước 1 + mô phỏng Nghịch Tu và bùa.
