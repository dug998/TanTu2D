# 21 – Kỹ thuật

> Phụ thuộc: 00. Được dùng bởi: mọi file.
> Dự án cũ (chỉ đọc để soát): client Unity bản offline trên base NSO. **Dự án mới làm sạch từ đầu, chỉ online.** Server online viết bằng **C# (.NET) + MySQL**, dùng chung `Game.Shared`/`Game.Server` (khách hàng chốt 11/12/2026).

## 1. Kiến trúc

> **Q101 (13/12):** từ lớp 1 game chỉ có một đường online: client ↔ socket ↔ server .NET ↔ MySQL 8. Không làm bản offline. Bảng "Bản offline" ở §3.2 không còn dùng.

```
┌──────────── Unity project ────────────┐
│  Game.Shared   (C# thuần, không Unity) │  ← dữ liệu, công thức, mã lỗi, gói tin
│  Game.Server   (C# thuần, không Unity) │  ← mọi luật game, RNG, lưu trữ
│  Game.Client   (Unity)                 │  ← hiển thị, input, âm thanh, UI
│  Transport: Socket (game, mọi bản – Q101) | InMemory (chỉ unit test)
└───────────────────────────────────────┘
```

| Lớp | Được làm | Không được làm |
| --- | --- | --- |
| `Game.Shared` | Kiểu dữ liệu (template, gói tin), công thức thuần (file 01), bảng mã lỗi | Phụ thuộc Unity, truy cập file |
| `Game.Server` | Xử lý lệnh, tính kết quả, sinh số ngẫu nhiên, AI quái, treo máy, lưu dữ liệu, log | Phụ thuộc Unity |
| `Game.Client` | Gửi lệnh, nhận sự kiện, vẽ, phát âm, dự đoán di chuyển | Quyết định kết quả (sát thương, rơi đồ, tỉ lệ) |

- Mỗi lớp là một Assembly Definition riêng; `Game.Server` và `Game.Shared` không tham chiếu `UnityEngine` để sau này chạy được như server độc lập (.NET).
- **Nhịp server (tick):** 20 lần/giây cho chiến đấu và AI; 1 lần/giây cho hồi phục, buff, thời gian.

## 2. Gói tin

- Client gửi **lệnh** (`Command`), server trả **kết quả** (`Result`) và đẩy **sự kiện** (`Event`).
- Mỗi lệnh có `request_id` duy nhất; server bỏ qua lệnh trùng (file 00, mục 12).
- Định dạng: unit test truyền object trong bộ nhớ; game thật tuần tự hóa nhị phân (MessagePack hoặc Protobuf) qua TCP/WebSocket.
- Danh sách lệnh nằm ở mục "Gói tin" của từng file hệ thống. Mã lỗi chung:

| Mã | Câu hiển thị |
| --- | --- |
| `THIEU_TIEN` | "Không đủ {loại tiền}." |
| `THIEU_VAT_PHAM` | "Thiếu {tên vật phẩm} × {số}." |
| `TUI_DAY` | "Hành trang đã đầy." |
| `CHUA_MO` | "Mở ở {cảnh giới}." |
| `HET_LUOT` | "Hôm nay đã hết lượt." |
| `DANG_CHIEN_DAU` | "Không thể làm khi đang chiến đấu." |
| `XA_QUA` | "Hãy lại gần hơn." |
| `KHONG_HOP_LE` | "Thao tác không hợp lệ." (lỗi chung, có ghi log chi tiết) |

Bảng đầy đủ trong `data/error_code.csv`, câu chữ lấy từ bảng text ID (mục 6).

## 3. Dữ liệu

### 3.1 Từ GDD vào game

```
docs/gdd/data/*.csv  →  công cụ nhập (Editor script)  →  kiểm tra  →  file dữ liệu game
```

- Công cụ nhập kiểm tra: mã trùng, mã tham chiếu không tồn tại (ví dụ `drop` trỏ tới `item_id` không có), số âm, tỉ lệ vượt 10000.
- Dữ liệu game xuất ra JSON (hoặc nhị phân) nạp lúc khởi động. Bản online server nạp cùng bộ dữ liệu; client chỉ cần phần hiển thị.

### 3.2 Lưu dữ liệu người chơi

| | Bản offline | Bản online |
| --- | --- | --- |
| Nơi lưu | **SQLite** trên máy, cùng cấu trúc bảng với MySQL (đề xuất; nếu đang dùng JSON thì vẫn giữ đúng cấu trúc bảng) | MySQL |
| Mã hóa | Mã hóa file và ký kiểm tra để hạn chế sửa save | Server giữ toàn quyền |
| Thời điểm lưu | Mỗi 60 giây, khi đổi map, khi đóng app, ngay sau giao dịch tiền tệ quan trọng | Ghi theo thời gian thực các thay đổi tài sản; lưu vị trí mỗi 30 giây |
| Sao lưu | Giữ 3 bản lưu gần nhất | Sao lưu DB hằng ngày, giữ 30 ngày |

Bảng cốt lõi: `account`, `player`, `player_cultivation`, `player_potential`, `player_skill`, `player_item` (mỗi vật phẩm một dòng, có `uid`), `player_currency`, `player_quest`, `player_buff`, `player_mail`, `player_friend`, `guild`, `guild_member`, `market_listing`, `log_*`.

### 3.3 Cấu hình (feature flag)

`config.json` (bản online: bảng `config`) chứa mọi giá trị có thể đổi khi đang vận hành: bật/tắt tinh luyện, `kiep_fail_penalty`, hệ số rơi, thuế chợ, lịch hoạt động, sự kiện đang bật, cờ giới hạn thời gian dưới 18 (mặc định tắt – game 18+, file 24), tuổi tối thiểu `tai_khoan.do_tuoi_toi_thieu`.

## 4. Số ngẫu nhiên

- Chỉ server sinh. Dùng bộ sinh có hạt giống (seed) riêng cho từng hệ thống (rơi đồ, cường hóa, Thiên Kiếp, dòng phụ) để tái hiện khi điều tra lỗi.
- Mọi lần quay tỉ lệ quan trọng ghi log: hệ thống, tỉ lệ, số ra, kết quả.

## 5. Chống gian lận (bản online)

| Rủi ro | Biện pháp |
| --- | --- |
| Sửa client để tăng sát thương, tỉ lệ | Server tính mọi kết quả |
| Chạy nhanh, dịch chuyển | Server kiểm tra quãng đường tối đa theo tốc chạy mỗi tick; vượt quá thì kéo về |
| Spam lệnh | Giới hạn số lệnh mỗi giây theo loại; vượt thì bỏ và ghi log |
| Nhân bản đồ | Mọi thay đổi vật phẩm trong một giao dịch DB; vật phẩm có `uid` duy nhất |
| Phần mềm treo ngoài | Treo chính thức chạy ở server, phần mềm ngoài không có lợi thế; phát hiện thao tác bất thường (bấm đều tuyệt đối 24 giờ) để GM xem |
| Tài khoản phụ chuyển tiền | Luật ở file 16, mục 4 |

## 6. Text ID và đa ngôn ngữ

- Mọi chữ hiển thị (tên, mô tả, lời thoại, lỗi, UI) lấy từ `data/text.csv` (`text_id`, `noi_dung`). Code và các bảng dữ liệu chỉ chứa `text_id`.
- Hỗ trợ biến trong câu: `{ten}`, `{so}`.
- Sau này thêm ngôn ngữ chỉ cần thêm file `text_<mã>.csv`.

## 7. Công cụ GM

| Lệnh | Tác dụng |
| --- | --- |
| `/give <player> <item_id> <số>` | Phát vật phẩm (ghi log, có lý do) |
| `/currency <player> <loại> <+/-số>` | Cộng trừ tiền |
| `/setlevel <player> <level>` | Đặt cảnh giới (chỉ server test) |
| `/tp <player> <map> <x> <y>` | Dịch chuyển |
| `/mute`, `/ban`, `/kick` | Cấm chat, khóa tài khoản, đá khỏi game |
| `/event start|stop <event_id>` | Bật tắt sự kiện |
| `/config set <khóa> <giá trị>` | Đổi cấu hình |
| `/mail all <tiêu đề> <đính kèm>` | Gửi thư toàn server (bồi thường) |
| `/rollback <player> <thời điểm>` | Khôi phục tài sản theo log |

Bản online có trang quản trị web: tra cứu người chơi, log, bảng kinh tế (file 16), báo cáo vi phạm.

## 8. Log

Bảng log chung: `log_id`, `thoi_gian`, `player_id`, `loai` (mã sự kiện), `du_lieu` (JSON), `server_id`. Các loại bắt buộc đã ghi ở mục "Log" của từng file. Khi test, server ghi thêm ra file để đọc khi cân bằng.

## 9. Hiệu năng mobile

| Mục | Mục tiêu |
| --- | --- |
| Khung hình | 60 fps máy tầm trung (2022), tối thiểu 30 fps máy yếu |
| Draw call | Dưới 150 ở map đông |
| Bộ nhớ | Dưới 1,2 GB |
| Dung lượng tải lần đầu | Dưới 300 MB; phần map, sự kiện tải thêm khi cần |
| Kỹ thuật | Sprite atlas theo nhóm, object pooling cho quái, số bay, VFX; ẩn bớt người chơi theo cài đặt; tilemap chia khối, chỉ vẽ vùng camera |
| Pin | Chế độ tiết kiệm pin khi treo (file 20) |

## 9b. Quy mô

| Mục | Bản đầu | Mở rộng |
| --- | --- | --- |
| Người online cùng lúc mỗi server | 1.000 | 5.000 |
| Cách mở rộng | 1 tiến trình server | Tách tiến trình theo nhóm map (thế giới chia vùng), tiến trình riêng cho chat, chợ, xếp hạng; khu (kênh) chạy song song |
| Thiết kế ngay từ đầu | Mỗi map/khu là một đơn vị xử lý độc lập; không dùng biến toàn cục giữa các map; dịch vụ chung (chat, chợ, gia tộc) đi qua giao diện riêng để sau tách ra được | |

## 9c. Máy chủ nhỏ cho bản chơi nội bộ Tết Âm (bản v5)

Đã chốt: Tết Âm chạy **1 máy chủ nhỏ cho 50–100 người**, sau đó mới nâng cấp.

| Mục | Quyết định |
| --- | --- |
| Ngôn ngữ | **C# – đã chốt 11/12/2026** (.NET, chạy độc lập ngoài Unity) để dùng chung `Game.Shared` và `Game.Server`, không viết luật game hai lần. |
| Transport | TCP socket, cùng định dạng gói tin file 27; client đổi từ InMemory sang Socket bằng một dòng cấu hình |
| Lưu dữ liệu | SQLite trên máy chủ (đủ cho 100 người), cùng cấu trúc bảng với MySQL để chuyển sau |
| Máy | 1 VPS 2 nhân, 4 GB RAM là đủ cho 100 người |
| Tính năng tối thiểu | Đăng nhập (tài khoản + mật khẩu, chưa cần OTP), chọn nhân vật, di chuyển đồng bộ, chiến đấu, tổ đội, chat 4 kênh, lưu tự động 60 giây/lần, lệnh GM, sao lưu DB mỗi ngày |
| Chưa cần | Chợ, giao dịch, nạp, chống gian lận nâng cao, nhiều tiến trình |
| Khu | `khu_mo_san` = 1–2 mỗi map (file 25 mục 3) |
| Lịch | 4–20/1 dựng; 20–31/1 thử với 10–20 người; từ khoảng 1/2 mở 50–100 người |
| Kiểm tra | 100 client giả (bot) chạy 2 giờ: CPU < 50%, không mất dữ liệu khi tắt server đột ngột (mất tối đa 60 giây) |

## 10. Việc đã chốt (không còn mục mở)

- **Không có bản offline** (Q101): mọi dữ liệu lưu ở MySQL 8 trên server.
- **Server C# .NET 8** (11/12, Q101), dùng chung `Game.Shared` với Unity.

## 11. Tiêu chí hoàn thành

- [ ] 3 assembly tách biệt, `Game.Server` không phụ thuộc Unity.
- [ ] Transport socket TCP hoạt động (InMemory chỉ trong unit test).
- [ ] Công cụ nhập CSV có kiểm tra tham chiếu.
- [ ] Lưu MySQL tự động 60 giây/lần, sao lưu DB mỗi ngày.
- [ ] RNG có seed và log.
- [ ] Text ID cho mọi chữ hiển thị.
- [ ] Lệnh GM cơ bản (dùng khi test trên server máy nhà / LAN).
