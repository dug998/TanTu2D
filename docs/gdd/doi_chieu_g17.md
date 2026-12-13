# Đối chiếu G17 – Địa hình map lớp 1 theo truyện và phim (13/12/2026, Q106)

Nguồn: `nguon/gemini-G17-dia-hinh-map-lop1.md`. Studio soát theo 3 câu hỏi: có đúng tiến trình truyện không, có khớp GDD (Q20, Q27, Q101, B103, lớp 2) không, có dựng được thành map 2D pixel nhìn từ trên xuống không.

## 1. Đề xuất của Gemini: nhận / sửa / bỏ

| Map | Gemini đề xuất | Studio chốt | Lý do |
| --- | --- | --- | --- |
| `MAP_001` | Vương Gia Thôn | **Nhận** | Đúng ch.1. Tên mô tả (⚠ truyện không đặt tên). Không đặt NPC Vương Lâm, không đồ của nhân vật chính (Q27) |
| `MAP_101` | "Ngoại Ô Triệu Bắc" | **Sửa** → Ngoại Ô Vương Gia | "Triệu Bắc" do AI tự bịa, không có trong truyện. Giữ 3 điểm nhấn (đường ruộng bậc thang, cầu gỗ, nền xa Hằng Nhạc), bỏ cối xay gió |
| `MAP_002` | Thiên Thủy Trấn (ch.~73) | **Bỏ** → Hằng Nhạc Trấn | **Sai tiến trình:** Thiên Thủy Thành xuất hiện ch.73, *sau khi* rời tông. Thi tuyển ở chân Hằng Nhạc Sơn (ch.2–4) mới đúng chỗ của trấn tân thủ. Thạch Giai là landmark chính |
| 3 tông | "Hằng Nhạc Tông / Xích Viêm Viện / Huyền Thủy Các" | **Bỏ đổi tên**, **nhận khung kiến trúc** | Hằng Nhạc Phái là tông của truyện. Tên tông người chơi đã chốt (Q20, Q101). Kiến trúc lấy từ Hằng Nhạc: thêm lầu chuông + Tạp Vụ Xứ |
| `MAP_102` | Hằng Nhạc Hậu Sơn | **Nhận** | Đúng ch.5–20. Thêm hang Phong Nhãn làm góc bí mật (truyện đặt hang cạnh Hằng Nhạc). Hồ lô chỉ trang trí |
| `MAP_103` | "Triệu Quốc Mê Lâm" | **Giữ tên Mê Vụ Lâm**, nhận gốc rừng hoang ch.65–90 | Truyện không có tên riêng ⇒ giữ tên game. Nhận miếu sơn thần; ghép ý "tán tu tọa hóa" vào bí mật đảo thứ hai |
| `MAP_104` | "Hằng Nhạc Chiến Trường" | **Giữ tên Hắc Phong Cốc**, nhận gốc Huyền Đạo ép sáp nhập | Trận trong truyện ở quảng trường Hằng Nhạc, không ở hẻm núi. Game đặt tiền đồn Huyền Đạo ở hẻm. B103 đổi thành "Đệ tử Huyền Đạo Tông" |
| `MAP_201` | Quyết Minh Cốc | **Nhận tên + khe nứt**, **bỏ hang Phong Nhãn** | Đúng ch.105–117 = cuối giai đoạn Triệu Quốc. Khe nứt dẫn tới Vực Ngoại Chiến Trường (ch.118), map lớp 2 đã có trong cây truyện. Phong Nhãn sai vị trí, đã chuyển sang `MAP_102` |
| `MAP_903` | "Bế Quan Linh Động" | **Giữ tên Linh Huyệt**, nhận cửa đá, mạch linh khí, đài bế quan, tường nứt | Truyện không có tên phó bản |

## 2. Các mục ⚠ đã chốt

| ⚠ | Chốt |
| --- | --- |
| Tên làng | "Vương Gia Thôn": tên mô tả, đổi được ở đợt phát hành (chỉ cột chữ, ID giữ) |
| Tên 5 Phó Viện Hằng Nhạc | Không cần: tông người chơi do game đặt. Ngũ hành chỉ là khung tông của game |
| Thời điểm trận Huyền Đạo | Ghi ch.58–68 ⚠ (Gemini) thay cho ~70–75 ⚠ cũ. Không ảnh hưởng lối chơi |
| Mốc phút:giây trong phim | **Không dùng** (Gemini tự ước theo nhịp tập). Chỉ dùng mô tả và bảng màu |
| Màu phim ngoài bảng 40 màu (ngói xanh lam, cột đỏ, nước ngọc, thông tối, trời xa, tím khe nứt) | Thêm **6 màu môi trường** (file 22 §1.2), chỉ cho tileset, kiến trúc, vật thể map |
| "Phác Nam Tử" (Gemini nêu tên người Huyền Đạo) | Không dùng: chưa kiểm chứng được |

## 3. Kết quả

- 5 map đổi tên hiển thị (ID giữ nguyên).
  - Thay ở mọi file dữ liệu, tài liệu, công cụ, trừ sổ quyết định và nhật ký lịch sử.
  - Riêng tên khung "Khung Thanh Vân" (mây xanh) giữ nguyên, vì không phải tên map.
- Thêm 31 vật thể map + 6 công trình tông vào `asset_list.csv`.
- Thêm `data/map_thong_so_lop1.csv` (bảng thông số vẽ).
- Sửa `map_brief.csv` (địa hình 7 map) và B103.
- `thiet_ke_map_lop1.md` §2–10, §13, §14.
