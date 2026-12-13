#!/usr/bin/env python3
"""Kiểm tra dữ liệu GDD v6 theo data/_schema.json.

Chạy:  python3 docs/gdd/tools/validate_data.py docs/gdd/data
Thoát mã 0 nếu không có LỖI (CẢNH BÁO không chặn). Mỗi lỗi ghi rõ: file, dòng, cột, giá trị, lý do.
Importer C# trong Game.Server phải kiểm tra đúng các luật này (file 32 mục 6).
"""
import csv, json, os, re, sys, collections

ID_RE = re.compile(r"^[A-Z][A-Za-z0-9_]*$")
errors, warns = [], []


def err(f, line, col, val, why):
    errors.append(f"LỖI  {f}:{line} [{col}] '{val}': {why}")


def warn(f, line, col, val, why):
    warns.append(f"CẢNH BÁO {f}:{line} [{col}] '{val}': {why}")


def load(path):
    with open(path, encoding="utf-8", newline="") as fh:
        raw = fh.read()
    if raw.startswith("﻿"):
        errors.append(f"LỖI  {os.path.basename(path)}: có BOM, phải là UTF-8 không BOM")
    if "\r\n" in raw:
        errors.append(f"LỖI  {os.path.basename(path)}: xuống dòng CRLF, phải là LF")
    return list(csv.DictReader(raw.splitlines()))


def main(data_dir):
    sch = json.load(open(os.path.join(data_dir, "_schema.json"), encoding="utf-8"))
    enums, tables = sch["enums"], sch["tables"]
    rows = {}
    for t, spec in tables.items():
        p = os.path.join(data_dir, spec["file"])
        if not os.path.exists(p):
            errors.append(f"LỖI  thiếu file {spec['file']}")
            continue
        rows[t] = load(p)
        header = list(rows[t][0].keys()) if rows[t] else []
        want = [c["name"] for c in spec["cols"]]
        if header != want:
            errors.append(f"LỖI  {spec['file']}: header {header} khác schema {want}")
    # bảng v5 giữ nguyên dùng làm nguồn tham chiếu
    extra = {"sect": ("sect.csv", "sect_id"), "realm": ("realm.csv", "realm_id"), "item": ("item.csv", "item_id"),
             "material": ("material.csv", "mat_id")}
    keys = {}
    for t, (fn, k) in extra.items():
        rows[t] = load(os.path.join(data_dir, fn))
        keys[t] = {r[k] for r in rows[t]}
    for t, spec in tables.items():
        if spec["key"] and t in rows:
            seen = set()
            for i, r in enumerate(rows[t], 2):
                v = r[spec["key"]]
                if v in seen:
                    err(spec["file"], i, spec["key"], v, "trùng khóa")
                seen.add(v)
            keys[t] = seen
    npc_roles = set(enums["NPC_VAI_TRO"])

    def check(ftype, val, f, line, col):
        if ftype.startswith("list:"):
            if val == "":
                return
            for part in val.split(";"):
                if part == "":
                    err(f, line, col, val, "phần tử rỗng trong list (dư dấu ;)")
                else:
                    check(ftype[5:], part, f, line, col)
            return
        if ftype in ("int", "int64", "bp", "ms", "x100"):
            if not re.fullmatch(r"-?\d+", val):
                err(f, line, col, val, f"phải là số nguyên ({ftype}); không dùng dấu phẩy, %, →, khoảng trắng")
            elif ftype in ("ms", "x100") and int(val) < 0:
                err(f, line, col, val, "không được âm")
            return
        if ftype == "bool":
            if val not in ("0", "1"):
                err(f, line, col, val, "bool phải là 0 hoặc 1")
            return
        if ftype.startswith("enum:"):
            if val not in enums[ftype[5:]]:
                err(f, line, col, val, f"không thuộc enum {ftype[5:]}")
            return
        if ftype.startswith("ref:"):
            t = ftype[4:]
            if t in keys and val not in keys[t]:
                err(f, line, col, val, f"không tồn tại trong {t}")
            return
        if ftype == "npcref":
            if val.startswith("NPCR_"):
                if val[5:] not in npc_roles:
                    err(f, line, col, val, "vai trò NPC không có trong enum NPC_VAI_TRO")
            elif val not in keys.get("npc", set()):
                err(f, line, col, val, "NPC không tồn tại")
            return
        if ftype == "mapref":
            if val != "SECT_HOME" and val not in keys.get("map", set()):
                err(f, line, col, val, "map không tồn tại")
            return
        if ftype == "id":
            if not ID_RE.match(val) or not val.isascii():
                err(f, line, col, val, "mã phải ASCII, chữ hoa, số, gạch dưới")
            return
        # str/text: chỉ kiểm tra ASCII cho str (mã tài nguyên)
        if ftype == "str" and not val.isascii():
            warn(f, line, col, val, "cột str nên là mã ASCII")

    for t, spec in tables.items():
        for i, r in enumerate(rows.get(t, []), 2):
            for c in spec["cols"]:
                name, ftype = c["name"], c["type"]
                opt = ftype.endswith("?")
                ftype = ftype.rstrip("?")
                val = r.get(name, "")
                if val == "":
                    if not opt and ftype not in ("text",):
                        err(spec["file"], i, name, val, "bắt buộc, không được trống")
                    continue
                if name.startswith("_"):
                    continue
                check(ftype, val, spec["file"], i, name)

    # ---- luật riêng theo loại effect ----
    need = {
        "DAMAGE": ["gia_tri_lv1"], "HEAL": ["gia_tri_lv1"], "HEAL_MAXHP": ["gia_tri_lv1"], "HEAL_MP_MAX": ["gia_tri_lv1"],
        "SHIELD": ["gia_tri_lv1", "thoi_gian_lv1_ms", "buff_id"], "SHIELD_MAXHP": ["gia_tri_lv1", "thoi_gian_lv1_ms", "buff_id"],
        "APPLY_BUFF": ["buff_id", "thoi_gian_lv1_ms"], "STAT_MOD": ["chi_so", "gia_tri_lv1"], "DASH": ["khoang_cach_x100"],
        "LEAP": ["khoang_cach_x100"], "KNOCKBACK": ["khoang_cach_x100"], "PULL": ["khoang_cach_x100"],
        "ZONE": ["zone_hinh", "ban_kinh_x100", "thoi_gian_lv1_ms", "chu_ky_ms", "con"], "SUMMON": ["tham_chieu", "thoi_gian_lv1_ms"],
        "REVIVE": ["gia_tri_lv1"], "BONUS_VS_BUFF": ["buff_id", "gia_tri_lv1"], "SKILL_ADD_EFFECT": ["tham_chieu", "con"],
        "PASSIVE_TRIGGER": ["tham_chieu", "con"],
    }
    used = set()
    for i, r in enumerate(rows.get("effect", []), 2):
        for c in need.get(r["loai"], []):
            if r[c] == "":
                err("effect.csv", i, c, "", f"loại {r['loai']} bắt buộc có cột này")
        if r["loai"] == "SUMMON" and r["tham_chieu"] not in keys.get("summon", set()):
            err("effect.csv", i, "tham_chieu", r["tham_chieu"], "summon_id không tồn tại")
        if r["loai"] == "SKILL_ADD_EFFECT" and r["tham_chieu"] != "BASIC_ATTACK" and r["tham_chieu"] not in keys.get("skill", set()):
            err("effect.csv", i, "tham_chieu", r["tham_chieu"], "skill_id không tồn tại")
        if r["loai"] == "PASSIVE_TRIGGER" and r["tham_chieu"] not in enums["TRIGGER"]:
            err("effect.csv", i, "tham_chieu", r["tham_chieu"], "trigger không hợp lệ")
        if r["dieu_kien"] == "TARGET_HAS_BUFF" and r["dieu_kien_tham_so"] not in keys.get("buff", set()):
            err("effect.csv", i, "dieu_kien_tham_so", r["dieu_kien_tham_so"], "buff không tồn tại")
        if r["dieu_kien"] in ("HP_BELOW", "HP_NOT_BELOW") and not r["dieu_kien_tham_so"].isdigit():
            err("effect.csv", i, "dieu_kien_tham_so", r["dieu_kien_tham_so"], "ngưỡng HP phải là bp")
        if r["chi_so"] and r["loai"] == "STAT_MOD" and r["gia_tri_lv10"] and int(r["gia_tri_lv10"]) < int(r["gia_tri_lv1"]):
            warn("effect.csv", i, "gia_tri_lv10", r["gia_tri_lv10"], "cấp 10 thấp hơn cấp 1")
        if r["con"]:
            used.update(r["con"].split(";"))
    for t, cols in (("skill", ["effects", "effects_bi_dong"]), ("thien_kiep_the", ["effects"]), ("mob_skill", ["effects"]),
                    ("buff", ["trigger_effects"]), ("boss_phase", ["effects_vao_pha"]), ("item_effect", ["effects"]), ("combo", ["effect_thuong"])):
        for r in rows.get(t, []):
            for c in cols:
                if r[c]:
                    used.update(r[c].split(";"))
    for i, r in enumerate(rows.get("effect", []), 2):
        if r["effect_id"] not in used:
            warn("effect.csv", i, "effect_id", r["effect_id"], "effect không được dùng ở đâu")

    # ---- skill ----
    for i, r in enumerate(rows.get("skill", []), 2):
        if r["loai"] == "BI_DONG" and r["effects"]:
            err("skill.csv", i, "effects", r["effects"], "kỹ năng bị động chỉ dùng effects_bi_dong")
        if r["loai"] == "CHU_DONG" and not r["effects"]:
            err("skill.csv", i, "effects", "", "kỹ năng chủ động phải có effects")
        if r["hinh_dang"] in ("TRON_QUANH", "TRON_DIEM") and not r["ban_kinh_x100"]:
            err("skill.csv", i, "ban_kinh_x100", "", "hình tròn cần bán kính")
        if r["hinh_dang"] == "NON" and not r["goc_do"]:
            err("skill.csv", i, "goc_do", "", "hình nón cần góc")
        if r["hinh_dang"] == "THANG" and not r["rong_x100"]:
            err("skill.csv", i, "rong_x100", "", "đường thẳng cần bề rộng")
        if r["o"].endswith(("a", "b")) and not r["chan_truyen"]:
            err("skill.csv", i, "chan_truyen", "", "ô Chân Truyền cần A/B")
    per_sect = {}
    for r in rows.get("skill", []):
        per_sect.setdefault(r["sect_id"], []).append(r["o"])
    for s, os_ in per_sect.items():
        if sorted(os_) != sorted(enums["SKILL_O"]):
            errors.append(f"LỖI  skill.csv: phái {s} thiếu/thừa ô kỹ năng: {sorted(os_)}")

    # ---- quest ----
    ref_by_obj = {"KILL": "mob", "TALK": "npcref", "USE_ITEM": "item", "BREAKTHROUGH": "realm", "REACH": "map"}
    for i, r in enumerate(rows.get("quest_objective", []), 2):
        t = ref_by_obj.get(r["loai"])
        if t == "npcref":
            check("npcref", r["doi_tuong"], "quest_objective.csv", i, "doi_tuong")
        elif t and r["doi_tuong"] not in keys[t]:
            err("quest_objective.csv", i, "doi_tuong", r["doi_tuong"], f"không tồn tại trong {t}")
        if r["loai"] == "COLLECT_DROP":
            if r["doi_tuong"] not in keys["material"] | keys["item"]:
                err("quest_objective.csv", i, "doi_tuong", r["doi_tuong"], "nguyên liệu/vật phẩm không tồn tại")
            if not r["ti_le_roi_bp"] or not r["map_id"]:
                err("quest_objective.csv", i, "ti_le_roi_bp", r["ti_le_roi_bp"], "COLLECT_DROP cần map_id và ti_le_roi_bp")
        if r["loai"] == "DELIVER_ITEM":
            for part in r["doi_tuong"].split(";"):
                m, _, n = part.partition(":")
                if m not in keys["material"] | keys["item"] or not n.isdigit():
                    err("quest_objective.csv", i, "doi_tuong", part, "dạng phải là MA:SO_LUONG;MA:SO_LUONG")
    qids = keys.get("quest", set())
    has_obj = {r["quest_id"] for r in rows.get("quest_objective", [])}
    for q in qids - has_obj:
        errors.append(f"LỖI  quest.csv: {q} không có mục tiêu nào")
    for i, r in enumerate(rows.get("quest_reward", []), 2):
        if r["loai"] == "ITEM" and r["ma"] not in keys["item"] | keys["material"]:
            err("quest_reward.csv", i, "ma", r["ma"], "vật phẩm không tồn tại")
        if r["loai"] == "MOUNT" and r["ma"] not in keys["item"]:
            err("quest_reward.csv", i, "ma", r["ma"], "tọa kỵ không tồn tại trong item")
        if r["loai"] == "UNLOCK" and r["ma"] not in keys.get("unlock", set()):
            err("quest_reward.csv", i, "ma", r["ma"], "unlock_id không tồn tại")
        if r["loai"] == "CURRENCY" and r["ma"] not in enums["CURRENCY"]:
            err("quest_reward.csv", i, "ma", r["ma"], "tiền tệ không hợp lệ")
        if r["loai"] == "SKILL" and r["ma"] not in enums["SKILL_O"]:
            err("quest_reward.csv", i, "ma", r["ma"], "ô kỹ năng không hợp lệ")
        if r["loai"] == "EQUIP_GEN":
            kv = dict(p.split("=") for p in r["tham_so"].split(";"))
            if set(kv) != {"bac", "o", "pham"} or kv["o"] not in enums["EQ_O"]:
                err("quest_reward.csv", i, "tham_so", r["tham_so"], "EQUIP_GEN cần bac=;o=;pham=")
    # chuỗi nhiệm vụ không vòng lặp
    prev = {r["quest_id"]: r["quest_truoc"] for r in rows.get("quest", [])}
    for q in prev:
        seen, cur = set(), q
        while cur:
            if cur in seen:
                errors.append(f"LỖI  quest.csv: vòng lặp quest_truoc tại {q}")
                break
            seen.add(cur)
            cur = prev.get(cur)

    # ---- text ----
    tk = keys.get("text", set())
    for i, r in enumerate(rows.get("tutorial_step", []), 2):
        if r["text_key"] not in tk:
            err("tutorial_step.csv", i, "text_key", r["text_key"], "thiếu trong text.csv")
    for t in ("skill", "buff", "mob", "boss", "npc", "quest", "map", "unlock", "thien_kiep_the", "mob_skill"):
        k = tables[t]["key"]
        for r in rows.get(t, []):
            if f"name.{r[k]}" not in tk:
                warns.append(f"CẢNH BÁO text.csv: thiếu name.{r[k]}")

    # ---- npc trong ô map ----
    msize = {r["map_id"]: (int(r["rong"]), int(r["cao"])) for r in rows.get("map", [])}
    for i, r in enumerate(rows.get("npc", []), 2):
        w, h = msize.get(r["map_id"], (9999, 9999))
        if not (0 <= int(r["x"]) < w and 0 <= int(r["y"]) < h):
            err("npc.csv", i, "x,y", f"{r['x']},{r['y']}", f"nằm ngoài map {w}×{h}")
    for i, r in enumerate(rows.get("quest_objective", []), 2):
        if r["x"] and r["map_id"] in msize:
            w, h = msize[r["map_id"]]
            if not (0 <= int(r["x"]) < w and 0 <= int(r["y"]) < h):
                err("quest_objective.csv", i, "x,y", f"{r['x']},{r['y']}", f"nằm ngoài map {w}×{h}")


    # ================= LUẬT TỒN TẠI (file 34) =================
    MO_HO = ["tùy", "sau này", "chưa rõ", "tbd", "...", "…", "v.v", "vvv", "đang cập nhật", "xem sau", "để sau"]
    tt = rows.get("ton_tai", [])
    tt_by = {r["ma"]: r for r in tt}
    Q = ["q1_hinh_hai", "q2_xuat_hien", "q3_cach_co", "q4_dieu_kien", "q5_cach_dung", "q6_tac_dung", "q7_muc_dich", "q8_vong_doi", "q9_lien_ket", "q10_gap_lan_dau"]
    for i, r in enumerate(tt, 2):
        if r["trang_thai"] in ("DU", "NHAP"):
            for q in Q:
                v = r[q].strip()
                if not v:
                    err("ton_tai.csv", i, q, r["ma"], "thẻ chưa trả lời câu này (LT1)")
                elif any(w in v.lower() for w in MO_HO):
                    err("ton_tai.csv", i, q, v[:40], "câu trả lời mơ hồ (LT2)")
            for q in ("q1_hinh_hai", "q7_muc_dich", "q6_tac_dung"):
                if 0 < len(r[q].strip()) < 12:
                    err("ton_tai.csv", i, q, r[q], "câu trả lời quá ngắn, phải cụ thể (LT2)")
        if r["trang_thai"] == "THIEU":
            err("ton_tai.csv", i, "trang_thai", r["ma"], "THIEU: chưa đủ 10 câu → không được code (LT1)")
    # LT1: phủ hết thực thể
    need = {}
    for t, k in (("skill", "skill_id"), ("buff", "buff_id"), ("mob", "mob_id"), ("boss", "boss_id"), ("npc", "npc_id"), ("quest", "quest_id"),
                 ("map", "map_id"), ("thien_kiep_the", "the_id"), ("activity", "act_id"), ("outfit", "outfit_id"), ("sect_rank", "rank_id"), ("daily_task", "task_id")):
        for r in rows.get(t, []):
            need[r[k]] = t
    for t, k in (("item", "item_id"), ("material", "mat_id"), ("sect", "sect_id"), ("realm", "realm_id")):
        for r in rows.get(t, []):
            need[r[k]] = t
    for r in load(os.path.join(data_dir, "currency.csv")):
        need[r["cur_id"]] = "currency"
    for m, t in need.items():
        if m not in tt_by:
            errors.append(f"LỖI  ton_tai.csv: {t} {m} chưa có thẻ tồn tại (LT1)")
    # LT3: vật phẩm phải có nguồn và nơi dùng
    src = collections.defaultdict(list); use = collections.defaultdict(list)
    for r in rows.get("item_source", []): src[r["item_id"]].append(r)
    for r in rows.get("item_use", []): use[r["item_id"]].append(r)
    for t in ("item", "material"):
        for r in rows.get(t, []):
            m = r.get("item_id") or r.get("mat_id")
            st = tt_by.get(m, {}).get("trang_thai", "")
            if st in ("HOAN", "CAT"):
                continue
            if not src[m]:
                errors.append(f"LỖI  {m}: không có nguồn nào (shop/rơi/nhiệm vụ/chế tạo/sự kiện) → thêm bừa (LT3)")
            if not use[m]:
                errors.append(f"LỖI  {m}: không có nơi dùng nào → thêm cho có (LT3)")
    known = keys["item"] | keys["material"] | set(enums["CURRENCY"]) | {"CUR_GIATOC", "CUR_VINHDU"}
    eq_gen = re.compile(r"^EQ_T[0-7]_PHAM[0-4]$")
    for fn in ("drop_pool.csv", "shop.csv"):
        for i, r in enumerate(load(os.path.join(data_dir, fn)), 2):
            if r["item_id"] not in known and not eq_gen.match(r["item_id"]):
                err(fn, i, "item_id", r["item_id"], "vật phẩm không tồn tại")
            st = tt_by.get(r["item_id"], {}).get("trang_thai", "")
            if st == "CAT":
                err(fn, i, "item_id", r["item_id"], "vật phẩm đã CAT vẫn còn nguồn (LT6)")
    for i, r in enumerate(rows.get("recipe", []), 2):
        if r["thanh_pham"] not in known and not eq_gen.match(r["thanh_pham"]):
            err("recipe.csv", i, "thanh_pham", r["thanh_pham"], "thành phẩm không tồn tại")
        for part in r["nguyen_lieu"].split(";"):
            a, _, b = part.partition(":")
            if a not in known or not b.isdigit():
                err("recipe.csv", i, "nguyen_lieu", part, "nguyên liệu không tồn tại hoặc sai dạng MA:SO")
    for i, r in enumerate(rows.get("event_drop", []), 2):
        if r["item_id"] not in known:
            err("event_drop.csv", i, "item_id", r["item_id"], "vật phẩm sự kiện không tồn tại")
    # ================= LUẬT v8 (file 38): 12 câu + 3 lăng kính =================
    art_ids = {r["art_id"] for r in rows.get("art_spec", [])}
    dev_ids = {r["dev_id"] for r in rows.get("dev_spec", [])}
    for i, r in enumerate(tt, 2):
        v = (r.get("q11_gia_tri_lau_dai") or "").strip()
        if len(v) < 25:
            err("ton_tai.csv", i, "q11_gia_tri_lau_dai", v, "người chơi chưa biết giá trị lâu dài (LT7: ≥ 25 ký tự)")
        elif any(w in v.lower() for w in MO_HO):
            err("ton_tai.csv", i, "q11_gia_tri_lau_dai", v[:40], "câu trả lời mơ hồ (LT7)")
        if r["trang_thai"] != "DU" and r["trang_thai"] != "CAT":
            err("ton_tai.csv", i, "trang_thai", r["ma"], "v8: không còn HOAN/NHAP/THIEU – mọi thứ phải DU hoặc CAT (LT12)")
        if r.get("art_id") not in art_ids:
            err("ton_tai.csv", i, "art_id", r.get("art_id"), "art_id không có trong art_spec.csv (LT8)")
        if r.get("dev_id") not in dev_ids:
            err("ton_tai.csv", i, "dev_id", r.get("dev_id"), "dev_id không có trong dev_spec.csv (LT9)")
    for i, r in enumerate(rows.get("art_spec", []), 2):
        for c in ("kich_thuoc", "bang_mau", "mau_chuan", "dung", "sai", "kiem"):
            if not r[c].strip():
                err("art_spec.csv", i, c, "", "luật art thiếu (LT8)")
    for i, r in enumerate(rows.get("dev_spec", []), 2):
        for c in ("module", "bang", "server_quyet", "cam", "test_chap_nhan"):
            if not r[c].strip():
                err("dev_spec.csv", i, c, "", "luật dev thiếu (LT9)")
        if not all(k in r["test_chap_nhan"] for k in ("Cho", "Khi", "Thì")):
            err("dev_spec.csv", i, "test_chap_nhan", r["test_chap_nhan"][:40], "test phải dạng Cho / Khi / Thì (LT9)")
    for r in rows.get("art_ref", []):
        if r["trang_thai"] == "CHO_DIEN":
            warn("art_ref.csv", 0, "duong_dan", r["ref_id"], "ảnh mẫu chưa có đường dẫn – Claude Code điền ở bước T1 (file 28)")
    # LT10: người chơi biết lên cảnh giới được gì, boss có đáng không
    rq = {r["realm_id"] for r in rows.get("realm_quyen_loi", [])}
    for r in rows.get("realm", []):
        if r["realm_id"] not in rq:
            errors.append(f"LỖI  realm_quyen_loi.csv: thiếu {r['realm_id']} (LT10)")
    bv = {r["boss_id"]: r for r in rows.get("boss_value", [])}
    for r in rows.get("boss", []):
        b = bv.get(r["boss_id"])
        if not b:
            errors.append(f"LỖI  boss_value.csv: thiếu {r['boss_id']} (LT10)")
        elif r["loai_boss"] in ("THE_GIOI", "VUOT_GIOI") and int(b["lt_ky_vong_dong"]) < 2 * int(b["lt_cay_cung_thoi_gian"]):
            errors.append(f"LỖI  boss_value.csv: {r['boss_id']} rương Đồng < 2 lần cày cùng thời gian → săn boss không đáng (LT10)")
    # LT11: hệ đạo 10 cấp, level và chi phí tăng dần, vật liệu tồn tại
    dc = collections.defaultdict(list)
    for r in rows.get("dao_cap", []):
        dc[r["dao_id"]].append(r)
    for r in rows.get("dao_he", []):
        cs = sorted(dc[r["dao_id"]], key=lambda x: int(x["cap"]))
        if [int(c["cap"]) for c in cs] != list(range(1, 11)):
            errors.append(f"LỖI  dao_cap.csv: {r['dao_id']} phải đủ cấp 1–10 (LT11)")
        for a, b in zip(cs, cs[1:]):
            if int(b["level_yc"]) < int(a["level_yc"]) or int(b["lt"]) < int(a["lt"]):
                errors.append(f"LỖI  dao_cap.csv: {r['dao_id']} cấp {b['cap']} level/chi phí giảm so với cấp trước (LT11)")
        for c in cs:
            for part in c["chi_phi"].split(";"):
                if part.split(":")[0] not in keys["item"]:
                    errors.append(f"LỖI  dao_cap.csv: {r['dao_id']} cấp {c['cap']} vật liệu {part} không tồn tại (LT11)")
    # LT13: tông môn – 13 khu/tông, không chồng lấn cùng tầng, NPC vai trò mới nằm trong đúng khu
    zs = rows.get("sect_zone", [])
    by_s = collections.defaultdict(list)
    for z in zs:
        by_s[z["sect_id"]].append(z)
    for s_, lst in by_s.items():
        if len(lst) != 13:
            errors.append(f"LỖI  sect_zone.csv: {s_} có {len(lst)} khu, phải 13 (LT13)")
        for a in lst:
            for b in lst:
                if a["zone_id"] < b["zone_id"] and a["tang"] == b["tang"]:
                    ax, ay, aw, ah = (int(a[k]) for k in ("x", "y", "w", "h")); bx, by_, bw, bh = (int(b[k]) for k in ("x", "y", "w", "h"))
                    if ax < bx + bw and bx < ax + aw and ay < by_ + bh and by_ < ay + ah:
                        errors.append(f"LỖI  sect_zone.csv: {a['zone_id']} chồng lên {b['zone_id']} (LT13)")
            w, h = msize.get(a["map_id"], (0, 0))
            if int(a["x"]) + int(a["w"]) > w or int(a["y"]) + int(a["h"]) > h:
                errors.append(f"LỖI  sect_zone.csv: {a['zone_id']} vượt ngoài map {w}×{h} (LT13)")
    zmap = {(z["sect_id"], z["ma_khu"]): z for z in zs}
    for r in rows.get("npc", []):
        if r.get("vai_tro") in ("THUSON", "HINHNHAN", "DAODIA", "TOSU", "HOSON", "TRUONGLAO"):
            code = {"THUSON": "SONMON", "HINHNHAN": "DIENVO"}.get(r["vai_tro"], r["vai_tro"])
            z = zmap.get((r["sect_id"], code))
            if not z or not (int(z["x"]) <= int(r["x"]) < int(z["x"]) + int(z["w"]) and int(z["y"]) <= int(r["y"]) < int(z["y"]) + int(z["h"])):
                errors.append(f"LỖI  npc.csv: {r['npc_id']} không nằm trong khu {code} của tông (LT13)")
    for r in rows.get("story_arc", []):
        for c in ("quest_mo", "quest_ket"):
            if r[c] not in keys.get("quest", set()):
                errors.append(f"LỖI  story_arc.csv: chương {r['chuong']} {c}={r[c]} không tồn tại")
        if r["boss_chuong"] and r["boss_chuong"] not in keys.get("boss", set()):
            errors.append(f"LỖI  story_arc.csv: boss {r['boss_chuong']} không tồn tại")
    for r in rows.get("cosmetic", []):
        if r["item_id"] and r["item_id"] not in keys["item"]:
            errors.append(f"LỖI  cosmetic.csv: {r['cos_id']} trỏ vật phẩm không tồn tại")
    # bản đồ: cổng trong map, mọi bãi/thành có vị trí, tầng khu quái hợp lệ
    for i, r in enumerate(rows.get("map_gate", []), 2):
        for s in ("a", "b"):
            w, h = msize.get(r[f"map_{s}"], (0, 0))
            if not (0 <= int(r[f"x_{s}"]) < w and 0 <= int(r[f"y_{s}"]) < h):
                err("map_gate.csv", i, f"x_{s},y_{s}", f"{r[f'x_{s}']},{r[f'y_{s}']}", f"cổng nằm ngoài map {w}×{h}")
    wm = {r["map_id"] for r in rows.get("world_map", [])}
    for r in rows.get("map", []):
        if r["loai"] in ("THON", "THANH", "TONG", "BAI", "VIP", "PK") and r["map_id"] not in wm:
            errors.append(f"LỖI  world_map.csv: thiếu vị trí cho {r['map_id']}")
    ntang = {r["map_id"]: int(r["so_tang"]) for r in rows.get("map_brief", [])}
    for i, r in enumerate(load(os.path.join(data_dir, "spawn.csv")), 2):
        if int(r.get("tang") or 0) >= ntang.get(r["map_id"], 1):
            err("spawn.csv", i, "tang", r.get("tang"), "tầng vượt số tầng của map")
    # đồ thị: mọi bãi đi tới được từ thôn khởi đầu
    adj = collections.defaultdict(set)
    for r in rows.get("map_gate", []):
        adj[r["map_a"]].add(r["map_b"]); adj[r["map_b"]].add(r["map_a"])
    seen, st = {"MAP_001"}, ["MAP_001"]
    while st:
        x = st.pop()
        for y in adj[x] - seen:
            seen.add(y); st.append(y)
    for r in rows.get("map", []):
        if r["loai"] in ("BAI", "THANH") and r["map_id"] not in seen:
            errors.append(f"LỖI  map_gate.csv: {r['map_id']} không đi tới được từ MAP_001")


    # ================= LUẬT v9 (file 40–43) =================
    # LT14: câu 7 riêng từng thẻ, có "bỏ đi thì mất gì" lấy từ dữ liệu
    c7 = collections.Counter(r["q7_muc_dich"] for r in tt)
    c11 = collections.Counter(r["q11_gia_tri_lau_dai"] for r in tt)
    bd = {r["ma"]: r for r in rows.get("bo_di_mat_gi", [])}
    for i, r in enumerate(tt, 2):
        if r["trang_thai"] == "CAT":
            continue
        if c7[r["q7_muc_dich"]] > 1:
            err("ton_tai.csv", i, "q7_muc_dich", r["ma"], "câu 7 trùng nguyên văn với thẻ khác – phải nói riêng thứ này (LT14)")
        if " thì: " not in r["q7_muc_dich"] or r["ma"] not in bd or len(bd[r["ma"]]["bo_di_mat"]) < 15:
            err("ton_tai.csv", i, "q7_muc_dich", r["ma"], "thiếu 'Bỏ … thì: …' (mất gì nếu bỏ) – xem bo_di_mat_gi.csv (LT14)")
        if c11[r["q11_gia_tri_lau_dai"]] > 1:
            err("ton_tai.csv", i, "q11_gia_tri_lau_dai", r["ma"], "câu 11 trùng nguyên văn với thẻ khác (LT15)")
    # LT16: thời trang – mọi món ngoại hình có dòng ghép lớp, ô tồn tại, gói tồn tại, bộ chỉ chứa món có thật, buff có trần
    slots = {r["slot_id"] for r in rows.get("fashion_slot", [])}
    packs = {r["pack_id"] for r in rows.get("content_pack", [])}
    pieces = {r["piece_id"]: r for r in rows.get("fashion_piece", [])}
    caps = {r["chi_so"] for r in rows.get("fashion_cap", [])}
    for i, r in enumerate(rows.get("fashion_piece", []), 2):
        if r["slot_id"] not in slots:
            err("fashion_piece.csv", i, "slot_id", r["slot_id"], "ô thời trang không tồn tại (LT16)")
        if r["pack_id"] not in packs:
            err("fashion_piece.csv", i, "pack_id", r["pack_id"], "gói nội dung không tồn tại (LT16)")
        if r["chi_so"] and r["chi_so"] != "ROLL" and r["chi_so"] not in caps:
            err("fashion_piece.csv", i, "chi_so", r["chi_so"], "chỉ số buff không có trần ở fashion_cap.csv (LT16)")
        if r["kieu_ve"] in ("ACC", "RECOLOR") and r["goc"] and r["goc"] not in pieces and not r["goc"].startswith("FAS_"):
            err("fashion_piece.csv", i, "goc", r["goc"], "bộ gốc không tồn tại (LT16)")
        if r["piece_id"] not in tt_by:
            err("fashion_piece.csv", i, "piece_id", r["piece_id"], "món ngoại hình chưa có thẻ tồn tại (LT16)")
    for r in rows.get("item", []):
        if r["loai"] in ("THOI_TRANG", "PHU_KIEN", "TOA_KY") and not r["item_id"].endswith(("_7D", "_30D")) and r["item_id"] not in pieces:
            errors.append(f"LỖI  fashion_piece.csv: thiếu dòng ghép lớp cho {r['item_id']} (LT16)")
    for i, r in enumerate(rows.get("fashion_set", []), 2):
        for m in r["mon"].split(";"):
            if m not in pieces:
                err("fashion_set.csv", i, "mon", m, "món trong bộ không tồn tại (LT16)")
    for r in rows.get("outfit", []):
        if r["outfit_id"] not in pieces:
            errors.append(f"LỖI  fashion_piece.csv: thiếu trang phục {r['outfit_id']} (LT16)")
    n_out = collections.Counter(r["sect_id"] for r in rows.get("outfit", []) if r["sect_id"])
    for s_, n in n_out.items():
        if n != 8:
            errors.append(f"LỖI  outfit.csv: {s_} có {n} bậc trang phục, phải 8 (LT16)")
    # LT17: mọi chiêu chủ động và chiêu quái/boss có đặc tả VFX; cảnh báo quái ≥ 500 ms; màu đỏ cảnh báo chỉ dành cho quái
    vf = {r["nguon"]: r for r in rows.get("vfx_spec", [])}
    for r in rows.get("skill", []):
        if r["loai"] == "CHU_DONG" and r["skill_id"] not in vf:
            errors.append(f"LỖI  vfx_spec.csv: chiêu {r['skill_id']} chưa có đặc tả VFX (LT17)")
    for r in rows.get("mob_skill", []):
        v = vf.get(r["mskill_id"])
        if not v:
            errors.append(f"LỖI  vfx_spec.csv: chiêu quái {r['mskill_id']} chưa có đặc tả VFX (LT17)")
        elif int(v["canh_bao_ms"] or 0) < 500:
            errors.append(f"LỖI  vfx_spec.csv: {r['mskill_id']} cảnh báo < 500 ms – người chơi không kịp né (LT17)")
    for r in rows.get("vfx_spec", []):
        if r["loai"] == "CHIEU_NGUOI_CHOI" and r["mau_chinh"].upper() == "#FF3B3B":
            errors.append(f"LỖI  vfx_spec.csv: {r['vfx_id']} dùng màu đỏ cảnh báo của quái (LT17)")
    # LT18: phối hợp chiêu – chiêu/buff/effect tồn tại, effect thưởng nằm trong chiêu ăn
    sk_by = {r["skill_id"]: r for r in rows.get("skill", [])}
    bf_ids = {r["buff_id"] for r in rows.get("buff", [])}
    ef_ids = {r["effect_id"] for r in rows.get("effect", [])}
    for i, r in enumerate(rows.get("combo", []), 2):
        for b in r["trang_thai"].split(";"):
            if b not in bf_ids:
                err("combo.csv", i, "trang_thai", b, "buff không tồn tại (LT18)")
        if r["effect_thuong"] not in ef_ids:
            err("combo.csv", i, "effect_thuong", r["effect_thuong"], "effect không tồn tại (LT18)")
        if r["loai"] == "NOI_PHAI":
            for c in ("skill_dat", "skill_an"):
                if r[c] not in sk_by:
                    err("combo.csv", i, c, r[c], "chiêu không tồn tại (LT18)")
            if r["skill_an"] in sk_by and r["effect_thuong"] not in sk_by[r["skill_an"]]["effects"].split(";"):
                err("combo.csv", i, "effect_thuong", r["effect_thuong"], "chưa gắn vào chiêu ăn (LT18)")
    n_cb = collections.Counter(r["sect_an"] for r in rows.get("combo", []) if r["loai"] == "NOI_PHAI")
    for s_ in ("SECT_KIM", "SECT_THO", "SECT_HOA", "SECT_THUY", "SECT_MOC"):
        if n_cb[s_] < 2:
            errors.append(f"LỖI  combo.csv: {s_} có {n_cb[s_]} combo nội phái, phải ≥ 2 (LT18)")
    if len([r for r in rows.get("combo", []) if r["loai"] == "NGU_HANH_SINH"]) != 5:
        errors.append("LỖI  combo.csv: phải đủ 5 phản ứng tương sinh (LT18)")
    # LT19: kinh tế – tiền thuốc ≤ 15% thu nhập cả phái mất máu nhiều nhất; phí cường hóa không giảm theo bậc; người chơi chuẩn ra/vào 0,85–1,0 từ Trúc Cơ
    for r in rows.get("econ_thuoc", []):
        if float(r["ty_le_can_chien_max"]) > 0.15:
            errors.append(f"LỖI  econ_thuoc.csv: {r['canh_gioi']} tiền thuốc {r['ty_le_can_chien_max']} thu nhập > 15% (LT19)")
    hs = [int(r["he_so_phi_x10"]) for r in sorted(rows.get("cuong_hoa_bac", []), key=lambda r: int(r["bac"]))]
    if any(b < a for a, b in zip(hs, hs[1:])):
        errors.append(f"LỖI  cuong_hoa_bac.csv: hệ số phí giảm theo bậc {hs} (LT19)")
    for r in rows.get("econ_sim", []):
        if r["arch"] == "CHUAN" and r["canh_gioi"] != "Ngưng Khí" and not (0.85 <= float(r["ty_le_ra_vao"]) <= 1.0):
            errors.append(f"LỖI  econ_sim.csv: CHUAN {r['canh_gioi']} ra/vào {r['ty_le_ra_vao']} ngoài 0,85–1,0 (LT19)")
    # LT20: PvP – trung bình thắng mỗi phái 25–75% ở mọi mốc level (mô phỏng)
    pv = collections.defaultdict(list)
    for r in rows.get("pvp_matrix", []):
        pv[(r["level"], r["sect_a"])].append(float(r["ti_le_thang_a"]))
    for (lv, s_), v in pv.items():
        m = sum(v) / len(v)
        if not 0.25 <= m <= 0.75:
            errors.append(f"LỖI  pvp_matrix.csv: {s_} level {lv} thắng trung bình {m:.2f} ngoài 25–75% (LT20)")


    # ================= LUẬT v10 (file 44–48) =================
    # LT21: trang phục – chuỗi dự phòng không vòng, kết thúc ở bộ đã vẽ; giai đoạn 1 đủ T1+T2 mọi phái + phàm nhân
    ob = {r["outfit_id"]: r for r in rows.get("outfit", [])}
    for oid, r in ob.items():
        seen, cur = set(), oid
        while cur and ob.get(cur, {}).get("trang_thai_art") != "DA_VE":
            if cur in seen or cur not in ob:
                errors.append(f"LỖI  outfit.csv: chuỗi dự phòng của {oid} vòng lặp hoặc trỏ tới mã không có (LT21)"); break
            seen.add(cur); cur = ob[cur]["du_phong"]
        if not cur:
            errors.append(f"LỖI  outfit.csv: chuỗi dự phòng của {oid} không tới bộ đã vẽ (LT21)")
    n1 = sum(1 for r in ob.values() if r.get("giai_doan") == "1" and r.get("trang_thai_art") == "DA_VE")
    if ob and n1 != 11:
        errors.append(f"LỖI  outfit.csv: giai đoạn 1 có {n1} bộ đã vẽ, phải 11 (10 bộ + phàm nhân) (LT21)")
    # LT22: lịch ngày – không 2 hoạt động cả server trùng giờ; tổng ước tính ≤ 60% CCU mỗi khung
    def mins(h): a, b = h.split(":"); return int(a) * 60 + int(b)
    ln = rows.get("lich_ngay", [])
    for i, a in enumerate(ln):
        for b in ln[i + 1:]:
            same_day = a["ngay"] == b["ngay"] or "MOI_NGAY" in (a["ngay"], b["ngay"])
            ov = mins(a["gio"]) < mins(b["gio"]) + int(b["phut"]) and mins(b["gio"]) < mins(a["gio"]) + int(a["phut"])
            if same_day and ov and a["quy_mo"] == "SERVER" and b["quy_mo"] == "SERVER":
                errors.append(f"LỖI  lich_ngay.csv: {a['act_id']} {a['gio']} trùng {b['act_id']} {b['gio']} (cả server) (LT22)")
            if same_day and ov and int(a["uoc_ccu_bp"]) + int(b["uoc_ccu_bp"]) > 6000:
                errors.append(f"LỖI  lich_ngay.csv: {a['act_id']} + {b['act_id']} lúc {a['gio']} ước > 60% người online (LT22)")
    for r in ln:
        if r["act_id"] not in {x["act_id"] for x in rows.get("activity", [])}:
            errors.append(f"LỖI  lich_ngay.csv: hoạt động {r['act_id']} không có trong activity.csv (LT22)")
    # LT23: Thiên Kiếp – có chuẩn bị 60–80%, không chuẩn bị 10–30% (mô phỏng)
    for r in rows.get("kiep_sim", []):
        if not (0.60 <= float(r["co_chuan_bi"]) <= 0.80) or not (0.10 <= float(r["khong_chuan_bi"]) <= 0.30):
            errors.append(f"LỖI  kiep_sim.csv: {r['canh_gioi']} có chuẩn bị {r['co_chuan_bi']}, không chuẩn bị {r['khong_chuan_bi']} ngoài 60–80% / 10–30% (LT23)")
    # LT24: Chiêu Văn – một phái có Chiêu Văn tối đa (PvP ×0,5) thắng trung bình ≤ 65%
    for r in rows.get("chieu_van_pvp_test", []):
        if float(r["them_pvp"]) - float(r["khong_chieu_van"]) > 0.12 or float(r["them_pvp"]) > 0.70:
            errors.append(f"LỖI  chieu_van_pvp_test.csv: {r['sect_id']} level {r['level']} Chiêu Văn PvP thêm {float(r['them_pvp']) - float(r['khong_chieu_van']):+.3f} (trần +0,12) / thắng {r['them_pvp']} (trần 0,70) (LT24)")
    # LT25: chỉ số ngẫu nhiên – tỉ lệ phẩm đủ 100%, không vượt trần, không bán bằng Linh Ngọc
    tot = collections.defaultdict(int)
    for r in rows.get("fashion_roll", []):
        tot[(r["roll_id"], r["chi_so"])] += int(r["ti_le_pham_bp"])
        if r["chi_so"] in {c["chi_so"] for c in rows.get("fashion_cap", [])} and int(r["gia_tri_max_bp"]) > int(next(c["tran_bp"] for c in rows["fashion_cap"] if c["chi_so"] == r["chi_so"])):
            errors.append(f"LỖI  fashion_roll.csv: {r['roll_id']} {r['chi_so']} vượt trần (LT25)")
    for k, v in tot.items():
        if v != 10000:
            errors.append(f"LỖI  fashion_roll.csv: {k} tổng tỉ lệ phẩm {v} ≠ 10000 (LT25)")
    rollp = {p["piece_id"] for p in rows.get("fashion_piece", []) if p["chi_so"] == "ROLL"}
    for r in rows.get("shop", []):
        if r["item_id"] in rollp and r["tien_te"] == "CUR_LN":
            errors.append(f"LỖI  shop.csv: {r['item_id']} có chỉ số ngẫu nhiên nhưng bán bằng Linh Ngọc (LT25)")
    # LT26: hạn dùng – han_ngay thuộc bảng; giá thuê = tỉ lệ × giá vĩnh viễn cùng shop/tiền tệ (±2)
    hs = {int(r["so_ngay"]): int(r["ti_le_gia_bp"]) for r in rows.get("han_su_dung", [])}
    vv = {(r["shop_id"], r["item_id"], r["tien_te"]): int(r["gia"]) for r in rows.get("shop", []) if str(r.get("han_ngay", "0")) in ("0", "")}
    for i, r in enumerate(rows.get("shop", []), 2):
        hn = int(r.get("han_ngay") or 0)
        if hn not in hs:
            err("shop.csv", i, "han_ngay", hn, "không có trong han_su_dung.csv (LT26)")
        elif hn:
            base = vv.get((r["shop_id"], r["item_id"], r["tien_te"]))
            if base and abs(int(r["gia"]) - base * hs[hn] / 10000) > 2:
                err("shop.csv", i, "gia", r["gia"], f"giá thuê {hn} ngày lệch tỉ lệ {hs[hn]} bp của giá vĩnh viễn {base} (LT26)")
    # LT27: trang trí – mỗi chủ đề có đạo cụ cho mọi loại chỗ dùng trong quota; gói tồn tại
    cho = {r["loai_cho"] for r in rows.get("deco_quota", [])}
    for t in rows.get("deco_theme", []):
        have_ = {p["loai_cho"] for p in rows.get("deco_prop", []) if p["theme_id"] == t["theme_id"]}
        if cho - have_:
            errors.append(f"LỖI  deco_prop.csv: {t['theme_id']} thiếu đạo cụ cho {sorted(cho - have_)} (LT27)")
        if t["pack_id"] not in packs:
            errors.append(f"LỖI  deco_theme.csv: gói {t['pack_id']} không tồn tại (LT27)")
    # LT28: Đoạt Bảo – hoạt động, bảng rơi có thật; thử chơi giữ giá trị phiên 1,2–1,8 lần cày cùng thời gian
    if rows.get("doat_bao_rule"):
        pools = {r["pool_id"] for r in csv.DictReader(open(os.path.join(data_dir, "drop_pool.csv"), encoding="utf-8"))}
        for p in ("POOL_DOATBAO_1", "POOL_DOATBAO_2", "POOL_DOATBAO_3"):
            if p not in pools:
                errors.append(f"LỖI  drop_pool.csv: thiếu {p} (LT28)")

    # ---- v10.1 (kiểm chéo Gemini 10/12: mỗi lỗi AI tìm ra thành 1 luật) ----
    def _ids(fn, col):
        pth = os.path.join(data_dir, fn)
        return {r[col] for r in csv.DictReader(open(pth, encoding="utf-8"))} if os.path.exists(pth) else set()
    # LT29: đối tượng nhiệm vụ phải có thật (hoạt động, quái, vật phẩm, NPC, cảnh giới)
    known = _ids("activity.csv", "act_id") | _ids("mob.csv", "mob_id") | _ids("item.csv", "item_id") | _ids("boss.csv", "boss_id") | _ids("realm.csv", "realm_id") \
        | _ids("map.csv", "map_id") | _ids("skill.csv", "skill_id") | _ids("npc.csv", "npc_id") | _ids("material.csv", "mat_id")
    for i, r in enumerate(rows.get("quest_objective", []), 2):
        if r["loai"] in ("CLEAR_DUNGEON", "KILL", "BREAKTHROUGH", "BOSS_PARTICIPATE"):
            for part in r["doi_tuong"].split(";"):
                m = part.split(":")[0]
                if m and m.isupper() and "_" in m and m not in known:
                    errors.append(f"LỖI  quest_objective.csv:{i} {r['quest_id']} trỏ tới {m} không có (LT29)")
    # LT30: thực thể boss triệu hồi phải khai báo (boss_object/mob/summon)
    objs = _ids("boss_object.csv", "obj_id") | _ids("mob.csv", "mob_id") | _ids("summon.csv", "summon_id")
    if os.path.exists(os.path.join(data_dir, "boss_phase.csv")):
        for r in csv.DictReader(open(os.path.join(data_dir, "boss_phase.csv"), encoding="utf-8")):
            for k, v in r.items():
                for part in (v or "").split(";"):
                    m = part.split(":")[0]
                    if ":" in part and (m.startswith(("OBJ_", "MOB_")) or (m.startswith("BOSS_") and m.count("_") >= 2)) and m not in objs:
                        errors.append(f"LỖI  boss_phase.csv: {r.get('boss_id')} triệu hồi {m} chưa khai báo (LT30)")
    # LT31: gift code – trần giờ/loại ≤ 4, tổng 1 tháng ≤ trần; quà không thuộc danh sách cấm
    gl = rows.get("gift_code_loai", []); glu = {r["khoa"]: r["gia_tri"] for r in rows.get("gift_code_luat", [])}
    if gl:
        tran = int(glu.get("tran_thang_gio", 6))
        cam_loai = {"TRANG_BI", "CHIEU_VAN"}
        itm = {r["item_id"]: r for r in csv.DictReader(open(os.path.join(data_dir, "item.csv"), encoding="utf-8"))}
        for r in gl:
            if int(r["tran_gio_thu_nhap"]) > 4 or int(r["tran_gio_thu_nhap"]) > tran:
                errors.append(f"LỖI  gift_code_loai.csv: {r['loai']} trần {r['tran_gio_thu_nhap']} giờ > 4 (LT31)")
            for part in r["qua_mau"].split(";"):
                m = part.split(":")[0]
                if m not in itm:
                    errors.append(f"LỖI  gift_code_loai.csv: {r['loai']} quà {m} không có trong item.csv (LT31)")
                elif itm[m]["loai"] in cam_loai or m.startswith("CV_") or m.startswith("EQ_"):
                    errors.append(f"LỖI  gift_code_loai.csv: {r['loai']} phát {m} thuộc loại cấm (LT31)")
    # LT32: Tinh Luyện – tỉ lệ không tăng, giá không giảm; Chiêu Văn quy đổi ≤ 4%, chỉ-PvE thì PvP = 0
    tlr = rows.get("tinh_luyen", [])
    for a, b in zip(tlr, tlr[1:]):
        if int(b["ti_le_bp"]) > int(a["ti_le_bp"]) or float(b["gio_thu_nhap_moi_lan"]) < float(a["gio_thu_nhap_moi_lan"]):
            errors.append(f"LỖI  tinh_luyen.csv: cấp {b['cap']} rẻ hơn hoặc dễ hơn cấp {a['cap']} (LT32)")
    for r in rows.get("chieu_van", []):
        if r.get("diem_suc_manh_bp") and int(r["diem_suc_manh_bp"]) > 400:
            errors.append(f"LỖI  chieu_van.csv: {r['cv_id']} quy đổi {r['diem_suc_manh_bp']} bp > 400 (LT32)")
        if "chỉ PvE" in r["hieu_ung"] and int(r["pvp_he_so_bp"]) != 0:
            errors.append(f"LỖI  chieu_van.csv: {r['cv_id']} chỉ PvE nhưng pvp_he_so_bp ≠ 0 (LT32)")

    # LT33 (v10.2): mỗi mã sprite trong outfit.csv phải có trong asset_list.csv (ghép lớp – TSP_01)
    aset = {r["asset_id"] for r in load(os.path.join(data_dir, "asset_list.csv"))}
    for r in rows.get("outfit", []):
        for k in ("sprite_nam", "sprite_nu"):
            if r.get(k) and r[k] not in aset:
                errors.append(f"LỖI  outfit.csv: {r['outfit_id']} {k}={r[k]} không có trong asset_list.csv (LT33)")

    for line in errors + warns:
        print(line)
    print(f"\nTổng: {len(errors)} lỗi, {len(warns)} cảnh báo, {sum(len(v) for v in rows.values())} dòng dữ liệu.")
    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), "..", "data")))
