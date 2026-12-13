---
name: tt-nhan-vat-ghep-xuong
description: Làm nhân vật, bộ áo, quái, NPC, tọa kỵ theo hệ ghép xương (Q105): bộ xương, 8 hoạt ảnh, khuôn bộ phận, cắt tờ bộ phận, Sprite Library, hiệu ứng gắn ổ xương. Dùng ở bước A0 và mỗi khi có bộ áo / quái mới.
---
# Nhân vật ghép xương

Nguồn thiết kế bắt buộc: `docs/gdd/nhan_vat_ghep_xuong.md`, `docs/gdd/art_bible_lop1.md` (+ `art_bible_lop2.md` khi có), `docs/gdd/data/hieu_ung_ngoai_hinh.csv`.
**Không vẽ frame, không dùng PixelLab cho hoạt ảnh** (Q105).

## A. Làm một lần (bước A0)
1. Unity: package **2D Animation**, **2D PSD Importer không cần**. Bật **Pixel Perfect Camera** (Assets PPU 64, Upscale Render Texture = bật, ref 640×360 → hiển thị 1280×720).
2. Dựng bộ xương người đúng bảng §2 (tên xương giữ nguyên tiếng Việt không dấu: `goc`, `hong`, `nguc`, `co`, `dau`, `toc_sau_1/2`, `vai_T/P`, `khuyu_T/P`, `co_tay_T/P`, `vat_truoc_1/2`, `vat_sau_1/2`, `dui_T/P`, `ong_chan_T/P`) + 7 ổ gắn (`O_TAY_P`, `O_TAY_T`, `O_LUNG`, `O_CHAN`, `O_THAN`, `O_DAU`, `O_VU_KHI`).
3. 8 hoạt ảnh keyframe trên xương, 12 fps: idle, run, attack, cast, hurt, die, meditate, ride. Xoay tay ≤ ±60°. Tóc, vạt áo dùng xương lò xo.
4. Vẽ khuôn: `client/Assets/Art/Khuon/khuon_nv.png` (người gỗ xám chữ A, cao 64 px trong 96×96, mỗi bộ phận 1 màu) và `khuon_nv_bo_phan.png` (lưới 4×4 ô 48×48, mỗi ô tên bộ phận + chấm khớp đỏ `#F0533A`). Ghi tọa độ ô vào `tools/khuon_nv.json`. Làm tương tự 6 khuôn còn lại: `khuon_nv_f_bo_phan.png` (nữ), `khuon_4_chan_bo_phan.png`, `khuon_2_chan_bo_phan.png`, `khuon_ran_bo_phan.png`, `khuon_bay_bo_phan.png`, `khuon_khoi_bo_phan.png`. **Chép cả 7 ảnh khuôn ra `ref/khuon/`** – đó là ảnh khách hàng đính kèm khi gửi các file trong `docs/gdd/gemini/` nhóm 1, 3, 4, 5, 6.
5. Viết `tools/cat_bo_phan.py`: cắt tờ bộ phận theo `khuon_nv.json` → chạy `tools/khoa_style.py` → đặt pivot theo chấm khớp → xuất PNG từng bộ phận + file `.json` cho importer Unity (Sprite Library: Category = bộ phận, Label = mã bộ áo).
6. **Mốc dừng A0:** quay 10 giây 3 nhân vật xám khác màu chạy + chém cạnh nhau. Pixel trôi lộ rõ → chuyển phương án dự phòng §7 (ghép tư thế theo frame), ghi `docs/TU_QUYET.md`.

## B. Mỗi bộ áo / quái mới
1. Tra `asset_list.csv`: cột `frame` = `to_bo_phan`, khuôn ở cột mô tả (`KHUON_NV`, `KHUON_4_CHAN`, `KHUON_2_CHAN`, `KHUON_RAN`, `KHUON_BAY`, `KHUON_KHOI`).
2. Yêu cầu vẽ **đã soạn sẵn** ở `docs/gdd/gemini/lop<N>/<nhóm>/lan_XX.md` (danh sách: `docs/gdd/gemini/DANH_SACH.md`). Báo khách hàng đúng tên file cần gửi. Chỉ tự viết yêu cầu mới (skill `tt-asset-gemini`) khi asset không có trong đó.
3. Nhận ảnh qua lệnh "Cập nhật asset" → `python tools/cat_bo_phan.py ref/asset/<đợt>/<asset_id>.png` → nạp Sprite Library.
4. Kiểm: chấm khớp lệch > 2 px thì trượt; đặt cạnh bộ áo chuẩn chạy cùng hoạt ảnh.

## C. Hiệu ứng ngoại hình
- Đọc `hieu_ung_ngoai_hinh.csv` (điều kiện → ổ → VFX). Server gửi danh sách hiệu ứng trong gói ngoại hình (file 27); client gắn prefab vào ổ.
- Tối đa 3 hiệu ứng / nhân vật theo cột ưu tiên. Lớp 1 làm 3 dòng `lop = 1`.

## Không được
- Không sửa bộ xương sau khi đã có bộ áo thật (mọi bộ áo hỏng theo). Cần thêm xương → chỉ **thêm**, không đổi tên / không đổi gốc.
