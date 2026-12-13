# Art bible lớp 2 – Tán Tu (13/12/2026, Q108)

> **Kế thừa nguyên** `art_bible_lop1.md` (§1 mục tiêu cảm xúc, §2 luật kỹ thuật, §2b khóa style bằng máy, §4 bảng chấm C1–C12). File này chỉ ghi phần **thêm hoặc khác** ở lớp 2 và phần áp chung cho mọi lớp.
> Tạo hình chi tiết: `art_design_lop1_2.md`. Yêu cầu vẽ soạn sẵn: `gemini/DANH_SACH.md`.

## 1. Lớp 2 vẽ gì (từ `lop_asset.csv`, lop = 2)

| Nhóm | Số | Cách làm |
| --- | --- | --- |
| Trang phục 5 phái (Thổ, Mộc T1–T3, T8; Kim, Hỏa, Thủy T3, T8) + thời trang | 60 | Tờ bộ phận 16 ô trên khuôn `KHUON_NV` / `KHUON_NV_F` |
| Vũ khí Thổ (chùy + thuẫn), Mộc (trượng gỗ) và bậc cao | 11 | Ảnh tĩnh, gắn ổ `O_VU_KHI`. Thuẫn gắn ổ `O_TAY_T` |
| Quái | 18 | Tờ bộ phận theo 5 khuôn loài (bảng khuôn ở `art_design_lop1_2.md` §2) |
| Boss | 13 | Biến thể trên khuôn boss: đổi màu + 1–2 phụ kiện |
| NPC | 18 | Tờ bộ phận rút gọn 8 ô + chân dung 64×64 |
| Tọa kỵ, linh thú, phô diễn | 44 | Tờ bộ phận theo `KHUON_4_CHAN` / `KHUON_BAY` |
| Icon | 182 | Ảnh tĩnh 32×32 (hiển thị ×2) |
| Vật thể map, kiến trúc 2 tông | 82 | Ảnh tĩnh, 40 + 6 màu môi trường |

## 2. Hai phái mới

| | Hậu Thổ Tông (Thổ) | Thanh Mộc Cốc (Mộc) |
| --- | --- | --- |
| Dáng | Võ tăng, vai rộng, đứng vững, giáp ngực đá, tay quấn vải | Dược sư, dáng mảnh, khăn lá trên đầu, túi thuốc bên hông |
| Màu | `#A0703C` `#D9B26F` `#6E6A63` | `#4CAF50` `#2E7D32` `#D9B26F` |
| Vũ khí | Chùy (tay P) + thuẫn tròn đá (tay T) | Trượng gỗ có búp lá ở đầu |
| Tông | Lòng núi khoét bậc, trận văn khắc đá | Thung cổ thụ, nhà trên rễ, cầu dây leo |
| Bậc cao | Thêm giáp vai đá, trận văn vàng phát sáng | Thêm dây leo quấn tay, hoa nở trên vai |

Khi chấm C8 (cùng phong cách): bộ Thổ so với `mau_chuan/phong_cach_tho.png`. **Mộc chưa có mẫu:** bộ Mộc đầu tiên đạt C1–C12 được chép vào `mau_chuan/phong_cach_moc.png` và thành mẫu cho các bộ Mộc sau.

## 3. VFX = Particle System + 8 bộ hạt (áp mọi lớp – Q108)

- AI không vẽ được chuỗi frame khớp nhau (Q105). Vì vậy **không gửi Gemini sprite sheet VFX**.
- Gemini vẽ **8 bộ hạt tĩnh** `VFX_HAT_KIM`, `_MOC`, `_THUY`, `_HOA`, `_THO`, `_LOI`, `_HON`, `_CHUNG` (mỗi bộ 8 ảnh 16–32 px).
- Claude Code dựng mọi dòng `vfx_spec.csv` bằng **Unity Particle System** dùng các hạt đó + decal vòng (vẽ bằng code, đúng bán kính server), theo skill `tt-vfx-chieu`:
  - màu chính / phụ đúng cột `mau_chinh`, `mau_phu`;
  - nhịp: cảnh báo → frame trúng → hit-stop, rung màn theo cột;
  - additive cho lửa, sét, sáng.
- Hào quang thời trang, hiệu ứng ngoại hình (`hieu_ung_ngoai_hinh.csv`): cũng là Particle System gắn ổ xương.
- 117 dòng VFX / hào quang lớp 1–2 trong `asset_list.csv` vẫn giữ làm **danh sách hiệu ứng phải dựng**; cột `prompt_pixellab` của các dòng đó không dùng.

## 4. Tileset cho Gemini (áp mọi lớp)

Mỗi tờ tileset gồm: 4 ô nền biến thể + 13 ô mép (3×3 + 4 góc trong) cho mỗi cặp nền thấp → cao + 2 ô vách cliff (mặt tối, đỉnh sáng, cao 2 ô). Claude Code dựng **Rule Tile** Unity từ 13 ô mép (không cần bộ 47 ô). Nước, dung nham, độc: Gemini vẽ 1 ô tĩnh, Claude Code tạo 4 frame bằng dịch màu / dịch UV.

## 5. Map lớp 2

- Thông số từng map: `map_thong_so_lop2.csv`; bố cục: `thiet_ke_map_lop2.md`.
- Vực Ngoại Chiến Trường: nền là hư không tím tối, đảo đá trôi có **bóng đổ xuống hư không** (lệch 8 px, mờ 40%) để thấy độ cao. Hai màu phe: Hỏa Phần đỏ cam `#F28C28`, Tuyên Vũ lam bạc `#9AB8CC`.
- Tu Ma Ngoại Hải: biển là tầng 0 không đi; sóng vỗ bờ là hạt `VFX_HAT_THUY`.
- Phó bản: 1 màn, gọn, nhìn được hết trong 2 màn hình; vật thể cơ chế (quan tài, cột huyết, trận nhãn, ô sụp, màn cấm chế) phải **nổi bật hơn nền** (viền sáng 1 px màu hệ) vì người chơi phải đánh / né chúng.

## 6. Thứ tự vẽ lớp 2 (sau khi lớp 1 xong đợt 1–3)

1. Thổ, Mộc T1 nam + nữ (mở phái).
2. Quái Trúc Cơ (`MOB_011`–`016`), Du Hồn, Hắc Phong Linh; tileset nếu thiếu; vật thể map 202–204, 802.
3. Boss B201–B207, NPC lớp 2, vật thể phó bản.
4. Quái Kết Đan (`MOB_017`–`024`), vật thể 301–304, 913, 914, 921, 922; boss B301–B306.
5. T3, T8 5 phái; tọa kỵ, linh thú; icon lớp 2.
