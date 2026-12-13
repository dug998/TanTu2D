# v8: tiện ích chung
import csv, os
D = __import__("os").environ.get("NT_GDD", __import__("os").path.normpath(__import__("os").path.join(__import__("os").path.dirname(__import__("os").path.abspath(__file__)), "..", ".."))) + "/data"
R_TEN = ["Phàm nhân", "Ngưng Khí", "Trúc Cơ", "Kết Đan", "Nguyên Anh", "Hóa Thần", "Anh Biến", "Vấn Đỉnh"]
R_LV = [0, 1, 10, 19, 28, 37, 46, 55]
SECTS = ["KIM", "THO", "HOA", "THUY", "MOC"]
SECT_MAP = {"KIM": "MAP_003", "THO": "MAP_004", "HOA": "MAP_005", "THUY": "MAP_006", "MOC": "MAP_007"}
SECT_TEN = {"KIM": "Thiên Phong Kiếm Tông", "THO": "Hậu Thổ Tông", "HOA": "Xích Viêm Môn", "THUY": "Huyền Băng Cung", "MOC": "Thanh Mộc Cốc"}


def L(f):
    p = os.path.join(D, f)
    if not os.path.exists(p):
        return []
    with open(p, encoding="utf-8") as fh:
        return list(csv.DictReader(fh))


def W(f, rows, fields=None):
    fields = fields or list(rows[0].keys())
    with open(os.path.join(D, f), "w", encoding="utf-8", newline="") as fh:
        w = csv.DictWriter(fh, fieldnames=fields, lineterminator="\n", extrasaction="ignore")
        w.writeheader()
        for r in rows:
            w.writerow({k: r.get(k, "") for k in fields})


def realm_of(lv):
    lv = int(lv)
    return max(i for i, v in enumerate(R_LV) if v <= lv) if lv > 0 else 0


def lv_ten(lv):
    lv = int(lv)
    if lv <= 0:
        return "Phàm nhân"
    r = realm_of(lv)
    return f"{R_TEN[r]} tầng {lv - R_LV[r] + 1}"


def upsert(rows, key, new):
    idx = {r[key]: i for i, r in enumerate(rows)}
    for n in new:
        if n[key] in idx:
            rows[idx[n[key]]].update(n)
        else:
            idx[n[key]] = len(rows)
            rows.append(n)
    return rows
