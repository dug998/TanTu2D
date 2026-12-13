#!/usr/bin/env python3
"""Bài kiểm khoa_style.py: python tools/test_khoa_style.py  (in ĐẠT 10/10 nếu đúng)."""
import os, random, sys, tempfile
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import khoa_style as k
from PIL import Image, ImageDraw

T = tempfile.mkdtemp()
V, KEM, UI = (0x1B, 0x1B, 0x24, 255), (0xF2, 0xEB, 0xD9, 255), (0x2E, 0x3A, 0x36, 255)


def hinh(ten, kt, hop, mau=KEM, x=1, chi_tiet=False):
    im = Image.new('RGBA', kt, (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rectangle(hop, fill=mau, outline=V)
    if chi_tiet:   # sprite thật có nhiều chi tiết nhỏ ở vị trí khác nhau (một hình chữ nhật trơn thì không xác định được lưới)
        r = random.Random(3)
        mau_ct = [(0xE8, 0xC5, 0x47, 255), (0xC8, 0x37, 0x2D, 255), (0x3F, 0xA9, 0xF5, 255), (0x5A, 0x6B, 0x7A, 255)]
        for _ in range(40):
            x0 = r.randint(hop[0] + 1, hop[2] - 4); y0 = r.randint(hop[1] + 1, hop[3] - 4)
            d.rectangle((x0, y0, x0 + r.randint(0, 3), y0 + r.randint(0, 3)), fill=r.choice(mau_ct))
    if x > 1:
        im = im.resize((kt[0] * x, kt[1] * x), Image.NEAREST)
    p = os.path.join(T, ten)
    im.save(p)
    return p


def nhieu(p):
    im = Image.open(p).convert('RGBA'); px = im.load(); r = random.Random(1)
    for y in range(im.size[1]):
        for x in range(im.size[0]):
            c = px[x, y]
            if c[3]:
                px[x, y] = tuple(max(0, min(255, v + r.randint(-10, 10))) for v in c[:3]) + (255,)
    im.save(p)
    return p


ca = [  # (ảnh, phải đạt?, mô tả)
    (hinh('CHR_KIM_M_T1_a_toan_than.png', (96, 96), (30, 20, 62, 84)), True, 'pixel thật, cao 65'),
    (hinh('CHR_KIM_M_T1_b_toan_than.png', (96, 96), (30, 20, 62, 84), x=8, chi_tiet=True), True, 'pixel giả ×8'),
    (nhieu(hinh('CHR_KIM_M_T1_c_toan_than.png', (96, 96), (30, 20, 62, 84), x=8, chi_tiet=True)), True, 'pixel giả ×8 có nhiễu nén'),
    (hinh('CHR_KIM_M_T1_g_toan_than.png', (96, 96), (30, 20, 62, 84), x=13, chi_tiet=True), True, 'pixel giả ×13 (tỉ lệ kiểu Gemini)'),
    (hinh('CHR_KIM_M_T1_h_toan_than.png', (96, 96), (30, 20, 62, 84), chi_tiet=True), True, 'pixel thật nhiều chi tiết'),
    (hinh('CHR_KIM_M_T1_d_toan_than.png', (64, 64), (20, 0, 44, 63)), True, 'khung 64 của PixelLab → chèn lên 96'),
    (hinh('CHR_HOA_M_T1_e_toan_than.png', (96, 96), (30, 56, 60, 95)), False, 'nhân vật quá thấp (40 px)'),
    (hinh('UI_FRAME_9SLICE.png', (48, 48), (0, 0, 47, 47), mau=UI), True, 'màu UI riêng giữ nguyên'),
    (hinh('BLD_KIM_MAI.png', (64, 64), (0, 0, 63, 63), mau=(0x2F, 0x48, 0x58, 255)), True, 'ngói xanh lam (màu môi trường) giữ nguyên'),
]
g = Image.new('RGBA', (96, 96), (0, 0, 0, 0)); px = g.load()
for y in range(20, 85):
    for x in range(30, 63):
        px[x, y] = (120 + x, 60 + y, 200 - x, 255)
g.save(os.path.join(T, 'CHR_KIM_M_T1_f.png'))
ca.append((os.path.join(T, 'CHR_KIM_M_T1_f.png'), False, 'trôi style: gradient, ngoài bảng màu, không viền'))

bang, toi = k.bang_mau(); can = k.kich_thuoc_can(); dung = 0
for p, mong, mo_ta in ca:
    im, kq = k.chuan_hoa(p, bang, toi, can)
    ok = kq['dat'] == mong
    if p.endswith('UI_FRAME_9SLICE.png'):
        ok = ok and im.getpixel((10, 10)) == UI
    if p.endswith('BLD_KIM_MAI.png'):
        ok = ok and im.getpixel((10, 10)) == (0x2F, 0x48, 0x58, 255)
    dung += ok
    print(('✓' if ok else '✗'), mo_ta, kq)
print(f"{'ĐẠT' if dung == len(ca) else 'TRƯỢT'} {dung}/{len(ca)}")
sys.exit(0 if dung == len(ca) else 1)
