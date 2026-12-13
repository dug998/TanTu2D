import json, statistics as st, sys, time
from sim_v11_xa_hoi import chay
def tb(xs): xs=[x for x in xs if x is not None]; return round(st.mean(xs),2) if xs else None
out={}
t=time.time()
for N in (100,300,500):
  for cap in (5,15,30,0):
    for bot in (0.0,0.05,0.15):
      rs=[chay(N,60,cap,bot,s) for s in (1,2,3)]
      key=f"N{N}_cap{cap or 'khong'}_bot{int(bot*100)}"
      g={}
      for kieu in ("BAN","CHUAN","CAY","NAP_NHO","NAP_LON"):
        g[kieu]={cg: (tb([r["dat_canh_gioi"][kieu][cg][0] for r in rs]), tb([r["dat_canh_gioi"][kieu][cg][1] for r in rs])) for cg in ("Kết Đan","Nguyên Anh","Hóa Thần","Anh Biến","Vấn Đỉnh")}
        g[kieu]["D30"]=tb([r["giu_chan"][kieu]["D30"] for r in rs])
      out[key]=dict(
        dat=g,
        sf_HT=tb([r["server_first"].get("Hóa Thần",[None])[0] for r in rs]),
        doi=tb([r["to_doi"]["doi_moi_ngay"] for r in rs]),
        doi_thanh=tb([r["to_doi"]["ti_le_thanh"] for r in rs]),
        doi_moc=tb([r["to_doi"]["ti_le_co_moc"] for r in rs]),
        f2p_ban=tb([r["f2p_ban_duoc_moi_ngay"] for r in rs]),
        lt_top1=tb([r["lt_top1"] for r in rs]),
        bot_khoang=tb([r["bot_chiem_cung"].get("KHOANG_5",0) for r in rs]),
        bot_thuhon=tb([r["bot_chiem_cung"].get("THUHON_5",0) for r in rs]),
        kl_dan=tb([sum(v for k,v in r["khoi_luong"].items() if k.startswith("DAN")) for r in rs]),
        kl_tong=tb([sum(r["khoi_luong"].values()) for r in rs]),
        lenh_kl=tb([r["khoi_luong"].get("LENH",0) for r in rs]),
        lenh_gia_cuoi=tb([r["gia"]["LENH"][2] for r in rs]),
        gia_dan5_cuoi=tb([r["gia"].get("DAN_5",[0,0,0])[2] for r in rs]),
        gia_khoang_cuoi=tb([r["gia"]["KHOANG_5"][2] for r in rs]),
        ket=tb([sum(r["dang_ket_dot_pha"].values()) for r in rs]),
        moi_con=tb([r["nguoi_moi_con"] for r in rs]),
      )
      print(key, round(time.time()-t,1), file=sys.stderr)
json.dump(out,open("ket_qua_kich_ban.json","w"),ensure_ascii=False,indent=1)
