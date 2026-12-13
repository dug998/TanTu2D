#!/usr/bin/env python3
"""Mô phỏng xã hội – kinh tế Tán Tu (v11 sơ bộ).

Mô phỏng N người chơi (100–500) trong D ngày: tu luyện, tổ đội, PK vùng tự do,
nguyên liệu chéo (đan đột phá), nghề luyện đan / luyện khí, chợ người chơi,
bùa x2/x3, map VIP, lệnh bài Linh Ngọc, trần đồ không khóa, bot, người vào sau,
bỏ game. Số liệu nền lấy từ GDD v10.1 (file 00 §5.6, 02, 05 §2, 48) và sổ quyết
định Q14, Q32, Q38, Q43, Q53–Q57. Các hệ số không có trong GDD là GIẢ ĐỊNH, ghi ở
GIA_DINH và in ra báo cáo. Kết quả dùng để so sánh tương đối giữa các kịch bản.
"""
import random, statistics, json, sys, argparse, math
from collections import defaultdict, Counter

# ---------------- số liệu GDD ----------------
TONG_TU_VI = [0, 64_820, 453_700, 2_267_000, 9_074_000, 32_390_000, 121_530_000, 388_800_000]  # file 02
TU_VI_GQD  = [0, 2_000, 6_000, 15_000, 40_000, 100_000, 250_000, 600_000]                        # file 02
LT_GQD     = [0, 300, 800, 2_000, 5_000, 12_000, 30_000, 70_000]                                  # file 05 §2
LT_THUONG  = [0, .40, .40, .45, .45, .50, .50, .50]                                               # phần không khóa
TEN_CG     = ["Phàm", "Ngưng Khí", "Trúc Cơ", "Kết Đan", "Nguyên Anh", "Hóa Thần", "Anh Biến", "Vấn Đỉnh"]

GIA_DINH = {
    "he_so_nhiem_vu": 1.19,        # khớp ngày đạt cảnh giới ở file 48 (người chơi chuẩn) khi không có ma sát chợ
    "ti_le_kiep": 0.85,            # thành công độ kiếp mỗi lần thử; trượt thì thử lại ngày sau
    "hoa_pham_ngay": 7,            # Q32: chuỗi Hóa Phàm nhiều ngày, bắt đầu khi ≥70% tu vi Nguyên Anh
    "dan_can_thao": 3, "dan_can_yeu_dan": 2, "ti_le_luyen_dan": 0.70,
    "pb_can": {"KHOANG": 4, "THU_HON": 2, "HOA_CHUNG": 1}, "ti_le_luyen_khi": 0.75,
    "thao_moi_gio_pk": 1.0,        # linh thảo/giờ ở vùng PK tự do
    "mat_khi_bi_giet": 0.30,       # phần thảo mất khi bị giết (thành đồ khóa của kẻ giết, Q38)
    "to_doi_ti_le": [0.55, 0.25, 0.10, 0.02],  # gốc, +Mộc, +Thổ, +mỗi người
    "boss_top": 10,
    "vip_gio_moi_ve": 1, "vip_thu_hon_moi_gio": 3, "vip_tn_moi_gio": 2,
    "ve_mien_phi_moi_ngay": 1/3,   # Q14: lối miễn phí chậm hơn (cống hiến)
    "thue_cho": 0.05, "thue_lenh_bai": 0.10, "ln_moi_lenh_bai": 100,
    "nguoi_moi_moi_ngay": 0.01,
    # ---- bản 2 (12/12 Phần 5a) – bật bằng v2=True
    "v2": False, "tieu_kiem": 0.90, "cucpham_moi_gio_chu_dong": 0.05, "cothan_luot_tuan": 2, "cothan_tu_vi_ngay": 0.30,
    "linh_trung_ti_le": 0.30, "linh_trung_an": {"KHOANG_5": 3, "THUHON_5": 1}, "thu_an_bonus": 0.02, "tran_nhom": None, "bot_khon": False,    # % N vào thêm mỗi ngày (kiểm tra bắt kịp)
    "bat_kip": 0.30,               # Q43: +30% tu vi khi thấp hơn trung vị server ≥1 cảnh giới
    "roi_game_goc": {"PHU": .0, "BAN": .025, "CHUAN": .015, "CAY": .010, "NAP_NHO": .008, "NAP_LON": .005, "BOT": .0},
    "roi_game_ket_dot_pha_3_ngay": .020, "roi_game_tut_2_canh": .015, "roi_game_bi_giet": .007,
    "roi_game_ban_duoc_hang": -.003,
}
KIEU = {  # giờ chơi chủ động, treo, bế quan; tỉ lệ dân số
    "BAN":     dict(a=1, t=4,  b=8, ty=.35, vang=.5),
    "CHUAN":   dict(a=3, t=9,  b=8, ty=.35, vang=.8),
    "CAY":     dict(a=6, t=14, b=4, ty=.15, vang=.95),
    "NAP_NHO": dict(a=3, t=9,  b=8, ty=.10, vang=.8),
    "NAP_LON": dict(a=6, t=14, b=4, ty=.05, vang=.95),
}
PHU = dict(a=0.5, t=16, b=4, ty=0, vang=.8)   # tài khoản phụ: treo là chính, ra đội khi chủ ra
PHAI = ["KIM", "MOC", "THUY", "HOA", "THO"]

class NguoiChoi:
    __slots__ = ("id","kieu","phai","nghe","pk","r","tv","lt","lt_khoa","ln","kho","kho_khoa","ngay_vao",
                 "hoa_pham","con","ket","ngay_dat","pb","vip_ve","bi_giet_hom_nay","ban_duoc","cap_hom_nay","tich_luy","ngay_roi","chu","cap_quy","linh_trung")
    def __init__(s, i, kieu, ngay):
        s.id=i; s.kieu=kieu; s.phai=random.choice(PHAI)
        s.nghe = None if kieu=="BOT" else random.choices([None,"LUYEN_DAN","LUYEN_KHI"],[.65,.20,.15])[0]
        s.pk = (kieu!="BOT") and random.random() < .10
        s.r=1; s.tv=0.0; s.lt=0.0; s.lt_khoa=0.0; s.ln=0
        s.kho=Counter(); s.kho_khoa=Counter(); s.ngay_vao=ngay; s.hoa_pham=0; s.con=True; s.ket=0
        s.ngay_dat={1:ngay}; s.pb=0; s.vip_ve=0.0; s.bi_giet_hom_nay=False; s.ban_duoc=False; s.cap_hom_nay=0; s.tich_luy=0.0; s.ngay_roi=None; s.chu=None; s.cap_quy=0; s.linh_trung=random.random()<GIA_DINH["linh_trung_ti_le"]

def gio(p):
    if p.kieu=="BOT": return 0, 20, 0
    k=PHU if p.kieu=="PHU" else KIEU[p.kieu]; return k["a"], k["t"], k["b"]

def he_so_bua(p, a, t):
    """Q14: bùa chỉ từ Nguyên Anh; nhân phần tu vi từ chơi chủ động + treo."""
    base = a*1.0 + t*0.6
    if p.r < 4: return base
    if p.kieu=="NAP_NHO":
        x3=min(1,a); x2=min(2,a-x3); return x3*3 + x2*2 + (a-x3-x2) + t*0.6
    if p.kieu=="NAP_LON":
        tran=GIA_DINH.get("tran_gio_bua")   # None = không giới hạn giờ bùa/ngày
        if tran is None: return a*3 + t*0.6*3
        x3=min(tran,a); x2=min(2*tran,a-x3); con=a-x3-x2
        return x3*3+x2*2+con + t*0.6
    return base

def chay(N=300, ngay=60, cap=15, bot=0.05, seed=1, ghi=False, da_acc=0.0, so_phu=2, kho_chung=True):
    random.seed(seed)
    G=GIA_DINH
    ps=[]; nid=0
    for kieu,v in KIEU.items():
        for _ in range(round(N*v["ty"])): ps.append(NguoiChoi(nid,kieu,0)); nid+=1
    for _ in range(round(N*bot)): ps.append(NguoiChoi(nid,"BOT",0)); nid+=1
    # người chơi đa tài khoản: chủ là CHUAN/CAY, thêm so_phu tài khoản phụ cùng SĐT, khác phái
    chu_ds=[p for p in ps if p.kieu in ("CHUAN","CAY")]
    random.shuffle(chu_ds); chu_ds=chu_ds[:round(N*da_acc)]
    for c in chu_ds:
        c.chu=c.id
        cac_phai=[x for x in PHAI if x!=c.phai]; random.shuffle(cac_phai)
        for j in range(so_phu):
            a=NguoiChoi(nid,"PHU",0); a.chu=c.id; a.phai=cac_phai[j]; a.pk=False; ps.append(a); nid+=1
    chinh={c.id:c for c in chu_ds}
    gia=defaultdict(float)
    def gia_goc(m):
        loai,t = m.rsplit("_",1) if m[-1].isdigit() else (m,"5")
        t=int(t); base=LT_GQD[min(t,7)]
        return {"THAO":.6,"YEU":1.2,"DAN":6.0,"KHOANG":.15,"THUHON":.8,"HOA":2.0,"PB":12.0,"TNVIP":.5,"LENH":0,"CUCPHAM":3.0,"DANTHU":0.4}.get(loai,1)*base
    for m in [f"{x}_{t}" for x in ("THAO","YEU","DAN") for t in range(2,8)]+["KHOANG_5","THUHON_5","HOA_5","PB_5","TNVIP_5","CUCPHAM_5","DANTHU_5"]:
        gia[m]=gia_goc(m)
    gia["LENH"]=40_000.0   # LT cho 1 lệnh bài 100 LN (giá mở, chợ tự tìm)
    lich_gia=defaultdict(list); lich_kl=defaultdict(list)
    server_first={}; nhat_ky=[]
    roi=Counter(); ton=Counter()
    to_doi_ngay=[]; ban_boi_bot=Counter(); ban_boi_da=Counter(); ban_tong=Counter(); tieu_tong=[0.0]; cothan_luot=[0]; an_thieu=[0,0]; thu_f2p=[]
    for d in range(ngay):
        song=[p for p in ps if p.con]
        # người vào sau
        for _ in range(int(N*G["nguoi_moi_moi_ngay"] + random.random())):
            kieu=random.choices(list(KIEU),[v["ty"] for v in KIEU.values()])[0]
            ps.append(NguoiChoi(nid,kieu,d)); nid+=1
        song=[p for p in ps if p.con]
        r_tv=statistics.median([p.r for p in song if p.kieu not in ("BOT","PHU")])
        for p in song:
            p.bi_giet_hom_nay=False; p.ban_duoc=False; p.cap_hom_nay=0; p.cap_quy=0
            if p.kieu=="NAP_NHO" and d%7==0: p.ln+=300
            if p.kieu=="NAP_LON" and d%7==0: p.ln+=3000
        def nhan(p, m, sl, khoa=False):
            """Trần đồ không khóa/ngày (Q56): vượt trần thì vào kho khóa. Dưới Trúc Cơ: khóa."""
            if sl<=0: return
            if khoa or p.r<2: p.kho_khoa[m]+=sl; return
            tn=G.get("tran_nhom")
            if tn:   # trần theo nhóm hàng: thô rẻ (khoáng) riêng, hàng quý riêng
                if m.startswith("KHOANG"): con=tn[0]-p.cap_hom_nay
                else: con=tn[1]-p.cap_quy
                mo=max(0,min(sl,con)); p.kho[m]+=mo; p.kho_khoa[m]+=sl-mo
                if m.startswith("KHOANG"): p.cap_hom_nay+=mo
                else: p.cap_quy+=mo
                return
            con = (cap - p.cap_hom_nay) if cap else sl
            mo=max(0,min(sl,con)); p.kho[m]+=mo; p.kho_khoa[m]+=sl-mo; p.cap_hom_nay+=mo
        # ---- tu luyện + thu nhập + thu thập
        o_pk=defaultdict(list)
        for p in song:
            a,t,b=gio(p)
            gqd = he_so_bua(p,a,t) + b*0.3
            hs = G["he_so_nhiem_vu"] * (1+G["bat_kip"] if p.r <= r_tv-1 and p.kieu not in ("BOT","PHU") else 1)
            p.tv += gqd*TU_VI_GQD[p.r]*hs
            lt = (a+t*0.6+b*0.3)*LT_GQD[p.r]
            p.lt += lt*LT_THUONG[p.r]*(0 if p.r<2 else 1); p.lt_khoa += lt*(1-LT_THUONG[p.r])
            if G["v2"] and p.kieu not in ("BOT",):
                # chỗ tiêu NPC (cường hóa, sửa, phí nghề, tinh luyện, trùng luyện) – file 41: tiêu/kiếm ~0,85–0,97
                can=G["tieu_kiem"]*lt; dung_khoa=min(p.lt_khoa,can); p.lt_khoa-=dung_khoa
                tu_thuong=min(p.lt,max(0,can-dung_khoa)); p.lt-=tu_thuong; tieu_tong[0]+=dung_khoa+tu_thuong
                if p.r>=5: nhan(p,"CUCPHAM_5", int(a*G["cucpham_moi_gio_chu_dong"]+random.random()))
            tier=min(p.r+1,7)
            # khoáng an toàn khi treo
            nhan(p,"KHOANG_5", int(t*0.5))
            # vùng PK tự do: người PK + người thiếu thảo
            thieu = p.kho[f"THAO_{tier}"]+p.kho_khoa[f"THAO_{tier}"] < G["dan_can_thao"]
            if p.kieu!="BOT" and p.r>=2 and (p.pk or (thieu and random.random()<.35)):
                gio_pk = a*(.5 if p.pk else .4)
                o_pk[tier].append((p,gio_pk))
            # thú hồn: quái tinh anh (chủ động) + map VIP từ Hóa Thần
            nhan(p,"THUHON_5", int(a*0.3 + random.random()))
            if p.r>=5:
                p.vip_ve += G["ve_mien_phi_moi_ngay"]
                if p.kieu=="NAP_NHO": p.vip_ve+=1
                if p.kieu=="NAP_LON": p.vip_ve+=4
                if p.kieu=="BOT": p.vip_ve+=0
                v=int(p.vip_ve); p.vip_ve-=v
                nhan(p,"THUHON_5", v*G["vip_thu_hon_moi_gio"]); nhan(p,"TNVIP_5", v*G["vip_tn_moi_gio"])
            if p.kieu=="BOT":
                if G.get("bot_khon"): nhan(p,"THUHON_5", 12)
                else: nhan(p,"KHOANG_5", 20); nhan(p,"THUHON_5", 6)
            # hỏa chủng: shop LN (người nạp) – giao dịch được
            if p.ln>=50 and p.kieu in ("NAP_NHO","NAP_LON"):
                k=min(p.ln//50, 3 if p.kieu=="NAP_LON" else 1); p.ln-=50*k; p.kho["HOA_5"]+=k
        # PK: người PK giết người không PK cùng tầng
        for tier,ds in o_pk.items():
            ke=[x for x in ds if x[0].pk]; nan=[x for x in ds if not x[0].pk]
            for (p,g) in ds: nhan(p,f"THAO_{tier}", int(g*G["thao_moi_gio_pk"]+random.random()))
            for (k,_) in ke:
                for _ in range(2):
                    if not nan: break
                    (v,_g)=random.choice(nan)
                    if random.random()< .5:
                        m=f"THAO_{tier}"; mat=int((v.kho[m])*G["mat_khi_bi_giet"])
                        v.kho[m]-=mat; k.kho_khoa[m]+=mat; v.bi_giet_hom_nay=True
        # ---- tổ đội phó bản (khung giờ vàng)
        theo_tang=defaultdict(list)
        for p in song:
            if p.kieu=="BOT" or p.r<2: continue
            if random.random()< (PHU if p.kieu=="PHU" else KIEU[p.kieu])["vang"]: theo_tang[min(p.r+1,7)].append(p)
        so_doi=0; co_moc=0; thanh=0; trong_doi=0
        for tier,ds in theo_tang.items():
            random.shuffle(ds)
            for i in range(0,len(ds),5):
                doi=ds[i:i+5]
                if len(doi)<3: continue
                so_doi+=1; trong_doi+=len(doi)
                moc=any(x.phai=="MOC" for x in doi); tho=any(x.phai=="THO" for x in doi); co_moc+=moc
                tl=G["to_doi_ti_le"]; ok=random.random()< tl[0]+tl[1]*moc+tl[2]*tho+tl[3]*len(doi)
                if ok:
                    thanh+=1
                    for x in doi:
                        nhan(x,f"YEU_{tier}",1); x.tv += 0.10*TU_VI_GQD[x.r]*3
        to_doi_ngay.append((so_doi, co_moc, thanh, trong_doi))
        # ---- boss thế giới mỗi tầng: top đóng góp
        for tier in range(3,8):
            ds=[p for p in song if p.kieu!="BOT" and min(p.r+1,7)==tier]
            ds.sort(key=lambda p: p.r*100+p.pb*15+gio(p)[0]*5+random.random()*20, reverse=True)
            for p in ds[:G["boss_top"]]: nhan(p,f"YEU_{tier}",1)
        # ---- nghề: luyện đan sư mua nguyên liệu sẵn có trong kho mình, luyện đan bán
        for p in song:
            if p.nghe=="LUYEN_DAN":
                for tier in range(2,8):
                    for _ in range(3):
                        th=p.kho[f"THAO_{tier}"]+p.kho_khoa[f"THAO_{tier}"]; yd=p.kho[f"YEU_{tier}"]+p.kho_khoa[f"YEU_{tier}"]
                        if th>=G["dan_can_thao"] and yd>=G["dan_can_yeu_dan"]:
                            for m,c in ((f"THAO_{tier}",G["dan_can_thao"]),(f"YEU_{tier}",G["dan_can_yeu_dan"])):
                                dung=min(p.kho_khoa[m],c); p.kho_khoa[m]-=dung; p.kho[m]-=c-dung
                            if random.random()<G["ti_le_luyen_dan"]: p.kho[f"DAN_{tier}"]+=1
            if G["v2"] and p.nghe=="LUYEN_DAN":
                for _ in range(4):
                    m="THUHON_5"   # đan thú nấu từ thú hồn (không tranh linh thảo của đan đột phá)
                    if p.kho[m]+p.kho_khoa[m]>=1:
                        if p.kho_khoa[m]>0: p.kho_khoa[m]-=1
                        else: p.kho[m]-=1
                        if random.random()<0.9: p.kho["DANTHU_5"]+=1
            if p.nghe=="LUYEN_KHI":
                for _ in range(2):
                    if all(p.kho[k+"_5"]+p.kho_khoa[k+"_5"]>=v for k,v in (("KHOANG",4),("THUHON",2),("HOA",1))):
                        for k,v in (("KHOANG",4),("THUHON",2),("HOA",1)):
                            m=k+"_5"; dung=min(p.kho_khoa[m],v); p.kho_khoa[m]-=dung; p.kho[m]-=v-dung
                        if random.random()<G["ti_le_luyen_khi"]: p.kho["PB_5"]+=1
        # ---- kho chung cùng SĐT: tài khoản phụ dồn hàng cho tài khoản chính (đồ khóa SĐT đi được nếu kho_chung)
        for p in song:
            if p.kieu=="PHU" and p.chu in chinh and chinh[p.chu].con:
                c=chinh[p.chu]
                for m,sl in list(p.kho.items()):
                    if sl>0 and not m.startswith("DAN"): c.kho[m]+=sl; p.kho[m]=0
                if kho_chung:
                    for m,sl in list(p.kho_khoa.items()):
                        if sl>0 and not m.startswith("DAN"): c.kho_khoa[m]+=sl; p.kho_khoa[m]=0
                tl=p.lt*0.8; c.lt+=tl; p.lt-=tl
        # ---- chợ: cầu (người cần đan/ nguyên liệu/ pháp bảo/ TN VIP), cung (dư thừa)
        def nhu_cau(p):
            c=Counter(); tier=min(p.r+1,7)
            if p.kieu=="BOT": return c
            if p.kieu=="PHU": return c
            if p.r<7 and p.tv>=TONG_TU_VI[p.r]*0.8:
                if p.kho[f"DAN_{tier}"]+p.kho_khoa[f"DAN_{tier}"]<1:
                    if p.nghe=="LUYEN_DAN":
                        c[f"THAO_{tier}"]+=max(0,3-p.kho[f"THAO_{tier}"]-p.kho_khoa[f"THAO_{tier}"])
                        c[f"YEU_{tier}"]+=max(0,2-p.kho[f"YEU_{tier}"]-p.kho_khoa[f"YEU_{tier}"])
                    else: c[f"DAN_{tier}"]+=1
            if p.nghe=="LUYEN_DAN":   # luyện đan sư mua nguyên liệu để luyện bán
                for t in range(2,8): c[f"THAO_{t}"]+=1; c[f"YEU_{t}"]+=1
            if p.nghe=="LUYEN_KHI": c["KHOANG_5"]+=4; c["THUHON_5"]+=2; c["HOA_5"]+=1
            if G["v2"]:
                if p.nghe=="LUYEN_DAN": c["THUHON_5"]+=4
                if p.r>=4: c["DANTHU_5"]+=max(0,1-p.kho["DANTHU_5"]-p.kho_khoa["DANTHU_5"])
                if p.linh_trung and p.r>=3:
                    for m,k in G["linh_trung_an"].items(): c[m]+=max(0,k-p.kho[m]-p.kho_khoa[m])
                if p.r>=5 and (d%7) in (0,3): c["CUCPHAM_5"]+=max(0,1-p.kho["CUCPHAM_5"]-p.kho_khoa["CUCPHAM_5"])
            if p.pb < p.r: c["PB_5"]+=1          # muốn 1 bậc pháp bảo mỗi cảnh giới
            if p.r>=5: c["TNVIP_5"]+= 4 if p.kieu.startswith("NAP") or p.kieu=="CAY" else 2   # cường hóa
            return c
        def du(p):
            c=Counter(); tier=min(p.r+1,7)
            for m,sl in p.kho.items():
                if sl<=0: continue
                giu=0
                if m==f"THAO_{tier}" and p.nghe=="LUYEN_DAN": giu=6
                elif m==f"YEU_{tier}" and p.nghe=="LUYEN_DAN": giu=4
                elif m==f"DAN_{tier}": giu=1
                elif p.nghe=="LUYEN_KHI" and m in ("KHOANG_5","THUHON_5","HOA_5"): giu={"KHOANG_5":8,"THUHON_5":4,"HOA_5":2}[m]
                elif m=="PB_5" and p.pb<p.r: giu=1
                elif m=="TNVIP_5": giu=3 if p.r>=5 else 0
                elif m=="DANTHU_5": giu=1 if p.r>=4 else 0
                elif m=="CUCPHAM_5": giu=2 if p.r>=5 else 0
                elif G["v2"] and p.linh_trung and p.r>=3 and m in G["linh_trung_an"]: giu=G["linh_trung_an"][m]+ (giu if p.nghe=="LUYEN_KHI" else 0)
                if sl>giu: c[m]=sl-giu
            return c
        # lệnh bài LN: người nạp đổi LN → lệnh bài bán lấy LT khi thiếu LT
        for p in song:
            if p.kieu in ("NAP_NHO","NAP_LON") and p.ln>=G["ln_moi_lenh_bai"] and p.lt < 3*gia[f"DAN_{min(p.r+1,7)}"]:
                k=min(p.ln//G["ln_moi_lenh_bai"], 5); p.ln-=k*G["ln_moi_lenh_bai"]; p.kho["LENH"]+=k
        cau=defaultdict(list); cung=defaultdict(list)
        for p in song:
            if p.r<2: continue          # Q56
            for m,sl in nhu_cau(p).items():
                if sl>0: cau[m].append([p,sl])
            for m,sl in du(p).items(): cung[m].append([p,sl])
        # người có LT dư mua lệnh bài (lấy LN mua thời trang/tiện ích) – cầu lệnh bài
        for p in song:
            if p.kieu in ("CAY","CHUAN") and p.r>=3 and p.lt> 5*gia["LENH"]: cau["LENH"].append([p,1])
        for m in set(cau)|set(cung):
            S=sum(x[1] for x in cung[m]); D=0
            P=gia[m]
            buy=[]
            for p,sl in cau[m]:
                kh=min(sl, int(p.lt // (P*(1+G["thue_cho"])))) if P>0 else 0
                if kh>0: buy.append([p,kh]); D+=kh
            kl=min(S,D)
            # phân bổ
            random.shuffle(buy); random.shuffle(cung[m])
            con=kl; bi=0; si=0
            while con>0 and bi<len(buy) and si<len(cung[m]):
                b=buy[bi]; s=cung[m][si]; q=min(b[1],s[1],con)
                thue = G["thue_lenh_bai"] if m=="LENH" else G["thue_cho"]
                b[0].lt -= q*P*(1+ (0 if m=="LENH" else thue)); s[0].lt += q*P*(1-(thue if m=="LENH" else 0))
                s[0].kho[m]-=q; s[0].ban_duoc=True
                if m=="LENH": b[0].ln += q*G["ln_moi_lenh_bai"]
                else: b[0].kho[m]+=q
                ban_tong[m]+=q
                if s[0].kieu=="BOT": ban_boi_bot[m]+=q
                if s[0].chu is not None: ban_boi_da[m]+=q
                b[1]-=q; s[1]-=q; con-=q
                if b[1]==0: bi+=1
                if s[1]==0: si+=1
            # điều chỉnh giá
            if S>0 or D>0:
                lech=(D-S)/max(S,D,1)
                P=P*min(1.25,max(0.80,1+0.30*lech))
                g0=gia_goc(m) if m!="LENH" else 40_000
                P=min(max(P,g0*0.2),g0*5)
            gia[m]=P; lich_gia[m].append(round(P)); lich_kl[m].append(kl)
        # ---- dùng: đột phá, pháp bảo, TN VIP
        for p in song:
            if p.kieu=="PHU":
                if p.r<3 and p.tv>=TONG_TU_VI[p.r]: p.tv-=TONG_TU_VI[p.r]; p.r+=1
                continue
            if p.kieu=="BOT":   # bot chỉ đột phá bằng đan khóa nhiệm vụ tới Kết Đan
                if p.r<3 and p.tv>=TONG_TU_VI[p.r]: p.tv-=TONG_TU_VI[p.r]; p.r+=1
                continue
            if p.pb<p.r and p.kho["PB_5"]>0: p.kho["PB_5"]-=1; p.pb+=1
            tn=p.kho["TNVIP_5"]+p.kho_khoa["TNVIP_5"]
            tn=min(tn,3)
            if tn>0: d1=min(p.kho_khoa["TNVIP_5"],tn); p.kho_khoa["TNVIP_5"]-=d1; p.kho["TNVIP_5"]-=min(p.kho["TNVIP_5"],tn-d1)
            if p.r==4 and p.tv>=0.7*TONG_TU_VI[4] and p.hoa_pham<G["hoa_pham_ngay"]: p.hoa_pham+=1
            if G["v2"]:
                def an(m,k):
                    co=p.kho[m]+p.kho_khoa[m]
                    if co<k: return False
                    dk=min(p.kho_khoa[m],k); p.kho_khoa[m]-=dk; p.kho[m]-=k-dk; return True
                if p.r>=4:
                    if an("DANTHU_5",1): p.tv+=G["thu_an_bonus"]*TU_VI_GQD[p.r]*10
                    else: an_thieu[0]+=1
                    an_thieu[1]+=1
                if p.linh_trung and p.r>=3:
                    for m,k in G["linh_trung_an"].items(): an(m,k)
                if p.r>=5 and (d%7) in (0,3) and an("CUCPHAM_5",1):
                    cothan_luot[0]+=1; p.tv+=G["cothan_tu_vi_ngay"]*TU_VI_GQD[p.r]*10
            # bình cảnh ở Vấn Đỉnh
            if p.r==7 and p.tv>TONG_TU_VI[7]: p.tich_luy+=p.tv-TONG_TU_VI[7]; p.tv=TONG_TU_VI[7]
            if p.r<7 and p.tv>=TONG_TU_VI[p.r]:
                tier=p.r+1; m=f"DAN_{tier}"
                if p.r==4 and p.hoa_pham<G["hoa_pham_ngay"]: p.ket+=1; continue
                if p.r==1: p.kho_khoa[m]+=1   # đan Trúc Cơ: thưởng nhiệm vụ chính tuyến (khóa)
                co = p.kho[m]+p.kho_khoa[m]
                if co<1: p.ket+=1; continue
                if p.kho_khoa[m]>0: p.kho_khoa[m]-=1
                else: p.kho[m]-=1
                if random.random()<G["ti_le_kiep"]:
                    p.tv-=TONG_TU_VI[p.r]; p.r+=1; p.ket=0; p.ngay_dat[p.r]=d
                    if p.r in (5,6) and p.r not in server_first: server_first[p.r]=(d,p.kieu)
                else: p.ket+=1
            else:
                p.ket = p.ket if p.tv>=TONG_TU_VI[p.r] else 0
        # ---- bỏ game
        r_tv=statistics.median([p.r for p in song if p.kieu not in ("BOT","PHU")])
        for p in song:
            if p.kieu=="BOT": continue
            if p.kieu=="PHU":
                if p.chu in chinh and not chinh[p.chu].con: p.con=False; p.ngay_roi=d
                continue
            q=G["roi_game_goc"][p.kieu]
            if p.ket>=3: q+=G["roi_game_ket_dot_pha_3_ngay"]
            if p.r<=r_tv-2: q+=G["roi_game_tut_2_canh"]
            if p.bi_giet_hom_nay: q+=G["roi_game_bi_giet"]
            if p.ban_duoc and p.kieu in ("BAN","CHUAN","CAY"): q+=G["roi_game_ban_duoc_hang"]
            if random.random()<max(0,q): p.con=False; p.ngay_roi=d; roi[(p.kieu, d)]+=1
        # thu nhập chợ của người không nạp
        thu_f2p.append(sum(1 for p in song if p.ban_duoc and p.kieu in ("BAN","CHUAN","CAY")) / max(1,sum(1 for p in song if p.kieu in ("BAN","CHUAN","CAY"))))
    # ------------- tổng hợp
    goc=[p for p in ps if p.ngay_vao==0 and p.kieu!="BOT"]
    kq=dict(N=N,ngay=ngay,cap=cap,bot=bot,seed=seed)
    # ngày đạt cảnh giới theo kiểu (người gốc)
    dat={}
    for kieu in KIEU:
        ds=[p for p in goc if p.kieu==kieu]
        row={}
        for r in range(2,8):
            v=[p.ngay_dat[r] for p in ds if r in p.ngay_dat]
            row[TEN_CG[r]]=(round(statistics.median(v)) if v else None, len(v)/max(1,len(ds)))
        dat[kieu]=row
    kq["dat_canh_gioi"]=dat
    kq["server_first"]={TEN_CG[k]:v for k,v in server_first.items()}
    so=[x[0] for x in to_doi_ngay if x[0]];
    kq["to_doi"]=dict(doi_moi_ngay=round(statistics.mean([x[0] for x in to_doi_ngay]),1),
                      ti_le_co_moc=round(sum(x[1] for x in to_doi_ngay)/max(1,sum(x[0] for x in to_doi_ngay)),2),
                      ti_le_thanh=round(sum(x[2] for x in to_doi_ngay)/max(1,sum(x[0] for x in to_doi_ngay)),2),
                      nguoi_trong_doi_moi_ngay=round(statistics.mean([x[3] for x in to_doi_ngay]),1))
    kq["gia"]={m:(v[0], v[len(v)//2], v[-1]) for m,v in lich_gia.items() if v}
    kq["khoi_luong"]={m:sum(v) for m,v in lich_kl.items()}
    kq["bot_chiem_cung"]={m: round(ban_boi_bot[m]/ban_tong[m],2) for m in ban_tong if ban_tong[m]}
    tong=sum(ban_tong.values()); kq["da_acc_chiem_ban"]=round(sum(ban_boi_da.values())/max(1,tong),2)
    kq["da_acc_chiem_ban_theo_hang"]={m: round(ban_boi_da[m]/ban_tong[m],2) for m in ("THAO_4","THAO_5","YEU_4","YEU_5","KHOANG_5","THUHON_5","DAN_4","DAN_5") if ban_tong[m]}
    kq["f2p_ban_duoc_moi_ngay"]=round(statistics.mean(thu_f2p),2)
    # giữ chân người gốc
    gc={}
    for kieu in KIEU:
        ds=[p for p in goc if p.kieu==kieu]
        gc[kieu]=round(sum(1 for p in ds if p.con)/max(1,len(ds)),2)
    kq["con_lai_cuoi"]=gc
    gd={}
    for kieu in KIEU:
        ds=[p for p in goc if p.kieu==kieu]
        gd[kieu]={f"D{m}": round(sum(1 for p in ds if p.ngay_roi is None or p.ngay_roi>=m)/max(1,len(ds)),2) for m in (7,14,30) if m<ngay}
    kq["giu_chan"]=gd
    ket=[p for p in ps if p.kieu!="BOT" and p.con and p.ket>=3]
    kq["dang_ket_dot_pha"]=dict(Counter(TEN_CG[p.r] for p in ket))
    # bỏ game theo nguyên nhân gần đúng: kẹt đột phá
    lt=[p.lt for p in ps if p.kieu!="BOT"]; lt.sort()
    top1=sum(lt[-max(1,len(lt)//100):])/max(1,sum(lt))
    kq["lt_top1"]=round(top1,2)
    kq["nguoi_moi_vao"]=sum(1 for p in ps if p.ngay_vao>0)
    if chinh:
        def so(ds):
            v=[p.ngay_dat.get(5) for p in ds]; ok=[x for x in v if x is not None]
            return (round(statistics.median(ok)) if ok else None, round(len(ok)/max(1,len(ds)),2))
        for kieu in ("CHUAN","CAY"):
            kq[f"da_acc_{kieu}"]=dict(co_phu=so([p for p in goc if p.kieu==kieu and p.id in chinh]), khong=so([p for p in goc if p.kieu==kieu and p.id not in chinh]),
                D30_co=round(sum(1 for p in goc if p.kieu==kieu and p.id in chinh and (p.ngay_roi is None or p.ngay_roi>=30))/max(1,sum(1 for p in goc if p.kieu==kieu and p.id in chinh)),2))
        kq["so_tai_khoan_phu"]=sum(1 for p in ps if p.kieu=="PHU")
    if G["v2"]:
        thu=sum((p.lt+p.lt_khoa) for p in ps if p.kieu not in ("BOT","PHU"))
        kq["v2"]=dict(tieu_npc_tong=round(tieu_tong[0]), lt_ton_trung_vi=round(statistics.median([p.lt for p in ps if p.kieu in ("CHUAN",) ] or [0])),
            cothan_luot=cothan_luot[0], thu_doi_ti_le=round(an_thieu[0]/max(1,an_thieu[1]),2))
    kq["nguoi_moi_con"]=round(sum(1 for p in ps if p.ngay_vao>0 and p.con)/max(1,sum(1 for p in ps if p.ngay_vao>0)),2)
    if ghi: kq["lich_gia"]=dict(lich_gia)
    return kq


if __name__=="__main__":
    ap=argparse.ArgumentParser(); ap.add_argument("--N",type=int,default=300); ap.add_argument("--ngay",type=int,default=60)
    ap.add_argument("--cap",type=int,default=15); ap.add_argument("--bot",type=float,default=.05); ap.add_argument("--seed",type=int,default=1)
    a=ap.parse_args(); print(json.dumps(chay(a.N,a.ngay,a.cap,a.bot,a.seed),ensure_ascii=False,indent=1))
