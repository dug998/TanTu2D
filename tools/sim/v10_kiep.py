# v10: mô phỏng Thiên Kiếp đúng công thức file 02 mục 3 (6 đợt sét, 12 thẻ, chuẩn bị) + đợt 7 Tâm Ma (đấu bóng của chính mình,
# dùng mô phỏng chiến đấu v9) + phẩm Kết Đan. Chỉnh k_R và hệ số Tâm Ma để: có chuẩn bị ≈ 70%, không chuẩn bị ≈ 20% (file 02 mục 3.2).
import random, collections
from v8_common import L, W, R_LV, R_TEN, SECTS
import v9_combat as C

CARDS = {r["the_id"]: r for r in L("thien_kiep_the.csv")}
NEW_CARDS = [  # thẻ mới chỉ xuất hiện ở kiếp có Tâm Ma
    dict(the_id="TK_13", loai="AN_TOAN", hiem="0", trong_so="12", gioi_han_loai="MOI_KIEP", gioi_han_so="2", can_ho_phap="0", cam_o_dot="", effects="EF_TK_13_1",
         icon="ICO_TK_13", _ten="Định Tâm"),
    dict(the_id="TK_14", loai="MAO_HIEM", hiem="1", trong_so="5", gioi_han_loai="MOI_KIEP", gioi_han_so="1", can_ho_phap="0", cam_o_dot="", effects="EF_TK_14_1;EF_TK_14_2",
         icon="ICO_TK_14", _ten="Ma Niệm"),
]
BOLTS = [1, 1, 2, 2, 3, 3]
PREP = dict(hp=0.06, heal=0.01, phu=1, khang=0.05)      # v10 (mô phỏng): Hộ Mạch +6% HP, Hộ Tâm 1%/đợt, Tị Lôi Phù 1 lá, linh mạch hoặc hộ pháp 5%
RAND = (0.6, 1.8)                                       # v10: ngẫu nhiên mỗi đợt rộng hơn (file 02 cũ 1,0–1,5) để may rủi có nghĩa
TM_VET = 0.3                                            # Tâm Ma mạnh thêm 30% × phần máu đã mất trong sét
PHAM = [(90, 1, 300), (80, 2, 250), (70, 3, 200), (60, 4, 150), (50, 5, 100), (40, 6, 75), (30, 7, 50), (15, 8, 25), (0, 9, 0)]  # % HP còn ≥, phẩm, HP +bp


def setup(R):
    """Người chơi ở tầng 9 cảnh giới trước (level = R_LV[R] - 1)."""
    L9 = R_LV[R] - 1
    hp_base = float(C.BASE[L9]["hp"])
    return L9, hp_base * 2.5


def draw4(rng, tm, used, wave):
    pool = [c for c in CARDS.values() if not (c["cam_o_dot"] and int(c["cam_o_dot"]) == wave) and c["the_id"] != "TK_04"]
    if tm:
        pool += [c for c in NEW_CARDS]
    pool = [c for c in pool if not (c["gioi_han_so"] and used[c["the_id"]] >= int(c["gioi_han_so"]))]
    out = []
    while len(out) < 4 and pool:
        tot = sum(int(c["trong_so"]) for c in pool)
        x = rng.uniform(0, tot)
        for c in pool:
            x -= int(c["trong_so"])
            if x <= 0:
                out.append(c); pool.remove(c); break
    if not any(c["loai"] == "AN_TOAN" for c in out):
        out[-1] = CARDS["TK_01"]
    return [c["the_id"] for c in out]


TMS = collections.defaultdict(lambda: 1.0)   # (phái, cảnh giới) →   # v10: hệ số bóng Tâm Ma riêng từng phái (gương của phái hồi máu/khống chế thắng dễ hơn phái bộc phát)


def kiep(sect, R, prep, k, g, tm_scale, rng, tm_seed, tm=True):
    """Trả (qua_set, qua_tam_ma, hp_con_pct_sau_set)."""
    L9, HPc = setup(R)
    P = C.player(sect, L9)
    hp0 = P["hp"]
    hpmax = hp0 * (1 + PREP["hp"] if prep else 1.0)
    hp = hpmax
    K = 300 + 50 * L9
    red = P["df"] / (P["df"] + K)
    khang = PREP["khang"] if prep else 0.0          # linh mạch + 2 người hộ pháp
    def_up = 0.0; block_next = 0; phu = PREP["phu"] if prep else 0; used = collections.Counter(); tm_down = 0.0; tm_up = 0.0
    for i in range(1, 7):
        # v10: sét theo HP tối đa gốc của chính người chơi, không qua Thủ → mọi phái độ kiếp ngang nhau, chỉ chuẩn bị và thẻ quyết định
        raw = hp0 * k * (1 + g) ** (i - 1) * rng.uniform(*RAND)
        nb = BOLTS[i - 1]
        per = raw / nb * (1 - def_up) * (1 - min(0.5, khang))
        if prep:
            hp = min(hpmax, hp + PREP["heal"] * hpmax)        # Hộ Tâm Đan
        exp_max = per * nb * 1.0
        hand = draw4(rng, tm and R >= 4, used, i)
        pr = []
        if hp - exp_max <= 0.05 * hpmax:
            pr = ["TK_02", "TK_05", "TK_01", "TK_09", "TK_03"]
        elif hp < 0.6 * hpmax:
            pr = ["TK_05", "TK_01", "TK_02", "TK_03", "TK_13"]
        else:
            pr = (["TK_13"] if tm and R >= 4 and i >= 4 else []) + ["TK_03", "TK_02", "TK_13", "TK_01", "TK_05"]
        pick = next((c for c in pr if c in hand), hand[0])
        used[pick] += 1
        if pick == "TK_01": hp = min(hpmax, hp + 0.08 * hpmax)
        elif pick == "TK_02": block_next += 1
        elif pick == "TK_03": def_up = min(0.16, def_up + 0.04)
        elif pick == "TK_05": hp = min(hpmax, hp + (0.10 if hp < 0.5 * hpmax else 0.03) * hpmax)
        elif pick == "TK_13": tm_down += 0.08
        elif pick == "TK_14": hp = min(hpmax, hp + 0.15 * hpmax); tm_up += 0.10
        elif pick == "TK_10": hp *= 0.9; def_up = min(0.3, def_up + 0.08)
        bolts = [per] * nb
        if block_next:
            bolts.pop(); block_next -= 1
        if phu and i >= 5 and bolts:                  # Tị Lôi Phù để dành cho 2 đợt cuối
            bolts.pop(); phu -= 1
        hp -= sum(bolts)
        if hp <= 0:
            return False, False, 0.0
    hp_pct = hp / hpmax * 100
    if not (tm and R >= 4):
        return True, True, hp_pct
    # v10: Tâm Ma đánh trong tâm cảnh với máu đầy; thân càng bị sét đánh nặng thì bóng càng mạnh
    m = max(0.3, tm_scale * TMS[(sect, R)] * (1 + TM_VET * (1 - hp / hpmax)) - tm_down + tm_up)
    w, _ = C.duel(sect, sect, L9, seed=tm_seed, scale_b=m, hp_a=1.0, ring=False, t_max=60, judge_pct=True)
    return True, w >= 1.0, hp_pct


def rate(R, prep, k, g, tm_scale, n=160, seed=7, tm=True, sects=SECTS):
    out = collections.Counter(); hps = []
    for s in sects:
        rng = random.Random(seed + SECTS.index(s) * 101)
        for j in range(n):
            a, b, h = kiep(s, R, prep, k, g, tm_scale, rng, tm_seed=j, tm=tm)
            out["set"] += a; out["qua"] += a and b; out["n"] += 1
            out[f"qua_{s}"] += a and b; out[f"n_{s}"] += 1
            if a:
                hps.append(h)
    return out, hps


TOP = [(1, 1), (2, 3), (3, 7), (4, 15), (5, 27), (6, 42), (7, 60), (8, 80), (9, 100)]   # phẩm: thuộc top x% người qua kiếp có chuẩn bị
BONUS = {1: 300, 2: 250, 3: 200, 4: 150, 5: 100, 6: 75, 7: 50, 8: 25, 9: 0}


def calib_pham(hs):
    """v10: ngưỡng % HP còn lại cho từng phẩm, lấy theo phân vị của người qua kiếp Kết Đan có chuẩn bị."""
    global PHAM
    xs = sorted(hs, reverse=True)
    PHAM = []
    for p, top in TOP:
        th = 0 if p == 9 else round(xs[min(len(xs) - 1, int(len(xs) * top / 100))], 1)
        PHAM.append((th, p, BONUS[p]))


def pham_of(h):
    return next(p for th, p, _ in PHAM if h >= th)


def run():
    tk = L("thien_kiep.csv"); F = list(tk[0].keys())
    for c in ("tam_ma", "tam_ma_hs_bp", "tam_ma_giay"):
        if c not in F: F.append(c)
    log, res, TMP = [], [], []
    for r in tk:
        R = int(r["den_realm"][-2:])
        k, g = int(r["k_R_bp"]) / 10000, int(r["g_R_bp"]) / 10000
        tm = R >= 4
        m = 0.75
        tgt_s = 0.83 if tm else 0.70
        lo, hi = 0.02, 4.0
        for it in range(16):                              # chia đôi k_R: tỉ lệ qua sét khi có chuẩn bị = mục tiêu
            k = (lo * hi) ** 0.5
            o1, _ = rate(R, True, k, g, m, n=50, tm=False)
            s1 = o1["set"] / o1["n"]
            log.append(dict(den_realm=r["den_realm"], buoc="k", vong=it, k_bp=round(k * 10000), qua_set_co_chuan_bi=round(s1, 3)))
            if abs(s1 - tgt_s) < 0.02:
                break
            lo, hi = (k, hi) if s1 > tgt_s else (lo, k)
        if tm:
            lo, hi = 0.3, 1.5
            for it in range(12):                          # chia đôi hệ số bóng: thắng Tâm Ma khi đã qua sét ≈ 86%
                m = (lo + hi) / 2
                o1, _ = rate(R, True, k, g, m, n=40)
                q = o1["qua"] / max(1, o1["set"])
                log.append(dict(den_realm=r["den_realm"], buoc="tam_ma", vong=it, tam_ma_hs=round(m, 3), thang_tam_ma=round(q, 3)))
                if abs(q - 0.87) < 0.025:
                    break
                lo, hi = (m, hi) if q > 0.87 else (lo, m)
            for sx in SECTS:                              # hệ số bóng riêng (phái, cảnh giới): gương phái hồi máu/khống chế dễ thắng hơn phái bộc phát
                lo2, hi2 = 0.4, 2.6
                for it in range(10):
                    TMS[(sx, R)] = (lo2 + hi2) / 2
                    o2, _ = rate(R, True, k, g, m, n=60, sects=[sx])
                    q2 = o2["qua"] / max(1, o2["set"])
                    log.append(dict(den_realm=r["den_realm"], buoc="tam_ma_" + sx, vong=it, tam_ma_hs=round(TMS[(sx, R)], 3), thang_tam_ma=round(q2, 3)))
                    if abs(q2 - 0.87) < 0.03:
                        break
                    lo2, hi2 = (TMS[(sx, R)], hi2) if q2 > 0.87 else (lo2, TMS[(sx, R)])
                TMP.append(dict(sect_id="SECT_" + sx, den_realm=r["den_realm"], he_so_bong_bp=int(round(TMS[(sx, R)] * 10000)),
                                ghi_chu="Nhân vào tam_ma_hs_bp của kiếp này; chỉnh bằng mô phỏng để mọi phái thắng Tâm Ma ≈ 87%"))
        o1, h1 = rate(R, True, k, g, m, n=160)
        o0, h0 = rate(R, False, k, g, m, n=160)
        r["k_R_bp"] = int(round(k * 10000))
        r["tam_ma"] = 1 if tm else 0
        r["tam_ma_hs_bp"] = int(round(m * 10000)) if tm else 0
        r["tam_ma_giay"] = 60 if tm else 0
        if R == 3:
            calib_pham(h1)
        ph = collections.Counter(pham_of(h) for h in h1)
        res.append(dict(den_realm=r["den_realm"], canh_gioi=R_TEN[R], k_R_bp=r["k_R_bp"], tam_ma_hs_bp=r["tam_ma_hs_bp"],
                        co_chuan_bi=round(o1["qua"] / o1["n"], 3), khong_chuan_bi=round(o0["qua"] / o0["n"], 3),
                        qua_set_co_chuan_bi=round(o1["set"] / o1["n"], 3), thang_tam_ma_khi_qua_set=round(o1["qua"] / max(1, o1["set"]), 3) if tm else "",
                        **{f"co_chuan_bi_{s}": round(o1[f"qua_{s}"] / o1[f"n_{s}"], 2) for s in SECTS},
                        hp_con_tb_pct=round(sum(h1) / max(1, len(h1)), 1),
                        **{f"pham_{p}_pct": (round(ph[p] / max(1, len(h1)) * 100, 1) if R == 3 else "") for p in range(1, 10)}))
    W("tam_ma_phai.csv", TMP)
    W("thien_kiep.csv", tk, F)
    th = L("thien_kiep_the.csv"); TF = list(th[0].keys())
    have = {x["the_id"] for x in th}
    for c in NEW_CARDS:
        if c["the_id"] not in have:
            th.append(c)
    W("thien_kiep_the.csv", th, TF)
    ef = L("effect.csv"); EFF = list(ef[0].keys()); have = {x["effect_id"] for x in ef}
    def E(**k):
        x = {f: "" for f in EFF}; x.update(k)
        if x["effect_id"] not in have: ef.append(x); have.add(x["effect_id"])
    E(effect_id="EF_TK_13_1", loai="STAT_MOD", muc_tieu="TAM_MA", chi_so="ALL_CORE", gia_tri_lv1=-800, gia_tri_lv10=-800, _mo_ta="v10 Định Tâm: bóng Tâm Ma −8% HP/Công/Thủ, tối đa 2 lần")
    E(effect_id="EF_TK_14_1", loai="HEAL_MAXHP", muc_tieu="SELF", gia_tri_lv1=1500, gia_tri_lv10=1500, _mo_ta="v10 Ma Niệm: hồi 15% HP tối đa ngay")
    E(effect_id="EF_TK_14_2", loai="STAT_MOD", muc_tieu="TAM_MA", chi_so="ALL_CORE", gia_tri_lv1=1000, gia_tri_lv10=1000, _mo_ta="v10 Ma Niệm: bóng Tâm Ma +10% HP/Công/Thủ")
    W("effect.csv", ef, EFF)
    W("ket_dan_pham.csv", [dict(pham=p, hp_con_pct_min=th_, thuong_hp_bp=b, thien_tuong_id=f"COS_TT_{p}" if p <= 3 else "",
                                thong_bao_server=1 if p == 1 else 0, tay_dan="1 lần, nhiệm vụ QST_TAYDAN ở Nguyên Anh") for th_, p, b in PHAM])
    W("kiep_sim.csv", res); W("kiep_tune_log.csv", log)
    ai = L("ai_profile.csv"); AF = list(ai[0].keys())
    if not any(a["ai_id"] == "AI_TAMMA" for a in ai):
        x = dict(ai[0]); x.update(ai_id="AI_TAMMA", chu_dong=1, _mo_ta="v10 Bóng Tâm Ma: dùng đúng thanh chiêu, chỉ số × thien_kiep.tam_ma_hs_bp và cách chọn chiêu của người chơi (bộ AI chung với Phân Thân, bot Luận Kiếm)")
        ai.append(x); W("ai_profile.csv", ai, AF)
    return res


if __name__ == "__main__":
    for r in run():
        print(r["canh_gioi"], r["k_R_bp"], r["tam_ma_hs_bp"], r["co_chuan_bi"], r["khong_chuan_bi"], r.get("thang_tam_ma_khi_qua_set"), r["hp_con_tb_pct"])
