# 38 – Luật ba lăng kính: art, dev, người chơi

> **v9:** thêm luật art `FAS_MASK`, `FAS_WEAPON`, `FAS_BACK`, `FAS_HAIR`, `VFX_COMBO` và luật dev `PAPERDOLL`, `CONTENT_PACK`, `COMBO`, `VFX_SPEC`. Câu 7 của mọi thẻ có phần 'Bỏ … thì: …' sinh từ đồ thị tham chiếu (`bo_di_mat_gi.csv`, LT14).
>
> Mở rộng file 34. Thẻ tồn tại từ v8 có **12 câu + 2 mã luật**: câu 11 'về lâu dài được gì', câu 12 'chơi cùng ai', `art_id` (luật vẽ), `dev_id` (luật code). Công cụ kiểm tra chặn thiếu (LT7–LT13).

## 1. Mười hai câu

| # | Câu | Ai cần | Ví dụ đạt |
| --- | --- | --- | --- |
| 1–10 | Như file 34 | Cả đội | |
| 11 | Về lâu dài người chơi được gì, dùng tới khi nào, có lỗi thời không | Người chơi, marketing | 'Còn cần tới cấp 10 hệ DAO_PHAPBAO (level 60); không lỗi thời giữa chừng – giữ lại đừng bán' |
| 12 | Chơi một mình, đội, tông, gia tộc, server, đạo lữ hay tùy chọn | Người chơi, dev ghép đội | Boss thế giới = SERVER; Tông chiến = TONG |
| art_id | Vẽ theo luật nào (art_spec.csv) | Art | ICON_ITEM |
| dev_id | Code theo luật nào (dev_spec.csv) | Dev | ITEM_USE |

Phân bố câu 12 hiện tại: MOT_MINH 784, TUY_CHON 185, TONG 113, DOI 34, SERVER 26, DAO_LU 6, GIA_TOC 3.

## 2. Luật art – vẽ cái gì, cỡ nào, đúng mẫu nào

Quy trình: tìm `art_id` của thẻ → đọc dòng `art_spec` → lấy ảnh mẫu ở `art_ref.csv` → sinh bằng PixelLab theo prompt trong `asset_list.csv` → ép palette → so với mẫu theo cột 'Cách kiểm' → đạt mới nhập dự án. **Ảnh đầu tiên được duyệt của mỗi nhóm trở thành mẫu chuẩn** cho cả nhóm (ghi vào `art_ref.csv`).

| art_id | Loại | Kích thước | Khung hình | Mẫu chuẩn | PixelLab | Đúng khi | Trả về khi |
| --- | --- | --- | --- | --- | --- | --- | --- |
| CHR_BODY | Thân gốc ghép lớp (2 giới) – trang phục là lớp AO riêng (file 40) | Khung 96×96, nhân vật cao 64 px, đầu ≈ 1/2,5 chiều cao | idle4, run6, attack4, cast6, hurt2, die4, meditate2, ride2 | REF_CHR (CHR_KIM_M_T1 – nhân vật mẫu đã duyệt) | Create Character → Animate; đuôi prompt chung file 22 mục 4; ép palette | Đặt cạnh REF_CHR cùng cỡ: chiều cao lệch ≤ 2 px, cùng độ dày viền, cùng góc nhìn; đọc được phái từ màu trong 1 giây; bậc kiểu ACC/RECOLOR (outfit.csv kieu_ve) phải giữ đúng dáng bộ gốc (cột goc) | Cao/thấp hơn mẫu > 2 px; viền đen tuyệt đối; nhìn chính diện; màu ngoài palette; vũ khí vẽ dính vào tay (phải là lớp riêng) |
| CHR_AO | Trang phục cảnh giới (lớp AO, 41 bộ theo outfit.csv) | 96×96, cùng khung xương CHR_BODY | Đủ 8 animation như CHR_BODY (cùng số frame từng cái) | REF_CHR | Edit Image/Animate từ sprite gốc để giữ dáng | Mặc lên mọi phái không lòi trang phục gốc; giữ silhouette nhận ra được | Lệch khung xương; thiếu animation; che mất vũ khí |
| CHR_FASHION | Thời trang sự kiện (lớp phủ) | 96×96, cùng khung xương CHR_BODY | Đủ 8 animation như CHR_BODY (cùng số frame từng cái) | REF_CHR | Edit Image/Animate từ sprite gốc để giữ dáng | Mặc lên mọi phái không lòi trang phục gốc; giữ silhouette nhận ra được | Lệch khung xương; thiếu animation; che mất vũ khí |
| OVERLAY_DAO | Lớp hiệu ứng hệ đạo (pháp bảo bay, trận đồ, phân thân, vòng thần thức) | Pháp bảo 16–32 px; trận đồ 128–320 px; vòng thần thức theo bán kính | Lặp 6–8 frame | REF_VFX (VFX_SKL_KIM_A05) | Create Image (no background) + tự tạo frame | Nhìn rõ trên nền sáng và tối; không che tên và thanh máu | Che nhân vật; độ sáng chói hơn VFX kỹ năng A08 |
| PHAP_TUONG | Pháp tướng / cánh sau lưng | 128×128, nằm sau nhân vật | Lặp 6 frame (vỗ cánh/xoay) | REF_CHR | Create Image → Animate | Không vượt khung 128; không che mặt người đứng sau | Cánh kiểu phương Tây lông vũ trắng (trừ COS_PT_4); quá chói |
| AURA | Hào quang chân/thân, vệt di chuyển, phụ kiện cầm tay | Chân 96×32; thân hạt trong 96×96; vệt 32×32 mỗi hạt | Lặp 8 frame | REF_AURA (HQ đầu tiên được duyệt) | Create Image (no background) | Tắt được ở cài đặt người xem; không nhấp nháy > 3 lần/giây | Nhấp nháy mạnh (gây khó chịu); che chân quái |
| NAMEPLATE | Khung tên, hiệu ứng tên, danh hiệu, khung chat, huy hiệu chức vị | Danh hiệu 64×16; khung tên co giãn 9-slice; huy hiệu 16×16 | Tĩnh hoặc 8 frame (bậc 4–6) | REF_UI (khung UI chuẩn file 22) | Vẽ tay hoặc Create Image cỡ nhỏ | Chữ tiếng Việt có dấu đọc được ở 1080p | Mất dấu tiếng Việt; khung che tên người khác |
| MOUNT | Tọa kỵ, phi kiếm | 128×96 | idle4, run6 | REF_MOUNT (MNT_001 khi duyệt) | Create Character (quadruped) → Animate | Nhân vật ngồi đúng điểm, chân không xuyên | Sai tỉ lệ so với nhân vật 64 px |
| MOB | Quái thường/tinh anh/thủ lĩnh | 64 / 96 / 128 theo cỡ; tinh anh, thủ lĩnh dùng shader (viền đỏ, phóng to), không vẽ thêm | idle4, run6, attack4, hurt2, die4 | REF_MOB (MOB_001 khi duyệt) | Create Character → Animate | Nhận ra loài trong 1 giây; cùng độ chi tiết với REF_CHR | Chi tiết quá nhỏ ở 64 px; vẽ riêng bản tinh anh |
| BOSS | Boss | 192 hoặc 256 | idle4, run6, attack6 mỗi chiêu, hurt2, die8, phase (đổi pha) 6 | REF_BOSS (BOSS_001 khi duyệt) | Create Character (khung lớn) → Animate từng chiêu | Mọi chiêu vùng có vòng cảnh báo đỏ riêng (VFX), đổi pha nhìn thấy được | Chiêu không có tư thế báo trước (telegraph) ≥ 0,5 giây |
| NPC | NPC | 96×96; chân dung 64×64 cho hội thoại | idle4 (NPC đặc biệt thêm 1 hoạt ảnh) | REF_CHR | Create Character → Animate idle | Khớp mô tả _ngoai_hinh trong npc.csv từng chi tiết chính | Thiếu đạo cụ chính đã mô tả (gậy, gùi, chuông…) |
| ICON_ITEM | Icon vật phẩm, nguyên liệu, trang bị, tiền | Vẽ 32×32, hiển thị 64×64 | 1 | REF_ICON (ICO_PIL_HP_1 khi duyệt) | Create Image 32 px | Đọc ra món gì ở 64 px trên điện thoại | Chữ trong icon; nền không trong suốt |
| ICON_SKILL | Icon kỹ năng | Vẽ 32×32, hiển thị 64×64 (sửa thẻ cũ ghi 48 px) | 1 | REF_ICON | Create Image | Phân biệt được 8 chiêu cùng phái | 2 chiêu cùng phái giống nhau |
| ICON_BUFF | Icon trạng thái | 16×16 | 1 | REF_ICON | Vẽ tay | Đọc được ở 16 px | Chi tiết thừa |
| TILE_GROUND | Tileset nền phẳng (instance, sân) | Ô 64×64; 4 biến thể nền; autotile 47 ô | Nước 4 frame | REF_TILE (tileset map demo đã dựng) | Create Tiles Pro (không Terrain height) | Không lộ đường nối lặp | Lặp rõ thành ô vuông |
| TILE_CLIFF | Tileset nhiều tầng cao (cliff, dốc, cầu, đảo) | Ô 64×64; mặt vách cao 1 ô cho mỗi bậc | Nước/dung nham 4 frame | REF_TILE (map demo nhiều tầng đã dựng) | Create Tiles Pro + Terrain height; số tầng theo map_brief.so_tang | Đúng số tầng, đảo, lối nối tầng như map_brief; khu quái đúng tầng spawn.tang | Vách thẳng tắp một chiều; tầng không có lối lên; khu quái nằm trên tầng không đi được |
| TONG_BUILDING | Kiến trúc tông môn (điện, lò, cổng, trận nhãn) | Bội số 64 px theo khu sect_zone.w×h | Tĩnh; trận nhãn/lò lặp 8 frame | REF_TILE | Create Image (top-down) từng công trình; ghép vào tileset tông | Mỗi khu nhận ra chức năng từ xa (lò, giá sách, trận đồ…) | 5 tông dùng cùng một kiểu nhà chỉ đổi màu |
| VFX_SKILL | VFX kỹ năng | 64–384 (kich_thuoc_o × 64) | Theo frame_trung + 4 | REF_VFX | Create Image + frame | Đúng kích thước vfx_spec.kich_thuoc_o (ô × 64 px, khớp tile 64×64); màu hệ phái; vùng sát thương thật bằng hoặc nhỏ hơn hình | VFX to hơn vùng trúng; dùng đỏ #FF3B3B (dành riêng cảnh báo quái); thiếu frame trúng đúng frame_trung |
| VFX_SYSTEM | VFX hệ thống (đột phá, kiếp, rơi đồ) | 64–192 | Theo file 22 mục 2.2 | REF_VFX | Create Image + frame | Khớp bảng file 22 mục 2.2 | Thiếu frame |
| UI_PANEL | Màn UI, thẻ hoạt động, popup | 9-slice theo file 22 mục 3 | Tĩnh | REF_UI | Vẽ tay/Figma | Chữ ≥ 24 px ở 1080p; nút ≥ 88 px | Nút nhỏ hơn ngón tay; chữ tràn |
| UI_HUD | HUD (thanh, nhiệm vụ, mũi tên) | Theo file 11 | Mũi tên lặp 4 frame | REF_UI | Vẽ tay | Không che giữa màn | Che nhân vật |
| CUTSCENE | Ảnh chương, chân dung hội thoại | Ảnh chương 640×360; chân dung 64×64 | Tĩnh | REF_CHR | Create Image | Nhân vật/NPC trong ảnh khớp sprite | Phong cách khác sprite (vẽ mịn, không pixel) |
| DECO_PROP | Đạo cụ trang trí theo mùa | 32×32 tới 64×96 | 1 frame (đèn, cờ: 4 frame lặp) | REF_TONG_BUILDING | Create Image → ép palette | Đặt vào DECO_SLOT không che lối đi; đọc ra chủ đề trong 1 giây | Che cửa NPC, che cổng map; quá 96 px cao |
| DECO_LUT | Bảng màu và hạt thời tiết theo mùa | LUT 256×16; hạt 8×8 | Hạt 4–6 frame | – | Không | Màu lệch nhẹ (≤ 15% sắc độ) để UI vẫn đọc được | Đổi màu cảnh báo đỏ của quái; hạt che chữ |
| FAS_MASK | Mặt nạ (lớp MAT_NA) | 24×24 | 1 frame | REF_CHR (mặt CHR_KIM_M_T1) | Create Image 24×24 → ép palette | Đặt lên 8 hoạt ảnh không lệch khỏi mặt; không che tên | Rộng quá 24 px che tai/tóc; vẽ cả đầu |
| FAS_WEAPON | Ngoại hình vũ khí (lớp VU_KHI) | 48×48 | 1 frame (vũ khí phát sáng: 4 frame lặp) | REF_WEAPON_<PHÁI> (vũ khí bậc 1 của phái) | Create Image → ép palette | Đúng loại vũ khí phái (kiếm/chùy/găng/quạt/trượng); dài ±4 px so với mẫu | Sai loại vũ khí; vẽ dính tay |
| FAS_BACK | Đeo lưng (lớp LUNG) | 48×48 | 6 frame lặp | REF_CHR | Create Image → Animate 6 frame | Không vượt khung 96 khi ghép; không che mặt | Rộng hơn 48 px; che vũ khí |
| FAS_HAIR | Mũ/tóc/khăn (lớp TOC) | 32×32 | 1–3 frame | REF_CHR | Create Image → ép palette | Che hết tóc gốc; không lệch khi chạy | Lộ tóc gốc ra ngoài mũ |
| VFX_COMBO | VFX phản ứng phối hợp chiêu | 48×48 | 6 frame 15 fps | REF_VFX | Create Image + frame | Nhìn ra trong 0,2 giây giữa đám đông; chữ tên phản ứng đọc được | To hơn 2 ô; trùng màu cảnh báo đỏ của quái |

Ảnh mẫu (`art_ref.csv`) – Claude Code điền đường dẫn thật ở bước T1 (file 28):

| Mã | Cho luật | Mô tả | Trạng thái |
| --- | --- | --- | --- |
| REF_CHR | CHR_BODY | Nhân vật mẫu đã duyệt (CHR_KIM_M_T1 theo asset_list) – chuẩn cho mọi sprite người | DA_CO_TRONG_DU_AN |
| REF_MOB | MOB | Quái đầu tiên được duyệt (đề xuất MOB_001 Thỏ hoang) | CHO_DIEN |
| REF_BOSS | BOSS | Boss đầu tiên được duyệt (BOSS_001) | CHO_DIEN |
| REF_MOUNT | MOUNT | Tọa kỵ đầu tiên được duyệt (MNT_001) | CHO_DIEN |
| REF_ICON | ICON_ITEM | Icon đầu tiên được duyệt (ICO_PIL_HP_1) | CHO_DIEN |
| REF_TILE | TILE_CLIFF | Tileset map demo nhiều tầng người dùng đã dựng (1–2 map đầu) | DA_CO_TRONG_DU_AN |
| REF_VFX | VFX_SKILL | VFX kỹ năng đầu tiên được duyệt (VFX_SKL_KIM_A05) | CHO_DIEN |
| REF_UI | UI_PANEL | Khung UI chuẩn file 22 mục 3 | CHO_DIEN |
| REF_AURA | AURA | Hào quang đầu tiên được duyệt | CHO_DIEN |

## 3. Luật dev – code ở đâu, server quyết gì, test thế nào

Mỗi hệ thống có 1 dòng `dev_spec`. Claude Code **chỉ nhận việc khi thẻ DU và dòng dev_spec có test Cho/Khi/Thì**; xong việc phải viết test đúng câu đó.

| dev_id | Hệ thống | Module | Bảng | Server quyết | Cấm | Test chấp nhận |
| --- | --- | --- | --- | --- | --- | --- |
| ITEM_USE | Dùng vật phẩm | Game.Server.Items | item.csv, item_use.csv, effect.csv | Có đồ không, đủ điều kiện, hồi chiêu, trừ số lượng, áp hiệu ứng | Client tự trừ số lượng; dùng đồ khi chưa nhận xác nhận | Cho: túi có 1 PIL_HP_1, HP 50%. Khi: dùng. Thì: HP +300, túi còn 0, dùng lần 2 trong 10 giây bị từ chối |
| ITEM_EQUIP | Mặc trang bị, thời trang, phụ kiện | Game.Server.Items | item.csv, equip_base.csv | Đúng ô, đủ cảnh giới/phái, cộng chỉ số | Client tự cộng chỉ số | Cho: FAS_HANGNGA thuê 7 ngày đã hết hạn. Khi: mặc. Thì: từ chối, đồ biến mất khỏi túi ở lần đăng nhập kế |
| CRAFT | Chế tạo (đan, khí, phù, ghép) | Game.Server.Craft | recipe.csv, material.csv | Đủ nguyên liệu, cấp nghề, tinh lực, roll tỉ lệ có seed | Client roll tỉ lệ | Cho: đủ nguyên liệu RC_DUONGTHAN, nghề cấp 4. Khi: chế 1 lần. Thì: trừ đúng nguyên liệu; thành công 85% ra 3 hương |
| SHOP | Shop NPC | Game.Server.Shop | shop.csv | Giá, giới hạn ngày/tuần/tài khoản, cảnh giới, tiền khóa trừ trước | Giá lấy từ client | Cho: SHOP_TRAM_R2, đủ LT. Khi: mua PIL_HP_2. Thì: trừ 100 LT (1,25 × 80) |
| ECONOMY | Tiền tệ, nguồn và hút | Game.Server.Economy | currency.csv, file 16 | Mọi thay đổi tiền ghi sổ cái | Tạo tiền ngoài bảng nguồn | Cho: người chơi Kết Đan treo 1 giờ ở bãi đúng cấp. Khi: hết giờ. Thì: LT nhận trong khoảng 2.000 ± 30% |
| STATS | Chỉ số, tiềm năng | Game.Shared.Stats | base_stats.csv, file 01 | Tính chỉ số cuối | Client tính sát thương | Cho: 5 điểm chưa cộng. Khi: cộng 5 Căn Cốt. Thì: HP +125, Thủ +7,5 |
| SKILL | Kỹ năng, ý cảnh biến hóa | Game.Server.Combat | skill.csv, effect.csv, skill_dao.csv | Toàn bộ kiểm tra và sát thương | Client quyết trúng/trượt | Cho: Kim có Ý Cảnh cấp 3. Khi: dùng A02. Thì: xuyên thêm 1 mục tiêu |
| BUFF | Trạng thái | Game.Server.Combat | buff.csv | Gắn, cộng dồn, hết hạn | Client tự gỡ buff | Cho: choáng 1 giây. Khi: hết. Thì: gỡ đúng tick |
| MOB_AI | Quái, spawn | Game.Server.World | mob.csv, spawn.csv, ai_profile.csv | Spawn theo spawn.tang, AI | Spawn quái ở tầng không đi được | Cho: MAP_201 (tầng 0 là vực). Khi: spawn. Thì: không quái nào ở tầng 0 |
| BOSS | Boss và rương | Game.Server.World | boss.csv, boss_phase.csv, drop_pool.csv (dieu_kien BOSS=) | Pha, hạng sát thương, chia rương theo hạng, lọc dòng pool theo BOSS= | Rương không lọc theo boss (dùng chung bảng cũ) | Cho: BOSS_003 chết, người A gây 2%. Khi: chia rương. Thì: A nhận rương Đồng có 9.600–14.400 LT khóa |
| REALM | Cảnh giới, đột phá, trang phục bậc | Game.Server.Realm | realm.csv, level_exp.csv, outfit.csv | Tỉ lệ, tích lũy | Client quyết thành bại | Cho: tầng 3 đầy. Khi: phá bình cảnh thất bại. Thì: +8% tích lũy, mất đan |
| THIEN_KIEP | Thiên Kiếp | Game.Server.Realm | thien_kiep.csv, thien_kiep_the.csv | Đợt, thẻ, sát thương, Độ Đạo giảm % | Client tính sát thương kiếp | Cho: Độ Đạo cấp 5. Khi: đợt sét. Thì: sát thương giảm 5% |
| QUEST | Nhiệm vụ, chương truyện | Game.Server.Quest | quest*.csv, story_arc.csv | Tiến độ, thưởng; SECT_HOME → map tông của người chơi; mục tiêu cần khu tông thì được vào dù chưa đủ chức | Thưởng do client gửi | Cho: đệ tử Thủy nhận QST_MAIN_101. Khi: chạm mục tiêu. Thì: mũi tên dẫn tới Chính Điện MAP_006 tại tâm khu CHINHDIEN |
| MAP | Map, cổng, tầng cao | Game.Server.World | map.csv, map_gate.csv, map_brief.csv, world_map.csv | Cổng mở theo level; hậu môn tông chỉ đệ tử/khách | Cho qua cổng chưa đủ level | Cho: đệ tử Kim level 10. Khi: vào cổng GATE_36. Thì: sang MAP_201; người phái khác không Khách Khanh Lệnh bị chặn |
| NPC | NPC chung | Game.Server.World | npc.csv, npc_dialogue.csv | Chức năng | Không | Cho: chạm NPC. Khi: mở. Thì: đúng 1–3 câu và nút chức năng |
| ACTIVITY | Hoạt động theo lịch | Game.Server.Activity | activity.csv | Giờ mở, lượt | Giờ lấy từ máy người chơi | Cho: 19h29. Khi: bấm Boss thế giới. Thì: báo 'mở lúc 19h30' |
| SECT | Phái, chức vị | Game.Server.Sect | sect.csv, sect_rank.csv, sect_profile.csv | Xét chức Chủ nhật 23h | Client tự đổi chức | Cho: đủ điều kiện Nội môn. Khi: Chủ nhật 23h. Thì: lên Nội môn, mở tầng 2 |
| SECT_ZONE | Khu tông môn, đạo địa, nhập môn | Game.Server.Sect | sect_zone.csv | Chặn vào khu theo rank_yc/khach; ngộ đạo tính phút server | Đếm thời gian thiền ở client | Cho: Ký danh. Khi: đi vào SZ_KIM_DAODIA. Thì: bị màn sáng chặn, hiện 'cần Nội môn' |
| SECT_RELATION | Quan hệ ngũ hành tông | Game.Server.Sect | sect_relation.csv | Hệ số cống hiến tông chiến, quyền Khách Khanh vào đạo địa | Không | Cho: Thủy hạ Hỏa trong Tông Chiến. Khi: tính điểm. Thì: cống hiến ×1,5 |
| SECT_DEFENSE | Thủ Hộ Sơn Môn | Game.Server.Activity | activity.csv (ACT_THUHO), sect_zone.csv (HOSON) | Đợt quái, HP Đại Trận, hồi HP từ người đứng trận nhãn, điểm đóng góp | Cho người dưới Hạch tâm đứng trận nhãn | Cho: Đại Trận còn 50% HP ở đợt 10. Khi: 2 Hạch tâm đứng trận nhãn 10 giây. Thì: HP Đại Trận +10% |
| DAO_THANTHUC | Hệ Thần Thức | Game.Server.Dao | dao_he.csv, dao_cap.csv | Bán kính, nhặt đồ, vật ẩn chỉ gửi cho người đủ cấp | Gửi vị trí vật ẩn cho mọi người (lộ qua hack) | Cho: cấp 2. Khi: đứng cạnh rương ẩn. Thì: server không gửi rương; cấp 3 thì gửi |
| DAO_PHAPBAO | Hệ Pháp Bảo | Game.Server.Dao | dao_cap.csv | Giờ ôn dưỡng tính online server, dạng, cấp | Tụt cấp khi đổi dạng | Cho: cấp 4 Phi Kiếm. Khi: đổi sang Hộ Thân Ấn. Thì: trừ 1 phôi, giữ cấp 4 |
| DAO_LUYENHON | Hệ Luyện Hồn | Game.Server.Dao | dao_cap.csv | Đạo đang chọn, đổi 1 lần/cảnh giới | Không | Cho: Độ Đạo, 1 hồn trung. Khi: siêu độ. Thì: +60 phút tu vi treo của level hiện tại |
| DAO_YCANH | Hệ Ý Cảnh | Game.Server.Dao | dao_cap.csv, skill_dao.csv | Điểm ngộ (trần 20/ngày từ chiến đấu, 3 trà/ngày) | Không trần điểm ngộ | Cho: đã 20 điểm từ chiến đấu hôm nay. Khi: đánh tiếp. Thì: không cộng thêm |
| DAO_CAMCHE | Hệ Cấm Chế & Trận Pháp | Game.Server.Dao | dao_cap.csv | Đủ người trên trận nhãn, trừ Trận Kỳ, cấp rương ≤ cấp cấm chế | Bố trận khi chưa đủ người | Cho: 2 người trên trận nhãn. Khi: bấm Bố trận. Thì: từ chối 'cần 3 người' |
| DAO_PHANTHAN | Hệ Phân Thân | Game.Server.Dao | dao_cap.csv | Ủy thác tính offline ở server, trần 8 giờ/ngày, không nhặt phẩm Linh+ | Ủy thác vượt 8 giờ | Cho: cấp 3 ủy thác. Khi: offline 10 giờ. Thì: chỉ tính 8 giờ × 33% thu nhập |
| COUPLE | Đạo lữ | Game.Server.Social | dao_lu_cap.csv | Điều kiện, cấp Duyên, song tu cần cả hai có thao tác trong 10 phút | Song tu khi cả hai treo AFK | Cho: cả hai AFK 15 phút. Khi: tính tu vi. Thì: không cộng song tu |
| COSMETIC | Phô diễn, danh hiệu | Game.Server.Cosmetic | cosmetic.csv | Mở khóa theo nguồn; không chỉ số (trừ danh hiệu +1%) | Phô diễn có chỉ số | Cho: mất chức Thủ tịch. Khi: Chủ nhật 23h. Thì: gỡ COS_PT_3, giữ bản cựu 7 ngày |
| MOUNT | Tọa kỵ | Game.Server.Items | item.csv | Tốc độ, tự xuống khi chiến đấu | Client tự tăng tốc | Cho: cưỡi. Khi: bị đánh. Thì: xuống ngựa |
| EVENT | Sự kiện mùa | Game.Server.Event | event_drop.csv, shop.csv | Rơi theo trần ngày, đổi xu, hết sự kiện đổi LT khóa | Rơi ngoài thời gian | Cho: đã nhặt 60 xu hôm nay. Khi: đánh quái. Thì: không rơi thêm |
| EQ_ID | Mã trang bị sinh động | Game.Shared.Items | equip_base.csv | Mã EQ_T{bậc 0–7}_PHAM{1–5} = trang bị bậc × phẩm, sinh từ equip_base (chỉ số) × phẩm; không có dòng trong item.csv; ô (VK/AO…) chọn khi rơi/chế | Không thêm EQ_* vào item.csv | Cho: recipe ra EQ_T3_PHAM2; Khi: chế; Thì: nhận 1 trang bị bậc 3 phẩm 2, ô ngẫu nhiên trong ô của công thức, chỉ số = equip_base × hệ số phẩm |
| TINH_LUYEN | Tinh luyện dòng phụ | Game.Server.Items | tinh_luyen.csv; tinh_luyen_luat.csv | Quay tỉ lệ theo cấp; trừ Tinh Luyện Thạch + LT = giờ thu nhập cảnh giới × gio_thu_nhap_moi_lan; cấp 4–5 trượt tụt 1 | Không bán bảo hiểm chống tụt bằng Linh Ngọc | Cho: dòng Công% cấp 3, thu nhập 70.000/giờ; Khi: thử lên 4 và trượt; Thì: dòng về cấp 2, mất 3 Tinh Luyện Thạch + 105.000 LT |
| TAY_DONG_PHU | Tẩy luyện dòng phụ | Game.Server.Items | dong_phu.csv; dong_phu_luat.csv | Rút loại dòng theo ô (dong_phu.o_ra), giá trị max × 40–100%; giá Tẩy Luyện Phù ×1,12 mỗi phù trong tuần; Khóa Dòng giữ dòng khác | Không trùng loại dòng trên một món | Cho: đã mua 3 phù tuần này, thu nhập 70.000/giờ; Khi: mua phù thứ 4; Thì: giá = 35.000 × 1,12³ ≈ 49.172 LT |
| GIFT_CODE | Gift code | Game.Server.Mail | gift_code_loai.csv; gift_code_luat.csv | Kiểm mã + server + lượt + hạn + trần tháng; quà vào hộp thư; đồ khóa | Không phát Linh Ngọc > 50, trang bị, Chiêu Văn, đồ nạp độc quyền | Cho: tài khoản đã nhận 5 giờ quà tháng này; Khi: nhập code 2 giờ; Thì: từ chối 'quá trần tháng', không tốn lượt |
| TAM_MA | Tâm Ma Kiếp | Game.Server.Breakthrough | thien_kiep.csv (tam_ma, tam_ma_hs_bp, tam_ma_giay), ai_profile AI_TAMMA, thien_kiep_the TK_13–14 | Chỉ số bóng, kết quả | Không dùng sprite riêng cho bóng | Cho: qua 6 đợt còn 40% máu, tam_ma_hs 8000. Khi: vào Tâm Ma. Thì: bóng có chỉ số 0,8 × (1 + 0,3 × 0,6) lần người chơi, máu người chơi đầy |
| KET_DAN_PHAM | Phẩm Kết Đan | Game.Server.Breakthrough | ket_dan_pham.csv | Phẩm theo % máu còn sau đợt 6 | Không quay ngẫu nhiên thêm | Cho: còn 47% máu sau đợt 6 kiếp Kết Đan. Khi: qua kiếp. Thì: Kết Đan 1 phẩm, HP +3%, thông báo server |
| CHIEU_VAN | Khiếu chiêu + Chiêu Văn | Game.Server.Skill | chieu_van.csv, chieu_khieu.csv | Hợp lệ (hình dạng, phái), trần tổng, PvP ×0,5 | Không cộng ở client | Cho: Kim khắc CV_THIEU. Khi: khắc. Thì: từ chối (phái không được phép) |
| DOAT_BAO | Huyết Hoang Đoạt Bảo | Game.Server.Instance | doat_bao_rule.csv, drop_pool POOL_DOATBAO_* | Túi đoạt bảo tách khỏi túi chính, Di Hài, rút lui | Không làm rơi trang bị đang mặc | Cho: nhặt 10 món trong trận rồi ngã. Khi: chết. Thì: Di Hài có 5 món, túi chính và trang bị không đổi |
| HAN_SU_DUNG | Hạn dùng vật phẩm | Game.Server.Item | han_su_dung.csv, shop.han_ngay, server_config.han_su_dung | Giờ hết hạn, cộng dồn, tích ngày | Không xóa món khi hết hạn | Cho: đã tích 115 ngày Bộ Hằng Nga. Khi: mua thêm 7 ngày. Thì: thành vĩnh viễn ngay (≥ 120) |
| FASHION_ROLL | Chỉ số ngẫu nhiên đồ sự kiện | Game.Server.Item | fashion_roll.csv | Quay dòng, phẩm, giá trị; tẩy | Không bán lượt tẩy bằng Linh Ngọc | Cho: tẩy giá trị mặt nạ dòng ATK. Khi: tẩy. Thì: dòng vẫn ATK, giá trị quay lại theo phẩm mới |
| DECO_THEME | Trang trí theo mùa | Game.Client.Deco | deco_theme.csv, deco_prop.csv, deco_quota.csv, lớp DECO_SLOT | Lịch gói | Không có if theo tên lễ | Cho: ngày 20/01. Khi: vào MAP_002. Thì: đạo cụ DECO_TET ở mọi DECO_SLOT, tuyết tắt |
| LICH_NGAY | Lịch khung giờ | Game.Server.Schedule | lich_ngay.csv | Giờ mở | Không 2 hoạt động SERVER trùng giờ | Cho: 19:30. Khi: mở lịch. Thì: Boss thế giới đang diễn ra, Luận Kiếm sau 30 phút |
| PAPERDOLL | Ghép lớp nhân vật + thời trang | Game.Client.Paperdoll / Game.Server.Fashion | fashion_slot.csv, fashion_piece.csv, outfit.csv, fashion_set.csv, fashion_collection.csv, fashion_cap.csv | Sở hữu, hạn dùng, phái của ngoại hình vũ khí, buff bộ, trần buff | Không hard-code danh sách món; không cộng buff ở client | Cho: mặc FAS_TANXUAN + MASK_LANSU + WSK_KIM_HOADAO. Khi: tính chỉ số. Thì: Công +3% +0,5% +1% bộ… không vượt fashion_cap ATK 500 bp |
| CONTENT_PACK | Gói nội dung (thêm sự kiện không sửa code) | Game.Server.Content | content_pack.csv, shop.csv, event_drop.csv, fashion_piece.csv | Lịch mở, món nào bán | Không có if theo tên sự kiện trong code | Cho: thêm dòng PACK_MOI + 3 món + ảnh đúng tên. Khi: khởi động lại server. Thì: tab gói hiện, shop bán, không build lại client (ảnh tải theo bundle) |
| COMBO | Phối hợp chiêu và phản ứng ngũ hành | Game.Server.Combat | combo.csv, effect.csv (dieu_kien SELF_HAS_BUFF / TARGET_HAS_BUFF / TARGET_HAS_BUFF_ALLY, loai CONSUME_BUFF) | Điều kiện, ai đặt buff (nguon_uid), tiêu hao | TARGET_HAS_BUFF_ALLY không tính buff do chính mình đặt | Cho: Thủy A04 đóng băng mục tiêu. Khi: cùng người đó dùng A01. Thì: thêm EF_CB_THUY_1 rồi xóa BUFF_DONGBANG; người khác dùng A01 thì không |
| VFX_SPEC | Đặc tả hiệu ứng top-down | Game.Client.Vfx | vfx_spec.csv | Vùng trúng thật | Hit-stop dừng toàn cục; không làm VFX to hơn vùng server | Cho: boss dùng MSK_B001_DAPDAT. Khi: bắt đầu chiêu. Thì: vùng đỏ tô đầy trong canh_bao_ms rồi mới gây sát thương |

## 4. Người chơi – lên cảnh giới được gì

| Cảnh giới | Giờ quy đổi | Hệ mở | Hoạt động mở | Chức vị | Ngoại hình | Chơi cùng | Mục tiêu ngắn | Mục tiêu dài |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Phàm nhân | Dưới 1 giờ | Chưa | Không | Không có chức mới | Trang phục bậc 0 (áo vải thô) | Chưa cần đồng đội | Xong 12 bước tân thủ, chọn phái | Biết mình muốn chơi phái nào |
| Ngưng Khí | 32 giờ quy đổi | Chưa | Nhiệm vụ tông môn, Truy nã, Nhiệm vụ tổ đội, Bí cảnh Linh Huyệt, Vấn Đáp Tông Môn, Linh mạch bạo phát, Thủ hộ sơn môn | Đệ tử ký danh, Đệ tử ngoại môn | Trang phục bậc 1 màu phái | Nhiệm vụ tổ đội (từ 3), Linh Huyệt đội 1–5, sư đồ (làm đồ đệ +20% tu vi), Thủ hộ sơn môn cả tông từ Ngưng Khí 5 | Lên Nội môn, học đủ A01–A05, có tọa kỵ đầu | Độ Thiên Kiếp đầu tiên lên Trúc Cơ |
| Trúc Cơ | 76 giờ quy đổi | Thần Thức (QST_DAO_1) | Thông Thiên Tháp, Luận Kiếm Đài, Map VIP, Phó bản gia tộc, Đấu giá gia tộc, Ngộ đạo ở đạo địa | Đệ tử nội môn | Giữ trang phục bậc trước; Khung Thanh Vân; Vòng gợn sóng trong suốt lan ra khi bấm Dò; mắt sáng lam khi dùng Thần Thức Thứ; cấp 10 có vòng mờ thường trực | Luận Kiếm Đài, map VIP, gia tộc; làm sư phụ cho người dưới Trúc Cơ | Mở Thần Thức, Nhập Môn tông, vào map VIP lần đầu | Lên Chân truyền và chọn hướng Chân Truyền |
| Kết Đan | 151 giờ quy đổi | Luyện Hóa Pháp Bảo (QST_DAO_2) | Boss thế giới | Đệ tử chân truyền | Trang phục bậc 2 (viền màu phụ, đai khóa); Pháp bảo nhỏ bay sau lưng 16→32 px, hào quang đổi lam → tím → vàng ở cấp 4/7/10 | Boss thế giới cả server, đạo lữ, gia tộc phó bản và đấu giá | Tạo bản mệnh pháp bảo, đánh boss thế giới đầu, kết đạo lữ | Hạch tâm đệ tử, pháp bảo cấp 5 |
| Nguyên Anh | 227 giờ quy đổi | Luyện Hồn (QST_DAO_3) | Ngũ Hành Huyễn Cảnh, Tông chiến | Hạch tâm đệ tử, Thủ tịch đệ tử | Giữ trang phục bậc trước; Phiên Đạo: lá cờ đen sau lưng, hồn thú khói xám; Độ Đạo: tràng hạt vàng quanh cổ tay | Tông Chiến (liên minh tông tương sinh), Ngũ Hành Huyễn Cảnh đội đúng 5 hệ | Chọn Phiên hay Độ, vào Tông Chiến | Ngũ Hành Huyễn Cảnh đủ 5 hệ, đồ Bảo |
| Hóa Thần | 324 giờ quy đổi | Ý Cảnh (QST_DAO_4) | Gia tộc chiến, Thiên Khiển, Huyết Hoang Đoạt Bảo (13:00, 22:15) | Không có chức mới | Trang phục bậc 3; VFX thần thông đổi ở mốc 3/6/9: thêm vệt ý cảnh màu hệ; cấp 3 mở pháp tướng Ý Cảnh | Chiến Vực PK, Gia tộc chiến, Thiên Khiển cả server (từ Hóa Thần), đạo địa tông tương sinh | Mở Ý Cảnh, biến hóa thần thông mốc 1 | Pháp tướng Ý Cảnh, chuỗi tổ sư chương 3 |
| Anh Biến | 486 giờ quy đổi | Cấm Chế & Trận Pháp (QST_DAO_5) | Không | Không có chức mới | Giữ trang phục bậc trước; Ngũ Hành Pháp Tướng; Trận đồ bát quái sáng dưới chân đội, Trận Kỳ cắm 4 góc, màu theo hệ người bố trận | Trận pháp đội 3–5 người, giữ trận nhãn Hộ Sơn (Hạch tâm) | Học Cấm Chế, bố trận với đội | Giữ trận nhãn Hộ Sơn, thấy vân cấm chế trên trời |
| Vấn Đỉnh | 648 giờ quy đổi | Phân Thân (QST_DAO_6) | Không | Trưởng lão khách khanh | Trang phục bậc 4; Bóng nửa trong suốt của chính nhân vật, viền màu phái, đứng cạnh hoặc ở bãi ủy thác | Thiên Khiển Sứ Giả (≥ 30 người), trưởng lão chỉ điểm người yếu | Tách phân thân, ủy thác treo offline | Trưởng lão khách khanh, đánh Thiên Khiển Sứ Giả, mở GĐ2 |

Giờ quy đổi = giờ treo bãi đúng cấp có buff thường (file 01, `level_exp.csv`). Người chơi 2 giờ/ngày có tăng tốc nhiệm vụ, hoạt động thì nhanh hơn khoảng 2–3 lần.

## 5. Người chơi – săn boss có đáng không

Rương boss v7 dùng chung một bảng cho mọi boss: boss level 27 cho 20.000–50.000 LT khóa (bằng 17 giờ cày), boss level 63 cho cùng số đó (dưới 1 giờ cày). **v8 tính rương theo thu nhập giờ của cảnh giới boss**: Đồng = 1 giờ, Bạc = 2 giờ, Vàng = 4 giờ cày, cho 15 phút tham gia. Thêm vật phẩm chỉ boss mới cho (hồn phách trung/thượng).

| Boss | Level | Lịch | Phút | LT cày cùng thời gian | Rương Đồng | Rương Vàng | Hệ số | Độc quyền | Kết luận |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| BOSS_001 | 27 | 11h30 và 19h30 mỗi ngày (ACT_BOSS_TG), 2 lượt | 15 | 500 | 2000 | 8000 | 4,0× (rương Đồng) → 16,0× (rương Vàng) | Hồn phách trung phẩm (chỉ boss ra), hồn phách thượng 10% ở rương Vàng, Bạch Hạc 1%, danh hiệu tuần cho đòn kết liễu | ĐÁNG: chỉ cần gây ≥ 1% HP boss là nhận rương Đồng bằng 1 giờ cày trong 15 phút; người mạnh nhận rương Vàng bằng 4 giờ cày |
| BOSS_002 | 36 | 11h30 và 19h30 mỗi ngày (ACT_BOSS_TG), 2 lượt | 15 | 1250 | 5000 | 20000 | 4,0× (rương Đồng) → 16,0× (rương Vàng) | Hồn phách trung phẩm (chỉ boss ra), hồn phách thượng 10% ở rương Vàng, Bạch Hạc 1%, danh hiệu tuần cho đòn kết liễu | ĐÁNG: chỉ cần gây ≥ 1% HP boss là nhận rương Đồng bằng 1 giờ cày trong 15 phút; người mạnh nhận rương Vàng bằng 4 giờ cày |
| BOSS_003 | 45 | 11h30 và 19h30 mỗi ngày (ACT_BOSS_TG), 2 lượt | 15 | 3000 | 12000 | 48000 | 4,0× (rương Đồng) → 16,0× (rương Vàng) | Hồn phách trung phẩm (chỉ boss ra), hồn phách thượng 10% ở rương Vàng, Bạch Hạc 1%, danh hiệu tuần cho đòn kết liễu | ĐÁNG: chỉ cần gây ≥ 1% HP boss là nhận rương Đồng bằng 1 giờ cày trong 15 phút; người mạnh nhận rương Vàng bằng 4 giờ cày |
| BOSS_004 | 54 | 11h30 và 19h30 mỗi ngày (ACT_BOSS_TG), 2 lượt | 15 | 7500 | 30000 | 120000 | 4,0× (rương Đồng) → 16,0× (rương Vàng) | Hồn phách trung phẩm (chỉ boss ra), hồn phách thượng 10% ở rương Vàng, Bạch Hạc 1%, danh hiệu tuần cho đòn kết liễu | ĐÁNG: chỉ cần gây ≥ 1% HP boss là nhận rương Đồng bằng 1 giờ cày trong 15 phút; người mạnh nhận rương Vàng bằng 4 giờ cày |
| BOSS_005 | 63 | 11h30 và 19h30 mỗi ngày (ACT_BOSS_TG), 2 lượt | 15 | 17500 | 70000 | 280000 | 4,0× (rương Đồng) → 16,0× (rương Vàng) | Hồn phách trung phẩm (chỉ boss ra), hồn phách thượng 10% ở rương Vàng, Bạch Hạc 1%, danh hiệu tuần cho đòn kết liễu | ĐÁNG: chỉ cần gây ≥ 1% HP boss là nhận rương Đồng bằng 1 giờ cày trong 15 phút; người mạnh nhận rương Vàng bằng 4 giờ cày |
| BOSS_006 | 63 | Chủ nhật 21h | 25 | 29166 | 105000 | 420000 | 3,6× (rương Đồng) → 14,4× (rương Vàng) | Hồn phách trung phẩm (chỉ boss ra), hồn phách thượng 10% ở rương Vàng, Bạch Hạc 1%, danh hiệu tuần cho đòn kết liễu; Lông vũ Thiên Khiển 30% | ĐÁNG: chỉ cần gây ≥ 1% HP boss là nhận rương Đồng bằng 1 giờ cày trong 15 phút; người mạnh nhận rương Vàng bằng 4 giờ cày |
| BOSS_007 | 36 | Mỗi 30 phút trong map VIP (cần vé) | 10 | 833 | 0 | 0 | Không quy ra linh thạch: giá trị nằm ở vật phẩm độc quyền | Bảng rơi VIP theo tầng vé (POOL_MAP_V0x_T*_BOSS): Tinh Luyện Thạch, hồn phách trung/thượng ở U Minh | ĐÁNG nếu đã mua vé: boss là phần lớn giá trị của vé |
| BOSS_008 | 63 | Mỗi 30 phút trong map VIP (cần vé) | 10 | 11666 | 0 | 0 | Không quy ra linh thạch: giá trị nằm ở vật phẩm độc quyền | Bảng rơi VIP theo tầng vé (POOL_MAP_V0x_T*_BOSS): Tinh Luyện Thạch, hồn phách trung/thượng ở U Minh | ĐÁNG nếu đã mua vé: boss là phần lớn giá trị của vé |
| BOSS_009 | 0 | Phòng cuối Linh Huyệt, 2 lượt/ngày | 20 | 266 | 0 | 0 | Không quy ra linh thạch: giá trị nằm ở vật phẩm độc quyền | Rương Linh Huyệt theo sao: Cấm Chế Ngọc Giản (đội có người Anh Biến) | ĐÁNG: đi đội 5 người nhanh hơn, rương theo sao |
| BOSS_010 | 0 | Phòng cuối Ngũ Hành Huyễn Cảnh, 1 lượt/ngày | 25 | 333 | 0 | 0 | Không quy ra linh thạch: giá trị nằm ở vật phẩm độc quyền | Đồ phẩm Bảo, Phá Chướng Đan | ĐÁNG cho người cần đồ Bảo; bắt buộc đúng 5 hệ để phá khiên |

## 6. Luật kiểm tra mới (công cụ tự chạy)

| Mã | Luật |
| --- | --- |
| LT7 | Câu 11 ≥ 25 ký tự, không mơ hồ |
| LT8 | `art_id` có trong `art_spec`; mỗi luật art đủ kích thước, bảng màu, mẫu chuẩn, đúng, sai, cách kiểm |
| LT9 | `dev_id` có trong `dev_spec`; mỗi luật dev có module, bảng, server quyết, cấm, test Cho/Khi/Thì |
| LT10 | Đủ `realm_quyen_loi` cho 8 cảnh giới; mỗi boss có `boss_value`; rương Đồng boss thế giới ≥ 2 lần cày cùng thời gian |
| LT11 | Mỗi hệ đạo đủ 10 cấp, level và chi phí không giảm, vật liệu tồn tại |
| LT12 | Không còn HOAN/NHAP/THIEU: mọi thẻ DU hoặc CAT |
| LT13 | Mỗi tông 13 khu, không chồng nhau cùng tầng, nằm trong map; NPC vai trò tông đứng đúng khu; chương truyện trỏ quest/boss có thật |

## 7. Phạm vi so với đội 1 dev + 1 art (phản biện)

Bạn yêu cầu làm hết, không cắt, không hoãn. Tài liệu v8 đã **thiết kế hết** (thẻ DU). Nhưng **làm hết cùng lúc** với 1 dev + 1 art là rủi ro lớn nhất của dự án: `asset_list.csv` có 979 asset chưa vẽ, trong đó v8 thêm 270 (NPC mới, icon, kiến trúc tông, VFX hệ đạo, phô diễn). Thứ tự đề xuất (không cắt, chỉ xếp lượt):

| Lượt | Nội dung | Vì sao trước |
| --- | --- | --- |
| 1 | Tông môn 4 tầng (1 tông làm mẫu, 4 tông còn lại chỉ đổi tileset), Nhập Môn, Thần Thức | Người chơi gặp ở 10 giờ chơi đầu |
| 2 | Pháp Bảo, boss rương mới, NPC trạm, Thủ hộ sơn môn | Kết Đan – lúc người chơi bắt đầu bỏ game nếu thiếu mục tiêu |
| 3 | Luyện Hồn, Tông chiến, đạo lữ, sự kiện theo lịch năm | Nguyên Anh – lúc cần lý do xã hội |
| 4 | Ý Cảnh, Cấm Chế, Phân Thân, phô diễn bậc cao | Chỉ người chơi lâu năm chạm tới |

