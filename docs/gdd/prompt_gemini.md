# Prompt nhờ Gemini tóm tắt truyện (cho studio Nghịch Thiên)

Dán từng prompt vào Gemini, mỗi truyện một lượt. Kết quả lưu thành file (.md hoặc .txt) rồi gửi lại vào cuộc trò chuyện với Claude.

## Prompt 1 – Tiên Nghịch, Bước 1 (quan trọng nhất)

```
Bạn là biên tập viên hiểu rất kỹ truyện Tiên Nghịch (仙逆, Nhĩ Căn). Tôi đang làm game online 2D top-down lấy cảm hứng từ truyện, chỉ làm tới hết Bước 1 (Ngưng Khí → Vấn Đỉnh), người chơi là nhân vật phụ.

Hãy liệt kê TOÀN BỘ cốt truyện từ chương 1 đến lúc Vương Lâm rời Bước 1 (đột phá sang Bước 2), chia theo từng arc theo thứ tự thời gian. Dùng tên Hán Việt phổ biến trong bản dịch/convert tiếng Việt.

Với MỖI arc, cho một bảng gồm:
1. Tên arc, khoảng chương (ước lượng được thì ghi "~")
2. Cảnh giới Vương Lâm đầu và cuối arc
3. Địa điểm (quốc gia, tông môn, bí cảnh, di tích, tàn tích tiên giới, mộ…)
4. Thế lực và nhân vật chính trong arc (bạn, thù, thầy)
5. Kẻ thù / trận đánh lớn (ai, cảnh giới, kết quả)
6. Pháp bảo xuất hiện: tên, tác dụng, có được thế nào, hình dạng
7. Thần thông / tiên thuật / cấm chế dùng trong arc: tên, hiệu ứng, trông ra sao khi thi triển
8. Cơ duyên (truyền thừa, đan dược, linh vật, hồn…)
9. 1–3 khoảnh khắc người đọc nhớ nhất
10. Gợi ý: tình tiết này có thể thành tính năng game gì (1 dòng)

Sau các arc, thêm 5 danh sách tổng:
A. Tất cả pháp bảo của Vương Lâm ở Bước 1 (tên, arc có được, tác dụng, có nâng cấp không)
B. Tất cả thần thông, tiên thuật, cấm chế của Vương Lâm ở Bước 1
C. Tất cả bí cảnh, di tích, tàn tích tiên giới, mộ cổ ở Bước 1 (ai vào được, cảnh giới, nguy hiểm gì, lấy được gì)
D. Các chủng tộc / tộc đặc biệt (Cổ Thần, Tiên Di Tộc…): đặc điểm, sức mạnh, hình dạng
E. Hệ thống thứ bậc thế giới (tu chân quốc cấp 1–9, tinh cầu, liên minh, nội/ngoại giới…)

Quy tắc:
- Không bịa. Chỗ nào không chắc thì ghi (không chắc) ngay cạnh.
- Ghi số chương khi biết.
- Viết tiếng Việt, dạng bảng markdown.
- Nếu dài quá, chia làm nhiều phần, tôi sẽ gõ "tiếp".
```

## Prompt 2 – Truyện khác (làm lần lượt: Phàm Nhân Tu Tiên, Mục Thần Ký, Vạn Cổ Chí Tôn)

```
Bạn hiểu rất kỹ truyện [TÊN TRUYỆN]. Tôi làm game online 2D top-down tu tiên (người chơi là nhân vật phụ), cốt lõi lấy từ Tiên Nghịch, muốn mượn thêm ý từ truyện này.

Hãy cho tôi:
1. Khung cảnh giới của truyện (giai đoạn đầu tương đương tới Nguyên Anh/Hóa Thần)
2. 10–15 thứ nổi bật nhất người đọc nhớ: pháp bảo, công pháp, thần thông, bí cảnh, sự kiện, quan hệ (ví dụ trong Phàm Nhân Tu Tiên: tiểu bình xanh, luyện đan, phường thị, Huyết Sắc Cấm Địa…)
   Mỗi thứ: tên, xuất hiện ở đâu (arc/chương), vì sao người đọc thích, có thể thành cơ chế game gì
3. Điểm khác biệt chính so với Tiên Nghịch (giọng truyện, cách nhân vật mạnh lên)
4. Những thứ KHÔNG nên mượn vì lệch tông với Tiên Nghịch

Không bịa; chỗ không chắc ghi (không chắc). Tiếng Việt, bảng markdown.
```

## Prompt 3 (tùy chọn) – Gemini soát lại tài liệu của Claude

```
Đây là tài liệu phân tích Tiên Nghịch để làm game của studio tôi (dán nội dung file concept-phan-1-tien-nghich.md). Hãy chỉ ra: (1) chỗ sai so với truyện, (2) chỗ hiểu sai bản chất, (3) yếu tố truyện quan trọng bị bỏ sót, xếp theo mức quan trọng. Ghi chương làm bằng chứng nếu biết.
```

## Prompt 4 – Tiên Nghịch: nhân vật, boss, cơ duyên (cho thiết kế NPC/boss)

```
Vẫn truyện Tiên Nghịch, chỉ trong Bước 1 (tới khi Vương Lâm rời Vấn Đỉnh). Liệt kê TẤT CẢ nhân vật có tên mà Vương Lâm gặp, đánh, kết giao hoặc bị truy sát (kể cả phụ như Tham Lang, Đoan Mộc Cực, Hồng Điệp, Càn Phong, Liễu Mi, Chu Dật, Độn Thiên, Thanh Thủy, Thiên Vận Tử, Mạc Lệ Hải…).

Mỗi người một dòng bảng:
1. Tên, thuộc thế lực nào, tộc
2. Cảnh giới khi gặp
3. Xuất hiện ở arc/địa điểm nào, khoảng chương (ghi kèm tên chương nếu nhớ)
4. Quan hệ với Vương Lâm (thù/bạn/thầy/đệ tử/trung lập) và kết cục
5. Pháp bảo, thần thông, cơ duyên người đó có
6. Một cảnh đáng nhớ nhất của người đó
7. Hợp làm gì trong game: boss / NPC giao nhiệm vụ / đồng minh / thương nhân

Sau bảng, xác nhận giúp 5 điểm, mỗi điểm ghi chương làm bằng chứng:
a) Vương Lâm đoạt xá Mã Lương xảy ra trước hay sau khi dùng Đoạt Cơ để Trúc Cơ và trước hay sau khi tự bạo?
b) Tư Đồ Nam có thân thể mới lúc nào?
c) "Lôi Oa" có thật trong truyện không, hay là Ngân Giác Lôi Thú / Thái Cổ Lôi Long?
d) Lý Mộ Uyển mất ở chương khoảng bao nhiêu, lúc Vương Lâm cảnh giới gì?
e) Âm Hư và Dương Thực thuộc Bước 1 hay Bước 2?

Không bịa; không chắc ghi (không chắc). Tiếng Việt, bảng markdown.
```

## Prompt 5 – Game Tiên Nghịch chính thức (thị trường)

```
Có game chính thức chuyển thể từ truyện Tiên Nghịch (仙逆, bản mobile/H5, có thẻ "Cổ Thần Vương Lâm", pháp bảo Côn Cực Tiên, Xạ Thần Xa…). Hãy tìm và tổng hợp:
1. Tên game, nhà phát hành, nền tảng, ngày ra mắt, có phát hành ở Việt Nam không
2. Thể loại và vòng chơi chính (thẻ bài, idle, MMO…)
3. Hệ thống lấy từ truyện: cảnh giới, pháp bảo, cấm chế, cổ thần, hồn phiên…
4. Cách thu tiền (gacha, VIP, gói…)
5. Người chơi khen gì, chê gì (trích nguồn đánh giá: TapTap, App Store, diễn đàn)
6. Các game tu tiên khác đang chuyển thể từ truyện (Phàm Nhân Tu Tiên, Già Thiên…) và điểm mạnh/yếu từng game

Có link nguồn cho mọi dữ kiện. Không chắc ghi (không chắc). Tiếng Việt.
```
