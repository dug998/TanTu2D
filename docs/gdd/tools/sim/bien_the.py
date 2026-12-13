import json, statistics as st
import sim_v11_xa_hoi as S
from sim_v11_xa_hoi import chay
def tb(xs): xs=[x for x in xs if x is not None]; return round(st.mean(xs),1) if xs else None
def tom(rs):
    d=lambda k,c: (tb([r["dat_canh_gioi"][k][c][0] for r in rs]), tb([100*r["dat_canh_gioi"][k][c][1] for r in rs]))
    return dict(HT_CHUAN=d("CHUAN","Hóa Thần"), HT_CAY=d("CAY","Hóa Thần"), HT_NL=d("NAP_LON","Hóa Thần"), VD_NL=d("NAP_LON","Vấn Đỉnh"), AB_NL=d("NAP_LON","Anh Biến"),
      gia_dan5=tb([r["gia"].get("DAN_5",[0,0,0])[2] for r in rs]), gia_thao4=tb([r["gia"]["THAO_4"][2] for r in rs]), gia_lenh=tb([r["gia"]["LENH"][2] for r in rs]),
      ket=tb([sum(r["dang_ket_dot_pha"].values()) for r in rs]), f2p=tb([r["f2p_ban_duoc_moi_ngay"] for r in rs]),
      D30=[tb([r["giu_chan"][k]["D30"] for r in rs]) for k in ("BAN","CHUAN","CAY","NAP_NHO","NAP_LON")])
base=dict(S.GIA_DINH)
bt={"goc":{}, "tran_bua_1h":{"tran_gio_bua":1}, "tran_bua_3h":{"tran_gio_bua":3},
    "thao_pk_0.5":{"thao_moi_gio_pk":0.5}, "thao_pk_0.3":{"thao_moi_gio_pk":0.3},
    "thao0.5_bua3h":{"thao_moi_gio_pk":0.5,"tran_gio_bua":3},
    "khong_bat_kip":{"bat_kip":0.0}, "kiep_0.70":{"ti_le_kiep":0.70}}
out={}
for ten,ch in bt.items():
    S.GIA_DINH.clear(); S.GIA_DINH.update(base); S.GIA_DINH.update(ch)
    out[ten]=tom([chay(300,60,15,0.05,s) for s in (1,2,3,4,5)])
    print(ten,out[ten])
json.dump(out,open("ket_qua_bien_the.json","w"),ensure_ascii=False,indent=1)
