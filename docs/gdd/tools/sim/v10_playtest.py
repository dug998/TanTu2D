# v10: bộ máy thử chơi theo ngày – MỘT công thức dùng cho tài liệu (file 48) và web Cây tu luyện (tab Chơi thử).
# export() gom số từ CSV đã chốt (level, thu nhập, thuốc theo phái, cường hóa Markov, hệ đạo, boss, Thiên Kiếp + Tâm Ma, sự kiện, Đoạt Bảo).
# sim() chỉ là phép tính thuần, viết sao cho bản JS (web) chép từng dòng; parity kiểm bằng node (tools/sim/parity_playtest.js).
import json, datetime, collections
from v8_common import L, W, D, R_LV, R_TEN, SECTS

M32 = 0xFFFFFFFF


def rng_make(seed):
    st = [seed & M32]

    def r():
        a = (st[0] + 0x6D2B79F5) & M32
        st[0] = a
        t = ((a ^ (a >> 15)) * (1 | a)) & M32
        t = ((t + (((t ^ (t >> 7)) * (61 | t)) & M32)) & M32) ^ t
        return ((t ^ (t >> 14)) & M32) / 4294967296
    return r


ARCH = {  # giờ chơi, giờ treo, góp quỹ (× thu nhập giờ), boss/ngày, trận cổ/ngày, Đoạt Bảo/ngày, phẩm mặt nạ muốn (0 Thường … 3 Cực)
    "BAN": dict(ten="Bận 1+4 giờ", act=1, afk=4, gop=0.5, boss=0, tran=0, db=0, muc_mn=1, du_tru=1.0, tay_f=0.5),
    "CHUAN": dict(ten="Chuẩn 3+9 giờ", act=3, afk=9, gop=2, boss=1, tran=1, db=1, muc_mn=2, du_tru=0.7, tay_f=0.6),
    "CAY": dict(ten="Cày 6+14 giờ", act=6, afk=14, gop=4, boss=2, tran=2, db=2, muc_mn=3, du_tru=0.5, tay_f=0.7),
}
try:
    EVENT_XU = {r["khoa"]: (list(map(int, r["gia_tri"].split(";"))) if r["khoa"] == "moc_3d" else int(r["gia_tri"])) for r in L("su_kien_xu.csv")}
except FileNotFoundError:
    from v10_systems import EVENT_XU


def export():
    import v9_econ as EC
    import v9_combat as C
    rows = {int(r["muc"]): r for r in L("cuong_hoa.csv")}
    hs = {int(r["bac"]): int(r["he_so_phi_x10"]) / 10 for r in L("cuong_hoa_bac.csv")}
    E = EC.ch_expected(rows, hs)
    lvx = [0.0] * 64
    for r in L("level_exp.csv"):
        lvx[int(r["level"])] = float(r["gio_qd_du_kien"])
    pot = {}
    for s in SECTS:
        pot[s] = [0.0] * 8
        for R, lv in EC.MID.items():
            tk = C.pve(s, lv, pack=3, seconds=300, seed=2)["taken_pct_min"]
            hp = C.player(s, lv)["hp"]
            t = EC.POT_TIER[R]
            pot[s][R] = max(0.0, tk - 6) / 100 * 60 * hp / EC.POT_HEAL[t] * EC.POT_PRICE[t]
    ks = {int(r["den_realm"][-2:]): r for r in L("kiep_sim.csv")}
    kiep = {}
    for R in range(2, 8):
        r = ks[R]; p1 = float(r["co_chuan_bi"]); p0 = float(r["khong_chuan_bi"])
        kiep[R] = dict(p1=p1, p0=p0, ps={s: float(r[f"co_chuan_bi_{s}"]) for s in SECTS})
    idt = {r["sect_id"][5:]: r for r in L("sect_identity.csv")}
    pv = collections.defaultdict(list)
    for r in L("pvp_matrix.csv"):
        if r["level"] == "54":
            pv[r["sect_a"][5:]].append(float(r["ti_le_thang_a"]))
    ext = {s: round(min(0.8, max(0.4, 0.55 + 0.3 * (sum(pv[s]) / 4 - 0.5) + 0.03 * (float(idt[s]["mo_phong_song"]) - 6))), 3) for s in SECTS}
    start = datetime.date(2027, 1, 15)
    ev = []
    cp = {p["pack_id"]: p for p in L("content_pack.csv")}
    shop = L("shop.csv")
    for p in cp.values():
        if p["loai"] != "EVENT":
            continue
        a = datetime.date(2027, *map(int, p["bat_dau"].split("-"))); b = datetime.date(2027, *map(int, p["ket_thuc"].split("-")))
        main = [r for r in shop if r["shop_id"] == p["shop_id"] and r["item_id"].startswith("FAS_")]
        vv = min((int(r["gia"]) for r in main if str(r.get("han_ngay", "0")) in ("0", "") and r["tien_te"] != "CUR_LN"), default=1200)
        ev.append(dict(id=p["pack_id"], ten=p["ten"], d0=(a - start).days + 1, d1=(b - start).days + 1, vv=vv, d30=int(round(vv * 0.45)), d7=int(round(vv * 0.2))))
    PT = dict(lvx=lvx, R_LV=R_LV, R_TEN=R_TEN, income=EC.INCOME, ch_rec=EC.CH_REC, E={b: [0.0] + [E[b][k] for k in range(1, 17)] for b in range(8)},
              pot=pot, tt=EC.TRUYEN_TONG_CO, dong_phu=EC.DONG_PHU, dao=[[int(r["level_yc"]), int(r["lt"])] for r in sorted(L("dao_cap.csv"), key=lambda r: int(r["level_yc"]))],
              boss=[[int(b["cap"]), int(b["lt_ky_vong_dong"])] for b in L("boss_value.csv") if int(b["lt_ky_vong_dong"] or 0) and b["boss_id"] != "BOSS_006"],
              kiep=kiep, pill_h=2.0, prep_h=1.0, fail_bonus=0.06, ev=ev, xu=EVENT_XU, mask=120, tay=60,
              roll=[6000, 2800, 1000, 200], db=dict(lv=37, gio=1 / 3, giatri=1.8, ext=ext, kill=0.6, cv=0.35), arch=ARCH, sects=SECTS)
    # v10.1: Tinh Luyện (10 ô × 10 sao), tẩy dòng phụ, gift code
    tl = sorted(L("tinh_luyen.csv"), key=lambda r: int(r["cap"]))
    tll = {r["khoa"]: r["gia_tri"] for r in L("tinh_luyen_luat.csv")}
    dpl = {r["khoa"]: r["gia_tri"] for r in L("dong_phu_luat.csv")}
    PT["tl"] = dict(lv=R_LV[5], dong=int(tll["dong_tham_chieu"]), E=[float(r["ky_vong_gio"]) for r in tl])
    PT["dp"] = dict(lv=R_LV[5], gio=float(dpl["gia_tay_gio"]), tang=float(dpl["tang_moi_luot"]), tran_tuan=60)
    PT["gc"] = dict(tan_thu=2.0, thang=2.0)
    # khóa số nguyên kiểu chuỗi cho JSON (JS dùng chuỗi)
    PT["income"] = {str(k): v for k, v in PT["income"].items()}; PT["ch_rec"] = {str(k): v for k, v in PT["ch_rec"].items()}
    PT["tt"] = {str(k): v for k, v in PT["tt"].items()}; PT["dong_phu"] = {str(k): v for k, v in PT["dong_phu"].items()}
    PT["E"] = {str(k): v for k, v in PT["E"].items()}; PT["kiep"] = {str(k): v for k, v in PT["kiep"].items()}
    return PT


def realm_of(PT, lv):
    R = 0
    for i, v in enumerate(PT["R_LV"]):
        if lv >= v and v > 0:
            R = i
    return R


def sim(PT, arch, sect, style="cay", days=260, seed=1):
    """Một người chơi, mỗi ngày. Trả danh sách ngày + tóm tắt. Không làm tròn trong vòng lặp (để JS cho đúng cùng số)."""
    a = PT["arch"][arch]; rnd = rng_make(seed)
    lv = 0; prog = 0.0; stock = 0.0; ch = 0; ch_bac = 0; dao_i = 0; dphu = 1
    fails = 0; kiep_log = []; out = []
    xu = 0.0; ev_state = {}; db_tot = dict(phien=0, rut=0, nga=0, lt=0.0, tanhon=0, cv=0, cay=0.0)
    tl = 0; wk = 0; wm = 1.0; tay_tong = 0; lv63 = 0
    for day in range(1, days + 1):
        R = realm_of(PT, lv)
        team = 1.1 if style == "doi" else 1.0
        gqd = (a["afk"] + a["act"] * 1.3 + (1 if lv >= 3 else 0)) * team
        n_db = a["db"] if lv >= PT["db"]["lv"] else 0
        q = gqd
        kiep_today = None
        while q > 0 and lv < 63:
            need = PT["lvx"][lv + 1] - prog
            if q >= need:
                nxt = lv + 1
                if nxt in PT["R_LV"] and PT["R_LV"].index(nxt) >= 2 and kiep_today is None:
                    Rn = PT["R_LV"].index(nxt)
                    inc_h = PT["income"][str(R)]
                    pill = inc_h * PT["pill_h"]; prep_c = inc_h * PT["prep_h"]
                    if stock < pill:
                        kiep_today = "THIEU_DAN"; prog = PT["lvx"][lv + 1]; q = 0; break
                    stock -= pill
                    prep = stock >= prep_c
                    if prep:
                        stock -= prep_c
                    k = PT["kiep"][str(Rn)]
                    p = (k["ps"][sect] if prep else k["p0"] * k["ps"][sect] / max(0.01, k["p1"])) + PT["fail_bonus"] * min(5, fails)
                    if rnd() < p:
                        kiep_today = "QUA"; kiep_log.append([day, Rn, fails + 1, 1 if prep else 0]); fails = 0
                        q -= need; prog = 0.0; lv = nxt
                    else:
                        kiep_today = "TRUOT"; fails += 1
                        prog = PT["lvx"][lv + 1] * 0.7; q = 0
                        break
                else:
                    if kiep_today is not None and nxt in PT["R_LV"] and PT["R_LV"].index(nxt) >= 2:
                        prog = PT["lvx"][lv + 1]; q = 0; break
                    q -= need; prog = 0.0; lv = nxt
            else:
                prog += q; q = 0
        R2 = realm_of(PT, lv)
        inc_h = PT["income"][str(R)]
        farm_h = gqd - n_db * PT["db"]["gio"]
        inc = inc_h * farm_h
        boss = 0.0
        if a["boss"] and lv >= 23:
            best = None
            for cap, dong in PT["boss"]:
                if cap <= lv + 9 and (best is None or cap > best[0]):
                    best = [cap, dong]
            if best:
                boss = a["boss"] * best[1] * 1.4 * (1.3 if style == "boss" else 1.0)
        dbv = 0.0
        for i in range(n_db):
            v = inc_h * PT["db"]["gio"] * PT["db"]["giatri"]
            db_tot["phien"] += 1; db_tot["cay"] += inc_h * PT["db"]["gio"]
            if rnd() < PT["db"]["ext"][sect]:
                db_tot["rut"] += 1; dbv += v
            else:
                db_tot["nga"] += 1; dbv += v * 0.5
            if rnd() < PT["db"]["kill"]:
                db_tot["tanhon"] += 1
            if rnd() < PT["db"]["cv"]:
                db_tot["cv"] += 1
        db_tot["lt"] += dbv
        gc = inc_h * PT["gc"]["tan_thu"] if day == 1 else (inc_h * PT["gc"]["thang"] if day % 30 == 0 else 0.0)   # gift code: quà khóa quy ra LT
        income = inc + boss + dbv + gc
        stock += income
        if lv >= 63 and not lv63:
            lv63 = day
        S = dict(thuoc=0.0, truyen_tong=0.0, thue_cho=0.0, cuong_hoa=0.0, he_dao=0.0, gia_toc=0.0, dong_phu=0.0, tinh_luyen=0.0, tay_dp=0.0)
        t = min(stock, PT["pot"][sect][R] * (a["afk"] + a["act"] * 0.6)); S["thuoc"] = t; stock -= t
        t = min(stock, 400 + PT["tt"].get(str(R), 0) * a["tran"]); S["truyen_tong"] = t; stock -= t
        t = min(stock, inc * 0.005); S["thue_cho"] = t; stock -= t
        if R2 > ch_bac:
            target = ch - 1 if ch >= 1 else 0
            ch = target; ch_bac = R2
        extra = 2 if arch == "CAY" else (1 if stock > 2 * PT["income"][str(R2)] * gqd else 0)
        goal = PT["ch_rec"][str(R2)] + extra
        while ch < goal and ch < 16:
            c = PT["E"][str(ch_bac)][ch + 1] * 9
            if stock >= c:
                stock -= c; S["cuong_hoa"] += c; ch += 1
            else:
                break
        while dao_i < len(PT["dao"]) and PT["dao"][dao_i][0] <= lv and stock >= PT["dao"][dao_i][1]:
            stock -= PT["dao"][dao_i][1]; S["he_dao"] += PT["dao"][dao_i][1]; dao_i += 1
        t = min(stock, PT["income"][str(R)] * a["gop"]); S["gia_toc"] = t; stock -= t
        dp = PT["dong_phu"].get(str(R2))
        if dp and dphu < R2 - 1 and stock >= dp * 1.2:
            stock -= dp; S["dong_phu"] = dp; dphu += 1
        # v10.1 hố tiêu cuối game: Tinh Luyện (sau khi cường hóa đủ mục tiêu) rồi tẩy dòng phụ, giữ dự trữ
        ih2 = PT["income"][str(R2)]
        du_tru = a["du_tru"] * ih2 * gqd
        if (day - 1) % 7 == 0:
            wk = 0; wm = 1.0
        if lv >= PT["dp"]["lv"] and ch >= PT["ch_rec"][str(R2)]:
            ngan = (stock - du_tru) * a["tay_f"]
            while wk < PT["dp"]["tran_tuan"]:
                c = ih2 * PT["dp"]["gio"] * wm
                if c <= ngan:
                    stock -= c; ngan -= c; S["tay_dp"] += c; wk += 1; wm *= PT["dp"]["tang"]; tay_tong += 1
                else:
                    break
        if lv >= PT["tl"]["lv"] and ch >= PT["ch_rec"][str(R2)]:
            while tl < PT["tl"]["dong"] * len(PT["tl"]["E"]):
                c = ih2 * PT["tl"]["E"][tl // PT["tl"]["dong"]]
                if stock - c >= du_tru:
                    stock -= c; S["tinh_luyen"] += c; tl += 1
                else:
                    break
        # ---- sự kiện: xu, quà 3 ngày, mặt nạ ngẫu nhiên, trang phục ----
        evn = ""
        for e in PT["ev"]:
            if e["d0"] <= day <= e["d1"]:
                evn = e["id"]
                st = ev_state.setdefault(e["id"], dict(xu=0.0, ngay=0, han3=0, mn=-1, tay=0, mua="", ngay_dat=0))
                st["ngay"] += 1
                st["xu"] += min(PT["xu"]["tran"], PT["xu"]["co_ban"] + PT["xu"]["moi_gio"] * a["act"])
                if st["ngay"] in PT["xu"]["moc_3d"]:
                    st["han3"] += 3
                if st["mn"] < 0 and st["xu"] >= PT["mask"]:
                    st["xu"] -= PT["mask"]; st["mn"] = roll(PT, rnd)
                    if st["mn"] >= a["muc_mn"]: st["ngay_dat"] = st["ngay"]
                total = min(PT["xu"]["tran"], PT["xu"]["co_ban"] + PT["xu"]["moi_gio"] * a["act"]) * (e["d1"] - e["d0"] + 1)
                budget = total - e["vv"] - PT["mask"]
                spent = st["tay"] * PT["tay"]
                while st["mn"] >= 0 and st["mn"] < a["muc_mn"] and st["xu"] >= PT["tay"] and spent + PT["tay"] <= budget:
                    st["xu"] -= PT["tay"]; st["tay"] += 1; spent += PT["tay"]
                    nv = roll(PT, rnd)
                    if nv > st["mn"]:
                        st["mn"] = nv
                    if st["mn"] >= a["muc_mn"]: st["ngay_dat"] = st["ngay"]
                if day == e["d1"]:
                    if st["xu"] >= e["vv"]:
                        st["xu"] -= e["vv"]; st["mua"] = "VV"
                    elif st["xu"] >= e["d30"]:
                        st["xu"] -= e["d30"]; st["mua"] = "30D"
                    elif st["xu"] >= e["d7"]:
                        st["xu"] -= e["d7"]; st["mua"] = "7D"
        out.append(dict(ngay=day, level=lv, canh_gioi=R2, vao=income, ra=sum(S.values()), ton=stock, cuong_hoa=ch, he_dao=dao_i, kiep=kiep_today or "", tinh_luyen=tl, tay=tay_tong,
                        su_kien=evn, **{f"ra_{k}": v for k, v in S.items()}))
    return dict(ngay=out, kiep=kiep_log, su_kien=ev_state, doat_bao=db_tot, lv63=lv63)


def roll(PT, rnd):
    x = rnd() * 10000; acc = 0
    for i, w in enumerate(PT["roll"]):
        acc += w
        if x < acc:
            return i
    return len(PT["roll"]) - 1


def summarize(PT, res, arch, sect, style):
    rows = res["ngay"]
    moc = {}
    for d in rows:
        moc.setdefault(d["canh_gioi"], d["ngay"])
    per = collections.defaultdict(lambda: collections.Counter())
    for d in rows:
        c = per[d["canh_gioi"]]
        c["vao"] += d["vao"]; c["ra"] += d["ra"]; c["ngay"] += 1; c["thuoc"] += d["ra_thuoc"]; c["ch"] += d["ra_cuong_hoa"]
        c["tl"] += d["ra_tinh_luyen"]; c["tay"] += d["ra_tay_dp"]; c["ton"] = d["ton"]; c["vao_cuoi"] = d["vao"]
    kt = collections.Counter(); kq = {}
    for day, Rn, tries, prep in res["kiep"]:
        kq[Rn] = tries
    return moc, per, kq


def run(write=True):
    PT = export()
    json.dump(PT, open(D + "/playtest_data.json", "w", encoding="utf-8"), ensure_ascii=False)
    moc_rows, kt_rows, kiep_rows, ev_rows, db_rows = [], [], [], [], []
    for ai, arch in enumerate(PT["arch"]):
        for si, s in enumerate(SECTS):
            res = sim(PT, arch, s, "cay", seed=1 + ai * 10 + si)
            moc, per, kq = summarize(PT, res, arch, s, "cay")
            moc_rows.append(dict(arch=arch, sect_id=f"SECT_{s}", **{f"ngay_R{R}": moc.get(R, "") for R in range(1, 8)},
                                 level_ngay_30=next((d["level"] for d in res["ngay"] if d["ngay"] == 30), ""), level_ngay_90=next((d["level"] for d in res["ngay"] if d["ngay"] == 90), res["ngay"][-1]["level"]),
                                 tong_lan_do_kiep=sum(kq.values()), lan_truot=sum(kq.values()) - len(kq), ngay_lv63=res["lv63"] or "",
                                 sao_tinh_luyen_260=res["ngay"][-1]["tinh_luyen"], luot_tay_260=res["ngay"][-1]["tay"]))
            for R, c in sorted(per.items()):
                if R == 0 or s != "KIM" and arch != "CHUAN":
                    continue
                kt_rows.append(dict(arch=arch, sect_id=f"SECT_{s}", canh_gioi=R_TEN[R], so_ngay=c["ngay"], tieu_tren_kiem=round(c["ra"] / max(1, c["vao"]), 3),
                                    thuoc_pct=round(c["thuoc"] / max(1, c["vao"]) * 100, 1), cuong_hoa_pct=round(c["ch"] / max(1, c["vao"]) * 100, 1),
                                    tinh_luyen_pct=round(c["tl"] / max(1, c["vao"]) * 100, 1), tay_dp_pct=round(c["tay"] / max(1, c["vao"]) * 100, 1),
                                    ton_cuoi_ngay_thu_nhap=round(c["ton"] / max(1, c["vao_cuoi"]), 1)))
            for R, n in sorted(kq.items()):
                kiep_rows.append(dict(arch=arch, sect_id=f"SECT_{s}", den=R_TEN[R], so_lan=n))
            for eid, st in res["su_kien"].items():
                ev_rows.append(dict(arch=arch, sect_id=f"SECT_{s}", pack_id=eid, ngay_tham_gia=st["ngay"], xu_con=round(st["xu"]), ban_3_ngay_tich=st["han3"],
                                    mat_na_pham=["Thường", "Tốt", "Hiếm", "Cực phẩm"][st["mn"]] if st["mn"] >= 0 else "", lan_tay=st["tay"],
                                    ngay_dat_pham_muon=st["ngay_dat"] or "", trang_phuc=st["mua"]))
            db = res["doat_bao"]
            if db["phien"]:
                db_rows.append(dict(arch=arch, sect_id=f"SECT_{s}", phien=db["phien"], ti_le_rut=round(db["rut"] / db["phien"], 3), tan_hon=db["tanhon"], chieu_van=db["cv"],
                                    lt_moi_phien=round(db["lt"] / db["phien"]), lt_moi_gio_quy_doi=round(db["lt"] / db["phien"] * 3), gap_cay_cung_thoi_gian=round(db["lt"] / max(1, db["cay"]), 2)))
    if write:
        W("playtest_moc.csv", moc_rows); W("playtest_kinhte.csv", kt_rows); W("playtest_kiep.csv", kiep_rows); W("playtest_sukien.csv", ev_rows); W("playtest_doatbao.csv", db_rows)
        # bản ghi từng ngày cho kiểm parity với web
        par = []
        for ai, arch in enumerate(PT["arch"]):
            for si, s in enumerate(SECTS):
                res = sim(PT, arch, s, "cay", seed=1 + ai * 10 + si)
                last = res["ngay"][-1]
                par.append(dict(arch=arch, sect=s, so_ngay=len(res["ngay"]), level=last["level"], ton=round(last["ton"], 4), cuong_hoa=last["cuong_hoa"],
                                kiep=len(res["kiep"]), tay=sum(v["tay"] for v in res["su_kien"].values()), tinh_luyen=last["tinh_luyen"], tay_dp=last["tay"], lv63=res["lv63"]))
        json.dump(par, open(D + "/playtest_parity.json", "w", encoding="utf-8"), ensure_ascii=False)
    return PT, moc_rows, ev_rows, db_rows


if __name__ == "__main__":
    PT, moc, ev, db = run()
    for r in moc: print(r)
