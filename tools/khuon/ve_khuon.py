#!/usr/bin/env python3
"""Sinh bộ khuôn nhân vật ghép xương (JSON + ảnh tham chiếu + tờ xám tạm) theo docs/A0_KY_THUAT.md (§2–§4).

Cách dùng:
    python tools/khuon/ve_khuon.py tools/khuon/nv_spec.json [thêm_spec...]
    python tools/khuon/ve_khuon.py                  (chạy mọi tools/khuon/*_spec.json)

Chỉ dùng Python 3 + Pillow.
"""
import glob
import json
import math
import os
import re
import sys

try:
    from PIL import Image
except ImportError:
    sys.exit('Thiếu Pillow. Chạy: pip install Pillow rồi chạy lại.')

GOC = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
LE_TOI_THIEU = 2

# Bảng màu chuẩn theo docs/A0_KY_THUAT.md §4
MAU_VIEN_HINH = (74, 71, 65, 255)      # #4A4741 – viền 1 px quanh mỗi bộ phận
MAU_VIEN_O = (110, 106, 99, 255)       # #6E6A63 – viền 1 px của ô
MAU_CHU = (154, 148, 138, 255)         # #9A948A – chữ tên bộ phận
MAU_KHOP = (240, 83, 58, 255)          # #F0533A – chấm khớp 1 px

MAU_XAM_DAU = (230, 230, 230, 255)     # #E6E6E6 – đầu
MAU_XAM_THAN = (201, 195, 184, 255)    # #C9C3B8 – thân
MAU_XAM_TAY_CHAN = (154, 148, 138, 255)  # #9A948A – tay / chân
MAU_XAM_TOC_VAT = (110, 106, 99, 255)  # #6E6A63 – tóc / vạt

MAU_HEX_RE = re.compile(r'^#([0-9A-Fa-f]{6})$')
LOAI_HINH_HOP_LE = ('chu_nhat', 'elip', 'doan', 'da_giac')

# Font bitmap 3×5 tự định nghĩa cho a–z, 0–9, '_' (mỗi ký tự gồm 5 hàng × 3 cột)
FONT_3X5 = {
    'a': ('010', '101', '111', '101', '101'),
    'b': ('110', '101', '110', '101', '110'),
    'c': ('011', '100', '100', '100', '011'),
    'd': ('110', '101', '101', '101', '110'),
    'e': ('111', '100', '110', '100', '111'),
    'f': ('111', '100', '110', '100', '100'),
    'g': ('011', '100', '101', '101', '011'),
    'h': ('101', '101', '111', '101', '101'),
    'i': ('111', '010', '010', '010', '111'),
    'j': ('001', '001', '001', '101', '010'),
    'k': ('101', '101', '110', '101', '101'),
    'l': ('100', '100', '100', '100', '111'),
    'm': ('101', '111', '111', '101', '101'),
    'n': ('110', '101', '101', '101', '101'),
    'o': ('010', '101', '101', '101', '010'),
    'p': ('110', '101', '110', '100', '100'),
    'q': ('010', '101', '101', '111', '001'),
    'r': ('110', '101', '110', '101', '101'),
    's': ('011', '100', '010', '001', '110'),
    't': ('111', '010', '010', '010', '010'),
    'u': ('101', '101', '101', '101', '111'),
    'v': ('101', '101', '101', '101', '010'),
    'w': ('101', '101', '111', '111', '101'),
    'x': ('101', '101', '010', '101', '101'),
    'y': ('101', '101', '010', '010', '010'),
    'z': ('111', '001', '010', '100', '111'),
    '0': ('111', '101', '101', '101', '111'),
    '1': ('010', '110', '010', '010', '111'),
    '2': ('110', '001', '010', '100', '111'),
    '3': ('110', '001', '010', '001', '110'),
    '4': ('101', '101', '111', '001', '001'),
    '5': ('111', '100', '110', '001', '110'),
    '6': ('011', '100', '111', '101', '111'),
    '7': ('111', '001', '010', '010', '010'),
    '8': ('111', '101', '111', '101', '111'),
    '9': ('111', '101', '111', '001', '110'),
    '_': ('000', '000', '000', '000', '111'),
    '-': ('000', '000', '111', '000', '000'),
    ' ': ('000', '000', '000', '000', '000'),
}


def cau_hinh_utf8_xuat():
    """Đảm bảo stdout/stderr in tiếng Việt không lỗi trên Windows."""
    if hasattr(sys.stdout, 'reconfigure'):
        sys.stdout.reconfigure(encoding='utf-8', errors='replace')
    if hasattr(sys.stderr, 'reconfigure'):
        sys.stderr.reconfigure(encoding='utf-8', errors='replace')


def mau_hex_sang_rgba(ma_hex):
    """Đổi chuỗi màu '#RRGGBB' sang bộ 4 số (R, G, B, 255)."""
    khop = MAU_HEX_RE.match(str(ma_hex).strip())
    if not khop:
        raise ValueError(f'Mã màu không hợp lệ: {ma_hex!r} (cần dạng #RRGGBB)')
    chuoi = khop.group(1)
    return (int(chuoi[0:2], 16), int(chuoi[2:4], 16), int(chuoi[4:6], 16), 255)


def suy_ma_thuong(ma):
    """Lấy phần sau 'KHUON_' viết thường (KHUON_NV_F -> nv_f, KHUON_4_CHAN -> 4_chan)."""
    chuoi = str(ma).strip()
    if chuoi.upper().startswith('KHUON_'):
        return chuoi[6:].lower()
    return chuoi.lower()


def mau_xam_bo_phan(ten):
    """Chọn màu xám tạm theo tên bộ phận (A0_KY_THUAT.md §4)."""
    t = str(ten).lower()
    if t == 'dau' or t.startswith('dau_'):
        return MAU_XAM_DAU
    if t.startswith(('toc', 'vat', 'canh', 'duoi')):
        return MAU_XAM_TOC_VAT
    if t.startswith(('tay', 'ban_tay', 'chan', 'dui', 'vai')):
        return MAU_XAM_TAY_CHAN
    return MAU_XAM_THAN


def la_so(gia_tri):
    """Kiểm tra giá trị là int/float hợp lệ (không phải bool)."""
    return isinstance(gia_tri, (int, float)) and not isinstance(gia_tri, bool)


def kiem_tra_cap_so_duong(spec, khoa, ds_loi):
    """Kiểm tra trường mảng 2 số nguyên dương như khung, o, luoi."""
    gt = spec.get(khoa)
    if not isinstance(gt, list) or len(gt) != 2 or not all(isinstance(v, int) and not isinstance(v, bool) and v > 0 for v in gt):
        ds_loi.append(f'Trường "{khoa}" phải là mảng 2 số nguyên dương.')
        return False
    return True


def kiem_tra_hinh_spec(ten_bp, hinh, ds_loi):
    """Kiểm tra dữ liệu hình học của một bộ phận."""
    if not isinstance(hinh, dict):
        ds_loi.append(f'Bộ phận "{ten_bp}": thiếu hoặc sai trường "hinh".')
        return
    loai = hinh.get('loai')
    if loai not in LOAI_HINH_HOP_LE:
        ds_loi.append(f'Bộ phận "{ten_bp}": loại hình "{loai}" không hợp lệ (chỉ nhận {", ".join(LOAI_HINH_HOP_LE)}).')
        return
    if loai in ('chu_nhat', 'elip'):
        for k in ('x', 'y', 'w', 'h'):
            if not la_so(hinh.get(k)):
                ds_loi.append(f'Bộ phận "{ten_bp}": hình {loai} thiếu hoặc sai "{k}".')
                return
        if hinh['w'] <= 0 or hinh['h'] <= 0:
            ds_loi.append(f'Bộ phận "{ten_bp}": hình {loai} phải có w > 0 và h > 0.')
    elif loai == 'doan':
        tu = hinh.get('tu')
        den = hinh.get('den')
        day = hinh.get('day')
        if not (isinstance(tu, list) and len(tu) == 2 and all(la_so(v) for v in tu)):
            ds_loi.append(f'Bộ phận "{ten_bp}": hình doan thiếu hoặc sai "tu".')
        if not (isinstance(den, list) and len(den) == 2 and all(la_so(v) for v in den)):
            ds_loi.append(f'Bộ phận "{ten_bp}": hình doan thiếu hoặc sai "den".')
        if not la_so(day) or day <= 0:
            ds_loi.append(f'Bộ phận "{ten_bp}": hình doan phải có "day" > 0.')
    elif loai == 'da_giac':
        diem = hinh.get('diem')
        if not isinstance(diem, list) or len(diem) < 3:
            ds_loi.append(f'Bộ phận "{ten_bp}": hình da_giac phải có ít nhất 3 điểm.')
            return
        for idx, d in enumerate(diem):
            if not (isinstance(d, list) and len(d) == 2 and all(la_so(v) for v in d)):
                ds_loi.append(f'Bộ phận "{ten_bp}": điểm thứ {idx} của da_giac không hợp lệ.')
                return


def kiem_tra_spec(spec):
    """Kiểm tra toàn bộ tính hợp lệ của file spec: xương, thứ tự cha-con, ổ gắn, bộ phận."""
    ds_loi = []
    if not isinstance(spec, dict):
        return ['Nội dung JSON gốc phải là object.']

    ma = spec.get('ma')
    if not isinstance(ma, str) or not ma.strip():
        ds_loi.append('Thiếu hoặc sai trường "ma".')

    kiem_tra_cap_so_duong(spec, 'khung', ds_loi)
    kiem_tra_cap_so_duong(spec, 'o', ds_loi)
    luoi_ok = kiem_tra_cap_so_duong(spec, 'luoi', ds_loi)

    # Kiểm tra danh sách xương và luật cha đứng trước con
    ds_xuong = spec.get('xuong')
    tat_ca_ten_xuong = set()
    if not isinstance(ds_xuong, list) or not ds_xuong:
        ds_loi.append('Trường "xuong" phải là danh sách không rỗng.')
        ds_xuong = []
    else:
        for x in ds_xuong:
            if isinstance(x, dict) and isinstance(x.get('ten'), str) and x['ten']:
                tat_ca_ten_xuong.add(x['ten'])

    da_thay_xuong = set()
    for idx, x in enumerate(ds_xuong):
        if not isinstance(x, dict):
            ds_loi.append(f'Xương thứ {idx} phải là object.')
            continue
        ten = x.get('ten')
        cha = x.get('cha', '')
        if not isinstance(ten, str) or not ten:
            ds_loi.append(f'Xương thứ {idx} thiếu tên hợp lệ.')
            continue
        if ten in da_thay_xuong:
            ds_loi.append(f'Tên xương bị trùng: "{ten}".')
        if not la_so(x.get('x')) or not la_so(x.get('y')):
            ds_loi.append(f'Xương "{ten}": tọa độ x/y không hợp lệ.')
        if cha is None:
            cha = ''
        if not isinstance(cha, str):
            ds_loi.append(f'Xương "{ten}": trường "cha" phải là chuỗi.')
        elif cha != '':
            if cha not in tat_ca_ten_xuong:
                ds_loi.append(f'Xương "{ten}": xương cha "{cha}" không tồn tại.')
            elif cha not in da_thay_xuong:
                ds_loi.append(f'Xương "{ten}": xương cha "{cha}" phải đứng trước con trong mảng "xuong".')
        da_thay_xuong.add(ten)

    # Kiểm tra ổ gắn
    ds_o_gan = spec.get('o_gan', [])
    if not isinstance(ds_o_gan, list):
        ds_loi.append('Trường "o_gan" phải là danh sách.')
        ds_o_gan = []
    da_thay_o_gan = set()
    for idx, og in enumerate(ds_o_gan):
        if not isinstance(og, dict):
            ds_loi.append(f'Ổ gắn thứ {idx} phải là object.')
            continue
        ten = og.get('ten')
        xuong_gan = og.get('xuong')
        if not isinstance(ten, str) or not ten:
            ds_loi.append(f'Ổ gắn thứ {idx} thiếu tên hợp lệ.')
            continue
        if ten in da_thay_o_gan:
            ds_loi.append(f'Tên ổ gắn bị trùng: "{ten}".')
        da_thay_o_gan.add(ten)
        if xuong_gan not in da_thay_xuong:
            ds_loi.append(f'Ổ gắn "{ten}": xương "{xuong_gan}" không tồn tại.')
        if not la_so(og.get('x')) or not la_so(og.get('y')):
            ds_loi.append(f'Ổ gắn "{ten}": tọa độ x/y không hợp lệ.')

    # Kiểm tra bộ phận
    ds_bo_phan = spec.get('bo_phan')
    if not isinstance(ds_bo_phan, list) or not ds_bo_phan:
        ds_loi.append('Trường "bo_phan" phải là danh sách không rỗng.')
        ds_bo_phan = []
    elif luoi_ok:
        so_o = spec['luoi'][0] * spec['luoi'][1]
        if len(ds_bo_phan) > so_o:
            ds_loi.append(f'Số bộ phận ({len(ds_bo_phan)}) vượt quá số ô của lưới ({so_o}).')

    da_thay_bp = set()
    for idx, bp in enumerate(ds_bo_phan):
        if not isinstance(bp, dict):
            ds_loi.append(f'Bộ phận thứ {idx} phải là object.')
            continue
        ten = bp.get('ten')
        xuong_gan = bp.get('xuong')
        if not isinstance(ten, str) or not ten:
            ds_loi.append(f'Bộ phận thứ {idx} thiếu tên hợp lệ.')
            continue
        if ten in da_thay_bp:
            ds_loi.append(f'Tên bộ phận bị trùng: "{ten}".')
        da_thay_bp.add(ten)
        if xuong_gan not in da_thay_xuong:
            ds_loi.append(f'Bộ phận "{ten}": xương "{xuong_gan}" không tồn tại.')
        if not isinstance(bp.get('z'), int) or isinstance(bp.get('z'), bool):
            ds_loi.append(f'Bộ phận "{ten}": trường "z" phải là số nguyên.')
        if not MAU_HEX_RE.match(str(bp.get('mau', '')).strip()):
            ds_loi.append(f'Bộ phận "{ten}": mã màu "{bp.get("mau")}" không hợp lệ (cần #RRGGBB).')
        kiem_tra_hinh_spec(ten, bp.get('hinh'), ds_loi)

    return ds_loi


def diem_tren_doan(px, py, x1, y1, x2, y2):
    """Kiểm tra điểm (px, py) có nằm trên đoạn thẳng (x1, y1)–(x2, y2) không."""
    if px < min(x1, x2) - 1e-9 or px > max(x1, x2) + 1e-9:
        return False
    if py < min(y1, y2) - 1e-9 or py > max(y1, y2) + 1e-9:
        return False
    vx = x2 - x1
    vy = y2 - y1
    len_sq = vx * vx + vy * vy
    if len_sq == 0.0:
        return abs(px - x1) <= 1e-9 and abs(py - y1) <= 1e-9
    tich_cheo = (px - x1) * vy - (py - y1) * vx
    return tich_cheo * tich_cheo <= 1e-12 * len_sq


def diem_trong_da_giac(px, py, dinh):
    """Kiểm tra điểm (px, py) nằm trong hoặc trên cạnh đa giác bằng thuật toán bắn tia."""
    trong = False
    so_dinh = len(dinh)
    for i in range(so_dinh):
        x1, y1 = dinh[i]
        x2, y2 = dinh[(i + 1) % so_dinh]
        if diem_tren_doan(px, py, x1, y1, x2, y2):
            return True
        if (y1 > py) != (y2 > py):
            x_giao = x1 + (py - y1) * (x2 - x1) / (y2 - y1)
            if px < x_giao:
                trong = not trong
    return trong


def ve_chu_nhat(hinh):
    """Rasterize hình chữ nhật cứng (không khử răng cưa)."""
    x0 = int(round(hinh['x']))
    y0 = int(round(hinh['y']))
    w = int(round(hinh['w']))
    h = int(round(hinh['h']))
    tap_px = set()
    for py in range(y0, y0 + h):
        for px in range(x0, x0 + w):
            tap_px.add((px, py))
    return tap_px


def ve_elip(hinh):
    """Rasterize hình elip cứng nằm trong khung bao (x, y, w, h)."""
    x0 = int(round(hinh['x']))
    y0 = int(round(hinh['y']))
    w = int(round(hinh['w']))
    h = int(round(hinh['h']))
    cx = x0 + w / 2.0
    cy = y0 + h / 2.0
    rx = w / 2.0
    ry = h / 2.0
    tap_px = set()
    for py in range(y0, y0 + h):
        ny = (py + 0.5 - cy) / ry
        ny_sq = ny * ny
        for px in range(x0, x0 + w):
            nx = (px + 0.5 - cx) / rx
            if nx * nx + ny_sq <= 1.0 + 1e-9:
                tap_px.add((px, py))
    return tap_px


def ve_doan(hinh):
    """Rasterize đoạn dày đầu tròn bằng kiểm tra khoảng cách tới đoạn ≤ day/2."""
    x1, y1 = float(hinh['tu'][0]), float(hinh['tu'][1])
    x2, y2 = float(hinh['den'][0]), float(hinh['den'][1])
    ban_kinh = float(hinh['day']) / 2.0
    ban_kinh_sq = ban_kinh * ban_kinh + 1e-9
    vx = x2 - x1
    vy = y2 - y1
    len_sq = vx * vx + vy * vy

    dem = int(math.ceil(ban_kinh)) + 1
    x_min = int(math.floor(min(x1, x2))) - dem
    x_max = int(math.ceil(max(x1, x2))) + dem
    y_min = int(math.floor(min(y1, y2))) - dem
    y_max = int(math.ceil(max(y1, y2))) + dem

    tap_px = set()
    for py in range(y_min, y_max + 1):
        for px in range(x_min, x_max + 1):
            if len_sq == 0.0:
                t = 0.0
            else:
                t = ((px - x1) * vx + (py - y1) * vy) / len_sq
                if t < 0.0:
                    t = 0.0
                elif t > 1.0:
                    t = 1.0
            dx = px - (x1 + t * vx)
            dy = py - (y1 + t * vy)
            if dx * dx + dy * dy <= ban_kinh_sq:
                tap_px.add((px, py))
    return tap_px


def ve_da_giac(hinh):
    """Rasterize đa giác cứng (bắn tia + cạnh biên)."""
    dinh = [(float(d[0]), float(d[1])) for d in hinh['diem']]
    x_min = int(math.floor(min(d[0] for d in dinh)))
    x_max = int(math.ceil(max(d[0] for d in dinh)))
    y_min = int(math.floor(min(d[1] for d in dinh)))
    y_max = int(math.ceil(max(d[1] for d in dinh)))

    tap_px = set()
    for py in range(y_min, y_max + 1):
        for px in range(x_min, x_max + 1):
            if diem_trong_da_giac(px, py, dinh):
                tap_px.add((px, py))
    return tap_px


def ve_hinh(hinh):
    """Gọi hàm rasterize tương ứng theo hinh['loai']."""
    loai = hinh['loai']
    if loai == 'chu_nhat':
        return ve_chu_nhat(hinh)
    if loai == 'elip':
        return ve_elip(hinh)
    if loai == 'doan':
        return ve_doan(hinh)
    if loai == 'da_giac':
        return ve_da_giac(hinh)
    raise ValueError(f'Loại hình không hỗ trợ: {loai}')


def tinh_khung_bao(tap_px):
    """Tính khung bao (khungX, khungY, rong, cao) của tập điểm ảnh."""
    xs = [p[0] for p in tap_px]
    ys = [p[1] for p in tap_px]
    min_x = min(xs)
    max_x = max(xs)
    min_y = min(ys)
    max_y = max(ys)
    return min_x, min_y, max_x - min_x + 1, max_y - min_y + 1


def tim_pixel_vien(tap_px):
    """Tìm viền 1 px: mọi pixel trong hình có ít nhất 1 láng giềng 4 hướng ngoài hình."""
    vien = set()
    for px, py in tap_px:
        if (
            (px + 1, py) not in tap_px
            or (px - 1, py) not in tap_px
            or (px, py + 1) not in tap_px
            or (px, py - 1) not in tap_px
        ):
            vien.add((px, py))
    return vien


def dung_du_lieu_bo_phan(spec):
    """Rasterize mọi bộ phận, kiểm tra vừa ô với lề 2 px và tính tọa độ ô / khớp."""
    ow, oh = spec['o']
    cot = spec['luoi'][0]
    rong_toi_da = ow - 2 * LE_TOI_THIEU
    cao_toi_da = oh - 2 * LE_TOI_THIEU

    ban_do_xuong = {}
    for x in spec['xuong']:
        ban_do_xuong[x['ten']] = (int(round(x['x'])), int(round(x['y'])))

    ket_qua = []
    ds_loi = []
    for idx, bp in enumerate(spec['bo_phan']):
        ten = bp['ten']
        tap_px = ve_hinh(bp['hinh'])
        if not tap_px:
            ds_loi.append(f'Bộ phận "{ten}": hình vẽ rỗng (0 pixel).')
            continue

        khung_x, khung_y, rong, cao = tinh_khung_bao(tap_px)
        if rong > rong_toi_da or cao > cao_toi_da:
            ds_loi.append(
                f'Bộ phận "{ten}": cỡ hình {rong}×{cao} px vượt quá giới hạn ô {ow}×{oh} '
                f'với lề {LE_TOI_THIEU} px (tối đa {rong_toi_da}×{cao_toi_da} px).'
            )
            continue

        ox = (idx % cot) * ow
        oy = (idx // cot) * oh
        doi_x = (ow - rong) // 2
        doi_y = (oh - cao) // 2
        xuong_x, xuong_y = ban_do_xuong[bp['xuong']]
        khop_x = (xuong_x - khung_x) + doi_x
        khop_y = (xuong_y - khung_y) + doi_y

        ket_qua.append({
            'ten': ten,
            'xuong': bp['xuong'],
            'z': bp['z'],
            'mau': mau_hex_sang_rgba(bp['mau']),
            'mau_xam': mau_xam_bo_phan(ten),
            'oX': ox,
            'oY': oy,
            'doiX': doi_x,
            'doiY': doi_y,
            'khopX': khop_x,
            'khopY': khop_y,
            'khungX': khung_x,
            'khungY': khung_y,
            'rong': rong,
            'cao': cao,
            'tap_px': tap_px,
            'tap_vien': tim_pixel_vien(tap_px),
        })

    return ket_qua, ds_loi


def lay_z_bo_phan(muc):
    """Khóa sắp xếp bộ phận theo thứ tự vẽ z tăng dần."""
    return muc['z']


def ve_bo_phan_len_anh(px_anh, rong_anh, cao_anh, tap_px, tap_vien, dich_x, dich_y, mau_to, mau_vien):
    """Tô bộ phận lên ảnh RGBA với dịch chuyển (dich_x, dich_y) và viền 1 px."""
    for x, y in tap_px:
        gx = x + dich_x
        gy = y + dich_y
        if 0 <= gx < rong_anh and 0 <= gy < cao_anh:
            px_anh[gx, gy] = mau_vien if (x, y) in tap_vien else mau_to


def ve_khung_o(px_anh, ox, oy, ow, oh, mau):
    """Vẽ viền 1 px quanh ô (ox, oy, ow, oh)."""
    for x in range(ox, ox + ow):
        px_anh[x, oy] = mau
        px_anh[x, oy + oh - 1] = mau
    for y in range(oy, oy + oh):
        px_anh[ox, y] = mau
        px_anh[ox + ow - 1, y] = mau


def ve_chu_3x5(px_anh, x_bat_dau, y_bat_dau, x_gioi_han, chuoi, mau):
    """Vẽ chuỗi bằng font bitmap 3×5 tự định nghĩa, tự cắt bớt nếu chạm x_gioi_han."""
    cx = x_bat_dau
    for ky_tu in chuoi.lower():
        if cx + 3 > x_gioi_han:
            break
        mau_chu = FONT_3X5.get(ky_tu, FONT_3X5[' '])
        for hang, dong in enumerate(mau_chu):
            for cot, bit in enumerate(dong):
                if bit == '1':
                    px_anh[cx + cot, y_bat_dau + hang] = mau
        cx += 4


def tao_anh_tong_hop(spec, ds_bo_phan):
    """Vẽ ảnh khuôn ghép tổng hợp (96×96) theo thứ tự z tăng dần."""
    khung_w, khung_h = spec['khung']
    anh = Image.new('RGBA', (khung_w, khung_h), (0, 0, 0, 0))
    px_anh = anh.load()
    for bp in sorted(ds_bo_phan, key=lay_z_bo_phan):
        ve_bo_phan_len_anh(
            px_anh, khung_w, khung_h,
            bp['tap_px'], bp['tap_vien'],
            0, 0,
            bp['mau'], MAU_VIEN_HINH,
        )
    return anh


def tao_anh_to_bo_phan(spec, ds_bo_phan, la_ban_xam):
    """Vẽ tờ bộ phận (192×192): bản khuôn có viền/chữ/chấm khớp hoặc bản xám tạm cho game."""
    ow, oh = spec['o']
    cot, hang = spec['luoi']
    rong_to = cot * ow
    cao_to = hang * oh
    anh = Image.new('RGBA', (rong_to, cao_to), (0, 0, 0, 0))
    px_anh = anh.load()

    for bp in ds_bo_phan:
        ox = bp['oX']
        oy = bp['oY']
        dich_x = ox - bp['khungX'] + bp['doiX']
        dich_y = oy - bp['khungY'] + bp['doiY']
        mau_to = bp['mau_xam'] if la_ban_xam else bp['mau']

        if not la_ban_xam:
            ve_khung_o(px_anh, ox, oy, ow, oh, MAU_VIEN_O)

        ve_bo_phan_len_anh(
            px_anh, rong_to, cao_to,
            bp['tap_px'], bp['tap_vien'],
            dich_x, dich_y,
            mau_to, MAU_VIEN_HINH,
        )

        if not la_ban_xam:
            ve_chu_3x5(px_anh, ox + 2, oy + 2, ox + ow - 1, bp['ten'], MAU_CHU)
            khop_x = bp['khopX']
            khop_y = bp['khopY']
            if 0 <= khop_x < ow and 0 <= khop_y < oh:
                px_anh[ox + khop_x, oy + khop_y] = MAU_KHOP
            else:
                print(
                    f'Cảnh báo [{spec["ma"]}]: khớp bộ phận "{bp["ten"]}" ({khop_x}, {khop_y}) '
                    f'nằm ngoài ô {ow}×{oh}.',
                    file=sys.stderr,
                )

    return anh


def tao_json_khuon(spec, ds_bo_phan):
    """Tạo dict JSON đầu ra khớp docs/A0_KY_THUAT.md §3 (tương thích Unity JsonUtility)."""
    xuong_ra = []
    for x in spec['xuong']:
        xuong_ra.append({
            'ten': x['ten'],
            'cha': x.get('cha', '') or '',
            'x': int(round(x['x'])),
            'y': int(round(x['y'])),
        })

    o_gan_ra = []
    for og in spec.get('o_gan', []):
        o_gan_ra.append({
            'ten': og['ten'],
            'xuong': og['xuong'],
            'x': int(round(og['x'])),
            'y': int(round(og['y'])),
        })

    bo_phan_ra = []
    for bp in ds_bo_phan:
        bo_phan_ra.append({
            'ten': bp['ten'],
            'xuong': bp['xuong'],
            'z': bp['z'],
            'oX': bp['oX'],
            'oY': bp['oY'],
            'khopX': bp['khopX'],
            'khopY': bp['khopY'],
            'khungX': bp['khungX'],
            'khungY': bp['khungY'],
            'rong': bp['rong'],
            'cao': bp['cao'],
        })

    return {
        'ma': spec['ma'],
        'khungW': spec['khung'][0],
        'khungH': spec['khung'][1],
        'oW': spec['o'][0],
        'oH': spec['o'][1],
        'cot': spec['luoi'][0],
        'hang': spec['luoi'][1],
        'xuong': xuong_ra,
        'oGan': o_gan_ra,
        'boPhan': bo_phan_ra,
    }


def ghi_json(duong_dan, du_lieu):
    """Tạo thư mục cha nếu chưa có và ghi file JSON UTF-8."""
    os.makedirs(os.path.dirname(duong_dan), exist_ok=True)
    with open(duong_dan, 'w', encoding='utf-8') as f:
        json.dump(du_lieu, f, ensure_ascii=False, indent=2)
        f.write('\n')


def ghi_anh(duong_dan, anh):
    """Tạo thư mục cha nếu chưa có và lưu ảnh PNG."""
    os.makedirs(os.path.dirname(duong_dan), exist_ok=True)
    anh.save(duong_dan, format='PNG')


def xu_ly_mot_spec(duong_dan):
    """Đọc, kiểm tra và sinh toàn bộ file đầu ra cho 1 file spec."""
    ten_tep = os.path.basename(duong_dan)
    if not os.path.exists(duong_dan):
        print(f'LỖI [{ten_tep}]: Không tìm thấy file "{duong_dan}".', file=sys.stderr)
        return {'tep': ten_tep, 'ma': '-', 'khung': '-', 'xuong': 0, 'o_gan': 0, 'bo_phan': 0, 'ma_thuong': '-', 'dat': False}

    try:
        with open(duong_dan, 'r', encoding='utf-8') as f:
            spec = json.load(f)
    except (OSError, json.JSONDecodeError) as err:
        print(f'LỖI [{ten_tep}]: Không đọc được JSON ({err}).', file=sys.stderr)
        return {'tep': ten_tep, 'ma': '-', 'khung': '-', 'xuong': 0, 'o_gan': 0, 'bo_phan': 0, 'ma_thuong': '-', 'dat': False}

    ds_loi = kiem_tra_spec(spec)
    if ds_loi:
        for loi in ds_loi:
            print(f'LỖI [{ten_tep}]: {loi}', file=sys.stderr)
        return {
            'tep': ten_tep,
            'ma': str(spec.get('ma', '-')),
            'khung': '-',
            'xuong': len(spec.get('xuong', [])) if isinstance(spec.get('xuong'), list) else 0,
            'o_gan': len(spec.get('o_gan', [])) if isinstance(spec.get('o_gan'), list) else 0,
            'bo_phan': len(spec.get('bo_phan', [])) if isinstance(spec.get('bo_phan'), list) else 0,
            'ma_thuong': '-',
            'dat': False,
        }

    ds_bo_phan, loi_hinh = dung_du_lieu_bo_phan(spec)
    if loi_hinh:
        for loi in loi_hinh:
            print(f'LỖI [{ten_tep}]: {loi}', file=sys.stderr)
        return {
            'tep': ten_tep,
            'ma': spec['ma'],
            'khung': f'{spec["khung"][0]}×{spec["khung"][1]}',
            'xuong': len(spec['xuong']),
            'o_gan': len(spec.get('o_gan', [])),
            'bo_phan': len(spec['bo_phan']),
            'ma_thuong': suy_ma_thuong(spec['ma']),
            'dat': False,
        }

    ma_thuong = suy_ma_thuong(spec['ma'])
    du_lieu_json = tao_json_khuon(spec, ds_bo_phan)
    anh_tong_hop = tao_anh_tong_hop(spec, ds_bo_phan)
    anh_bo_phan = tao_anh_to_bo_phan(spec, ds_bo_phan, la_ban_xam=False)
    anh_xam = tao_anh_to_bo_phan(spec, ds_bo_phan, la_ban_xam=True)

    duong_json_tools = os.path.join(GOC, 'tools', f'khuon_{ma_thuong}.json')
    duong_json_unity = os.path.join(GOC, 'Assets', '_MainProject', 'Resources', 'Rig', f'khuon_{ma_thuong}.json')
    duong_anh_chinh = os.path.join(GOC, 'ref', 'khuon', f'khuon_{ma_thuong}.png')
    duong_anh_bo_phan = os.path.join(GOC, 'ref', 'khuon', f'khuon_{ma_thuong}_bo_phan.png')
    duong_anh_xam = os.path.join(GOC, 'Assets', '_MainProject', 'Resources', 'Rig', 'BoPhan', f'XAM_{ma_thuong}.png')

    ghi_json(duong_json_tools, du_lieu_json)
    ghi_json(duong_json_unity, du_lieu_json)
    ghi_anh(duong_anh_chinh, anh_tong_hop)
    ghi_anh(duong_anh_bo_phan, anh_bo_phan)
    ghi_anh(duong_anh_xam, anh_xam)

    return {
        'tep': ten_tep,
        'ma': spec['ma'],
        'khung': f'{spec["khung"][0]}×{spec["khung"][1]}',
        'xuong': len(spec['xuong']),
        'o_gan': len(spec.get('o_gan', [])),
        'bo_phan': len(ds_bo_phan),
        'ma_thuong': ma_thuong,
        'dat': True,
    }


def lay_danh_sach_spec(tham_so):
    """Lấy danh sách file spec từ tham số dòng lệnh hoặc mặc định tools/khuon/*_spec.json."""
    if tham_so:
        return list(tham_so)
    mau_tim = os.path.join(GOC, 'tools', 'khuon', '*_spec.json')
    return sorted(glob.glob(mau_tim))


def in_bang_tom_tat(ds_ket_qua):
    """In bảng tóm tắt kết quả sinh từng spec."""
    print('| Spec | Mã | Khung | Xương | Ổ gắn | Bộ phận | Đầu ra | Kết quả |')
    print('| --- | --- | --- | --- | --- | --- | --- | --- |')
    for kq in ds_ket_qua:
        dau_ra = f'khuon_{kq["ma_thuong"]} / XAM_{kq["ma_thuong"]}' if kq['dat'] else '-'
        trang_thai = 'ĐẠT' if kq['dat'] else 'LỖI'
        print(
            f'| {kq["tep"]} | {kq["ma"]} | {kq["khung"]} | {kq["xuong"]} | '
            f'{kq["o_gan"]} | {kq["bo_phan"]} | {dau_ra} | {trang_thai} |'
        )
    so_dat = sum(1 for kq in ds_ket_qua if kq['dat'])
    print(f'\nHoàn tất: {so_dat}/{len(ds_ket_qua)} spec đạt.')


def main():
    """Điểm vào chính của chương trình."""
    cau_hinh_utf8_xuat()
    ds_spec = lay_danh_sach_spec(sys.argv[1:])
    if not ds_spec:
        print('LỖI: Không tìm thấy file spec nào trong tools/khuon/*_spec.json.', file=sys.stderr)
        sys.exit(1)

    ds_ket_qua = []
    co_loi = False
    for duong_dan in ds_spec:
        kq = xu_ly_mot_spec(duong_dan)
        ds_ket_qua.append(kq)
        if not kq['dat']:
            co_loi = True

    in_bang_tom_tat(ds_ket_qua)
    if co_loi:
        sys.exit(1)


if __name__ == '__main__':
    main()
