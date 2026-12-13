# Nhân vật ghép xương + hiệu ứng trang bị (Q105, 13/12/2026)

> Thay cách làm hoạt ảnh ở file 40 §2. Bảng lớp, z, bộ trang phục ở file 40 vẫn giữ.
> **Lý do đổi:** khách hàng thử PixelLab. Kết quả: 1 nhân vật làm hoạt ảnh không đồng nhất; từ 2 nhân vật trở lên thì động tác đơ, sửa tay rất lâu.
> Cách cũ bắt mỗi bộ áo vẽ lại đủ 8 hoạt ảnh (≈ 30 frame) và khớp từng frame với thân gốc. Với AI thì không giữ được đồng nhất; với người vẽ thì tốn 506 giờ (file 40).

## 1. Cách mới trong một câu

**Một bộ xương, 8 hoạt ảnh làm một lần cho mọi nhân vật.** Mỗi bộ áo chỉ là **1 tờ bộ phận tĩnh** (đầu, tóc, thân, tay áo, vạt áo, chân). Đổi đồ = đổi ảnh bộ phận. Hiệu ứng đồ (nhẫn sáng tay, áo choàng bay, hào quang) là hiệu ứng **gắn vào xương**, đi theo mọi động tác.

| | Cách cũ (vẽ từng frame) | Cách mới (ghép xương) |
| --- | --- | --- |
| Mỗi bộ áo cần vẽ | 8 hoạt ảnh ≈ 30 frame, khớp thân gốc | 1 tờ 16 bộ phận tĩnh |
| AI làm được không | Không đồng nhất (đã thử) | Được: ảnh tĩnh là việc AI làm tốt (đợt 0 chứng minh) |
| Động tác giữa các bộ | Mỗi bộ một kiểu, dễ lệch | **Giống hệt nhau**, vì cùng một bộ xương |
| Hiệu ứng theo đồ | Vẽ đè từng frame | Gắn vào xương tay / lưng / chân, tự đi theo |
| Thêm 1 bộ áo | 8–10 giờ | ≈ 1 giờ (AI vẽ + máy cắt + chấm) |

**Công nghệ:**
- Unity 2D Animation, Sprite Swap. Unity ghi rõ Sprite Swap là đổi ảnh nhưng **giữ nguyên bộ xương và hoạt ảnh**.
- Điều kiện: mọi bộ áo dùng **cùng một bộ xương** → khuôn cố định ở §3.
- Pixel giữ đều khi xoay bằng **Pixel Perfect Camera** bật "Upscale Render Texture": vẽ cảnh ở độ phân giải gốc rồi mới phóng to, nên bộ phận xoay vẫn ra pixel vuông, cùng cỡ.

## 2. Bộ xương người (chung nam / nữ, mọi phái)

| Xương | Bộ phận gắn | Ghi chú |
| --- | --- | --- |
| goc | – | Tâm chân (48,92) trong khung 96×96 |
| hong | than_duoi, dai | |
| nguc | than_tren | |
| co → dau | dau, mat, toc_truoc | Đầu ≈ 1/2,5 chiều cao (chibi) |
| toc_sau (2 đốt, lò xo) | toc_sau | Tóc tự đung đưa theo chuyển động |
| vai_T → khuyu_T → co_tay_T | tay_ao_tren_T, tay_ao_duoi_T, ban_tay_T | T = tay xa (sau) |
| vai_P → khuyu_P → co_tay_P | tay_ao_tren_P, tay_ao_duoi_P, ban_tay_P | P = tay gần (trước), cầm vũ khí |
| vat_truoc, vat_sau (2 đốt, lò xo) | vat_ao_truoc, vat_ao_sau | Vạt áo dài tung bay. Linh hồn của áo cổ trang |
| dui_T/P → ong_chan_T/P | chan_T, chan_P | |

**Tổng 16 bộ phận** = 1 tờ bộ phận cho mỗi bộ áo.

**Xương phụ không vẽ** (ổ gắn hiệu ứng, §4):

| Ổ gắn | Xương |
| --- | --- |
| `O_TAY_P`, `O_TAY_T` | cổ tay |
| `O_LUNG` | ngực, phía sau |
| `O_CHAN` | gốc |
| `O_THAN` | ngực |
| `O_DAU` | đỉnh đầu |
| `O_VU_KHI` | bàn tay P (thay chấm `#FF00FF` cũ) |

**8 hoạt ảnh** (idle, run, attack, cast, hurt, die, meditate, ride):
- Claude Code dựng **một lần** trên bộ xương, bằng keyframe.
- Tốc độ 12 fps, có rung vạt áo / tóc bằng xương lò xo.
- **Tiêu chí:** đặt 3 nhân vật 3 phái chạy cạnh nhau thì động tác giống hệt, không giật. Chạy (run) có nhịp nhún 2 px, vạt áo bay theo hướng ngược.

## 3. Khuôn bộ phận `KHUON_NV` (cố định, cho AI vẽ theo)

- Claude Code dựng ở bước A0:
  - `khuon_nv.png`: người gỗ xám đứng **chữ A** (tay dang 20°, chân hơi mở), cao 64 px, nhìn 3/4 sang phải. Mỗi bộ phận tô một màu riêng.
  - `khuon_nv_bo_phan.png`: tờ 16 ô, mỗi ô có tên bộ phận, viền ô và **chấm khớp** (điểm nối xương).
- **AI vẽ:** đè lên khuôn, đúng dáng chữ A, **từng bộ phận nằm trong ô của nó**. Đợt 0, Gemini đã tự tách được bộ khung UI thành 9 mảnh, nên việc này nằm trong khả năng của AI.
- **Máy cắt:** `tools/cat_bo_phan.py` (Claude Code viết ở A0) cắt theo tọa độ ô của khuôn, chạy `khoa_style.py`, đặt pivot theo chấm khớp, rồi nạp vào Sprite Library: Category = bộ phận, Label = mã bộ áo.
- **Chỗ bị che** (thân sau cánh tay) phải vẽ đủ, vì tay sẽ xoay để lộ ra. Khuôn tách riêng từng bộ phận nên không có chỗ che.
- Nữ dùng cùng xương, khuôn `KHUON_NV_F` khác hình (vai hẹp, tóc dài).

## 4. Hiệu ứng ngoại hình theo trang bị (như NSO: nhẫn sáng tay, áo choàng bay)

Bảng `data/hieu_ung_ngoai_hinh.csv`: **điều kiện → ổ gắn → hiệu ứng**. Server gửi danh sách hiệu ứng đang bật trong gói ngoại hình (file 27); client gắn vào ổ.

- Hiệu ứng là **hạt + sprite lặp** (file 22 §2), không vẽ đè lên nhân vật.
- Áo choàng (lớp LUNG) là **bộ phận có 3 đốt xương lò xo**: chạy thì bay ra sau, đứng thì rủ.

| Ví dụ | Điều kiện | Ổ | Thấy gì |
| --- | --- | --- | --- |
| Vũ khí +8 | cường hóa ≥ 8 | `O_VU_KHI` | Lưỡi sáng nhẹ màu hệ (đã có `VFX_ENHANCE_GLOW_8`) |
| Vũ khí +16 | cường hóa ≥ 16 | `O_VU_KHI` + `O_TAY_P` | Sáng mạnh + hào quang nhỏ quanh tay (file 04 đã ghi) |
| Nhẫn bậc cao | nhẫn (NH) bậc ≥ 3 | `O_TAY_P` | Vòng sáng xoay quanh cổ tay, màu theo phẩm |
| Nhẫn gia tộc | đeo nhẫn gia tộc (lớp 2) | `O_TAY_T` | Ấn gia tộc phát sáng trên mu bàn tay |
| Áo choàng thời trang | mặc món lớp LUNG | `O_LUNG` | Vải bay theo xương + hạt rơi theo chủ đề |
| Đủ bộ trang bị | 6 món cùng bậc | `O_CHAN` | Vòng hào quang chân nhạt màu bậc |
| Hào quang thời trang | mặc món HAO_QUANG | `O_CHAN` / `O_THAN` | Như file 40 |
| Đột phá vừa xong | 10 phút sau khi lên tầng | `O_THAN` | Khí bốc lên nhẹ (khoe) |

- Mỗi nhân vật bật **tối đa 3 hiệu ứng** cùng lúc, theo thứ tự ưu tiên của bảng. Chế độ "Giảm hiệu ứng" (file 21) chỉ giữ hiệu ứng của bản thân.
- **Lớp 1 làm:** vũ khí +8, đủ bộ T1, đột phá vừa xong. Các dòng còn lại có sẵn dữ liệu, mở ở lớp 2 trở đi.

## 5. Quái, boss, NPC

- **Quái:** cũng ghép xương, theo 5 khuôn thân:
  - `KHUON_4_CHAN`: thỏ, sói, hổ;
  - `KHUON_2_CHAN`: khỉ, quỷ đá, người;
  - `KHUON_RAN`: rắn, rết;
  - `KHUON_BAY`: chim, dơi;
  - `KHUON_KHOI`: mộc tinh, hồn ma, slime.
  Mỗi khuôn có bộ hoạt ảnh riêng làm một lần. Mỗi con quái = 1 tờ bộ phận theo khuôn của nó. Quái tinh anh / thủ lĩnh vẫn dùng shader viền đỏ + phóng to (art_spec).
- **NPC:** dùng xương người, chỉ cần idle (thở) + 1 động tác đặc biệt nếu có.
- **Boss lớn** (128–192): khuôn riêng hoặc chọn khuôn gần nhất + phóng to.
- **Tọa kỵ, linh thú, thú truyện:** khuôn 4 chân / bay. Người ngồi trên tọa kỵ dùng hoạt ảnh `ride` của bộ xương người, gắn vào xương lưng tọa kỵ.

## 6. Ai làm gì

| Việc | Ai | Ghi chú |
| --- | --- | --- |
| Bộ xương, 8 hoạt ảnh người, 5 bộ hoạt ảnh quái, ổ gắn, hiệu ứng | Claude Code | Một lần, ở A0 – M2 |
| Khuôn + tờ khuôn bộ phận | Claude Code | Ở A0 |
| Vẽ tờ bộ phận từng bộ áo / quái / NPC | Gemini (ảnh tĩnh) | Claude Code viết sẵn file yêu cầu `docs/yeu_cau_gemini/*.md`. Khách hàng gửi kèm ảnh khuôn, rồi bỏ zip kết quả vào `ref/` và gõ "Cập nhật asset" |
| Cắt, khóa style, chấm, nạp | Claude Code | `cat_bo_phan.py` + `khoa_style.py` |
| PixelLab | **Không bắt buộc** | Chỉ thử cho tileset nếu tiện |

## 7. Rủi ro và tiêu chí dừng

- **Pixel "trôi" khi xoay** (bộ phận xoay góc lẻ thì pixel lăn tăn):
  - Đã bật Upscale Render Texture.
  - Giới hạn góc xoay tay ±60°.
  - Động tác mạnh (chém) dùng thêm **đổi ảnh bàn tay / tay áo** ở frame đỉnh (Sprite Swap từng frame, Unity hỗ trợ).
  - **Mốc kiểm ở A0:** quay 10 giây 3 nhân vật chạy + chém. Nếu pixel trôi lộ rõ thì chuyển sang **phương án dự phòng** và ghi vào TU_QUYET.
- **Phương án dự phòng: ghép bộ phận theo frame, không xoay** (kiểu NSO).
  - Mỗi động tác là vài tư thế bộ phận vẽ sẵn: thân 6, chân 6, đầu 2.
  - Ghép theo bảng lệch.
  - AI vẽ thêm khoảng 10 ảnh nhỏ tĩnh mỗi bộ áo.
  - Vẫn không phải vẽ frame liền mạch.
- **AI vẽ bộ phận không khớp chấm khớp:** máy so vị trí chấm, lệch > 2 px thì trượt, ghi danh sách vẽ lại.
