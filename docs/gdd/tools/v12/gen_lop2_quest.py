#!/usr/bin/env python3
"""v12 – Nhiệm vụ lớp 1 (bổ sung B101, B103) + chuỗi chính tuyến lớp 2 theo truyện (Q108); NPC, thoại, cảnh phim, text.csv.
Chạy SAU gen_lop2_map.py và gen_lop2_boss.py."""
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
import _lib as L

# quest_id, chuoi, thu_tu, level, truoc, npc_nhan, npc_tra, tu_dong, ten, mo_ta
Q = [
 # ---- lớp 1 bổ sung (boss B101, B103 chưa có nhiệm vụ dẫn tới) ----
 ('QST_L1_01', 'CHINH', 31, 6, 'QST_MAIN_103', 'NPC_PB_910', 'NPC_PB_910', 1, 'Đan phòng mất trộm', 'Quản sự đan phòng nhờ bắt sư huynh ký danh trộm đan ở hậu viện (truyện ch.1–71: đệ tử ký danh bị chèn ép)'),
 ('QST_L1_02', 'CHINH', 41, 9, 'QST_MAIN_104', 'NPCR_CHUONGMON', 'NPCR_CHUONGMON', 1, 'Trận danh dự', 'Đệ tử Huyền Đạo Tông tới ép tông nhỏ sáp nhập; đấu 1:1 giữ danh dự ở sân đá Hắc Phong Cốc (truyện ch.58–68)'),
 # ---- lớp 2 chính tuyến ----
 ('QST_L2_00', 'CHINH', 60, 11, 'QST_MAIN_201', 'NPCR_TRUYENCONG', 'NPCR_TRUYENCONG', 1, 'Đạo tâm', 'Truyền Công trưởng lão hỏi: thuận trời mà đi, hay nghịch thiên cầu đạo? Chọn Thuận Tu hoặc Nghịch Tu (đổi được 1 lần)'),
 ('QST_NGHICH_1', 'NHANH', 1, 12, 'QST_L2_00', 'NPCR_TRUYENCONG', 'NPCR_TRUYENCONG', 0, 'Đoạt Cơ', 'Chỉ Nghịch Tu: lấy Trúc Cơ của thú hoang làm thuốc dẫn, cảm ngộ con đường nghịch thiên (truyện ch.81–85, Q34)'),
 ('QST_L2_01', 'CHINH', 61, 13, 'QST_MAIN_202', 'NPC_TRAM_202', 'NPC_TRAM_202', 1, 'Tin dữ trên đường Thiên Thủy', 'Trên đường tới Thiên Thủy Thành, nghe tin Hằng Nhạc bị Huyền Đạo Tông thôn tính; dọn khỉ đá chặn đường (ch.73)'),
 ('QST_L2_02', 'CHINH', 71, 15, 'QST_MAIN_203', 'NPC_TRAM_203', 'NPC_PB_911', 1, 'Đằng gia', 'Tới Đằng Gia Hoang Nguyên; gặp thôn dân Vương gia chạy nạn kể Đằng gia ức hiếp (ch.78)'),
 ('QST_L2_03', 'CHINH', 72, 15, 'QST_L2_02', 'NPC_PB_911', 'NPC_PB_911', 1, 'Phục kích', 'Nấp trong rừng đá chờ đoàn xe Đằng Lệ, ra tay trước (ch.103)'),
 ('QST_L2_04', 'CHINH', 73, 16, 'QST_L2_03', 'NPC_PB_911', 'NPCR_CHUONGMON', 1, 'Huyết thù', 'Đằng Hóa Nguyên trả thù, Vương gia thôn gặp nạn; người chơi bị truy, phải rời Triệu Quốc (ch.103–104)'),
 ('QST_L2_05', 'CHINH', 74, 16, 'QST_L2_04', 'NPCR_CHUONGMON', 'NPC_KHENUT_201', 1, 'Thoát Quyết Minh', 'Chạy qua hẻm Quyết Minh Cốc dưới bóng lão tổ truy sát, tới khe nứt không gian (B207)'),
 ('QST_L2_06', 'CHINH', 75, 16, 'QST_L2_05', 'NPC_KHENUT_201', 'NPC_TANHON_802', 1, 'Vực Ngoại Chiến Trường', 'Rơi vào Vực Ngoại; chọn phe Hỏa Phần hoặc Tuyên Vũ; diệt du hồn; gặp tướng hồn (ch.118, tàn hồn 2)'),
 ('QST_L2_07', 'CHINH', 76, 17, 'QST_L2_06', 'NPC_TRAM_204', 'NPC_TRAM_204', 1, 'Thi Âm cổ mộ', 'Thu Cốt Bà chỉ đường vào cổ mộ Thi Âm Tông; đốt quan tài, hạ thi vương (ch.92–94)'),
 ('QST_L2_08', 'CHINH', 78, 18, 'QST_MAIN_204', 'NPC_HOAPHAN_002', 'NPC_HOAPHAN_002', 1, 'Hỏa Phần Hỏa Sơn', 'Theo sứ Hỏa Phần tới núi lửa, cùng cả server đánh Hỏa Thú lão tổ (ch.127–133)'),
 ('QST_L2_09', 'CHINH', 79, 18, 'QST_L2_08', 'NPCR_CHUONGMON', 'NPCR_CHUONGMON', 1, 'Tỏa Quốc', 'Đằng Hóa Nguyên dựng Tỏa Quốc Đại Trận khóa cả vùng; phải kết Đan để đủ sức qua truyền tống cổ (ch.137–140)'),
 ('QST_L2_10', 'CHINH', 82, 19, 'QST_MAIN_301', 'NPCR_CHUONGMON', 'NPC_COTRAN_008', 1, 'Bờ Tu Ma Hải', 'Qua đèo Lạc Hà tới thành ven biển, nhận tin Tu Ma Hải đang loạn (ch.140–141)'),
 ('QST_L2_11', 'CHINH', 83, 20, 'QST_L2_10', 'NPC_TRAM_301', 'NPC_PB_913', 1, 'Đấu Tà Phái', 'Độc Y Tán Nhân nhờ diệt chưởng môn Đấu Tà Phái hút máu tu sĩ qua đường (ch.141)'),
 ('QST_L2_12', 'CHINH', 85, 23, 'QST_MAIN_303', 'NPC_TRAM_302', 'NPC_PB_914', 1, 'Kiếm linh lắm mồm', 'Thanh kiếm gãy ở Thiên Xà Cốc biết nói; hạ rồi thu phục kiếm linh làm khí linh (kiểu Hứa Lập Quốc, ~ch.160 ⚠)'),
 ('QST_L2_13', 'CHINH', 87, 24, 'QST_MAIN_304', 'NPC_TRAM_304', 'NPC_TRAM_304', 1, 'Vạn Ma truy sát lệnh', 'Ra Tu Ma Ngoại Hải (vùng PK tự do); nghe về lệnh truy sát trăm ngày; dọn thủy quái quanh bến (ch.151)'),
 ('QST_L2_14', 'CHINH', 88, 25, 'QST_L2_13', 'NPC_TRAM_304', 'NPC_COTHAN_304', 1, 'Cổ Thần Chi Địa', 'Lão quái Nội Hải ép người chơi dẫn đường vào xác Cổ Thần; qua tầng Thổ Hành (ch.168–172)'),
 ('QST_L2_15', 'CHINH', 89, 26, 'QST_L2_14', 'NPC_COTHAN_304', 'NPC_COTHAN_304', 1, 'Cấm Chế Sơn', 'Phá mê cung cấm chế, nhận Cấm Chế Tàn Thiên (ch.178–179). Lão quái nhìn người chơi bằng ánh mắt lạ…'),
 # ---- nhánh: tàn hồn 2 ----
 ('QST_TH_2', 'NHANH', 1, 19, 'QST_L2_06', 'NPC_TANHON_802', 'NPC_TANHON_802', 0, 'Thân xác tướng hồn', 'Tướng hồn Vực Ngoại nhờ tìm thân xác chôn ở bờ Tu Ma Hải (tan_hon_loi THL_13)'),
]
# Sửa chuỗi cũ cho khớp (thứ tự, level, người trao)
SUA = {
 'QST_MAIN_104': dict(quest_truoc='QST_L1_01'),
 'QST_MAIN_202': dict(quest_truoc='QST_L2_00'),
 'QST_MAIN_105': dict(quest_truoc='QST_L1_02'),
 'QST_MAIN_302': dict(level_yc='14', quest_truoc='QST_L2_01', npc_nhan='NPC_GIATOC_002', npc_tra='NPC_GIATOC_002', thu_tu='62'),
 'QST_MAIN_203': dict(quest_truoc='QST_MAIN_302', thu_tu='63'),
 'QST_MAIN_204': dict(quest_truoc='QST_L2_07', thu_tu='77'),
 'QST_MAIN_301': dict(quest_truoc='QST_L2_09', thu_tu='81'),
 'QST_MAIN_303': dict(quest_truoc='QST_L2_11', thu_tu='84'),
 'QST_MAIN_304': dict(quest_truoc='QST_L2_12', thu_tu='86'),
 'QST_MAIN_305': dict(quest_truoc='QST_L2_15', thu_tu='90'),
}
# quest, stt, loai, doi_tuong, so_luong, map, x, y, ti_le, mo_ta
OBJ = [
 ('QST_L1_01', 1, 'TALK', 'NPC_PB_910', 1, 'MAP_002', 14, 12, '', 'Gặp Đan Phòng Quản Sự'),
 ('QST_L1_01', 2, 'CLEAR_DUNGEON', 'ACT_PB_B101', 1, 'MAP_910', '', '', '', 'Bắt sư huynh tham đan ở hậu viện'),
 ('QST_L1_02', 1, 'REACH', 'MAP_104', 1, 'MAP_104', 44, 10, '', 'Tới sân đá đỉnh hẻm Hắc Phong Cốc'),
 ('QST_L1_02', 2, 'CLEAR_DUNGEON', 'ACT_B103', 1, 'MAP_104', 44, 10, '', 'Thắng đệ tử Huyền Đạo Tông (1 đấu 1)'),
 ('QST_L2_00', 1, 'TALK', 'NPCR_TRUYENCONG', 1, 'SECT_HOME', '', '', '', 'Nghe Truyền Công trưởng lão'),
 ('QST_L2_00', 2, 'CHOOSE_DAOTAM', '', 1, '', '', '', '', 'Chọn Thuận Tu hoặc Nghịch Tu'),
 ('QST_NGHICH_1', 1, 'KILL', 'MOB_012', 30, 'MAP_202', '', '', '', 'Hạ Nham Thử lấy yêu khí (0/30)'),
 ('QST_NGHICH_1', 2, 'MEDITATE', '', 1, 'SECT_HOME', '', '', '', 'Ngồi thiền ở tông, luyện hóa yêu khí'),
 ('QST_L2_01', 1, 'TALK', 'NPC_TRAM_202', 1, 'MAP_202', 27, 3, '', 'Nghe Thạch Đồng kể tin Hằng Nhạc'),
 ('QST_L2_01', 2, 'KILL', 'MOB_011', 20, 'MAP_202', '', '', '', 'Dọn Thanh Thạch Hầu chặn đường (0/20)'),
 ('QST_L2_02', 1, 'REACH', 'MAP_203', 1, 'MAP_203', 30, 20, '', 'Tới trạm gác Đằng gia bỏ hoang'),
 ('QST_L2_02', 2, 'TALK', 'NPC_PB_911', 1, 'MAP_203', 52, 8, '', 'Nói chuyện với thôn dân chạy nạn'),
 ('QST_L2_03', 1, 'CLEAR_DUNGEON', 'ACT_PB_B201', 1, 'MAP_911', '', '', '', 'Phục kích đoàn xe Đằng Lệ'),
 ('QST_L2_04', 1, 'CUTSCENE', 'CS_DANGGIA', 1, '', '', '', '', 'Xem: Đằng gia báo thù'),
 ('QST_L2_04', 2, 'TALK', 'NPCR_CHUONGMON', 1, 'SECT_HOME', '', '', '', 'Về tông báo tin'),
 ('QST_L2_05', 1, 'CLEAR_DUNGEON', 'ACT_B207', 1, 'MAP_201', 42, 8, '', 'Chạy tới khe nứt trong 90 giây (bóng lão tổ truy sát)'),
 ('QST_L2_06', 1, 'CUTSCENE', 'CS_VUCNGOAI', 1, '', '', '', '', 'Xem: rơi vào Vực Ngoại'),
 ('QST_L2_06', 2, 'TALK', 'NPC_VUCNGOAI_002', 1, 'MAP_002', 30, 18, '', 'Chọn phe với Sứ Giả Chiến Trường (nhận lệnh bài phe)'),
 ('QST_L2_06', 3, 'KILL', 'MOB_DUHON', 20, 'MAP_802', '', '', '', 'Diệt Du Hồn (0/20)'),
 ('QST_L2_06', 4, 'TALK', 'NPC_TANHON_802', 1, 'MAP_802', 32, 30, '', 'Gặp tướng hồn dưới đài trung tâm'),
 ('QST_L2_07', 1, 'TALK', 'NPC_TRAM_204', 1, 'MAP_204', 3, 25, '', 'Hỏi Thu Cốt Bà đường vào cổ mộ'),
 ('QST_L2_07', 2, 'CLEAR_DUNGEON', 'ACT_PB_B202', 1, 'MAP_912', '', '', '', 'Hạ thi vương Thi Âm Tông'),
 ('QST_L2_08', 1, 'BOSS_PARTICIPATE', 'ACT_HOATHU', 1, 'MAP_920', '', '', '', 'Đánh Hỏa Thú lão tổ (12h hoặc 20h)'),
 ('QST_L2_09', 1, 'CUTSCENE', 'CS_TOAQUOC', 1, '', '', '', '', 'Xem: Tỏa Quốc Đại Trận'),
 ('QST_L2_09', 2, 'BREAKTHROUGH', 'REALM_03', 1, '', '', '', '', 'Kết Đan'),
 ('QST_L2_10', 1, 'REACH', 'MAP_008', 1, 'MAP_008', 26, 20, '', 'Qua đèo Lạc Hà tới thành ven biển'),
 ('QST_L2_10', 2, 'TALK', 'NPC_COTRAN_008', 1, 'MAP_008', 28, 18, '', 'Hỏi Cổ Trận Thủ về Tu Ma Hải'),
 ('QST_L2_11', 1, 'TALK', 'NPC_TRAM_301', 1, 'MAP_301', 29, 3, '', 'Nghe Độc Y Tán Nhân'),
 ('QST_L2_11', 2, 'CLEAR_DUNGEON', 'ACT_PB_B301', 1, 'MAP_913', '', '', '', 'Diệt chưởng môn Đấu Tà Phái'),
 ('QST_L2_12', 1, 'TALK', 'NPC_PB_914', 1, 'MAP_302', 28, 26, '', 'Nghe thanh kiếm gãy… chửi'),
 ('QST_L2_12', 2, 'CLEAR_DUNGEON', 'ACT_PB_B302', 1, 'MAP_914', '', '', '', 'Hạ rồi thu phục kiếm linh'),
 ('QST_L2_13', 1, 'REACH', 'MAP_304', 1, 'MAP_304', 38, 12, '', 'Tới bến thuyền Tu Ma Ngoại Hải'),
 ('QST_L2_13', 2, 'TALK', 'NPC_TRAM_304', 1, 'MAP_304', 60, 21, '', 'Ngư Ông kể về lệnh truy sát trăm ngày'),
 ('QST_L2_13', 3, 'KILL', 'MOB_023', 30, 'MAP_304', '', '', '', 'Dọn Thủy Quái quanh bến (0/30)'),
 ('QST_L2_14', 1, 'TALK', 'NPC_COTHAN_304', 1, 'MAP_304', 34, 28, '', 'Bị lão quái Nội Hải "mời" dẫn đường'),
 ('QST_L2_14', 2, 'CUTSCENE', 'CS_COTHAN', 1, '', '', '', '', 'Xem: xác Cổ Thần'),
 ('QST_L2_14', 3, 'CLEAR_DUNGEON', 'ACT_PB_B305', 1, 'MAP_921', '', '', '', 'Qua Thổ Hành Chi Địa'),
 ('QST_L2_15', 1, 'CLEAR_DUNGEON', 'ACT_PB_B306', 1, 'MAP_922', '', '', '', 'Phá mê cung Cấm Chế Sơn'),
 ('QST_TH_2', 1, 'TALK', 'NPC_TANHON_802', 1, 'MAP_802', 32, 30, '', 'Nghe tướng hồn nhờ'),
 ('QST_TH_2', 2, 'REACH', 'MAP_304', 1, 'MAP_304', 12, 24, '', 'Tìm mộ tướng ở bờ Tây Tu Ma Ngoại Hải'),
 ('QST_TH_2', 3, 'TALK', 'NPC_TANHON_802', 1, 'MAP_802', 32, 30, '', 'Báo lại tướng hồn'),
]
# quest, loai, ma, so_luong, tham_so
REW = [
 ('QST_TT_01', 'TU_VI', '', 5, 'don_vi=phut_treo'), ('QST_TT_03', 'TU_VI', '', 5, 'don_vi=phut_treo'), ('QST_TT_06', 'TU_VI', '', 10, 'don_vi=phut_treo'),
 ('QST_TT_09', 'TU_VI', '', 10, 'don_vi=phut_treo'), ('QST_TT_11', 'TU_VI', '', 10, 'don_vi=phut_treo'),
 ('QST_L1_01', 'TU_VI', '', 30, 'don_vi=phut_treo'), ('QST_L1_01', 'ITEM', 'PIL_HP_1', 5, ''),
 ('QST_L1_02', 'TU_VI', '', 45, 'don_vi=phut_treo'), ('QST_L1_02', 'ITEM', 'STN_CH_02', 2, ''),
 ('QST_L2_00', 'UNLOCK', 'FEAT_DAOTAM', 1, ''), ('QST_L2_00', 'TU_VI', '', 30, 'don_vi=phut_treo'),
 ('QST_NGHICH_1', 'TU_VI', '', 60, 'don_vi=phut_treo'), ('QST_NGHICH_1', 'ITEM', 'STN_CH_03', 2, ''),
 ('QST_L2_01', 'TU_VI', '', 60, 'don_vi=phut_treo'), ('QST_L2_01', 'CURRENCY', 'CUR_LT_KHOA', 400, ''),
 ('QST_L2_02', 'TU_VI', '', 45, 'don_vi=phut_treo'),
 ('QST_L2_03', 'TU_VI', '', 90, 'don_vi=phut_treo'), ('QST_L2_03', 'EQUIP_GEN', '', 1, 'bac=1;o=VK;pham=2'),
 ('QST_L2_04', 'TU_VI', '', 45, 'don_vi=phut_treo'),
 ('QST_L2_05', 'TU_VI', '', 60, 'don_vi=phut_treo'),
 ('QST_L2_06', 'TU_VI', '', 90, 'don_vi=phut_treo'), ('QST_L2_06', 'ITEM', 'ITM_LENH_PHE', 1, ''), ('QST_L2_06', 'UNLOCK', 'FEAT_VUCNGOAI', 1, ''),
 ('QST_L2_07', 'TU_VI', '', 120, 'don_vi=phut_treo'), ('QST_L2_07', 'EQUIP_GEN', '', 1, 'bac=1;o=AO;pham=2'),
 ('QST_L2_08', 'TU_VI', '', 90, 'don_vi=phut_treo'), ('QST_L2_08', 'ITEM', 'ITM_TRUNG_LT_THUONG', 1, ''),
 ('QST_L2_09', 'TU_VI', '', 60, 'don_vi=phut_treo'),
 ('QST_L2_10', 'TU_VI', '', 60, 'don_vi=phut_treo'), ('QST_L2_10', 'CURRENCY', 'CUR_LT_KHOA', 2000, ''),
 ('QST_L2_11', 'TU_VI', '', 120, 'don_vi=phut_treo'), ('QST_L2_11', 'EQUIP_GEN', '', 1, 'bac=2;o=VK;pham=2'),
 ('QST_L2_12', 'TU_VI', '', 120, 'don_vi=phut_treo'), ('QST_L2_12', 'ITEM', 'ITM_KHILINH_AN', 1, ''),
 ('QST_L2_13', 'TU_VI', '', 90, 'don_vi=phut_treo'),
 ('QST_L2_14', 'TU_VI', '', 150, 'don_vi=phut_treo'), ('QST_L2_14', 'ITEM', 'ITM_BANGTINH_KYUC', 1, ''),
 ('QST_L2_15', 'TU_VI', '', 150, 'don_vi=phut_treo'), ('QST_L2_15', 'ITEM', 'ITM_CAMCHE_TANTHIEN', 1, ''), ('QST_L2_15', 'EQUIP_GEN', '', 1, 'bac=2;o=AO;pham=3'),
 ('QST_TH_2', 'TU_VI', '', 120, 'don_vi=phut_treo'), ('QST_TH_2', 'CURRENCY', 'CUR_LT_KHOA', 3000, ''),
]
NPC_MOI = [dict(npc_id='NPC_TANHON_802', map_id='MAP_802', x='32', y='30', huong='PHAI', sect_id='', vai_tro='', chuc_nang='QUEST', tham_chieu='TH_TUONGHON', hien_khi_quest='',
                _ten='Tướng hồn Vực Ngoại', _ngoai_hinh='Hồn tướng giáp cổ rách, nửa trong suốt màu xanh xám, cầm giáo gãy (tàn hồn 2, Q71)')]
THOAI = [
 ('NPC_KHENUT_201', 'Khe Nứt Không Gian', '(Khe nứt rung lên. Bên kia là gió đen và tiếng gào.)', '(Chạm vào sẽ bị hút sang Vực Ngoại Chiến Trường.)', '(Chỉ người từ Trúc Cơ 6 trở lên chịu nổi hắc phong.)'),
 ('NPC_VUCNGOAI_002', 'Sứ Giả Chiến Trường', 'Hỏa Phần hay Tuyên Vũ? Chọn một, đừng hối hận trong tuần này.', 'Du hồn tinh đổi được đồ ở chỗ ta.', 'Chủ nhật 8 giờ tối, hai tướng quân ra trận. Đừng vắng mặt.'),
 ('NPC_PB_911', 'Thôn dân chạy nạn', 'Đằng gia… chúng đốt cả kho thóc của thôn.', 'Đoàn xe của cậu chủ Đằng Lệ hay đi qua rừng đá phía Đông.', 'Ngài nấp kỹ nhé, bọn hộ vệ tinh mắt lắm.'),
 ('NPC_PB_912', 'Cửa Cổ Mộ Thi Âm', '(Mùi tử khí bốc ra từ khe đá.)', '(Có bốn bóng quan tài lờ mờ phía trong.)', '(Cần ít nhất 2 người để vào.)'),
 ('NPC_PB_913', 'Ma tu canh cửa', 'Muốn vào ma điện? Để lại máu của ngươi.', 'Chưởng môn đang luyện công, đừng làm phiền… à mà phiền cũng được.', 'Bốn cột huyết trận kia đẹp không? Toàn máu người cả đấy.'),
 ('NPC_PB_914', 'Thanh kiếm gãy biết nói', 'Nhìn cái gì? Chưa thấy kiếm đẹp trai bao giờ à?', 'Thả ta ra! À không, đừng thả, ta tự ra được!', 'Ngươi mà thắng được ta thì ta… ta theo hầu ngươi. Nói chơi thôi!'),
 ('NPC_HOAPHAN_002', 'Hỏa Phần Sứ', 'Hỏa Thú lão tổ tỉnh dậy vào 12 giờ trưa và 8 giờ tối.', 'Học nhịp núi lửa, đừng đứng trong vòng đỏ.', 'May mắn thì nhặt được trứng Thú Hỏa Phần.'),
 ('NPC_HOAPHAN_008', 'Hỏa Phần Sứ', 'Hỏa Thú lão tổ tỉnh dậy vào 12 giờ trưa và 8 giờ tối.', 'Học nhịp núi lửa, đừng đứng trong vòng đỏ.', 'May mắn thì nhặt được trứng Thú Hỏa Phần.'),
 ('NPC_COTHAN_304', 'Lão Quái Nội Hải', 'Tiểu tử, dẫn đường cho lão phu. Không đi cũng phải đi.', 'Trong xác Cổ Thần có thứ lão phu cần. Ngươi chỉ cần… đi trước.', 'Đừng sợ, lão phu sẽ "bảo vệ" ngươi.'),
 ('NPC_GIATOC_002', 'Gia Tộc Điện Phân Đường', 'Trúc Cơ 5 trở lên là lập được gia tộc, cần Gia Tộc Lệnh và 50.000 linh thạch.', 'Chưa đủ người thì xin vào gia tộc có sẵn.', 'Gia tộc mạnh thì Thứ Bảy được tranh Chiến Vực.'),
 ('NPC_PB_910', 'Đan Phòng Quản Sự', 'Lại mất đan! Chắc chắn là tên ký danh đó.', 'Hắn trốn ở hậu viện, ngươi đi bắt giúp ta.', 'Nhớ né bình đan hắn ném, nổ đau lắm.'),
 ('NPC_TANHON_802', 'Tướng hồn Vực Ngoại', 'Ta đã chết ba trăm năm… vẫn chưa được về.', 'Thân xác ta chôn ở bờ Tây Tu Ma Hải. Tìm giúp ta.', 'Du hồn quanh đây là binh lính của ta năm xưa.'),
]
CUTSCENE = [
 ('CS_GUONG_1', '', 20, 1, 'Lão Lâm; người chơi', 'Mảnh gương cổ lóe sáng trong tay, hiện hình bóng một tông môn đổ nát rồi tắt (mồi Tàng Kinh Các, QST_MAIN_204)'),
 ('CS_DANGGIA', 'MAP_001', 25, 1, 'Đằng Hóa Nguyên (bóng, không lộ mặt); thôn dân', 'Đêm, lửa trên mái nhà Vương Gia Thôn; một luồng thần thức khổng lồ quét qua; giọng nói: "Kẻ giết cháu ta… trốn đi đâu?" Dừng ở cảnh người chơi siết tay. Độ tàn khốc theo mức phim (Q97): không thấy xác, chỉ thấy lửa và bóng'),
 ('CS_VUCNGOAI', 'MAP_802', 20, 1, 'Người chơi; du hồn', 'Khe nứt nuốt người chơi; rơi giữa các đảo đá trôi; hắc phong thổi qua; du hồn tụ lại nhìn; hai lá cờ phe ở xa'),
 ('CS_TOAQUOC', 'MAP_002', 25, 1, 'Đằng Hóa Nguyên (bóng); chưởng môn', 'Màn sáng vàng úp xuống cả vùng; Truyền Tống Trận tắt; chưởng môn: "Chỉ còn trận cổ ở Lạc Hà. Kết Đan rồi hãy đi." (ch.137–140)'),
 ('CS_COTHAN', 'MAP_921', 25, 1, 'Lão quái Nội Hải; người chơi', 'Xác khổng lồ nằm giữa biển; cửa mở trên ngực; lão quái đẩy người chơi đi trước: "Đi đi, tiểu tử."'),
]
UNLOCK_MOI = [('FEAT_VUCNGOAI', 16, 'QST_L2_06', 'UI_BTN_VUCNGOAI', 1, 'thiet_ke_lop2.md §3', 'Vực Ngoại Chiến Trường')]


def chay():
    qc = L.cot('quest.csv')
    rows = [dict(zip(qc, [a, b, str(c), str(d), e, f, g, str(h), i, j])) for a, b, c, d, e, f, g, h, i, j in Q]
    L.gop('quest.csv', rows, ('quest_id',))
    qs = L.doc('quest.csv')
    for r in qs:
        if r['quest_id'] in SUA: r.update(SUA[r['quest_id']])
    L.ghi('quest.csv', qs, qc)
    ids = {q[0] for q in Q}
    L.xoa_theo('quest_objective.csv', lambda r: r['quest_id'] in ids)
    oc = L.cot('quest_objective.csv')
    L.ghi('quest_objective.csv', L.doc('quest_objective.csv') + [dict(zip(oc, map(str, o))) for o in OBJ], oc)
    # mục tiêu cũ của QST_MAIN_302: lập/vào gia tộc ở Hằng Nhạc Trấn
    ob = L.doc('quest_objective.csv')
    for r in ob:
        if r['quest_id'] == 'QST_MAIN_302': r['map_id'] = 'MAP_002'
    L.ghi('quest_objective.csv', ob, oc)
    rw = {r[0] for r in REW}
    L.xoa_theo('quest_reward.csv', lambda r: r['quest_id'] in rw and r['quest_id'] not in ('QST_TT_10',) and not r['quest_id'].startswith('QST_MAIN'))
    rc = L.cot('quest_reward.csv')
    L.ghi('quest_reward.csv', L.doc('quest_reward.csv') + [dict(zip(rc, map(str, x))) for x in REW], rc)
    L.gop('npc.csv', NPC_MOI, ('npc_id',))
    # NPC sứ giả chiến trường kiêm shop phe
    nps = L.doc('npc.csv')
    for r in nps:
        if r['npc_id'] == 'NPC_VUCNGOAI_002': r['chuc_nang'], r['tham_chieu'] = 'WARZONE_ENTRY;SHOP', 'SHOP_PHE'
    L.ghi('npc.csv', nps)
    L.gop('npc_dialogue.csv', [dict(npc_id=a, ten=b, cau_1=c, cau_2=d, cau_3=e) for a, b, c, d, e in THOAI], ('npc_id',))
    s = L.schema()
    L.bang(s, 'cutscene', 'cutscene.csv', 'cs_id', 'v12: cảnh phim ngắn (Q42: ≤ 30 giây, bỏ qua được)', [
        ('cs_id', 'id', ''), ('map_id', 'ref:map?', 'Bối cảnh'), ('do_dai_giay', 'int', '≤ 30'), ('bo_qua_duoc', 'int', '1 = có nút bỏ qua'),
        ('nhan_vat', 'text', ''), ('_kich_ban', 'text', 'Kịch bản ngắn: thấy gì, nghe gì')])
    L.ghi_schema(s)
    L.ghi('cutscene.csv', [dict(cs_id=a, map_id=b, do_dai_giay=str(c), bo_qua_duoc=str(d), nhan_vat=e, _kich_ban=f) for a, b, c, d, e, f in CUTSCENE],
          ['cs_id', 'map_id', 'do_dai_giay', 'bo_qua_duoc', 'nhan_vat', '_kich_ban'])
    uc = L.cot('unlock.csv')
    L.gop('unlock.csv', [dict(zip(uc, map(str, u))) for u in UNLOCK_MOI], ('unlock_id',))
    # B101 / B103 / B207 gắn nhiệm vụ
    npcs = L.doc('npc.csv')
    for r in npcs:
        if r['npc_id'] == 'NPC_PB_910': r['hien_khi_quest'] = ''
    L.ghi('npc.csv', npcs)
    bd = L.doc('boss_dat.csv')
    for r in bd:
        if r['boss_id'] == 'BOSS_B101': r['luot'] = '1 lần theo nhiệm vụ QST_L1_01; sau đó 1 lượt/ngày (ôn tập, thưởng nhỏ)'
        if r['boss_id'] == 'BOSS_B103': r['luot'] = '1 lần theo nhiệm vụ QST_L1_02 (thua đánh lại ngay)'
    L.ghi('boss_dat.csv', bd)
    lam_text()
    print('quest', len(L.doc('quest.csv')), 'obj', len(L.doc('quest_objective.csv')), 'reward', len(L.doc('quest_reward.csv')))


def lam_text():
    tx = L.doc('text.csv'); have = {r['key'] for r in tx}
    them = []
    def t(k, v):
        if k not in have and v: them.append(dict(key=k, vi=v)); have.add(k)
    for f, k, n in (('map.csv', 'map_id', '_ten'), ('mob.csv', 'mob_id', '_ten'), ('npc.csv', 'npc_id', '_ten'), ('quest.csv', 'quest_id', '_ten'),
                    ('boss.csv', 'boss_id', '_ten'), ('mob_skill.csv', 'mskill_id', '_ten'), ('unlock.csv', 'unlock_id', '_ten'), ('item.csv', 'item_id', 'ten')):
        for r in L.doc(f): t('name.' + r[k], r.get(n, ''))
    for r in L.doc('quest.csv'): t('desc.' + r['quest_id'], r['_mo_ta'])
    for r in L.doc('quest_objective.csv'): t(f"obj.{r['quest_id']}.{r['stt']}", r['_mo_ta'])
    for a, b, c, d, e in THOAI:
        for i, cau in enumerate((c, d, e), 1): t(f'talk.{a}.{i}', cau)
    L.ghi('text.csv', tx + them, ['key', 'vi'])
    print('text +', len(them))


if __name__ == '__main__':
    chay()
