#!/usr/bin/env python3
"""Q53/Q55/Q57: áp cờ giao dịch cho item.csv theo luật trong data/co_giao_dich.csv. In số món đổi. Chạy lại an toàn (idempotent)."""
import csv, os, collections
ROOT=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); D=os.path.join(ROOT,'data')
def rd(n): return list(csv.DictReader(open(os.path.join(D,n),encoding='utf-8')))
items=rd('item.csv'); shop=rd('shop.csv'); src=rd('item_source.csv')
tien=collections.defaultdict(set)
for s in shop: tien[s['item_id']].add(s['tien_te'])
craft={s['item_id'] for s in src if s['loai_nguon'] in ('CRAFT','CHE_TAO','RECIPE')}
nguon=collections.defaultdict(set)
for s in src: nguon[s['item_id']].add(s['loai_nguon'])
def luat(i):
    loai=i['loai']; han=i['kieu_han']!='VINH_VIEN'; ln='CUR_LN' in tien[i['item_id']]; npc=bool(tien[i['item_id']])
    lam_ra=i['item_id'] in craft
    if i['item_id']=='ITM_LENHBAI_LN': return 'KHI_DUNG','LENH_BAI_LN'
    if nguon[i['item_id']] and nguon[i['item_id']] <= {'ACTIVITY','QUEST','SYSTEM'}: return 'KHI_NHAN','CHI_NGUON_MIEN_PHI'
    if loai in ('THOI_TRANG','TOA_KY','PHU_KIEN','LINH_THU','PHO_DIEN'):
        if han: return 'KHI_DUNG','CO_HAN_HOP'                     # hộp chưa mở giao dịch, mở ra khóa
        if ln: return 'KHI_NHAN','VINH_VIEN_SHOP_LN'                # giữ giá trị nạp
        if npc: return 'KHI_NHAN','VINH_VIEN_SHOP'
        return i['khoa'] if i['khoa']!='KHONG' else 'KHI_DUNG','VINH_VIEN_SU_KIEN_BOSS'
    if loai in ('DAN','CHUC_NANG') and npc and not lam_ra:
        if ln: return 'KHI_DUNG','SHOP_LN_CHUA_DUNG'                # bùa/vé/túi chưa dùng: giao dịch; dùng: khóa (Q55, Q70)
        return 'KHI_NHAN','NPC_TIEU_HAO'                            # đan, phù chỉ mua NPC: khóa
    if loai in ('NGUYEN_LIEU','DA','SU_KIEN','XU_SU_KIEN','CHIEU_VAN','DAN','CHUC_NANG'): return 'KHONG','NGUOI_CHOI_LAM_RA_HOAC_THO'
    return i['khoa'],'GIU_NGUYEN'
doi=collections.Counter(); out=[]
for i in items:
    k,ly=luat(i)
    if k!=i['khoa']: doi[(i['loai'],i['khoa'],k,ly)]+=1; i['khoa']=k
    out.append(i)
with open(os.path.join(D,'item.csv'),'w',newline='',encoding='utf-8') as f:
    w=csv.DictWriter(f,fieldnames=list(items[0].keys()),lineterminator='\n'); w.writeheader(); w.writerows(out)
for k,v in sorted(doi.items()): print(v,k)
print('tổng đổi',sum(doi.values()))
# --- đồng bộ câu q8 của thẻ tồn tại với cờ khóa mới
TXT={'KHONG':'giao dịch được','KHI_NHAN':'khóa khi nhận (không giao dịch)','KHI_DUNG':'giao dịch được khi chưa dùng; khóa khi dùng/mặc'}
tt=rd('ton_tai.csv'); km={i['item_id']:i['khoa'] for i in out}; n=0
for r in tt:
    if r['ma'] in km:
        parts=r['q8_vong_doi'].split('; ')
        parts=[p for p in parts if not (p.startswith('giao dịch được') or p.startswith('khóa khi') or p.startswith('không giao dịch'))]
        moi='; '.join(parts[:1]+[TXT[km[r['ma']]]]+parts[1:])
        if moi!=r['q8_vong_doi']: r['q8_vong_doi']=moi; n+=1
with open(os.path.join(D,'ton_tai.csv'),'w',newline='',encoding='utf-8') as f:
    w=csv.DictWriter(f,fieldnames=list(tt[0].keys()),lineterminator='\n'); w.writeheader(); w.writerows(tt)
print('thẻ tồn tại sửa q8:',n)
