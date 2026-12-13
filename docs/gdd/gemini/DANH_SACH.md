# Danh sách yêu cầu vẽ gửi Gemini (sinh bởi `tools/v12/gen_yeu_cau_gemini.py`)

> Thứ tự gửi: lớp 1 trước, trong lớp theo số thư mục (1 nhân vật → 12 khác). Mỗi file = 1 lần gửi, **cùng một cuộc trò chuyện Gemini** cho cả đợt.
> Mở cuộc trò chuyện mới thì đính kèm lại 3 ảnh mẫu chuẩn: `mau_chuan/phong_cach_kim.png`, `phong_cach_phong_lang.png`, `tham_khao_goc_map.jpg`.
> **Nhóm 1, 3, 4, 5, 6 cần ảnh khuôn**: Claude Code làm ở bước A0 (lớp 1) và chép ra `ref/khuon/` để anh đính kèm. Chưa có khuôn thì gửi nhóm 2, 7, 8, 9, 10, 11 trước.
> Nhận zip kết quả → bỏ vào `ref/` → gõ "Cập nhật asset". Khách hàng không phải chấm ảnh.

| Lớp | Nhóm | Số ảnh | Số lần gửi | Thư mục |
| --- | --- | --- | --- | --- |
| 1 | 1_nhan_vat | 19 | 10 | `gemini/lop1/1_nhan_vat/` |
| 1 | 2_vu_khi | 9 | 2 | `gemini/lop1/2_vu_khi/` |
| 1 | 3_quai | 10 | 3 | `gemini/lop1/3_quai/` |
| 1 | 4_boss | 3 | 1 | `gemini/lop1/4_boss/` |
| 1 | 5_npc | 85 | 15 | `gemini/lop1/5_npc/` |
| 1 | 6_toa_ky | 18 | 6 | `gemini/lop1/6_toa_ky/` |
| 1 | 7_icon | 302 | 26 | `gemini/lop1/7_icon/` |
| 1 | 8_tileset | 4 | 4 | `gemini/lop1/8_tileset/` |
| 1 | 9_vat_the_map | 82 | 14 | `gemini/lop1/9_vat_the_map/` |
| 1 | 10_ui | 16 | 2 | `gemini/lop1/10_ui/` |
| 1 | 11_vfx_hat | 8 | 8 | `gemini/lop1/11_vfx_hat/` |
| 2 | 1_nhan_vat | 60 | 30 | `gemini/lop2/1_nhan_vat/` |
| 2 | 2_vu_khi | 11 | 2 | `gemini/lop2/2_vu_khi/` |
| 2 | 3_quai | 18 | 5 | `gemini/lop2/3_quai/` |
| 2 | 4_boss | 13 | 4 | `gemini/lop2/4_boss/` |
| 2 | 5_npc | 18 | 3 | `gemini/lop2/5_npc/` |
| 2 | 6_toa_ky | 44 | 15 | `gemini/lop2/6_toa_ky/` |
| 2 | 7_icon | 182 | 16 | `gemini/lop2/7_icon/` |
| 2 | 9_vat_the_map | 82 | 14 | `gemini/lop2/9_vat_the_map/` |

**Tổng:** 984 ảnh, 180 lần gửi. 117 VFX / hào quang không gửi Gemini: Claude Code dựng trong Unity từ 8 bộ hạt `VFX_HAT_*` (art_bible_lop2.md §3).
