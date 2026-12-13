# 11 – Giao diện (UI) và trải nghiệm (UX)

> Phụ thuộc: tất cả file hệ thống. Theme và font ở file 22.
> Mobile màn hình ngang. **Khung thiết kế 1280×720** (Q102), co giãn theo chiều cao; vùng an toàn trái / phải 44 px, đáy 20 px. Bố cục HUD và luật màn chức năng: `ui_lop1.md` §7, `phan_tich_ui_ux_lop1.md` §6, §9 (thay §2 file này khi khác).

## 1. Nguyên tắc

| Nguyên tắc | Cụ thể |
| --- | --- |
| Ngón cái | Nút hay dùng nằm trong tầm 2 ngón cái: trái là di chuyển, phải là đánh |
| Kích thước chạm | Nút tối thiểu 96×96 px (ở 1080p). Nút đánh thường 200×200 px |
| Mở nhanh | Mọi màn hình chính mở trong tối đa 2 lần chạm từ HUD |
| Đóng | Mọi khung có nút ✕ góc trên phải và chạm ra ngoài để đóng (trừ popup xác nhận) |
| Xác nhận | Việc tốn Linh Ngọc, cường hóa từ +9, phân giải đồ Bảo trở lên, chia tay đạo lữ, rời gia tộc: popup xác nhận; tốn trên 500 LN thì xác nhận 2 lần |
| Chấm đỏ | Nút có việc cần làm (quà chưa nhận, nhiệm vụ xong, điểm tiềm năng chưa cộng) có chấm đỏ; tắt khi đã làm |
| Phản hồi | Mọi lệnh gửi server có hiệu ứng nhấn ngay; chờ quá 0,5 giây thì hiện biểu tượng quay |
| Lỗi | Lỗi server trả về hiện dạng toast giữa trên màn hình, chữ đỏ, 2 giây, nội dung dễ hiểu (bảng mã lỗi → câu chữ trong file 21) |

## 2. HUD (màn hình chơi chính) – `UI_HUD`

> **Từ 13/12 (Q102): bố cục HUD theo `ui_lop1.md` §7 (HUD v3) và `phan_tich_ui_ux_lop1.md`.** Sơ đồ dưới chỉ còn để tra danh sách thành phần. Hàng nút menu ở đáy đã bỏ, gom vào MENU. Ô kỹ năng xếp vòng cung quanh nút đánh, không xếp 2 hàng.

```
┌────────────────────────────────────────────────────────────────────────┐
│ [Avatar][Tên·Danh xưng·Cảnh giới]        [Thông báo hoạt động]  [LT][LN]│
│ [Thanh HP ][Thanh MP]                                       [⚙][Bản đồ] │
│ [Buff icons]                                                [Minimap ]  │
│ [Nhiệm vụ theo dõi]                                [Hoạt động][Sự kiện] │
│ [Khung đội 5 người]                                [Nạp][Trân Bảo][Quà] │
│                                                                         │
│                                                                         │
│ [Chat mini 3 dòng]                                   [A05][A06][A07][A08]│
│                                                     [A01][A02][A03][A04] │
│  ( Cần điều khiển )                 [HP thuốc][MP thuốc]   ( ĐÁNH )     │
│ [Túi][Nhân vật][Kỹ năng][Cảnh giới][Gia tộc][Đội][Bạn][Thư][Thêm…]      │
│ ═══════════════ Thanh tu vi: Kết Đan · Tầng 4 · 62,3% ═══════════════   │
└────────────────────────────────────────────────────────────────────────┘
```

| Vùng | Thành phần | Mã | Ghi chú |
| --- | --- | --- | --- |
| Trên trái | Avatar, tên, danh xưng (ví dụ "Tông Chủ"), cảnh giới, HP, MP, buff | `UI_HUD_NHANVAT` | Giống ảnh tham khảo. Chạm avatar mở `UI_NHANVAT` |
| Trái giữa | Nhiệm vụ theo dõi (tối đa 3), khung đội | `UI_NHIEMVU_THEO_DOI`, `UI_HUD_DOI` | Thu gọn được bằng mũi tên |
| Trên giữa | Thông báo hoạt động sắp diễn ra, nút Tham gia | `UI_HUD_THONGBAO` | |
| Trên phải | Tiền tệ (LT, LN, có nút + mở nạp), cài đặt, bản đồ, minimap | `UI_HUD_TIENTE`, `UI_MINIMAP` | Minimap 240×240 |
| Phải giữa | Nút Hoạt động, Sự kiện, Nạp, Trân Bảo Các, Quà, Tu Tiên Lệnh, Xếp hạng | `UI_HUD_LOIVAO` | Hai cột icon, ẩn bớt khi chiến đấu |
| Dưới trái | Chat mini, cần điều khiển | `UI_CHAT_MINI`, `UI_JOYSTICK` | Cần điều khiển nổi: chạm đâu ở nửa trái thì tâm ở đó |
| Dưới phải | Nút đánh, 8 ô kỹ năng (2 hàng, vuốt lên xuống đổi trang), 2 ô thuốc, nút cưỡi, nút treo máy | `UI_HUD_KYNANG` | Ô kỹ năng hiện hồi chiêu dạng vòng quét + số giây |
| Dưới cùng | Hàng nút menu, thanh tu vi | `UI_HUD_MENU`, `UI_HUD_TUVI` | Thanh tu vi vàng khi bị chặn và hiện nút Đột phá / Phá chướng |
| Giữa màn hình | Số bay, chữ thông báo lớn (lên tầng, hoàn thành nhiệm vụ), cảnh báo boss | | |

**Chế độ chiến đấu:** khi đang đánh, các nút lối vào phải giữa mờ đi 50%, để màn hình gọn.

## 3. Danh sách màn hình

| Mã | Màn hình | Mở từ | Nội dung chính | File luật |
| --- | --- | --- | --- | --- |
| `UI_LOGIN` | Đăng nhập | Mở game | Logo, nút Bắt đầu (offline) / đăng nhập (online), chọn server, thông báo | 14, 21 |
| `UI_TAONHANVAT` | Tạo nhân vật | Chưa có nhân vật | Tên, giới tính, 6 màu tóc, xem trước nhân vật đứng và chạy. (Phái chọn trong tân thủ) | 03, 07 |
| `UI_CHONNHANVAT` | Chọn nhân vật | Đăng nhập | 3 ô nhân vật mỗi server | 14 |
| `UI_LOADING` | Tải map | Chuyển map | Hình map, mẹo chơi ngẫu nhiên, thanh tải | |
| `UI_NHANVAT` | Nhân vật | HUD | Tab Trang bị (10 ô quanh hình nhân vật + ô phụ), Chỉ số (đầy đủ, lực chiến), Tiềm năng (cộng điểm, nút Gợi ý theo phái), Thọ nguyên | 01, 02, 04 |
| `UI_TUI` | Hành trang | HUD | Lưới 6 cột, tab Tất cả / Trang bị / Tiêu hao / Nguyên liệu / Nhiệm vụ, nút Sắp xếp, Bán nhanh, Mở rộng | 04, 14 |
| `UI_TOOLTIP_ITEM` | Thông tin vật phẩm | Chạm 1 lần vào vật phẩm | Tên màu phẩm, loại, yêu cầu, chỉ số chính, dòng phụ (thanh % tối đa), cường hóa, khảm, hạn, khóa, giá bán, nút Dùng / Mặc / So sánh / Bán / Phân giải | 04 |
| `UI_KHO` | Kho đồ | NPC Thủ Kho | Hai lưới (túi và kho), kéo thả hoặc chạm để chuyển | 04 |
| `UI_KYNANG` | Kỹ năng | HUD | Danh sách kỹ năng phái, cấp, nút Nâng, kéo vào ô phím tắt, xem trước hiệu ứng | 03 |
| `UI_CANHGIOI` | Cảnh giới | HUD | Cảnh giới hiện tại, 9 tầng, tu vi, kho tích trữ, nút Phá chướng / Độ kiếp, mốc mở khóa sắp tới | 02 |
| `UI_PHACHUONG` | Phá bình cảnh | Thanh tu vi, `UI_CANHGIOI` | Tỉ lệ gốc, từng dòng cộng, tích lũy, Xác nhận | 02 |
| `UI_DOKIEP` | Chuẩn bị độ kiếp | Như trên | Đan, hỗ trợ, khả năng vượt kiếp %, cảnh báo, Hoãn / Bắt đầu | 02 (ảnh `ref/`) |
| `UI_HUD_THIENKIEP` | HUD trong kiếp | Khi độ kiếp | Đợt n/6, máu, 4 thẻ, đếm ngược, log | 02 (ảnh `ref/`) |
| `UI_CUONGHOA` | Cường hóa | NPC Luyện Khí Sư, túi | Ô đồ, mức hiện tại → mức mới, chỉ số trước/sau, đá cần, phí, tỉ lệ, ô bùa, tích lũy, nút Cường hóa | 04 |
| `UI_KHAM`, `UI_LUYENDA`, `UI_PHANGIAI`, `UI_CHUYENCH` | Khảm, luyện đá, phân giải, chuyển cường hóa | Như trên (tab) | | 04 |
| `UI_SHOP` | Shop NPC | NPC | Lưới hàng, giá, giới hạn còn lại, chọn số lượng | 05 |
| `UI_TRANBAO` | Trân Bảo Các | HUD | Tab theo loại, xem thử thời trang trên nhân vật | 05 |
| `UI_CHO` | Chợ Vạn Bảo Lâu | NPC, HUD (mua) | Tab Mua (lọc, sắp xếp), Bán (10 ô đang bày), Lịch sử | 05 |
| `UI_GIAODICH` | Giao dịch | Mời giao dịch | 2 bên, ô đồ, tiền, Khóa, Xác nhận | 05 |
| `UI_NHIEMVU` | Nhiệm vụ | HUD | Tab Chính tuyến / Hằng ngày / Nhánh, chi tiết, Theo dõi, Tự đi tới, Bỏ | 07 |
| `UI_HOITHOAI` | Hội thoại NPC | Chạm NPC | Chân dung, lời thoại, nút chức năng | 07 |
| `UI_BANDO_MAP`, `UI_BANDO_THEGIOI` | Bản đồ | Minimap | | 12 |
| `UI_HOATDONG` | Hoạt động | HUD | Tab Hôm nay (danh sách, giờ, lượt còn, nút Tham gia), Lịch tuần, Điểm hoạt động và rương | 08 |
| `UI_SUKIEN` | Sự kiện | HUD | Tab theo sự kiện đang chạy: giới thiệu, đổi quà, shop, xếp hạng | 15 |
| `UI_GIATOC` | Gia tộc | HUD | Tab Tổng quan, Thành viên, Quỹ, Kỹ năng, Hoạt động, Đơn xin vào | 09 |
| `UI_DOI` | Tổ đội | HUD | Thành viên, Ngũ Hành Trận đang có, chế độ chia đồ, Tìm đội, Ghép | 19 |
| `UI_BANBE` | Bạn bè | HUD | Danh sách, thân mật, sư đồ, đạo lữ, kẻ thù, chặn | 19, 09 |
| `UI_THU` | Thư | HUD | Danh sách thư, đính kèm, Nhận tất cả | 14 |
| `UI_CHAT` | Chat | Chạm chat mini | Tab kênh, khung nhập, emoji, gửi vật phẩm vào chat | 14 |
| `UI_XEPHANG` | Xếp hạng | HUD | Tab các bảng, thứ hạng của mình ghim dưới cùng | 14 |
| `UI_THANHTUU` | Thành tựu | HUD (Thêm) | Danh mục, tiến độ, nhận thưởng, danh hiệu | 14 |
| `UI_LINHTHU`, `UI_TOAKY`, `UI_NGOAIHINH` | Linh thú, tọa kỵ, ngoại hình | HUD (Thêm) | Xem, nâng cấp, mặc thời trang/hào quang/danh hiệu, ẩn thời trang | 04 |
| `UI_NGHE`, `UI_DONGPHU` | Nghề, động phủ | HUD, trong động phủ | Công thức, chế tạo hàng loạt, tinh lực; linh điền, ổ ấp | 18 |
| `UI_TREO` | Cài đặt treo | Nút treo (giữ lâu) | Bảng ở file 20, mục 3 | 20 |
| `UI_CAIDAT` | Cài đặt | HUD | Âm thanh, hình ảnh, hiển thị, thông báo, điều khiển, tài khoản | 14 |
| `UI_DIEMDANH`, `UI_QUA` | Điểm danh, quà | HUD | | 14 |
| `UI_NAP`, `UI_TUTIENLENH`, `UI_VIP` | Nạp, Tu Tiên Lệnh, thẻ tháng | HUD | | 23 |
| `UI_HUONGDAN` | Hướng dẫn tân thủ (lớp phủ) | Tân thủ, tính năng mới mở | Làm tối màn hình, khoét sáng nút cần bấm, mũi tên, khung chữ ngắn | 07 |
| `UI_TROGIUP` | Cẩm nang | HUD (Thêm) | Bách khoa trong game: cảnh giới, phái, quái, nơi rơi đồ | 14 |

## 4. Thành phần dùng chung

| Mã | Thành phần | Quy cách |
| --- | --- | --- |
| `UC_POPUP` | Popup xác nhận | Tiêu đề, nội dung, 2 nút (Hủy bên trái, Xác nhận bên phải) |
| `UC_TOAST` | Thông báo ngắn | Giữa trên, 2 giây, tối đa 3 dòng chồng |
| `UC_SOLUONG` | Chọn số lượng | Nút −, +, Tối đa, ô nhập số |
| `UC_TAB` | Tab | Ngang trên đầu khung, tab đang chọn sáng vàng |
| `UC_O_VATPHAM` | Ô vật phẩm | 96×96, icon, viền phẩm, số lượng góc dưới phải, đồng hồ nếu có hạn, ổ khóa nếu khóa |
| `UC_THANH` | Thanh tiến độ | Có chữ "x / y" và % ở giữa |
| `UC_CHAMDO` | Chấm đỏ | 20 px góc trên phải nút |
| `UC_PHANTHUONG` | Hiện phần thưởng | Popup lưới vật phẩm nhận được, hiệu ứng lần lượt bay vào |
| `UC_MOKHOA` | Thông báo mở tính năng | Icon tính năng bay từ giữa màn hình vào đúng vị trí nút trên HUD |

## 5. Luồng thao tác chính

### 5.1 Đột phá đại cảnh giới

1. Thanh tu vi chuyển vàng và có nút **Độ kiếp**.
2. Chạm → `UI_DOKIEP`: hiện đan (thiếu thì nút Mua / Đi luyện đan), hỗ trợ, khả năng vượt kiếp.
3. Dưới 30% → cảnh báo, chọn Chuẩn bị thêm hoặc Vẫn bắt đầu.
4. Bắt đầu → vòng trận hiện, trời tối, `UI_HUD_THIENKIEP`.
5. Mỗi đợt: chọn 1 trong 4 thẻ trong 15 giây → sét đánh → log.
6. Kết quả → `UC_PHANTHUONG` hoặc popup thất bại (như ảnh tham khảo), nút "Đã hiểu".

### 5.2 Cường hóa

1. Túi → chạm đồ → nút Cường hóa (hoặc NPC Luyện Khí Sư).
2. `UI_CUONGHOA` hiện mức, chỉ số trước/sau, vật liệu, tỉ lệ, ô bùa.
3. Chạm Cường hóa → búa gõ 0,8 giây → kết quả và tích lũy mới. Nút giữ nguyên chỗ để bấm tiếp.

### 5.3 Treo máy

1. Chạm nút Treo (dưới phải) → bắt đầu treo với cài đặt hiện có.
2. Giữ lâu nút Treo → `UI_TREO`.
3. Đang treo: nút sáng xoay; bảng số liệu nhỏ hiện trên HUD; chạm cần điều khiển là dừng treo.

### 5.4 Tham gia hoạt động

Thông báo trên HUD → nút Tham gia → truyền tống tới nơi → tự đi tới NPC → hội thoại có nút Vào ngay.

## 6. Thông báo và chấm đỏ

| Nguồn | Hiện ở |
| --- | --- |
| Điểm tiềm năng, điểm kỹ năng chưa dùng | Nút Nhân vật, Kỹ năng |
| Nhiệm vụ có thể trả | Nút Nhiệm vụ, khung theo dõi |
| Thư chưa đọc, có đính kèm | Nút Thư |
| Quà điểm danh, rương hoạt động chưa nhận | Nút Quà, Hoạt động |
| Đơn xin vào gia tộc (người có quyền duyệt) | Nút Gia tộc |
| Lời mời kết bạn, lời mời đội | Nút Bạn, popup nhỏ góc phải 10 giây |
| Đồ tốt hơn đồ đang mặc vừa nhặt được | Mũi tên xanh trên ô vật phẩm và popup "Mặc ngay" |

## 7. Tiêu chí hoàn thành

- [ ] HUD đúng bố cục mục 2, vùng an toàn tai thỏ, co giãn 16:9 đến 21:9.
- [ ] Đủ màn hình mục 3, mỗi màn hình theo đúng file luật.
- [ ] Thành phần dùng chung mục 4 tái sử dụng ở mọi nơi.
- [ ] Luồng mục 5 đúng thứ tự.
- [ ] Chấm đỏ theo mục 6.
- [ ] Lớp hướng dẫn tân thủ.
