#!/usr/bin/env python3
"""v12 – Map lớp 2 (Q108). Studio chạy; chạy lại nhiều lần cho cùng kết quả.
Ghi: map.csv (tên + 9 map mới), map_brief.csv, world_map.csv, spawn.csv (bãi lớp 2), map_duong.csv,
map_thong_so_lop2.csv, map_luat.csv (mọi map), mob.csv (quái mới), drop_map.csv, npc.csv (cửa vào), asset_list.csv (OBJ_ lớp 2)."""
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
import _lib as L

# ---------- 1. Đổi tên 4 map theo truyện (Q108) ----------
DOI_TEN = {'MAP_202': 'Thiên Thủy Cương', 'MAP_203': 'Đằng Gia Hoang Nguyên', 'MAP_204': 'Thi Âm Lĩnh', 'MAP_304': 'Tu Ma Ngoại Hải'}

# ---------- 2. Map mới ----------
# map_id, loai, realm, lv_min, lv_max, tileset, rong, cao, ten
MAP_MOI = [
    ('MAP_802', 'PK', 'REALM_02', 15, 27, 'TS_ND', 64, 48, 'Vực Ngoại Chiến Trường'),
    ('MAP_911', 'INSTANCE', 'REALM_02', 15, 18, 'TS_DL', 40, 30, 'Đằng Gia Phục Kích'),
    ('MAP_912', 'INSTANCE', 'REALM_02', 17, 18, 'TS_ND', 40, 30, 'Thi Âm Cổ Mộ'),
    ('MAP_913', 'INSTANCE', 'REALM_03', 20, 27, 'TS_DL', 40, 30, 'Đấu Tà Ma Điện'),
    ('MAP_914', 'INSTANCE', 'REALM_03', 23, 27, 'TS_ND', 40, 30, 'Kiếm Mộ Cốc'),
    ('MAP_920', 'SUKIEN', 'REALM_02', 16, 27, 'TS_DL', 48, 36, 'Hỏa Phần Hỏa Sơn'),
    ('MAP_921', 'INSTANCE', 'REALM_03', 25, 27, 'TS_ND', 48, 48, 'Thổ Hành Chi Địa'),
    ('MAP_922', 'INSTANCE', 'REALM_03', 26, 27, 'TS_ND', 48, 48, 'Cấm Chế Sơn'),
    ('MAP_910', 'INSTANCE', 'REALM_01', 5, 9, 'TS_TM', 32, 24, 'Đan Phòng Hậu Viện'),   # B101 lớp 1
]

# ---------- 3. map_brief cho map mới + chỉnh map đổi tên ----------
BRIEF = {
 'MAP_202': (3, 'Đồi đá xanh lô nhô có hang, dọc đường núi tới Thiên Thủy Thành', 'Lòng hang (tinh anh)', 'Đồi đá thấp, đường núi', 'Mỏm đá cao nhìn thấy Thiên Thủy Thành ở nền xa', '', 0, 2, 2, 'Khu A: tầng 1; Khu B: tầng 2; Khu C: tầng 1; Khu D: tầng 2', 'Thạch Hầu Đại Thánh', 2, 'đất hang → đá xanh; đá xanh → mỏm cao'),
 'MAP_203': (2, 'Hoang nguyên đá đỏ bậc thấp quanh Đằng Gia Thành; rừng đá đỏ phía Đông', 'Lòng chảo cát', 'Cao nguyên đá đỏ, trạm gác Đằng gia bỏ hoang', '', '', 0, 2, 1, 'Khu A: tầng 1; Khu B: tầng 1; Khu C: tầng 0; Khu D: tầng 0', 'Huyết Ngưu Ma', 1, 'cát đỏ → đá đỏ'),
 'MAP_204': (3, 'Đồi cây khô ba bậc, đất Thi Âm Tông: thung xương, mộ cổ, cờ hồn', 'Thung xương thú', 'Sườn cây khô, mộ đá', 'Đỉnh đồi gió, cổng cổ mộ', '', 0, 2, 2, 'Khu A: tầng 0; Khu B: tầng 1; Khu C: tầng 2; Khu D: tầng 1', 'Khô Lâu Tướng Quân', 2, 'đất xám → đá khô; đá khô → đỉnh'),
 'MAP_304': (3, 'Vịnh biển Ngoại Hải Tu Ma Hải: bờ cát, rạn đá, đảo giữa vịnh có miếu đảo chủ', 'Mặt biển (không đi, thuyền/phi kiếm)', 'Bờ cát và rạn đá (4 khu)', 'Đảo giữa vịnh: miếu hải yêu, linh mạch', '', 1, 2, 2, 'Khu A: tầng 1; Khu B: tầng 1; Khu C: tầng 1; Khu D: tầng 1', 'Long Quy Lão Tổ', 2, 'nước biển → cát; cát → đá rạn → đảo cỏ'),
 'MAP_802': (3, 'Không gian vỡ ngoài khe nứt: đảo đá trôi trên hư không, hắc phong thổi theo đợt; hai doanh trại phe ở hai đầu', 'Hư không (không đi, rơi = về doanh trại)', 'Đảo đá lớn: doanh trại 2 phe, 4 bãi du hồn', 'Đài trung tâm: hang Du Hồn Vương, xác pháp bảo cắm đá', '', 6, 6, 2, 'Khu A, B, C, D: tầng 1', '', '', 'hư không → đá tím đen; đá → đài cao'),
 'MAP_911': (2, 'Rừng đá đỏ có bụi rậm để nấp; đoàn xe Đằng gia đi qua hẻm', 'Hẻm đá (đường xe)', 'Gờ đá có bụi nấp hai bên', '', '', 0, 2, '', 'Không có khu quái; lính hộ vệ theo đợt (boss_object)', '', '', 'cát đỏ → đá đỏ + bụi'),
 'MAP_912': (2, 'Cổ mộ dưới lòng đất Thi Âm Tông: hành lang quan tài, sảnh thi vương', 'Hành lang mộ', 'Sảnh thi vương có 4 quan tài đá', '', '', 0, 1, '', 'Không có khu quái; thi binh theo pha', '', '', 'đá mộ → sàn sảnh'),
 'MAP_913': (2, 'Ma điện Đấu Tà Phái giữa đầm độc: sàn huyết trận, 4 cột hút máu', 'Đầm độc quanh điện (không đi)', 'Sàn điện, 4 cột huyết trận', '', '', 0, 1, '', 'Không có khu quái', '', '', 'bùn độc → đá đen huyết văn'),
 'MAP_914': (2, 'Thung lũng mộ kiếm: hàng nghìn kiếm gãy cắm đất, kiếm linh ẩn trong thanh kiếm lớn nhất', 'Thung mộ kiếm', 'Bệ kiếm lớn giữa thung', '', '', 0, 1, '', 'Không có khu quái', '', '', 'đất xám → đá kiếm'),
 'MAP_920': (2, 'Miệng núi lửa Hỏa Phần: dung nham phun theo nhịp, nền đá đen nứt đỏ', 'Hồ dung nham (không đi)', 'Vành miệng núi lửa – sân đấu', '', '', 0, 3, '', 'Không có khu quái; boss B205', '', '', 'dung nham → đá đen'),
 'MAP_921': (2, 'Thổ Hành Chi Địa trong xác Cổ Thần: sàn đất ô vuông sụp theo nhịp, cột xương', 'Vực sâu dưới ô sụp', 'Sàn ô đất 6×6', '', '', 0, 1, '', 'Không có khu quái; khôi lỗi theo pha', '', '', 'đất vàng ô → vực'),
 'MAP_922': (2, 'Cấm Chế Sơn: mê cung 5 vòng cấm chế, mỗi vòng một màn sáng; trận linh ở tâm', 'Mê cung (vách cấm chế)', 'Đài tâm', '', '', 0, 5, '', 'Không có khu quái; trận linh', '', '', 'đá xám → màn cấm chế'),
 'MAP_910': (1, 'Hậu viện đan phòng Hằng Nhạc: sân gạch, lò đan lớn, giá thuốc', 'Sân đan phòng', '', '', '', 0, 0, '', 'Không có khu quái', '', '', 'gạch sân tông môn'),
}

# ---------- 4. Bãi quái (chuẩn lớp 1–2: 16 con, hồi 6 giây, bán kính 6) ----------
# map: [(khu, x, y, mob, tầng)]
BAI = {
 'MAP_202': [('A', 12, 34, 'MOB_011', 1), ('B', 12, 12, 'MOB_012', 2), ('C', 48, 34, 'MOB_011', 1), ('D', 47, 9, 'MOB_012', 2)],
 'MAP_203': [('A', 14, 10, 'MOB_013', 1), ('B', 45, 10, 'MOB_014', 1), ('C', 14, 36, 'MOB_013', 0), ('D', 46, 36, 'MOB_014', 0)],
 'MAP_204': [('A', 12, 36, 'MOB_015', 0), ('B', 30, 9, 'MOB_016', 1), ('C', 47, 35, 'MOB_015', 2), ('D', 50, 9, 'MOB_016', 1)],
 'MAP_301': [('A', 12, 12, 'MOB_017', 1), ('B', 12, 37, 'MOB_018', 2), ('C', 34, 38, 'MOB_017', 1), ('D', 52, 9, 'MOB_018', 2)],
 'MAP_302': [('A', 12, 39, 'MOB_019', 0), ('B', 42, 38, 'MOB_020', 1), ('C', 52, 14, 'MOB_019', 2), ('D', 12, 10, 'MOB_020', 1)],
 'MAP_303': [('A', 48, 38, 'MOB_021', 1), ('B', 50, 12, 'MOB_022', 2), ('C', 26, 9, 'MOB_021', 1), ('D', 12, 38, 'MOB_022', 2)],
 'MAP_304': [('A', 12, 9, 'MOB_023', 1), ('B', 55, 38, 'MOB_024', 1), ('C', 12, 39, 'MOB_023', 1), ('D', 55, 9, 'MOB_024', 1)],
 'MAP_802': [('A', 18, 12, 'MOB_DUHON', 1), ('B', 46, 12, 'MOB_DUHON', 1), ('C', 18, 36, 'MOB_HACPHONG', 1), ('D', 46, 36, 'MOB_HACPHONG', 1)],
}

# ---------- 5. Đường chính (đi qua mọi cổng; uốn ≥ 2 lần – luật M5) ----------
DUONG = {
 'MAP_202': {'D1': [(30, 44, 'Cổng Nam (Quyết Minh Cốc, cầu treo)'), (28, 34, ''), (32, 24, 'Ngã ba đá xanh'), (44, 20, ''), (59, 22, 'Cổng Đông (Đằng Gia Hoang Nguyên)')],
             'D2': [(32, 24, ''), (26, 12, 'Dốc lên mỏm nhìn Thiên Thủy Thành'), (30, 0, 'Cổng Bắc – Thạch Đạo (Hậu Thổ Tông)')]},
 'MAP_203': {'D1': [(0, 22, 'Cổng Tây'), (14, 24, ''), (30, 20, 'Trạm gác Đằng gia bỏ hoang'), (46, 24, ''), (59, 22, 'Cổng Đông (Thi Âm Lĩnh)')],
             'D2': [(30, 20, ''), (30, 0, 'Cổng Bắc – Tuyết Kính Lộ (Huyền Băng Cung)')]},
 'MAP_204': {'D1': [(0, 22, 'Cổng Tây'), (12, 20, ''), (26, 26, 'Bia đá Thi Âm Tông'), (40, 20, ''), (52, 23, 'Lối xuống cổ mộ'), (59, 22, 'Cổng Đông – đèo Lạc Hà')]},
 'MAP_301': {'D1': [(32, 0, 'Cổng Bắc (Lạc Hà Thành)'), (30, 12, ''), (36, 24, 'Cầu gỗ giữa đầm – cửa Đấu Tà Ma Điện'), (50, 22, ''), (63, 24, 'Cổng Đông (Thiên Xà Cốc)')]},
 'MAP_302': {'D1': [(0, 24, 'Cổng Tây'), (14, 26, ''), (28, 22, 'Cửa Kiếm Mộ Cốc'), (32, 11, ''), (32, 0, 'Cổng Bắc (Lưu Hỏa Nguyên)')]},
 'MAP_303': {'D1': [(32, 47, 'Cổng Nam'), (30, 36, ''), (20, 27, 'Đá núi lửa – điểm địa hỏa'), (10, 23, ''), (0, 24, 'Cổng Tây (Tu Ma Ngoại Hải)')]},
 'MAP_304': {'D1': [(63, 24, 'Cổng Đông (Lưu Hỏa Nguyên)'), (48, 22, ''), (32, 26, 'Cầu đá ra đảo – miếu hải yêu'), (16, 22, ''), (0, 24, 'Cổng Tây – về Lạc Hà Thành')],
             'D2': [(48, 22, ''), (38, 12, 'Bến thuyền Lão Hà'), (32, 0, 'Bến Bắc – thuyền sang Hàn Băng Nguyên')]},
 'MAP_802': {'D1': [(4, 24, 'Doanh trại Hỏa Phần (Tây)'), (16, 24, ''), (32, 22, 'Đài trung tâm – hang Du Hồn Vương'), (48, 26, ''), (60, 24, 'Doanh trại Tuyên Vũ (Đông)')]},
}

# ---------- 6. Thông số vẽ (bảng màu 40 + 6 màu môi trường) ----------
TS = [
 ('MAP_202', 'Thiên Thủy Cương', 'Truyện ch.73 (đường tới Thiên Thủy Thành); tên đồi tự đặt ⚠', 'TS_ND', '#9A948A #6E6A63 #6B8E4E #9AB8CC #3FA9F5', 'Không', 'OBJ_202_THIENTHUY_XA;OBJ_202_HANG_DA;OBJ_202_COT_MOC', 'đồi đá xanh lô nhô; miệng hang; đường núi đá dăm; bụi cây thấp', 'Gió nhẹ, mây trôi; Thiên Thủy Thành mờ ở nền xa phía Bắc'),
 ('MAP_203', 'Đằng Gia Hoang Nguyên', 'Truyện ch.78, 103 (Đằng Gia Thành, phục kích Đằng Lệ)', 'TS_DL', '#C8372D #A0703C #D9B26F #6E6A63 #FFE08A', 'Nắng gắt 10%', 'OBJ_203_TRAM_GAC;OBJ_203_RUNG_DA;OBJ_203_CO_DANG', 'cát đỏ; đá đỏ bậc thấp; rừng cột đá đỏ; bụi gai', 'Bụi cát bay, hơi nóng rung nhẹ'),
 ('MAP_204', 'Thi Âm Lĩnh', 'Truyện ch.92–94 (Thi Âm Tông)', 'TS_ND', '#4A4741 #6E6A63 #3F1F66 #7A3FBF #C9C3B8', 'Tím xám 20%', 'OBJ_204_BIA_THIAM;OBJ_204_CO_HON;OBJ_204_CUA_MO', 'cây khô; thung xương thú; mộ đá; đất xám nứt', 'Quạ kêu, sương tím sát đất'),
 ('MAP_301', 'Vạn Độc Đầm', 'Truyện ch.141 (Đấu Tà Phái, ma đạo Ngoại Hải); tên đầm tự đặt ⚠', 'TS_DL', '#2E473B #488B8F #6B8E4E #7A3FBF #4A4741', 'Xanh độc 15%', 'OBJ_301_CAU_GO;OBJ_301_MA_DIEN_XA;OBJ_301_BONG_DOC', 'nước độc (4 frame); bùn; gò cỏ; lau sậy', 'Bong bóng độc nổ lách tách, sương xanh'),
 ('MAP_302', 'Thiên Xà Cốc', 'Ngoại Hải Tu Ma Hải (ma tu); kiếm linh ~ch.160 ⚠; tên cốc tự đặt', 'TS_ND', '#6E6A63 #4A4741 #2E473B #5A6B7A #9A948A', 'Không', 'OBJ_302_DA_DAU_RAN;OBJ_302_CUA_KIEM_MO;OBJ_302_XAC_RAN', 'đá xám rắn cuộn; bậc đá; vách thung', 'Gió rít qua khe đá'),
 ('MAP_303', 'Lưu Hỏa Nguyên', 'Ngoại Hải (đảo núi lửa) ⚠; điểm địa hỏa Q85', 'TS_DL', '#1B1B24 #4A4741 #C8372D #F28C28 #FFE08A', 'Đỏ nóng 15%', 'OBJ_303_DIA_HOA;OBJ_303_MIENG_NUI;OBJ_303_COT_NHAM', 'đá đen nứt đỏ; khe dung nham (4 frame); gò đá núi lửa', 'Tro bay, hơi nóng'),
 ('MAP_304', 'Tu Ma Ngoại Hải', 'Truyện ch.140–151 (Tu Ma Hải, Vạn Ma truy sát lệnh); đảo chủ [LAI Q73]', 'TS_DL', '#1F6FB2 #3FA9F5 #D9B26F #6E6A63 #488B8F', 'Không', 'OBJ_304_MIEU_DAO;OBJ_304_BEN_THUYEN;OBJ_304_THUYEN_MA_TU', 'mặt biển (4 frame); bờ cát; rạn đá; đảo cỏ', 'Sóng vỗ, chim biển, thuyền ma tu trôi xa'),
 ('MAP_802', 'Vực Ngoại Chiến Trường', 'Truyện ch.118–125 (du hồn, hắc phong, xác pháp bảo)', 'TS_ND', '#1B1B24 #3F1F66 #6B4C9A #4E4A5E #D9B8FF', 'Tím tối 30%', 'OBJ_802_XAC_PHAP_BAO;OBJ_802_HANG_DU_HON;OBJ_802_CO_HOA_PHAN;OBJ_802_CO_TUYEN_VU', 'đảo đá trôi; vách hư không; cầu đá vỡ', 'Hắc phong theo đợt 60 giây, du hồn mờ trôi nền xa'),
 ('MAP_911', 'Đằng Gia Phục Kích', 'Truyện ch.103', 'TS_DL', '#C8372D #A0703C #6E6A63 #2E7D32 #FFE08A', 'Nắng chiều 15%', 'OBJ_911_XE_DANG;OBJ_911_BUI_NAP', 'hẻm đá; bụi rậm nấp', 'Tiếng xe ngựa, bụi'),
 ('MAP_912', 'Thi Âm Cổ Mộ', 'Truyện ch.92–94', 'TS_ND', '#1B1B24 #3F1F66 #4A4741 #C9C3B8 #7A3FBF', 'Tối 35%', 'OBJ_912_QUAN_TAI;OBJ_912_HON_DANG', 'sàn đá mộ; vách mộ; quan tài đá', 'Lửa hồn xanh tím chập chờn'),
 ('MAP_913', 'Đấu Tà Ma Điện', 'Truyện ch.141', 'TS_DL', '#2B2523 #7A2E2E #C8372D #3F1F66 #4A4741', 'Đỏ tối 25%', 'OBJ_913_COT_HUYET;OBJ_913_HUYET_TRAN', 'sàn đá đen huyết văn; bùn độc', 'Huyết khí bốc từ sàn'),
 ('MAP_914', 'Kiếm Mộ Cốc', '~ch.160 (kiếm linh kiểu Hứa Lập Quốc) ⚠', 'TS_ND', '#6E6A63 #9A948A #5A6B7A #E8C547 #4A4741', 'Xám lạnh 15%', 'OBJ_914_KIEM_GAY;OBJ_914_KIEM_LON', 'đất xám; kiếm gãy cắm đất', 'Kiếm khẽ ngân khi đến gần'),
 ('MAP_920', 'Hỏa Phần Hỏa Sơn', 'Truyện ch.127–133 (núi lửa, Hỏa Thú lão tổ)', 'TS_DL', '#1B1B24 #C8372D #F28C28 #FFE08A #4A4741', 'Đỏ 20%', 'OBJ_920_MIENG_LUA;OBJ_920_COT_NHAM', 'đá đen nứt đỏ; hồ dung nham (4 frame)', 'Tro bay, mặt đất rung theo nhịp phun'),
 ('MAP_921', 'Thổ Hành Chi Địa', 'Truyện ch.168–172 (xác Cổ Thần Đồ Tư)', 'TS_ND', '#A0703C #D9B26F #6B4423 #C9C3B8 #1B1B24', 'Vàng đất 15%', 'OBJ_921_COT_XUONG;OBJ_921_O_SUP', 'ô đất vuông; vực; cột xương khổng lồ', 'Bụi đất rơi từ trần'),
 ('MAP_922', 'Cấm Chế Sơn', 'Truyện ch.178–179', 'TS_ND', '#4E4A5E #6E6A63 #E8C547 #3FA9F5 #1B1B24', 'Xanh lam 15%', 'OBJ_922_MAN_CAM_CHE;OBJ_922_TRAN_TAM', 'đá xám; màn cấm chế (4 frame)', 'Trận văn vàng chạy trên vách'),
 ('MAP_910', 'Đan Phòng Hậu Viện', 'Truyện ch.1–71 (đệ tử ký danh, đan phòng Hằng Nhạc)', 'TS_TM', '#9A948A #7A2E2E #2F4858 #B8902A #E6E6E6', 'Không', 'OBJ_910_LO_DAN;OBJ_910_GIA_THUOC', 'sân gạch; bậc đá; chậu thuốc', 'Khói lò đan bốc nhẹ'),
 ('MAP_004', 'Hậu Thổ Tông', 'Tông ngũ hành (Q20); gốc Hằng Nhạc Phái phim tập 1–24', 'TS_TM', '#A0703C #6B4423 #6E6A63 #2F4858 #FFE08A', 'Vàng đất 10%', 'BLD_THO_LAUCHUONG;BLD_THO_TAPVU', 'sàn hang đá; bậc khoét núi; trận văn khắc', 'Bụi đá lơ lửng trong tia nắng'),
 ('MAP_007', 'Thanh Mộc Cốc', 'Tông ngũ hành (Q20)', 'TS_TM', '#2E7D32 #4CAF50 #6B4423 #2F4858 #FFE08A', 'Xanh lá 10%', 'BLD_MOC_LAUCHUONG;BLD_MOC_TAPVU', 'cỏ thung; rễ khổng lồ; cầu dây leo', 'Lá rơi, đom đóm'),
 ('MAP_008', 'Lạc Hà Thành', 'Thành ven Ngoại Hải Tu Ma Hải; trận truyền tống cổ (ch.140); tên thành tự đặt ⚠', 'TS_TM', '#9A948A #7A2E2E #2F4858 #1F6FB2 #FFE08A', 'Hoàng hôn 10%', 'OBJ_008_TRAN_CO;OBJ_008_THAP_CANH;OBJ_008_BEN_CANG', 'phố lát đá; tường thành; bến cảng gỗ', 'Ráng chiều, chim biển'),
 ('MAP_V01', 'Cổ Thôn Hoang Phế', 'Map vé linh thạch (Q95), không có gốc truyện', 'TS_DQ', '#6E6A63 #4A4741 #6B4423 #9AB8CC #3F1F66', 'Xám sương 25%', 'OBJ_V01_GIENG_CAN;OBJ_V01_MIEU_DO', 'nhà đổ; đường làng sụt; giếng cạn', 'Sương xám, đèn ma xa'),
 ('MAP_901', 'Luận Kiếm Đài', 'Hoạt động file 08', 'TS_TM', '#C9C3B8 #9A948A #7A2E2E #2F4858 #E8C547', 'Không', 'OBJ_901_DAI_DA', 'đài đá tròn bán kính 8 ô; khán đài', 'Cờ phấp phới'),
 ('MAP_904', 'Thông Thiên Tháp', 'Hoạt động file 08', 'TS_ND', '#4E4A5E #5A6B7A #E8C547 #3FA9F5 #1B1B24', 'Lam 15%', 'OBJ_904_CUA_TANG', 'sàn tháp tròn; trận văn', 'Trận văn sáng theo tầng'),
 ('MAP_905', 'Động Phủ', 'File 18 §5', 'TS_ND', '#6E6A63 #2E473B #488B8F #B8902A #E6E6E6', 'Không', 'OBJ_905_LO_DAN;OBJ_905_LINH_DIEN;OBJ_905_TU_LINH_TRAN;OBJ_905_O_AP', 'sàn hang; linh điền 2–6 ô; suối nhỏ', 'Linh khí trôi lơ lửng'),
 ('MAP_906', 'Gia Tộc Lãnh Địa', 'File 09 §1.6', 'TS_TM', '#4CAF50 #6B4423 #2F4858 #7A2E2E #E8C547', 'Không', 'OBJ_906_CAY_GIA_TOC;OBJ_906_COC_GO;OBJ_906_KHO', 'sân cỏ; nền đá; hàng rào gỗ', 'Lá cây gia tộc rơi'),
 ('MAP_907', 'Ngũ Hành Huyễn Cảnh', 'File 08', 'TS_ND', '#E8C547 #4CAF50 #3FA9F5 #F0533A #A0703C', 'Không', 'OBJ_907_TRU_NGU_HANH', 'sàn 5 màu hệ', 'Ánh 5 màu luân chuyển'),
 ('MAP_908', 'Map sự kiện', 'File 15 (trang trí theo sự kiện)', 'TS_TM', '#9A948A #6B8E4E #7A2E2E #FFE08A #E6E6E6', 'Theo sự kiện', 'OBJ_908_SAN_KHAU', 'quảng trường; ô DECO_SLOT', 'Theo deco_theme'),
 ('MAP_003', 'Thiên Phong Kiếm Tông', 'Tông ngũ hành (Q20)', 'TS_TM', '#D8DEE6 #9A948A #2F4858 #7A2E2E #E8C547', 'Sáng bạc 10%', 'BLD_KIM_LAUCHUONG;BLD_KIM_TAPVU', 'sân phiến đá trắng; kiếm đá cắm', 'Gió kiếm, lá trúc'),
 ('MAP_005', 'Xích Viêm Môn', 'Tông ngũ hành (Q20)', 'TS_TM', '#2B2523 #7A2E2E #C8372D #F28C28 #FFE08A', 'Đỏ ấm 10%', 'BLD_HOA_LAUCHUONG;BLD_HOA_TAPVU', 'đá đen; lò lửa; bậc đỏ', 'Tàn lửa bay'),
 ('MAP_006', 'Huyền Băng Cung', 'Tông ngũ hành (Q20)', 'TS_TM', '#BFE3F2 #D8DEE6 #9AB8CC #1F6FB2 #FFFFFF', 'Lam lạnh 15%', 'BLD_THUY_LAUCHUONG;BLD_THUY_TAPVU', 'băng lam; mái bạc; hồ băng', 'Tuyết nhẹ'),
]

# ---------- 7. Luật vùng cho MỌI map ----------
# vung: AN_TOAN (không PK) · CO_DIEU_KIEN (PK theo chế độ, tính sát khí, từ Trúc Cơ 3) · TU_DO (PK mọi người, không sát khí, chết rơi 1 món túi không khóa 20%) ·
#       PHE (PK theo phe chiến trường, không sát khí) · TI_THI · TONG_CHIEN · GIA_TOC_CHIEN
def luat(m):
    i, loai = m['map_id'], m['loai']
    if loai in ('THON', 'THANH', 'TONG'): return 'AN_TOAN', 10000, 10000, 'Vùng an toàn (09 §3.1, Q60)'
    if i == 'MAP_304': return 'TU_DO', 11500, 12000, 'Tu Ma Hải = PK tự do đầu tiên (Q21); bù tu vi +15%, đồ rơi +20%'
    if i == 'MAP_802': return 'PHE', 12000, 10000, 'PK theo phe Hỏa Phần / Tuyên Vũ; không sát khí'
    if loai == 'PK': return 'TU_DO', 10000, 15000, 'File 06: rơi ×1,5'
    if i == 'MAP_V01': return 'AN_TOAN', 15000, 15000, 'Map vé: không PK (file 06 §7); quỷ hóa ×1,5'
    if i == 'MAP_V02': return 'TU_DO', 10000, 20000, 'Map vé U Minh: PK, không sát khí (file 06 §7)'
    if loai == 'ARENA': return 'TI_THI', 10000, 10000, 'Luận Kiếm Đài'
    if loai == 'TONGCHIEN': return 'TONG_CHIEN', 10000, 10000, 'File 08 §4.1'
    if loai in ('INSTANCE', 'SUKIEN'): return 'AN_TOAN', 10000, 10000, 'Instance / sự kiện: không PK giữa người chơi'
    return 'CO_DIEU_KIEN', 10000, 10000, 'PK theo chế độ, tính sát khí (09 §3)'

# ---------- 8. Quái mới lớp 2 (Vực Ngoại) ----------
MOB_MOI = [
 dict(mob_id='MOB_DUHON', map_id='MAP_802', level='17', he='THUY', ai_profile='AI_XA_CD', hp='1940', cong='17', thu='104', tu_vi='13', lt_tb='1', da_cap='2', ky_nang='', kich_thuoc_bp='10000', _ten='Du Hồn', _ngoai_hinh='Hồn ma tím mờ có đuôi khói, mắt trắng (biến thể đổi màu U Hồn MOB_009)'),
 dict(mob_id='MOB_HACPHONG', map_id='MAP_802', level='18', he='KIM', ai_profile='AI_BAY_CAN_CD', hp='2087', cong='18', thu='112', tu_vi='13', lt_tb='1', da_cap='2', ky_nang='', kich_thuoc_bp='10000', _ten='Hắc Phong Linh', _ngoai_hinh='Xoáy gió đen có lõi sáng tím, bay thấp (khuôn KHUON_KHOI)'),
 dict(mob_id='MOB_V01_A', map_id='MAP_V01', level='14', he='THO', ai_profile='AI_CAN_CD', hp='1526', cong='13', thu='81', tu_vi='10', lt_tb='1', da_cap='2', ky_nang='', kich_thuoc_bp='10000', _ten='Quỷ Thôn Dân', _ngoai_hinh='Dân làng quỷ hóa, da xám, mắt lửa xanh (KHUON_NV, đồ rách)'),
 dict(mob_id='MOB_V01_B', map_id='MAP_V01', level='14', he='MOC', ai_profile='AI_CAN_BD', hp='1526', cong='13', thu='81', tu_vi='10', lt_tb='1', da_cap='2', ky_nang='', kich_thuoc_bp='10000', _ten='Quỷ Khuyển', _ngoai_hinh='Chó làng quỷ hóa, lông xơ, mắt xanh (KHUON_4_CHAN)'),
]
SPAWN_V01 = [('A', 12, 12, 'MOB_V01_A', 1), ('B', 38, 12, 'MOB_V01_B', 1), ('C', 12, 36, 'MOB_V01_B', 0), ('D', 38, 36, 'MOB_V01_A', 0)]
DUONG_V01 = {'D1': [(25, 49, 'Lối ra (về thành)'), (25, 38, ''), (20, 25, 'Giếng cạn giữa thôn'), (30, 14, ''), (25, 4, 'Miếu đổ – nơi Cổ Thôn Thi Vương hiện')]}

# ---------- 9. NPC cửa vào ----------
NPC_MOI = [
 dict(npc_id='NPC_KHENUT_201', map_id='MAP_201', x='', y='', huong='PHAI', sect_id='', vai_tro='', chuc_nang='WARZONE_ENTRY', tham_chieu='MAP_802', hien_khi_quest='', _ten='Khe Nứt Không Gian', _ngoai_hinh='Không phải người: khe nứt tím xanh sát đất, chạm vào để vào Vực Ngoại Chiến Trường (mở lv 15)'),
 dict(npc_id='NPC_VUCNGOAI_002', map_id='MAP_002', x='', y='', huong='PHAI', sect_id='', vai_tro='', chuc_nang='WARZONE_ENTRY', tham_chieu='MAP_802', hien_khi_quest='', _ten='Sứ Giả Chiến Trường', _ngoai_hinh='Tu sĩ giáp đen đỏ, cầm lệnh bài phe; đưa người tới Vực Ngoại sau khi đã vào lần đầu'),
 dict(npc_id='NPC_PB_911', map_id='MAP_203', x='52', y='8', huong='TRAI', sect_id='', vai_tro='', chuc_nang='DUNGEON_ENTRY', tham_chieu='MAP_911', hien_khi_quest='', _ten='Vương gia thôn dân chạy nạn', _ngoai_hinh='Nông dân áo vá, mặt lấm bụi, chỉ tay về rừng đá đỏ'),
 dict(npc_id='NPC_PB_912', map_id='MAP_204', x='54', y='26', huong='TRAI', sect_id='', vai_tro='', chuc_nang='DUNGEON_ENTRY', tham_chieu='MAP_912', hien_khi_quest='', _ten='Cửa Cổ Mộ Thi Âm', _ngoai_hinh='Không phải người: cửa mộ đá có cờ hồn; chạm để vào phó bản'),
 dict(npc_id='NPC_PB_913', map_id='MAP_301', x='38', y='27', huong='PHAI', sect_id='', vai_tro='', chuc_nang='DUNGEON_ENTRY', tham_chieu='MAP_913', hien_khi_quest='', _ten='Ma tu canh cửa Đấu Tà', _ngoai_hinh='Ma tu áo đen viền đỏ, mặt nạ xương'),
 dict(npc_id='NPC_PB_914', map_id='MAP_302', x='28', y='26', huong='PHAI', sect_id='', vai_tro='', chuc_nang='DUNGEON_ENTRY', tham_chieu='MAP_914', hien_khi_quest='', _ten='Thanh kiếm gãy biết nói', _ngoai_hinh='Không phải người: thanh kiếm gãy cắm đá, lóe sáng khi đến gần'),
 dict(npc_id='NPC_HOAPHAN_002', map_id='MAP_002', x='', y='', huong='PHAI', sect_id='', vai_tro='', chuc_nang='EVENT', tham_chieu='MAP_920', hien_khi_quest='', _ten='Hỏa Phần Sứ', _ngoai_hinh='Tu sĩ áo đỏ cam, mũ lông, mở trận vào Hỏa Phần Hỏa Sơn lúc boss xuất hiện'),
 dict(npc_id='NPC_HOAPHAN_008', map_id='MAP_008', x='', y='', huong='PHAI', sect_id='', vai_tro='', chuc_nang='EVENT', tham_chieu='MAP_920', hien_khi_quest='', _ten='Hỏa Phần Sứ', _ngoai_hinh='Như NPC_HOAPHAN_002'),
 dict(npc_id='NPC_COTHAN_304', map_id='MAP_304', x='34', y='28', huong='PHAI', sect_id='', vai_tro='', chuc_nang='DUNGEON_ENTRY', tham_chieu='MAP_921', hien_khi_quest='', _ten='Lão Quái Nội Hải', _ngoai_hinh='Lão giả áo xám bạc, mắt nhắm, gậy xương; vai Đoan Mộc Cực (tên tự đặt khi phát hành)'),
 dict(npc_id='NPC_GIATOC_002', map_id='MAP_002', x='', y='', huong='PHAI', sect_id='', vai_tro='', chuc_nang='GUILD', tham_chieu='', hien_khi_quest='', _ten='Gia Tộc Điện Phân Đường', _ngoai_hinh='Trung niên áo lam, bàn sổ sách; lập gia tộc từ Trúc Cơ 5 (Q99) trước khi tới Lạc Hà'),
 dict(npc_id='NPC_PB_910', map_id='MAP_002', x='', y='', huong='PHAI', sect_id='', vai_tro='', chuc_nang='DUNGEON_ENTRY', tham_chieu='MAP_910', hien_khi_quest='QST_TT_10', _ten='Đan Phòng Quản Sự', _ngoai_hinh='Đệ tử áo nâu, đeo túi thuốc, mặt lo lắng'),
]

# ---------- 10. OBJ_ / asset lớp 2 ----------
def asset_obj():
    mo = {
     'OBJ_202_THIENTHUY_XA': ('1280×360 (nền xa)', 1, 'Thiên Thủy Thành mờ trên núi xa phía Bắc, tường trắng mái lam'),
     'OBJ_202_HANG_DA': ('192×128', 1, 'Miệng hang đá xanh có rêu'), 'OBJ_202_COT_MOC': ('64×128', 1, 'Cột mốc đá ghi đường tới Thiên Thủy Thành'),
     'OBJ_203_TRAM_GAC': ('256×192', 1, 'Trạm gác gỗ Đằng gia bỏ hoang, cờ rách'), 'OBJ_203_RUNG_DA': ('192×256', 1, 'Cụm cột đá đỏ cao (rừng đá)'),
     'OBJ_203_CO_DANG': ('32×96, lặp 4 frame', 4, 'Cờ gia huy Đằng gia (chữ Đằng cách điệu, không dùng chữ thật – chỉ hoa văn)'),
     'OBJ_204_BIA_THIAM': ('128×192', 1, 'Bia đá Thi Âm Tông khắc đầu lâu'), 'OBJ_204_CO_HON': ('32×128, lặp 4 frame', 4, 'Cờ hồn đen tím bay'),
     'OBJ_204_CUA_MO': ('192×192', 1, 'Cửa cổ mộ đá lún, hai tượng thi binh'),
     'OBJ_301_CAU_GO': ('512×128', 1, 'Cầu gỗ dài qua đầm độc'), 'OBJ_301_MA_DIEN_XA': ('384×256 (nền giữa)', 1, 'Ma điện Đấu Tà Phái đen đỏ giữa đầm'),
     'OBJ_301_BONG_DOC': ('64×64, lặp 6 frame', 6, 'Bong bóng độc nổ trên mặt đầm'),
     'OBJ_302_DA_DAU_RAN': ('192×256', 1, 'Tảng đá cao hình đầu rắn'), 'OBJ_302_CUA_KIEM_MO': ('192×192', 1, 'Lối vào Kiếm Mộ Cốc: hai thanh kiếm đá bắt chéo'),
     'OBJ_302_XAC_RAN': ('256×128', 1, 'Bộ xương rắn khổng lồ dọc vách'),
     'OBJ_303_DIA_HOA': ('128×128, lặp 4 frame', 4, 'Điểm địa hỏa: lỗ đá phun lửa nhỏ (luyện đan cực phẩm – Q85)'),
     'OBJ_303_MIENG_NUI': ('1280×360 (nền xa)', 1, 'Núi lửa ngoài biển phun khói'), 'OBJ_303_COT_NHAM': ('64×192', 1, 'Cột nham thạch nguội'),
     'OBJ_304_MIEU_DAO': ('256×256', 1, 'Miếu đảo chủ hải yêu trên đảo, mái vỏ sò'), 'OBJ_304_BEN_THUYEN': ('256×128', 1, 'Bến thuyền gỗ'),
     'OBJ_304_THUYEN_MA_TU': ('192×128, lặp 4 frame', 4, 'Thuyền buồm đen ma tu trôi xa (nền giữa)'),
     'OBJ_802_XAC_PHAP_BAO': ('128×192', 1, 'Xác pháp bảo (kiếm, đỉnh vỡ) cắm trong đá'), 'OBJ_802_HANG_DU_HON': ('256×256', 1, 'Hang tối có du hồn bay ra'),
     'OBJ_802_CO_HOA_PHAN': ('64×192, lặp 4 frame', 4, 'Cờ phe Hỏa Phần: đỏ cam hình ngọn lửa'), 'OBJ_802_CO_TUYEN_VU': ('64×192, lặp 4 frame', 4, 'Cờ phe Tuyên Vũ: lam bạc hình mây'),
     'OBJ_911_XE_DANG': ('192×128', 1, 'Xe ngựa Đằng gia có mái che đỏ'), 'OBJ_911_BUI_NAP': ('128×96', 1, 'Bụi rậm nấp được (nhân vật vào thì mờ 50%)'),
     'OBJ_912_QUAN_TAI': ('128×64', 1, 'Quan tài đá có bùa; trạng thái cháy 4 frame'), 'OBJ_912_HON_DANG': ('32×64, lặp 4 frame', 4, 'Hồn đăng lửa xanh tím'),
     'OBJ_913_COT_HUYET': ('64×192, lặp 4 frame', 4, 'Cột huyết trận đỏ, dây máu nối tới boss khi hút'), 'OBJ_913_HUYET_TRAN': ('512×512 (decal sàn)', 1, 'Vòng huyết trận trên sàn'),
     'OBJ_914_KIEM_GAY': ('32×96', 1, 'Kiếm gãy cắm đất (8 biến thể xoay)'), 'OBJ_914_KIEM_LON': ('128×320', 1, 'Thanh kiếm lớn cắm bệ đá, nơi kiếm linh trú'),
     'OBJ_920_MIENG_LUA': ('128×128, lặp 6 frame', 6, 'Miệng phun dung nham'), 'OBJ_920_COT_NHAM': ('64×192', 1, 'Cột nham thạch'),
     'OBJ_921_COT_XUONG': ('128×384', 1, 'Cột xương Cổ Thần khổng lồ'), 'OBJ_921_O_SUP': ('64×64, lặp 4 frame', 4, 'Ô đất nứt rồi sụp'),
     'OBJ_922_MAN_CAM_CHE': ('64×128, lặp 4 frame', 4, 'Màn cấm chế trong suốt chạy trận văn vàng'), 'OBJ_922_TRAN_TAM': ('256×256', 1, 'Đài tâm cấm chế, trận văn xoay'),
     'OBJ_910_LO_DAN': ('192×192, lặp 4 frame', 4, 'Lò đan đồng lớn bốc khói'), 'OBJ_910_GIA_THUOC': ('128×128', 1, 'Giá phơi dược liệu'),
     'OBJ_008_TRAN_CO': ('256×256, lặp 4 frame', 4, 'Trận truyền tống cổ đồng xanh (ch.140)'), 'OBJ_008_THAP_CANH': ('128×320', 1, 'Tháp canh biển'),
     'OBJ_008_BEN_CANG': ('384×128', 1, 'Bến cảng gỗ thành Lạc Hà'),
     'OBJ_V01_GIENG_CAN': ('128×128', 1, 'Giếng cạn có dây xích'), 'OBJ_V01_MIEU_DO': ('256×192', 1, 'Miếu đổ nơi thi vương hiện'),
     'OBJ_901_DAI_DA': ('1024×1024 (decal)', 1, 'Đài đá tròn bán kính 8 ô'), 'OBJ_904_CUA_TANG': ('192×192, lặp 4 frame', 4, 'Cửa trận lên tầng'),
     'OBJ_905_LO_DAN': ('128×128, lặp 4 frame', 4, 'Lò đan động phủ (cấp 1–5 đổi màu viền)'), 'OBJ_905_LINH_DIEN': ('64×64', 1, 'Ô linh điền (đất, mầm, lớn, chín: 4 ảnh)'),
     'OBJ_905_TU_LINH_TRAN': ('192×192, lặp 4 frame', 4, 'Tụ Linh Trận'), 'OBJ_905_O_AP': ('64×64', 1, 'Ổ ấp trứng'),
     'OBJ_906_CAY_GIA_TOC': ('192×320', 1, 'Cây gia tộc (3 ảnh: thường, ra quả, héo)'), 'OBJ_906_COC_GO': ('64×128', 1, 'Cọc gỗ tập'), 'OBJ_906_KHO': ('192×192', 1, 'Kho gia tộc'),
     'OBJ_907_TRU_NGU_HANH': ('64×192, lặp 4 frame', 4, 'Trụ 5 màu hệ'), 'OBJ_908_SAN_KHAU': ('384×256', 1, 'Sân khấu sự kiện trống (deco đặt lên)'),
    }
    out = []
    for k, (kt, fr, mt) in mo.items():
        out.append(dict(asset_id=k, nhom='Vật trang trí map', kich_thuoc=kt, frame=str(fr), mo_ta=mt + ' (v12 lớp 2)',
                        prompt_pixellab='Gemini ảnh tĩnh theo art bible lớp 2 (tt-asset-gemini); bảng màu 40 + 6 màu môi trường', tham_chieu='map_thong_so_lop2.csv', trang_thai='CHUA'))
    for k, mt in (('BLD_THO_LAUCHUONG', 'Lầu chuông – Hậu Thổ Tông (đá vàng nâu khắc trận)'), ('BLD_THO_TAPVU', 'Tạp Vụ Xứ – Hậu Thổ Tông'),
                  ('BLD_MOC_LAUCHUONG', 'Lầu chuông – Thanh Mộc Cốc (gỗ trên rễ cây)'), ('BLD_MOC_TAPVU', 'Tạp Vụ Xứ – Thanh Mộc Cốc')):
        out.append(dict(asset_id=k, nhom='Kiến trúc tông', kich_thuoc='192×256 (3×4 ô)', frame='1', mo_ta=mt + ' (v12 lớp 2)',
                        prompt_pixellab='Gemini ảnh tĩnh theo art bible lớp 2', tham_chieu='map_thong_so_lop2.csv', trang_thai='CHUA'))
    for m in MOB_MOI:
        khuon = 'KHUON_KHOI' if m['mob_id'] in ('MOB_DUHON', 'MOB_HACPHONG') else ('KHUON_4_CHAN' if m['mob_id'] == 'MOB_V01_B' else 'KHUON_NV')
        out.append(dict(asset_id=m['mob_id'], nhom='Quái', kich_thuoc='96×96, 1 hướng', frame=f'to_bo_phan ({khuon}; hoạt ảnh do bộ xương – nhan_vat_ghep_xuong.md §5)',
                        mo_ta=f"{m['_ten']} – {m['_ngoai_hinh']} (hệ {m['he']})", prompt_pixellab='Gemini tờ bộ phận theo khuôn', tham_chieu='', trang_thai='CHUA'))
    return out


def chay():
    maps = L.doc('map.csv')
    for m in maps:
        if m['map_id'] in DOI_TEN: m['_ten'] = DOI_TEN[m['map_id']]
    have = {m['map_id'] for m in maps}
    for i, lo, re_, a, b, ts, w, h, ten in MAP_MOI:
        r = dict(map_id=i, loai=lo, realm_id=re_, level_min=str(a), level_max=str(b), tileset=ts, rong=str(w), cao=str(h), _ten=ten)
        if i in have: maps = [r if m['map_id'] == i else m for m in maps]
        else: maps.append(r)
    L.ghi('map.csv', maps)
    # map_brief
    f = L.cot('map_brief.csv')
    rows = []
    for k, v in BRIEF.items():
        rows.append(dict(zip(f, (k,) + v + (next(t[1] for t in TS if t[0] == k),))))
    L.gop('map_brief.csv', rows, ('map_id',))
    # world_map
    wm = [dict(map_id='MAP_802', vung='THANH_VAN', world_x='22', world_y='14')]
    L.gop('world_map.csv', wm, ('map_id',))
    # mob, spawn, đường
    L.gop('mob.csv', MOB_MOI, ('mob_id',))
    bai = dict(BAI); bai['MAP_V01'] = SPAWN_V01
    L.xoa_theo('spawn.csv', lambda r: r['map_id'] in bai)
    sp = L.doc('spawn.csv')
    for m, ds in bai.items():
        for k, x, y, mob, t in ds:
            sp.append(dict(map_id=m, khu=k, tam_x=str(x), tam_y=str(y), ban_kinh='6', mob_id=mob, so_con='16', hoi_sinh_giay='6', tang=str(t)))
    L.ghi('spawn.csv', sp)
    duong = dict(DUONG); duong['MAP_V01'] = DUONG_V01
    L.xoa_theo('map_duong.csv', lambda r: r['map_id'] in duong)
    md = L.doc('map_duong.csv')
    for m, ds in duong.items():
        for did, pts in ds.items():
            for n, (x, y, gc) in enumerate(pts, 1):
                md.append(dict(map_id=m, duong_id=did, thu_tu=str(n), x=str(x), y=str(y), tang='1', _ghi_chu=gc))
    L.ghi('map_duong.csv', md)
    # drop_map cho map mới có quái
    dm = [dict(map_id='MAP_802', loai_quai='THUONG', pool_id='POOL_MAP_202_THUONG'), dict(map_id='MAP_V01', loai_quai='THUONG', pool_id='POOL_MAP_202_THUONG')]
    L.gop('drop_map.csv', dm, ('map_id', 'loai_quai'))
    # thông số vẽ lớp 2
    L.ghi('map_thong_so_lop2.csv', [dict(map_id=a, ten=b, goc=c, tileset=d, mau_chu_dao=e, lop_phu=f_, landmark=g, tile_can_ve=h, khong_khi=i)
                                    for a, b, c, d, e, f_, g, h, i in TS], L.cot('map_thong_so_lop1.csv'))
    # luật vùng
    ml = []
    for m in L.doc('map.csv'):
        v, tv, roi, gc = luat(m)
        ml.append(dict(map_id=m['map_id'], vung=v, pk_tu_level='12' if v in ('CO_DIEU_KIEN', 'TU_DO', 'PHE') else '',
                       tinh_sat_khi='1' if v == 'CO_DIEU_KIEN' else '0', chet_roi_tui_bp='2000' if v == 'TU_DO' else '0',
                       he_so_tu_vi_bp=str(tv), he_so_roi_bp=str(roi), _ghi_chu=gc))
    L.ghi('map_luat.csv', ml, ['map_id', 'vung', 'pk_tu_level', 'tinh_sat_khi', 'chet_roi_tui_bp', 'he_so_tu_vi_bp', 'he_so_roi_bp', '_ghi_chu'])
    # NPC: tọa độ NPC trên map có đường – đặt sát điểm đường
    md_map = {}
    for r in L.doc('map_duong.csv'): md_map.setdefault(r['map_id'], []).append((int(r['x']), int(r['y'])))
    vi_tri_mac_dinh = {'NPC_KHENUT_201': (42, 8), 'NPC_VUCNGOAI_002': (30, 18), 'NPC_HOAPHAN_002': (18, 18), 'NPC_HOAPHAN_008': (30, 26),
                       'NPC_GIATOC_002': (34, 12), 'NPC_PB_910': (14, 12)}
    for n in NPC_MOI:
        if not n['x']: n['x'], n['y'] = map(str, vi_tri_mac_dinh[n['npc_id']])
    L.gop('npc.csv', NPC_MOI, ('npc_id',))
    L.gop('asset_list.csv', asset_obj(), ('asset_id',))
    print('map', len(L.doc('map.csv')), 'spawn', len(L.doc('spawn.csv')), 'npc', len(L.doc('npc.csv')))


if __name__ == '__main__':
    chay()
