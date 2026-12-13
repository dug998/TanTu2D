#!/usr/bin/env python3
"""Khóa style ảnh Gemini / PixelLab về đúng một kiểu (Q103). Cần Pillow: pip install Pillow

  python tools/khoa_style.py <ảnh hoặc thư mục> [--ra thư_mục_ra]

Mỗi ảnh đi qua 5 bước, kết quả in bảng và ghi ảnh đã chuẩn hóa (cùng tên) vào thư mục ra:
  1. Lưới pixel: ảnh AI thường là "pixel giả" phóng to (mỗi pixel vẽ = k×k pixel thật).
     Dò k theo vị trí đổi màu + kiểm từng ô k×k một màu, thu về đúng lưới gốc. Không dò được thì giữ nguyên, báo.
  2. Nền trong suốt: alpha < 128 → 0, còn lại → 255 (cấm nửa trong suốt).
  3. Ép bảng 40 màu (docs/gdd/22_style_vfx_am_thanh.md §1.1): mỗi pixel về màu gần nhất.
     Đo LỆCH = % pixel phải dời màu xa (> 40 theo khoảng cách RGB). Lệch > 20% → Gemini đã trôi style: TRƯỢT.
  4. Viền: ≥ 60% pixel mép ngoài phải là màu nhóm tối (4 màu đầu của bảng). Không đạt → TRƯỢT. Ảnh UI_ (viền vàng đồng) và TS_ (tileset ghép liền, không viền) bỏ qua.
  5. Kích thước: so với asset_list (sheet: cao đúng khung, rộng là bội số khung). Thiếu / thừa ≤ 4 px thì tự chèn / cắt nền trong suốt.

Trượt bước 3 hoặc 4 = ảnh lệch kiểu so với mẫu chuẩn: không đưa vào game, ghi vào danh sách làm lại.
"""
import csv, glob, os, re, sys

try:
    from PIL import Image
except ImportError:
    sys.exit('Thiếu Pillow. Chạy: pip install Pillow  rồi chạy lại.')

GOC = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))


def tim(*ung_vien):
    for p in ung_vien:
        if os.path.exists(p):
            return p
    return None


def bang_mau():
    f = tim(os.path.join(GOC, 'docs', 'gdd', '22_style_vfx_am_thanh.md'), os.path.join(GOC, '22_style_vfx_am_thanh.md'))
    txt = open(f, encoding='utf-8').read()
    doan = txt[txt.index('### 1.1'):txt.index('### 1.2')]
    ma = []
    for h in re.findall(r'#([0-9A-Fa-f]{6})', doan):
        c = tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))
        if c not in ma:
            ma.append(c)
    return ma, ma[:4]           # dòng "Tối, viền" là dòng đầu bảng


def mau_ui():
    """5 màu riêng của UI (file 22 §1.3, dòng 'Bảng màu UI'). Ảnh UI_ dùng 40 + 5 màu này."""
    f = tim(os.path.join(GOC, 'docs', 'gdd', '22_style_vfx_am_thanh.md'), os.path.join(GOC, '22_style_vfx_am_thanh.md'))
    dong = next(l for l in open(f, encoding='utf-8') if 'Bảng màu UI' in l)
    dong = dong.split('cộng', 1)[1].split('Ảnh có mã', 1)[0]
    return [tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) for h in re.findall(r'#([0-9A-Fa-f]{6})', dong)]


def kich_thuoc_can():
    f = tim(os.path.join(GOC, 'docs', 'gdd', 'data', 'asset_list.csv'), os.path.join(GOC, 'data', 'asset_list.csv'))
    ra = {}
    for r in csv.DictReader(open(f, encoding='utf-8')):
        m = re.match(r'(\d+)×(\d+)', r['kich_thuoc'])
        ra[r['asset_id']] = (int(m[1]), int(m[2])) if m else None
    return ra


def do_luoi(im):
    """Dò cỡ ô pixel p (có thể lẻ, vd 12,75 – ảnh AI hay phóng tỉ lệ lẻ) và độ lệch pha.
    Lấy vị trí đổi màu theo hàng / cột; với mỗi p thử, đo tỉ lệ vị trí đổi màu rơi gần bội số của p.
    Chọn p lớn nhất có điểm ≥ 97% điểm cao nhất (tránh chọn 2p, 3p). Trả (p, pha_x, pha_y); p = 1 là pixel thật."""
    import math as _m
    w, h = im.size
    px = im.load()
    khac = lambda a, b: abs(a[0] - b[0]) + abs(a[1] - b[1]) + abs(a[2] - b[2]) + abs(a[3] - b[3]) > 60
    dx, dy = [], []
    for y in range(0, h, max(1, h // 96)):
        dx += [x for x in range(1, w) if khac(px[x, y], px[x - 1, y])]
    for x in range(0, w, max(1, w // 96)):
        dy += [y for y in range(1, h) if khac(px[x, y], px[x, y - 1])]
    if len(dx) + len(dy) < 40:
        return 1, 0.0, 0.0

    def diem(ds, p):
        if not ds:
            return 0, 0.0
        c = sum(_m.cos(2 * _m.pi * d / p) for d in ds); s_ = sum(_m.sin(2 * _m.pi * d / p) for d in ds)
        pha = (_m.atan2(s_, c) / (2 * _m.pi) * p) % p
        trung = sum(1 for d in ds if min((d - pha) % p, p - (d - pha) % p) <= max(0.6, 0.15 * p))
        return trung / len(ds), pha

    ket = []
    p = 2.0
    while p <= 40.0 and min(w, h) / p >= 8:
        ax, phx = diem(dx, p); ay, phy = diem(dy, p)
        ket.append(((ax + ay) / 2, p, phx, phy))
        p = round(p + 0.05, 2)
    if not ket:
        return 1, 0.0, 0.0
    cao = max(k[0] for k in ket)
    if cao < 0.6:
        return 1, 0.0, 0.0

    def deu(p, phx, phy):
        """Tỉ lệ ô (có phần đặc) mà 5 điểm trong ô cùng một màu. Ô sai cỡ sẽ cắt ngang mép hình → không đều."""
        x0, y0 = phx % p, phy % p
        tong = dung = 0
        y = y0
        while y + p <= h:
            x = x0
            while x + p <= w:
                tam = px[int(x + p / 2), int(y + p / 2)]
                diem5 = [px[int(x + p * a), int(y + p * b)] for a, b in ((0.2, 0.2), (0.8, 0.2), (0.2, 0.8), (0.8, 0.8))]
                if tam[3] >= 128 or any(d[3] >= 128 for d in diem5):
                    tong += 1
                    dung += all(not khac(d, tam) for d in diem5)
                x += p
            y += p
        return dung / tong if tong else 0

    # đoạn cùng màu trên mỗi hàng: ảnh pixel thật có nhiều đoạn 1–2 px (viền 1 px); ảnh phóng ×p thì đoạn ≥ p
    doan = []
    for y in range(0, h, max(1, h // 96)):
        bd = None
        for x in range(1, w + 1):
            if x == w or khac(px[x, y], px[x - 1, y]):
                if bd is not None and px[x - 1, y][3] >= 128:
                    doan.append(x - bd)
                bd = x
            elif bd is None:
                bd = x - 1

    def ngan(p):
        return sum(1 for d in doan if d <= 0.5 * p) / len(doan) if doan else 1

    for d, p, phx, phy in sorted((k for k in ket if k[0] >= 0.97 * cao), key=lambda k: -k[1]):
        if ngan(p) <= 0.35 and deu(p, phx, phy) >= 0.9:
            return p, phx, phy
    return 1, 0.0, 0.0


def gan_nhat(c, bang):
    return min(bang, key=lambda b: (b[0] - c[0]) ** 2 + (b[1] - c[1]) ** 2 + (b[2] - c[2]) ** 2)


def mau_moi_truong():
    """6 màu môi trường (file 22 §1.2, dòng 'Bảng màu môi trường'). Ảnh TS_, BLD_, OBJ_ dùng 40 + 6 màu này."""
    f = tim(os.path.join(GOC, 'docs', 'gdd', '22_style_vfx_am_thanh.md'), os.path.join(GOC, '22_style_vfx_am_thanh.md'))
    dong = next(l for l in open(f, encoding='utf-8') if 'Bảng màu môi trường' in l)
    dong = dong.split('cộng', 1)[1].split('Lấy từ', 1)[0]
    return [tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) for h in re.findall(r'#([0-9A-Fa-f]{6})', dong)]


def chuan_hoa(duong, bang, toi, can):
    ten = os.path.splitext(os.path.basename(duong))[0]
    aid = next((i for i in sorted(can, key=len, reverse=True) if ten == i or ten.startswith(i + '_')), None)
    if aid and aid.startswith('UI_'):
        bang = bang + mau_ui()
    elif ten.startswith(('TS_', 'BLD_', 'OBJ_')):
        bang = bang + mau_moi_truong()
    im = Image.open(duong).convert('RGBA')
    k, phx, phy = do_luoi(im)
    if k > 1.5:   # lấy màu ở tâm mỗi ô (tránh mép ô bị nhòe), ô có thể lẻ
        W, H = im.size
        x0, y0 = phx % k, phy % k
        w, h = int((W - x0) / k), int((H - y0) / k)
        src = im.load()
        moi = Image.new('RGBA', (w, h))
        dst = moi.load()
        for y in range(h):
            for x in range(w):
                dst[x, y] = src[min(W - 1, int(x0 + (x + 0.5) * k)), min(H - 1, int(y0 + (y + 0.5) * k))]
        im = moi
    k = round(k, 2)
    px = im.load()
    w, h = im.size
    dac = xa = 0
    cache = {}
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a < 128:
                px[x, y] = (0, 0, 0, 0)
                continue
            dac += 1
            c = cache.get((r, g, b)) or cache.setdefault((r, g, b), gan_nhat((r, g, b), bang))
            if (c[0] - r) ** 2 + (c[1] - g) ** 2 + (c[2] - b) ** 2 > 40 ** 2:
                xa += 1
            px[x, y] = (*c, 255)
    # viền: pixel đặc có hàng xóm trong suốt
    vien = vien_toi = 0
    for y in range(h):
        for x in range(w):
            if px[x, y][3] and any(not (0 <= x + dx < w and 0 <= y + dy < h) or px[x + dx, y + dy][3] == 0
                                   for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                vien += 1
                vien_toi += px[x, y][:3] in toi
    lech = xa / dac if dac else 0
    ty_vien = vien_toi / vien if vien else 1
    ghi = []
    # kích thước theo asset_list
    kt = can.get(aid) if aid else None
    if kt:
        kw, kh = kt
        cw = max(kw, round(w / kw) * kw)
        if h < kh and w <= kw:   # PixelLab trả khung nhỏ hơn: chèn nền trong suốt, căn giữa, chạm đáy (không phóng to)
            moi = Image.new('RGBA', (kw, kh), (0, 0, 0, 0))
            moi.paste(im, ((kw - w) // 2, kh - h))
            im, ghi, (w, h), cw = moi, ghi + [f'chèn nền {w}×{h}→{kw}×{kh}'], (kw, kh), kw
        if abs(h - kh) <= 4 and abs(w - cw) <= 4 and (w, h) != (cw, kh):
            moi = Image.new('RGBA', (cw, kh), (0, 0, 0, 0))
            moi.paste(im.crop((0, 0, min(w, cw), min(h, kh))), ((cw - min(w, cw)) // 2, kh - min(h, kh)))
            im, ghi = moi, ghi + [f'chỉnh {w}×{h}→{cw}×{kh}']
        elif (w, h) != (cw, kh) and not (h == kh and w % kw == 0):
            ghi.append(f'SAI KÍCH THƯỚC {w}×{h}, cần cao {kh}, rộng bội {kw}')
    # nhân vật toàn thân: chiều cao phần đặc phải 60–68 px trong khung 96 (art bible §2)
    if aid and aid.startswith('CHR_') and kt and '_toan_than' in ten:   # ảnh toàn thân dáng chữ A (khuôn); tờ bộ phận thì cat_bo_phan.py kiểm theo ô
        f0 = im.crop((0, 0, kt[0], min(im.size[1], kt[1])))
        hop = f0.getbbox()
        cao = (hop[3] - hop[1]) if hop else 0
        if not 60 <= cao <= 68:
            ghi.append(f'SAI CHIỀU CAO nhân vật {cao} px (cần 60–68)')
    if (aid and aid.startswith('UI_')) or ten.startswith('TS_'):
        ty_vien = 1.0   # UI viền vàng đồng theo file 22 §1.3, không áp luật viền tối của sprite
    dat = lech <= 0.20 and ty_vien >= 0.60 and not any(g.startswith('SAI') for g in ghi)
    return im, dict(k=k, lech=lech, vien=ty_vien, aid=aid or '–', ghi='; '.join(ghi), dat=dat)


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    vao = sys.argv[1]
    ra = sys.argv[sys.argv.index('--ra') + 1] if '--ra' in sys.argv else os.path.join(vao if os.path.isdir(vao) else os.path.dirname(vao), '_chuan')
    os.makedirs(ra, exist_ok=True)
    bang, toi = bang_mau()
    can = kich_thuoc_can()
    tep = sorted(glob.glob(os.path.join(vao, '**', '*.png'), recursive=True)) if os.path.isdir(vao) else [vao]
    tep = [t for t in tep if os.sep + '_chuan' + os.sep not in t]
    print('| Ảnh | asset_id | Lưới (k) | Lệch màu | Viền tối | Ghi chú | Kết quả |\n| --- | --- | --- | --- | --- | --- | --- |')
    truot = 0
    for t in tep:
        im, kq = chuan_hoa(t, bang, toi, can)
        if kq['dat']:
            im.save(os.path.join(ra, os.path.basename(t)))
        truot += not kq['dat']
        print(f"| {os.path.basename(t)} | {kq['aid']} | {kq['k']} | {kq['lech']:.0%} | {kq['vien']:.0%} | {kq['ghi']} | {'ĐẠT' if kq['dat'] else 'TRƯỢT'} |")
    print(f'\nĐạt {len(tep) - truot}/{len(tep)}. Ảnh đạt đã chuẩn hóa ở {ra}')


if __name__ == '__main__':
    main()
