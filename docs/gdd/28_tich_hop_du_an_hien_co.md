# 28 – Tích hợp GDD vào dự án đang có

> Đọc file này **trước khi sửa bất kỳ dòng code nào**. Dự án cũ dựng từ base NSO (code client, server, dữ liệu SQL của NSO). **Từ 11/12/2026: NSO chỉ để tham khảo, không kế thừa** – repo mới sạch, `Game.Shared`/`Game.Server` (C#) viết mới từ GDD; chỉ chuyển sang những phần đội tự viết sau khi báo cáo T0 phân loại nguồn (mục 1b, 4).

## 1. Hiện trạng dự án (người dùng xác nhận)

| Phần | Trạng thái | Ghi chú |
| --- | --- | --- |
| Base từ NSO: di chuyển, đánh quái, nhận tu vi | Có, chạy được (code NSO) | **Chỉ tham khảo cảm giác chơi.** Viết mới trong repo sạch theo file 01, 02, 21, 33 |
| Nhiệm vụ cơ bản tới lúc vào tông | Có | Đối chiếu với tân thủ 12 bước ở file 07 |
| Cảnh giới 9 tầng, đột phá có tỉ lệ | Demo, tới Trúc Cơ | Thay dần bằng file 02 (phá bình cảnh + Thiên Kiếp) |
| Tông phái | 3/5 phái, chưa có kỹ năng | Bổ sung 2 phái còn lại theo file 03 |
| Tiền tệ | Đang đổi tên từ NSO | Theo bảng đổi tên ở file 00 mục 4 và file 05 |
| Map | 3 map demo (thôn, bãi quái, tông môn), tilemap 64×64 | Gán vào mã MAP_ ở file 06 |
| Quái | 5 loại demo | Gán vào mã MOB_ ở file 06 |
| NPC | Tạm | Thay theo file 07 và `data/npc.csv` |
| **Phong cách hình ảnh** | **Đã quy định trong dự án** | **Quy định trong dự án là chuẩn**, xem mục 3 |
| **Mẫu nhân vật** | **Đã xong 1 mẫu** | Làm ảnh tham chiếu cho mọi asset sau |

## 1b. Luật sạch bản quyền (bắt buộc, khách hàng chốt hướng 11/12/2026)

1. NSO vẫn đang phát hành và có chủ bản quyền. Có bản code không có nghĩa là có quyền dùng thương mại (đánh giá của studio, không phải ý kiến luật sư). Cho tới khi người dùng đưa ra giấy phép: **không chép, dịch hay chuyển** code, ảnh, âm thanh, dữ liệu SQL, tên, giao thức của NSO vào repo game.
2. Code NSO để ở **repo riêng, chỉ đọc**, không nằm trong repo game, không nằm trong thư mục Claude Code đang sửa.
3. Mọi luật game viết mới trong `Game.Server` (C#) theo GDD. Dữ liệu chỉ lấy từ `docs/gdd/data`. Ảnh tạo theo `asset_list.csv`.
4. Mỗi module, asset, bảng dữ liệu của dự án cũ phải được phân loại: **ĐỘI_VIẾT** (được chuyển sang repo mới), **NSO** (không chuyển, viết lại theo GDD), **CHƯA_RÕ** (coi như NSO, không dùng – Q101; không hỏi). Một file trộn cả hai thì tính là NSO.

## 2. Nguyên tắc tích hợp

1. **Repo mới sạch, đi từng bước nhỏ.** Sau mỗi bước, game trong repo mới mở được và chạy được phần đã làm. Mỗi bước là một commit riêng.
2. **Phân tích trước, sửa sau.** Bước đầu tiên chỉ đọc code và viết báo cáo `docs/PHAN_TICH_HIEN_TRANG.md` (mục 4). Chưa sửa code.
3. **Thứ tự ưu tiên khi có mâu thuẫn:**
   1. Quyết định mới nhất của người dùng trong cuộc trò chuyện.
   2. Quy định phong cách hình ảnh đã có trong dự án (mục 3).
   3. Bộ GDD `docs/gdd/`.
   4. Code hiện có.
   Nếu GDD và code lệch nhau: **theo GDD**, ghi `docs/TU_QUYET.md`, không hỏi (Q101; `GOI_LOP1/CLAUDE.md` §1).
4. **Viết mới theo lớp** (file 21): luật game nằm trong `Game.Server` từng hệ thống một (chiến đấu → cảnh giới → nhiệm vụ…), viết từ GDD, không dịch từ code NSO.
5. **Số liệu ra CSV.** Gặp số cứng trong code mà đã có trong `docs/gdd/data/*.csv`: chuyển sang đọc từ dữ liệu. Số chưa có trong CSV: thêm dòng vào CSV, ghi vào CHANGELOG.
6. **Đổi tên có bảng đối chiếu.** Mọi tên cũ (class, enum, tên tiền, tên map, tên quái) đổi sang mã ID phải ghi vào `docs/BANG_DOI_TEN.md` (cột: tên cũ, mã mới, file đã sửa).
7. **Dữ liệu lưu cũ.** Nếu đã có file save, viết bước chuyển đổi một lần (migration có số phiên bản). Không xóa save cũ.

## 3. Phong cách hình ảnh: quy định của dự án là chuẩn

- Quy định phong cách đã có trong dự án (bảng màu, độ dày viền, kích thước, góc nhìn, ánh sáng) **được ưu tiên hơn** file 22 mục 1 và cột prompt trong `data/asset_list.csv`.
- Khi tích hợp: so sánh quy định dự án với file 22 mục 1 và 1.1. Chỗ nào khác thì **sửa file GDD theo dự án**, không sửa dự án theo GDD. Ghi các chỗ đã sửa vào CHANGELOG.
- Viết lại phần mô tả phong cách ở đầu mỗi prompt trong `asset_list.csv` cho khớp quy định dự án. Giữ nguyên phần mô tả nội dung (phái, bậc, vũ khí…).
- **Mẫu nhân vật đã duyệt** là ảnh tham chiếu bắt buộc:
  - Các bậc trang phục sau sinh bằng inpaint trên mẫu này (file 03 mục 8), giữ mặt, dáng, tỉ lệ.
  - Nhân vật các phái khác dùng mẫu này làm tham chiếu style.
  - Ghi đường dẫn mẫu vào `docs/gdd/22_style_vfx_am_thanh.md` mục 4.
- Các quy định kỹ thuật sau vẫn giữ (không phải phong cách mà là cách game chạy):
  - Sprite chỉ 1 hướng nhìn ngang sang phải, lật ảnh cho bên trái (file 03 mục 8).
  - Vũ khí là sprite riêng, gắn bằng điểm neo từng frame, chấm pixel `#FF00FF` (file 03 mục 8.5).
  - Thứ tự lớp vẽ (file 04 mục 10), quy ước tên file (file 13 mục 2).
  - Nếu mẫu đã làm khác các điểm này (ví dụ đã có 4 hướng, hoặc vũ khí vẽ liền vào thân): làm theo quy định của dự án, ghi `docs/TU_QUYET.md` (Q101).

## 4. Báo cáo phân tích hiện trạng (`docs/PHAN_TICH_HIEN_TRANG.md`)

Báo cáo phải có đủ các mục sau:

1. **Cấu trúc dự án:** thư mục, scene, assembly, script chính, plugin, phiên bản Unity, cách đang lưu dữ liệu.
2. **Bảng đối chiếu hệ thống:** mỗi hệ thống trong file 00 mục 6 và các mốc M0–M9 (file 17) một dòng:

   | Hệ thống | Code hiện có (file, class) | Trạng thái: CÓ / DEMO / CHƯA | Khớp GDD? | Việc cần làm | Mốc |
   | --- | --- | --- | --- | --- | --- |

3. **Kiến trúc:** đã tách client–server tới đâu; chỗ nào client đang tự quyết kết quả (sát thương, rơi đồ, tỉ lệ đột phá); chỗ nào dùng `UnityEngine.Random`.
4. **Số cứng:** danh sách số trong code nên chuyển sang CSV.
5. **Đối chiếu tên:** 3 phái, 3 map, 5 quái, tên tiền hiện có → đề xuất mã ID trong GDD.
6. **Đối chiếu phong cách:** quy định dự án vs file 22; mẫu nhân vật vs file 03 mục 8 (hướng nhìn, kích thước 64 px, điểm neo).
7. **Rủi ro:** phần nào dễ vỡ khi tách lớp, phần nào thiếu test.
8. **Kế hoạch:** danh sách bước theo thứ tự, mỗi bước nhỏ đủ làm trong một lần giao việc, có tiêu chí xong.
9. **Tự quyết đã chọn:** mọi chỗ không chắc, kèm phương án Claude Code đã chọn (ghi `docs/TU_QUYET.md`, không hỏi – Q101).
10. **Phân loại nguồn:** bảng mọi module, scene, asset, bảng dữ liệu của dự án cũ: ĐỘI_VIẾT / NSO / CHƯA_RÕ (mục 1b). Chỉ ĐỘI_VIẾT được chuyển sang repo mới.

## 5. Thứ tự đi lên từ base hiện có

| Bước | Việc | Dựa vào | Kết quả kiểm tra |
| --- | --- | --- | --- |
| T0 | Đọc dự án cũ (chỉ đọc), viết báo cáo phân tích + phân loại nguồn; tạo repo mới sạch có `docs/gdd/` và CLAUDE.md | 28 | Báo cáo đủ 10 mục; tự quyết theo TU_QUYET, không chờ duyệt (Q101) |
| T1 | Trong repo mới: 3 assembly, transport socket (InMemory chỉ cho unit test – Q101), viết mới luồng nhỏ nhất (nhận tu vi khi giết quái) ở `Game.Server` theo file 01, 02 | 21, 27 | Luồng chạy được, test đơn vị cho công thức tu vi |
| T2 | Importer CSV theo `data/_schema.json` (file 32 mục 6), chạy `tools/validate_data.py`, text ID từ `text.csv`, RNG có seed, lệnh GM cơ bản, lưu SQLite | 21, 25, 32 | Đổi số trong CSV thì game đổi theo, không cần sửa code |
| T3 | Chuyển sang repo mới các asset ĐỘI_VIẾT (mẫu nhân vật, map demo) và gán mã ID; không chuyển asset/dữ liệu NSO | 05, 06, 03, `BANG_DOI_TEN.md` | Repo mới không có file phân loại NSO |
| T4 | Chuyển chiến đấu sang hàm sát thương 8 bước + bộ xử lý `effect.csv` / `buff.csv` | 01, 20, 32, 33 | Test sát thương khớp ví dụ trong file 01 |
| T5 | Chuyển cảnh giới sang file 02 (63 level, phá bình cảnh, Thiên Kiếp, thọ nguyên) | 02, `ref/` | Độ kiếp đủ 6 đợt chọn thẻ như ảnh tham khảo |
| T6 | Thêm 2 phái còn thiếu, làm kỹ năng | 03 | Đủ 5 phái, dùng được chiêu |
| Sau T6 | Theo mốc M3 trở đi ở file 17 | 17 | Tiêu chí hoàn thành từng file |

T0–T2 tương ứng mốc M0; T4–T5 là M1; T6 là M2.

### 5b. Bổ sung v8

- **T1:** điền `duong_dan` trong `data/art_ref.csv` bằng ảnh thật đã có trong dự án (nhân vật mẫu, tileset map demo). Nhóm chưa có ảnh mẫu thì để `CHO_DIEN`: ảnh đầu tiên được duyệt của nhóm đó sẽ thành mẫu.
- **T2:** đối chiếu `sect_zone.csv`, `map_brief.csv` với map đã dựng (lệnh 2c). Map thật đúng hơn tài liệu: sửa CSV, chạy lại công cụ kiểm tra.
- Nhận việc theo `dev_id` của thẻ; xong việc viết test đúng câu Cho/Khi/Thì của `dev_spec.csv`.

## 6. Trường hợp biên khi tích hợp

| Tình huống | Xử lý |
| --- | --- |
| Code cũ dùng số khác GDD (ví dụ tỉ lệ đột phá) | Dùng số GDD, ghi số cũ vào `docs/TU_QUYET.md` |
| Code cũ có tính năng GDD không nhắc tới | Không chuyển sang repo mới; ghi vào báo cáo mục "Tự quyết đã chọn" (Q101) |
| GDD có mã ID trùng với tên class Unity | Thêm hậu tố, ghi vào `BANG_DOI_TEN.md` |
| Người chơi thử đã có save ở cảnh giới cũ | Chuyển cảnh giới cũ sang level 0–63 gần nhất, giữ tu vi theo tỉ lệ |
| Asset cũ không theo quy ước tên file 13 | Đổi tên kèm cập nhật tham chiếu trong prefab; không đổi nội dung ảnh |
| Mẫu nhân vật đang vẽ khác điều khiển 8 hướng/1 hướng sprite | Theo `art_bible_lop1.md` (1 hướng nhìn ngang, game tự lật). Mẫu cũ lệch thì không dùng, ghi `docs/TU_QUYET.md` |
| Một file vừa có phần đội viết vừa có phần từ NSO | Tính là NSO, viết lại theo GDD |
| Không chắc nguồn của một module/asset | Ghi CHƯA_RÕ, coi như NSO, không chuyển, không hỏi (Q101) |

## 7. Tiêu chí hoàn thành

- [ ] `docs/gdd/` có trong repo, CLAUDE.md đã gộp mà không mất quy định cũ.
- [ ] `docs/PHAN_TICH_HIEN_TRANG.md` đủ 10 mục (có phân loại nguồn), người dùng đã duyệt.
- [ ] Repo mới không chứa file nào phân loại NSO hoặc CHƯA_RÕ.
- [ ] `docs/BANG_DOI_TEN.md` và `docs/CHANGELOG.md` đã tạo.
- [ ] File 22 và `asset_list.csv` đã chỉnh theo quy định phong cách của dự án.
- [ ] T1 xong: game chạy như cũ, luật nhận tu vi chạy ở `Game.Server`.
