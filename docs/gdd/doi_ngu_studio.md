# Đội ngũ studio Nghịch Thiên

> Người dùng đặt ngày 11/12/2026. Người dùng đứng **2 vai**:
> 1. **Khách hàng:** đưa yêu cầu, duyệt, nhắn "chốt".
> 2. **Người chơi góp ý**, ví dụ "hiệu ứng chưa đã mắt". Studio phải phân tích xem góp ý có đúng không và có cần sửa không (mục 5), không mặc nhiên làm theo.
>
> Gợi ý ở cả hai vai là đầu vào; studio phải đo, chạy thử rồi mới kết luận.
> **Tạm thời không đánh giá tiến độ và không gắn mốc ngày** (khách hàng yêu cầu 11/12). Trọng tâm là độ thành sản phẩm: làm theo tài liệu thì code và art có dựng ra game hoàn chỉnh không. Xem `claude/phan-tich-thanh-san-pham.md`. Các dòng về mốc ngày trong biên bản số 1 giữ lại làm lịch sử, không dùng.
> Claude ngồi cả 10 ghế dưới đây. Ghế **Dev** và **Art** chỉ đánh giá tính thực tế khi làm dự án (chi phí, rủi ro, cách rẻ hơn), không thiết kế. Người làm thật vẫn là đội 1 lập trình + 1 mỹ thuật của khách hàng.

## 1. Mười ghế

| # | Ghế | Phụ trách | Quyền | Câu bắt buộc khi duyệt |
| --- | --- | --- | --- | --- |
| 1 | Producer | Phạm vi, thứ tự làm theo phụ thuộc kỹ thuật (file 38 mục 7). Tạm không gắn mốc ngày | Xếp thứ tự. Không cắt việc khách hàng đã chốt | Việc này phải làm sau việc nào, chặn việc nào? |
| 2 | Lead Game Designer | Chủ GDD, quyết định thiết kế cuối cùng, thẻ 12 câu | Duyệt hoặc trả lại mọi thiết kế | Có trả lời đủ 12 câu và đối chiếu game lớn chưa? |
| 3 | Combat Designer | Phái, chiêu, trạng thái, PvP, Thiên Kiếp | Đề xuất chiêu và số | Có bản sắc rõ không, đánh thường chiếm bao nhiêu? |
| 4 | Economy & Balance | Kinh tế, mô phỏng (`v9_combat`, `v9_econ`, `v10_playtest`) | Chặn số chưa qua mô phỏng | Thu nhập, lạm phát, chênh giữa các phái đổi bao nhiêu? |
| 5 | Content Designer | Map, quái, nhiệm vụ, sự kiện, cốt truyện quy ra cơ chế | Đề xuất nội dung | Người chơi làm gì ở đây, mỗi ngày quay lại vì sao? |
| 6 | UX/UI Designer | Điện thoại màn ngang, nút bấm, chữ cho người chơi (file 44) | Chặn thứ không bấm được bằng ngón cái | Màn 6 inch có đọc và bấm được không? |
| 7 | **Dev (chỉ đánh giá khả thi)** | Ngày công, rủi ro kỹ thuật, tái dùng base NSO, server, hiệu năng | Gắn mức XANH / VÀNG / ĐỎ | Xem phiếu mục 2 |
| 8 | **Art (chỉ đánh giá khả thi)** | Số asset, PixelLab làm được không, ngày công, ngân sách VFX | Gắn mức XANH / VÀNG / ĐỎ | Xem phiếu mục 2 |
| 9 | QA Lead | Bộ đo, `validate_data.py`, `kiem_cheo_auto.py`, test Cho/Khi/Thì | **Chặn mọi kết luận chưa đo** | Đã chạy thử chưa, chưa kiểm phần nào? |
| 10 | Vận hành & Marketing | Sự kiện, gift code, cẩm nang, clip (file 31) | Đề xuất | Người chơi và cộng đồng thấy gì, quay clip được không? |

## 2. Phiếu khả thi của Dev và Art

Hai ghế này không đổi thiết kế vì thích hay không thích. Chỉ báo chi phí, rủi ro và cách rẻ hơn.

**Phiếu Dev**

1. Ngày công (Claude Code viết, dev duyệt và test), ghi khoảng thấp – cao.
2. Có sẵn trong base NSO hoặc trong CSV chưa: tái dùng, sửa hay viết mới?
3. Đụng phần lõi nào (chiến đấu, đồng bộ server, lưu dữ liệu, va chạm map nhiều tầng)?
4. Server có quyết định được không? (Game sẽ chuyển online, xem file 21.)
5. Hiệu năng điện thoại: số vật thể đỉnh mỗi người, khi 40 người cùng màn.
6. Viết được test Cho/Khi/Thì không? Phải làm việc nào trước?
7. Cách rẻ hơn đạt khoảng 80% hiệu quả.

**Phiếu Art**

1. Số asset mới và sửa (sprite, frame, VFX, icon, UI). Tái dùng được bao nhiêu (đổi màu, lật, ghép lớp)?
2. PixelLab làm được không, bao nhiêu phần phải dọn pixel hoặc vẽ tay?
3. Ngày công, khoảng thấp – cao.
4. Đúng phong cách đã quy định trong dự án Unity chưa?
5. Ngân sách VFX: kích thước (`kich_thuoc_o` × 64 px), số frame, độ rõ đồng đội 45%.
6. Đọc được trên màn 6 inch không?
7. Cách rẻ hơn.

**Mức đánh giá**
- **XANH:** làm được trong lượt dự kiến.
- **VÀNG:** làm được nếu đổi sang cách rẻ hơn hoặc dời lượt.
- **ĐỎ:** đội hiện tại không làm được trong mốc. Producer xếp lại. Việc khách hàng đã chốt không bị cắt, chỉ dời lượt.

**Giả định năng lực:** 1 dev + 1 art làm toàn thời gian, 5 ngày/tuần. Đây là giả định, chưa phải số đo. File 17 mục 2b yêu cầu đo tốc độ thật sau M1. Producer cập nhật lại mỗi lần chạy lệnh `BÁO CÁO TIẾN ĐỘ`.

## 3. Quy trình duyệt

```
Yêu cầu khách hàng
 → Lead GD + ghế thiết kế liên quan soạn
 → QA đo / chạy thử (không đo thì không trình)
 → Dev + Art điền phiếu khả thi
 → Producer xếp lượt
 → Trình khách hàng (biên bản 1 màn hình)
 → "chốt" → CẬP NHẬT TÀI LIỆU
```

Biên bản trình khách hàng gồm một bảng: Ghế | Mức | Lý do / chi phí. Chỉ liệt kê các ghế có ý kiến. Ghế nào không liên quan thì ghi "không ý kiến".

Bài học ngày 11/12: bản 5 phái v1 được trình khi chưa qua QA. Khi đo thì lộ ra 6 lỗi, trong đó có một luật tài liệu ghi nhưng mã chưa có. Từ nay QA đứng trước Dev và Art trong quy trình.

## 4. Biên bản số 1: bộ chiêu 5 phái v2 (11/12/2026)

Đối tượng: bản thử "Ngũ phái – thử chiêu và kiểm thử" (artifact). Bản này chưa vào CSV.

| Ghế | Mức | Lý do / chi phí |
| --- | --- | --- |
| QA | VÀNG | Đã đo trong bản thử, 6 lượt × 3 kịch bản. Chưa kiểm PvP, Tâm Ma, máy thật, 40 người cùng màn |
| Balance | VÀNG | Trong bầy gom chặt, Hỏa gây sát thương bầy gấp 5 lần đánh boss. Phải chạy lại kinh tế v10.1 trước khi chốt |
| Combat | VÀNG | Đánh thường còn chiếm 30–48% sát thương boss. Thổ phải chuyển phần đánh thường sang chiêu |
| UX | VÀNG | Nút giữ để tụ của Nhất Kiếm cần cách hủy bằng ngón cái và vạch nhắm. 8 ô chiêu trên màn ngang vẫn trong giới hạn |
| Dev | ĐỎ nếu làm đủ cho Tết Âm, XANH nếu theo lượt | 27–45 ngày công (bảng dưới) |
| Art | ĐỎ nếu vẽ riêng cơ duyên cho từng hệ, VÀNG nếu đổi màu | 24–38 ngày công (bảng dưới) |
| Producer | Xếp 3 lượt | Chấn phái cần Anh Biến (người chơi tới khoảng ngày 75), cơ duyên ô 1 cần Hóa Thần (khoảng ngày 45). Bản ra mắt **không cần** hai phần này (file 17 mục 2b) |
| Vận hành | XANH | Chấn phái và cơ duyên là nội dung clip tốt cho các đợt mở cảnh giới |
| Lead GD | Duyệt lượt 1 | Chờ khách hàng chốt |

**Phiếu Dev (ngày công)**

| Việc | Có sẵn? | Ngày | Rủi ro |
| --- | --- | --- | --- |
| Ảnh hưởng: số mục tiêu tối đa mỗi lần dùng chiêu, tính cả vùng và nổ trễ | Mới (cột `skill.anh_huong` + bộ đếm theo lần dùng) | 1–2 | Thấp |
| Trạng thái cộng tầng Thiêu / Độc / Hàn Khí | Có `buff.tang_toi_da`, `CONG_TANG`; chủ yếu sửa dữ liệu, thêm kích hoạt khi đủ tầng | 1–2 | Thấp |
| Băng Tâm cho boss | Có `buff.len_boss` | 0,5–1 | Thấp |
| Nảy | Mới: chọn mục tiêu kế tiếp, trễ, server quyết định | 2–3 | Vừa |
| Kích nổ theo tầng | Gần `CONSUME_BUFF` và `BONUS_VS_BUFF` | 1–2 | Thấp |
| Lây khi chết, tối đa 2 bậc | Mới: cần sự kiện "quái chết", chống vòng lặp | 2–3 | Vừa – cao (bản thử đã nổ dây chuyền) |
| Tách nhánh, sóng tỏa | Mới, đơn giản | 1,5–2,5 | Thấp |
| Giữ để tụ trên cảm ứng | Mới: giữ, nhắm, hủy | 1,5–2 | Vừa |
| Tài nguyên riêng 4 phái + thanh UI | Mới | 3–5 | Thấp – vừa |
| 5 chấn phái | Mỗi chiêu 1–2 ngày; vòng núi nhốt người đụng va chạm và đồng bộ vị trí | 5–10 | Cao (Hậu Thổ Phong Sơn) |
| Ô cơ duyên + sách rơi + 5 chiêu | Ô và sách 2–3 ngày; mỗi chiêu 1–1,5 ngày | 7–10,5 | Cao (Hư Không Trảm dịch chuyển trên map nhiều tầng) |
| Kéo / hút | Có `PULL`; kéo người chơi trong PvP cần đồng bộ | 1–1,5 | Vừa |
| **Tổng** | | **27–45** | Khoảng 5,5–9 tuần nếu dev làm riêng việc này |

**Phiếu Art (ngày công)**

| Việc | Ngày | Ghi chú |
| --- | --- | --- |
| 6 VFX lan dùng chung (tia nảy, dây leo, mảnh băng, vòng nổ, vết nứt, khe không gian) | 3 | Dùng cho mọi phái bằng cách đổi màu |
| Icon và lớp phủ trạng thái cộng tầng (Thiêu 1–5, Độc, Hàn Khí, Băng Tâm, Phá Giáp) | 2–3 | |
| 5 chấn phái × 3 phần (ra chiêu, vùng lặp, trúng), cỡ 384–640 px | 7,5–12,5 | Sprite lớn và vòng lặp là phần PixelLab khó nhất |
| 5 cơ duyên, mỗi chiêu 1 bản, đổi màu theo hệ | 5–7,5 | Vẽ riêng cho từng hệ thành 25 bản, khoảng 25–37 ngày, là **ĐỎ** |
| Sửa VFX khoảng 10 chiêu cũ đổi cơ chế (nảy, tách, nứt) | 5–10 | |
| UI thanh tài nguyên + nút giữ để tụ | 1–2 | |
| **Tổng** | **24–38** | Khoảng 5–8 tuần |

**Producer xếp lượt**

1. **Lượt 1, đi cùng M2 chiến đấu, cho bản ra mắt:** Ảnh hưởng, trạng thái cộng tầng, Băng Tâm, nảy, kích nổ, sửa VFX chiêu cũ. Dev khoảng 6–10 ngày, art khoảng 10–16 ngày. Đây là phần rẻ mà bộ đo cho thấy tác dụng lớn nhất.
2. **Lượt 2, đợt mở Hóa Thần (+2 tháng):** ô cơ duyên, sách rơi, 5 chiêu cơ duyên, lây khi chết.
3. **Lượt 3, đợt mở Anh Biến (+3 tháng):** 5 chấn phái, tài nguyên riêng.

Không lượt nào vào bản test Tết Dương (1/1/2027). Nếu làm đủ cả bộ cho Tết Âm (khoảng 6/2/2027, còn khoảng 8 tuần) thì chiếm gần hết thời gian của cả 2 người: **ĐỎ**.

**Gợi ý cắt** (chỉ áp cho đề xuất của Claude, không đụng việc khách hàng đã chốt): Địa Mạch (Thổ) và Sinh Cơ (Mộc) mỗi thứ chỉ phục vụ 1 chiêu. Bỏ hai tài nguyên này tiết kiệm khoảng 1,5–2,5 ngày dev và 0,5–1 ngày art. Chờ Lead GD quyết ở bản v10.2.

> Các ngày công trên là ước lượng của ghế Dev và Art, chưa phải số đo tốc độ thật của đội.

## 5. Góp ý người chơi (vai 2 của người dùng) – lệnh `GÓP Ý: <nội dung>`

Góp ý của người chơi là **triệu chứng**, chưa phải chẩn đoán. Studio phải trả lời 3 câu: có đúng không, đúng ở đâu (đo bằng số), có cần sửa không (lợi so với chi phí).

**Bảy bước**

1. **Ghi nguyên văn và ngữ cảnh:** phái, chiêu hoặc màn nào, đang làm gì (đánh quái, đánh boss, PvP), máy nào, bản build nào.
2. **Tách thành giả thuyết đo được.** Mỗi cảm giác quy về các chỉ số có trong dữ liệu.
3. **QA đo hiện trạng:** chạy bản thử hoặc bộ đo, đọc số trong CSV, đối chiếu với chuẩn dự án và với game tham chiếu.
4. **Kết luận:** ĐÚNG / ĐÚNG MỘT PHẦN / CHƯA ĐÚNG, kèm số. Góp ý chưa đúng vẫn ghi lại: nếu người chơi cảm thấy vậy thì có thể vấn đề nằm chỗ khác (dễ đọc, âm thanh, máy yếu).
5. **Đề xuất sửa.** Ghế Dev và Art điền phiếu chi phí (mục 2), ghế Balance kiểm sửa xong có làm lệch số không.
6. **Làm bản trước/sau** để người chơi so trên cùng máy.
7. **Khách hàng chốt** rồi mới vào CSV.

**Bảng quy đổi cảm giác → chỉ số** (nguồn: `feel.csv`, `vfx_spec.csv`, file 22, file 43)

| Người chơi nói | Đo gì | Số hiện có để đối chiếu |
| --- | --- | --- |
| "Hiệu ứng chưa đã mắt" | Hit-stop, rung màn, giật lùi; số frame và fps của VFX; kích thước VFX so với vùng thật; độ tương phản màu VFX với nền map; có cảnh báo trước đòn lớn không; số sát thương có nổi không; có tiếng đánh trúng không | `feel.csv`: hitstop 40/90/150 ms, rung 2–4 px, giật lùi 3/6/10 px; `vfx_spec`: frame_trung, hit_stop_ms, rung_man_px, khung_hinh, do_ro |
| "Đánh không có lực" | Hit-stop, khung trúng (`frame_trung`) có khớp lúc số sát thương hiện không, tiếng `_HIT` | `vfx_spec.frame_trung`; `skill.csv.frame_trung` |
| "Chiêu nhìn giống nhau" | Hình vùng, màu chính/phụ, hướng chuyển động có khác nhau giữa các chiêu của phái không | `vfx_spec` cột hinh, mau_chinh, mau_phu |
| "Rối mắt khi đông người" | Số vật thể hiệu ứng đỉnh mỗi người; độ rõ của đồng đội | `feel.hat_toida` 400; `vfx_spec.do_ro` (đồng đội 45%) |
| "Cày chán" | Số quái mỗi phút, thời gian giữa hai lần nhận thưởng, số việc mỗi ngày | `v10_playtest`, `econ_sim` |
| "Phái X mạnh quá" | Sát thương boss, dọn quái, PvP theo cấp | `v9_combat`, `pvp_matrix.csv`, bộ đo bản thử |

**Ví dụ: "hiệu ứng chưa đã mắt" với phái Kiếm**
- Bước 2: đo 7 chỉ số ở dòng đầu bảng trên cho 8 chiêu Kiếm.
- Bước 3: so `vfx_spec` với `feel.csv` và với bản thử.
- Bước 4: ĐÚNG nếu có chiêu thiếu hit-stop, VFX nhỏ hơn vùng thật hoặc màu chìm vào nền. CHƯA ĐÚNG nếu số đều đạt, khi đó tìm nguyên nhân ở âm thanh (hiện chưa có danh sách âm thanh, TSP_09) hoặc ở máy yếu.
- Bước 5: chỉ sửa đúng chỉ số trượt, không vẽ lại cả bộ.

Biên bản góp ý ghi vào cuối file này, mỗi góp ý 1 bảng: Góp ý | Giả thuyết đo | Số đo | Kết luận | Sửa | Chi phí.
