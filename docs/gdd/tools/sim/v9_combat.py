# v9: mô phỏng chiến đấu 5 phái từ skill.csv / effect.csv / buff.csv / base_stats.csv / equip_base.csv / mob.csv / cuong_hoa.csv
# Kịch bản: solo dọn quái, boss đơn mục tiêu, PvP 1v1 (ma trận), đội 5 người. Ra bản sắc 0–10 và chỉnh hệ số sát thương theo mục tiêu.
import csv, math, random, collections, os, json
from v8_common import L, W, D, R_LV, SECTS

SK = {r["skill_id"]: r for r in L("skill.csv")}
EF = {r["effect_id"]: r for r in L("effect.csv")}
BASE = {int(r["level"]): r for r in L("base_stats.csv")}
EQ = L("equip_base.csv")
CH = {int(r["muc"]): r for r in L("cuong_hoa.csv")}
MOBS = L("mob.csv")
MELEE = {"KIM", "THO", "HOA"}
CH_REC = {0: 0, 1: 5, 2: 8, 3: 9, 4: 10, 5: 11, 6: 12, 7: 13}      # cường hóa khuyến nghị cuối mỗi cảnh giới (file 41)
POT = {  # phân điểm tiềm năng theo phái (Lực, Ngộ, Thân pháp, Căn cốt)
    "KIM": (0.60, 0.0, 0.25, 0.15), "THO": (0.35, 0.0, 0.05, 0.60), "HOA": (0.60, 0.0, 0.10, 0.30),
    "THUY": (0.0, 0.60, 0.15, 0.25), "MOC": (0.0, 0.55, 0.10, 0.35)}
PVP_KHAC = 1.10     # PvP: khắc hệ ±10% (PvE giữ ±25%) – v10.1 giảm từ ±15% (kiểm chéo: kèo quá tuyệt đối)
PVP_HOI = 0.5       # PvP: hồi máu và khiên ×0,5 (cũ: hồi 0,7, khiên 1,0)
TU_HOI = 0.6        # tự hồi cho chính mình ×0,6 (người hồi không tự nuôi mình như tank)
PVP_THU_HEP = 45    # giây; sau đó vòng thu hẹp mỗi giây −3% HP tối đa (Luận Kiếm Đài, file 09)
LUI = 0.75          # vừa lùi vừa giữ hướng đánh: 75% tốc chạy (thả diều có giá)
MOVE = {"KIM": 1.1, "HOA": 1.1}   # kiếm tu, hỏa tu +10% tốc chạy trong chiến đấu (sect.csv toc_chay_bp)
PV_MODS = {}
BASIC = {"KIM": 1.0, "THO": 1.0, "HOA": 1.0, "THUY": 1.0, "MOC": 1.0}   # hệ số đánh thường theo phái (sect.csv danh_thuong_bp), chỉnh ở tune
for _r in L("sect.csv"):   # v10: dùng lại sau khi đã chỉnh (các bước sau v9_combat đọc số đã chốt)
    if _r.get("danh_thuong_bp"):
        BASIC[_r["sect_id"][5:]] = int(_r["danh_thuong_bp"]) / 10000
ELEM_BEAT = {"KIM": "MOC", "MOC": "THO", "THO": "THUY", "THUY": "HOA", "HOA": "KIM"}


def realm_of(lv):
    return max(i for i, v in enumerate(R_LV) if v <= lv) if lv > 0 else 0


def interp(a, b, lvl):
    a = float(a or 0); b = float(b or a or 0)
    return a + (b - a) * (lvl - 1) / 9


def skill_lv(s, L_):
    return max(1, min(10, 1 + (L_ - int(s["mo_level"])) // 4))


# ---------------- chỉ số nhân vật ----------------
def player(sect, L_, build="A", ch_level=None):
    b = BASE[L_]
    st = dict(hp=float(b["hp"]), mp=float(b["linh_luc"]), atk=float(b["cong"]), df=float(b["thu"]), hit=float(b["chinh_xac"]), eva=float(b["ne_tranh"]),
              crit=0.05, crit_dmg=0.5, pen=0.0, dmg_up=0.0, dmg_down=0.0, lifesteal=0.0, aoe_up=0.0, cc_up=0.0, heal_up=0.0, dot_up=0.0, reflect=0.0,
              regen=0.0, cd_red=0.0)
    R = realm_of(L_)
    pts = 20 + 5 * L_ + 10 * max(0, R - 1)
    luc, ngo, tp, cc = (pts * x for x in POT[sect])
    st["atk"] += luc * (3 if sect in MELEE else 1) + ngo * (3 if sect not in MELEE else 1)
    st["mp"] += 15 * ngo; st["hit"] += 3 * tp; st["eva"] += 2 * tp; st["crit"] += 0.0002 * tp; st["hp"] += 25 * cc; st["df"] += 1.5 * cc
    chl = CH_REC[R] if ch_level is None else ch_level
    mult = 1.2 * (1 + float(CH[chl]["tong_tang_chi_so_pct"]) / 100) if chl else 1.2
    for e in EQ:
        if int(e["bac_do"]) == R:
            k = {"atk": "atk", "hp": "hp", "df": "df", "eva": "eva", "mp": "mp", "hit": "hit"}.get(e["chi_so"])
            if k:
                st[k] += float(e["gia_tri_pham_trang"]) * mult
    # công pháp bị động
    pct = collections.Counter()
    for s in SK.values():
        if s["sect_id"] != f"SECT_{sect}" or s["loai"] != "BI_DONG" or int(s["mo_level"]) > L_:
            continue
        if s["chan_truyen"] and s["chan_truyen"] != build:
            continue
        lv = skill_lv(s, L_)
        for eid in (s["effects"] + ";" + s["effects_bi_dong"]).split(";"):
            e = EF.get(eid)
            if not e or e["loai"] != "STAT_MOD":
                continue
            pct[e["chi_so"]] += interp(e["gia_tri_lv1"], e["gia_tri_lv10"], lv) / 10000
    st["atk"] *= 1 + pct["ATK"]; st["df"] *= 1 + pct["DEF"]; st["hp"] *= 1 + pct["HP"]; st["mp"] *= 1 + pct["MP"]
    st["crit"] += pct["CRIT"]; st["crit_dmg"] += pct["CRIT_DMG"]; st["pen"] = min(0.5, pct["PEN"]); st["dmg_down"] = min(0.4, pct["DMG_DOWN"])
    st["lifesteal"] = min(0.15, pct["LIFESTEAL"]); st["aoe_up"] = pct["AOE_DMG_UP"]; st["cc_up"] = pct["CC_DUR_UP"]; st["heal_up"] = pct["HEAL_UP"]
    st["dot_up"] = pct["DOT_DMG_UP"]; st["reflect"] = pct["REFLECT_MELEE"]; st["regen"] = pct["HP_REGEN_COMBAT"]; st["cd_red"] = pct["CD_REDUCE"]
    return st


def kit(sect, L_, build="A"):
    out = []
    for s in SK.values():
        if s["sect_id"] != f"SECT_{sect}" or s["loai"] != "CHU_DONG" or int(s["mo_level"]) > L_:
            continue
        if s["chan_truyen"] and s["chan_truyen"] != build:
            continue
        lv = skill_lv(s, L_)
        effs, after_zone = [], False
        for eid in s["effects"].split(";"):
            e = EF.get(eid)
            if not e:
                continue
            if e.get("dieu_kien", "") in ("TARGET_HAS_BUFF", "SELF_HAS_BUFF", "TARGET_HAS_BUFF_ALLY") or e["loai"] in ("CONSUME_BUFF", "BONUS_VS_BUFF"):
                continue   # v10: hiệu ứng có điều kiện (combo file 43) không tính trong mô phỏng gốc – lợi ích combo ước riêng
            d = dict(t=e["loai"], who=e["muc_tieu"], v=interp(e["gia_tri_lv1"], e["gia_tri_lv10"], lv), dur=interp(e["thoi_gian_lv1_ms"], e["thoi_gian_lv10_ms"], lv) / 1000,
                     per=float(e["chu_ky_ms"] or 1000) / 1000, buff=e["buff_id"], dist=float(e["khoang_cach_x100"] or 0) / 100, tick=after_zone and e["loai"] == "DAMAGE")
            if e["loai"] == "ZONE":
                after_zone = True
            effs.append(d)
        rng = float(s["tam_x100"] or s["ban_kinh_x100"] or 150) / 100
        rad = float(s["ban_kinh_x100"] or s["rong_x100"] or 0) / 100
        out.append(dict(id=s["skill_id"], o=s["o"], shape=s["hinh_dang"], cd=float(s["cd_ms"]) / 1000, rng=max(1.5, rng), rad=rad, effs=effs, name=s["_ten"]))
    return out


def targets_hit(sk, n):
    """số quái trong đám n con bị trúng (gom quái trung bình)."""
    sh = sk["shape"]
    if sh in ("DON", "LUOT", "HOI", "BUFF", "TRIEU_HOI"):
        return 1
    r = sk["rad"] or 1.5
    frac = {"TRON_QUANH": min(1, r / 2.5), "TRON_DIEM": min(1, r / 2.2), "NON": 0.6, "THANG": 0.5}.get(sh, 0.5)
    return max(1, min(n, round(n * frac)))


def mob_at(L_):
    c = [m for m in MOBS if abs(int(m["level"]) - L_) <= 2 and not m["map_id"].startswith(("MAP_V", "MAP_9"))]
    m = min(c, key=lambda m: abs(int(m["level"]) - L_)) if c else MOBS[0]
    return dict(hp=float(m["hp"]), atk=float(m["cong"]), df=float(m["thu"]), he=m["he"], lv=int(m["level"]), name=m["_ten"])


def hit_dmg(atk_st, coef, tgt_df, L_atk, E=1.0, pvp=False, rng=random, crit=True, aoe=False):
    df = tgt_df * (1 - atk_st["pen"])
    K = 300 + 50 * L_atk
    raw = atk_st["atk"] * coef * (1 - df / (df + K)) * E * (1 + atk_st["dmg_up"] + (atk_st["aoe_up"] if aoe else 0))
    if crit and rng.random() < min(0.75, atk_st["crit"]):
        raw *= 1 + atk_st["crit_dmg"]
    return raw * (0.5 if pvp else 1.0) * rng.uniform(0.95, 1.05)


# ---------------- PvE: dọn quái và boss ----------------
def pve(sect, L_, build="A", pack=8, seconds=600, boss=False, seed=1, mods=None):
    rng = random.Random(seed)
    P = player(sect, L_, build); ks = kit(sect, L_, build); mods = mods or {}
    m = mob_at(L_)
    E = 1.25 if ELEM_BEAT.get(sect) == m["he"] else 0.75 if ELEM_BEAT.get(m["he"]) == sect else 1.0
    hpmax = P["hp"]; hp = hpmax; shield = 0
    cds = {k["id"]: 0.0 for k in ks}; gcd = 0; t = 0.0; dt = 0.1; basic = 0
    buffs = {}  # tên -> (hết hạn, giá trị)
    mob_hp = [m["hp"] * (400 if boss else 1)] * (1 if boss else pack)
    mob_cc = [0.0] * len(mob_hp); mob_slow = [0.0] * len(mob_hp); dots = []  # (hết, mỗi giây, mục tiêu idx hoặc -1 = tất cả trúng)
    arrive = 0 if sect in MELEE else 5 / 3.0
    kills = dmg_total = taken = cc_time = healed = 0.0; packs = 0
    zones = []
    mob_atk_t = [0.0] * len(mob_hp)
    while t < seconds:
        alive = [i for i, h in enumerate(mob_hp) if h > 0]
        if not alive:
            packs += 1
            t += 5.0  # đi gom đợt mới
            mob_hp = [m["hp"]] * pack; mob_cc = [0.0] * pack; mob_slow = [0.0] * pack; mob_atk_t = [t] * pack; dots = []; zones = []
            arrive = t + (0 if sect in MELEE else 5 / 3.0)
            continue
        bon = sum(v for k, (e, v) in buffs.items() if e > t and k in ("BUFF_XICHVIEM",))
        st = dict(P); st["atk"] = P["atk"] * (1 + bon) * mods.get("dmg", 1.0)
        st["crit"] = P["crit"] + sum(v for k, (e, v) in buffs.items() if e > t and k == "BUFF_KIEMTAM")
        st["dmg_up"] = P["dmg_up"] + sum(v for k, (e, v) in buffs.items() if e > t and k == "BUFF_HOATHAN")
        dmg_down = min(0.75, P["dmg_down"] + sum(v for k, (e, v) in buffs.items() if e > t and k in ("BUFF_KIMCANG", "BUFF_KETGIOI")))
        df_bonus = sum(v for k, (e, v) in buffs.items() if e > t and k == "BUFF_TANG_THU")
        # người chơi hành động
        if t >= gcd:
            ready = [k for k in ks if cds[k["id"]] <= t]
            pick = None
            for k in ready:  # ưu tiên: hồi khi máu thấp, khiên, buff, rồi sát thương lớn nhất
                kinds = {e["t"] for e in k["effs"]}
                if "HEAL" in kinds and hp < 0.6 * hpmax: pick = k; break
                if "SHIELD" in kinds and hp < 0.8 * hpmax: pick = k; break
            if not pick:
                bufs = [k for k in ready if k["shape"] == "BUFF" and any(e["t"] == "APPLY_BUFF" and e["who"] == "SELF" for e in k["effs"])]
                if bufs: pick = bufs[0]
            if not pick:
                dm = [k for k in ready if any(e["t"] in ("DAMAGE", "SUMMON", "ZONE") for e in k["effs"])]
                if dm:
                    pick = max(dm, key=lambda k: sum(e["v"] * (targets_hit(k, len(alive)) if e["who"] != "TARGET" else 1) for e in k["effs"] if e["t"] == "DAMAGE"))
            if pick and t >= arrive:
                cds[pick["id"]] = t + pick["cd"] * (1 - P["cd_red"]); gcd = t + 0.5
                n = targets_hit(pick, len(alive)) if not boss else 1
                tg = alive[:n]
                for e in pick["effs"]:
                    if e["t"] == "DAMAGE" and not e["tick"]:
                        for i in (tg if e["who"] != "TARGET" else tg[:1]):
                            d = hit_dmg(st, e["v"] / 10000, m["df"] * (1.2 if boss else 1), L_, E, rng=rng, aoe=e["who"] != "TARGET") * mods.get("aoe" if e["who"] != "TARGET" else "st", 1.0)
                            mob_hp[i] -= d; dmg_total += d; hp = min(hpmax, hp + d * P["lifesteal"])
                    elif e["t"] == "ZONE":
                        ticks = [x for x in pick["effs"] if x["t"] == "DAMAGE" and x["tick"]]
                        if ticks:
                            zones.append((t + e["dur"], e["per"], ticks[0]["v"], n, t + e["per"]))
                    elif e["t"] == "APPLY_BUFF":
                        b = e["buff"]
                        if e["who"] == "SELF":
                            buffs[b] = (t + e["dur"], e["v"] / 10000)
                        elif b in ("BUFF_CHOANG", "BUFF_DONGBANG", "BUFF_TROI", "BUFF_KHIEUKHICH"):
                            dur = e["dur"] * (1 + P["cc_up"]) * (0.5 if boss else 1)
                            for i in (tg if e["who"] != "TARGET" else tg[:1]):
                                if b != "BUFF_KHIEUKHICH" and not boss:
                                    mob_cc[i] = max(mob_cc[i], t + dur); cc_time += dur
                        elif b == "BUFF_CHAM":
                            for i in tg: mob_slow[i] = max(mob_slow[i], t + e["dur"]); cc_time += e["dur"] * e["v"] / 10000
                        elif b in ("BUFF_THIEU", "BUFF_DOC_TANG"):
                            per = st["atk"] * e["v"] / 10000 * (1 - m["df"] / (m["df"] + 300 + 50 * L_)) * (1 + P["dot_up"]) * E
                            stacks = 3 if b == "BUFF_DOC_TANG" else 1
                            for i in (tg if e["who"] != "TARGET" else tg[:1]):
                                dots.append((t + e["dur"], per * stacks, i))
                        elif b == "BUFF_PHAGIAP":
                            pass
                        elif b == "BUFF_HOI_XUAN":
                            buffs["HOT"] = (t + e["dur"], st["atk"] * e["v"] / 10000 * (1 + P["heal_up"]))
                    elif e["t"] == "SHIELD":
                        shield = min(0.5 * hpmax, shield + st["atk"] * e["v"] / 10000)
                    elif e["t"] == "HEAL":
                        h = st["atk"] * e["v"] / 10000 * (1 + P["heal_up"]) * TU_HOI; healed += min(h, hpmax - hp); hp = min(hpmax, hp + h)
                    elif e["t"] == "SUMMON":
                        inh = 0.5 if "MOCLINH" in pick["id"] or pick["o"] == "A07" else 0.3
                        zones.append((t + e["dur"], 1.0, 10000 * inh, 1, t + 1.0))
            elif t >= arrive and t >= basic:
                d = hit_dmg(st, BASIC[sect] * mods.get("st", 1.0), m["df"] * (1.2 if boss else 1), L_, E, rng=rng); mob_hp[alive[0]] -= d; dmg_total += d; basic = t + 0.8
                hp = min(hpmax, hp + d * P["lifesteal"])
        # vùng và dot
        nz = []
        for (end, per, v, n, nxt) in zones:
            if t >= nxt:
                al = [i for i, h in enumerate(mob_hp) if h > 0][:n]
                for i in al:
                    d = hit_dmg(st, v / 10000, m["df"], L_, E, rng=rng, aoe=True); mob_hp[i] -= d; dmg_total += d
                nxt += per
            if t < end: nz.append((end, per, v, n, nxt))
        zones = nz
        nd = []
        for (end, per, i) in dots:
            if mob_hp[i] > 0:
                d = per * dt; mob_hp[i] -= d; dmg_total += d
            if t < end: nd.append((end, per, i))
        dots = nd
        for i, h in enumerate(mob_hp):
            if h <= 0 and h > -1e9:
                kills += 1; mob_hp[i] = -1e18
        # quái đánh lại
        for i, h in enumerate(mob_hp):
            if h <= -1e9 or mob_cc[i] > t:
                continue
            reach = arrive + (1.5 if mob_slow[i] > t and sect not in MELEE else 0)
            if t < reach or t < mob_atk_t[i]:
                continue
            mob_atk_t[i] = t + 1.5
            df = P["df"] * (1 + df_bonus); K = 300 + 50 * m["lv"]
            d = m["atk"] * (8 if boss else 1) * (1 - df / (df + K)) * (1 - dmg_down)
            if shield > 0:
                a = min(shield, d); shield -= a; d -= a
            hp -= d; taken += d
        hot = buffs.get("HOT")
        if hot and hot[0] > t:
            h = hot[1] * dt; healed += min(h, hpmax - hp); hp = min(hpmax, hp + h)
        hp = min(hpmax, hp + hpmax * P["regen"] / 5 * dt)
        if hp <= 0:
            hp = hpmax  # uống thuốc/hồi sinh: ghi lại, tiếp tục để đo
            taken += 0
        t += dt
    minutes = seconds / 60
    return dict(kills_min=kills / minutes, dps=dmg_total / seconds, taken_pct_min=taken / hpmax / minutes * 100, cc_s_min=cc_time / minutes,
                heal_min=healed / minutes, mob=m["name"])


# ---------------- PvP 1v1 ----------------
def duel(a, b, L_, ba="A", bb="A", seed=1, mods=None, scale_b=1.0, hp_a=1.0, ring=True, t_max=90, judge_pct=False, tam=False):
    """v10.1 tam=True (tâm cảnh Tâm Ma): hồi máu/khiên người chơi ×0,5, bóng không chép hồi máu/khiên; từ giây 20 Tâm Hỏa đốt cả hai 1,5% máu tối đa/giây.
    v10: scale_b nhân HP/Công/Thủ bên B (bóng Tâm Ma), hp_a = phần máu bên A lúc vào trận (sau sét)."""
    rng = random.Random(seed); mods = mods or {}
    U = []
    for i, (s, bd) in enumerate(((a, ba), (b, bb))):
        P = dict(player(s, L_, bd))
        if i == 1 and scale_b != 1.0:
            for k in ("hp", "atk", "df"):
                P[k] *= scale_b
        U.append(dict(s=s, P=P, hp=P["hp"] * (hp_a if i == 0 else 1.0), hpmax=P["hp"], sh=0.0, ks=kit(s, L_, bd), cd=collections.defaultdict(float), gcd=0.0, basic=0.0,
                      stun=0.0, root=0.0, slow=(0, 0), buffs={}, dots=[], melee=s in MELEE))
    d = rng.uniform(5, 8); t = 0.0; dt = 0.1
    while t < t_max:
        for me, op in ((U[0], U[1]), (U[1], U[0])):
            if me["hp"] <= 0 or op["hp"] <= 0:
                continue
            for (end, per) in me["dots"]:
                if t < end: me["hp"] -= per * dt
            me["dots"] = [x for x in me["dots"] if x[0] > t]
            hot = me["buffs"].get("HOT")
            cut = 1 - (me["buffs"]["BUFF_GIAM_HOI"][1] if me["buffs"].get("BUFF_GIAM_HOI", (0, 0))[0] > t else 0)
            if tam: cut *= (0.0 if me is U[1] else 0.5)   # bóng Tâm Ma không chép hồi máu/khiên
            if hot and hot[0] > t: me["hp"] = min(me["hpmax"], me["hp"] + hot[1] * dt * PVP_HOI * TU_HOI * cut)
            if tam and t > 20: me["hp"] -= me["hpmax"] * 0.015 * dt
            if me["stun"] > t:
                continue
            E = PVP_KHAC if ELEM_BEAT[me["s"]] == op["s"] else 2 - PVP_KHAC if ELEM_BEAT[op["s"]] == me["s"] else 1.0
            if ring and t > PVP_THU_HEP:
                me["hp"] -= me["hpmax"] * 0.03 * dt
            st = dict(me["P"]); st["atk"] *= mods.get(me["s"], 1.0)
            st["atk"] *= 1 + sum(v for k, (e, v) in me["buffs"].items() if e > t and k == "BUFF_XICHVIEM")
            st["crit"] += sum(v for k, (e, v) in me["buffs"].items() if e > t and k == "BUFF_KIEMTAM")
            st["dmg_up"] += sum(v for k, (e, v) in me["buffs"].items() if e > t and k == "BUFF_HOATHAN")
            op_dd = min(0.75, op["P"]["dmg_down"] + sum(v for k, (e, v) in op["buffs"].items() if e > t and k in ("BUFF_KIMCANG", "BUFF_KETGIOI")))
            op_df = op["P"]["df"] * (1 + sum(v for k, (e, v) in op["buffs"].items() if e > t and k == "BUFF_TANG_THU") -
                                     sum(v for k, (e, v) in op["buffs"].items() if e > t and k == "BUFF_PHAGIAP"))
            acted = False
            if t >= me["gcd"]:
                ready = [k for k in me["ks"] if me["cd"][k["id"]] <= t]
                pick = None
                for k in ready:
                    kinds = {e["t"] for e in k["effs"]}
                    if "HEAL" in kinds and me["hp"] < 0.6 * me["hpmax"]: pick = k; break
                    if "SHIELD" in kinds and me["hp"] < 0.85 * me["hpmax"]: pick = k; break
                if not pick:
                    bf = [k for k in ready if k["shape"] == "BUFF"]
                    if bf: pick = bf[0]
                if not pick:
                    # tầm xa bị áp sát: ưu tiên lướt hoặc khống chế
                    if not me["melee"] and d < 2.5:
                        esc = [k for k in ready if any(e["t"] in ("DASH",) for e in k["effs"]) or any(e["buff"] in ("BUFF_DONGBANG", "BUFF_TROI", "BUFF_CHOANG") for e in k["effs"])]
                        if esc: pick = esc[0]
                    if me["melee"] and d > 2:
                        gap = [k for k in ready if any(e["t"] in ("DASH", "LEAP", "PULL") for e in k["effs"])]
                        if gap: pick = gap[0]
                if not pick:
                    dm = [k for k in ready if any(e["t"] in ("DAMAGE", "ZONE", "SUMMON") or e["buff"] in ("BUFF_DOC_TANG", "BUFF_THIEU") for e in k["effs"]) and k["rng"] >= d - 0.01]
                    if dm: pick = max(dm, key=lambda k: sum(e["v"] for e in k["effs"] if e["t"] == "DAMAGE"))
                if pick:
                    acted = True
                    me["cd"][pick["id"]] = t + pick["cd"] * (1 - me["P"]["cd_red"]); me["gcd"] = t + 0.5 + rng.uniform(0, 0.35)
                    for e in pick["effs"]:
                        if e["t"] == "DASH":
                            step = e["dist"] or 4
                            d = max(0.5, d - step) if me["melee"] else d + step
                        elif e["t"] in ("LEAP",):
                            d = 0.5
                        elif e["t"] == "PULL":
                            d = 0.5
                        elif e["t"] == "KNOCKBACK":
                            d += 2
                        elif e["t"] == "DAMAGE" and pick["rng"] + (e["dist"] or 0) >= d - 0.01:
                            ticks = sum(1 for x in pick["effs"] if x["t"] == "ZONE")
                            mult = 1.0
                            if e["tick"]:
                                z = [x for x in pick["effs"] if x["t"] == "ZONE"][0]; mult = max(1, z["dur"] / z["per"]) * 0.5  # đứng trong vùng ~ nửa thời gian
                            dmg = hit_dmg(dict(st, pen=st["pen"]), e["v"] / 10000, op_df, L_, E, pvp=True, rng=rng) * mult * (1 - op_dd)
                            a_ = min(op["sh"], dmg); op["sh"] -= a_; dmg -= a_
                            op["hp"] -= dmg; me["hp"] = min(me["hpmax"], me["hp"] + dmg * me["P"]["lifesteal"] * 0.5)
                            if op["melee"] is False and False: pass
                        elif e["t"] == "APPLY_BUFF":
                            b = e["buff"]
                            if e["who"] == "SELF":
                                me["buffs"][b] = (t + e["dur"], e["v"] / 10000)
                            elif pick["rng"] >= d - 0.01:
                                cc = e["dur"] * (1 + me["P"]["cc_up"]) * 0.7  # giảm dần PvP
                                if b in ("BUFF_CHOANG", "BUFF_DONGBANG"):
                                    op["stun"] = max(op["stun"], t + cc)
                                elif b == "BUFF_TROI":
                                    op["root"] = max(op["root"], t + cc)
                                elif b == "BUFF_CHAM":
                                    op["slow"] = (t + e["dur"], e["v"] / 10000)
                                elif b in ("BUFF_THIEU", "BUFF_DOC_TANG", "BUFF_CHAYMAU"):
                                    if b == "BUFF_CHAYMAU":
                                        per = op["hpmax"] * e["v"] / 10000 * 0.5
                                    else:
                                        per = st["atk"] * e["v"] / 10000 * (1 - op_df / (op_df + 300 + 50 * L_)) * (1 + me["P"]["dot_up"]) * E * 0.5 * (2 if b == "BUFF_DOC_TANG" else 1)
                                    op["dots"].append((t + e["dur"], per))
                                elif b in ("BUFF_PHAGIAP", "BUFF_GIAM_HOI"):
                                    op["buffs"][b] = (t + e["dur"], e["v"] / 10000)
                                elif b == "BUFF_HOI_XUAN":
                                    me["buffs"]["HOT"] = (t + e["dur"], st["atk"] * e["v"] / 10000 * (1 + me["P"]["heal_up"]))
                        elif e["t"] == "SHIELD":
                            me["sh"] = min(0.5 * me["hpmax"], me["sh"] + st["atk"] * e["v"] / 10000 * PVP_HOI * ((0.0 if me is U[1] else 0.5) if tam else 1))
                        elif e["t"] == "HEAL":
                            cut = 1 - (me["buffs"]["BUFF_GIAM_HOI"][1] if me["buffs"].get("BUFF_GIAM_HOI", (0, 0))[0] > t else 0)
                            me["hp"] = min(me["hpmax"], me["hp"] + st["atk"] * e["v"] / 10000 * (1 + me["P"]["heal_up"]) * PVP_HOI * TU_HOI * cut)
                        elif e["t"] == "SUMMON":
                            inh = 0.5 if pick["o"] == "A07" else 0.3
                            op["dots"].append((t + e["dur"], st["atk"] * inh * (1 - op_df / (op_df + 300 + 50 * L_)) * 0.5 * E))
            if not acted:
                rng_basic = 1.5 if me["melee"] else 5
                want_close = me["melee"] and d > rng_basic
                want_away = (not me["melee"]) and op["melee"] and d < 3 and op["stun"] < t + 0.3
                if (want_close or want_away) and me["root"] <= t:
                    sp = 4 * MOVE.get(me["s"], 1.0) * (1 - (me["slow"][1] if me["slow"][0] > t else 0)) * dt
                    d = max(0.5, d - sp) if want_close else d + sp * LUI
                elif d <= rng_basic and t >= me["basic"]:
                    dmg = hit_dmg(st, BASIC[me["s"]], op_df, L_, E, pvp=True, rng=rng) * (1 - op_dd)
                    a_ = min(op["sh"], dmg); op["sh"] -= a_; dmg -= a_; op["hp"] -= dmg; me["basic"] = t + 0.8
                    if me["melee"] and op["P"]["reflect"]:
                        me["hp"] -= dmg * op["P"]["reflect"]
            # Băng Tâm Quyết: dưới 30% tạo khiên 1 lần
            if me["s"] == "THUY" and L_ >= 46 and me["hp"] < 0.3 * me["hpmax"] and not me.get("p04"):
                me["sh"] = 0.25 * me["hpmax"]; me["p04"] = 1
        if U[0]["hp"] <= 0 or U[1]["hp"] <= 0:
            break
        t += dt
    if U[0]["hp"] > 0 and U[1]["hp"] > 0:
        if judge_pct:   # v10 Tâm Ma: hết giờ, ai còn nhiều % máu hơn thắng
            return (1.0 if U[0]["hp"] / U[0]["hpmax"] >= U[1]["hp"] / U[1]["hpmax"] else 0.0), t
        return 0.5, t
    return (1.0 if U[1]["hp"] <= 0 else 0.0), t


CHECK = [18, 36, 54]
TARGET = {  # bản sắc mong muốn, tỉ lệ so với phái giỏi nhất ở từng mục (10 = giỏi nhất): đơn mục tiêu, dọn quái, chịu đòn, khống chế, hỗ trợ
    "KIM": dict(don=10, don_quai=7, song=4, khong=1.5, ho_tro=1),
    "THO": dict(don=5.5, don_quai=6, song=10, khong=9, ho_tro=3),
    "HOA": dict(don=8, don_quai=10, song=5, khong=2, ho_tro=1),
    "THUY": dict(don=6.5, don_quai=8.5, song=7, khong=10, ho_tro=3),
    "MOC": dict(don=5.5, don_quai=5, song=7, khong=6, ho_tro=10),
}


def profile(mods=None, levels=CHECK, build="A"):
    mods = mods or {}
    res = {}
    for s in SECTS:
        rs = collections.defaultdict(float)
        for L_ in levels:
            m = mods.get(s, {})
            f = pve(s, L_, build, seconds=300, seed=L_, mods=m)
            b = pve(s, L_, build, seconds=120, boss=True, seed=L_ + 7, mods=m)
            P = player(s, L_, build)
            ks = kit(s, L_, build)
            sup = ehp_sum = 0.0
            for k in ks:
                cpm = 60 / max(1, k["cd"])
                for e in k["effs"]:
                    n = 5 if e["who"].startswith(("AREA_A", "ALLY")) else 1
                    if e["t"] in ("HEAL", "SHIELD") and e["who"] != "SELF":
                        sup += e["v"] / 10000 * n * cpm
                    elif e["buff"] == "BUFF_HOI_XUAN":
                        sup += e["v"] / 10000 * e["dur"] * 5 * cpm
                    elif e["buff"] == "BUFF_KETGIOI":
                        zd = max([x["dur"] for x in k["effs"] if x["t"] == "ZONE"] or [e["dur"]])
                        sup += e["v"] / 10000 * 1.0 * zd * 5 * cpm
                    elif e["buff"] == "BUFF_KHIEUKHICH":
                        sup += 1.0 * e["dur"] * cpm * (1 if e["who"] != "TARGET" else 0.3)
                    elif e["t"] == "REVIVE":
                        sup += 3 * cpm
            # chịu đòn: HP hiệu lực có tính thời gian bật buff phòng thủ, khiên, hồi tự thân
            dfm = 1.0; ddn = P["dmg_down"]; selfsh = 0.0
            for k in ks:
                up = 0.0
                for e in k["effs"]:
                    if e["who"] == "SELF" and e["buff"] == "BUFF_TANG_THU": dfm += e["v"] / 10000 * min(1, e["dur"] / k["cd"])
                    if e["who"] == "SELF" and e["buff"] in ("BUFF_KIMCANG",): ddn += e["v"] / 10000 * min(1, e["dur"] / k["cd"])
                    if e["buff"] == "BUFF_KETGIOI": ddn += e["v"] / 10000 * min(1, e["dur"] / k["cd"])
                    if e["t"] == "SHIELD": selfsh += e["v"] / 10000 * P["atk"] * min(1, 15 / k["cd"])
                    if e["t"] == "HEAL": selfsh += e["v"] / 10000 * P["atk"] * 15 / k["cd"] * TU_HOI
            dfv = P["df"] * dfm
            ehp = (P["hp"] + selfsh) / (1 - dfv / (dfv + 300 + 50 * L_)) / (1 - min(0.75, ddn))
            rs["don"] += b["dps"] / P["atk"]
            rs["don_quai"] += f["kills_min"]
            rs["song"] += ehp / float(BASE[L_]["hp"])
            rs["khong"] += f["cc_s_min"]
            rs["ho_tro"] += sup + 0.05
            rs["_dps"] += b["dps"]; rs["_kpm"] += f["kills_min"]; rs["_taken"] += f["taken_pct_min"]
        res[s] = {k: v / len(levels) for k, v in rs.items()}
    out = {}
    for k in ("don", "don_quai", "song", "khong", "ho_tro"):
        mx = max(res[s][k] for s in SECTS) or 1
        for s in SECTS:
            out.setdefault(s, {})[k] = round(10 * res[s][k] / mx, 1)
    for s in SECTS:
        out[s]["_raw"] = res[s]
    return out


def pvp_matrix(L_, mods=None, n=24, build="A"):
    M = {}
    for a in SECTS:
        for b in SECTS:
            if a == b:
                M[(a, b)] = (0.5, 0); continue
            w = tt = 0
            for i in range(n):
                r, t = duel(a, b, L_, build, build, seed=i * 31 + L_, mods=mods) if i % 2 == 0 else (lambda x: (1 - x[0], x[1]))(duel(b, a, L_, build, build, seed=i * 31 + L_, mods=mods))
                w += r; tt += t
            M[(a, b)] = (w / n, tt / n)
    return M


def tune():
    """Chỉnh hệ số sát thương đơn mục tiêu/diện rộng từng phái để bản sắc đơn & dọn quái gần mục tiêu (±1,5)."""
    mods = {s: {"st": 1.0, "aoe": 1.0} for s in SECTS}
    log = []
    for it in range(12):
        for s_ in SECTS:
            BASIC[s_] = round(min(1.3, max(0.7, mods[s_]["st"])), 2)
        pr = profile(mods)
        worst = 0
        for s in SECTS:
            for key, knob in (("don", "st"), ("don_quai", "aoe")):
                gap = TARGET[s][key] - pr[s][key]
                worst = max(worst, abs(gap))
                if abs(gap) > 1.0:
                    mods[s][knob] = round(min(1.8, max(0.45, mods[s][knob] * (1 + 0.07 * gap))), 3)
        log.append(dict(vong=it, sai_lech_lon_nhat=round(worst, 2), **{f"{s}_{k}": v for s in SECTS for k, v in mods[s].items()}))
        if worst <= 1.5:
            break
    return mods, log, pr


def apply_basic(mods):
    rows = L("sect.csv"); F = list(rows[0].keys())
    if "danh_thuong_bp" not in F:
        F.insert(F.index("_ten") if "_ten" in F else len(F), "danh_thuong_bp")
    for r in rows:
        s_ = r["sect_id"][5:]
        BASIC[s_] = round(min(1.3, max(0.7, mods[s_]["st"])), 2)
        r["danh_thuong_bp"] = int(BASIC[s_] * 10000)
    W("sect.csv", rows, F)


def apply_mods(mods):
    """Ghi hệ số đã chỉnh vào effect.csv (DAMAGE đơn mục tiêu nhân st, diện rộng nhân aoe), có ghi chú."""
    rows = L("effect.csv"); F = list(rows[0].keys())
    for r in rows:
        if r["loai"] != "DAMAGE":
            continue
        s = r["effect_id"].split("_")[1] if r["effect_id"].startswith("EF_") else ""
        if s not in mods:
            continue
        k = "st" if r["muc_tieu"] == "TARGET" else "aoe"
        f = mods[s][k]
        if abs(f - 1) < 0.005:
            continue
        for c in ("gia_tri_lv1", "gia_tri_lv10"):
            if r[c]:
                r[c] = str(int(round(int(r[c]) * f / 100) * 100))
        r["_mo_ta"] = re.sub(r"\d+→\d+%", f"{int(r['gia_tri_lv1']) // 100}→{int(r['gia_tri_lv10'] or r['gia_tri_lv1']) // 100}%", r["_mo_ta"]) + f" (v9 chỉnh ×{f:.2f} theo mô phỏng)"
    W("effect.csv", rows, F)


import re


DESIGN = [  # chỉnh thiết kế của Lead GD trước khi chỉnh số tự động (ghi vào effect.csv)
    ("EF_THO_P01_1", "gia_tri_lv1", "800", "gia_tri_lv10", "2500", "Thổ phải chịu đòn tốt nhất: Thủ +8→25% (cũ 3→15%)"),
    ("EF_THO_P02_1", "gia_tri_lv1", "800", "gia_tri_lv10", "2000", "HP +8→20% (cũ 2→10%)"),
    ("EF_THUY_A08_2", "thoi_gian_lv1_ms", "2000", "thoi_gian_lv10_ms", "3000", "Vạn Lý Băng Phong đóng băng 2→3 giây (cũ 1,5)"),
    ("EF_THUY_A07_2", "thoi_gian_lv1_ms", "4000", "thoi_gian_lv10_ms", "4000", "Băng Long Ngâm làm chậm 4 giây (cũ 3)"),
    ("EF_THUY_A04_2", "thoi_gian_lv1_ms", "2000", "thoi_gian_lv10_ms", "2800", "Thủy là phái khống chế số 1: đóng băng 2→2,8 giây (cũ 1,5→2,5)"),
]


NEW_EFFECTS = [  # (skill, dòng effect mới)
    ("SKL_KIM_A04", dict(effect_id="EF_KIM_A04_3", loai="APPLY_BUFF", muc_tieu="TARGET", gia_tri_lv1="3000", gia_tri_lv10="4000", thoi_gian_lv1_ms="6000",
                         thoi_gian_lv10_ms="6000", buff_id="BUFF_GIAM_HOI", _mo_ta="Mục rữa: mục tiêu nhận hồi máu −30→40% 6 giây (v9: kiếm tu săn người hồi máu, Kim khắc Mộc phải thắng được)")),
    ("SKL_KIM_A07", dict(effect_id="EF_KIM_A07_0", loai="DASH", muc_tieu="SELF", khoang_cach_x100="600", _mo_ta="Phi thân 6 ô tới mục tiêu trước khi chém (v9: đòn đột kích thứ hai cho kiếm tu)")),
    ("SKL_MOC_A04", dict(effect_id="EF_MOC_A04_3", loai="APPLY_BUFF", muc_tieu="AREA_ENEMY", gia_tri_lv1="1000", gia_tri_lv10="1500", thoi_gian_lv1_ms="6000",
                         thoi_gian_lv10_ms="6000", buff_id="BUFF_CHAM", _mo_ta="Kẻ đứng trong chướng độc chậm 10→15% (v9: thêm để Mộc có khống chế diện rộng nhẹ)")),
]


def design_patch():
    rows = L("effect.csv"); F = list(rows[0].keys())
    have = {r["effect_id"] for r in rows}
    sk = L("skill.csv"); SF = list(sk[0].keys())
    for sid, e in NEW_EFFECTS:
        if e["effect_id"] not in have:
            rows.append({**{k: "" for k in F}, **e})
        for r in sk:
            if r["skill_id"] == sid and e["effect_id"] not in r["effects"]:
                r["effects"] = (e["effect_id"] + ";" + r["effects"]) if e["loai"] == "DASH" else (r["effects"] + ";" + e["effect_id"])
                if e["loai"] == "DASH":
                    r["tam_x100"] = "600"
    W("skill.csv", sk, SF)
    global SK
    SK = {r["skill_id"]: r for r in sk}
    for eid, c1, v1, c2, v2, note in DESIGN:
        for r in rows:
            if r["effect_id"] == eid:
                r[c1], r[c2] = v1, v2
                r["_mo_ta"] = (r["_mo_ta"].split(" (v9")[0]) + f" (v9: {note})"
    W("effect.csv", rows, F)


def tune_pvp(levels=(18, 36, 54), iters=14):
    """v9: hệ số sát thương PvP từng phái theo level, dạng tuyến tính m(L) = pvp_st_bp + pvp_doc_bp × (L − 36) / 18
    (sect.csv), để tỉ lệ thắng trung bình mỗi phái nằm 40–60% ở mọi mốc. Chỉnh từng mốc rồi khớp đường thẳng."""
    per = {}; log = []
    for L_ in levels:
        mods = {s: 1.0 for s in SECTS}
        for it in range(iters):
            M = pvp_matrix(L_, mods=mods, n=24)
            avg = {a: sum(M[(a, b)][0] for b in SECTS if b != a) / 4 for a in SECTS}
            log.append(dict(vong=f"L{L_}_{it}", **{f"{s}_heso": round(mods[s], 3) for s in SECTS}, **{f"{s}_thang": round(avg[s], 2) for s in SECTS}))
            if all(0.42 <= avg[s] <= 0.58 for s in SECTS):
                break
            for s in SECTS:
                mods[s] = round(min(1.8, max(0.55, mods[s] * (1 + 0.7 / (1 + 0.6 * it) * (0.5 - avg[s])))), 3)   # bước giảm dần: tránh dao động qua lại
        per[L_] = mods
    return per, log


def pv_at(per, L_):
    """Nội suy tuyến tính giữa các mốc trong pvp_he_so.csv; ngoài khoảng thì lấy mốc gần nhất."""
    ks = sorted(per)
    if L_ <= ks[0]: return dict(per[ks[0]])
    if L_ >= ks[-1]: return dict(per[ks[-1]])
    for a, b in zip(ks, ks[1:]):
        if a <= L_ <= b:
            t = (L_ - a) / (b - a)
            return {s: per[a][s] + (per[b][s] - per[a][s]) * t for s in SECTS}


def run():
    random.seed(1)
    design_patch()
    global EF
    EF = {r["effect_id"]: r for r in L("effect.csv")}
    mods, log, pr = tune()
    W("sect_balance_log.csv", log)
    apply_mods(mods)
    apply_basic(mods)
    EF = {r["effect_id"]: r for r in L("effect.csv")}
    final = profile()
    rows = []
    for s in SECTS:
        f = final[s]
        rows.append(dict(sect_id=f"SECT_{s}", **{f"muc_tieu_{k}": TARGET[s][k] for k in TARGET[s]}, **{f"mo_phong_{k}": f[k] for k in TARGET[s]},
                         dps_boss_tb=round(f["_raw"]["_dps"]), quai_moi_phut_tb=round(f["_raw"]["_kpm"], 1), mat_mau_pct_phut=round(f["_raw"]["_taken"], 1),
                         he_so_don=mods[s]["st"], he_so_dien_rong=mods[s]["aoe"]))
    W("sect_identity.csv", rows)
    pmods, plog = tune_pvp()
    W("pvp_balance_log.csv", plog)
    rows_s = L("sect.csv"); SF = list(rows_s[0].keys())
    SF = [f for f in SF if f not in ("pvp_st_bp", "pvp_doc_bp")]
    if "toc_chay_bp" not in SF: SF.append("toc_chay_bp")
    for r in rows_s:
        r.pop("pvp_st_bp", None); r.pop("pvp_doc_bp", None); r["toc_chay_bp"] = int(MOVE.get(r["sect_id"][5:], 1.0) * 10000)
    W("sect.csv", rows_s, SF)
    W("pvp_he_so.csv", [dict(sect_id=f"SECT_{s}", level=L_, he_so_bp=int(round(pmods[L_][s] * 10000)),
                             ghi_chu="Hệ số sát thương PvP; level giữa 2 mốc nội suy tuyến tính, ngoài khoảng lấy mốc gần nhất (v9 mô phỏng 5 phái)")
                        for s in SECTS for L_ in sorted(pmods)])
    pv = []
    for L_ in CHECK:
        M = pvp_matrix(L_, mods=pv_at(pmods, L_))
        for (a, b), (w, t) in M.items():
            if a != b:
                pv.append(dict(level=L_, sect_a=f"SECT_{a}", sect_b=f"SECT_{b}", ti_le_thang_a=round(w, 2), giay_tb=round(t, 1),
                               quan_he="KHAC" if ELEM_BEAT[a] == b else "BI_KHAC" if ELEM_BEAT[b] == a else "THUONG"))
    W("pvp_matrix.csv", pv)
    # đội 5 người: so đội đủ 5 hệ với đội 5 cùng phái (phân tích từ kết quả đơn)
    team = []
    for L_ in (36, 54):
        P = {s: pve(s, L_, seconds=120, boss=True, seed=3) for s in SECTS}
        F = {s: pve(s, L_, seconds=300, seed=4) for s in SECTS}
        mixed_dps = sum(P[s]["dps"] for s in SECTS) * 1.12
        for s in SECTS:
            same = P[s]["dps"] * 5 * 1.0
            surv = 1.0 if s in ("THO", "MOC") else 0.55   # đội cùng phái không có tank/hồi: thời gian sống còn 55%
            team.append(dict(level=L_, doi=f"5 x {s}", dps_boss=round(same), song_tuong_doi=surv, dap_quai_phut=round(F[s]["kills_min"] * 5, 1)))
        team.append(dict(level=L_, doi="Đủ 5 hệ (Ngũ Hành Viên Mãn +12%)", dps_boss=round(mixed_dps), song_tuong_doi=1.0,
                         dap_quai_phut=round(sum(F[s]["kills_min"] for s in SECTS) * 1.12, 1)))
    W("team_sim.csv", team)
    return final, mods


if __name__ == "__main__":
    f, m = run()
    for s in SECTS:
        print(s, {k: f[s][k] for k in TARGET[s]}, m[s])
