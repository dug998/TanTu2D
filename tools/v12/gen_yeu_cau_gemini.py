#!/usr/bin/env python3
"""v12 – Sinh bộ yêu cầu vẽ cho Gemini từ asset_list.csv + lop_asset.csv (Q108).
Dùng: python tools/v12/gen_yeu_cau_gemini.py [thư_mục_gdd] [--lop 1,2] [--ra gemini]
Mỗi file = 1 lần gửi Gemini. Khách hàng chỉ dán nội dung file + đính kèm đúng ảnh được ghi ở đầu file."""
import csv, os, sys, collections

BASE = sys.argv[1] if len(sys.argv) > 1 and not sys.argv[1].startswith('--') else os.path.join(os.path.dirname(__file__), '..', '..')
LOP = sys.argv[sys.argv.index('--lop') + 1].split(',') if '--lop' in sys.argv else ['1', '2']
RA = sys.argv[sys.argv.index('--ra') + 1] if '--ra' in sys.argv else os.path.join(BASE, 'gemini')
rd = lambda f: list(csv.DictReader(open(os.path.join(BASE, 'data', f), encoding='utf-8')))

lop = {r['asset_id']: r['lop'] for r in rd('lop_asset.csv')}
MAU40 = '#1B1B24 #2B2523 #3A3A4A #4E4A5E #F6D3B3 #E8B28F #C98E6B #8C5A43 #A0703C #8B5E34 #6B4423 #D9B26F #9BD45A #4CAF50 #2E7D32 #6B8E4E #BFE3F2 #3FA9F5 #1F6FB2 #D8DEE6 #FFE08A #F28C28 #F0533A #C8372D #FFF2B3 #E8C547 #B8902A #5A6B7A #C9C3B8 #9A948A #6E6A63 #4A4741 #D9B8FF #B66BFF #7A3FBF #3F1F66 #FFFFFF #F2EBD9 #E6E6E6 #FF9A2E'
MAU_MT = '#2F4858 #7A2E2E #488B8F #2E473B #9AB8CC #6B4C9A'
MAU_UI = '#2E3A36 #6B5A2A #6B2A2A #2E4A44 #5A9A8A'

# nhóm → (thư mục, số ảnh mỗi lần gửi, cách vẽ, ảnh phải đính kèm, bảng màu)
def kieu(r):
    n, i = r['nhom'], r['asset_id']
    if n.startswith('Nhân vật') or n.startswith('Thời trang'):
        return ('1_nhan_vat', 2, 'TO_BO_PHAN_NV', 'khuon_nv_bo_phan.png (nam) hoặc khuon_nv_f_bo_phan.png (nữ) + phong_cach_<phái>.png', MAU40)
    if n.startswith('Vũ khí'):
        return ('2_vu_khi', 6, 'TINH', 'phong_cach_kim.png + ICO_WPN_KIM_T0.png', MAU40)
    if n == 'Quái':
        return ('3_quai', 4, 'TO_BO_PHAN_QUAI', 'khuon_<loại>_bo_phan.png (ghi ở từng ảnh) + phong_cach_phong_lang.png', MAU40)
    if n.startswith('Boss'):
        return ('4_boss', 4, 'BIEN_THE', 'ảnh khuôn boss đã duyệt (ghi ở từng ảnh)', MAU40)
    if n == 'NPC':
        return ('5_npc', 6, 'TO_BO_PHAN_NPC', 'khuon_nv_bo_phan.png + phong_cach_kim.png', MAU40)
    if n.startswith('Tọa kỵ') or n.startswith('Linh thú') or n == 'Phô diễn':
        return ('6_toa_ky', 3, 'TO_BO_PHAN_QUAI', 'khuon_4_chan_bo_phan.png hoặc khuon_bay_bo_phan.png + ICO_MNT_001.png', MAU40)
    if n.startswith('Icon'):
        return ('7_icon', 12, 'TINH', 'ICO_WPN_KIM_T0.png + ICO_MNT_001.png (mẫu icon đã duyệt)', MAU40)
    if n == 'Tileset':
        return ('8_tileset', 1, 'TILESET', 'tham_khao_goc_map.jpg + phong_cach_tho.png', MAU40 + ' ' + MAU_MT)
    if n.startswith('Vật trang trí') or n.startswith('Kiến trúc'):
        return ('9_vat_the_map', 6, 'TINH', 'tham_khao_goc_map.jpg', MAU40 + ' ' + MAU_MT)
    if n == 'UI':
        return ('10_ui', 8, 'TINH', 'ui_kit_dot0.png', MAU40 + ' ' + MAU_UI)
    if n.startswith('Hạt VFX'):
        return ('11_vfx_hat', 1, 'HAT_VFX', 'phong_cach_kim.png', MAU40)
    if n.startswith('VFX') or n == 'Hào quang':
        return None   # Claude Code dựng trong Unity từ 8 bộ hạt VFX_HAT_* (art_bible_lop2.md §3) – không gửi Gemini
    return ('12_khac', 6, 'TINH', 'phong_cach_kim.png', MAU40)

CACH = {
 'TO_BO_PHAN_NV': 'Vẽ **tờ bộ phận** đè đúng lên khuôn đính kèm: 16 ô (4×4), mỗi bộ phận nằm trọn trong ô của nó, dáng chữ A, nhìn 3/4 sang phải, giữ nguyên chấm khớp đỏ. Vẽ đủ cả phần bị che (thân sau cánh tay). Không vẽ hoạt ảnh.',
 'TO_BO_PHAN_QUAI': 'Vẽ **tờ bộ phận** theo khuôn loài đính kèm (4 chân / 2 chân / rắn / bay / khối). Mỗi bộ phận trong ô của nó, giữ chấm khớp. Không vẽ hoạt ảnh.',
 'TO_BO_PHAN_NPC': 'Vẽ **tờ bộ phận rút gọn 8 ô**: đầu, tóc, thân trên, thân dưới, 2 tay áo, 2 bàn tay (NPC chỉ cần thở + 1 động tác). Kèm 1 chân dung 64×64 cùng nhân vật ở góc phải tờ.',
 'BIEN_THE': 'Vẽ **biến thể** trên khuôn boss: giữ nguyên dáng và bộ phận của khuôn, đổi màu + thêm 1–2 phụ kiện theo mô tả. Xuất tờ bộ phận như khuôn.',
 'TINH': 'Vẽ **1 ảnh tĩnh** đúng kích thước, nền trong suốt, vật thể ở giữa.',
 'TILESET': 'Vẽ **tờ tileset 64×64 mỗi ô**: 4 ô nền biến thể + 13 ô mép (3×3 + 4 góc trong) cho mỗi cặp nền thấp → nền cao + 2 ô vách cliff (mặt tối + đỉnh sáng, cao 2 ô). Không vẽ nhân vật.',
 'HAT_VFX': 'Vẽ **bộ 8 hạt VFX tĩnh** (không vẽ chuyển động), mỗi hạt 1 ảnh 16–32 px, đặt tên `<tên bộ>_1.png` … `_8.png`, theo đúng danh sách trong mô tả. Claude Code ghép thành hiệu ứng trong Unity.',
}

asset = [r for r in rd('asset_list.csv') if lop.get(r['asset_id']) in LOP]
nhom = collections.defaultdict(list)
PHAI = {'KIM': 'phong_cach_kim.png', 'HOA': 'phong_cach_hoa.png', 'THUY': 'phong_cach_thuy.png', 'THO': 'phong_cach_tho.png', 'MOC': 'phong_cach_tho.png (chưa có mẫu Mộc: bộ Mộc đầu tiên đạt sẽ thành mẫu Mộc)'}
def dinh_kem_cu_the(g):
    k = g[0][1]
    if k[0] != '1_nhan_vat': return k[3]
    kh = sorted({'khuon_nv_f_bo_phan.png' if '_F_' in r['asset_id'] else 'khuon_nv_bo_phan.png' for r, _ in g})
    ph = sorted({PHAI.get(p, 'phong_cach_kim.png') for r, _ in g for p in PHAI if f'_{p}_' in r['asset_id']} or {'phong_cach_kim.png'})
    return 'ảnh khuôn `ref/khuon/' + '`, `ref/khuon/'.join(kh) + '` + mẫu `mau_chuan/' + '`, `mau_chuan/'.join(ph) + '`'
bo = 0
for r in asset:
    k = kieu(r)
    if k is None: bo += 1; continue
    nhom[(lop[r['asset_id']], k[0])].append((r, k))
os.makedirs(RA, exist_ok=True)
ds = ['# Danh sách yêu cầu vẽ gửi Gemini (sinh bởi `tools/v12/gen_yeu_cau_gemini.py`)', '',
      '> Thứ tự gửi: lớp 1 trước, trong lớp theo số thư mục (1 nhân vật → 12 khác). Mỗi file = 1 lần gửi, **cùng một cuộc trò chuyện Gemini** cho cả đợt.',
      '> Mở cuộc trò chuyện mới thì đính kèm lại 3 ảnh mẫu chuẩn: `mau_chuan/phong_cach_kim.png`, `phong_cach_phong_lang.png`, `tham_khao_goc_map.jpg`.',
      '> **Nhóm 1, 3, 4, 5, 6 cần ảnh khuôn**: Claude Code làm ở bước A0 (lớp 1) và chép ra `ref/khuon/` để anh đính kèm. Chưa có khuôn thì gửi nhóm 2, 7, 8, 9, 10, 11 trước.',
      '> Nhận zip kết quả → bỏ vào `ref/` → gõ "Cập nhật asset". Khách hàng không phải chấm ảnh.', '',
      '| Lớp | Nhóm | Số ảnh | Số lần gửi | Thư mục |', '| --- | --- | --- | --- | --- |']
tong = 0
for (l, th), ds_r in sorted(nhom.items(), key=lambda x: (x[0][0], int(x[0][1].split('_')[0]))):
    co = ds_r[0][1][1]
    goi = [ds_r[i:i + co] for i in range(0, len(ds_r), co)]
    thu = os.path.join(RA, f'lop{l}', th); os.makedirs(thu, exist_ok=True)
    for n, g in enumerate(goi, 1):
        _, _, cach, _, mau = g[0][1]; dinh_kem = dinh_kem_cu_the(g)
        L = [f'# Gửi Gemini – lớp {l} – {th} – lần {n}/{len(goi)}', '',
             f'**Đính kèm khi gửi:** {dinh_kem}', '',
             '---', '',
             'Bạn là họa sĩ pixel art cho game nhập vai tu tiên 2D "Tán Tu". Vẽ đúng các ảnh dưới đây, **cùng phong cách ảnh mẫu đính kèm**.', '',
             '**Luật bắt buộc (mọi ảnh):**',
             '- Pixel art chibi, đầu ≈ 1/2,5 thân; viền ngoài 1 px màu `#1B1B24`; ánh sáng từ trên trái; tối đa 3 sắc độ mỗi vùng.',
             '- Không gradient mượt, không khử răng cưa, không nửa trong suốt, không chữ trong ảnh, nền trong suốt (trừ tileset).',
             '- Nhìn 3/4 sang **phải**. Không chép hình phim, game NSO hay game khác.',
             f'- **Chỉ dùng các màu:** {mau}', '',
             f'**Cách vẽ:** {CACH[cach]}', '',
             '| # | Tên file (đặt đúng) | Kích thước | Mô tả |', '| --- | --- | --- | --- |']
        for i, (r, _) in enumerate(g, 1):
            L.append(f"| {i} | `{r['asset_id']}.png` | {r['kich_thuoc']} | {r['mo_ta'].replace('|', '/')} |")
        L += ['', 'Trả về **1 file zip**: mỗi ảnh đúng tên file ở bảng, kèm file `ket_qua.md` liệt kê: tên file – mô tả 1 dòng. Nếu không đặt được tên file, giữ đúng thứ tự như bảng.', '']
        open(os.path.join(thu, f'lan_{n:02d}.md'), 'w', encoding='utf-8').write('\n'.join(L))
    ds.append(f'| {l} | {th} | {len(ds_r)} | {len(goi)} | `gemini/lop{l}/{th}/` |')
    tong += len(goi)
ds += ['', f'**Tổng:** {len(asset) - bo} ảnh, {tong} lần gửi. {bo} VFX / hào quang không gửi Gemini: Claude Code dựng trong Unity từ 8 bộ hạt `VFX_HAT_*` (art_bible_lop2.md §3).']
open(os.path.join(RA, 'DANH_SACH.md'), 'w', encoding='utf-8').write('\n'.join(ds) + '\n')
print(len(asset), 'ảnh,', tong, 'lần gửi')
