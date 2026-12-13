#!/usr/bin/env python3
"""Phần 4 v11: thêm VFX (Ý Cảnh 5 nhánh, Tiên Lực, độn quang, cơ chế boss truyện), art_spec (BOSS_KHUON, PET_TRUYEN),
asset_list (khuôn boss, đổi màu boss, thú truyện, icon pháp bảo, icon vật phẩm mới, VFX mới). Chạy lại an toàn: xóa dòng v11 cũ trước khi thêm."""
import csv, os, re
ROOT=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); D=os.path.join(ROOT,'data')
def rd(n): return list(csv.DictReader(open(os.path.join(D,n),encoding='utf-8')))
def wr(n,rows,cols):
    with open(os.path.join(D,n),'w',newline='',encoding='utf-8') as f:
        w=csv.DictWriter(f,fieldnames=cols,lineterminator='\n'); w.writeheader(); w.writerows(rows)
V11=('VFX_YC_','VFX_TD_','VFX_SYS_TIENLUC','VFX_DONQUANG_','VFX_BV11_','BOSS_KHUON_','BOSS_V11_','PET_STORY_','ICO_PB_','ICO_ITM_LENHBAI_LN','ICO_ITM_SUCDIA')
# ---------- VFX ----------
vf=rd('vfx_spec.csv'); cols=list(vf[0].keys()); vf=[r for r in vf if not r['vfx_id'].startswith(V11)]
def v(**k):
    r={c:'' for c in cols}; r.update(k); return r
DO='Của mình 100%; đồng đội 45%; kẻ địch PvP 100% kèm viền đỏ khi vùng nhắm vào mình'
YC=[('YC_SATLUC','Sát Lục','#7A0F1A','#1B1B24','Lưỡi sát khí đỏ thẫm viền đen, chém xuyên','Ý Cảnh'),
    ('YC_SINHTU','Sinh Tử (Hoàng Tuyền)','#F2F2EE','#8A8A8A','Vòng tro trắng xám, nửa sáng nửa tối, hút sinh lực về người','Ý Cảnh'),
    ('YC_TUENGUYET','Tuế Nguyệt','#9FB7A0','#E8DCC0','Cát thời gian xanh rêu nhạt trôi chậm; kẻ địch trong vòng chậm lại','Ý Cảnh'),
    ('TD_LOI','Lôi','#6A5ACD','#FFFFFF','Sét tím lam lõi trắng, 3–5 frame + 1 frame chớp trắng (Q51)','Thuật Đạo'),
    ('TD_HUYEN','Huyễn','#C8A2E8','#C0C0C8','Phân ảnh tím nhạt viền bạc, mờ dần','Thuật Đạo'),
    ('TD_HON','Hồn','#1B1B24','#5B3A7A','Khói đen tím có đốm xanh, vòng lặp 2–3 lớp (khác lõi đen hư không của bản nguyên)','Thuật Đạo')]
for k,t,m1,m2,mo,lo in YC:
    vf.append(v(vfx_id=f'VFX_{k}',nguon=k,loai='Y_CANH' if lo=='Ý Cảnh' else 'THUAT_DAO',hinh='TRON_QUANH_NGUOI',kich_thuoc_o='r2.5',mo_ta_vung=f'{lo} {t}: {mo}',
      canh_bao_ms='0',mau_chinh=m1,mau_phu=m2,lop='DECAL_DAT+TREN_NHAN_VAT',frame_trung='4',hit_stop_ms='40',rung_man_px='0',so_sat_thuong='CHU_THUONG',
      khung_hinh='8–10 frame 12 fps',do_ro=DO,am_thanh='',_ten=f'{lo} {t} (v11 Q82)'))
vf.append(v(vfx_id='VFX_SYS_TIENLUC',nguon='REALM_06',loai='LOP_PHU',hinh='LOP_PHU_NHAN_VAT',kich_thuoc_o='',mo_ta_vung='Mốc Anh Biến: lớp lõi trắng + viền vàng nhạt phủ lên chiêu, giữ màu hệ của phái (Q51)',
    canh_bao_ms='0',mau_chinh='#FFFFFF',mau_phu='#FFF1B8',lop='TREN_NHAN_VAT',frame_trung='—',hit_stop_ms='0',rung_man_px='0',so_sat_thuong='',khung_hinh='shader/overlay, không thêm frame',do_ro=DO,am_thanh='',_ten='Tiên Lực (v11)'))
mau={p:[r for r in rd('vfx_spec.csv') if r['vfx_id']==f'VFX_SKL_{p}_A01'][0]['mau_chinh'] for p in ['KIM','MOC','THUY','HOA','THO']}
for p,m in mau.items():
    vf.append(v(vfx_id=f'VFX_DONQUANG_{p}',nguon=f'DONQUANG_{p}',loai='DI_CHUYEN',hinh='VET_SAU_NGUOI',kich_thuoc_o='1.0x3.0',mo_ta_vung='Độn quang: người hóa vệt sáng màu phái, kéo đuôi 3 ô (Q76)',
      canh_bao_ms='0',mau_chinh=m,mau_phu='#FFFFFF',lop='TREN_NHAN_VAT',frame_trung='—',hit_stop_ms='0',rung_man_px='0',so_sat_thuong='',khung_hinh='4 frame lặp 12 fps',do_ro=DO,am_thanh='',_ten=f'Độn quang {p} (v11)'))
BV=[('B205','TRON_TAI_DIEM','r2.0',1500,'Núi lửa phun theo nhịp: 3 vòng đỏ tại điểm ngẫu nhiên','Hỏa Thú lão tổ'),
    ('B206','TRON_TAI_DIEM','r1.0',2000,'Mắt trận Tỏa Quốc: vòng phá trận, đứng trong 3 giây để phá','Mắt trận Tỏa Quốc'),
    ('B501','TOAN_MAP','MAP',1500,'Huyết hải dâng: mặt đất đỏ dần, đứng yên quá 3 giây mất máu','Yêu Thần Huyết Hải'),
    ('B502','TRON_QUANH_NGUOI','r3.0',1500,'Mê hoặc: vòng tím, trúng thì đảo phím 5 giây','Lục Dục Ma Quân'),
    ('B503','TOAN_MAP','MAP',1000,'Thần thức tử hải: tắt bản đồ nhỏ, sương tím; vệt thần thức chỉ đường','Thần Thức Tử Hải'),
    ('B506','TRON_QUANH_NGUOI','r6.0',3000,'Phong ấn: cả đội giữ 4 trụ, vòng đỏ ma niệm quét theo chiều kim đồng hồ','Ma niệm Thác Sâm'),
    ('B601','HINH_CHU_NHAT','2.0x10.0',1500,'Cột sáng trời giáng theo hàng; kéo hồn người chơi đứng sai chỗ','Thiên Đạo Sứ Giả'),
    ('B606','DAN_DON','1',2000,'Ma Đồng chiếm thân: vòng đỏ trên 1 người, đồng đội đánh 3 lần để đẩy ra','Ma Đồng'),
    ('B702','TRON_TAI_DIEM','r1.5',1500,'Đan lô: vòng đỏ kéo người vào lò, đồng đội đánh lò để cứu','Tàn hồn Yêu Đế'),
    ('B708','HINH_CHU_NHAT','1.5x12.0',1200,'Lôi Long bay ngang: sét đánh theo hàng','Thái Cổ Lôi Long'),
    ('B711','TRON_TAI_DIEM','r2.5',1200,'Biển sét đánh định kỳ; đứng trong lôi trì có buff nhưng quá 6 giây bị sét','Lôi Trì Tâm'),
    ('B713','TOAN_MAP','MAP',1000,'Sương mù: boss ẩn, chỉ thấy khi trong bán kính Thần Thức','Vụ Thú'),
    ('B717','TRON_QUANH_NGUOI','r8.0',3000,'Vọng Nguyệt: trăng đỏ thu hẹp vùng an toàn qua 3 pha; pha cuối phong ấn','Vọng Nguyệt')]
for b,h,kt,cb,mo,ten in BV:
    vf.append(v(vfx_id=f'VFX_BV11_{b}',nguon=f'BOSS_{b}',loai='CHIEU_BOSS',hinh=h,kich_thuoc_o=kt,mo_ta_vung=mo,canh_bao_ms=str(cb),mau_chinh='#FF3B3B',mau_phu='#FFFFFF',
      lop='DECAL_DAT+TREN_NHAN_VAT',frame_trung='Hết thời gian cảnh báo',hit_stop_ms='60',rung_man_px='6',so_sat_thuong='CHU_DO_NGUOI_CHOI_MAT',khung_hinh='6–8 frame 12 fps',
      do_ro='Cảnh báo đỏ trong suốt 35% tô dần theo canh_bao_ms (luật boss cũ)',am_thanh='',_ten=f'{ten} – cơ chế riêng (v11 Q64)'))
wr('vfx_spec.csv',vf,cols)
# ---------- art_spec ----------
ar=rd('art_spec.csv'); ac=list(ar[0].keys()); ar=[r for r in ar if r['art_id'] not in ('BOSS_KHUON','PET_TRUYEN')]
ar.append(dict(art_id='BOSS_KHUON',ten='Khuôn boss truyện (v11, 11 khuôn) + đổi màu/phụ kiện theo từng boss',kich_thuoc='THUONG 192; LON 256',huong='1 hướng',
  khung_hinh='Khuôn ghép xương (Q105): tờ bộ phận + bộ xương boss (idle, run, 3 chiêu, cast, hurt, die, phase). Biến thể từng boss: chỉ đổi màu + 1–2 phụ kiện',
  bang_mau='Palette master; màu nhận diện theo hệ boss; cấm #FF3B3B (dành cảnh báo)',vien='Viền 2 px cho khuôn LON',goc_nhin='Nhìn ngang 3/4',neo='Chân giữa đáy',
  dat_ten_file='BOSS_KHUON_<NHOM>_<CO>_<anim>.png; biến thể BOSS_V11_<Bxxx>_recolor.png + phụ kiện lớp riêng',mau_chuan='REF_BOSS (BOSS_001 khi duyệt)',
  pixellab='Create Character khung lớn → Animate; biến thể: recolor + vẽ lớp phụ kiện',dung='Cùng khuôn nhìn ra là cùng loài/loại; biến thể đọc được tên boss qua màu + phụ kiện trong 1 giây',
  sai='Vẽ lại từ đầu cho từng boss; biến thể khác dáng khuôn',kiem='Đặt 3 biến thể cùng khuôn cạnh nhau: khác màu + phụ kiện, cùng dáng'))
ar.append(dict(art_id='PET_TRUYEN',ten='Thú theo truyện (v11): linh thú 64, tọa kỵ 128×96, chiến xa 160×96',kich_thuoc='64 / 128×96 / 160×96',huong='1 hướng',
  khung_hinh='Ghép xương (Q105): tờ bộ phận theo khuôn 4 chân / bay; linh thú idle, run, attack; tọa kỵ idle, run; tiến hóa: 3 dạng (đổi phụ kiện + màu)',bang_mau='Palette master; màu theo hệ thú (Lôi tím lam, Hỏa cam, Hồn tím đen, Sương xám)',
  vien='Như CHR_BODY',goc_nhin='Nhìn ngang 3/4',neo='Tọa kỵ: điểm ngồi (64, 40)',dat_ten_file='PET_STORY_<MÃ>_<anim>.png',mau_chuan='REF_MOUNT / REF_PET',
  pixellab='Create Character (quadruped) → Animate',dung='Đúng tỉ lệ với nhân vật 64 px; hệ đọc được từ màu',sai='Thú truyện giống hệt thú chung cũ',kiem='Ghép với REF_CHR'))
wr('art_spec.csv',ar,ac)
# ---------- asset_list ----------
al=rd('asset_list.csv'); lc=list(al[0].keys()); al=[r for r in al if not r['asset_id'].startswith(V11) and r['tham_chieu']!='V11_BU_TSP09']
def a(i,n,k,f,m,p): al.append(dict(asset_id=i,nhom=n,kich_thuoc=k,frame=f,mo_ta=m,prompt_pixellab=p,tham_chieu='',trang_thai='CHUA'))
SUF=', 1px dark outline, soft shading, limited palette, side view facing right, transparent background, no text'
boss=rd('boss_v11.csv'); khuon=sorted({b['khuon'] for b in boss})
for k in khuon:
    ds=[b['_ten_goc'] for b in boss if b['khuon']==k]; lon=k.endswith('LON')
    a(k.replace('KHUON_','BOSS_KHUON_'),'Boss (khuôn v11)',f"{'256×256' if lon else '192×192'}, 1 hướng",'idle4,run6,attack6×3,cast6,hurt2,die8,phase6',
      f"Khuôn {k} cho {len(ds)} boss: "+'; '.join(ds[:6])+('…' if len(ds)>6 else ''),f"pixel art boss template, {'256x256' if lon else '192x192'} canvas, xianxia {k.split('_')[1].lower()}"+SUF)
for b in boss:
    a('BOSS_V11_'+b['boss_id'][5:],'Boss (biến thể đổi màu v11)','theo khuôn','0 (đổi màu + 1–2 phụ kiện)',f"{b['_ten_goc']} – {b['khuon']}","recolor + accessory layer on "+b['khuon'])
for p in rd('pet_story.csv'):
    k={'TOA_KY':('128×96','idle4,run6'),'TOA_KY_BAY':('128×96','idle4,run6'),'CHIEN_XA':('160×96','idle4,run6,attack4'),'KHI_LINH':('48×48','idle4,talk4'),'LINH_THU':('64×64','idle4,run6,attack4')}[p['loai']]
    a('PET_STORY_'+p['pet_id'][4:],'Thú truyện (v11)',k[0]+', 1 hướng, 3 dạng tiến hóa (đổi màu)',k[1],f"{p['_ten_goc']} – hệ {p['he']}",f"pixel art {p['loai'].lower()}, {k[0].replace('×','x')} canvas, {p['_ten_goc']} xianxia beast"+SUF)
for x in rd('phap_bao.csv'):
    a('ICO_'+x['pb_id'],'Icon pháp bảo (v11)','32×32','1',f"{x['_ten_goc']} – {x['bac_id']}",f"pixel art item icon, 32x32, {x['_ten_goc']} (xianxia magic treasure), centered"+SUF)
a('ICO_ITM_LENHBAI_LN','Icon vật phẩm','32×32','1','Lệnh bài Linh Ngọc',"pixel art item icon, 32x32, jade token, centered"+SUF)
a('ICO_ITM_SUCDIA','Icon vật phẩm','32×32','1','Lệnh Súc Địa (dùng chung 7/30 ngày, khác viền)',"pixel art item icon, 32x32, bronze travel token with motion streak, centered"+SUF)
for r in vf:
    if r['vfx_id'].startswith(('VFX_YC_','VFX_TD_','VFX_DONQUANG_','VFX_BV11_')):
        a(r['vfx_id'],'VFX v11','64–256',r['khung_hinh'].split(' ')[0],r['_ten'],f"pixel art spell effect sprite sheet, {r['mau_chinh']}"+SUF)
# bù TSP_09: mã ảnh dữ liệu dùng mà asset_list chưa có (âm thanh hoãn theo Q04, không bù SFX)
import glob
have={r['asset_id'] for r in al}|{r['vfx_id'] for r in vf}
ten_icon={}
for i in rd('item.csv'): ten_icon[i['icon']]=i['ten']
skip={'asset_list','ton_tai','bo_di_mat_gi','art_spec','art_ref'}; thieu=set()
for pth in glob.glob(os.path.join(D,'*.csv')):
    if os.path.basename(pth)[:-4] in skip: continue
    for row in csv.DictReader(open(pth,encoding='utf-8')):
        for k,c in row.items():
            if not k or k.startswith('_') or not c: continue
            for tk in re.findall(r'\b((?:ICO|VFX|CHR|MNT|AURA|LUNG|MASK|TOC)_[A-Z0-9_]*[A-Z0-9])\b',c):
                if tk not in have: thieu.add(tk)
KT={'ICO':('Icon (bù v11)','32×32','1'),'LUNG':('Thời trang lớp (bù v11)','96×96 theo khung CHR_BODY','idle4,run6,attack4,cast6'),
    'MASK':('Thời trang lớp (bù v11)','96×96 theo khung CHR_BODY','idle4,run6,attack4,cast6'),'TOC':('Thời trang lớp (bù v11)','96×96 theo khung CHR_BODY','idle4,run6,attack4,cast6'),
    'MNT':('Tọa kỵ (bù v11)','128×96','idle4,run6'),'AURA':('Hào quang (bù v11)','96×96','loop8'),'CHR':('Nhân vật (bù v11)','96×96','idle4,run6'),'VFX':('VFX (bù v11)','64–192','6')}
for tk in sorted(thieu):
    n,k,f=KT[tk.split('_')[0]]; mo=ten_icon.get(tk,tk)
    al.append(dict(asset_id=tk,nhom=n,kich_thuoc=k,frame=f,mo_ta=mo,prompt_pixellab=f"pixel art {n.split(' ')[0].lower()}, {k.split(' ')[0].replace('×','x')} canvas, {mo} (xianxia)"+SUF,tham_chieu='V11_BU_TSP09',trang_thai='CHUA'))
print('bù TSP_09:',len(thieu))
# Q105: nhân vật, quái, boss, tọa kỵ, thú, thời trang lớp ghép xương – không vẽ frame
XUONG = {'Boss (khuôn v11)', 'Tọa kỵ (bù v11)', 'Thú truyện (v11)', 'Thời trang lớp (bù v11)', 'Linh thú VIP', 'Tọa kỵ', 'Quái', 'Boss', 'NPC', 'Nhân vật (bù v11)'}
for r in al:
    if r['nhom'] in XUONG and not r['frame'].startswith('to_bo_phan'):
        r['frame'] = 'to_bo_phan (khuôn thân theo loài / KHUON_NV với thời trang; hoạt ảnh do bộ xương – nhan_vat_ghep_xuong.md §5)'
wr('asset_list.csv',al,lc)
# ước frame mới
def fr(s):
    n=0
    for part in s.split(','):
        m=re.findall(r'(\d+)(?:×(\d+))?',part)
        for x,y in m[-1:]: n+=int(x)*(int(y) if y else 1)
    return n
moi=[r for r in al if r['asset_id'].startswith(V11)]
tong=sum(fr(r['frame']) for r in moi if not r['frame'].startswith('0'))
print('vfx_spec',len(vf),'art_spec',len(ar),'asset_list',len(al),'· asset v11',len(moi),'· frame v11 ước',tong)
