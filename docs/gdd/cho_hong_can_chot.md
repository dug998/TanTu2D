# Chỗ hổng cần khách hàng chốt – để Bước 1 đủ cứng lên Bước 2 mà không đập đi xây lại

> Studio · 11/12/2026 23:55 · theo yêu cầu khách hàng 23:43.
> **Cập nhật 12/12 00:35 (Q31):** khách hàng yêu cầu studio tự nhận định và tự chốt. Mọi mục dưới đây (trừ mục 3 khách hàng đã chốt) đã thành **quyết định của studio**, ghi ở `claude/so-quyet-dinh.md` Q17–Q30. Khách hàng chỉ cần nhắn khi phản đối.
> (Cũ) Cách trả lời: ghi **số + "đồng ý"** hoặc **số + ý của anh**. Mục nào anh không trả lời trước báo cáo 12/12 12:00, studio làm theo **mặc định** ghi bên cạnh và ghi rõ trong báo cáo.
> ★ = ảnh hưởng nặng nhất tới chuyện "đập đi xây lại" nếu chốt sai.

## A. Khách hàng chốt (chỉ khách hàng quyết được)

| # | Chỗ hổng | Vì sao phải chốt bây giờ | Mặc định studio đề xuất |
| --- | --- | --- | --- |
| 1 ★ | **Kiến trúc máy chủ** | Bước 2 có chiến trường liên server, tinh vực. Làm 1 server cứng bây giờ thì sau phải viết lại | 1 server nhiều kênh như NSO, **nhưng code C# tách sẵn** dịch vụ tài khoản / thế giới / chiến trường để sau ghép liên server |
| 2 ★ | **Base NSO** | Dùng code NSO không có giấy phép thì lúc phát hành phải gỡ ra, coi như xây lại | **Viết mới 100%**, NSO chỉ tham khảo cảm giác chơi; không chờ giấy phép |
| 3 ★ | **Lập trường nạp** | — | ✅ **Khách hàng chốt (00:00–00:17):** Linh Ngọc mua bùa x2 (2 giờ/lá) / x3 (1 giờ/lá) dùng từ Nguyên Anh; vé bảo hiểm cường hóa; vé map VIP từ Hóa Thần, đồ hiếm tỉ lệ rất thấp, chủ yếu tài nguyên **được giao dịch**. Không thêm rào "công bằng". Bản cuối ở mục C.1–C.2 (mục C là phân tích ban đầu, đã thay) |
| 4 ★ | **Ý Cảnh đổi thành nhánh** (Sát Lục / Sinh Tử, chạm Nhân Quả) làm hạt giống bản nguyên Bước 2 | Đây là gốc của Bước 2; giữ kiểu +2%/cấp thì sau phải làm lại | Đồng ý đổi |
| 5 ★ | **Thế giới 3 vùng theo truyện**: Triệu Quốc–Tu Ma Hải → Chu Tước Tinh → Thiên Vận/La Thiên | Bản đồ GDD hiện là Vân Châu Quốc + 5 tông ngũ hành; Bước 2 cần tầng tinh vực | Giữ 5 tông ngũ hành làm tông của người chơi ở vùng 1; thêm vùng 2–3; mọi map có trường tầng thế giới |
| 6 | **Mức khắc nghiệt PK và cái chết** | Ảnh hưởng kinh tế, Sổ Nhân Quả, server 18+ | 3 loại vùng: an toàn (thành) / PK có điều kiện / PK tự do (Tu Ma Hải, cấm địa). Chết ở vùng tự do rơi một phần túi đồ, không rơi đồ đang mặc. Map Hoàng Tuyền chỉ từ Vấn Đỉnh |
| 7 | **Nghịch Tu / Thuận Tu** chọn lúc Trúc Cơ (Đoạt Cơ) | Cân bằng PvP lâu dài | Đồng ý, phải qua mô phỏng trước khi chốt số |
| 8 | **Tốc độ tới Vấn Đỉnh viên mãn** | Nội dung Bước 1 phải đủ dài để kịp làm Bước 2 | Giữ khoảng 6 tháng như GDD (3+7+14+21+30+45+60 ngày) |
| 9 | **Chiến trường 3 Giới** | Mâu thuẫn với "dừng ở Vấn Đỉnh" | Bước 1 làm Vực Ngoại Chiến Trường; tên Giới Nội/Ngoại/Tiên Giới để Bước 2 |
| 10 | **Nhân vật chính làm boss: không chết** (rời đi ở 10% máu) | Giữ đúng truyện | Đồng ý |
| 11 | **Phụ đề tên "Tán Tu"** và thời điểm chuyển bộ tên A | "Tán tu" là từ chung, khó bảo hộ; có game Tiên Nghịch chính thức ở VN | Đặt phụ đề trước bất kỳ thứ gì công khai; bộ A dùng từ lúc có clip/trang công khai đầu tiên |
| 12 | **Chia vai 5 phái + bộ chiêu v2** (câu hỏi cũ) | Ảnh hưởng VFX và cân bằng | Theo đề xuất cũ: Kim mạnh boss, Hỏa dọn quái nhanh, các phái khác giữ vai đã ghi |

## B. Studio tự sửa (không cần khách hàng)

GDD v10.1 viết **trước** khi có concept, nên lệch ở các chỗ sau. Studio tự làm trong các phiên tới:

1. Cảnh giới: Ngưng Khí tầng 10–15 "vượt mức"; REALM_08+ để trống; cấp tối đa đọc từ cấu hình (LT36).
2. Chiêu có trường năng lượng linh lực / tiên lực / bản nguyên (LT37); Anh Biến đổi màu chiêu.
3. Quốc cấp khởi đầu 3, Hóa Thần đầu tiên → 4, Anh Biến đầu tiên → 5; bảng tới cấp 9.
4. Nội dung từ cây: bí cảnh theo cảnh giới, NPC/boss 40+ nhân vật, pháp bảo, tiên thuật.
5. Sổ Nhân Quả, Lão quái ký sinh, Đại năng giáng thế, Căn Cơ Vấn Đỉnh, bình cảnh tích tu vi.
6. Tiền tầng: linh thạch (Bước 1) → tiên ngọc (khan hiếm từ Hóa Thần) → tiền Bước 2.
7. Đổi tên toàn bộ tài liệu sang "Tán Tu"; tách tên riêng ra `ten_rieng.csv`.
8. Kiểm lại toàn bộ bằng validator, kiểm chéo, mô phỏng; QA đo trước khi trình.

## C. Phân tích ban đầu (12/12 00:00) – **đã thay bằng C.1, C.2**; dòng "đồ khóa" cho tài nguyên thường không còn áp dụng

| Món | GDD v10.1 | Rủi ro | Rào studio đề xuất |
| --- | --- | --- | --- |
| Bùa x2/x3 kinh nghiệm | Có Đại Tụ Khí Đan 20 LN, 5/ngày (file 05 §3.5) | Người nạp lên cảnh giới trước → chiếm luôn các mốc "người đầu tiên đột phá" (quốc cấp) | Chỉ nhân tu vi từ quái/nhiệm vụ, không nhân giảng đạo/ý cảnh. x2 bán thường, **x3 chỉ có ở sự kiện**, giới hạn giờ hiệu lực/ngày. Từ Hóa Thần trở lên vẫn khóa bằng Hóa Phàm + Ý Cảnh nên tiền không mua được gốc |
| Vé bảo hiểm cường hóa | Có Bùa Bảo Hộ cao cấp 120 LN, 2/ngày | Thấp (NSO cũng có) | Giữ giới hạn ngày; không áp cho cấp cao nhất |
| Vé nơi tu luyện rơi đồ giá trị hơn | **Chưa có** | **Cao nhất:** đồ từ map trả tiền đổ vào chợ → người nạp "in tiền", lạm phát; đúng điều người chơi chê game Tiên Nghịch chính thức | Đồ rơi = **đồ khóa**, không bán chợ; nguyên liệu có trần/ngày; có lối vào miễn phí chậm hơn (cống hiến tông môn, điểm danh); không có trang bị chỉ số chính |
| Căn Cơ Vấn Đỉnh | — | Bùa kinh nghiệm có bị trừ căn cơ không? | **Không trừ** (chỉ đan dược đẩy tu vi bị trừ) → người nạp không bị phạt, nhưng cũng không mua được gốc |

### C.1 Khách hàng chốt thêm (12/12 00:10)

- **Bùa x2:** mỗi lá hiệu lực **2 giờ**. **Bùa x3:** mỗi lá hiệu lực **1 giờ**.
- **Vé map tu luyện:** tỉ lệ đồ hiếm **rất thấp**; chủ yếu cho **nhiều tài nguyên hơn map miễn phí**, và tài nguyên **được giao dịch** để tạo trao đổi giữa người nạp và người không nạp (mô hình phổ biến ở game online kiểu VLTK/NSO).
- → Studio **bỏ rào "đồ khóa"** ở mục C cho tài nguyên thường; giữ các rào phụ không trái ý khách hàng (mặc định, chỉnh được sau mô phỏng):
  1. x2 và x3 **không cộng dồn** (dùng x3 thì x2 tạm dừng, hết x3 chạy tiếp).
  2. Đồ hiếm từ map vé (nếu rơi) vẫn là **đồ khóa**; chỉ tài nguyên thường được bán.
  3. Chợ có **thuế giao dịch** và tài nguyên có **chỗ tiêu hao** (cường hóa, luyện đan, luyện khí) để giá không sập.
  4. Mô phỏng kinh tế đo: người dùng vé đổ bao nhiêu tài nguyên/ngày vào chợ, giá tài nguyên sau 30 ngày, người không nạp kiếm được bao nhiêu linh thạch nhờ bán công/mua rẻ.

### C.2 Khách hàng chốt thêm (12/12 00:15) – mốc cảnh giới cho đồ nạp

- **Bùa x2 / x3:** chỉ dùng từ **Nguyên Anh** trở lên (ví dụ khách hàng đưa ra; studio dùng làm mặc định).
- **Map VIP (vé):** chỉ vào từ **Hóa Thần** trở lên – giai đoạn đã là cường giả, luyện ở ngoài chậm, tài nguyên khan hiếm.
- Nguyên tắc chung (như các game khác): **mỗi mốc cảnh giới mở thêm vài bản đồ / đồ dùng mới**.
- Hệ quả tốt: Ngưng Khí → Kết Đan không có tăng tốc trả tiền → khởi đầu công bằng, người mới không bị bỏ xa.
- Studio đề xuất chia map VIP theo cây cốt truyện (mặc định, đặt tên bộ B sau):
  | Cảnh giới | Map VIP gợi ý (lấy không khí từ cây) |
  | --- | --- |
  | Hóa Thần | Vùng rìa mảnh Tiên Giới (tiên khí, tiên ngọc vụn) |
  | Anh Biến | Tầng nông Tiên Di Chi Địa / vùng Cổ Yêu |
  | Vấn Đỉnh | Rìa Lôi chi Tiên Giới (sét đánh định kỳ) |
- Cần đo khi mô phỏng: bùa dùng ở Nguyên Anh giúp người nạp tới **Hóa Thần đầu tiên** (mốc quốc cấp 4) sớm hơn bao nhiêu ngày.
