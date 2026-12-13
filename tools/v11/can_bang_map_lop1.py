#!/usr/bin/env python3
"""Tính cân bằng map lớp 1–2 (Q103, v12). Chạy: python tools/v11/can_bang_map_lop1.py [thư mục data] [--lop 1,2]

Đo 3 thứ, in bảng markdown:
  1. Cung quái mỗi khu (kênh): mô phỏng người chơi tranh quái trong 1 bãi → số con/giờ mỗi người.
     Đạt khi ≥ 400 con/giờ (mục tiêu file 06 là 360 con/GQĐ, cộng 10% dư cho va chạm thực tế).
  2. Thời gian đi bộ: cổng ↔ bãi quái gần nhất, cổng ↔ cổng (tốc chạy 4 ô/giây, file 26).
  3. Thời gian ở mỗi map theo level_exp (tu vi cần / 2.000 mỗi GQĐ) và số quái phải hạ (50% tu vi từ quái).
"""
import csv, math, os, random, sys

_T = os.path.dirname(os.path.abspath(__file__))
_ARG = [a for i, a in enumerate(sys.argv[1:], 1) if not a.startswith('--') and sys.argv[i - 1] != '--lop']
D = _ARG[0] if _ARG else next((c for c in (os.path.join(_T, '..', '..', 'data'), os.path.join(_T, '..', '..', 'docs', 'gdd', 'data'))
                               if os.path.exists(os.path.join(c, 'spawn.csv'))), os.path.join(_T, '..', '..', 'data'))
rd = lambda f: list(csv.DictReader(open(os.path.join(D, f), encoding='utf-8')))

TOC_CHAY = 4.0        # ô/giây
DON = 0.8             # giây/đòn đánh thường (file 01)
SO_DON = 3            # quái thường chết sau ~3 đòn (file 06 §4)
TAM_DANH = 1.5        # ô
NGUOI_KHU = 24        # 30 người/khu × 80% ngưỡng mở khu mới (file 25 §3)
MUC_TIEU = 400        # con/giờ/người


def mo_phong_bai(so_quai, hoi_sinh, ban_kinh, so_nguoi, giay=3600, buoc=0.1, seed=7):
    """1 bãi tròn: người tìm quái gần nhất chưa ai nhắm, chạy tới, đánh, quái hồi sau `hoi_sinh` giây."""
    if so_nguoi == 0:
        return 0
    r = random.Random(seed)
    diem = lambda: (lambda a, d: (d * math.cos(a), d * math.sin(a)))(r.uniform(0, 2 * math.pi), ban_kinh * math.sqrt(r.random()))
    quai = [{'p': diem(), 'song': True, 'hoi': 0.0, 'bi_nham': False} for _ in range(so_quai)]
    nguoi = [{'p': diem(), 'nham': None, 'danh': 0.0, 'giet': 0} for _ in range(so_nguoi)]
    t = 0.0
    while t < giay:
        for q in quai:
            if not q['song']:
                q['hoi'] -= buoc
                if q['hoi'] <= 0:
                    q.update(p=diem(), song=True, bi_nham=False)
        for n in nguoi:
            if n['nham'] is None:
                ung = [q for q in quai if q['song'] and not q['bi_nham']]
                if not ung:
                    continue
                q = min(ung, key=lambda q: math.dist(q['p'], n['p']))
                q['bi_nham'] = True
                n['nham'], n['danh'] = q, 0.0
            q = n['nham']
            kc = math.dist(q['p'], n['p'])
            if kc > TAM_DANH + 1e-6:
                b = min(TOC_CHAY * buoc, kc - TAM_DANH + 0.01)   # +0,01 để không kẹt ở đúng mép tầm đánh
                n['p'] = (n['p'][0] + (q['p'][0] - n['p'][0]) / kc * b, n['p'][1] + (q['p'][1] - n['p'][1]) / kc * b)
            else:
                n['danh'] += buoc
                if n['danh'] >= DON * SO_DON:
                    q.update(song=False, hoi=hoi_sinh)
                    n['nham'] = None
                    n['giet'] += 1
        t += buoc
    return sum(n['giet'] for n in nguoi) / so_nguoi * 3600 / giay


def bang_cung_quai(spawn, maps):
    """Đạt khi: khu đầy (24 người chia theo số quái) mỗi người còn ≥ 50% tốc hạ quái lúc đánh một mình,
    và khi dồn 1,5 lần người vào 1 bãi (nhiệm vụ cùng loại quái) còn ≥ 35%."""
    ra = ['| Map | Bãi | Quái | Hồi (giây) | Bán kính | Người khi khu đầy | Còn % tốc đánh một mình | Dồn ×1,5 | Đạt |',
          '| --- | --- | --- | --- | --- | --- | --- | --- | --- |']
    loi = 0
    for m in maps:
        bai = [s for s in spawn if s['map_id'] == m]
        tong = sum(int(s['so_con']) for s in bai)
        for s in bai:
            q, h, r = int(s['so_con']), float(s['hoi_sinh_giay']), float(s['ban_kinh'])
            n = max(1, round(NGUOI_KHU * q / tong))
            mot = mo_phong_bai(q, h, r, 1, giay=1800)
            a = mo_phong_bai(q, h, r, n, giay=1800) / mot
            b = mo_phong_bai(q, h, r, round(n * 1.5), giay=1800) / mot
            ok = a >= 0.5 and b >= 0.35
            loi += not ok
            ra.append(f"| {m} | {s['khu']} | {q} | {h:g} | {r:g} | {n} | {a:.0%} | {b:.0%} | {'✓' if ok else '✗'} |")
    return ra, loi


def kiem_hinh(spawn, gates, maps_rows, maps):
    """Luật vị trí: bãi trong map (cách mép ≥ 3 ô), không chồng nhau (cách ≥ 4 ô), cách cổng ≥ 6 ô,
    đường chính (map_duong.csv) cách tâm bãi ≥ bán kính + 1 (luật M8), mọi cổng nằm trên đường chính, cổng vào tới bãi gần nhất ≤ 8 giây."""
    kt = {m['map_id']: (int(m['rong']), int(m['cao'])) for m in maps_rows}
    loi = []
    doan = {}
    duong = rd('map_duong.csv')
    for m in maps:
        for did in sorted({d['duong_id'] for d in duong if d['map_id'] == m}):
            ds = sorted((d for d in duong if d['map_id'] == m and d['duong_id'] == did), key=lambda d: int(d['thu_tu']))
            doan.setdefault(m, []).extend((did, (float(a['x']), float(a['y'])), (float(b['x']), float(b['y']))) for a, b in zip(ds, ds[1:]))
        if m not in doan:
            loi.append(f"{m}: chưa có đường chính trong map_duong.csv")
    def kc_doan(p, a, b):
        ax, ay, bx, by = *a, *b
        L = (bx - ax) ** 2 + (by - ay) ** 2
        t = 0 if L == 0 else max(0, min(1, ((p[0] - ax) * (bx - ax) + (p[1] - ay) * (by - ay)) / L))
        return math.dist(p, (ax + t * (bx - ax), ay + t * (by - ay)))
    for m in maps:
        W, H = kt[m]
        bai = [(s['khu'], float(s['tam_x']), float(s['tam_y']), float(s['ban_kinh'])) for s in spawn if s['map_id'] == m]
        cg = [(g['gate_id'], float(g['x_a']), float(g['y_a'])) for g in gates if g['map_a'] == m] + \
             [(g['gate_id'], float(g['x_b']), float(g['y_b'])) for g in gates if g['map_b'] == m]
        for k, x, y, r in bai:
            if x - r < 3 or y - r < 3 or x + r > W - 3 or y + r > H - 3:
                loi.append(f"{m} bãi {k}: sát mép map")
            for k2, x2, y2, r2 in bai:
                if k < k2 and math.dist((x, y), (x2, y2)) < r + r2 + 4:
                    loi.append(f"{m} bãi {k}–{k2}: quá gần nhau")
            for gid, gx, gy in cg:
                if math.dist((x, y), (gx, gy)) - r < 6:
                    loi.append(f"{m} bãi {k}: sát cổng {gid}")
            for did, a, b in doan.get(m, []):
                if kc_doan((x, y), a, b) < r + 1:
                    loi.append(f"{m} bãi {k}: chồng lên đường chính {did} (M8)")
                    break
        dau = {p for _, a, b in doan.get(m, []) for p in (a, b)}
        for gid, gx, gy in cg:
            if (gx, gy) not in dau:
                loi.append(f"{m}: cổng {gid} không nằm trên đường chính (map_duong.csv)")
            if bai and min(math.dist((x, y), (gx, gy)) - r for _, x, y, r in bai) / TOC_CHAY > 8:
                loi.append(f"{m}: từ {gid} tới bãi gần nhất > 8 giây")
    return loi


def bang_di_bo(spawn, gates, maps):
    ra = ['| Map | Cổng | Bãi gần nhất | Giây tới bãi | Cổng xa nhất | Giây cổng↔cổng |', '| --- | --- | --- | --- | --- | --- |']
    for m in maps:
        cg = [(g['gate_id'], float(g['x_a']), float(g['y_a'])) for g in gates if g['map_a'] == m] + \
             [(g['gate_id'], float(g['x_b']), float(g['y_b'])) for g in gates if g['map_b'] == m]
        bai = [(s['khu'], float(s['tam_x']), float(s['tam_y']), float(s['ban_kinh'])) for s in spawn if s['map_id'] == m]
        for gid, x, y in cg:
            if bai:
                k, bx, by, r = min(bai, key=lambda b: math.dist((b[1], b[2]), (x, y)) - b[3])
                tg = max(0, math.dist((bx, by), (x, y)) - r) / TOC_CHAY
                gan = f"{k} ({tg:.0f})"
            else:
                tg, gan = 0, '–'
            xa = max(((g2, math.dist((x, y), (x2, y2))) for g2, x2, y2 in cg if g2 != gid), key=lambda z: z[1], default=None)
            ra.append(f"| {m} | {gid} | {gan.split(' ')[0]} | {tg:.0f} | {xa[0] if xa else '–'} | {xa[1] / TOC_CHAY * 1.3:.0f} |" if xa else
                      f"| {m} | {gid} | {gan.split(' ')[0]} | {tg:.0f} | – | – |")
    return ra


def bang_thoi_gian(maps_rows, lv, mobs):
    ra = ['| Map | Level | Tu vi cần | GQĐ (2.000/GQĐ) | Quái phải hạ (50% tu vi) | Tu vi/con |', '| --- | --- | --- | --- | --- | --- |']
    for m in maps_rows:
        lo, hi = int(m['level_min']), int(m['level_max'])
        if m['loai'] != 'BAI' or hi == 0:
            continue
        can = sum(int(r['tu_vi_can']) for r in lv if lo <= int(r['level']) <= hi)
        gqd = sum(float(r['gio_qd_du_kien']) for r in lv if lo <= int(r['level']) <= hi)
        tv = [int(x['tu_vi']) for x in mobs if x['map_id'] == m['map_id']]
        tvc = sum(tv) / len(tv) if tv else 0
        ra.append(f"| {m['map_id']} {m['_ten']} | {lo}–{hi} | {can:,} | {gqd:.1f} | {can * 0.5 / tvc:,.0f} | {tvc:.0f} |".replace(',', '.'))
    return ra


if __name__ == '__main__':
    # v12: đo mọi map có bãi quái thuộc lớp chọn (mặc định lớp 1 và 2). Dùng: ... [data] [--lop 1,2]
    LOP = sys.argv[sys.argv.index('--lop') + 1].split(',') if '--lop' in sys.argv else ['1', '2']
    spawn, gates, maps, lv, mobs = rd('spawn.csv'), rd('map_gate.csv'), rd('map.csv'), rd('level_exp.csv'), rd('mob.csv')
    lop = {r['doi_tuong_id']: r['lop'] for r in rd('lop_noi_dung.csv')}
    co_bai = {s['map_id'] for s in spawn}
    L1 = [m['map_id'] for m in maps if lop.get(m['map_id']) in LOP and m['map_id'] in co_bai]
    b1, loi1 = bang_cung_quai(spawn, L1)
    print(f"## Cân bằng map lớp {', '.join(LOP)} ({len(L1)} map có bãi quái)\n")
    print('### 1. Cung quái mỗi bãi\n'); print('\n'.join(b1))
    loi2 = kiem_hinh(spawn, gates, maps, L1)
    print('\n### 1b. Luật vị trí\n'); print('\n'.join('- ✗ ' + x for x in loi2) or '- ✓ Mọi bãi đạt 5 luật vị trí')
    hub = [m['map_id'] for m in maps if lop.get(m['map_id']) in LOP and m['loai'] in ('THON', 'THANH')]
    print('\n### 2. Đi bộ (4 ô/giây; cổng↔cổng nhân 1,3 vì đường uốn)\n'); print('\n'.join(bang_di_bo(spawn, gates, L1 + hub)))
    print('\n### 3. Thời gian ở map\n'); print('\n'.join(bang_thoi_gian([m for m in maps if m['map_id'] in L1], lv, mobs)))
    print(f'\nTỔNG: {loi1} bãi trượt cung quái, {len(loi2)} lỗi vị trí')
    sys.exit(1 if loi1 or loi2 else 0)
