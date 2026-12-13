# 31 – Marketing, cộng đồng và quay video trong Unity

> Mục tiêu: có cộng đồng chờ sẵn trước bản test Tết Dương (1/1/2027) và bản chơi nội bộ Tết Âm (khoảng 6/2/2027). Clip quay **trực tiếp từ game Unity** bằng "chế độ quay phim" do Claude Code dựng. Cùng nội dung với doc "Gói quay video trong Unity" trên Claude.

## 1. Kênh và cộng đồng

| Việc | Chi tiết | Hạn |
| --- | --- | --- |
| Tên kênh, hashtag | Riêng, không trùng ("Tán Tu" đứng một mình bị trùng nhiều khi tìm kiếm – luôn dùng đủ "Tán Tu: Bên Lề Thiên Đạo", Q29). Kiểm tra trên TikTok, YouTube, Facebook | Tuần này |
| Kênh đăng | TikTok, YouTube Shorts, Facebook Reels (dọc 9:16); YouTube (ngang 16:9) | |
| Nơi gom người | 1 nhóm Facebook hoặc Zalo/Discord để nhận link test và góp ý | Trước 15/12 |
| Đăng ký trước | Form đơn giản (tên, nhóm tuổi, Android/iOS, phái muốn chơi) | Trước 20/12 |
| Lập trường nạp | Câu trả lời ngắn cho câu hỏi "có nạp mới mạnh không" (file 29 mục 2) | Trước clip trailer |

**Khoảnh khắc đáng khoe trong game** (làm dần, để người chơi tự quảng bá):
- Nút **chia sẻ** sau khi độ kiếp thành công, lên bảng vàng, hạ boss: lưu ảnh có logo và tên nhân vật.
- **Mời bạn:** mã mời, cả hai nhận quà khi bạn mới lên Trúc Cơ.
- **Mã quà cho streamer** và người làm clip (file 14).

## 2. Nguyên tắc clip

- Quay từ game thật. Chỉ cố định seed để kết quả đúng kịch bản. Không dựng cảnh game chưa làm được. Cuối clip ghi "Hình ảnh từ bản thử nghiệm, có thể thay đổi".
- Mỗi clip chỉ khoe một thứ. Phải có điểm hút người xem trong 2 giây đầu. Luôn có phụ đề. Lời thoại thu riêng, mỗi câu tối đa 10 chữ, giọng nam trầm, nhịp chậm.
- Xuất 9:16 và 16:9.
- Mỗi tuần dồn quay 1 buổi, tối đa 3 giờ. Thiếu tính năng thì lùi clip, không bớt thời gian làm game.

## 3. Chế độ quay phim (giao Claude Code)

1. Scene `Cinematic_Demo`, script `ClipDirector` đọc kịch bản `docs/video/clips/<clip_id>.json`. Mỗi bước có thời điểm `t` (giây).
2. Lệnh:
   - Nhân vật và quái: `spawnPlayer` (phái, level, trang bị), `spawnMob`, `cast` (kỹ năng, mục tiêu), `forceCrit`, `setHp`.
   - Điều khiển kết quả: `setSeed`, `startKiep` (kết quả định trước).
   - Hình ảnh và âm thanh: `camera` (theo ai, zoom, rung), `slowmo`, `caption`, `hud` (ẩn/hiện), `fade`, `sfx`.
   - Thời gian: `wait`.
3. Camera Cinemachine, zoom ×4 mặc định. HUD ẩn, chỉ giữ số bay và thanh máu mục tiêu.
4. Ghi bằng Unity Recorder:
   - MP4 H.264, 30 fps (clip chiến đấu 60 fps).
   - 2 khổ 1080×1920 và 1920×1080, tên `<clip_id>_9x16.mp4` và `<clip_id>_16x9.mp4`.
   - Có menu Editor "Tán Tu > Quay clip".
5. Tiếng game ghi riêng; nhạc và lời ghép sau (CapCut/DaVinci).
6. Phụ đề TextMeshPro, font đủ dấu tiếng Việt, viền đen 2 px. Chừa 12% mép trên và 20% mép dưới (giao diện TikTok che).
7. Tiêu chí xong:
   - Một lệnh ra MP4 đúng thời lượng (lệch ≤ 0,5 giây).
   - Quay lần hai cùng seed ra giống hệt.
   - Thiếu tính năng thì báo, không dựng giả.

## 4. Lịch quay và đăng

| Clip | Cần có trong game | Quay | Đăng |
| --- | --- | --- | --- |
| C1 Giới thiệu "game tu tiên Việt" | Nhân vật mẫu, quay màn hình PixelLab | 30/11–2/12 | 3/12 |
| C2 Năm phái ngũ hành | 3 phái có chiêu A01–A02 (2 phái còn lại dùng ảnh concept, ghi "sắp ra") | 12–13/12 | 15/12 |
| C3 Cảm giác đánh | Số bay, khựng hình, bạo kích, đóng băng, thiêu đốt | 13–14/12 | 17/12 |
| C4 Độ kiếp 6 đợt (clip chủ lực) | Thiên Kiếp chạy đủ, VFX sét, UI chọn thẻ | 24–25/12 | 26/12 |
| C5 Trailer test (60s) | Cắt từ C2–C4 và cảnh map | 27–28/12 | 29/12 |
| Phản hồi test | 2 clip từ bản test | 5–8/1 | 9/1 |
| C6 Tổ đội Ngũ Hành Trận | Máy chủ nhỏ chạy, đội ≥ 3 hệ | 23–25/1 | 27/1 |
| C7 Sự kiện Tết (30s) | Bản nhỏ sự kiện Tết | 28–30/1 | 31/1 |
| C8 Trailer Tết Âm (60s) | Cắt từ C6, C7 và cảnh mới | 1–3/2 | 4/2 |

**Mốc dev để kịp quay:**
- Trước 12/12: chiêu A01–A02 của 3 phái, số bay, khựng hình.
- **Trước 23/12: Thiên Kiếp đủ 6 đợt.** Đây là mốc quan trọng nhất.
- Trước 28/12: gói cài bản test.
- 4–31/1: máy chủ nhỏ (file 21 mục 9c).

## 5. Kịch bản

### C1 – Giới thiệu (30 giây)
- 0–3s: nhân vật mẫu chạy qua màn hình, zoom ×4. Chữ: "Game tu tiên Việt". Lời: "Hai người, một giấc mơ: dựng thế giới tu tiên cho người Việt."
- 3–10s: tua nhanh cảnh tạo nhân vật bằng PixelLab. Chữ: "Vẽ từng pixel". Lời: "Mỗi nhân vật được vẽ, chỉnh, rồi thổi hồn."
- 10–20s: năm bóng người năm màu, hào quang lần lượt sáng. Chữ: "Kim · Mộc · Thủy · Hỏa · Thổ". Lời: "Năm tông phái, năm con đường. Bạn chọn đường nào?"
- 20–27s: sét đánh, hiện logo. Lời: "Tán Tu: Bên Lề Thiên Đạo. Đã bắt đầu."
- 27–30s: chữ "Theo dõi để chơi thử đầu năm".

### C2 – Năm phái (30 giây)
Mỗi phái 5 giây dùng chiêu A02, hiện tên phái và hệ.
- Kim: "Kiếm tông. Một nhát, một mạng."
- Thổ: "Hậu Thổ. Đứng vững như núi."
- Hỏa: "Xích Viêm. Nổ tung giữa đám đông."
- Thủy: "Huyền Băng. Đóng băng tất cả."
- Mộc: "Thanh Mộc. Hồi sinh, đầu độc, trói chân."
- 25–30s: năm người đứng vòng tròn, hào quang ngũ sắc. Lời: "Khắc nhau, sinh nhau. Đủ năm hệ thì mạnh nhất."

### C3 – Cảm giác đánh (25 giây)
- 0–2s: cận cảnh đòn bạo kích, khựng hình, số vàng nảy lên, chậm hình. Chữ: "Chí mạng!".
- 2–8s: Kim chém xuyên đàn quái, quái nổ lan. Lời: "Đã tay chưa?"
- 8–14s: Thủy đóng băng quái rồi băng vỡ vụn. Chữ: "Đóng băng, vỡ vụn".
- 14–20s: Hỏa thiêu quái, quái chết nổ bùng. Chữ: "Thiêu đốt, nổ".
- 20–25s: liên kích chạy tới ×50. Lời: "Thử đi, rồi bạn sẽ hiểu."

### C4 – Độ kiếp (45 giây)
| Giây | Cảnh | Chữ | Lời |
| --- | --- | --- | --- |
| 0–3 | Vòng trận giữa sân tông, trời tối, mưa; camera hạ xuống nhân vật | "Muốn lên cảnh giới?" | "Muốn lên cảnh giới, phải qua thiên kiếp." |
| 3–8 | Popup "Khả năng vượt kiếp 68%", bấm Bắt đầu | "68%" | "Trời giáng sáu đợt sét. Mỗi đợt mạnh hơn đợt trước." |
| 8–16 | Đợt 1–2: 4 thẻ, đếm ngược, chọn thẻ, sét đánh | "Chọn 1 trong 4 thẻ" | "Mỗi đợt, bạn chọn một thẻ. Hồi máu, chắn sét, hay đánh cược." |
| 16–28 | Đợt 3–4: máu còn 17%, thẻ Mạo hiểm viền đỏ nhấp nháy | "Cược hay thủ?" | "Máu chỉ còn chút ít. Cược, hay thủ?" |
| 28–38 | Đợt 5–6: 3 tia sét có vòng cảnh báo, tia cuối chậm hình | "Đợt 6/6" | "Sáu đợt. Một mạng." |
| 38–45 | Nổ sáng, cột sáng, cảnh giới mới, logo | "Đột phá thành công", "Test từ 1/1" | "Tán Tu: Bên Lề Thiên Đạo. Không chỗ dựa, vẫn vấn đỉnh." |

Bản phụ 20 giây: thất bại, popup "Chỉ còn 1% vượt kiếp". Dùng làm clip thứ hai về rủi ro.

### C5 – Trailer test (60 giây)
- 0–3s: sét đánh.
- 3–12s: thôn, trấn, bãi quái, NPC. Lời: "Một thế giới tu tiên đang mở ra."
- 12–24s: năm phái. Lời: "Năm tông phái. Năm con đường."
- 24–36s: độ kiếp rút gọn. Lời: "Muốn mạnh hơn, phải dám nghịch thiên."
- 36–48s: tổ đội, boss nếu đã có, chưa có thì dùng bãi quái và tông môn.
- 48–57s: ngày test, cách vào. Lời: "Thử nghiệm từ mùng 1 tháng 1."
- 57–60s: logo và dòng "Hình ảnh từ bản thử nghiệm, có thể thay đổi".

### C6 – Tổ đội Ngũ Hành Trận (30 giây)
- 0–4s: đi một mình, tu vi nhảy chậm. Lời: "Đi một mình thì chậm."
- 4–20s: từng người vào đội, mỗi người thêm một vòng hào quang. Chữ: "Lưỡng Nghi, Tam Tài, Tứ Tượng". Lời: "Thêm một hệ, thêm một tầng sức mạnh."
- 20–30s: đủ 5 hệ, vòng ngũ sắc, "+15% tu vi". Lời: "Đủ năm hệ. Ngũ Hành Viên Mãn."

### C7 – Sự kiện Tết (30 giây)
- 0–6s: thành phủ hoa đào, đèn lồng, pháo hoa. Lời: "Tết này, tu tiên đón Tết."
- 6–16s: gói bánh chưng, lì xì bay, Lân Sư múa. Lời: "Gói bánh, nhận lì xì, rước lân."
- 16–26s: Niên Thú xuất hiện, cả khu cùng đánh. Lời: "Cả server cùng đuổi Niên Thú."
- 26–30s: chữ "Từ 30/1".

### C8 – Trailer Tết Âm (60 giây)
Cắt từ C6, C7 và cảnh mới. Cấu trúc như C5, kết bằng "Chơi cùng nhau dịp Tết. Số chỗ có hạn."

## 6. Đo

- Đo tỉ lệ xem quá 3 giây, tỉ lệ xem hết clip, số người vào nhóm, số đăng ký trước.
- Trả lời bình luận trong 24 giờ. Câu hỏi nào lặp nhiều thì làm thành clip tiếp theo.
- Clip nào giữ người xem tốt thì làm thêm cùng kiểu.

## 7. Câu lệnh Claude Code

**A – dựng chế độ quay phim**
```
Đọc docs/gdd/31_marketing_video.md (mục 2, 3), docs/gdd/22_style_vfx_am_thanh.md mục 2b, docs/gdd/02_canh_gioi.md (Thiên Kiếp), docs/gdd/28_tich_hop_du_an_hien_co.md.
Dựng chế độ quay phim đúng mục 3. Không sửa luật game, chỉ thêm lớp điều khiển demo.
Làm thử clip C1 bằng nhân vật mẫu, xuất 9:16 và 16:9, quay lần hai xác nhận giống hệt. Báo kết quả.
```

**B – làm một clip**
```
Làm clip <C2/C3/C4…> theo mục 5 của docs/gdd/31_marketing_video.md.
Tạo docs/video/clips/<id>.json, quay 9:16 và 16:9, lưu vào Recordings/.
Thiếu tính năng (cột "Cần có trong game" mục 4) thì liệt kê rồi dừng, không dựng giả. Cho tôi xem khung hình trước khi đăng.
```

## 8. Tiêu chí hoàn thành

- [ ] Chốt tên kênh, hashtag, nhóm cộng đồng, form đăng ký trước.
- [ ] Chế độ quay phim đạt tiêu chí mục 3.
- [ ] Đăng đủ C1–C5 trước 31/12.
- [ ] Nút chia sẻ, mã mời bạn có trong bản Tết Âm.
