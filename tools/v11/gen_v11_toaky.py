# v11.1 (Q89–Q92): tọa kỵ, trang bị thú, sao tọa kỵ, bộ Cổ tộc/Tiên, cải trang phe, danh hiệu truyện
import csv, json, os
D = os.path.join(os.path.dirname(__file__), '..', '..', 'data')
def w(name, cols, rows, desc, key, types):
    with open(os.path.join(D, name + '.csv'), 'w', newline='', encoding='utf-8') as f:
        x = csv.writer(f, lineterminator='\n'); x.writerow(cols); x.writerows(rows)
    s = json.load(open(os.path.join(D, '_schema.json')))
    s['tables'][name] = {"file": name + '.csv', "key": key, "desc": desc,
        "cols": [{"name": c, "type": types.get(c, 'str?'), "desc": ""} for c in cols]}
    json.dump(s, open(os.path.join(D, '_schema.json'), 'w'), ensure_ascii=False, indent=2)

# 1. Tọa kỵ: nguon_tag = [TN] truyện / [TN?] chỉ G9 nói / [CHUNG] loài thần thoại chung / [TỰ] game tự làm
TK = [
 ('MNT_001','Lừa xám','DAT','NONE','REALM_01','Nhiệm vụ Ngưng Khí 5',5,'MOT','TU',''),
 ('MNT_002','Ngựa nâu tông môn','DAT','NONE','REALM_01','Đổi cống hiến',5,'MOT','TU',''),
 ('MNT_003','Phi kiếm gỗ','PHI_KIEM','NONE','REALM_02','Nhiệm vụ Trúc Cơ 1',5,'MOT','TN','G9: phi kiếm chuẩn của tu sĩ Trúc Cơ–Kết Đan'),
 ('MNT_004','Phi kiếm theo phái','PHI_KIEM','PHAI','REALM_03','Nhiệm vụ Kết Đan',5,'MOT','TN',''),
 ('MNT_005','Bạch Hạc','BAY','NONE','REALM_04','Boss thế giới (hiếm)',5,'MOT','CHUNG',''),
 ('MNT_006','Hỏa Lân','DAT','HOA','REALM_02','Trân Bảo Các',5,'MOT','CHUNG','Shop: tối đa 5 sao'),
 ('MNT_007','Mây Cân Đẩu','BAY','NONE','REALM_02','Sự kiện',5,'MOT','TU',''),
 ('MNT_008','Ngựa Sắt Phun Lửa','DAT','HOA','REALM_02','Shop sự kiện Giỗ Tổ',5,'MOT','TU',''),
 ('MNT_HUYETLANG','Huyết Lang','DAT','NONE','REALM_03','Rơi MAP_302 Thiên Xà Cốc + MAP_V01 (VIP)',9,'MOT','CHUNG','Sói cảm giác NSO, viết mới (Q18); sao 9 sói đầu đàn có bầy sói ảo chạy theo'),
 ('MNT_HACGIAO','Hắc Giao','DAT_NUOC','THUY','REALM_03','Thuần phục ở MAP_304 Ẩn Long Hồ (Tu Ma Hải)',9,'MOT','TU','Đi được trên nước'),
 ('MNT_HUYETVU','Huyết Vụ','BAY','MA','REALM_03','Chuỗi ma tu Tu Ma Hải (Nghịch Tu)',9,'MOT','TN','G9: độn thuật mây máu của ma tu'),
 ('MNT_THANHLOAN','Thanh Loan','BAY','NONE','REALM_04','Boss MAP_404 Thiên Trì Cảnh',9,'MOT','CHUNG',''),
 ('MNT_BACHHO','Bạch Hổ','DAT','KIM','REALM_05','Mảnh hồn rơi MAP_V02 U Minh Quỷ Vực (VIP)',9,'MOT','CHUNG','Mảnh hồn giao dịch được'),
 ('MNT_VANTHU','Văn Thú (cưỡi)','DAT','VAN','REALM_04','Linh thú Văn Thú tiến hóa lần 1 (pet_story)',9,'NHO_LON','TN','Phim tập 84: Vương Lâm cưỡi Văn Thú di chuyển. Cưỡi thì thôi đánh hộ'),
 ('MNT_HONPHIEN_VAN','Mây đen Hồn Phiên','BAY','HON','REALM_05','Pháp bảo Hồn Phiên bậc 3+ (Q75)',9,'MOT','TN','G9: đứng trên mây đen hồn phiên, vạn hồn hộ giá; chỉ ai có Hồn Phiên'),
 ('MNT_CUUDAUSU','Cửu Đầu Sư Tử','DAT','NONE','REALM_06','Thuần phục boss B608 (Thiên Yêu Quận Vương)',9,'MOT','CHUNG','Uy áp mạnh nhất nhóm đất'),
 ('MNT_XATHANXA','Xạ Thần Xa','CHIEN_XA','NONE','REALM_07','Thưởng B702 (pet_story)',9,'MOT','TN','Cần thú/hồn kéo; cưỡi được trong chiến trường'),
 ('MNT_LOITHU','Ngân Giác Lôi Thú','DAT','LOI','REALM_07','Thuần phục B707 (pet_story)',9,'LOI_XA','TN','Sao 9 + danh hiệu khách khanh Lôi Tiên Điện → kéo Lôi Xa (G9: Lôi Tiên Điện dùng lôi thú kéo chiến xa)'),
 ('MNT_LOILONG','Thái Cổ Lôi Long','BAY','LOI','REALM_07','100 mảnh hồn B708 (pet_story)',9,'MOT','TN',''),
 ('MNT_LOIOA','Lôi Oa (hóa lớn)','DAT','LOI','REALM_07','Lôi Oa (thu ở B513, Hóa Thần) tiến hóa ở B711 (Vấn Đỉnh)',9,'NHO_LON','TU','Truyện: Lôi Oa hóa lớn để chiến đấu (G12); đứng trên lưng cưỡi là lựa chọn của game (G9 có, G12 không chắc). Cưỡi thì thôi đánh hộ'),
 ('MNT_PHICHU','Phi chu gia tộc (nhiều chỗ ngồi)','BAY','NONE','REALM_06','Gia tộc chế tạo',0,'MOT','TN','G9: phi chu/chiến hạm tinh không. HOÃN sau bản test'),
]
w('toa_ky_v11', ['mount_id','_ten','loai','he','realm_mo','nguon','sao_toi_da','hinh_thai','nguon_tag','_ghi_chu'],
  TK, 'v11.1 Q89/Q92: danh sách tọa kỵ (cũ + truyện + loài thần thoại chung)', 'mount_id',
  {'mount_id':'id','_ten':'text','sao_toi_da':'int','_ghi_chu':'text?','nguon':'text'})

# 2. Trang bị thú: 4 ô x 5 bậc
O = [('YEN','Yên','HP'),('CUONG','Cương','ATK'),('GIAP_THU','Giáp thú','THU'),('LINH_DANG','Linh đang','TOC_CHAY')]
B = [('REALM_03','Boss truyện Kết Đan; MAP_V01'),('REALM_04','MAP_V03 Bách Thảo Cốc; boss Nguyên Anh'),
     ('REALM_05','MAP_V02 U Minh Quỷ Vực; map MAP_501–503'),('REALM_06','Map MAP_601–603; boss Anh Biến'),('REALM_07','Map MAP_701–703; boss Vấn Đỉnh')]
rows=[]
for i,(r,ng) in enumerate(B,1):
    for o,ten,cs in O:
        gt = [200,400,600,1000,1600][i-1] if cs=='TOC_CHAY' else [40,70,100,130,160][i-1]
        rows.append((f'TBT_{o}_{i}', f'{ten} bậc {i}', o, i, r, cs, gt, ng, 'GD'))
w('trang_bi_thu', ['tbt_id','_ten','o','bac','realm_yc','chi_so','gia_tri_bp','nguon','giao_dich'], rows,
  'v11.1 Q89: 4 ô trang bị thú × 5 bậc; rơi map VIP + map Hóa Thần+ + boss truyện; giao dịch được (Q53)', 'tbt_id',
  {'tbt_id':'id','_ten':'text','bac':'int','gia_tri_bp':'int','nguon':'text'})

# 3. Sao tọa kỵ
SAO=[(s, 'ITM_THUCAN_TK;TINH_THEO_HE', [5,8,12,18,25,35,50,70,100][s-1], [10000,9000,8000,7000,6000,5000,4000,3000,2000][s-1],
      2000, {3:'VET_CHAN',6:'HAO_QUANG_THU',9:'HINH_THAI_UY'}.get(s,''), 500) for s in range(1,10)]
w('toa_ky_sao', ['sao','nguyen_lieu','so_luong','ti_le_bp','chi_so_phu_them_bp','mo_ngoai_hinh','may_man_that_bai_bp'], SAO,
  'v11.1 Q89: lên sao tọa kỵ 1–9; thất bại mất nguyên liệu, không tụt sao, +5% may mắn mỗi lần hỏng; TINH_THEO_HE = lôi tinh/hỏa tinh… theo hệ tọa kỵ', 'sao',
  {'sao':'int','so_luong':'int','ti_le_bp':'int','chi_so_phu_them_bp':'int','may_man_that_bai_bp':'int'})

# 4. Bộ Cổ tộc + Tiên (Q90, số đã chỉnh sau G10 → Q92)
CT=[]
def bo(b, ten, sao_realm, cs, bp, nguon, nl, dau, bp_ten, bp_tac, bp_yeu, yeu_bd):
    for s in (1,2,3):
        CT.append((f'{b}_{s}', b, ten, s, sao_realm[s-1], cs, ';'.join(str(v[s-1]) for v in bp), dau[s-1], nguon, nl,
                   bp_ten if s==3 else '', bp_tac if s==3 else '', bp_yeu if s==3 else '', yeu_bd))
bo('CO_THAN','Cổ Thần Chiến Khải',['REALM_05','REALM_06','REALM_07'],'HP;THU',[[400,700,1000],[400,700,1000]],
   'Kết Đan (lớp 1): mảnh bản vẽ từ băng tinh ký ức đầu tiên; sao 1: máu Cổ Thần ở Truyền Thừa Điện, lớp 2 Hóa Thần (khớp ch.285); sao 2 Anh Biến; sao 3 Vấn Đỉnh (Q97)','Cổ Thần Tinh Huyết + băng tinh ký ức',
   ['1 sao vàng đỏ giữa trán','2 sao + giáp cổ tay sáng, nứt đất khi đứng','3 sao xoay chậm + phù văn cổ sau lưng'],
   'Cổ Thần Pháp Tướng','To 25%, +15% HP tối đa, thời gian bị khống chế −50%; 10 giây; hồi 600 giây','Khi bật: −15% tốc chạy, dễ trúng chiêu diện rộng','TOC_CHAY:-300')
bo('CO_MA','Cổ Ma Huyết Bào',['REALM_04','REALM_05','REALM_07'],'ATK;HUT_MAU',[[400,700,1000],[100,200,300]],
   'Tu Ma Hải (chuỗi ma tu) + Cự Ma ở Vũ Chi Tiên Giới (B509)','Ma Tâm Tinh',
   ['Mắt đỏ nhẹ, áo choàng đen','Ma văn tím đỏ hai má + giáp vai xương','Ấn ma 3 nhánh trên trán + tia hắc lôi quanh người'],
   'Huyết Ma Thôn Phệ','+15% Công, +6% hút máu; 10 giây; hồi 600 giây','Khi bật: mất 1% HP hiện tại mỗi giây, nhận +10% sát thương Lôi','')
bo('CO_YEU','Yêu Linh Huyễn Y',['REALM_06','REALM_06','REALM_07'],'NE;TOC_CHAY',[[200,400,600],[400,700,1000]],
   'Yêu Linh Chi Địa (chuỗi nhiệm vụ + boss Cổ Yêu Tướng B611)','Yêu Linh Tinh Phách',
   ['Yêu văn xanh ngọc quanh mắt','Dải lụa bạc, bóng tai/đuôi thú khi lướt','3 yêu linh châu xoay quanh, tàn ảnh khi chạy'],
   'Yêu Linh Huyễn Ảnh','+25% tốc chạy, +15% né, để lại 1 hư ảnh đánh lạc hướng; 8 giây; hồi 600 giây','Khi bật: −20% Thủ','')
bo('TIEN','Vũ Tiên Đạo Y',['REALM_06','REALM_06','REALM_07'],'LINH_LUC;GIAM_HOI_CHIEU',[[400,700,1000],[150,300,500]],
   'Vũ Chi Tiên Giới + Lôi chi Tiên Giới; cần mốc Tiên Lực Anh Biến (Q51)','Tiên Ngọc vỡ',
   ['Vòng tiên quang mờ sau đầu','Vòng sáng rõ + dải tiên đái','Vòng sáng + 3 lá tiên xoay, mây dưới chân'],
   'Tiên Lực Trào Dâng','Chiêu không tốn linh lực, +10% sát thương chiêu; 8 giây; hồi 600 giây','Sau khi hết: −20% hồi linh lực trong 10 giây','')
w('co_toc_bo', ['bo_sao_id','bo','_ten','sao','realm_yc','chi_so','gia_tri_bp','_dau_hieu','nguon','nguyen_lieu','_bo_phat','_bo_phat_tac_dung','_bo_phat_diem_yeu','diem_yeu_bi_dong'], CT,
  'v11.1 Q90/Q92: bộ cải trang Cổ Thần/Cổ Ma/Cổ Yêu + Tiên; mặc 1 bộ; trần 10%; sao 4–9 Bước 2; bộc phát tính trần Q39', 'bo_sao_id',
  {'bo_sao_id':'id','_ten':'text','sao':'int','_dau_hieu':'text','nguon':'text','nguyen_lieu':'text','_bo_phat_tac_dung':'text?','_bo_phat_diem_yeu':'text?','diem_yeu_bi_dong':'str?'})

# 5. Cải trang phe phái (thời trang, chỉ số ≤3% theo file 04 §9.1)
PHE=[('CT_HANGNHAC','Đạo bào sơn môn','Xám, xanh nhạt','—','Nhiệm vụ đầu game','CHOI'),
 ('CT_MATU','Ma tu Tu Ma Hải','Đen, đỏ máu, tím','Hắc khí quanh thân','Chuỗi Tu Ma Hải','CHOI'),
 ('CT_THIAM','Thi Âm trường bào','Đen xám, lục u ám','Da tái, mũ trùm','Boss Tu Ma Hải','CHOI'),
 ('CT_LUYENHON','Hắc bào quỷ diện','Đen, xám khói','Hồn khí bốc từ mắt','Sự kiện thủ tông B512','CHOI'),
 ('CT_CHUTUOC','Chiến giáp Chu Tước','Đỏ rực, vàng kim','Ấn chim lửa mu bàn tay','Chu Tước Mộ (Q41)','CHOI'),
 ('CT_TUYETVUC','Áo lông Tuyết Vực','Trắng tuyết, xanh băng','Hàn khí','Trân Bảo Các','SHOP'),
 ('CT_TIENDI','Đồ đằng Tiên Di','Nâu đất, xanh rêu','Hình lá giữa trán (1–3 lá)','Tháp Tiên Di B605','CHOI'),
 ('CT_CUMA','Chiến giáp Cự Ma','Đen, xám sắt','Dấu Cự Ma trên ngực, dáng to','B509','CHOI'),
 ('CT_THIENVAN','Trường bào 7 hệ','Tử hệ: trắng + tím (poster phim, khách hàng); 6 hệ khác game tự đặt','Phù văn màu theo hệ','Xếp hạng nội tông B607 (mỗi hệ 1 màu)','CHOI'),
 ('CT_LOITIEN','Lôi bào Lôi Tiên Điện','Tím điện, lam sáng','Lôi văn tia chớp trên trán','Danh hiệu khách khanh Lôi Tiên Điện','CHOI'),
 ('CT_YEUTOC','Giáp xương yêu tộc','Đỏ, đen, vàng đất','Yêu văn mặt, sừng nhỏ','Trân Bảo Các','SHOP')]
w('cai_trang_phe', ['ct_id','_ten_b','_mau','_dau_hieu','nguon','kenh'], PHE,
  'v11.1 Q91: bộ cải trang theo phe phái (G9 việc 3); tên riêng là bộ B; chỉ số theo luật thời trang ≤3%; tối đa 2 bộ SHOP; nối fashion_piece khi vẽ', 'ct_id',
  {'ct_id':'id','_ten_b':'text','_mau':'text','_dau_hieu':'text','nguon':'text'})

# 6. Danh hiệu truyện (bậc theo file 04 §10b.2; chỉ số ≤ 100 bp)
DH=[('DH_TANTU','Tán Tu',1,'TAO_NV','Tạo nhân vật','HP:50','VV'),
 ('DH_DAOHUU','Đạo Hữu',1,'XA_HOI','Kết bạn 20 người','HP:50','VV'),
 ('DH_TIENBOI','Tiền Bối',2,'XA_HOI','Dẫn 10 người mới đột phá Trúc Cơ (sư đồ, Q59)','HP:100','VV'),
 ('DH_TIENSU','Tiên Sư',2,'TRUYEN','Xong chuỗi Hóa Phàm (Q68)','TU_VI:100','VV'),
 ('DH_PHAMTAM','Phàm Tâm Ngộ Đạo',3,'TRUYEN','Hóa Phàm + Phàm Tâm đủ 8 mảnh','TU_VI:100','VV'),
 ('DH_LAOQUAI','Lão Quái',3,'TU_LUYEN','Hóa Thần và tuổi quá 60% thọ nguyên','HP:100','VV'),
 ('DH_SATTINH','Sát Tinh',4,'Y_CANH','Ý Cảnh Sát Lục viên mãn','ATK:100','VV'),
 ('DH_MADAU','Ma Đầu',3,'PK','Nghiệp PK đỏ 7 ngày liền','ATK:50','NGAY_30'),
 ('DH_DAIHONSU','Đại Hồn Sư',4,'HE_DAO','Hệ đạo Luyện Hồn cấp tối đa','HP:100','VV'),
 ('DH_THUATCHU','Thuật Chú Sư',3,'BOSS','Qua tháp 9 tầng Tiên Di (B605)','HP:100','VV'),
 ('DH_YEUTUONG','Yêu Tướng',4,'CO_TOC','Bộ Cổ Yêu sao 3','NE:50','VV'),
 ('DH_COTHANHUYET','Cổ Thần Huyết',2,'CO_TOC','Bộ Cổ Thần sao 1','HP:50','VV'),
 ('DH_TAMTINH','Cổ Thần Tam Tinh',4,'CO_TOC','Bộ Cổ Thần sao 3','HP:100','VV'),
 ('DH_MAVAN','Ma Văn Tam Trọng',4,'CO_TOC','Bộ Cổ Ma sao 3','ATK:100','VV'),
 ('DH_TIENQUANG','Tiên Quang',4,'CO_TOC','Bộ Tiên sao 3','TU_VI:100','VV'),
 ('DH_THIENKIEU','Thiên Kiêu',4,'TU_LUYEN','Thành tựu Thiên Kiêu (file 14)','ATK:100','VV'),
 ('DH_KIEMTON','Kiếm Tôn',5,'TOP','Top 1 Luận Kiếm Đài cuối mùa','ATK:100','MUA'),
 ('DH_TUHE','Tử Hệ Thủ Tịch',4,'TOP','Top 1 xếp hạng nội tông B607 trong tuần','ATK:100','NGAY_7'),
 ('DH_CHUTUOCTU','Chu Tước Tử',6,'TOP','Người thắng Chu Tước Mộ mùa (B602, Q41)','HP:100','MUA'),
 ('DH_LOITIEN_KK','Khách khanh Lôi Tiên Điện',5,'TRUYEN','Ngân Giác Lôi Thú sao 6 + qua B711','HP:100','VV'),
 ('DH_LOILONG','Ngự Lôi Long',5,'TOA_KY','Ghép đủ Thái Cổ Lôi Long','TOC_CHAY:100','VV'),
 ('DH_VODAOTAM','Phá đạo tâm thiên kiêu',3,'BOSS','Thắng khiêu chiến B508','ATK:50','VV'),
 ('DH_TRAMNGAY','Sống sót trăm ngày',4,'SU_KIEN','Sống qua Lệnh truy sát trăm ngày (Q25)','HP:100','VV'),
 ('DH_HOANGTUYEN','Kẻ về từ Hoàng Tuyền',3,'BOSS','Qua phó bản B706','HP:50','VV'),
 ('DH_THAMLANG','Truy bảo',3,'BOSS','Hạ Tham Lang 10 lần (B704)','ROI_DO:50','VV'),
 ('DH_THANHTHUY','Phá khốn sát tinh',4,'SU_KIEN','Giải cứu B703','ATK:100','VV'),
 ('DH_VONGNGUYET','Phong ấn Vọng Nguyệt',4,'BOSS','Tham gia phong ấn B717 lần đầu','HP:100','VV'),
 ('DH_COTHAN_DAU','Khai mở Cổ Thần Chi Địa',6,'DAU_SERVER','Đội đầu tiên server qua lớp 2 Cổ Thần Chi Địa','HP:100','VV'),
 ('DH_HUYETLANG','Lang Vương',3,'TOA_KY','Huyết Lang sao 9','TOC_CHAY:50','VV')]
w('danh_hieu', ['dh_id','_ten_b','ten_a','bac','nguon_loai','dieu_kien','chi_so','han'],
  [(a,b,'',c,d,e,f,g) for a,b,c,d,e,f,g in DH],
  'v11.1 Q91: danh hiệu theo truyện (G9 việc 4 chọn lọc); bậc 1–6 file 04 §10b.2; chỉ số ≤ 1%; ten_a điền trước công khai', 'dh_id',
  {'dh_id':'id','_ten_b':'text','ten_a':'str?','bac':'int','dieu_kien':'text','han':'str'})
print('toa_ky', len(TK), 'tbt', len(rows), 'co_toc', len(CT), 'phe', len(PHE), 'dh', len(DH))
