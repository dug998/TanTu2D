import json, statistics as st, sim_v11_xa_hoi as S
base=dict(S.GIA_DINH)
def tb(x): x=[v for v in x if v is not None]; return round(st.mean(x),1) if x else None
def chay(ten,N=300,seeds=(1,2,3),**ch):
    S.GIA_DINH.clear(); S.GIA_DINH.update(base); S.GIA_DINH.update(ch)
    rs=[S.chay(N,60,ch.pop('cap',15) if 'cap' in ch else 15,ch.get('_bot',0.05),s) for s in seeds]
    g=lambda k: tb([r['gia'].get(k,[None,None,None])[2] for r in rs])
    o=dict(HT_CHUAN=(tb([r['dat_canh_gioi']['CHUAN']['Hóa Thần'][0] for r in rs]),tb([100*r['dat_canh_gioi']['CHUAN']['Hóa Thần'][1] for r in rs])),
       HT_BAN_NA=tb([100*r['dat_canh_gioi']['BAN']['Nguyên Anh'][1] for r in rs]),
       VD_NL=(tb([r['dat_canh_gioi']['NAP_LON']['Vấn Đỉnh'][0] for r in rs]),tb([100*r['dat_canh_gioi']['NAP_LON']['Vấn Đỉnh'][1] for r in rs])),
       lenh=g('LENH'),dan5=g('DAN_5'),cucpham=g('CUCPHAM_5'),danthu=g('DANTHU_5'),thuhon=g('THUHON_5'),khoang=g('KHOANG_5'),
       top1=tb([r['lt_top1'] for r in rs]),bot_th=tb([r['bot_chiem_cung'].get('THUHON_5',0) for r in rs]),
       f2p_ban=tb([r['f2p_ban_duoc_moi_ngay'] for r in rs]),ket=tb([sum(r['dang_ket_dot_pha'].values()) for r in rs]),
       D30=[tb([r['giu_chan'][k]['D30'] for r in rs]) for k in ('BAN','CHUAN','CAY')])
    if rs[0].get('v2'): o.update(lt_ton_chuan=tb([r['v2']['lt_ton_trung_vi'] for r in rs]),thu_doi=tb([r['v2']['thu_doi_ti_le'] for r in rs]),cothan=tb([r['v2']['cothan_luot'] for r in rs]))
    print(ten,N,o); return o
out={}
#out['ban1']=chay('ban1')
#for tk in (0.80,0.85,0.90): out[f'v2_tk{tk}']=chay(f'v2_tk{tk}',v2=True,tran_gio_bua=2,tieu_kiem=tk)
pass
B=dict(v2=True,tran_gio_bua=2,tieu_kiem=0.85)
import sim_v11_xa_hoi as S2
def chay_bot(ten,bot,**ch):
    S.GIA_DINH.clear(); S.GIA_DINH.update(base); S.GIA_DINH.update(B); S.GIA_DINH.update(ch)
    rs=[S.chay(300,60,15,bot,s) for s in (1,2,3)]
    o=dict(HT_CHUAN=tb([100*r['dat_canh_gioi']['CHUAN']['Hóa Thần'][1] for r in rs]),bot_th=tb([100*r['bot_chiem_cung'].get('THUHON_5',0) for r in rs]),
       thuhon=tb([r['gia']['THUHON_5'][2] for r in rs]),ket=tb([sum(r['dang_ket_dot_pha'].values()) for r in rs]),lenh=tb([r['gia']['LENH'][2] for r in rs]))
    print(ten,o); out[ten]=o
for bot in (0.05,0.15):
    chay_bot(f'bot{int(bot*100)}_ngu_tran15',bot)
    chay_bot(f'bot{int(bot*100)}_khon_tran15',bot,bot_khon=True)
    chay_bot(f'bot{int(bot*100)}_khon_trannhom20_8',bot,bot_khon=True,tran_nhom=(20,8))
    chay_bot(f'bot{int(bot*100)}_ngu_trannhom20_8',bot,tran_nhom=(20,8))
for N in (100,500): out[f'v2_N{N}']=chay(f'v2_N{N}',N=N,**B)
json.dump(out,open("ket_qua_ban2_quet_b.json","w"),ensure_ascii=False,indent=1)
