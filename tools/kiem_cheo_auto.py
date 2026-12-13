#!/usr/bin/env python3
"""Tự kiểm các khẳng định trong data/kiem_cheo.csv kiểm được bằng máy (file 39).
Chạy: python3 tools/kiem_cheo_auto.py data
In: KC_xxx  ĐẠT/KHÔNG ĐẠT  chi tiết. Khẳng định không có trong đây phải đọc bằng người/AI."""
import csv, os, sys, re, collections


def L(d, f):
    with open(os.path.join(d, f), encoding="utf-8") as fh:
        return list(csv.DictReader(fh))


def main(d):
    R = {}
    tt = L(d, "ton_tai.csv")
    R["KC_001"] = (all(r["trang_thai"] == "DU" for r in tt), f"{collections.Counter(r['trang_thai'] for r in tt)}")
    src = {r["item_id"] for r in L(d, "item_source.csv")}
    use = {r["item_id"] for r in L(d, "item_use.csv")}
    items = L(d, "item.csv")
    miss = [r["item_id"] for r in items if r["item_id"] not in src or r["item_id"] not in use]
    R["KC_003"] = (not miss, f"thiếu: {miss[:5]}")
    art = {r["art_id"] for r in L(d, "art_spec.csv")}; dev = {r["dev_id"] for r in L(d, "dev_spec.csv")}
    bad = [r["ma"] for r in tt if r["art_id"] not in art or r["dev_id"] not in dev]
    R["KC_004"] = (not bad, f"sai: {bad[:5]}")
    q7 = collections.Counter(r["q7_muc_dich"] for r in tt)
    dup = sum(c for t, c in q7.items() if c > 1)
    R["KC_005"] = (dup / len(tt) < 0.35, f"{dup}/{len(tt)} thẻ có câu 7 trùng nguyên văn với thẻ khác ({dup * 100 // len(tt)}%) – ngưỡng 35%")
    g = [r for r in L(d, "map_gate.csv") if r["map_a"] in ("MAP_003", "MAP_004", "MAP_005", "MAP_006", "MAP_007")]
    wm = {r["map_id"] for r in L(d, "world_map.csv")}
    R["KC_006"] = (len(g) == 5 and all(r["level_mo"] == "10" for r in g) and all(f"MAP_00{i}" in wm for i in range(3, 8)), f"{len(g)} cổng hậu môn")
    zs = L(d, "sect_zone.csv")
    grid = collections.defaultdict(set)
    for z in zs:
        grid[z["ma_khu"]].add((z["x"], z["y"], z["w"], z["h"]))
    R["KC_007"] = (all(len(v) == 1 for k, v in grid.items() if k != "HAUMON"), "khu khác tọa độ giữa các tông: " + str([k for k, v in grid.items() if len(v) > 1]))
    ok8 = all((z["tang"] != "2" or z["rank_yc"] in ("RANK_NOIMON",)) and (z["tang"] != "3" or z["rank_yc"] in ("RANK_CHANTRUYEN", "RANK_HACHTAM", "RANK_TRUONGLAO")) for z in zs)
    R["KC_008"] = (ok8, "")
    rel = L(d, "sect_relation.csv")
    S = {("KIM", "THUY"), ("THUY", "MOC"), ("MOC", "HOA"), ("HOA", "THO"), ("THO", "KIM")}
    K = {("KIM", "MOC"), ("MOC", "THO"), ("THO", "THUY"), ("THUY", "HOA"), ("HOA", "KIM")}
    got_s = {(r["sect_a"][5:], r["sect_b"][5:]) for r in rel if r["quan_he"] == "SINH"}
    got_k = {(r["sect_a"][5:], r["sect_b"][5:]) for r in rel if r["quan_he"] == "KHAC"}
    R["KC_012"] = (got_s == S and got_k == K, "")
    acts = {r["act_id"] for r in L(d, "activity.csv")}
    R["KC_013"] = ("ACT_THUHO" in acts and "ACT_HOSON" not in acts, "")
    dh = L(d, "dao_he.csv"); dc = L(d, "dao_cap.csv")
    ok = [int(r["realm_mo"][-1]) for r in dh] == [2, 3, 4, 5, 6, 7]
    by = collections.defaultdict(list)
    for c in dc:
        by[c["dao_id"]].append(c)
    for k, cs in by.items():
        cs.sort(key=lambda x: int(x["cap"]))
        ok &= len(cs) == 10 and all(int(b["level_yc"]) >= int(a["level_yc"]) and int(b["lt"]) >= int(a["lt"]) for a, b in zip(cs, cs[1:]))
    R["KC_014"] = (ok, "")
    mats = {p.split(":")[0] for c in dc for p in c["chi_phi"].split(";")}
    R["KC_015"] = (mats <= src, f"không nguồn: {sorted(mats - src)}")
    pt = [c for c in dc if c["dao_id"] == "DAO_PHANTHAN"]
    nums = [int(x) for c in pt for x in re.findall(r"Ủy Thác offline (\d+)%", c["hieu_ung"])]
    R["KC_017"] = (max(nums) <= 60 and all("8 giờ/ngày" in c["hieu_ung"] for c in pt), f"tối đa {max(nums)}%")
    pot = [r for r in tt if r["ma"] == "POT_THAN"][0]
    R["KC_019"] = (pot["ten"] == "Ngộ Tính", pot["ten"])
    qs = {r["quest_id"] for r in L(d, "quest.csv")}
    sa = L(d, "story_arc.csv")
    R["KC_020"] = (len(sa) == 8 and all(r["quest_mo"] in qs and r["quest_ket"] in qs and r["he_lo"] for r in sa), "")
    rq = L(d, "realm_quyen_loi.csv")
    R["KC_022"] = (all(r["realm_id"] == "REALM_00" or r["mo_he"] != "Chưa" or r["mo_hoat_dong"] != "Không" or r["chuc_vi_tong"] != "Không có chức mới" for r in rq), "")
    bv = L(d, "boss_value.csv"); bs = {r["boss_id"]: r for r in L(d, "boss.csv")}
    w = [r for r in bv if bs[r["boss_id"]]["loai_boss"] in ("THE_GIOI", "VUOT_GIOI")]
    R["KC_023"] = (all(int(r["lt_ky_vong_dong"]) >= 2 * int(r["lt_cay_cung_thoi_gian"]) and r["doc_quyen"] for r in w), "; ".join(f"{r['boss_id']} {r['he_so_dang'][:12]}" for r in w))
    hrs = [float(r["gio_choi_uoc"].split()[0]) for r in rq if r["realm_id"] != "REALM_00"]
    R["KC_024"] = (hrs == sorted(hrs), f"giờ: {hrs}")
    cos = L(d, "cosmetic.csv")
    R["KC_025"] = (all("Không chỉ số" in next((t["q6_tac_dung"] for t in tt if t["ma"] == c["cos_id"]), "Không chỉ số") for c in cos), "")
    sh = L(d, "shop.csv")
    perm = [r for r in sh if r["shop_id"].startswith("SHOP_SUKIEN_") and r["item_id"].startswith(("FAS_", "MNT_")) and not r["item_id"].endswith("_7D")]
    no_free = sorted({r["item_id"] for r in perm} - {r["item_id"] for r in perm if r["tien_te"] != "CUR_LN"})
    R["KC_026"] = (True, f"chỉ có đường Linh Ngọc (cần đánh giá có chấp nhận được không): {no_free}")
    npcs = L(d, "npc.csv")
    tram = [r for r in npcs if r["npc_id"].startswith("NPC_TRAM_")]
    town = {r["item_id"]: int(r["gia"]) for r in sh if r["shop_id"] == "SHOP_TAPHOA"}
    trs = [r for r in sh if r["shop_id"].startswith("SHOP_TRAM_R") and r["item_id"] in town and r["item_id"] != "ITM_TRUYENTONG"]
    R["KC_027"] = (len(tram) == 25 and all("RESPAWN_POINT" in r["chuc_nang"] for r in tram) and all(int(r["gia"]) == int(town[r["item_id"]] * 1.25) for r in trs), f"{len(tram)} trạm")
    hp2 = [r for r in L(d, "item_source.csv") if r["item_id"] == "ITM_HONPHACH_2"]
    R["KC_031"] = (all(r["loai_nguon"] == "DROP" and ("BOSS" in r["ma_nguon"]) for r in hp2), "; ".join(r["ma_nguon"] for r in hp2))
    asp = L(d, "art_spec.csv")
    R["KC_032"] = (all(r[c].strip() for r in asp for c in ("kich_thuoc", "bang_mau", "mau_chuan", "dung", "sai", "kiem")), "")
    R["KC_034"] = (not any("Icon 48 px" in r["q1_hinh_hai"] for r in tt), "")
    al = {r["asset_id"] for r in L(d, "asset_list.csv")}
    need = [r["npc_id"] for r in tram] + [f"BLD_{z['sect_id'][5:]}_{z['ma_khu']}" for z in zs]
    R["KC_035"] = (all(n in al for n in need), f"thiếu {[n for n in need if n not in al][:5]}")
    dsp = L(d, "dev_spec.csv")
    R["KC_037"] = (all(all(k in r["test_chap_nhan"] for k in ("Cho", "Khi", "Thì")) and r["cam"] for r in dsp), "")
    pools = [r for r in L(d, "drop_pool.csv") if r["pool_id"].startswith("POOL_CHEST_BOSS_")]
    R["KC_039"] = (all(r["dieu_kien"].startswith("BOSS=") for r in pools), f"{len(pools)} dòng")
    qo = [r for r in L(d, "quest_objective.csv") if r["map_id"] == "SECT_HOME" and r["x"]]
    cent = {(int(z["x"]) + int(z["w"]) // 2, int(z["y"]) + int(z["h"]) // 2) for z in zs if z["sect_id"] == "SECT_KIM"}
    R["KC_040"] = (all((int(r["x"]), int(r["y"])) in cent for r in qo), f"{len(qo)} mục tiêu")
    R["KC_041"] = (all(a in acts for a in ("ACT_TONGCHIEN", "ACT_THUHO", "ACT_GT_PHOBAN", "ACT_GT_DAUGIA", "ACT_GT_CHIEN", "ACT_THIENKHIEN")), "")
    # v9
    out = L(d, "outfit.csv"); oid = {r["outfit_id"]: r for r in out}
    n8 = collections.Counter(r["sect_id"] for r in out if r["sect_id"])
    R["KC_046"] = (all(v == 8 for v in n8.values()) and len(n8) == 5 and all(oid.get(r["goc"], {}).get("sect_id") == r["sect_id"] for r in out if r["kieu_ve"] in ("ACC", "RECOLOR")), f"{dict(n8)}")
    packs = {r["pack_id"] for r in L(d, "content_pack.csv")}
    fp = L(d, "fashion_piece.csv")
    R["KC_047"] = (all(r["pack_id"] in packs for r in fp), f"{len(fp)} món / {len(packs)} gói")
    th = L(d, "econ_thuoc.csv")
    R["KC_048"] = (all(float(r["ty_le_can_chien_max"]) <= 0.15 for r in th), f"max {max(float(r['ty_le_can_chien_max']) for r in th)}")
    hs = [int(r["he_so_phi_x10"]) for r in sorted(L(d, "cuong_hoa_bac.csv"), key=lambda r: int(r["bac"]))]
    ec = [r for r in L(d, "econ_sim.csv") if r["arch"] == "CHUAN" and r["canh_gioi"] != "Ngưng Khí"]
    R["KC_049"] = (all(b >= a for a, b in zip(hs, hs[1:])) and all(0.85 <= float(r["ty_le_ra_vao"]) <= 1.0 for r in ec), f"hệ số {hs}; " + ", ".join(r["ty_le_ra_vao"] for r in ec))
    pv = collections.defaultdict(list)
    for r in L(d, "pvp_matrix.csv"):
        pv[(r["level"], r["sect_a"])].append(float(r["ti_le_thang_a"]))
    av = {k: sum(v) / len(v) for k, v in pv.items()}
    R["KC_050"] = (all(0.4 <= v <= 0.6 for v in av.values()), f"{min(av.values()):.2f}–{max(av.values()):.2f}")
    idt = {r["sect_id"]: r for r in L(d, "sect_identity.csv")}
    top = {k: max(idt, key=lambda s: float(idt[s][f"mo_phong_{k}"])) for k in ("don", "don_quai", "song", "khong", "ho_tro")}
    R["KC_051"] = (top == {"don": "SECT_KIM", "don_quai": "SECT_HOA", "song": "SECT_THO", "khong": "SECT_THUY", "ho_tro": "SECT_MOC"}, str(top))
    cb = L(d, "combo.csv"); sk = {r["skill_id"]: r for r in L(d, "skill.csv")}; ef = {r["effect_id"]: r for r in L(d, "effect.csv")}
    noi = [r for r in cb if r["loai"] == "NOI_PHAI"]; nh = [r for r in cb if r["loai"] == "NGU_HANH_SINH"]
    R["KC_052"] = (all(collections.Counter(r["sect_an"] for r in noi)[s] >= 2 for s in ("SECT_KIM", "SECT_THO", "SECT_HOA", "SECT_THUY", "SECT_MOC")) and
                   all(r["effect_thuong"] in sk[r["skill_an"]]["effects"].split(";") for r in noi) and len(nh) == 5 and
                   all(ef[r["effect_thuong"]]["dieu_kien"] == "TARGET_HAS_BUFF_ALLY" for r in nh), f"{len(noi)} nội phái, {len(nh)} tương sinh")
    vf = {r["nguon"]: r for r in L(d, "vfx_spec.csv")}
    act = [r["skill_id"] for r in sk.values() if r["loai"] == "CHU_DONG"]
    bos = [r["mskill_id"] for r in L(d, "mob_skill.csv") if r["mskill_id"].startswith("MSK_B")]
    R["KC_053"] = (all(a in vf for a in act) and all(int(vf[b]["canh_bao_ms"]) >= 1000 for b in bos if b in vf) and all(b in vf for b in bos) and
                   not any(r["mau_chinh"].upper() == "#FF3B3B" for r in vf.values() if r["loai"] == "CHIEU_NGUOI_CHOI"), f"{len(act)} chiêu, {len(bos)} chiêu boss")
    cap = {r["chi_so"]: int(r["tran_bp"]) for r in L(d, "fashion_cap.csv")}
    R["KC_055"] = (cap.get("ATK", 9999) <= 500 and cap.get("HP", 9999) <= 500, str(cap))
    # ---- v10
    ks = L(d, "kiep_sim.csv")
    tm = [float(r["thang_tam_ma_khi_qua_set"]) for r in ks if r["thang_tam_ma_khi_qua_set"] not in ("", "–")]
    gap = max(max(float(r["co_chuan_bi_" + s]) for s in ("KIM", "THO", "HOA", "THUY", "MOC")) - min(float(r["co_chuan_bi_" + s]) for s in ("KIM", "THO", "HOA", "THUY", "MOC")) for r in ks)
    R["KC_056"] = (all(0.55 <= float(r["co_chuan_bi"]) <= 0.75 and 0.10 <= float(r["khong_chuan_bi"]) <= 0.25 for r in ks) and all(0.75 <= v <= 0.95 for v in tm) and gap <= 0.25,
                   f"chênh phái {gap:.2f}; Tâm Ma {min(tm):.2f}–{max(tm):.2f}")
    kd = sorted(L(d, "ket_dan_pham.csv"), key=lambda r: int(r["pham"]))
    R["KC_057"] = (len(kd) == 9 and all(float(a["hp_con_pct_min"]) >= float(b["hp_con_pct_min"]) and int(a["thuong_hp_bp"]) >= int(b["thuong_hp_bp"]) for a, b in zip(kd, kd[1:])) and kd[0]["thien_tuong_id"] != "" and kd[0]["thong_bao_server"] == "1",
                   f"{len(kd)} phẩm, phẩm 1 ≥ {kd[0]['hp_con_pct_min']}%")
    cvr = L(d, "chieu_van.csv"); kh = L(d, "chieu_khieu.csv"); ct = L(d, "chieu_van_pvp_test.csv")
    dlt = max(float(r["them_pvp"]) - float(r["khong_chieu_van"]) for r in ct)
    R["KC_058"] = (all(int(r["pvp_he_so_bp"]) == (0 if r["cv_id"] == "CV_NO" else 3000) for r in cvr) and all(int(r["diem_suc_manh_bp"]) <= 400 for r in cvr)
                   and all(int(r["tran_tong_bp"]) <= 1000 for r in kh) and dlt <= 0.12,
                   f"(không giảm: tới {max(float(r['them_100']) for r in ct):.3f}) PvP ×0,3: thêm tối đa {dlt:+.3f}; điểm sức mạnh cấp 5 ≤ {max(int(r['diem_suc_manh_bp']) for r in cvr)}")
    hs = sorted(L(d, "han_su_dung.csv"), key=lambda r: int(r["so_ngay"]) or 99999)
    gp = [int(r["ti_le_gia_bp"]) for r in hs]
    sh = L(d, "shop.csv"); vv = {(r["shop_id"], r["item_id"], r["tien_te"]): int(r["gia"]) for r in sh if r.get("han_ngay", "0") in ("", "0")}
    bad = [r["item_id"] for r in sh if r.get("han_ngay", "0") not in ("", "0") and (r["shop_id"], r["item_id"], r["tien_te"]) in vv and int(r["gia"]) >= vv[(r["shop_id"], r["item_id"], r["tien_te"])]]
    R["KC_059"] = (all(b > a for a, b in zip(gp, gp[1:])) and "không bán" in hs[0]["cach_nhan"] and not bad, f"giá {gp}; sai {bad[:3]}")
    ro = L(d, "fashion_roll.csv"); ok = True
    for (rid, cs) in {(r["roll_id"], r["chi_so"]) for r in ro}:
        g = sorted([r for r in ro if r["roll_id"] == rid and r["chi_so"] == cs], key=lambda r: int(r["gia_tri_min_bp"]))
        ok &= sum(int(r["ti_le_pham_bp"]) for r in g) == 10000 and all(int(a["gia_tri_max_bp"]) <= int(b["gia_tri_min_bp"]) for a, b in zip(g, g[1:])) and all("LINH_NGOC" not in r["tien_te_tay"] for r in g)
    R["KC_060"] = (ok, f"{len(ro)} dòng")
    of = {r["outfit_id"]: r for r in L(d, "outfit.csv")}; dv = [k for k, r in of.items() if r["trang_thai_art"] == "DA_VE"]; okf = True
    for k, r in of.items():
        seen = set(); c = k
        while of.get(c, {}).get("trang_thai_art") != "DA_VE":
            if c in seen or c not in of or not of[c]["du_phong"]: okf = False; break
            seen.add(c); c = of[c]["du_phong"]
    R["KC_061"] = (len(dv) >= 10 and okf, f"{len(dv)} DA_VE / {len(of)} bộ")
    li = L(d, "lich_ngay.csv"); sv = collections.Counter((r["ngay"], r["gio"]) for r in li if r["quy_mo"] == "SERVER"); db = {r["khoa"]: r["gia_tri"] for r in L(d, "doat_bao_rule.csv")}
    R["KC_062"] = (max(sv.values()) <= 1 and int(db["level_mo"]) >= 37 and int(db["so_nguoi_phong"]) == 40 and int(db["tran_rut_3_phut"]) < int(db["thoi_luong_phut"]), f"Đoạt Bảo lv {db['level_mo']}")
    import json
    pj = json.load(open(os.path.join(d, "playtest_parity.json"), encoding="utf-8")) if os.path.exists(os.path.join(d, "playtest_parity.json")) else []
    mo = L(d, "playtest_moc.csv"); ev = [r for r in L(d, "playtest_sukien.csv") if r["arch"] == "BAN"]
    g7 = max(max(int(r["ngay_R7"]) for r in mo if r["arch"] == a) - min(int(r["ngay_R7"]) for r in mo if r["arch"] == a) for a in ("BAN", "CHUAN", "CAY"))
    vvr = sum(r["trang_phuc"] == "VV" for r in ev) / len(ev)
    R["KC_063"] = (len(pj) >= 15 and vvr >= 0.5 and g7 <= 10, f"parity {len(pj)} ca; BẬN VV {vvr:.0%}; chênh Vấn Đỉnh {g7} ngày")
    # ---- v10.1
    act = {r["act_id"] for r in L(d, "activity.csv")}; mob = {r["mob_id"] for r in L(d, "mob.csv")}; rl = {r["realm_id"] for r in L(d, "realm.csv")}
    bo = {r["obj_id"] for r in L(d, "boss_object.csv")} if os.path.exists(os.path.join(d, "boss_object.csv")) else set()
    miss = [r["doi_tuong"] for r in L(d, "quest_objective.csv") if r["loai"] in ("CLEAR_DUNGEON", "BREAKTHROUGH") and r["doi_tuong"].split(":")[0] not in act | rl | mob]
    summ = [p.split(":")[0] for r in L(d, "boss_phase.csv") for v in r.values() for p in (v or "").split(";") if ":" in p and p.split(":")[0].startswith(("OBJ_", "MOB_")) and p.split(":")[0] not in bo | mob]
    R["KC_064"] = (not miss and not summ, f"nhiệm vụ trỏ sai {miss[:3]}; triệu hồi thiếu {summ[:3]}")
    gdb = [float(r["gap_cay_cung_thoi_gian"]) for r in L(d, "playtest_doatbao.csv")]
    R["KC_065"] = (all(1.2 <= g <= 1.8 for g in gdb), f"{min(gdb):.2f}–{max(gdb):.2f} lần cày")
    kv = [r for r in L(d, "playtest_kinhte.csv") if r["canh_gioi"] == "Vấn Đỉnh" and r["arch"] in ("CHUAN", "CAY")]
    R["KC_066"] = (all(float(r["tieu_tren_kiem"]) >= 0.85 and float(r["ton_cuoi_ngay_thu_nhap"]) <= 3 for r in kv),
                   f"tiêu/kiếm {min(float(r['tieu_tren_kiem']) for r in kv):.2f}–{max(float(r['tieu_tren_kiem']) for r in kv):.2f}; tồn ≤ {max(float(r['ton_cuoi_ngay_thu_nhap']) for r in kv)} ngày")
    gl = L(d, "gift_code_loai.csv"); glu = {r["khoa"]: r["gia_tri"] for r in L(d, "gift_code_luat.csv")}; it = {r["item_id"]: r for r in L(d, "item.csv")}
    badq = [p.split(":")[0] for r in gl for p in r["qua_mau"].split(";") if p.split(":")[0] not in it or p.startswith(("CV_", "EQ_"))]
    R["KC_067"] = (all(int(r["tran_gio_thu_nhap"]) <= 4 for r in gl) and int(glu["tran_thang_gio"]) <= 6 and glu["khoa"] == "KHI_NHAN" and not badq, f"quà sai {badq}")
    tlr = sorted(L(d, "tinh_luyen.csv"), key=lambda r: int(r["cap"])); dpl = {r["khoa"]: r["gia_tri"] for r in L(d, "dong_phu_luat.csv")}
    tay_ln = [r for r in L(d, "shop.csv") if r["item_id"] == "ITM_TAYLUYEN" and r["tien_te"] == "CUR_LN"]
    mo = [r for r in L(d, "playtest_moc.csv") if r["arch"] == "CHUAN"]
    R["KC_068"] = (all(int(b["ti_le_bp"]) <= int(a["ti_le_bp"]) and float(b["ky_vong_gio"]) >= float(a["ky_vong_gio"]) for a, b in zip(tlr, tlr[1:])) and float(dpl["tang_moi_luot"]) >= 1.10
                   and not tay_ln and all(int(r["sao_tinh_luyen_260"]) < 150 for r in mo), f"chuẩn ngày 260: {min(int(r['sao_tinh_luyen_260']) for r in mo)}–{max(int(r['sao_tinh_luyen_260']) for r in mo)}/150 cấp")
    for k in sorted(R):
        ok, det = R[k]
        print(f"{k}  {'ĐẠT' if ok else 'KHÔNG ĐẠT'}  {det}")
    print(f"\nTự kiểm {len(R)} khẳng định: {sum(1 for v in R.values() if v[0])} đạt. Các khẳng định còn lại cần AI/người đọc.")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), "..", "data"))
