#!/usr/bin/env python3
"""Sinh dữ liệu nháp GDD v11 đợt 1 (Phần 2) từ claude/phan-tich-sau-noi-dung.md và sổ Q64–Q77.
Ghi thẳng vào data/ (gộp ở Phần 3, 12/12; schema trong data/_schema.json).
Chạy: python3 tools/v11/gen_v11_dot1.py  (từ thư mục gốc gdd10)"""
import csv, re, os, sys
ROOT=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC=os.path.join(ROOT,'phan_tich_sau_noi_dung.md'); OUT=os.path.join(ROOT,'data'); os.makedirs(OUT,exist_ok=True)
realm={r['ten']:r for r in csv.DictReader(open(os.path.join(ROOT,'data','realm.csv'),encoding='utf-8'))}
md=open(SRC,encoding='utf-8').read()
def w(name,rows,cols):
    with open(os.path.join(OUT,name),'w',newline='',encoding='utf-8') as f:
        wr=csv.DictWriter(f,fieldnames=cols,lineterminator='\n'); wr.writeheader(); [wr.writerow(r) for r in rows]
    print(name,len(rows))
# ---------- boss ----------
LOAI={'TG':'THE_GIOI','PB':'PHO_BAN','BC':'BI_CANH','KC':'KHIEU_CHIEN','SS':'SONG_SOT','TT':'TRUY_THUONG'}
NHOM=[('KHOI_LOI',r'khôi lỗi|Tiên Vệ|trận linh|Mắt trận|Cửu Tuyệt|Lôi Trì Tâm|Thủ quan|Thủ Tị Thiên Quan'),
      ('HON',r'Du Hồn|ma niệm|tàn niệm|Tàn hồn|Đại Hồn Sư|Lục Dục|Bóng Cổ Yêu|Thần Thức Tử Hải|Hư ảnh|Thi vương|Ma hồn|Chủ Hoàng Tuyền'),
      ('CU_THE',r'Cự Ma|Ma Đồng|Huyết Hải|Vọng Nguyệt|Thiên Đạo Sứ Giả|Địa Ma|Yêu Tướng|Chủ Lôi Ngục'),
      ('THU',r'Yêu lang|Hỏa Thú|Thú vương|Yêu thú|hải yêu|Hải yêu|Lôi Thú|Lôi Long|Vụ Thú|Khôi lỗi Thổ Hành'),
      ('SU_KIEN',r'truy sát lệnh|Thiên Vận Tử truy sát|Kẻ địch đánh|Trưởng lão Vân Thiên|Sát tinh bị giam')]
def nhom(ten):
    for k,p in NHOM:
        if re.search(p,ten,re.I): return k
    return 'NGUOI'
KHONG_GIET={'B506':'FLAG_THACSAM_THUC','B510':'FLAG_LANGTHIENHAU','B705':'FLAG_THIENVANTU','B717':'FLAG_VONGNGUYET','B718':'FLAG_BOILA'}
CO_B2={'B703':'FLAG_THANHTHUY','B704':'FLAG_THAMLANG','B711':'FLAG_LOITIENDIEN'}
THUAN_PHUC={'B707':'PET_NGANGIAC_LOITHU','B708':'PET_THAICO_LOILONG','B711':'PET_LOIOA','B713':'PET_VUTHU','B302':'PET_KHILINH','B205':'PET_HOAPHAN'}
CG_HEAD=re.compile(r'^### (Ngưng Khí|Trúc Cơ|Kết Đan|Nguyên Anh|Hóa Thần|Anh Biến|Vấn Đỉnh) \(lv (\d+)–(\d+)\)',re.M)
bosses=[]; cg=None; lv=None
sec=md.split('## 2. Bảng boss')[1].split('## 3.')[0]
for line in sec.split('\n'):
    m=CG_HEAD.match(line)
    if m: cg=m.group(1); lv=(int(m.group(2)),int(m.group(3))); continue
    if not line.startswith('| B'): continue
    c=[x.strip() for x in line.strip('|').split('|')]
    ma,ten,loai,truyen,coche=c[0],re.sub(r'\*\*','',c[1]),c[2],c[3],c[4]
    loai0=loai.split()[0].split('/')[0]
    l=LOAI.get(loai0,'SU_KIEN' if 'sự kiện' in loai else ('RAID' if 'Raid' in loai else 'PHO_BAN'))
    if 'Raid' in loai: l='RAID'
    if 'sự kiện' in loai and loai0 not in LOAI: l='SU_KIEN'
    lon = l in ('THE_GIOI','RAID') or 'đội lớn' in loai or 'nhiều pha' in loai
    nh=nhom(ten)
    nhan='LAI' if 'LAI' in truyen else ('TU' if 'TỰ' in truyen else 'TN')
    ch=';'.join(re.findall(r'\d+(?:–\d+)?',truyen))
    lvb=lv[1] if lon or l in ('BI_CANH','SONG_SOT') else max(lv[0],lv[1]-3)
    kcs={'PHO_BAN':'BOSS_010','BI_CANH':'BOSS_009','RAID':'BOSS_006'}.get(l, 'BOSS_00%d'%min(5,max(1,(lvb-19)//9+1)))
    bosses.append(dict(boss_id='BOSS_'+ma, realm_id=realm[cg]['realm_id'], _canh_gioi=cg, khuon_chi_so=kcs,
        level=lvb, loai=l,
        khuon=f'KHUON_{nh}_{"LON" if lon else "THUONG"}', nhan=nhan, _chuong=ch,
        giet_duoc='0' if ma in KHONG_GIET else '1', co_buoc2=KHONG_GIET.get(ma,CO_B2.get(ma,'')),
        thuan_phuc=THUAN_PHUC.get(ma,''), kiem_lai='1' if '⚠' in line else '0',
        _ten_goc=ten, _co_che=coche))
w('boss_v11.csv',bosses,list(bosses[0].keys()))
# ---------- thú truyện ----------
pets=[('PET_HOAPHAN','Thú Hỏa Phần','HOA','LINH_THU','REALM_02',0,'BOSS_B205','TU',''),
 ('PET_VANTHU','Văn Thú','VAN','LINH_THU','REALM_04',3,'NV_CHUOI_NGUYENANH','TN','229;508;642'),
 ('PET_HONTHU','Hồn thú Tiên Di','HON','LINH_THU','REALM_05',4,'MAP_TIENDI','TN','347'),
 ('PET_LINHTRUNG','Linh trùng (bầy)','HON','LINH_THU','REALM_03',2,'CHE_TAO','LAI',''),
 ('PET_XATHANXA','Xạ Thần Xa','NONE','CHIEN_XA','REALM_06',6,'BOSS_B702','TN',''),
 ('PET_NGANGIAC_LOITHU','Ngân Giác Lôi Thú','LOI','TOA_KY','REALM_07',6,'BOSS_B707','TN','618'),
 ('PET_THAICO_LOILONG','Thái Cổ Lôi Long','LOI','TOA_KY_BAY','REALM_07',7,'BOSS_B708','TN','648'),
 ('PET_LOIOA','Lôi Oa','LOI','LINH_THU','REALM_07',7,'BOSS_B711','TN',''),
 ('PET_VUTHU','Vụ Thú','SUONG','LINH_THU','REALM_07',7,'BOSS_B713','TU','805'),
 ('PET_KHILINH','Khí linh (kiểu ma hồn kiếm linh)','NONE','KHI_LINH','REALM_03',0,'BOSS_B302','TN','')]
MOI_TRUONG={'LOI':'MAP_LOITIENDIEN;MAP_LOINGUC;MAP_LOITIENGIOI','HOA':'MAP_HOAPHAN','HON':'MAP_TIENDI;MAP_HOANGTUYEN','SUONG':'MAP_LATHIEN_VU','VAN':'MAP_TANGKINH','NONE':''}
w('pet_story.csv',[dict(pet_id=a,_ten_goc=b,he=c,loai=d,realm_mo=e,than_thuc_can=f,nguon=g,nhan=h,_chuong=i,
   map_moi_truong=MOI_TRUONG[c],he_so_moi_truong_bp=20000 if MOI_TRUONG[c] else 10000,
   thanh_no='1' if d in ('TOA_KY','TOA_KY_BAY','LINH_THU','CHIEN_XA') else '0',
   kiem_lai='0') for a,b,c,d,e,f,g,h,i in pets],
  ['pet_id','_ten_goc','he','loai','realm_mo','than_thuc_can','nguon','nhan','_chuong','map_moi_truong','he_so_moi_truong_bp','thanh_no','kiem_lai'])
# ---------- Ý Cảnh 5 nhánh ----------
yc=[('YC_SATLUC','Sát Lục','DON_SAT_THUONG','VFX_PAL_SATLUC','BN_SATLUC','504;572;578','0'),
    ('YC_SINHTU','Sinh Tử (Hoàng Tuyền)','HO_TRO_HUT_MAU','VFX_PAL_SINHTU','BN_SINHTU','271;527;604','0'),
    ('YC_TUENGUYET','Tuế Nguyệt','LAM_CHAM_HOI_CHIEU','VFX_PAL_TUENGUYET','BN_TUENGUYET','','1')]   # Q82 (G7): 3 ý cảnh thật của Bước 1
w('y_canh_nhanh.csv',[dict(nhanh_id=a,_ten=b,vai=c,bang_mau=d,hat_ban_nguyen=e,_chuong=f,kiem_lai=g,
   realm_chon_chinh='REALM_05',realm_cham_nhan_qua='REALM_07',mat_tien_do_doi_bp=3000) for a,b,c,d,e,f,g in yc],
  ['nhanh_id','_ten','vai','bang_mau','hat_ban_nguyen','_chuong','kiem_lai','realm_chon_chinh','realm_cham_nhan_qua','mat_tien_do_doi_bp'])
td=[('TD_LOI','Lôi','KHONG_CHE_LAN','VFX_PAL_LOI','BN_LOI','699;717;736'),('TD_HUYEN','Huyễn (Chân Giả)','NE_AO_ANH','VFX_PAL_HUYEN','BN_CHANGIA','298;450;679'),
    ('TD_HON','Hồn','TRIEU_HOI_DOT','VFX_PAL_HON','BN_HON','375;384')]
w('thuat_dao.csv',[dict(thuat_id=a,_ten=b,vai=c,bang_mau=d,hat_ban_nguyen_buoc2=e,_chuong=f,realm_mo='REALM_06',he_so_bp=5000) for a,b,c,d,e,f in td],
  ['thuat_id','_ten','vai','bang_mau','hat_ban_nguyen_buoc2','_chuong','realm_mo','he_so_bp'])
# ---------- pháp bảo 5 bậc × 4 phẩm ----------
BAC=[('PB_BAC1','Pháp khí','REALM_01',0,0,'0'),('PB_BAC2','Pháp bảo','REALM_03',1,0,'0'),('PB_BAC3','Cổ bảo','REALM_05',1,1,'0'),
     ('PB_BAC4','Tiên bảo','REALM_06',2,1,'0'),('PB_BAC5','Bản nguyên bảo','',2,1,'1')]  # bậc 5: REALM_08+ chưa có (LT36, Phần 5)
PHAM=[('HA',10000),('TRUNG',11500),('THUONG',13000),('CUC',15000)]
w('phap_bao_bac.csv',[dict(bac_id=b,_ten=t,realm_mo=r,so_chieu=c,khi_linh=k,co_dong_buoc2=f,pham=p,he_so_bp=h,nang_cap='ON_DUONG')
   for b,t,r,c,k,f in BAC for p,h in PHAM],['bac_id','_ten','realm_mo','so_chieu','khi_linh','co_dong_buoc2','pham','he_so_bp','nang_cap'])
# ---------- độ tinh (Q69) ----------
w('do_tinh_luat.csv',[dict(do_tinh=v,trong_so=wt,nhan='HOAN_MY' if v==100 else '') for v,wt in
   [(90,1600),(91,1500),(92,1400),(93,1200),(94,1000),(95,900),(96,800),(97,650),(98,500),(99,250),(100,200)]],['do_tinh','trong_so','nhan'])
# ---------- Phàm Tâm (Q68) ----------
pt=[('PT_HP','Máu tối đa','bp',100,300),('PT_KHANG_TAMMA','Kháng tâm ma','bp',200,500),('PT_TUVI_TREO','Tu vi khi treo','bp',100,300),
    ('PT_HOI_CHIEU','Giảm hồi chiêu','bp',50,200),('PT_THAN_THUC','Thần Thức','diem',1,3),('PT_NE','Né tránh','bp',50,150),
    ('PT_HOI_LINHLUC','Hồi linh lực','bp',100,300),('PT_THO_NGUYEN','Thọ nguyên tối đa','nam',5,20)]
w('pham_tam.csv',[dict(dong_id=a,_ten=b,don_vi=c,min=d,max=e,so_dong=3,tay_khi='REALM_04',khoa_khi='REALM_05') for a,b,c,d,e in pt],
  ['dong_id','_ten','don_vi','min','max','so_dong','tay_khi','khoa_khi'])
# ---------- cờ Bước 2 (Q74) ----------
cb=[('FLAG_THACSAM_THUC','Thác Sâm','BOSS_B506'),('FLAG_THIENVANTU','Thiên Vận Tử','BOSS_B705'),('FLAG_LANGTHIENHAU','Lăng Thiên Hầu','BOSS_B510'),
    ('FLAG_THANHTHUY','Thanh Thủy','BOSS_B703'),('FLAG_TUDONAM','Tư Đồ Nam','NV_CHUOI_ANHBIEN'),('FLAG_LMU_HOISINH','Lý Mộ Uyển','NV_CHUOI_HOATHAN'),
    ('FLAG_TONTHAI','Tôn Thái','NV_LATHIEN'),('FLAG_LOITIENDIEN','Lôi Tiên Điện chủ','BOSS_B711'),('FLAG_BOILA','Cổ Yêu Bối La','BOSS_B718'),
    ('FLAG_VONGNGUYET','Vọng Nguyệt','BOSS_B717'),('FLAG_THAMLANG','Tham Lang','BOSS_B704')]
w('co_buoc2.csv',[dict(co_id=a,_tuyen=b,dat_boi=c,ket_buoc1='MO',doc_boi='BUOC2') for a,b,c in cb],['co_id','_tuyen','dat_boi','ket_buoc1','doc_boi'])
# ---------- tàn hồn dẫn đường (Q71) ----------
w('tan_hon.csv',[dict(tan_hon_id='TH_NGOCBOI',vai='DAN_TAN_THU',realm_tu='REALM_01',realm_den='REALM_03',bay=0,nut_cam_nang=1),
   dict(tan_hon_id='TH_TUONGHON',vai='DAN_THANTHUC_PK',realm_tu='REALM_02',realm_den='REALM_03',bay=0,nut_cam_nang=1),
   dict(tan_hon_id='TH_LAOQUAI',vai='BAY_DOAT_XA',realm_tu='REALM_04',realm_den='REALM_04',bay=1,nut_cam_nang=0)],
  ['tan_hon_id','vai','realm_tu','realm_den','bay','nut_cam_nang'])
