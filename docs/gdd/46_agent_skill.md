# 46 – Agent skill cho Claude Code (bảo vệ dự án)

> **v12 (13/12/2026, Q108):** skill đã viết thật ở `GOI_LOP1/skills/<tên>/SKILL.md` (13 skill, tiền tố `tt-`) và subagent ở `GOI_LOP1/agents/` (5). Lệnh "Cập nhật tài liệu" chép vào `.claude/`. **Bản thật thắng bảng dưới** khi lệch: S2 trang phục đổi thành `tt-nhan-vat-ghep-xuong` (ghép xương, không PixelLab – Q105); S0 + A1 gộp vào `tt-kiem-du-lieu`; thêm `tt-asset-gemini`, `tt-ui-man`, `tt-xong-viec`, `tt-phat-hanh-thu`. Chưa viết (làm khi tới lớp cần): S6 sự kiện, S9 quay video, S10 bản cập nhật, S11 cẩm nang, S12 deco – lớp 3–4 (lịch ở `lich_lop3_5.md`).

> v10. Nguồn: `agent_skill.csv`. Mỗi skill là 1 thư mục `.claude/skills/<tên>/SKILL.md` + script trong `tools/`. Luật chung: skill **không bao giờ sửa CSV mà không chạy `tools/sim/run_sim.sh` (validator + kiểm chéo + parity)**; mọi kết quả ghi vào `CHANGELOG_GDD.md`.

## 1. Danh sách
| Mã | Tên | Loại | Dùng khi | Làm gì | Cổng kiểm | Đợt |
|---|---|---|---|---|---|---|
| S0 | nt-nen-tang | SKILL | Một lần, trước mọi skill | Đưa mô phỏng + bộ sinh vào tools/sim/, 1 lệnh run_all, CI | Kết quả mô phỏng trùng bản đang dùng | 1 |
| S1 | nt-the-ton-tai | SKILL | Thêm bất kỳ thứ gì | 12 câu + art_id + dev_id; câu 7 'Bỏ … thì' | LT1–LT15 | 1 |
| S2 | nt-trang-phuc | SKILL | Thêm trang phục, mặt nạ, vũ khí, lưng, mũ | PixelLab theo khung xương, ép palette, cắt sheet, neo, tên file, dòng dữ liệu | Neo, palette, chuỗi dự phòng; LT16, LT21 | 1 |
| S3 | nt-tao-chieu | SKILL | Tạo/sửa kỹ năng, combo, Chiêu Văn | Dòng skill/effect/combo/vfx_spec + mô phỏng 5 phái | Bản sắc giữ hạng, PvP 40–60%, LT17–LT20, LT24 | 2 |
| S4 | nt-vfx-chieu | SKILL | Có dòng vfx_spec chưa làm | Prefab Unity: decal đúng cỡ, cảnh báo, frame trúng, hit-stop, rung; quay GIF | Vùng VFX ≤ vùng server, không đỏ cảnh báo | 2 |
| S5 | nt-quai-boss | SKILL | Thêm quái, boss, NPC | Sprite, AI, chiêu quái + cảnh báo, spawn, bảng rơi, giá trị boss | Mô phỏng kinh tế (thuốc ≤ 15%) | 3 |
| S6 | nt-su-kien | SKILL | Thêm sự kiện / gói nội dung | content_pack, shop (hạn dùng), rơi, bộ, roll, trang trí, lịch; gọi S2, S12 | LT16, LT22, LT25–LT27, thử chơi | 3 |
| S7 | nt-can-bang | SKILL | Sau mọi thay đổi số | Chạy mô phỏng, so trước/sau, báo cáo; không tự sửa | – | 3 |
| S8 | nt-map | SKILL | Dựng map từ map_brief/sect_zone | Tilemap nhiều tầng, cổng, điểm quái, lớp DECO_SLOT | Đồ thị map, tầng khu quái, LT27 | 4 |
| S9 | nt-quay-video | SKILL | Cần clip quảng bá / thông báo bản cập nhật | Dựng cảnh quay theo file 31 + 46: build tag, seed, tài khoản thử, ẩn UI, Cinemachine, Recorder 1080×1920 30 fps + 1920×1080 60 fps, vùng an toàn, phụ đề | Checklist quay; soát bởi soat-video | 2 |
| S10 | nt-ban-cap-nhat | SKILL | Mỗi bản cập nhật | Đọc CHANGELOG + khác biệt CSV → bài cập nhật giọng người với người cho cẩm nang + bài mạng xã hội | soat-ngon-phong; mọi số khớp CSV | 1 |
| S11 | nt-cam-nang | SKILL | Dữ liệu đổi / thêm hệ mới | Sinh trang cẩm nang người chơi từ CSV + đoạn viết tay (file 44) | Không còn mã trong chữ; số khớp CSV | 1 |
| S12 | nt-deco-su-kien | SKILL | Mùa lễ mới | deco_theme/prop/quota + prompt PixelLab đạo cụ + LUT màu + hạt thời tiết | LT27; ảnh qua soat-art | 3 |
| S13 | nt-test-choi | SKILL | Sau mọi thay đổi số hoặc hệ mới | Chạy bộ máy thử chơi v10 (Python = web), xuất playtest_*.csv, so với ngưỡng file 48 | Parity Python/web; ngưỡng file 48 | 1 |
| S14 | nt-kiem-ten | SKILL | Đặt tên mới (phái, map, NPC, vật phẩm) | So với danh sách tên cấm (tên truyện, game cạnh tranh), báo trùng | Danh sách cấm 0 trùng | 1 |
| S15 | nt-phat-hanh | SKILL | Trước mỗi bản build gửi người chơi | Checklist build: phiên bản, CHANGELOG, cẩm nang, bài cập nhật, video, bảo trì | Đủ checklist | 2 |
| A1 | kiem-du-lieu | SUBAGENT | Cuối mọi skill | Chạy validate_data + kiem_cheo_auto, đổi lỗi thành danh sách sửa | Chỉ đọc + chạy script | 1 |
| A2 | soat-art | SUBAGENT | Có ảnh mới | So ảnh với art_spec/art_ref | Chỉ đọc | 1 |
| A3 | phan-tich-can-bang | SUBAGENT | Có số mới | Chạy mô phỏng, chấm, không sửa | Chỉ đọc + chạy | 2 |
| A4 | tra-gdd | SUBAGENT | Cần tra thiết kế | Tìm đúng file/mục | Chỉ đọc | 1 |
| A5 | soat-ngon-phong | SUBAGENT | Có chữ cho người chơi | Soát theo luật ngôn phong file 44: câu ngắn, xưng bạn, không mã, số có đơn vị | Chỉ đọc | 1 |
| A6 | soat-video | SUBAGENT | Có clip mới | Soát clip theo checklist file 46: độ phân giải, vùng an toàn, không lộ tài khoản/thông tin nội bộ, nhạc có quyền | Chỉ đọc | 2 |

## 2. Thứ tự xây
Đợt 1: S0 nền tảng (`tools/sim/run_sim.sh` đã có sẵn trong gói) + A1 kiểm dữ liệu → S1 thẻ tồn tại → S2 trang phục → S10, S11, S13, S14. Đợt 2: chiêu/VFX, quay video, phát hành. Đợt 3: quái/boss, sự kiện, cân bằng, deco. Đợt 4: map. Subagent (A*) chỉ đọc + báo cáo, không ghi file.

## 3. Checklist quay video (skill `nt-quay-video`)
| Hạng mục | Yêu cầu |
|---|---|
| Khung | Dọc 1080×1920 30fps (TikTok/Reels/Shorts) **và** ngang 1920×1080 60fps (YouTube, trang chủ) |
| Vùng an toàn dọc | Chữ và nhân vật chính trong khung giữa 1080×1420 (chừa 250px trên, 250px dưới cho UI nền tảng) |
| Camera | Zoom pixel nguyên (2× hoặc 3×), tắt làm mượt ảnh, khóa camera theo nhân vật, không rung quá 4px |
| Build | Build quay riêng: ẩn tên tài khoản, ẩn ID, ẩn panel debug, ẩn số server; chat giả lập bằng tên NPC |
| Kịch bản | 3 giây đầu là khoảnh khắc mạnh nhất (sét Thiên Kiếp, combo nổ); tổng 15–30 giây dọc, 60–90 giây ngang |
| Phụ đề | Tiếng Việt, cỡ ≥ 48px trên khung dọc, viền đen 3px; không dùng thuật ngữ nội bộ (luật 44 §3) |
| Âm thanh | Nhạc tự sáng tác hoặc có giấy phép ghi rõ trong `ref/am_nhac.md`; SFX game giữ ở −6 dB so với nhạc |
| Không được có | Số liệu chưa chốt (ghi "đang thử nghiệm"), vật phẩm nạp tiền chưa công bố, tên riêng truyện có sẵn |
| Đầu ra | `video/<ngày>_<chủ đề>_{doc,ngang}.mp4` + ảnh bìa 1080×1920 + file mô tả (tiêu đề ≤ 60 ký tự, 3 hashtag) |
| Cổng kiểm | Skill chạy ffprobe: đúng kích thước, fps, thời lượng; chụp 3 khung (0s, giữa, cuối) để người duyệt |

## 4. Rủi ro
- Skill sinh nhiều file nhanh → dự án phình. Chặn: S1 báo file không có `art_id`/`dev_id` hoặc không ai tham chiếu.
- Skill sửa số theo cảm tính. Chặn: mọi đổi số phải qua mô phỏng (`run_sim.sh` chế độ ĐO) và ghi kết quả trước/sau; bộ CHỈNH (`v9_combat`, `v9_econ`, `v10_kiep`) chỉ Lead GD chạy.
