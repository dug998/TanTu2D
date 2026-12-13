#!/usr/bin/env python3
"""Kiểm thử tự động cho tools/cat_bo_phan.py (không cần pytest).

Chạy:
  python tools/test_cat_bo_phan.py
"""
import json
import os
import sys
import tempfile

try:
    from PIL import Image
except ImportError:
    sys.exit('Thiếu Pillow. Chạy: pip install Pillow rồi thử lại.')

THU_MUC_TOOLS = os.path.dirname(os.path.abspath(__file__))
if THU_MUC_TOOLS not in sys.path:
    sys.path.insert(0, THU_MUC_TOOLS)

import cat_bo_phan

MAU_TRONG_SUOT = (0, 0, 0, 0)
MAU_VIEN = (0x4A, 0x47, 0x41, 255)   # #4A4741
MAU_DAU = (0xE6, 0xE6, 0xE6, 255)    # #E6E6E6
MAU_THAN = (0xC9, 0xC3, 0xB8, 255)   # #C9C3B8
MAU_CHAM = (0xF0, 0x53, 0x3A, 255)   # #F0533A
LOC_DIEM = getattr(Image, 'Resampling', Image).NEAREST


def tao_khuon_nho(duong_khuon):
    """Tạo file khuôn JSON nhỏ 2×1 ô (mỗi ô 16×16 → tờ 32×16)."""
    khuon = {
        'ma': 'KHUON_TEST',
        'khungW': 32,
        'khungH': 32,
        'oW': 16,
        'oH': 16,
        'cot': 2,
        'hang': 1,
        'xuong': [
            {'ten': 'goc', 'cha': '', 'x': 16, 'y': 30},
            {'ten': 'dau', 'cha': 'goc', 'x': 16, 'y': 14},
        ],
        'oGan': [],
        'boPhan': [
            {
                'ten': 'dau',
                'xuong': 'dau',
                'z': 2,
                'oX': 0,
                'oY': 0,
                'khopX': 8,
                'khopY': 11,
                'khungX': 11,
                'khungY': 4,
                'rong': 10,
                'cao': 11,
            },
            {
                'ten': 'than',
                'xuong': 'goc',
                'z': 1,
                'oX': 16,
                'oY': 0,
                'khopX': 7,
                'khopY': 12,
                'khungX': 12,
                'khungY': 15,
                'rong': 9,
                'cao': 9,
            },
        ],
    }
    with open(duong_khuon, 'w', encoding='utf-8') as f:
        json.dump(khuon, f, ensure_ascii=False, indent=2)


def ve_hinh_chu_nhat_vien(px, x0, y0, x1, y1, mau_vien, mau_ruot):
    """Vẽ hình chữ nhật đặc có viền 1 px theo tọa độ bao đóng [x0..x1] × [y0..y1]."""
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            if x in (x0, x1) or y in (y0, y1):
                px[x, y] = mau_vien
            else:
                px[x, y] = mau_ruot


def tao_anh_mau(
    duong_anh,
    lech_dau=(0, 0),
    lech_than=(0, 0),
    co_cham_dau=True,
    co_cham_than=True,
    phong=1,
):
    """Tạo ảnh tờ bộ phận 32×16 (hoặc phóng ×phong bằng lọc điểm)."""
    im = Image.new('RGBA', (32, 16), MAU_TRONG_SUOT)
    px = im.load()

    # Ô 0 (dau): khối ở [3..12] × [2..12], khớp gốc (8, 11) nằm trong khối (0 pixel kề trong suốt).
    ve_hinh_chu_nhat_vien(px, 3, 2, 12, 12, MAU_VIEN, MAU_DAU)
    if co_cham_dau:
        px[8 + lech_dau[0], 11 + lech_dau[1]] = MAU_CHAM

    # Ô 1 (than): khối ở [19..27] × [3..11], khớp gốc cục bộ (7, 12) = toàn cục (23, 12) có 3 pixel kề trong suốt.
    ve_hinh_chu_nhat_vien(px, 19, 3, 27, 11, MAU_VIEN, MAU_THAN)
    if co_cham_than:
        px[16 + 7 + lech_than[0], 12 + lech_than[1]] = MAU_CHAM

    if phong > 1:
        im = im.resize((32 * phong, 16 * phong), LOC_DIEM)
    im.save(duong_anh)


def kiem_cham_dung_cho():
    """Trường hợp 1: chấm đúng chỗ → đạt, mã thoát 0, chấm bị xóa đúng luật."""
    with tempfile.TemporaryDirectory() as tam:
        duong_khuon = os.path.join(tam, 'khuon.json')
        duong_anh = os.path.join(tam, 'nhap.png')
        thu_muc_ra = os.path.join(tam, 'ra')
        tao_khuon_nho(duong_khuon)
        tao_anh_mau(duong_anh)

        ma_thoat = cat_bo_phan.main([
            duong_anh,
            '--khuon', duong_khuon,
            '--ra', thu_muc_ra,
            '--ma', 'TEST_OK',
        ])
        assert ma_thoat == 0, f'Cần mã thoát 0, nhận {ma_thoat}'

        duong_bc = os.path.join(thu_muc_ra, 'TEST_OK.bao_cao.json')
        with open(duong_bc, 'r', encoding='utf-8') as f:
            bc = json.load(f)
        assert bc['ma'] == 'TEST_OK', f'Sai mã báo cáo: {bc}'
        assert bc['dat'] is True, f'Cần đạt=True: {bc}'
        assert len(bc['o']) == 2, f'Cần 2 ô: {bc}'
        assert bc['o'][0] == {'ten': 'dau', 'lech': [0, 0], 'dat': True}, f'Sai ô 0: {bc["o"][0]}'
        assert bc['o'][1] == {'ten': 'than', 'lech': [0, 0], 'dat': True}, f'Sai ô 1: {bc["o"][1]}'

        with Image.open(os.path.join(thu_muc_ra, 'TEST_OK.png')) as im_mo:
            im_ra = im_mo.convert('RGBA')
        assert im_ra.size == (32, 16), f'Sai cỡ ảnh ra: {im_ra.size}'
        assert im_ra.getpixel((8, 11)) == MAU_DAU, (
            f'Chấm ở ô dau phải đổi sang màu kề nhiều nhất {MAU_DAU}, nhận {im_ra.getpixel((8, 11))}'
        )
        assert im_ra.getpixel((23, 12)) == MAU_TRONG_SUOT, (
            f'Chấm ở ô than có ≥ 2 pixel kề trong suốt phải bị xóa trong suốt, nhận {im_ra.getpixel((23, 12))}'
        )


def kiem_cham_lech_3px():
    """Trường hợp 2: chấm lệch 3 px → trượt ô đó, mã thoát 1."""
    with tempfile.TemporaryDirectory() as tam:
        duong_khuon = os.path.join(tam, 'khuon.json')
        duong_anh = os.path.join(tam, 'lech.png')
        thu_muc_ra = os.path.join(tam, 'ra')
        tao_khuon_nho(duong_khuon)
        tao_anh_mau(duong_anh, lech_dau=(3, 0))

        ma_thoat = cat_bo_phan.main([
            duong_anh,
            '--khuon', duong_khuon,
            '--ra', thu_muc_ra,
            '--ma', 'TEST_LECH',
        ])
        assert ma_thoat == 1, f'Cần mã thoát 1, nhận {ma_thoat}'

        duong_bc = os.path.join(thu_muc_ra, 'TEST_LECH.bao_cao.json')
        with open(duong_bc, 'r', encoding='utf-8') as f:
            bc = json.load(f)
        assert bc['dat'] is False, f'Cần đạt=False: {bc}'
        assert bc['o'][0] == {'ten': 'dau', 'lech': [3, 0], 'dat': False}, f'Sai ô 0: {bc["o"][0]}'
        assert bc['o'][1] == {'ten': 'than', 'lech': [0, 0], 'dat': True}, f'Sai ô 1: {bc["o"][1]}'

        with Image.open(os.path.join(thu_muc_ra, 'TEST_LECH.png')) as im_mo:
            im_ra = im_mo.convert('RGBA')
        assert im_ra.getpixel((11, 11)) != MAU_CHAM, 'Chấm khớp ở ô trượt vẫn phải được xóa'


def kiem_anh_phong_x4():
    """Trường hợp 3: ảnh phóng ×4 (mỗi pixel 4×4) vẫn dò lưới, thu về 32×16 và cắt đúng."""
    with tempfile.TemporaryDirectory() as tam:
        duong_khuon = os.path.join(tam, 'khuon.json')
        duong_anh = os.path.join(tam, 'phong_x4.png')
        thu_muc_ra = os.path.join(tam, 'ra')
        tao_khuon_nho(duong_khuon)
        tao_anh_mau(duong_anh, phong=4)

        ma_thoat = cat_bo_phan.main([
            duong_anh,
            '--khuon', duong_khuon,
            '--ra', thu_muc_ra,
            '--ma', 'TEST_X4',
        ])
        assert ma_thoat == 0, f'Cần mã thoát 0 với ảnh phóng ×4, nhận {ma_thoat}'

        duong_bc = os.path.join(thu_muc_ra, 'TEST_X4.bao_cao.json')
        with open(duong_bc, 'r', encoding='utf-8') as f:
            bc = json.load(f)
        assert bc['dat'] is True, f'Ảnh phóng ×4 cần đạt=True: {bc}'
        assert bc['o'][0] == {'ten': 'dau', 'lech': [0, 0], 'dat': True}, f'Sai ô 0: {bc["o"][0]}'
        assert bc['o'][1] == {'ten': 'than', 'lech': [0, 0], 'dat': True}, f'Sai ô 1: {bc["o"][1]}'

        with Image.open(os.path.join(thu_muc_ra, 'TEST_X4.png')) as im_mo:
            im_ra = im_mo.convert('RGBA')
        assert im_ra.size == (32, 16), f'Ảnh sau thu lưới phải là 32×16, nhận {im_ra.size}'
        assert im_ra.getpixel((8, 11)) == MAU_DAU, f'Chấm ở ô dau chưa được xóa đúng: {im_ra.getpixel((8, 11))}'
        assert im_ra.getpixel((23, 12)) == MAU_TRONG_SUOT, f'Chấm ở ô than chưa được xóa đúng: {im_ra.getpixel((23, 12))}'
        assert im_ra.getpixel((5, 5)) == MAU_DAU, f'Pixel thân đầu sai màu: {im_ra.getpixel((5, 5))}'
        assert im_ra.getpixel((22, 6)) == MAU_THAN, f'Pixel thân sai màu: {im_ra.getpixel((22, 6))}'


def kiem_sai_kich_thuoc():
    """Trường hợp 4: ảnh sai kích thước không thể thu về cỡ tờ → mã thoát 2."""
    with tempfile.TemporaryDirectory() as tam:
        duong_khuon = os.path.join(tam, 'khuon.json')
        duong_anh = os.path.join(tam, 'sai_co.png')
        thu_muc_ra = os.path.join(tam, 'ra')
        tao_khuon_nho(duong_khuon)
        Image.new('RGBA', (50, 25), MAU_DAU).save(duong_anh)

        ma_thoat = cat_bo_phan.main([
            duong_anh,
            '--khuon', duong_khuon,
            '--ra', thu_muc_ra,
        ])
        assert ma_thoat == 2, f'Cần mã thoát 2 khi sai kích thước, nhận {ma_thoat}'


def kiem_khong_thay_cham():
    """Trường hợp 5: ô không thấy chấm khớp → cảnh báo, coi như lệch 0, dùng mã mặc định theo tên file."""
    with tempfile.TemporaryDirectory() as tam:
        duong_khuon = os.path.join(tam, 'khuon.json')
        duong_anh = os.path.join(tam, 'KHONG_CHAM.png')
        thu_muc_ra = os.path.join(tam, 'ra')
        tao_khuon_nho(duong_khuon)
        tao_anh_mau(duong_anh, co_cham_dau=False)

        ma_thoat = cat_bo_phan.main([
            duong_anh,
            '--khuon', duong_khuon,
            '--ra', thu_muc_ra,
        ])
        assert ma_thoat == 0, f'Cần mã thoát 0 khi thiếu chấm, nhận {ma_thoat}'

        duong_bc = os.path.join(thu_muc_ra, 'KHONG_CHAM.bao_cao.json')
        with open(duong_bc, 'r', encoding='utf-8') as f:
            bc = json.load(f)
        assert bc['ma'] == 'KHONG_CHAM', f'Mã mặc định phải là tên file không đuôi: {bc}'
        assert bc['dat'] is True, f'Thiếu chấm vẫn coi như lệch 0 và đạt: {bc}'
        assert bc['o'][0] == {'ten': 'dau', 'lech': [0, 0], 'dat': True}, f'Sai ô 0: {bc["o"][0]}'


def main():
    """Chạy toàn bộ các bài kiểm thử và in tổng kết ĐẠT n/n."""
    cac_bai = (
        ('Chấm đúng chỗ', kiem_cham_dung_cho),
        ('Chấm lệch 3 px', kiem_cham_lech_3px),
        ('Ảnh phóng ×4', kiem_anh_phong_x4),
        ('Ảnh sai kích thước', kiem_sai_kich_thuoc),
        ('Không thấy chấm khớp', kiem_khong_thay_cham),
    )
    so_dat = 0
    for ten, ham in cac_bai:
        try:
            ham()
            so_dat += 1
            print(f'[ĐẠT] {ten}')
        except AssertionError as loi:
            print(f'[TRƯỢT] {ten}: {loi}', file=sys.stderr)
        except Exception as loi:
            print(f'[LỖI] {ten}: {loi}', file=sys.stderr)
    print(f'ĐẠT {so_dat}/{len(cac_bai)}')
    return 0 if so_dat == len(cac_bai) else 1


if __name__ == '__main__':
    if hasattr(sys.stdout, 'reconfigure'):
        sys.stdout.reconfigure(encoding='utf-8', errors='replace')
    if hasattr(sys.stderr, 'reconfigure'):
        sys.stderr.reconfigure(encoding='utf-8', errors='replace')
    sys.exit(main())
