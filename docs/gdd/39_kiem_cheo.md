# 39 – Kiểm chéo bằng 2–3 AI

> Mục đích: để 2–3 AI (Claude ở cuộc trò chuyện khác, AI khác) soi tài liệu **độc lập**, rồi bạn chỉ phải xử lý chỗ chúng không đồng ý. Dữ liệu: `data/kiem_cheo.csv` (68 khẳng định), công cụ `tools/kiem_cheo_auto.py` tự kiểm các khẳng định đo được.

## 1. Chia vai

| AI | Vai | Soi gì | Không làm |
| --- | --- | --- | --- |
| A | Nhà thiết kế + biên kịch | Nhất quán giữa file, cốt truyện, bản sắc tông, thứ thêm cho có | Không sửa số |
| B | Kỹ sư dữ liệu/code | Mã tồn tại, bảng khớp schema, test Cho/Khi/Thì đủ, dựng lại được | Không bàn cảm giác chơi |
| C | Người chơi 15–35 + kinh tế | Có dễ hiểu không, có đáng thời gian không, có ép nạp không, đội 2 người làm nổi không | Không đọc code |

Mỗi AI chỉ nhận **gói của mình** (bảng dưới) + file 34, 38. Không cho AI xem kết quả của AI khác trước khi nộp – nếu không chúng sẽ đồng ý theo nhau.

## 2. Câu lệnh giao việc (dán nguyên văn)

```
Bạn là [AI A: nhà thiết kế game kiêm biên kịch | AI B: kỹ sư dữ liệu game | AI C: người chơi 15–35 tuổi kiêm nhà kinh tế game].
Tôi gửi tài liệu GDD game tu tiên 'Tán Tu: Bên Lề Thiên Đạo' (tên cũ Nghịch Thiên) (markdown + CSV). Nhiệm vụ: kiểm từng khẳng định trong bảng dưới có ĐÚNG với tài liệu không.
Luật:
1. Mỗi khẳng định trả 1 dòng CSV: kc_id,ket_qua,bang_chung,de_xuat
   ket_qua chỉ là DUNG, SAI hoặc KHONG_DU_BANG_CHUNG.
   bang_chung phải ghi file và dòng/mã cụ thể (ví dụ data/dao_cap.csv DAO_PHANTHAN cấp 10).
2. Không đoán. Không thấy bằng chứng thì ghi KHONG_DU_BANG_CHUNG.
3. Sau bảng, liệt kê tối đa 10 vấn đề KHÔNG có trong danh sách mà bạn thấy nghiêm trọng, cùng định dạng (kc_id = MOI_01...).
4. Không khen. Không tóm tắt tài liệu. Chỉ bảng.
```

## 3. Gộp kết quả

1. Chạy `python3 tools/kiem_cheo_auto.py data` – kết quả máy là trọng tài cho các khẳng định đo được.
2. Ghép 3 file CSV theo `kc_id`. Khẳng định cả 3 cùng DUNG → đóng. Có 1 SAI → mở lại, đọc bằng chứng. Hai AI SAI cùng lý do → sửa dữ liệu, chạy lại công cụ.
3. Vấn đề MOI_* xuất hiện ở ≥ 2 AI → thêm vào `kiem_cheo.csv` để lần sau kiểm tự động.
4. Gửi lại cho tôi (Lead GD) danh sách mở bằng lệnh `NGHIÊN CỨU:` hoặc `CẬP NHẬT TÀI LIỆU` (00_BAT_DAU/LENH_LAM_VIEC.md).

**Giới hạn cần biết:** các AI cùng họ mô hình thường mù cùng chỗ. AI kiểm được tài liệu có nhất quán không, **không kiểm được game có vui không**. Con số đáng tin nhất vẫn là chơi thử 30 người trong 1 tuần và đọc `money_log`, thời gian qua cảnh giới thật.

## 4. Danh sách khẳng định

| Mã | AI | Nhóm | Khẳng định | Cách kiểm | File |
| --- | --- | --- | --- | --- | --- |
| KC_001 | B | Luật tồn tại | Mọi thẻ trong ton_tai.csv có trạng thái DU; không còn HOAN, NHAP, THIEU | Đếm cột trang_thai | data/ton_tai.csv |
| KC_002 | B | Luật tồn tại | Mọi thẻ trả lời đủ 12 câu; câu 11 dài ≥ 25 ký tự, không có từ mơ hồ | Chạy tools/validate_data.py; đọc 20 thẻ ngẫu nhiên | data/ton_tai.csv |
| KC_003 | B | Luật tồn tại | Mọi vật phẩm có ≥ 1 nguồn và ≥ 1 nơi dùng (bán NPC không tính) | Đối chiếu item.csv với item_source.csv, item_use.csv | data/ |
| KC_004 | B | Luật tồn tại | Mọi thẻ có art_id nằm trong art_spec.csv và dev_id nằm trong dev_spec.csv | Ghép bảng | data/ |
| KC_005 | A | Luật tồn tại | Câu 7 'vì sao tồn tại' của từng thẻ là lý do riêng, không phải câu chung cho cả nhóm | Đọc 30 thẻ ngẫu nhiên, đếm câu trùng nguyên văn | data/ton_tai.csv |
| KC_006 | B | Tông môn | 5 tông có vị trí trên bản đồ thế giới và cổng hậu môn sang 1 bãi, cùng mở level 10 | world_map.csv + map_gate.csv GATE_36–40 | data/ |
| KC_007 | B | Tông môn | 5 tông dùng chung lưới 13 khu: 12 khu cùng tọa độ, riêng Hậu Môn đặt theo hướng cổng hậu môn từng tông; khác nhau ở địa hình map_brief | So sect_zone.csv theo ma_khu giữa 5 tông | data/sect_zone.csv |
| KC_008 | B | Tông môn | Khu cao hơn khóa theo chức vị: tầng 2 cần Nội môn, tầng 3 cần Chân truyền trở lên | sect_zone.rank_yc theo tang | data/sect_zone.csv |
| KC_009 | A | Tông môn | Nhiệm vụ chính tuyến không bị chặn bởi khóa chức vị (QST_MAIN_204 lên Tàng Kinh Các ở Trúc Cơ 9) | Đọc dev_spec QUEST + sect_zone co_che | data/dev_spec.csv |
| KC_010 | A | Tông môn | Mỗi tông có hệ đạo thân thuộc khác nhau; Luyện Hồn không thuộc phái nào | sect_profile.dao_than, dao_he.sect_than | data/ |
| KC_011 | C | Tông môn | Nhập Môn của 5 tông có sức mạnh tương đương (không phái nào được lợi thế PvP lớn ở Trúc Cơ) | So 5 dòng nhap_mon; ước giá trị | data/sect_profile.csv |
| KC_012 | A | Tông môn | Quan hệ ngũ hành đủ 10 cặp: 5 sinh, 5 khắc, đúng vòng Kim→Thủy→Mộc→Hỏa→Thổ→Kim và Kim khắc Mộc… | sect_relation.csv | data/ |
| KC_013 | A | Tông môn | Thủ hộ sơn môn chỉ có 1 hoạt động (ACT_THUHO), quy tắc file 08 mục 4.2 khớp sect_zone HOSON | So file 08 với sect_zone.csv | 08, data/ |
| KC_014 | B | Hệ đạo | 6 hệ mở lần lượt ở 6 cảnh giới Trúc Cơ → Vấn Đỉnh, mỗi hệ 10 cấp, level và chi phí tăng dần | dao_he.csv, dao_cap.csv | data/ |
| KC_015 | B | Hệ đạo | Vật liệu mọi cấp hệ đạo có nguồn thật (shop/rơi/chế tạo/nhiệm vụ) | dao_cap.chi_phi → item_source.csv | data/ |
| KC_016 | C | Hệ đạo | Không hệ nào làm tụt cấp hay mất vật phẩm khi đổi lựa chọn (pháp bảo đổi dạng giữ cấp; luyện hồn đổi đạo giữ cấp) | Đọc thẻ PB_*, HON_* | data/ton_tai.csv |
| KC_017 | C | Hệ đạo | Phân thân ủy thác không vượt 60% thu nhập online và 8 giờ/ngày, không nhặt đồ phẩm Linh trở lên | dao_cap DAO_PHANTHAN | data/dao_cap.csv |
| KC_018 | A | Hệ đạo | Mỗi hệ đạo gắn một đoạn cốt truyện, khớp khung GĐ2–4 ở file 10 (Luân Hồi Kính, cái lồng, Thiên Khiển) | dao_he._cot_truyen vs file 10 | 10, data/dao_he.csv |
| KC_019 | A | Hệ đạo | Tên tiềm năng POT_THAN đổi thành 'Ngộ Tính' để không trùng hệ Thần Thức | Thẻ POT_THAN, text.csv | data/ |
| KC_020 | B | Cốt truyện | 8 chương, mỗi chương có quest mở/kết tồn tại và một sự thật được hé lộ | story_arc.csv | data/ |
| KC_021 | A | Cốt truyện | Mỗi tông giữ đúng 1 mảnh bí mật và mảnh đó nối vào 1 chương | sect_profile.bi_mat vs story_arc.tong_vai_tro | data/ |
| KC_022 | C | Người chơi | Mỗi cảnh giới có ít nhất 1 thứ mới (hệ, hoạt động, chức vị hoặc ngoại hình) trong realm_quyen_loi | realm_quyen_loi.csv | data/ |
| KC_023 | C | Người chơi | Rương boss Đồng ≥ 2 lần linh thạch cày cùng thời gian; boss có vật phẩm độc quyền | boss_value.csv | data/ |
| KC_024 | C | Người chơi | Thời gian qua mỗi cảnh giới tăng dần và người 18–35 tuổi chơi 2 giờ/ngày hiểu được mình còn bao lâu | realm_quyen_loi.gio_choi_uoc | data/ |
| KC_025 | C | Người chơi | Mọi đồ phô diễn (COS_*) không có chỉ số | cosmetic.csv, thẻ PHO_DIEN | data/ |
| KC_026 | C | Người chơi | Mọi thời trang/tọa kỵ sự kiện vĩnh viễn có đường không nạp (xu sự kiện) hoặc chỉ là phô diễn | shop.csv SHOP_SUKIEN_* | data/shop.csv |
| KC_027 | B | Người chơi | NPC trạm ở 25 bãi bán thuốc đúng 1,25 lần giá thành và là điểm hồi sinh | npc.csv NPC_TRAM_*, shop.csv SHOP_TRAM_* | data/ |
| KC_028 | C | Người chơi | Câu 12 'chơi cùng ai' đúng thực tế: boss thế giới SERVER, Tông chiến TONG, Linh Huyệt DOI… | Đọc q12 các thẻ HOAT_DONG, BOSS | data/ton_tai.csv |
| KC_029 | C | Người chơi | Đạo lữ yêu cầu cả hai Kết Đan (khớp file 19 mục 4), song tu không cộng khi cả hai AFK | dao_lu_cap.csv, thẻ DAO_LU, dev_spec COUPLE | 19, data/ |
| KC_030 | C | Kinh tế | Giá thuốc trạm và phí hệ đạo nằm trong khung thu nhập giờ file 05 mục 2 | So dao_cap.lt với bảng LT/giờ | 05, data/ |
| KC_031 | B | Kinh tế | Hồn phách trung phẩm chỉ có từ boss và U Minh (không bán NPC thường) | item_source.csv ITM_HONPHACH_2 | data/ |
| KC_032 | B | Art | Mỗi art_spec có kích thước, bảng màu, mẫu chuẩn, tiêu chí đúng, lỗi sai, cách kiểm | art_spec.csv | data/ |
| KC_033 | A | Art | Kích thước khớp file 13 và 22: nhân vật 96×96, icon vẽ 32×32 hiển thị 64, tile 64×64, boss 192/256 | art_spec vs file 13, 22 | 13, 22, data/ |
| KC_034 | B | Art | Thẻ kỹ năng không còn ghi 'Icon 48 px' (đã sửa về 32×32) | grep ton_tai.csv | data/ton_tai.csv |
| KC_035 | B | Art | Mọi NPC mới, icon mới, kiến trúc tông, VFX hệ đạo có dòng trong asset_list.csv kèm prompt PixelLab | asset_list.csv | data/ |
| KC_036 | A | Art | Bố cục khu tông và số tầng khớp map demo người dùng đã dựng (lệnh 2c) | So ref/tong_mon_khu_v8.png với map thật | ref/, dự án Unity |
| KC_037 | B | Dev | Mỗi dev_spec có test dạng Cho / Khi / Thì và điều cấm rõ | dev_spec.csv | data/ |
| KC_038 | B | Dev | Mọi kết quả (rơi, tỉ lệ, sát thương, ủy thác, ngộ đạo) do server quyết | dev_spec.server_quyet, cam | data/ |
| KC_039 | B | Dev | Bảng rương boss lọc theo dieu_kien BOSS=<id>; không còn dòng rương dùng chung mọi boss | drop_pool.csv POOL_CHEST_BOSS_* | data/ |
| KC_040 | B | Dev | Mục tiêu SECT_HOME có tọa độ đúng tâm khu trong lưới chung | quest_objective.csv vs sect_zone.csv | data/ |
| KC_041 | B | Dev | Hoạt động tuần ở file 08 đều có dòng trong activity.csv (ACT_TONGCHIEN, ACT_THUHO, ACT_GT_*, ACT_THIENKHIEN) | activity.csv | 08, data/ |
| KC_042 | B | Dev | Dữ liệu dựng lại được từ đầu: run_all_v8.sh chạy xong, validate 0 lỗi | Chạy lại | tools/ |
| KC_043 | A | Tổng thể | Không thứ nào thêm cho có: chọn 10 thứ ngẫu nhiên, nếu bỏ đi thì một vòng lặp nào đó bị thiếu | Đọc q7, q9, q11 của 10 thẻ | data/ton_tai.csv |
| KC_044 | C | Tổng thể | Người chơi 18–35 không biết code/art đọc q6 + q11 hiểu ngay món đó giúp gì cho mình | Đọc 20 thẻ VAT_PHAM, chấm 1–5 | data/ton_tai.csv |
| KC_045 | C | Tổng thể | Đội 1 dev + 1 art làm nổi phạm vi v8 theo thứ tự ưu tiên ở file 17 và file 38 mục 7 | Đếm asset_list CHUA, ước giờ | 13, 17, 38 |
| KC_046 | B | Art | 40 bộ trang phục cảnh giới: mỗi phái đúng 8 bậc; bậc ACC/RECOLOR có bộ gốc cùng phái | outfit.csv | 40, data/ |
| KC_047 | B | Designer | Thêm sự kiện không sửa code: mọi món ngoại hình thuộc 1 gói content_pack có thật | fashion_piece.pack_id vs content_pack | 40, data/ |
| KC_048 | B | Cân bằng | Tiền thuốc ≤ 15% thu nhập cả với phái mất máu nhiều nhất, ở mọi cảnh giới | econ_thuoc.csv | 41 |
| KC_049 | B | Cân bằng | Phí cường hóa không giảm theo bậc; người chơi chuẩn tiêu/kiếm 0,85–1,0 từ Trúc Cơ | cuong_hoa_bac.csv, econ_sim.csv | 41 |
| KC_050 | B | Cân bằng | Mỗi phái thắng PvP trung bình 40–60% ở level 18, 36, 54 | pvp_matrix.csv | 42 |
| KC_051 | B | Cân bằng | Bản sắc: Kim cao nhất đơn mục tiêu, Hỏa dọn quái, Thổ sống sót, Thủy khống chế, Mộc hỗ trợ | sect_identity.csv | 42 |
| KC_052 | B | Dev | Mỗi phái ≥ 2 combo, effect thưởng đã gắn vào chiêu ăn; đủ 5 phản ứng tương sinh dùng TARGET_HAS_BUFF_ALLY | combo.csv, skill.csv, effect.csv | 43 |
| KC_053 | B | Art | Mọi chiêu chủ động và chiêu boss có vfx_spec; cảnh báo chiêu boss ≥ 1.000 ms; chiêu người chơi không dùng đỏ #FF3B3B | vfx_spec.csv | 43 |
| KC_054 | A | Tổng thể | Câu 7 của 10 thẻ ngẫu nhiên: mọi thứ nêu trong 'Bỏ … thì' có thật tham chiếu tới thẻ đó trong CSV | Đọc q7 + grep mã | data/ton_tai.csv, bo_di_mat_gi.csv |
| KC_055 | B | Cân bằng | Thời trang không bán sức mạnh quá 5%: trần Công/HP ≤ 500 bp, mọi món vĩnh viễn sự kiện có đường xu | fashion_cap.csv, shop.csv | 40 |
| KC_056 | B | Cân bằng | Thiên Kiếp: có chuẩn bị 55–75%, không chuẩn bị 10–25%; thắng Tâm Ma khi qua sét 0,75–0,95; chênh giữa 5 phái (có chuẩn bị) ≤ 25 điểm % | kiep_sim.csv | 47 |
| KC_057 | B | Cân bằng | Phẩm Kết Đan: 9 phẩm, ngưỡng máu còn giảm dần, thưởng máu giảm dần; phẩm 1 có thiên tượng + thông báo server | ket_dan_pham.csv | 47 |
| KC_058 | B | Cân bằng | Chiêu Văn: PvP ×0,3 (Bạo chỉ PvE = 0); mỗi Chiêu Văn cấp 5 quy đổi ≤ 4% sát thương (diem_suc_manh_bp ≤ 400); tổng ≤ +10%; một phái max Chiêu Văn trong PvP thêm ≤ 12 điểm % tỉ lệ thắng | chieu_van.csv, chieu_khieu.csv, chieu_van_pvp_test.csv | 47 |
| KC_059 | B | Kinh tế | Hạn sử dụng: giá tăng theo số ngày, bản 3 ngày không bán; mọi giá shop có han_ngay > 0 rẻ hơn bản vĩnh viễn cùng món | han_su_dung.csv, shop.csv | 45 |
| KC_060 | B | Kinh tế | Chỉ số ngẫu nhiên: tổng tỉ lệ phẩm mỗi dòng = 100%, khoảng giá trị liền nhau không chồng; tẩy chỉ bằng xu sự kiện/LT, không Linh Ngọc | fashion_roll.csv | 45 |
| KC_061 | B | Art | Trang phục giai đoạn 1: ≥ 10 bộ DA_VE; mọi bộ CHUA_VE có du_phong dẫn về bộ DA_VE, không vòng | outfit.csv | 47 |
| KC_062 | B | Vận hành | Lịch ngày: không 2 hoạt động SERVER trùng giờ; Đoạt Bảo mở ≥ Hóa Thần (lv 37), 40 người, 3 trận rút trước phút 20 | lich_ngay.csv, doat_bao_rule.csv | 47 |
| KC_063 | B | Kỹ thuật | Chơi thử: engine web và Python khớp 15/15; người chơi 1 giờ/ngày có trang phục vĩnh viễn ≥ 50% sự kiện; chênh ngày Vấn Đỉnh giữa 5 phái ≤ 10 | playtest_moc.csv, playtest_sukien.csv, playtest_parity.json | 48 |
| KC_064 | B | Dữ liệu | Mọi đối tượng nhiệm vụ (hoạt động, quái, cảnh giới) và mọi thực thể boss triệu hồi đều có dòng khai báo (LT29, LT30) | quest_objective.csv, boss_phase.csv, boss_object.csv | 49 |
| KC_065 | C | Kinh tế | Huyết Hoang Đoạt Bảo cho 1,2–1,8 lần linh thạch so với cày bãi cùng thời gian | playtest_doatbao.csv | 48 |
| KC_066 | C | Kinh tế | Cuối game không lạm phát: người chơi chuẩn và cày ở Vấn Đỉnh tiêu/kiếm ≥ 0,85 và tồn ≤ 3 ngày thu nhập | playtest_kinhte.csv | 49 |
| KC_067 | C | Kinh tế | Gift code: mỗi loại ≤ 4 giờ thu nhập, ≤ 6 giờ/tháng, đồ khóa, không Linh Ngọc lớn/trang bị/Chiêu Văn; quà là vật phẩm có thật | gift_code_loai.csv, gift_code_luat.csv, item.csv | 49 |
| KC_068 | B | Cân bằng | Tinh luyện: tỉ lệ giảm, phí tăng theo cấp; Tẩy Luyện Phù giá tăng ≥ 10%/lần trong tuần, mua bằng linh thạch; người chơi chuẩn chưa đưa hết 30 dòng lên cấp 5 ở ngày 260 | tinh_luyen.csv, dong_phu_luat.csv, shop.csv, playtest_moc.csv | 49 |

## 5. Tự kiểm của Lead GD trước khi giao (máy)

Lần chạy khi đóng gói v8: 28 khẳng định đo được, 28 đạt. KC_005 (câu 'vì sao tồn tại' trùng nhau) **lần đầu không đạt: 70% thẻ trùng nguyên văn**; đã thêm phần riêng của từng thứ vào câu 7, còn 2%. Phần lý do chung theo nhóm vẫn là mẫu – AI A nên đọc kỹ nhóm Vật phẩm, NPC, Kỹ năng.

Lần chạy khi đóng gói v9: 37 khẳng định đo được, 37 đạt (thêm KC_046–055: 40 bộ trang phục, gói nội dung, tiền thuốc, phí cường hóa, PvP 40–60%, bản sắc 5 phái, combo, VFX, trần buff thời trang). KC_053 lần đầu không đạt: chiêu boss MSK_B005_DAMDAT cảnh báo 800 ms – đã nâng mọi chiêu boss lên ≥ 1.000 ms. KC_005 nay 0% câu 7 trùng nhờ phần 'Bỏ … thì' sinh từ dữ liệu.
