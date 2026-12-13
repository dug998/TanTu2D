#!/usr/bin/env python3
"""Công cụ cho 4 câu lệnh của khách hàng (Q102). Chỉ dùng thư viện chuẩn, chạy được Windows / macOS / Linux.

  python tools/ban_giao.py gui              -> nén cả dự án vào _gui/TanTu_bangiao_<ngày_giờ>.zip
  python tools/ban_giao.py nhan [file.zip]  -> tìm zip bàn giao mới nhất, sao lưu bản đang có, giải nén đè
  python tools/ban_giao.py tailieu [file]   -> tìm zip tài liệu mới nhất, thay docs/gdd/
  python tools/ban_giao.py asset [file|thư mục] -> giải nén zip asset vào ref/asset/<ngày>/, khớp asset_id, kiểm kích thước

Không bao giờ hỏi. Mọi kết quả in ra màn hình và ghi docs/NHAT_KY.md.
"""
import csv, datetime, glob, os, re, shutil, struct, sys, zipfile

GOC = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
BO_QUA = {'Library', 'Temp', 'obj', 'bin', 'Logs', 'Build', 'Builds', '.vs', '.idea', '_gui', '_nhan', '_cu',
          'UserSettings', 'MemoryCaptures', 'node_modules', '__pycache__', '.gradle'}
BAY_GIO = datetime.datetime.now().strftime('%Y%m%d_%H%M')


def p(*a):
    return os.path.join(GOC, *a)


def ghi_nhat_ky(dong):
    os.makedirs(p('docs'), exist_ok=True)
    with open(p('docs', 'NHAT_KY.md'), 'a', encoding='utf-8') as f:
        f.write(f"- {datetime.datetime.now():%Y-%m-%d %H:%M} · {dong}\n")
    print(dong)


def zip_moi_nhat(mau, cho=('', '_nhan', 'ref')):
    ds = []
    for c in cho:
        ds += glob.glob(p(c, mau)) if c else glob.glob(p(mau))
    ds = [x for x in ds if os.path.isfile(x)]
    return max(ds, key=os.path.getmtime) if ds else None


def da_xu_ly(f):
    os.makedirs(p('_nhan', 'da_xu_ly'), exist_ok=True)
    dich = p('_nhan', 'da_xu_ly', os.path.basename(f))
    if os.path.abspath(f) != os.path.abspath(dich):
        shutil.move(f, dich)


# ---------- GỬI BÀN GIAO ----------
def gui():
    os.makedirs(p('_gui'), exist_ok=True)
    ra = p('_gui', f'TanTu_bangiao_{BAY_GIO}.zip')
    n = 0
    with zipfile.ZipFile(ra, 'w', zipfile.ZIP_DEFLATED) as z:
        for goc, thu_muc, tep in os.walk(GOC):
            thu_muc[:] = [d for d in thu_muc if d not in BO_QUA]
            for t in tep:
                if t.endswith('.zip') and goc == GOC:
                    continue
                duong = os.path.join(goc, t)
                z.write(duong, os.path.relpath(duong, GOC))
                n += 1
    mb = os.path.getsize(ra) / 1e6
    ghi_nhat_ky(f"GỬI BÀN GIAO: {os.path.relpath(ra, GOC)} · {n} tệp · {mb:.1f} MB")


# ---------- NHẬN BÀN GIAO ----------
def nhan(f=None):
    f = f or zip_moi_nhat('TanTu_bangiao_*.zip')
    if not f:
        sys.exit('Không thấy file TanTu_bangiao_*.zip ở gốc dự án hoặc _nhan/. Hãy chép file bàn giao vào đây rồi chạy lại.')
    with zipfile.ZipFile(f) as z:
        ten = z.namelist()
        # bản đang có: sao lưu những tệp sẽ bị đè
        sao = p('_cu', BAY_GIO)
        cu = [x for x in ten if os.path.isfile(p(x))]
        for x in cu:
            os.makedirs(os.path.dirname(os.path.join(sao, x)), exist_ok=True)
            shutil.copy2(p(x), os.path.join(sao, x))
        z.extractall(GOC)
    da_xu_ly(f)
    ghi_nhat_ky(f"NHẬN BÀN GIAO: {os.path.basename(f)} · {len(ten)} tệp · sao lưu {len(cu)} tệp cũ vào _cu/{BAY_GIO}/")


# ---------- CẬP NHẬT TÀI LIỆU ----------
def tai_lieu(f=None):
    f = f or zip_moi_nhat('TanTu_GDD_*.zip')
    if not f:
        sys.exit('Không thấy file TanTu_GDD_*.zip ở gốc dự án hoặc _nhan/.')
    tam = p('_nhan', 'giai_nen_' + BAY_GIO)
    with zipfile.ZipFile(f) as z:
        z.extractall(tam)
    nguon = next((os.path.dirname(x) for x in glob.glob(os.path.join(tam, '**', 'so_quyet_dinh.md'), recursive=True)), None)
    if not nguon:
        sys.exit('Zip không có so_quyet_dinh.md: không phải gói tài liệu.')
    dich = p('docs', 'gdd')
    q_cu = set(re.findall(r'^\| (Q\d+) ', open(os.path.join(dich, 'so_quyet_dinh.md'), encoding='utf-8').read(), re.M)) \
        if os.path.exists(os.path.join(dich, 'so_quyet_dinh.md')) else set()
    if os.path.exists(dich):
        shutil.move(dich, p('_cu', BAY_GIO, 'gdd'))
    shutil.copytree(nguon, dich)
    shutil.rmtree(tam, ignore_errors=True)
    q_moi = re.findall(r'^\| (Q\d+) ', open(os.path.join(dich, 'so_quyet_dinh.md'), encoding='utf-8').read(), re.M)
    them = [q for q in q_moi if q not in q_cu]
    # CLAUDE.md và lệnh: tài liệu mới thắng
    for a, b in (('GOI_LOP1/CLAUDE.md', 'CLAUDE.md'),):
        if os.path.exists(os.path.join(dich, a)):
            shutil.copy2(os.path.join(dich, a), p(b))
    if os.path.isdir(os.path.join(dich, 'GOI_LOP1', 'lenh')):
        os.makedirs(p('.claude', 'commands'), exist_ok=True)
        for x in glob.glob(os.path.join(dich, 'GOI_LOP1', 'lenh', '*.md')):
            shutil.copy2(x, p('.claude', 'commands', os.path.basename(x)))
    # Skill và subagent của Claude Code (file 46, bản v12): thay nguyên thư mục mỗi lần cập nhật
    for con, dich_con in (('skills', 'skills'), ('agents', 'agents')):
        nguon_con = os.path.join(dich, 'GOI_LOP1', con)
        if os.path.isdir(nguon_con):
            shutil.rmtree(p('.claude', dich_con), ignore_errors=True)
            shutil.copytree(nguon_con, p('.claude', dich_con))
    for x in ('tools',):
        if os.path.isdir(os.path.join(dich, x)):
            shutil.copytree(os.path.join(dich, x), p(x), dirs_exist_ok=True)
    da_xu_ly(f)
    moi = (f"lần đầu, {q_moi[0]}–{q_moi[-1]}" if not q_cu and q_moi else ', '.join(them) or 'không có')
    ghi_nhat_ky(f"CẬP NHẬT TÀI LIỆU: {os.path.basename(f)} · quyết định mới: {moi}")


# ---------- CẬP NHẬT ASSET ----------
def kich_thuoc_png(duong):
    with open(duong, 'rb') as t:
        d = t.read(24)
    if d[:8] != b'\x89PNG\r\n\x1a\n':
        return None
    return struct.unpack('>II', d[16:24])


def asset(f=None):
    f = f or zip_moi_nhat('*.zip', cho=('ref', '_nhan'))
    if f and not os.path.isdir(f) and os.path.basename(f).startswith(('TanTu_GDD_', 'TanTu_bangiao_')):
        sys.exit('File zip mới nhất là gói tài liệu / bàn giao, không phải ảnh.')
    if not f:
        sys.exit('Không thấy file zip asset trong ref/ hoặc _nhan/.')
    if os.path.isdir(f):                      # chạy lại trên thư mục đã giải nén (sau khi đổi tên ảnh theo asset_id)
        dot = os.path.abspath(f)
    else:
        dot = p('ref', 'asset', BAY_GIO)
        with zipfile.ZipFile(f) as z:
            z.extractall(dot)
    ds = {r['asset_id']: r for r in csv.DictReader(open(p('docs', 'gdd', 'data', 'asset_list.csv'), encoding='utf-8'))}
    try:                                   # khóa style: ép lưới pixel, nền, 40 màu, viền (tools/khoa_style.py)
        sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
        import khoa_style
        bang, toi = khoa_style.bang_mau()
        can = khoa_style.kich_thuoc_can()
    except SystemExit:
        sys.exit('Thiếu Pillow. Chạy: pip install Pillow  rồi gõ lại "Cập nhật asset".')
    ids = sorted(ds, key=len, reverse=True)
    khop, lech, la = [], [], []
    for goc, _, tep in os.walk(dot):
        for t in tep:
            if not t.lower().endswith(('.png', '.webp', '.jpg', '.jpeg', '.gif')):
                continue
            ten = os.path.splitext(t)[0]
            aid = next((i for i in ids if ten == i or ten.startswith(i + '_')), None)
            duong = os.path.join(goc, t)
            if not aid:
                la.append(os.path.relpath(duong, GOC))       # concept / key art / tên sai: chỉ để tham chiếu
                continue
            im, kq = khoa_style.chuan_hoa(duong, bang, toi, can)
            if not kq['dat']:
                lech.append((aid, os.path.relpath(duong, GOC), f"lệch màu {kq['lech']:.0%}, viền tối {kq['vien']:.0%} {kq['ghi']}"))
                continue
            khop.append((aid, os.path.relpath(duong, GOC), im.size))
            dich = p('client', 'Assets', 'Art', aid.split('_')[0], os.path.splitext(t)[0] + '.png')
            os.makedirs(os.path.dirname(dich), exist_ok=True)
            im.save(dich)
    with open(p('docs', 'ASSET_BAO_CAO.md'), 'a', encoding='utf-8') as b:
        b.write(f"\n## Đợt {BAY_GIO} · {os.path.basename(f)}\n\n- Vào game: {len(khop)}\n- Trượt khóa style hoặc kích thước (giữ ảnh tạm, làm lại): {len(lech)}\n- Không khớp asset_id (chỉ tham chiếu): {len(la)}\n")
        for aid, d, ly_do in lech:
            b.write(f"  - LÀM LẠI {aid}: {d} – {ly_do} (cần {ds[aid]['kich_thuoc']})\n")
        for d in la:
            b.write(f"  - THAM CHIẾU {d}\n")
    if not os.path.isdir(f):
        da_xu_ly(f)
    ghi_nhat_ky(f"CẬP NHẬT ASSET: {os.path.basename(f.rstrip('/\\'))} · vào game {len(khop)} · lệch {len(lech)} · tham chiếu {len(la)} (chi tiết docs/ASSET_BAO_CAO.md)")


if __name__ == '__main__':
    lenh = sys.argv[1] if len(sys.argv) > 1 else ''
    tep = sys.argv[2] if len(sys.argv) > 2 else None
    {'gui': lambda: gui(), 'nhan': lambda: nhan(tep), 'tailieu': lambda: tai_lieu(tep), 'asset': lambda: asset(tep)}.get(
        lenh, lambda: sys.exit(__doc__))()
