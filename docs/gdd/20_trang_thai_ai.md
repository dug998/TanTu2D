# 20 – Trạng thái (buff/debuff), AI quái, cài đặt treo máy

> **v6:** số liệu và luật chuẩn nằm trong CSV theo file 32 (`data/buff.csv, ai_profile.csv, mob_rank.csv`). Bảng trong file này để đọc và giải thích; khi khác CSV thì CSV đúng. Luồng xử lý và trường hợp biên: file 33 mục 1.5, 6.


> Phụ thuộc: 01, 03, 06. Được dùng bởi: 08, 11, 21.
> Dữ liệu: `data/buff.csv`.

## 1. Trạng thái

### 1.1 Cột của bảng `buff`

| Cột | Ý nghĩa |
| --- | --- |
| `buff_id` | Mã, ví dụ `BUFF_CHOANG` |
| `loai` | `KHONG_CHE`, `GAY_HAI`, `TANG`, `GIAM`, `DAC_BIET` |
| `tot_xau` | Tốt / xấu (để giải trừ và hiển thị viền xanh hoặc đỏ) |
| `tang_toi_da` | Số tầng cộng dồn tối đa (1 = không cộng dồn) |
| `luat_gan_lai` | `LAM_MOI` (làm mới thời gian), `CONG_TANG`, `LAY_LON` (giữ giá trị lớn hơn) |
| `giai_tru_duoc` | Có bị Thanh Tâm Đan và kỹ năng giải trừ xóa không |
| `qua_chet` | Còn giữ sau khi chết không |
| `qua_offline` | Thời gian có trôi khi offline không |
| `icon`, `vfx` | Hiển thị |

### 1.2 Danh sách

| Mã | Tên | Loại | Hiệu ứng | Ghi chú |
| --- | --- | --- | --- | --- |
| `BUFF_CHOANG` | Choáng | Khống chế | Không di chuyển, không đánh, không dùng chiêu | Ngắt vận chiêu |
| `BUFF_DONGBANG` | Đóng băng | Khống chế | Như choáng; bị đánh vẫn giữ | Hiện khối băng |
| `BUFF_TROI` | Trói chân | Khống chế | Không di chuyển, vẫn đánh và dùng chiêu không phải lướt | |
| `BUFF_CAM` | Câm | Khống chế | Không dùng thần thông, vẫn đánh thường | Dành cho boss và GĐ sau |
| `BUFF_DAYLUI` | Đẩy lùi | Khống chế | Bị đẩy N ô theo hướng đòn | Ngắt vận chiêu |
| `BUFF_KHIEUKHICH` | Khiêu khích | Khống chế | Quái buộc đánh người khiêu khích | Chỉ lên quái |
| `BUFF_CHAM` | Làm chậm | Giảm | −X% tốc chạy | Tối đa 70% |
| `BUFF_THIEU` | Thiêu đốt | Gây hại | Sát thương mỗi giây | File 01, mục 2b |
| `BUFF_DOC` | Trúng độc | Gây hại | Sát thương mỗi giây, có thể giảm hồi máu | Có tầng (Vạn Cổ Phệ Tâm) |
| `BUFF_CHAYMAU` | Chảy máu | Gây hại | % HP tối đa mỗi giây | Không lên boss |
| `BUFF_PHAGIAP` | Phá giáp | Giảm | −X% Thủ | Tối đa −40% tổng |
| `BUFF_KHIEN` | Khiên | Tăng | Hấp thụ sát thương | File 01, mục 2b |
| `BUFF_TANG_CONG`, `_THU`, `_BAOKICH`… | Tăng chỉ số | Tăng | Theo kỹ năng | Cùng mã lấy lớn |
| `BUFF_TUKHI_X2`, `_X3` | Tụ khí | Đặc biệt | Tu vi ×2/×3 | Không trôi khi offline, giữ khi chết |
| `BUFF_CANCO_BATON` | Căn cơ bất ổn | Đặc biệt | −20% tu vi 60 phút | File 02, không giải trừ |
| `BUFF_KHIHUYET_SUY`, `BUFF_THO_TAN` | Thọ nguyên | Đặc biệt | File 02 | Không giải trừ |
| `BUFF_NGUHANH_TRAN_2…5` | Ngũ Hành Trận | Tăng | File 19 | Tự áp theo đội |
| `BUFF_TONG_THANG` | Buff tông chiến | Tăng | +5% / +3% tu vi treo | Cả tuần |
| `BUFF_THIENUY` / `BUFF_THIENAN` | Thiên Khiển | Đặc biệt | −5% / +5% tu vi cả server | Cả tuần |
| `BUFF_MIEN_KC` | Miễn khống chế | Tăng | Miễn khống chế cùng loại | Sau giảm dần (mục 1.3) |
| `BUFF_UYAP` | Uy áp | Giảm | −10% tốc chạy và tốc thi triển mỗi mức chênh (tối đa −30%) | File 01, mục 2c. Không giải trừ, hết khi ra khỏi 6 ô |
| `BUFF_THIENDAO_APCHE` | Thiên Đạo áp chế | Đặc biệt | Ép chỉ số, giảm rơi đồ ở map thấp | File 01, mục 2c |

### 1.3 Giảm dần khống chế (PvP)

- Mỗi loại khống chế (choáng, đóng băng, trói) đếm riêng trong 10 giây.
- Lần 1: 100% thời gian · lần 2: 50% · lần 3: miễn nhiễm (`BUFF_MIEN_KC`) đến hết 10 giây.
- Chỉ áp dụng giữa người chơi. Quái và boss không bị giảm dần (boss vốn đổi khống chế thành làm chậm).

### 1.4 Hiển thị

- Hàng icon 16×16 dưới thanh máu ở khung nhân vật (HUD): tối đa 10 icon, tốt bên trái viền xanh, xấu bên phải viền đỏ, số tầng ở góc, thời gian còn lại dạng vòng quét.
- Trên đầu nhân vật: biểu tượng khống chế lớn (sao quay khi choáng, khối băng, dây leo).
- Giải trừ: `PIL_THANHTAM` (Thanh Tâm Đan) xóa mọi trạng thái xấu có `giai_tru_duoc`, hồi 30 giây.

## 2. AI quái

### 2.1 Trạng thái của quái

```
Đứng yên ─(hẹn giờ 3–8 giây)→ Đi tuần (ngẫu nhiên trong khu, bán kính 6 ô)
   │                                   │
   ├─(chủ động: người chơi vào 4 ô)────┤
   ├─(bị đánh)─────────────────────────┤
   ▼                                   ▼
Đuổi theo ──(vào tầm)──→ Tấn công ──(mục tiêu chết/biến mất)──→ chọn mục tiêu kế trong bảng thù, nếu không có → Quay về
   │
   └─(ra quá 10 ô khỏi tâm khu, hoặc 8 giây không gây được sát thương)──→ Quay về
Quay về: chạy về tâm khu với tốc độ ×1,5, miễn mọi sát thương, tới nơi hồi đầy HP và xóa bảng thù
Chết → biến mất sau 2 giây (animation chết) → hồi sinh sau thời gian ở spawn (file 06) tại điểm ngẫu nhiên trong khu
```

### 2.2 Bảng thù (aggro)

| Hành động | Điểm thù |
| --- | --- |
| Gây 1 sát thương | 1 |
| Hồi 1 HP cho người đang bị quái đánh | 0,5 (chia cho mọi quái đang đánh người đó) |
| Khiêu khích | Đặt người khiêu khích lên đầu bảng, cộng thêm 120% điểm của người đứng đầu, giữ 3 giây |
| Vào tầm phát hiện (quái chủ động) | 1 điểm ban đầu |

- Quái đánh người có điểm cao nhất. Chỉ đổi mục tiêu khi người mới vượt 110% điểm người hiện tại (cận chiến) hoặc 130% (tầm xa), tránh đổi liên tục.
- Điểm thù giảm 5% mỗi giây với người đã ra khỏi 10 ô.

### 2.3 Di chuyển và tấn công

- Tìm đường A* trên lưới ô, tránh `block`, `water`, `low` (quái bay thì đi qua `water` và `low`). Tính lại đường mỗi 0,5 giây khi đang đuổi.
- Tốc chạy quái bằng 90% tốc chạy gốc của người chơi (người chơi luôn thoát được khi không bị làm chậm).
- Quái cận chiến tầm 1,5 ô, quái tầm xa 4 ô và giữ khoảng cách 3 ô.
- Đánh thường mỗi 1,5 giây. Quái có kỹ năng: dùng khi hồi chiêu xong và mục tiêu trong tầm, có vòng cảnh báo trước 0,8 giây (người chơi né được).
- Tránh dồn cục: các quái cùng đuổi một người tự dàn quanh mục tiêu theo các góc trống.

### 2.4 Boss

- Kỹ năng theo pha HP (file 06), mỗi kỹ năng vùng có vòng cảnh báo đỏ 1–1,5 giây.
- **Cuồng nộ:** boss phó bản, bí cảnh quá 10 phút thì +50% sát thương mỗi phút.
- Boss thế giới không quay về khi bị kéo xa; chỉ reset nếu không còn ai trong 20 ô quá 30 giây.
- Boss không bị đẩy lùi, khống chế đổi thành làm chậm 50%.

### 2.5 Tinh anh và thủ lĩnh

- Dùng AI quái thường, thêm 1–2 kỹ năng: tinh anh có "Lao tới" (đường thẳng 4 ô); thủ lĩnh có thêm 1 kỹ năng vùng tròn 2 ô có cảnh báo.

## 3. Cài đặt treo máy

### 3.1 Bảng cài đặt (`UI_TREO`)

| Nhóm | Tùy chọn | Mặc định |
| --- | --- | --- |
| Phạm vi | Quanh điểm bắt đầu: bán kính 5 ô / 10 ô / cả khu quái / cả map | 10 ô |
| Mục tiêu | Ưu tiên: gần nhất · quái đang đánh mình · tinh anh trước · bỏ qua quái có người khác đang đánh | Đang đánh mình, rồi gần nhất |
| Kỹ năng | Bật/tắt từng thần thông, kéo thả thứ tự ưu tiên. Thần thông vùng chỉ dùng khi có từ N quái trong vùng (N chọn 1–5) | Mọi thần thông, N = 2 |
| Thuốc | Uống thuốc HP khi máu dưới X% (20–80%), thuốc MP khi linh lực dưới Y% | 50% / 30% |
| Hết thuốc | Dừng treo · tiếp tục không thuốc · về thành mua rồi quay lại (cần Truyền Tống Phù) | Về thành mua |
| Nhặt đồ | Nhặt: linh thạch · đá · nguyên liệu · thuốc · trang bị từ phẩm (Phàm/Pháp/Linh/Bảo) · vật phẩm sự kiện | Mọi thứ, trang bị từ Pháp |
| Túi đầy | Dừng nhặt · bán đồ Phàm tại chỗ (cần Trữ Vật Phù) · phân giải đồ dưới phẩm X | Bán đồ Phàm |
| Khi chết | Hồi sinh tại chỗ bằng Hoàn Hồn Phù · về điểm hồi sinh rồi tự chạy lại chỗ treo · dừng treo | Về điểm hồi sinh rồi chạy lại |
| Khi bị người chơi tấn công | Đánh trả · chạy về thành · tiếp tục treo bỏ qua | Đánh trả |
| Tự dùng | Tụ Khí Đan khi hết buff · Đại Tụ Khí Đan · thức ăn tọa kỵ | Tắt |
| Khu đông | Tự đổi khu khi khu có hơn 20 người trong cùng khu quái | Bật |
| Tiết kiệm pin | Màn hình tối, giảm khung hình còn 10 fps, chỉ hiện bảng số liệu treo | Tắt |

### 3.2 Bảng số liệu treo

Hiện trên HUD khi treo và trong chế độ tiết kiệm pin: thời gian treo, tu vi nhận được, tu vi mỗi giờ, linh thạch, số quái hạ, đồ phẩm Linh trở lên đã nhặt, số lần chết.

### 3.3 Luật

- Treo máy là tính năng chính thức, không cần vượt mã kiểm tra.
- Treo cần app đang chạy (có thể để chế độ tiết kiệm pin). Thoát app thì chuyển sang bế quan offline (file 00, mục 5.6).
- Không treo được trong Luận Kiếm Đài, tông chiến, gia tộc chiến. Trong bí cảnh, tháp, phó bản thì tự đánh được.
- Mọi quyết định treo (chọn mục tiêu, dùng chiêu, uống thuốc) chạy ở **lớp server** theo cài đặt người chơi gửi lên, để bản online không bị dùng phần mềm treo ngoài lợi thế hơn.

## 4. Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Quái kẹt trong vật cản | Sau 3 giây không tìm được đường: dịch chuyển về tâm khu |
| Người chơi đứng trên ô quái không tới được (đảo, vách) | Quái tầm xa vẫn bắn được nếu có đường nhìn; quái cận chiến quay về sau 8 giây |
| Hai người cùng khiêu khích | Người sau ghi đè người trước |
| Quái chủ động gặp người chơi ở vùng an toàn | Không vào vùng an toàn, không tấn công người đứng trong đó |
| Treo bị PK chết liên tục | Sau 3 lần chết trong 10 phút thì tự dừng treo và báo |

## 5. Tiêu chí hoàn thành

- [ ] Bảng `buff` đủ cột, luật gắn lại, giải trừ, hiển thị icon.
- [ ] Giảm dần khống chế trong PvP.
- [ ] Máy trạng thái quái, bảng thù, A*, quay về miễn sát thương, dàn quanh mục tiêu.
- [ ] Boss: pha, vòng cảnh báo, cuồng nộ, reset.
- [ ] Bảng cài đặt treo đủ tùy chọn, chạy ở lớp server, chế độ tiết kiệm pin, bảng số liệu.
