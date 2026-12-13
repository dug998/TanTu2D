import json, statistics as st, sim_v11_xa_hoi as S
def tb(xs): xs=[x for x in xs if x is not None]; return round(st.mean(xs),2) if xs else None
S.GIA_DINH["thao_moi_gio_pk"]=0.8
out={}
for ten,kw in {"khong_da_acc":dict(da_acc=0),"10%_x3acc":dict(da_acc=.10,so_phu=2),"20%_x3acc":dict(da_acc=.20,so_phu=2),
               "20%_x5acc":dict(da_acc=.20,so_phu=4),"20%_x5acc_khong_kho_chung":dict(da_acc=.20,so_phu=4,kho_chung=False),"40%_x3acc":dict(da_acc=.40,so_phu=2)}.items():
  for N in (100,500):
    rs=[S.chay(N,60,15,0.05,s,**kw) for s in (1,2,3,4)]
    r0=rs[0]
    o=dict(HT_CHUAN=(tb([r["dat_canh_gioi"]["CHUAN"]["Hóa Thần"][0] for r in rs]),tb([r["dat_canh_gioi"]["CHUAN"]["Hóa Thần"][1] for r in rs])),
      gia_thao5=tb([r["gia"]["THAO_5"][2] for r in rs]), gia_yeu5=tb([r["gia"]["YEU_5"][2] for r in rs]), gia_dan5=tb([r["gia"].get("DAN_5",[0,0,0])[2] for r in rs]),
      f2p_ban=tb([r["f2p_ban_duoc_moi_ngay"] for r in rs]), doi=tb([r["to_doi"]["doi_moi_ngay"] for r in rs]), doi_thanh=tb([r["to_doi"]["ti_le_thanh"] for r in rs]),
      da_chiem_ban=tb([r["da_acc_chiem_ban"] for r in rs]))
    if "da_acc_CHUAN" in r0:
      for k in ("CHUAN","CAY"):
        o[f"{k}_co_phu"]=(tb([r[f"da_acc_{k}"]["co_phu"][0] for r in rs]),tb([r[f"da_acc_{k}"]["co_phu"][1] for r in rs]))
        o[f"{k}_khong"]=(tb([r[f"da_acc_{k}"]["khong"][0] for r in rs]),tb([r[f"da_acc_{k}"]["khong"][1] for r in rs]))
      o["theo_hang"]=r0["da_acc_chiem_ban_theo_hang"]
    out[f"{ten}_N{N}"]=o; print(ten,N,o)
json.dump(out,open("ket_qua_da_acc.json","w"),ensure_ascii=False,indent=1)
