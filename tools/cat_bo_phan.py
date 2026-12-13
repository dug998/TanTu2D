#!/usr/bin/env python3
"""Cắt và kiểm tra tờ bộ phận nhân vật theo khuôn JSON (docs/A0_KY_THUAT.md §5).

Cách dùng:
  python tools/cat_bo_phan.py <anh.png> --khuon tools/khuon_nv.json
      [--ra Assets/_MainProject/Resources/Rig/BoPhan]
      [--ma <mã, mặc định = tên file không đuôi>]

Mã thoát:
  0: mọi ô bộ phận đều đạt.
  1: có ít nhất một ô bộ phận trượt (chấm khớp lệch > 2 px).
  2: lỗi đầu vào hoặc ảnh vẫn sai kích thước sau khi thu về lưới gốc.
"""
import argparse
from collections import Counter
import json
import os
import sys

try:
    from PIL import Image
except ImportError:
    sys.exit('Thiếu Pillow. Chạy: pip install Pillow rồi thử lại.')

THU_MUC_TOOLS = os.path.dirname(os.path.abspath(__file__))
if THU_MUC_TOOLS not in sys.path:
    sys.path.insert(0, THU_MUC_TOOLS)

import khoa_style

MAU_CHAM_KHOP = (0xF0, 0x53, 0x3A)  # #F0533A
SAI_SO_MAU = 24
LECH_TOI_DA = 2
NGUONG_ALPHA = 128
HUONG_KE_4 = ((-1, 0), (1, 0), (0, -1), (0, 1))
THU_MUC_RA_MAC_DINH = os.path.join('Assets', '_MainProject', 'Resources', 'Rig', 'BoPhan')


def tao_bo_phan_tich_tham_so():
    """Tạo bộ phân tích tham số dòng lệnh."""
    bo = argparse.ArgumentParser(
        description='Kiểm tra chấm khớp, xóa chấm và chuẩn hóa tờ bộ phận theo khuôn JSON.'
    )
    bo.add_argument('anh', help='Đường dẫn ảnh PNG tờ bộ phận đầu vào.')
    bo.add_argument('--khuon', required=True, help='Đường dẫn file khuôn JSON (vd: tools/khuon_nv.json).')
    bo.add_argument(
        '--ra',
        default=THU_MUC_RA_MAC_DINH,
        help='Thư mục ghi ảnh sạch và báo cáo JSON (mặc định: %(default)s).',
    )
    bo.add_argument(
        '--ma',
        default=None,
        help='Mã bộ phận đầu ra (mặc định: tên file ảnh không đuôi).',
    )
    return bo


def doc_khuon(duong_khuon):
    """Đọc file khuôn JSON và kiểm tra các trường bắt buộc."""
    with open(duong_khuon, 'r', encoding='utf-8') as f:
        du_lieu = json.load(f)
    for khoa in ('oW', 'oH', 'cot', 'hang', 'boPhan'):
        if khoa not in du_lieu:
            raise ValueError(f'File khuôn thiếu trường "{khoa}": {duong_khuon}')
    for khoa in ('oW', 'oH', 'cot', 'hang'):
        if int(du_lieu[khoa]) <= 0:
            raise ValueError(f'Trường "{khoa}" trong khuôn phải > 0: {duong_khuon}')
    return du_lieu


def chuan_hoa_pha(pha, k):
    """Đưa độ lệch pha về vùng gần 0 để tránh mất cột/hàng đầu do sai số dấu phẩy động."""
    x0 = pha % k
    if x0 > k - 0.5:
        x0 -= k
    return x0


def thu_ve_luoi_goc(im):
    """Dò lưới pixel bằng khoa_style.do_luoi và lấy mẫu tâm từng ô để thu về lưới gốc."""
    k, phx, phy = khoa_style.do_luoi(im)
    if k <= 1.5:
        return im, 1.0
    rong_goc, cao_goc = im.size
    x0 = chuan_hoa_pha(phx, k)
    y0 = chuan_hoa_pha(phy, k)
    rong_moi = int((rong_goc - x0) / k + 0.25)
    cao_moi = int((cao_goc - y0) / k + 0.25)
    if rong_moi <= 0 or cao_moi <= 0:
        return im, round(k, 2)
    src = im.load()
    moi = Image.new('RGBA', (rong_moi, cao_moi))
    dst = moi.load()
    for y in range(cao_moi):
        sy = max(0, min(cao_goc - 1, int(y0 + (y + 0.5) * k)))
        for x in range(rong_moi):
            sx = max(0, min(rong_goc - 1, int(x0 + (x + 0.5) * k)))
            dst[x, y] = src[sx, sy]
    return moi, round(k, 2)


def tai_bang_mau():
    """Tải bảng 40 màu từ khoa_style; trả về None nếu không tìm thấy file style."""
    try:
        bang, _ = khoa_style.bang_mau()
        return bang
    except (OSError, TypeError, ValueError):
        return None


def ep_bang_mau(im, bang):
    """Chuẩn hóa alpha nhị phân (0 hoặc 255) và ép về bảng 40 màu bằng khoa_style.gan_nhat."""
    px = im.load()
    rong, cao = im.size
    cache = {}
    for y in range(cao):
        for x in range(rong):
            r, g, b, a = px[x, y]
            if a < NGUONG_ALPHA:
                px[x, y] = (0, 0, 0, 0)
                continue
            if bang is None:
                px[x, y] = (r, g, b, 255)
                continue
            mau = cache.get((r, g, b))
            if mau is None:
                mau = khoa_style.gan_nhat((r, g, b), bang)
                cache[(r, g, b)] = mau
            px[x, y] = (mau[0], mau[1], mau[2], 255)
    return im


def la_mau_cham(rgba):
    """Kiểm tra pixel có đủ đục và khớp màu chấm khớp #F0533A trong ngưỡng sai số hay không."""
    r, g, b, a = rgba
    if a < NGUONG_ALPHA:
        return False
    return (
        abs(r - MAU_CHAM_KHOP[0]) <= SAI_SO_MAU
        and abs(g - MAU_CHAM_KHOP[1]) <= SAI_SO_MAU
        and abs(b - MAU_CHAM_KHOP[2]) <= SAI_SO_MAU
    )


def tim_cham_khop(px, o_x, o_y, o_w, o_h, khop_x, khop_y):
    """Tìm pixel chấm khớp trong ô; nếu có nhiều pixel thì chọn pixel gần (khop_x, khop_y) nhất."""
    tot_nhat = None
    khoa_tot_nhat = None
    for ly in range(o_h):
        gy = o_y + ly
        for lx in range(o_w):
            if not la_mau_cham(px[o_x + lx, gy]):
                continue
            dx = lx - khop_x
            dy = ly - khop_y
            khoa = (dx * dx + dy * dy, max(abs(dx), abs(dy)), ly, lx)
            if khoa_tot_nhat is None or khoa < khoa_tot_nhat:
                khoa_tot_nhat = khoa
                tot_nhat = (lx, ly)
    return tot_nhat


def xoa_cham_khop(px, o_x, o_y, o_w, o_h, lx, ly):
    """Xóa 1 pixel chấm khớp dựa vào 4 pixel kề trong cùng ô."""
    gx = o_x + lx
    gy = o_y + ly
    so_trong_suot = 0
    mau_ke = []
    for dx, dy in HUONG_KE_4:
        nx = lx + dx
        ny = ly + dy
        if nx < 0 or nx >= o_w or ny < 0 or ny >= o_h:
            so_trong_suot += 1
            continue
        rgba = px[o_x + nx, o_y + ny]
        if rgba[3] < NGUONG_ALPHA:
            so_trong_suot += 1
        else:
            mau_ke.append((rgba[0], rgba[1], rgba[2], 255))
    if so_trong_suot >= 2 or not mau_ke:
        px[gx, gy] = (0, 0, 0, 0)
        return
    mau_chon = Counter(mau_ke).most_common(1)[0][0]
    px[gx, gy] = mau_chon


def kiem_tra_tat_ca_o(px, khuon):
    """Dò chấm khớp trên toàn bộ ô bộ phận theo khuôn trước khi ép bảng màu."""
    o_w = int(khuon['oW'])
    o_h = int(khuon['oH'])
    ket_qua = []
    for chi_so, bp in enumerate(khuon['boPhan']):
        ten = bp['ten']
        o_x = int(bp['oX'])
        o_y = int(bp['oY'])
        khop_x = int(bp['khopX'])
        khop_y = int(bp['khopY'])
        cham = tim_cham_khop(px, o_x, o_y, o_w, o_h, khop_x, khop_y)
        if cham is None:
            dx, dy = 0, 0
            dat = True
            thay_cham = False
        else:
            dx = cham[0] - khop_x
            dy = cham[1] - khop_y
            dat = max(abs(dx), abs(dy)) <= LECH_TOI_DA
            thay_cham = True
        ket_qua.append({
            'chi_so': chi_so,
            'cot': o_x // o_w,
            'hang': o_y // o_h,
            'o_x': o_x,
            'o_y': o_y,
            'ten': ten,
            'cham': cham,
            'lech': [dx, dy],
            'dat': dat,
            'thay_cham': thay_cham,
        })
    return ket_qua


def xu_ly_to_bo_phan(im, khuon):
    """Dò chấm khớp, ép bảng màu, rồi xóa các chấm khớp đã phát hiện."""
    im_sach = im.copy()
    ket_qua = kiem_tra_tat_ca_o(im_sach.load(), khuon)
    bang = tai_bang_mau()
    ep_bang_mau(im_sach, bang)
    px = im_sach.load()
    o_w = int(khuon['oW'])
    o_h = int(khuon['oH'])
    for muc in ket_qua:
        if muc['cham'] is not None:
            lx, ly = muc['cham']
            xoa_cham_khop(px, muc['o_x'], muc['o_y'], o_w, o_h, lx, ly)
    return im_sach, ket_qua


def tao_bao_cao(ma, ket_qua):
    """Tạo từ điển báo cáo JSON đúng định dạng A0_KY_THUAT.md §5."""
    danh_sach_o = [
        {'ten': muc['ten'], 'lech': muc['lech'], 'dat': muc['dat']}
        for muc in ket_qua
    ]
    return {
        'ma': ma,
        'dat': all(muc['dat'] for muc in ket_qua),
        'o': danh_sach_o,
    }


def ghi_ket_qua(im_sach, bao_cao, ma, thu_muc_ra):
    """Ghi ảnh sạch <ra>/<ma>.png và báo cáo <ra>/<ma>.bao_cao.json."""
    os.makedirs(thu_muc_ra, exist_ok=True)
    duong_anh_ra = os.path.join(thu_muc_ra, f'{ma}.png')
    duong_bao_cao = os.path.join(thu_muc_ra, f'{ma}.bao_cao.json')
    im_sach.save(duong_anh_ra)
    with open(duong_bao_cao, 'w', encoding='utf-8') as f:
        json.dump(bao_cao, f, ensure_ascii=False, indent=2)
    return duong_anh_ra, duong_bao_cao


def in_bang_ket_qua(ket_qua, ma, k_luoi, duong_anh_ra, duong_bao_cao):
    """In cảnh báo thiếu chấm khớp và bảng tổng hợp kết quả theo từng ô."""
    for muc in ket_qua:
        if not muc['thay_cham']:
            print(
                f"Cảnh báo: ô ({muc['cot']},{muc['hang']}) [{muc['ten']}] không thấy chấm khớp #F0533A, coi như lệch (0, 0).",
                file=sys.stderr,
            )
    print(f'Mã: {ma} (lưới k={k_luoi})')
    print('| Ô | Bộ phận | Lệch (dx, dy) | Kết quả |')
    print('| --- | --- | --- | --- |')
    so_dat = 0
    for muc in ket_qua:
        dx, dy = muc['lech']
        trang_thai = 'ĐẠT' if muc['dat'] else 'TRƯỢT'
        if not muc['thay_cham']:
            trang_thai = 'ĐẠT (thiếu chấm)'
        if muc['dat']:
            so_dat += 1
        print(f"| ({muc['cot']},{muc['hang']}) | {muc['ten']} | ({dx:+d}, {dy:+d}) | {trang_thai} |")
    print(f'Tổng: ĐẠT {so_dat}/{len(ket_qua)} ô. Ảnh: {duong_anh_ra} · Báo cáo: {duong_bao_cao}')


def main(argv=None):
    """Điểm vào chính của chương trình. Trả mã thoát 0 (đạt), 1 (có ô trượt), 2 (lỗi cỡ/tệp)."""
    bo = tao_bo_phan_tich_tham_so()
    tham_so = bo.parse_args(argv)

    if not os.path.isfile(tham_so.anh):
        print(f'Lỗi: không tìm thấy file ảnh "{tham_so.anh}".', file=sys.stderr)
        return 2
    if not os.path.isfile(tham_so.khuon):
        print(f'Lỗi: không tìm thấy file khuôn "{tham_so.khuon}".', file=sys.stderr)
        return 2

    try:
        khuon = doc_khuon(tham_so.khuon)
    except (OSError, ValueError, json.JSONDecodeError) as loi:
        print(f'Lỗi đọc khuôn: {loi}', file=sys.stderr)
        return 2

    rong_can = int(khuon['cot']) * int(khuon['oW'])
    cao_can = int(khuon['hang']) * int(khuon['oH'])

    try:
        with Image.open(tham_so.anh) as im_mo:
            im = im_mo.convert('RGBA')
    except OSError as loi:
        print(f'Lỗi mở ảnh "{tham_so.anh}": {loi}', file=sys.stderr)
        return 2

    k_luoi = 1.0
    if im.size != (rong_can, cao_can):
        im, k_luoi = thu_ve_luoi_goc(im)
        if im.size != (rong_can, cao_can):
            print(
                f'Lỗi: kích thước ảnh sau khi thu lưới (k={k_luoi}) là {im.size[0]}×{im.size[1]}, '
                f'cần đúng {rong_can}×{cao_can} theo khuôn "{tham_so.khuon}".',
                file=sys.stderr,
            )
            return 2

    ma = tham_so.ma if tham_so.ma else os.path.splitext(os.path.basename(tham_so.anh))[0]
    im_sach, ket_qua = xu_ly_to_bo_phan(im, khuon)
    bao_cao = tao_bao_cao(ma, ket_qua)
    duong_anh_ra, duong_bao_cao = ghi_ket_qua(im_sach, bao_cao, ma, tham_so.ra)
    in_bang_ket_qua(ket_qua, ma, k_luoi, duong_anh_ra, duong_bao_cao)
    return 0 if bao_cao['dat'] else 1


if __name__ == '__main__':
    if hasattr(sys.stdout, 'reconfigure'):
        sys.stdout.reconfigure(encoding='utf-8', errors='replace')
    if hasattr(sys.stderr, 'reconfigure'):
        sys.stderr.reconfigure(encoding='utf-8', errors='replace')
    sys.exit(main(sys.argv[1:]))
