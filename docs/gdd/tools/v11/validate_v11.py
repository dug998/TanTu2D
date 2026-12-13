#!/usr/bin/env python3
"""Kiểm dữ liệu nháp v11 (data_v11/). Luật LT38–LT45 (LT34–37 đã dành cho Nghịch Tu, tên riêng, REALM_08+, trường năng lượng)."""
import csv, os, sys, collections
ROOT=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DATA=os.path.abspath(sys.argv[1]) if len(sys.argv)>1 else (os.path.join(ROOT,'data') if os.path.isdir(os.path.join(ROOT,'data')) else os.path.join(ROOT,'docs','gdd','data'))
D=lambda n: list(csv.DictReader(open(os.path.join(DATA,n),encoding='utf-8')))
R={r['realm_id']:r for r in D('realm.csv')}
loi=[]
def L(ma,ok,msg):
    if not ok: loi.append(f'{ma}: {msg}')
boss=D('boss_v11.csv'); pet=D('pet_story.csv'); yc=D('y_canh_nhanh.csv'); pb=D('phap_bao_bac.csv')
dt=D('do_tinh_luat.csv'); pt=D('pham_tam.csv'); cb=D('co_buoc2.csv'); th=D('tan_hon.csv')
ids=[b['boss_id'] for b in boss]
L('LT38',len(ids)==len(set(ids)),'boss_id trùng')
old={r['boss_id'] for r in csv.DictReader(open(os.path.join(DATA,'boss.csv'),encoding='utf-8'))}
for b in boss: L('LT38',b['khuon_chi_so'] in old,f"{b['boss_id']} khuôn chỉ số không có trong boss.csv")
dem=collections.Counter(b['realm_id'] for b in boss)
for rid in [f'REALM_0{i}' for i in range(1,8)]: L('LT38',dem[rid]>=2,f'{rid} có dưới 2 boss')
for b in boss:
    r=R[b['realm_id']]; L('LT38',int(r['level_tu'])<=int(b['level'])<=int(r['level_den']),f"{b['boss_id']} level {b['level']} ngoài khoảng {r['ten']}")
    if b['giet_duoc']=='0': L('LT39',b['co_buoc2'].startswith('FLAG_'),f"{b['boss_id']} không giết được nhưng thiếu cờ Bước 2")
petid={p['pet_id'] for p in pet}
for b in boss:
    if b['thuan_phuc']: L('LT40',b['thuan_phuc'] in petid,f"{b['boss_id']} thuần phục thú không có: {b['thuan_phuc']}")
for p in pet:
    if p['nguon'].startswith('BOSS_'): L('LT40',p['nguon'] in ids,f"{p['pet_id']} nguồn boss không có")
    if p['he_so_moi_truong_bp']!='10000': L('LT40',bool(p['map_moi_truong']),f"{p['pet_id']} có hệ số môi trường nhưng không có map")
tdao=D('thuat_dao.csv')
L('LT41',len(yc)==3 and len(tdao)==3,'Q82: 3 Ý Cảnh + 3 Thuật Đạo')
hat=[y['hat_ban_nguyen'] for y in yc]+[x['hat_ban_nguyen_buoc2'] for x in tdao]
L('LT41',len(set(hat))==6,'mỗi Ý Cảnh / Thuật Đạo 1 hạt bản nguyên riêng')
L('LT41',len({y['bang_mau'] for y in yc}|{x['bang_mau'] for x in tdao})==6,'mỗi nhánh 1 bảng màu riêng (Q51)')
hop={y['nhanh_id'] for y in yc}|{x['thuat_id'] for x in tdao}
for bac in {p['bac_id'] for p in pb}:
    rows=[p for p in pb if p['bac_id']==bac]; hs=[int(p['he_so_bp']) for p in rows]
    L('LT42',len(rows)==4 and hs==sorted(hs) and len(set(hs))==4,f'{bac} phải đủ 4 phẩm tăng dần')
    L('LT42',all(p['nang_cap']=='ON_DUONG' for p in rows),f'{bac} nâng cấp phải là ôn dưỡng (Q75, không ăn pháp bảo)')
L('LT42',[p['co_dong_buoc2'] for p in pb if p['bac_id']=='PB_BAC5'][0]=='1','bậc 5 phải đóng cho Bước 2')
L('LT43',[int(d['do_tinh']) for d in dt]==list(range(90,101)),'độ tinh phải đủ 90..100')
tong=sum(int(d['trong_so']) for d in dt); p100=int(dt[-1]['trong_so'])/tong
L('LT43',tong==10000,f'tổng trọng số độ tinh = {tong}, phải 10000')
L('LT43',p100<=0.03,f'tỉ lệ Hoàn Mỹ {p100:.1%} > 3%')
for d in pt: L('LT44',int(d['min'])<int(d['max']),f"{d['dong_id']} min ≥ max")
L('LT44',len(pt)>=int(pt[0]['so_dong'])*2,'pool Phàm Tâm phải ≥ 2 lần số dòng')
L('LT45',len(cb)==10,'phải đủ 10 tuyến Bước 2 (Q74, Q96: bỏ Tôn Thái)')
for c in cb:
    if c['dat_boi'].startswith('BOSS_'): L('LT45',c['dat_boi'] in ids,f"{c['co_id']} đặt bởi boss không có")
L('LT45',sum(1 for t in th if t['bay']=='1')==1 and len(th)==3,'tàn hồn: đúng 3, đúng 1 bẫy (Q71)')
rb=D('realm_buoc2.csv')
L('LT36',[r['realm_id'] for r in rb]==[f'REALM_{i:02d}' for i in range(8,14)],'REALM_08–13 phải đủ, đúng thứ tự')
L('LT36',all(r['dong']=='1' for r in rb),'cảnh giới Bước 2 phải đóng')
import json
cfg=json.load(open(os.path.join(DATA,'server_config.json')))
L('LT36',cfg.get('canh_gioi',{}).get('cap_toi_da')==int(R['REALM_07']['level_den']),'cap_toi_da phải bằng cấp cuối cảnh giới đang mở')
dh=D('dong_hanh_loi.csv')
for pid in ('PET_KHILINH','PET_LOIOA'): L('LT46',sum(1 for x in dh if x['dong_hanh']==pid)>=30,f'{pid} cần ≥ 30 câu thoại (Q83)')
tr=D('ten_rieng.csv')
pbs=D('phap_bao.csv'); bacs={p['bac_id'] for p in pb}
for x in pbs:
    if x['nhanh_hop']: L('LT42',x['nhanh_hop'] in hop,f"{x['pb_id']} nhánh hợp không có: {x['nhanh_hop']}")
for x in pbs: L('LT42',x['bac_id'] in bacs and x['bac_id']!='PB_BAC5',f"{x['pb_id']} bậc không hợp lệ hoặc bậc 5 (đóng)")
for b in ['PB_BAC1','PB_BAC2','PB_BAC3','PB_BAC4']: L('LT42',sum(1 for x in pbs if x['bac_id']==b)>=2,f'{b} cần ≥2 pháp bảo')
for r in tr:
    L('LT35',r['_ten_b'] and r['_ten_b']!=r['_ten_goc'],f"{r['ten_id']} bộ B trống hoặc trùng tên gốc")
chuaA=sum(1 for r in tr if not r['_ten_a'])
kl=sum(1 for x in pbs if x['kiem_lai']=='1')+sum(1 for b in boss if b['kiem_lai']=='1')+sum(1 for p in pet if p['kiem_lai']=='1')+sum(1 for y in yc if y['kiem_lai']=='1')
print(f'v11 nháp: {len(boss)} boss, {len(pet)} thú, {len(yc)} nhánh Ý Cảnh, {len(pb)} dòng pháp bảo · {kl} mục còn ⚠ (chưa kiểm xong)')
print(f'Tên riêng: {len(tr)} mục, bộ A còn trống {chuaA} (bắt buộc điền trước thứ công khai đầu tiên, Q07/Q29)')
print('LỖI:',len(loi)); [print(' ',x) for x in loi]
sys.exit(1 if loi else 0)
