# 19 – Xã hội: tổ đội, bạn bè, sư đồ, đạo lữ

> **v8:** đạo lữ **làm ở bản này** (không còn hoãn): cấp Duyên 1–5 ở `data/dao_lu_cap.csv`, NPC Nguyệt Lão `NPC_NGUYETLAO` (Lạc Hà Thành), nhẫn bán bằng 52.000 LT, tiệc cưới phát Kẹo cưới (`ITM_KEOCUOI`). Song tu chỉ cộng khi cả hai có thao tác trong 10 phút.
>
> Phụ thuộc: 01, 02, 06, 07, 08. Được dùng bởi: 11, 14.
> Tổ đội là trọng tâm gắn kết người chơi: đi đội phải **luôn có lợi hơn** đi một mình.

## 1. Tổ đội

### 1.1 Cơ bản

| Mục | Quy tắc |
| --- | --- |
| Số người | 2–5 |
| Lập đội | Mời người khác, hoặc bấm "Lập đội" rồi đăng lên bảng tìm đội |
| Vào đội | Được mời và đồng ý, hoặc xin vào (đội trưởng duyệt) |
| Đội trưởng | Người lập. Chuyển cho người khác được. Đội trưởng offline quá 5 phút thì tự chuyển cho người kế tiếp |
| Rời, đuổi | Ai cũng rời được; đội trưởng đuổi được (trừ khi đang trong bí cảnh, phó bản) |
| Kênh chat đội | Tự có khi vào đội (file 14) |
| Hiển thị | Tên đồng đội màu xanh lá, khung đội ở HUD trái hiện máu, linh lực, buff của đồng đội; đồng đội hiện trên minimap |
| Đi theo | Bấm "Đi theo đội trưởng" để tự chạy theo, kể cả qua cổng map |

### 1.2 Tìm đội nhanh

- NPC Hàn Đội Trưởng và nút "Tìm đội" trên HUD mở bảng tìm đội.
- Đội đăng mục đích (Linh Huyệt, Ngũ Hành Huyễn Cảnh, nhiệm vụ tổ đội, treo quái ở bãi X) và yêu cầu (cảnh giới, phái cần).
- **Ghép tự động:** người chơi bấm "Ghép" cho một hoạt động; hệ thống ghép đủ 5 người cùng mục đích, cùng nhóm cảnh giới, ưu tiên đủ nhiều hệ khác nhau. Chờ quá 2 phút thì ghép với số người hiện có (tối thiểu 3).

### 1.3 Chia tu vi khi treo cùng đội

Khi một thành viên hạ quái, mọi thành viên trong bán kính **15 ô** cùng map được chia:

```
tổng = tu_vi_quái × (1 + 10% × (n − 1))          n = số người được chia (tối đa 5)
mỗi người = tổng / n × hệ_số_chênh_level_của_người_đó (file 06)
```

- Đội đủ người hạ quái nhanh gấp khoảng n lần, nên tu vi mỗi người mỗi giờ ≈ **solo × (1 + 10% × (n − 1))**, tức đội 5 người được thêm 40%.
- Cộng thêm buff Ngũ Hành Trận (mục 1.4).
- **Chống kéo cấp:** người cao hơn quái quá 8 tầng không được chia và cũng không làm giảm phần của người khác (không tính vào n).

### 1.4 Ngũ Hành Trận

Tính theo số **hệ khác nhau** của các thành viên trong bán kính 15 ô.

| Số hệ | Tên trận | Chỉ số (Công, Thủ, HP) | Tu vi | Hiển thị |
| --- | --- | --- | --- | --- |
| 1 | — | — | — | — |
| 2 | Lưỡng Nghi Trận | +3% | +3% | Biểu tượng nhỏ trên khung đội |
| 3 | Tam Tài Trận | +6% | +6% | Biểu tượng + viền khung đội |
| 4 | Tứ Tượng Trận | +9% | +10% | Như trên |
| 5 | **Ngũ Hành Viên Mãn** | +12% | +15% | Vòng hào quang ngũ sắc dưới chân cả đội |

Thêm **tương sinh**: nếu đội có cặp hệ tương sinh (Mộc sinh Hỏa, Hỏa sinh Thổ, Thổ sinh Kim, Kim sinh Thủy, Thủy sinh Mộc) thì người được sinh (ví dụ Hỏa có Mộc trong đội) +5% hiệu quả hồi máu nhận và +3% sát thương. Tối đa tính 1 lần mỗi người.

### 1.5 Chia đồ

| Chế độ | Cách chia |
| --- | --- |
| Tự do | Ai nhặt nấy (mặc định) |
| Luân phiên | Đồ lần lượt về từng người theo thứ tự |
| Đội trưởng phân | Đồ phẩm Linh trở lên vào kho tạm của đội, đội trưởng giao cho ai |
| Tung xúc xắc | Đồ phẩm Linh trở lên: mỗi người chọn "Cần" / "Muốn" / "Bỏ" trong 30 giây; "Cần" ưu tiên hơn "Muốn"; cùng mức thì xúc xắc 1–100 |

Linh thạch luôn chia đều cho người trong bán kính 15 ô. Vật phẩm nhiệm vụ: mỗi người có nhiệm vụ đều nhận riêng.

### 1.6 Thân mật tổ đội

- Đi đội cùng nhau: +1 thân mật mỗi 10 phút (giữa từng cặp), tối đa +30 mỗi ngày mỗi cặp.
- Hoàn thành hoạt động cùng nhau: +10.

## 2. Bạn bè

| Mục | Quy tắc |
| --- | --- |
| Số bạn | Tối đa 100 |
| Kết bạn | Gửi lời mời, bên kia đồng ý. Tối đa 30 lời mời đi mỗi ngày |
| Danh sách | Tên, cảnh giới, phái, trạng thái online, map đang ở (nếu bạn cho phép) |
| Chặn | Người bị chặn không chat riêng, không mời đội, không mời giao dịch được. Chặn tối đa 200 |
| Thân mật | Tăng từ đi đội, tặng quà, tưới linh điền, tặng bánh sự kiện |

| Cấp thân mật | Điểm | Mở |
| --- | --- | --- |
| 1 | 0 | Chat riêng, mời đội |
| 2 | 100 | Vào thăm động phủ, tưới hộ |
| 3 | 300 | Xem vị trí, dịch chuyển tới bạn (1 lần/ngày) |
| 4 | 600 | Buff "Hảo hữu" khi cùng đội: +3% tu vi |
| 5 | 1.000 | Đủ điều kiện kết đạo lữ |

**Tặng quà:** hoa, rượu, bánh (shop hoặc sự kiện) cho thân mật theo giá trị quà. Mỗi ngày nhận tối đa 99 thân mật từ quà mỗi người.

## 3. Sư đồ

| Mục | Quy tắc |
| --- | --- |
| Điều kiện sư phụ | Nguyên Anh trở lên, cao hơn đồ đệ ít nhất 2 đại cảnh giới, tối đa 3 đồ đệ đang học |
| Điều kiện đồ đệ | Từ Ngưng Khí 1 đến Trúc Cơ 9, chưa có sư phụ |
| Bái sư | Ở NPC Truyền Công Trưởng Lão của bất kỳ tông nào, cả hai cùng đứng gần, đồng ý |
| Cùng đội | Đồ đệ +20% tu vi; sư phụ được chia tu vi bình thường dù chênh cấp (ngoại lệ của luật chống kéo cấp) và nhận **Điểm sư đức** |
| Nhiệm vụ sư đồ | Mỗi ngày 1 nhiệm vụ chung (ví dụ cùng qua Linh Huyệt) |
| Xuất sư | Đồ đệ đạt Kết Đan 1: cả hai nhận rương xuất sư, sư phụ nhận danh hiệu theo số đồ đệ đã xuất sư (1 / 5 / 10) |
| Đổi điểm sư đức | Shop sư đồ: đá cường hóa, Tụ Khí Đan, thời trang "Tông Sư" |
| Hủy | Một bên hủy được; đồ đệ hủy thì chờ 24 giờ mới bái sư khác |

## 4. Đạo lữ

| Mục | Quy tắc |
| --- | --- |
| Điều kiện | Cả hai Kết Đan trở lên, thân mật cấp 5 (1.000 điểm), chưa có đạo lữ. **Không giới hạn giới tính nhân vật** |
| Nghi lễ | Mua `ITM_NHAN_DAOLU` (Đồng Tâm Giới) ở Lạc Hà Thành (1 cặp). Tới NPC Nguyệt Lão ở Lạc Hà Thành, cả hai xác nhận. Thông báo toàn server, pháo hoa |
| Lễ thành thân (tùy chọn) | Đặt tiệc ở Lạc Hà Thành: bạn bè đến dự nhận kẹo cưới (+thân mật, +tu vi nhỏ) |
| Quyền lợi | Danh hiệu đôi ("Đạo lữ của …"), cùng đội +5% chỉ số, kỹ năng **Tâm Ý Tương Thông**: dịch chuyển tới đạo lữ 3 lần/ngày, hào quang đôi khi đứng gần |
| Nhẫn đạo lữ | Ô trang bị đặc biệt, chỉ số nhỏ, nâng cấp bằng điểm thân mật sau khi kết đạo lữ |
| Chia tay | Thỏa thuận: cả hai đồng ý, có hiệu lực ngay. Đơn phương: chờ 7 ngày. Mất nhẫn và danh hiệu, thân mật giảm còn 500. Chờ 3 ngày mới kết đạo lữ mới |

## 5. Trường hợp biên

| Tình huống | Quy tắc |
| --- | --- |
| Thành viên đội ở map khác | Không được chia tu vi, đồ; vẫn tính vào đội cho chat và nhiệm vụ không cần cùng map |
| Đội đổi người giữa bí cảnh | Không cho vào thêm người khi bí cảnh đã bắt đầu |
| Đội trưởng rời giữa phó bản | Đội trưởng tự chuyển; phó bản tiếp tục |
| Bạn bè xóa nhau | Thân mật về 0 |
| Một người đang tên đỏ | Vẫn đi đội được; đồng đội không bị tính sát khí khi bảo vệ |
| Đạo lữ bị khóa tài khoản | Người kia có thể chia tay đơn phương không phải chờ |

## 6. Gói tin

`PARTY_CREATE`, `PARTY_INVITE`, `PARTY_APPLY`, `PARTY_ACCEPT`, `PARTY_LEAVE`, `PARTY_KICK`, `PARTY_SET_LEADER`, `PARTY_SET_LOOT`, `PARTY_FOLLOW`, `MATCH_JOIN(act_id)`, `MATCH_CANCEL`, `LOOT_ROLL(item_uid, lua_chon)`, `FRIEND_ADD`, `FRIEND_ACCEPT`, `FRIEND_REMOVE`, `BLOCK`, `GIFT_SEND`, `MENTOR_APPLY`, `MENTOR_ACCEPT`, `MENTOR_CANCEL`, `COUPLE_PROPOSE`, `COUPLE_ACCEPT`, `COUPLE_DIVORCE`, `COUPLE_TELEPORT`.

## 7. Log

Lập/giải đội, ghép đội, chia đồ (xúc xắc, người nhận), thân mật thay đổi, bái sư, xuất sư, kết và chia tay đạo lữ.

## 8. Tiêu chí hoàn thành

- [ ] Tổ đội 5 người, khung đội, đi theo, chat đội.
- [ ] Tìm đội và ghép tự động ưu tiên đủ hệ.
- [ ] Chia tu vi theo công thức, chống kéo cấp, ngoại lệ sư đồ.
- [ ] Ngũ Hành Trận 5 mức và tương sinh.
- [ ] 4 chế độ chia đồ.
- [ ] Bạn bè, thân mật 5 cấp, tặng quà, chặn.
- [ ] Sư đồ, đạo lữ đầy đủ luật.

## v11 (12/12/2026) – Đa tài khoản, đội nhỏ (Q61)

- **Đa tài khoản là lối chơi hợp lệ.**
  - Mỗi số điện thoại có tối đa 5 tài khoản.
  - Chỉ gắn cờ khi một máy treo quá 5 tài khoản hoặc có hành vi bot.
  - Các tài khoản cùng số điện thoại có **kho chung**, chuyển được cả đồ khóa. Đồ khóa vẫn không ra chợ.
  - Tham số ở `server_config.tai_khoan`.
- **Phó bản theo số người:**
  - Đội 2–5 người; máu boss theo số người: 2 người 55%, 3 người 70%, 4 người 85%, 5 người 100% (`server_config.pho_ban_so_nguoi`).
  - Mỗi ngày có ít nhất 1 phó bản cho đội 2–3 người.
  - Ghép tự động vẫn ghép tối thiểu 3 người.
- **Thưởng giữa 2 người cần khác số điện thoại:** báo thù, mời bạn, sư đồ.
