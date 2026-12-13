# v9: mô phỏng kinh tế linh thạch cả GĐ1 theo ngày cho 3 kiểu người chơi, rồi chỉnh hệ số phí cường hóa theo bậc
# để tỉ lệ ra/vào đạt 85–95% (file 16) và người chơi chuẩn đạt mức cường hóa khuyến nghị.
import collections, json, math
from v8_common import L, W, D, R_LV, R_TEN

INCOME = {0: 150, 1: 300, 2: 800, 3: 2000, 4: 5000, 5: 12000, 6: 30000, 7: 70000}   # LT mỗi giờ quy đổi (file 05 mục 2)
KHOA = {0: .6, 1: .6, 2: .6, 3: .55, 4: .55, 5: .5, 6: .5, 7: .5}
CH_REC = {0: 0, 1: 5, 2: 8, 3: 9, 4: 10, 5: 11, 6: 12, 7: 13}
POT_TIER = {0: 1, 1: 1, 2: 2, 3: 3, 4: 3, 5: 4, 6: 5, 7: 5}
POT_HEAL = {1: 300, 2: 1200, 3: 3500, 4: 8000, 5: 15000}
POT_PRICE = {1: 20, 2: 80, 3: 250, 4: 600, 5: 1200}
TRUYEN_TONG_CO = {3: 100, 4: 10000, 5: 10000, 6: 30000, 7: 30000}
DONG_PHU = {3: 200_000, 4: 1_000_000, 5: 5_000_000, 6: 20_000_000}   # nâng lên cấp 2..5 ở cảnh giới này (file 18)
ARCH = {  # kiểu người chơi: giờ chủ động, giờ treo, góp quỹ (× thu nhập giờ), săn boss/ngày, dùng trận cổ/ngày
    "BAN": dict(ten="Bận (1 giờ chơi + 4 giờ treo)", act=1, afk=4, gop=0.5, boss=0, tran=0),
    "CHUAN": dict(ten="Chuẩn (3 giờ chơi + 9 giờ treo, file 01)", act=3, afk=9, gop=2, boss=1, tran=1),
    "CAY": dict(ten="Cày (6 giờ chơi + 14 giờ treo)", act=6, afk=14, gop=4, boss=2, tran=2),
}


def realm_of(lv):
    return max(i for i, v in enumerate(R_LV) if v <= lv) if lv > 0 else 0


def ch_expected(rows, hs_bac):
    """Chi phí LT kỳ vọng để lên từng mức (k-1 → k) ở mỗi bậc, theo luật thất bại GIU/TUT_1/VE_12 (xích Markov)."""
    out = {}
    for bac in range(8):
        E = {}  # E[k]: số LT kỳ vọng để từ k-1 lên k
        for k in range(1, 17):
            r = rows[k]
            p = int(r["ti_le_bp"]) / 10000
            fee = int(r["phi_x_bac_cong_1"]) * hs_bac[bac]
            fail = r["that_bai"]
            if fail in ("", "GIU"):
                E[k] = fee / p
            elif fail == "TUT_1":
                # E_k = fee + (1-p)(E_{k-1} + E_k)  → E_k = (fee + (1-p)E_{k-1}) / p
                E[k] = (fee + (1 - p) * E.get(k - 1, 0)) / p
            else:  # VE_12: thất bại về +12, phải leo lại từ 12
                back = sum(E[j] for j in range(13, k))
                E[k] = (fee + (1 - p) * back) / p
        out[bac] = E
    return out


MID = {1: 5, 2: 14, 3: 23, 4: 32, 5: 41, 6: 50, 7: 59}
TAKEN = {}   # % HP tối đa mất mỗi phút (trung bình 5 phái, treo kéo 3 quái thường, sau hồi phục) – điền ở danger_curve()
HPAVG = {}


def danger_curve(target=0.08):
    """Hệ số sát thương quái thường theo cảnh giới để tiền thuốc khi treo ≈ 8% thu nhập (file 05: ≤15%). Dùng mô phỏng chiến đấu."""
    import v9_combat as C
    out = {}
    for R, lv in MID.items():
        tk = [C.pve(s, lv, pack=3, seconds=300, seed=2)["taken_pct_min"] for s in C.SECTS]
        hp = sum(C.player(s, lv)["hp"] for s in C.SECTS) / 5
        t = POT_TIER[R]
        tgt = target * INCOME[R] / POT_PRICE[t] * POT_HEAL[t] / hp / 60 * 100
        lo, hi = 0.0, 1.5
        for _ in range(40):
            f = (lo + hi) / 2
            v = sum(max(0, x * f - 6) for x in tk) / 5
            vmax = max(max(0, x * f - 6) for x in tk)
            ok = v < tgt and vmax < tgt * 0.14 / target      # v9: phái cận chiến mất máu nhiều nhất cũng ≤ 14% thu nhập (luật ≤ 15%)
            lo, hi = (f, hi) if ok else (lo, f)
        out[R] = round(f, 3)
        TAKEN[R] = sum(max(0, x * f - 6) for x in tk) / 5
        TAKEN[f"max{R}"] = max(max(0, x * f - 6) for x in tk)
        HPAVG[R] = hp
    return out


def apply_danger(f):
    mobs = L("mob.csv"); F = list(mobs[0].keys())
    for m in mobs:
        if m["map_id"].startswith(("MAP_1", "MAP_2", "MAP_3", "MAP_4", "MAP_5", "MAP_6", "MAP_7", "MAP_V")):
            R = realm_of(int(m["level"])) or 1
            m["cong"] = max(1, int(round(float(m["cong"]) * f[R])))
    W("mob.csv", mobs, F)
    rk = L("mob_rank.csv"); RF = list(rk[0].keys())
    for r in rk:
        if r["rank"] == "TINH_ANH": r["cong_bp"] = "40000"
        if r["rank"] == "THU_LINH": r["cong_bp"] = "60000"
    W("mob_rank.csv", rk, RF)
    bs = L("boss.csv"); BF = list(bs[0].keys())
    for b in bs:
        R = realm_of(int(b["level"] or 1)) or 1
        b["cong_bp"] = str(int(round(int(b["cong_bp"]) / f[R] / 100) * 100))
    W("boss.csv", bs, BF)
    # tác dụng thuốc vào dữ liệu (trước chỉ có trong văn bản file 04)
    ef = L("effect.csv"); EF_ = list(ef[0].keys()); have = {e["effect_id"] for e in ef}
    ie = []
    for t in range(1, 6):
        for kind, v, nm in (("HP", POT_HEAL[t], "HEAL"), ("MP", {1: 150, 2: 600, 3: 1800, 4: 4000, 5: 7500}[t], "HEAL_MP")):
            eid = f"EF_PIL_{kind}_{t}"
            if eid not in have:
                ef.append({**{k: "" for k in EF_}, "effect_id": eid, "loai": "HEAL_FLAT" if kind == "HP" else "HEAL_MP_FLAT", "muc_tieu": "SELF",
                           "gia_tri_lv1": str(v), "gia_tri_lv10": str(v), "_mo_ta": f"Hồi {v} {'HP' if kind == 'HP' else 'Linh lực'} (v9: đưa từ file 04 vào dữ liệu)"})
            ie.append(dict(item_id=f"PIL_{kind}_{t}", effects=eid, hoi_chieu_ms=10000, nhom_hoi_chieu=f"THUOC_{kind}"))
    W("effect.csv", ef, EF_)
    W("item_effect.csv", ie)


def potion_cost_per_hour(R, taken_pct_min=None):
    """Thuốc mỗi giờ treo = % HP mất ròng mỗi phút × 60 × HP / lượng hồi mỗi viên × giá."""
    if R == 0:
        return 0
    tk = TAKEN.get(R, 0) if taken_pct_min is None else taken_pct_min
    t = POT_TIER[R]
    return tk / 100 * 60 * HPAVG.get(R, 1000) / POT_HEAL[t] * POT_PRICE[t]


def simulate(arch, hs_bac, taken, days=260):
    a = ARCH[arch]
    rows = {int(r["muc"]): r for r in L("cuong_hoa.csv")}
    E = ch_expected(rows, hs_bac)
    lvx = {int(r["level"]): float(r["gio_qd_du_kien"]) for r in L("level_exp.csv")}
    dao = sorted(L("dao_cap.csv"), key=lambda r: int(r["level_yc"]))
    bv = {r["boss_id"]: r for r in L("boss_value.csv")}
    lv = 0; prog = 0.0; stock = 0.0; ch = 0.0; ch_bac = 0; daocap = set(); dphu = 1
    log = []; per = collections.defaultdict(lambda: collections.Counter())
    for day in range(1, days + 1):
        R = realm_of(lv)
        gqd = a["afk"] + a["act"] * 1.3 + (1 if lv >= 3 else 0)
        q = gqd
        while q > 0 and lv < 63:
            need = lvx[lv + 1] - prog
            if q >= need:
                q -= need; prog = 0; lv += 1
            else:
                prog += q; q = 0
        R2 = realm_of(lv)
        inc = INCOME[R] * gqd
        boss = 0
        if a["boss"] and lv >= 23:
            cands = [b for b in bv.values() if int(b["lt_ky_vong_dong"]) and int(b["cap"]) <= lv + 9 and b["boss_id"] != "BOSS_006"]
            if cands:
                b = max(cands, key=lambda b: int(b["cap"]))
                boss = a["boss"] * int(b["lt_ky_vong_dong"]) * 1.4
        income = inc + boss
        stock += income
        S = collections.Counter()
        # 1. thuốc (bắt buộc)
        S["thuoc"] = min(stock, potion_cost_per_hour(R) * (a["afk"] + a["act"] * 0.6)); stock -= S["thuoc"]
        # 2. truyền tống, loa, phí lặt vặt
        tt = 200 * 2 + (TRUYEN_TONG_CO.get(R, 0) * a["tran"])
        S["truyen_tong"] = min(stock, tt); stock -= S["truyen_tong"]
        # 3. chợ: mua nguyên liệu bằng 10% thu nhập, thuế 5% là phần biến mất
        S["thue_cho"] = min(stock, inc * 0.10 * 0.05); stock -= S["thue_cho"]
        # 4. cường hóa: đổi bậc khi lên cảnh giới (chuyển cường hóa), rồi đẩy tới mức khuyến nghị
        if R2 > ch_bac:
            target = int(ch) - 1 if ch >= 1 else 0
            fee = int(rows[max(1, target)]["phi_x_bac_cong_1"]) * hs_bac[R2] * 2 * 9 if target else 0
            S["cuong_hoa"] += min(stock, fee); stock -= min(stock, fee)
            ch = max(0, target); ch_bac = R2
        extra = 2 if arch == "CAY" else (1 if stock > 2 * INCOME[R2] * gqd else 0)   # dư tiền thì cày thêm +1/+2 (người chơi thật làm vậy)
        goal = CH_REC[R2] + extra
        while ch < goal:
            k = int(ch) + 1
            c = E[ch_bac][k] * 9
            if stock >= c:
                stock -= c; S["cuong_hoa"] += c; ch = k
            else:
                break
        # 5. hệ đạo
        for r in dao:
            key = (r["dao_id"], r["cap"])
            if key in daocap or int(r["level_yc"]) > lv:
                continue
            c = int(r["lt"])
            if stock >= c:
                stock -= c; S["he_dao"] += c; daocap.add(key)
        # 6. gia tộc góp quỹ
        g = min(stock, INCOME[R] * a["gop"]); S["gia_toc"] = g; stock -= g
        # 7. động phủ (khi dư)
        if R2 in DONG_PHU and dphu < R2 - 1 and stock >= DONG_PHU[R2] * 1.2:
            stock -= DONG_PHU[R2]; S["dong_phu"] = DONG_PHU[R2]; dphu += 1
        for k, v in S.items():
            per[R2][k] += v
        per[R2]["_vao"] += income; per[R2]["_boss"] += boss; per[R2]["_ngay"] += 1
        log.append(dict(arch=arch, ngay=day, level=lv, canh_gioi=R_TEN[R2], vao=round(income), ra=round(sum(S.values())), ton=round(stock),
                        cuong_hoa=int(ch), he_dao=len(daocap), dong_phu=dphu))
        if lv >= 63 and day > 5 and log[-1]["level"] == 63 and log[-2]["level"] == 63:
            break
    return log, per


def summary(per, arch, log):
    out = []
    for R, c in sorted(per.items()):
        vao = c["_vao"] or 1
        ra = sum(v for k, v in c.items() if not k.startswith("_"))
        last = [x for x in log if x["canh_gioi"] == R_TEN[R]][-1]
        out.append(dict(arch=arch, canh_gioi=R_TEN[R], so_ngay=c["_ngay"], lt_vao=round(vao), ty_le_ra_vao=round(ra / vao, 3),
                        thuoc_pct=round(c["thuoc"] / vao * 100, 1), cuong_hoa_pct=round(c["cuong_hoa"] / vao * 100, 1), he_dao_pct=round(c["he_dao"] / vao * 100, 1),
                        gia_toc_pct=round(c["gia_toc"] / vao * 100, 1), dong_phu_pct=round(c["dong_phu"] / vao * 100, 1),
                        khac_pct=round((c["truyen_tong"] + c["thue_cho"]) / vao * 100, 1), boss_pct_vao=round(c["_boss"] / vao * 100, 1),
                        ton_cuoi_ngay_thu_nhap=round(last["ton"] / max(1, vao / c["_ngay"]), 2), cuong_hoa_dat=last["cuong_hoa"], cuong_hoa_khuyen=CH_REC[R],
                        he_dao_cap=last["he_dao"], dong_phu=last["dong_phu"]))
    return out


def tune(taken):
    hs = {b: b + 1 for b in range(8)}   # công thức cũ: × (bậc+1)
    hs[0] = hs[1] = 1.0                   # v9: Ngưng Khí giữ phí gốc (giai đoạn người mới, chấp nhận ra/vào < 85%)
    hist = []
    for it in range(30):
        log, per = simulate("CHUAN", hs, taken)
        sm = {s["canh_gioi"]: s for s in summary(per, "CHUAN", log)}
        hist.append(dict(vong=it, **{f"hs_bac{b}": round(hs[b], 1) for b in range(1, 8)},
                         **{f"ra_vao_{R}": sm[R_TEN[R]]["ty_le_ra_vao"] for R in range(1, 8) if R_TEN[R] in sm}))
        done = True
        for R in range(2, 8):
            s = sm.get(R_TEN[R])
            if not s:
                continue
            ratio = s["ty_le_ra_vao"]
            if s["cuong_hoa_dat"] < s["cuong_hoa_khuyen"]:
                hs[R] *= 0.9; done = False       # không đủ tiền đạt mức khuyến nghị → giảm phí
            elif ratio < 0.85:
                hs[R] *= 1 + min(1.0, (0.90 - ratio) * 2); done = False
            elif ratio > 0.97:
                hs[R] *= 0.93; done = False
        # v9: phí không bao giờ rẻ hơn bậc trước (người chơi không thấy "lên bậc lại rẻ đi") – hồi quy đơn điệu (gộp bậc vi phạm)
        blocks = [[hs[R], 1, [R]] for R in range(2, 8)]
        i = 0
        while i < len(blocks) - 1:
            if blocks[i][0] > blocks[i + 1][0]:
                a, b = blocks[i], blocks[i + 1]
                blocks[i] = [(a[0] * a[1] + b[0] * b[1]) / (a[1] + b[1]), a[1] + b[1], a[2] + b[2]]; del blocks[i + 1]
                i = max(0, i - 1)
            else:
                i += 1
        for v, n, Rs in blocks:
            for R in Rs:
                hs[R] = max(hs[1], v)
        if done:
            break
    return hs, hist


def run():
    f = danger_curve()
    W("econ_quai_nguy_hiem.csv", [dict(canh_gioi=R_TEN[R], he_so_sat_thuong_quai_thuong=f[R], mat_mau_rong_pct_phut_tb=round(TAKEN[R], 2),
                                       mat_mau_rong_pct_phut_can_chien_max=round(TAKEN[f"max{R}"], 2)) for R in f])
    apply_danger(f)
    taken = None
    old = {b: b + 1 for b in range(8)}
    log0, per0 = simulate("CHUAN", old, taken)
    before = summary(per0, "CHUAN", log0)
    hs, hist = tune(taken)
    W("econ_tune_log.csv", hist)
    hs = {b: round(hs[b], 1) for b in range(8)}
    W("cuong_hoa_bac.csv", [dict(bac=b, he_so_phi_x10=int(round(hs[b] * 10)), he_so_cu_x10=(b + 1) * 10,
                                 ghi_chu="phí cường hóa = phi_x_bac_cong_1 × he_so_phi_x10 / 10 (v9 thay công thức × (bậc+1), mô phỏng kinh tế file 41)") for b in range(8)])
    allsum, alllog = [], []
    for a in ARCH:
        lg, pr = simulate(a, hs, taken)
        allsum += summary(pr, a, lg); alllog += lg
    W("econ_sim.csv", allsum)
    W("econ_sim_ngay.csv", alllog)
    W("econ_truoc_chinh.csv", before)
    # kiểm tra luật giá thuốc ≤ 15% thu nhập giờ
    pot = [dict(canh_gioi=R_TEN[R], thuoc_moi_gio=round(potion_cost_per_hour(R)), thu_nhap_gio=INCOME[R],
                ty_le=round(potion_cost_per_hour(R) / INCOME[R], 3),
                ty_le_can_chien_max=round(potion_cost_per_hour(R, TAKEN[f"max{R}"]) / INCOME[R], 3)) for R in range(1, 8)]
    W("econ_thuoc.csv", pot)
    return hs, allsum, before


if __name__ == "__main__":
    hs, s, b = run()
    print("hệ số phí:", hs)
    for r in b: print("TRƯỚC", r["canh_gioi"], r["ty_le_ra_vao"], "CH", r["cuong_hoa_dat"], "/", r["cuong_hoa_khuyen"], "tồn", r["ton_cuoi_ngay_thu_nhap"])
    for r in s: print(r["arch"], r["canh_gioi"], r["so_ngay"], "ra/vào", r["ty_le_ra_vao"], "CH", r["cuong_hoa_dat"], "/", r["cuong_hoa_khuyen"], "hệ đạo", r["he_dao_cap"], "tồn(ngày)", r["ton_cuoi_ngay_thu_nhap"], "thuốc%", r["thuoc_pct"], "CH%", r["cuong_hoa_pct"])
