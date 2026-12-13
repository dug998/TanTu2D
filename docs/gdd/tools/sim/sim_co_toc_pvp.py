# v11.1 Q92: mô phỏng PvP 1v1 cùng cảnh (Vấn Đỉnh L63) – bộ Cổ tộc/Tiên + bộc phát + Nghịch Tu/Hồng Lôi
# Công thức theo file 01 §2 (trúng, thủ K=300+50L, bạo). Mỗi giây 1 đòn hệ số 150%.
import random, json, sys
L=63; K=300+50*L
BASE=dict(hp=20000, atk=1500, df=2000, crit=0.15, eva=0, dr=0.0, ls=0.0, dmgup=0.0, cdr=0.0)
def mk(**kw):
    p=dict(BASE); p.update(kw); return p
BUILDS={
 'Thường':mk(),
 'Cổ Thần sao3':mk(hp=22000, df=2200),
 'Cổ Ma sao3':mk(atk=1650, ls=0.03),
 'Cổ Yêu sao3':mk(eva=0.06),
 'Tiên sao3':mk(cdr=0.05),
}
BOPHAT={  # (giây, thay đổi)
 'Cổ Thần sao3':(10, dict(hp_mul=1.15)),
 'Cổ Ma sao3':(10, dict(atk_mul=1.15, ls_add=0.06, burn=0.01)),
 'Cổ Yêu sao3':(8, dict(eva_add=0.15, df_mul=0.8, decoy=0.5)),
 'Tiên sao3':(8, dict(dmg_mul=1.10)),
}
def duel(a, b, na, nb, bp_a, bp_b, nt_a=False, hl_a=False, rng=random):
    A=dict(a); B=dict(b); A['cur']=A['hp']; B['cur']=B['hp']
    for P,name,bp in ((A,na,bp_a),(B,nb,bp_b)):
        P['bp']=BOPHAT.get(name) if bp else None
        if P['bp'] and 'hp_mul' in P['bp'][1]:
            add=P['hp']*(P['bp'][1]['hp_mul']-1); P['hp']+=add; P['cur']+=add
    def hit(X,Y,t,nt,hl):
        e=X['bp'][1] if X['bp'] and t<X['bp'][0] else {}
        f=Y['bp'][1] if Y['bp'] and t<Y['bp'][0] else {}
        if e.get('burn'): X['cur']-=X['cur']*e['burn']
        eva=Y['eva']+f.get('eva_add',0)
        if f.get('decoy') and t<2: eva=max(eva,f['decoy'])  # hư ảnh hút 2 đòn đầu ~50%
        if rng.random()>0.9-eva: return
        atk=X['atk']*e.get('atk_mul',1)
        coef=1.5*(1+X['cdr'])*e.get('dmg_mul',1)
        if hl and t==0: coef=3.0   # Hồng Lôi: 1 đòn 300% (trần Q39)
        dfv=Y['df']*f.get('df_mul',1); red=dfv/(dfv+K)
        d=atk*coef*(1-red)*(1.08 if nt else 1)*(1.5 if rng.random()<X['crit'] else 1)
        Y['cur']-=d; X['cur']=min(X['hp'],X['cur']+d*(X['ls']+e.get('ls_add',0)))
    for t in range(600):
        if rng.random()<0.5: order=((A,B,nt_a,hl_a),(B,A,False,False))
        else: order=((B,A,False,False),(A,B,nt_a,hl_a))
        for X,Y,nt,hl in order:
            hit(X,Y,t,nt,hl)
            if Y['cur']<=0: return X is A
        if A['cur']<=0: return False
    return A['cur']/A['hp']>B['cur']/B['hp']
def wr(na,bp=True,nt=False,hl=False,n=4000,seed=7):
    rng=random.Random(seed); w=0
    for i in range(n): w+=duel(BUILDS[na],BUILDS['Thường'],na,'Thường',bp,False,nt,hl,rng)
    return round(w/n*100,1)
out={}
for na in BUILDS:
    out[na]={'thụ động':wr(na,bp=False),'có bộc phát':wr(na),'+ Nghịch Tu + Hồng Lôi':wr(na,nt=True,hl=True)}
# ngưỡng tham chiếu: thắng của người hơn 20% chỉ số (atk & hp ×1.2) – coi là trần Q39
BUILDS['Mốc 20%']=mk(atk=1800,hp=24000)
out['Mốc tham chiếu: hơn 20% Công+HP']={'thụ động':wr('Mốc 20%',bp=False)}
json.dump(out,open(sys.argv[1] if len(sys.argv)>1 else 'ket_qua_co_toc_pvp.json','w'),ensure_ascii=False,indent=1)
for k,v in out.items(): print(k,v)
