# Art design lớp 1–2 – Tán Tu (13/12/2026, Q108)

> **Tạo hình** cho Gemini vẽ và Claude Code dựng. Đọc cùng `art_bible_lop1.md` (luật kỹ thuật, bảng chấm C1–C12), `art_bible_lop2.md`, `nhan_vat_ghep_xuong.md`, `mau_chuan/`. Mô tả từng asset: `data/asset_list.csv`; yêu cầu soạn sẵn: `gemini/`.
> Mọi chi tiết lấy từ dữ liệu (`sect.csv`, `outfit.csv`, `mob.csv`, `boss.csv`, `npc.csv`, `map_thong_so_lop*.csv`) – sửa dữ liệu trước, file này sinh lại.

## 1. Năm phái – nhận ra từ xa chỉ qua dáng và màu

| Phái | Lớp | Dáng | Vũ khí (ổ `O_VU_KHI`) | Màu chủ | Màu VFX hệ |
| --- | --- | --- | --- | --- | --- |
| Thiên Phong Kiếm Tông (KIM) | 1 | kiếm khách áo trắng bạc, cổ áo đứng, bao kiếm sau lưng | Kiếm | #D8DEE6 trắng bạc, #5A6B7A ánh thép, #E8C547 viền | `#E8C547` |
| Hậu Thổ Tông (THO) | 2 | võ tăng áo nâu vàng, giáp ngực đá, tay quấn vải | Chùy + thuẫn | #A0703C nâu đất, #D9B26F vàng đất, #6E6A63 đá | `#A0703C` |
| Xích Viêm Môn (HOA) | 1 | võ sĩ áo đỏ đen, tay áo xắn, găng lửa | Hộ thủ | #C8372D đỏ, #2B2523 đen, #F28C28 cam lửa | `#F0533A` |
| Huyền Băng Cung (THUY) | 1 | nữ/nam tu áo lam băng, tay áo dài như nước, quạt ngọc | Quạt ngọc | #BFE3F2 lam băng, #1F6FB2 lam đậm, #FFFFFF | `#3FA9F5` |
| Thanh Mộc Cốc (MOC) | 2 | dược sư áo xanh lục, khăn lá, túi thuốc bên hông | Trượng gỗ | #4CAF50 lục, #2E7D32 lục đậm, #D9B26F túi thuốc | `#4CAF50` |

**Bậc trang phục** (mọi phái, `outfit.csv`): T0 áo vải thô chung · T1 (Ngưng Khí) áo trơn màu phái · T2 (Trúc Cơ) thêm viền phụ, đai khóa kim loại, họa tiết hệ ở vạt · T3 (Kết Đan) áo dài tay rộng nhiều lớp, vai giáp nhẹ / khăn choàng · T8 tông bào chân truyền (lễ phục, từ Kết Đan). **Bậc cao hơn thêm chi tiết, không đổi màu chủ.**

Lớp 1 vẽ T0–T2 cho Kim, Hỏa, Thủy. Lớp 2 vẽ T1–T3 + T8 cho Thổ, Mộc và T3 + T8 cho 3 phái cũ.

## 2. Quái lớp 1–2 (ghép xương theo khuôn loài)

| Mã | Lớp | Tên | Hệ | Khuôn | Tạo hình |
| --- | --- | --- | --- | --- | --- |
| `MOB_001` | 1 | Thỏ hoang | NONE `#9A948A` | KHUON_4_CHAN | Thỏ nâu tai dài, nhảy lóc cóc |
| `MOB_002` | 1 | Sói xám con | NONE `#9A948A` | KHUON_4_CHAN | Sói nhỏ lông xám, đuôi cụp |
| `MOB_003` | 1 | Linh Hầu | MOC `#4CAF50` | KHUON_2_CHAN | Khỉ lông vàng cầm cành trúc |
| `MOB_004` | 1 | Thanh Xà | MOC `#4CAF50` | KHUON_RAN | Rắn xanh lá dài khoảng 1 ô |
| `MOB_005` | 1 | Mộc Tinh | MOC `#4CAF50` | KHUON_KHOI | Gốc cây nhỏ biết đi, mắt vàng |
| `MOB_006` | 1 | Vụ Phong | KIM `#E8C547` | KHUON_BAY | Ong độc to bằng nắm tay, cánh mờ sương |
| `MOB_007` | 1 | Phong Lang | KIM `#E8C547` | KHUON_4_CHAN | Sói đen mắt xanh, lông bay như gió |
| `MOB_008` | 1 | Thạch Quỷ | THO `#A0703C` | KHUON_2_CHAN | Quỷ đá thấp lùn, tay to |
| `MOB_009` | 1 | U Hồn | THUY `#3FA9F5` | KHUON_KHOI | Hồn ma trắng mờ trôi lơ lửng |
| `MOB_010` | 1 | Cốt Ưng | KIM `#E8C547` | KHUON_BAY | Chim ưng xương trắng |
| `MOB_011` | 2 | Thanh Thạch Hầu | THO `#A0703C` | KHUON_2_CHAN | Khỉ đá xanh lớn |
| `MOB_012` | 2 | Nham Thử | THO `#A0703C` | KHUON_4_CHAN | Chuột đá to như chó, răng sắc |
| `MOB_013` | 2 | Huyết Nha Ngưu | HOA `#F0533A` | KHUON_4_CHAN | Trâu đỏ sừng cong, mắt đỏ |
| `MOB_014` | 2 | Sa Mạc Yêu | HOA `#F0533A` | KHUON_4_CHAN (thêm đốt đuôi 3 xương) | Bọ cạp cát lớn, đuôi phát sáng đỏ |
| `MOB_015` | 2 | Khô Lâu Binh | KIM `#E8C547` | KHUON_2_CHAN | Bộ xương cầm giáo gỉ |
| `MOB_016` | 2 | Thi Nha | THUY `#3FA9F5` | KHUON_BAY | Quạ đen to, mắt đỏ, bay thấp |
| `MOB_017` | 2 | Độc Giải | THUY `#3FA9F5` | KHUON_4_CHAN (thân dẹt, 2 càng thay chân trước) | Cua độc tím mai gai |
| `MOB_018` | 2 | Yêu Xà | MOC `#4CAF50` | KHUON_RAN (2 đầu) | Rắn hai đầu xanh tím |
| `MOB_019` | 2 | Xà Nhân | THUY `#3FA9F5` | KHUON_2_CHAN (thân dưới là đuôi rắn: xương đuôi KHUON_RAN) | Người nửa rắn cầm đinh ba |
| `MOB_020` | 2 | Thạch Mãng | THO `#A0703C` | KHUON_RAN | Trăn đá to cuộn tròn |
| `MOB_021` | 2 | Hỏa Linh | HOA `#F0533A` | KHUON_KHOI | Đốm lửa có mặt, bay lượn |
| `MOB_022` | 2 | Nham Tương Thú | HOA `#F0533A` | KHUON_4_CHAN | Thú dung nham bốn chân, lưng nứt sáng |
| `MOB_023` | 2 | Thủy Quái | THUY `#3FA9F5` | KHUON_2_CHAN | Quái cá đứng hai chân cầm giáo |
| `MOB_024` | 2 | Long Quy | THUY `#3FA9F5` | KHUON_4_CHAN (mai = thân, chân ngắn) | Rùa lớn mai có vằn rồng |
| `MOB_DUHON` | 2 | Du Hồn | THUY `#3FA9F5` | KHUON_KHOI | Hồn ma tím mờ có đuôi khói, mắt trắng (biến thể đổi màu U Hồn MOB_009) |
| `MOB_HACPHONG` | 2 | Hắc Phong Linh | KIM `#E8C547` | KHUON_KHOI | Xoáy gió đen có lõi sáng tím, bay thấp (khuôn KHUON_KHOI) |
| `MOB_V01_A` | 2 | Quỷ Thôn Dân | THO `#A0703C` | KHUON_NV | Dân làng quỷ hóa, da xám, mắt lửa xanh (KHUON_NV, đồ rách) |
| `MOB_V01_B` | 2 | Quỷ Khuyển | MOC `#4CAF50` | KHUON_4_CHAN | Chó làng quỷ hóa, lông xơ, mắt xanh (KHUON_4_CHAN) |

Luật: "đáng sợ dễ thương" – mắt to, dáng tròn, không máu me. Tinh anh / thủ lĩnh dùng chính tờ bộ phận của quái + shader viền đỏ + phóng to 1,3 / 1,6 lần (`art_spec.csv`). Mỗi map một cặp quái, màu hợp tileset của map.

## 3. Boss lớp 1–2

| Mã | Lớp | Tên | Hệ | Tạo hình (khuôn trong ngoặc) |
| --- | --- | --- | --- | --- |
| `BOSS_B101` | 1 | Sư huynh ký danh tham đan | HOA | Đệ tử áo nâu bạc màu, mặt gian, đeo hồ lô thuốc lớn bên hông (KHUON_NV) |
| `BOSS_B102` | 1 | Yêu lang Hậu Sơn | MOC | Sói xám to gấp 2, bờm gió xanh (KHUON_4_CHAN phóng to) |
| `BOSS_B103` | 1 | Đệ tử Huyền Đạo Tông | KIM | Đệ tử áo lam đậm viền trắng, kiếm dài, cờ Huyền Đạo sau lưng (KHUON_NV) |
| `BOSS_B201` | 2 | Đằng Lệ (đích tôn Đằng gia) | HOA | Công tử áo gấm đỏ thêu kim, quạt sắt, kiêu ngạo (KHUON_NV) |
| `BOSS_B202` | 2 | Thi vương Thi Âm Tông | THUY | Xác vương khô quấn vải đen, mũ miện xương, móng dài tím (KHUON_HON_THUONG) |
| `BOSS_B203` | 2 | Du Hồn Vương | THUY | Hồn ma khổng lồ tím đen, thân là trăm du hồn quấn vào nhau (KHUON_KHOI phóng to) |
| `BOSS_B204` | 2 | Tướng quân Hỏa Phần / Tuyên Vũ | NONE | Tướng giáp nặng; Hỏa Phần giáp đỏ cam lửa, Tuyên Vũ giáp lam bạc mây (KHUON_NGUOI_LON, 2 bộ màu) |
| `BOSS_B205` | 2 | Hỏa Thú lão tổ | HOA | Thú lửa bốn chân to như nhà, lưng nứt dung nham, bờm lửa (KHUON_THU_LON) |
| `BOSS_B206` | 2 | Mắt trận Tỏa Quốc Đại Trận | THO | Cột trận đá vàng nâu khắc trận văn, quả cầu sáng xoay ở đỉnh (vật thể, không di chuyển) |
| `BOSS_B207` | 2 | Bóng lão tổ truy sát | NONE | Bóng người khổng lồ màu khói đen, mắt đỏ, nửa trong suốt (KHUON_NGUOI_LON, shader bóng) |
| `BOSS_B301` | 2 | Chưởng môn Đấu Tà Phái | HOA | Lão ma áo đen huyết văn, tay phải đỏ máu, áo choàng xương (KHUON_NGUOI_THUONG) |
| `BOSS_B302` | 2 | Ma hồn kiếm linh | KIM | Hồn ma đầu to mặt hề trên thanh kiếm gãy lơ lửng (KHUON_HON_THUONG) |
| `BOSS_B303` | 2 | Đảo chủ hải yêu | THUY | Người cá khổng lồ đuôi rắn biển, cầm đinh ba san hô, vương miện vỏ sò (KHUON_THU_LON) |
| `BOSS_B304` | 2 | Bát Cực Ma Quân (hình chiếu truy sát) | NONE | Ma tu khổng lồ tám tay hư ảnh, áo choàng đen, chỉ hiện nửa người trên (KHUON_NGUOI_LON) |
| `BOSS_B305` | 2 | Khôi lỗi Thổ Hành | THO | Khôi lỗi đất đá cao 3 ô, khớp nối trận văn vàng (KHUON_KHOI_LOI_THUONG) |
| `BOSS_B306` | 2 | Trận linh Cấm Chế Sơn | KIM | Linh thể trong suốt hình người ngồi thiền, quanh thân 8 trận kỳ xoay (KHUON_KHOI_LOI_THUONG) |

Boss = khuôn có sẵn (`BOSS_KHUON_*`) + đổi màu + 1–2 phụ kiện (`asset_list` `BOSS_V11_*`). Cỡ 128–192 px. Độ tàn khốc theo mức phim (Q97): không máu me, không xác.

## 4. NPC

- Dùng xương người + tờ bộ phận rút gọn 8 ô; chỉ cần thở + 1 động tác. Chân dung 64×64 cho khung hội thoại.
- NPC tông môn mặc tông bào màu phái; NPC trạm bãi mặc đồ thường, có 1 chi tiết nghề (búa, giỏ thuốc, lưới cá…). Mô tả từng NPC: cột `_ngoai_hinh` của `npc.csv`.
- Nhân vật truyện có tên (Đằng Lệ, Đằng Hóa Nguyên, lão quái Nội Hải…): **không vẽ giống phim** (Q51); chỉ theo mô tả chữ.

## 5. Map, vật thể, tileset

- Bảng vẽ từng map: `map_thong_so_lop1.csv`, `map_thong_so_lop2.csv` (tileset, 5 màu chủ đạo, lớp phủ, landmark, tile cần vẽ, không khí).
- 4 bộ tileset: `TS_DQ` đồng quê – rừng, `TS_ND` núi đá – hang, `TS_DL` đầm lầy – hoang mạc – núi lửa – biển, `TS_TM` tông môn – thành.
- Màu tileset, kiến trúc, vật thể: 40 màu + 6 màu môi trường.

## 6. VFX

- Màu theo hệ (bảng §1) và luật Q51. Gemini chỉ vẽ **8 bộ hạt** `VFX_HAT_*`; Claude Code dựng mọi VFX chiêu / hệ thống / hào quang bằng Particle System từ các hạt đó (`art_bible_lop2.md` §3).
- Vòng cảnh báo đỏ `#FF3B3B` chỉ cho quái / boss. Hồng Lôi: sét đỏ `#C8372D` lõi trắng.
