# Sinh sql/schema.sql (MySQL 8) cho TOÀN BỘ data/*.csv: khóa chính, khóa ngoại, thứ tự nạp (Q101). Đừng sửa tay file sinh ra.
# Bảng có trong data/_schema.json dùng kiểu khai báo; bảng cũ (v5) tự suy kiểu. Khóa ngoại chỉ tạo khi MỌI giá trị khớp bảng đích.
import json, os, csv, collections, re
_t = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); B = os.environ.get('NT_GDD') or (_t if os.path.isdir(os.path.join(_t, 'data')) else os.path.join(_t, 'docs', 'gdd')); D = os.path.join(B, 'data')  # chạy được cả trong bộ tài liệu lẫn dự án (docs/gdd)
S = json.load(open(os.path.join(D, '_schema.json')))['tables']
byfile = {v['file']: (k, v) for k, v in S.items()}
rows, meta = {}, {}
for f in sorted(os.listdir(D)):
    if not f.endswith('.csv'): continue
    n = f[:-4]; rows[n] = list(csv.DictReader(open(os.path.join(D, f), encoding='utf-8')))
    hdr = next(csv.reader(open(os.path.join(D, f), encoding='utf-8')))
    spec = byfile.get(f, (None, None))[1]
    meta[n] = {'cols': hdr, 'types': {c['name']: c['type'] for c in spec['cols']} if spec else {},
               'key': (spec or {}).get('key') or ''}
def uniq(n, cols):
    seen = set()
    for r in rows[n]:
        k = tuple(r[c] for c in cols)
        if k in seen or any(v == '' for v in k): return False
        seen.add(k)
    return bool(rows[n])
for n, m in meta.items():   # khóa chính
    k = [x for x in re.split(r'[,+ ]+', m['key']) if x] if m['key'] else []
    if k and all(x in m['cols'] for x in k) and uniq(n, k): m['pk'] = k
    elif uniq(n, m['cols'][:1]): m['pk'] = m['cols'][:1]
    elif len(m['cols']) > 1 and uniq(n, m['cols'][:2]): m['pk'] = m['cols'][:2]
    else:
        m['pk'] = []
        cs = [c for c in m['cols'][:8] if not c.startswith('_')]
        for i in range(len(cs)):
            for j in range(i + 1, len(cs)):
                if uniq(n, [cs[i], cs[j]]): m['pk'] = [cs[i], cs[j]]; break
            if m['pk']: break
single = {n: m['pk'][0] for n, m in meta.items() if len(m['pk']) == 1}
keyset = {n: {r[k] for r in rows[n]} for n, k in single.items()}
by_keyname = collections.defaultdict(list)
for n, k in single.items(): by_keyname[k].append(n)
PREF = {'realm_id': 'realm', 'item_id': 'item', 'map_id': 'map', 'mob_id': 'mob', 'npc_id': 'npc', 'sect_id': 'sect', 'quest_id': 'quest', 'skill_id': 'skill', 'boss_id': 'boss_v11'}
def target(n, c, ty):
    b = ty.rstrip('?')
    if b.startswith('ref:'): return b[4:]
    if b in ('npcref', 'mapref'): return b[:3]
    if c in single.values() and single.get(n) == c: return None
    cand = [PREF[c]] if c in PREF and PREF[c] in single else [t for t in by_keyname.get(c, []) if t != n]
    for t in cand:
        vals = {r[c] for r in rows[n] if r[c] != ''}
        if vals and vals <= keyset[t]: return t
    return None
def sqltype(n, c, ty):
    b = ty.rstrip('?').split(':')[0] if ty else ''
    if b in ('text', 'list'): return 'TEXT'
    if b in ('int', 'bp', 'x100', 'ms'): return 'INT'
    if b == 'int64': return 'BIGINT'
    if b == 'bool': return 'TINYINT(1)'
    vals = [r[c] for r in rows[n] if r[c] != '']
    if not b and vals and all(re.fullmatch(r'-?\d+', v) for v in vals): return 'BIGINT' if max(abs(int(v)) for v in vals) > 2**31 else 'INT'
    w = max((len(v) for v in vals), default=0)  # khai báo chuỗi nhưng dữ liệu dài hơn 64 (TU_QUYET 13/12)
    return 'VARCHAR(64)' if w <= 64 else ('VARCHAR(255)' if w <= 255 or c in meta[n]['pk'] else 'TEXT')
fk = collections.defaultdict(list)
for n, m in meta.items():
    for c in m['cols']:
        t = target(n, c, m['types'].get(c, ''))
        if t and t in single and t != n:
            vals = {r[c] for r in rows[n] if r[c] != ''}
            if vals <= keyset[t]: fk[n].append((c, t))
order, seen = [], set()
def visit(n, st=()):
    if n in seen or n in st: return
    for c, t in fk[n]: visit(t, st + (n,))
    seen.add(n); order.append(n)
for n in sorted(meta): visit(n)
L = ['-- Tán Tu: Bên Lề Thiên Đạo – schema dữ liệu tĩnh, MySQL 8. SINH TỰ ĐỘNG bởi tools/gen_sql.py từ data/*.csv – không sửa tay.',
     '-- Mọi bảng có khóa chính (bảng không có khóa tự nhiên dùng `_row`). Khóa ngoại chỉ sinh khi mọi giá trị khớp bảng đích.',
     '-- Nạp: tools/load_sql.py (tắt FOREIGN_KEY_CHECKS khi nạp, bật lại và kiểm cuối).', 'SET NAMES utf8mb4;',
     'CREATE DATABASE IF NOT EXISTS tantu CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;', 'USE tantu;', 'SET FOREIGN_KEY_CHECKS=0;', '']
alters, nopk = [], []
for n in order:
    m = meta[n]; body = []
    if not m['pk']: nopk.append(n); body.append('  `_row` INT NOT NULL AUTO_INCREMENT')
    fkt = dict(fk[n])
    for c in m['cols']:
        nn = ' NOT NULL' if c in m['pk'] else ''
        t = fkt.get(c)  # cột khóa ngoại lấy đúng kiểu cột đích, MySQL không cho lệch kiểu (TU_QUYET 13/12)
        ty = sqltype(t, single[t], meta[t]['types'].get(single[t], '')) if t else sqltype(n, c, m['types'].get(c, ''))
        if ty == 'TEXT' and (c in m['pk'] or t): ty = 'VARCHAR(255)'  # MySQL không cho TEXT làm khóa
        body.append(f"  `{c}` {ty}{nn}")
    body.append('  PRIMARY KEY (' + ', '.join(f'`{k}`' for k in (m['pk'] or ['_row'])) + ')')
    for c, t in fk[n]:
        stmt = f"FOREIGN KEY (`{c}`) REFERENCES `{t}`(`{single[t]}`)"
        if order.index(t) < order.index(n): body.append('  ' + stmt)
        else: alters.append(f'ALTER TABLE `{n}` ADD {stmt};')
    L.append(f'CREATE TABLE `{n}` (\n' + ',\n'.join(body) + '\n) ENGINE=InnoDB;\n')
L += ['-- Khóa ngoại vòng (2 bảng trỏ nhau): thêm sau khi đủ bảng.'] + alters + ['SET FOREIGN_KEY_CHECKS=1;']
open(os.path.join(B, 'sql', 'schema.sql'), 'w').write('\n'.join(L) + '\n')
json.dump({'thu_tu_nap': order, 'khoa_chinh': {n: meta[n]['pk'] or ['_row'] for n in order},
           'khoa_ngoai': {n: fk[n] for n in order if fk[n]}}, open(os.path.join(B, 'sql', 'khoa.json'), 'w'), ensure_ascii=False, indent=1)
print(f'bảng {len(order)} · khóa ngoại {sum(len(v) for v in fk.values())} (vòng {len(alters)}) · dùng _row: {len(nopk)} {nopk}')
