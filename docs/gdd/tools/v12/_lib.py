"""Thư viện chung cho bộ sinh dữ liệu v12 (studio). Ghi CSV LF, UTF-8; cập nhật _schema.json."""
import csv, json, os, collections
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
D = os.path.join(ROOT, 'data')

def doc(ten):
    return list(csv.DictReader(open(os.path.join(D, ten), encoding='utf-8')))

def cot(ten):
    return next(csv.reader(open(os.path.join(D, ten), encoding='utf-8')))

def ghi(ten, rows, fields=None):
    fields = fields or (list(rows[0].keys()) if rows else cot(ten))
    with open(os.path.join(D, ten), 'w', encoding='utf-8', newline='') as f:
        w = csv.DictWriter(f, fieldnames=fields, lineterminator='\n', extrasaction='ignore')
        w.writeheader()
        for r in rows:
            w.writerow({k: ('' if r.get(k) is None else r.get(k)) for k in fields})

def gop(ten, moi, khoa):
    """Thay dòng cùng khóa (tuple cột), thêm dòng mới; giữ thứ tự cũ. Chạy lại nhiều lần cho cùng kết quả."""
    cu = doc(ten) if os.path.exists(os.path.join(D, ten)) else []
    fields = cot(ten) if cu or os.path.exists(os.path.join(D, ten)) else list(moi[0].keys())
    k = lambda r: tuple(r.get(c, '') for c in khoa)
    m = collections.OrderedDict((k(r), r) for r in moi)
    out = [m.pop(k(r)) if k(r) in m else r for r in cu] + list(m.values())
    ghi(ten, out, fields)
    return len(out)

def xoa_theo(ten, dieu_kien):
    cu = doc(ten); ghi(ten, [r for r in cu if not dieu_kien(r)], cot(ten))

def schema():
    return json.load(open(os.path.join(D, '_schema.json'), encoding='utf-8'), object_pairs_hook=collections.OrderedDict)

def ghi_schema(s):
    json.dump(s, open(os.path.join(D, '_schema.json'), 'w', encoding='utf-8'), ensure_ascii=False, indent=2)
    open(os.path.join(D, '_schema.json'), 'a').write('\n')

def bang(s, ten, file, khoa, desc, cols):
    """cols: [(tên, kiểu, mô tả)]"""
    s['tables'][ten] = collections.OrderedDict(file=file, key=khoa, desc=desc,
        cols=[collections.OrderedDict(name=a, type=b, desc=c) for a, b, c in cols])

def them_enum(s, ten, gia_tri):
    e = s['enums'][ten]
    for g in gia_tri:
        if isinstance(e, list):
            if g not in e: e.append(g)
        elif isinstance(e, dict):
            e.setdefault(g, '')
