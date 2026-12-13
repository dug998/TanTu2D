#!/usr/bin/env python3
"""v12 – Sinh thẻ tồn tại (file 34) cho mọi đối tượng CHƯA có thẻ, từ dữ liệu. Thẻ đã có thì giữ nguyên (không ghi đè chữ studio viết tay).
Chạy sau các bộ sinh lớp 2. Rồi chạy tools/gen_so_ton_tai.py để in lại file 35."""
import sys, os, collections
sys.path.insert(0, os.path.dirname(__file__))
import _lib as L

TT = L.doc('ton_tai.csv'); FC = L.cot('ton_tai.csv'); have = {r['ma'] for r in TT}
MAPS = {r['map_id']: r for r in L.doc('map.csv')}
REALM = {r['realm_id']: r['ten'] for r in L.doc('realm.csv')}
LV_REALM = {}
for r in L.doc('level_exp.csv'): LV_REALM[int(r['level'])] = f"{r['realm_name']} tầng {r['tang']}"
tm = lambda m: f"{MAPS[m]['_ten']} ({m})" if m in MAPS else m
lvt = lambda lv: LV_REALM.get(int(lv or 0), 'Phàm nhân') if str(lv or '0').isdigit() else str(lv)
BRIEF = {r['map_id']: r for r in L.doc('map_brief.csv')}
LUAT = {r['map_id']: r for r in L.doc('map_luat.csv')}
SPAWN = collections.defaultdict(list)
for r in L.doc('spawn.csv'): SPAWN[r['mob_id']].append(r)
DAT = collections.defaultdict(list)
for r in L.doc('boss_dat.csv'): DAT[r['boss_id']].append(r)
CC = collections.defaultdict(list)
for r in L.doc('boss_co_che.csv'): CC[r['boss_id']].append(r)
BV11 = {r['boss_id']: r for r in L.doc('boss_v11.csv')}
ACT = {r['act_id']: r for r in L.doc('activity.csv')}
REW = collections.defaultdict(list)
for r in L.doc('quest_reward.csv'): REW[r['quest_id']].append(r)
OBJ = collections.defaultdict(list)
for r in L.doc('quest_objective.csv'): OBJ[r['quest_id']].append(r)
SRC = collections.defaultdict(list); USE = collections.defaultdict(list)
for r in L.doc('item_source.csv'): SRC[r['item_id']].append(r)
for r in L.doc('item_use.csv'): USE[r['item_id']].append(r)
LOP = {r['doi_tuong_id']: r['lop'] for r in L.doc('lop_noi_dung.csv')}
out = []


BD = []
SACH = lambda v: v.replace('…', ',').replace('...', ',').replace('v.v', '')
def the(ma, nhom, ten, q, vong, choi, art, dev, lv, mat=''):
    r = {c: '' for c in FC}
    q = [SACH(x) for x in q]
    q[8] = ';'.join(x for x in q[8].split(';') if x)
    mat = SACH(mat) or f'người chơi mất {ten.lower()} ({ma}) và nội dung gắn với nó'
    q[6] = f"{q[6]}. Bỏ {ten} thì: {mat}"
    q[10] = f"{q[10]} ({ten}, {ma})"
    BD.append(dict(ma=ma, nhom=nhom, so_phu_thuoc=str(len(q[8].split(';'))), so_noi_toi='1', bo_di_mat=mat, muc_do='CAO' if nhom in ('BOSS', 'MAP', 'NHIEM_VU') else 'VUA'))
    r.update(ma=ma, nhom=nhom, ten=ten, vong_lap=vong, q12_choi_cung=choi, art_id=art, dev_id=dev, level_gap=str(lv or 0), trang_thai='DU',
             ghi_chu=f'v12 sinh từ dữ liệu (lớp {LOP.get(ma, "?")})')
    for k, v in zip(['q1_hinh_hai', 'q2_xuat_hien', 'q3_cach_co', 'q4_dieu_kien', 'q5_cach_dung', 'q6_tac_dung', 'q7_muc_dich', 'q8_vong_doi', 'q9_lien_ket', 'q10_gap_lan_dau', 'q11_gia_tri_lau_dai'], q):
        r[k] = v
    out.append(r)


for m in MAPS.values():
    i = m['map_id']
    if i in have: continue
    b = BRIEF.get(i, {}); lu = LUAT.get(i, {})
    the(i, 'MAP', m['_ten'], [
        f"{b.get('dia_hinh', m['_ten'])}; {b.get('so_tang', 1)} tầng cao; kích thước {m['rong']}×{m['cao']} ô 64 px; thông số vẽ ở map_thong_so_lop2.csv",
        f"Loại {m['loai']}; vào bằng cổng hoặc NPC cửa vào (npc.csv tham_chieu = {i})",
        'Đi bộ qua cổng, NPC cửa vào phó bản / chiến trường, hoặc theo lịch hoạt động',
        f"Level {m['level_min']}–{m['level_max']}; luật vùng {lu.get('vung', '')}",
        'Di chuyển bằng cần điều khiển; lên xuống tầng qua lối nối; đánh quái / boss theo nội dung map',
        f"Nơi diễn ra nội dung lớp {LOP.get(i, '?')}: {b.get('khu_theo_tang', '')}; hệ số tu vi {int(lu.get('he_so_tu_vi_bp', 10000)) / 100:g}%, rơi {int(lu.get('he_so_roi_bp', 10000)) / 100:g}%",
        f"Gắn nội dung truyện vào không gian chơi ({m['_ten']}); bỏ đi thì mất nơi diễn ra boss / nhiệm vụ / hoạt động của map này",
        'Cố định; instance tạo mới mỗi lượt và hủy khi ra' if m['loai'] in ('INSTANCE', 'SUKIEN') else 'Cố định; khu mở theo nhu cầu (file 25)',
        i, 'Nhiệm vụ chính tuyến dẫn tới (quest_objective.csv) hoặc thông báo hoạt động',
        'Quay lại theo lượt hằng ngày / tuần của hoạt động gắn với map'], 'KHAM_PHA', 'TUY_CHON', 'TILE_GROUND', 'MAP', m['level_min'],
        mat=f"mất nơi diễn ra {b.get('khu_theo_tang', 'nội dung')} của {m['_ten']}; đứt nối các NPC, boss, nhiệm vụ trỏ tới {i}")

for r in L.doc('mob.csv'):
    i = r['mob_id']
    if i in have: continue
    sp = SPAWN.get(i, [])
    the(i, 'QUAI', r['_ten'], [
        f"{r['_ngoai_hinh']}; ghép xương theo khuôn (nhan_vat_ghep_xuong.md §5)",
        '; '.join(f"{tm(s['map_id'])} khu {s['khu']} tầng {s['tang']} ({s['so_con']} con, hồi {s['hoi_sinh_giay']} giây)" for s in sp) or tm(r['map_id']),
        'Xuất hiện sẵn ở khu, hồi sinh sau khi chết', f"Level {r['level']} ({lvt(r['level'])}); vào được map",
        'Chạm để khóa mục tiêu và đánh; AI ' + r['ai_profile'],
        f"HP {r['hp']}, Công {r['cong']}, Thủ {r['thu']}; rơi {r['tu_vi']} tu vi, ~{r['lt_tb']} LT, đá cấp {r['da_cap']}",
        'Nguồn tu vi treo máy và nguyên liệu của map; mục tiêu nhiệm vụ diệt quái', 'Chết khi hết HP, hồi sinh tại khu', f"{r['map_id']}",
        f"Lần đầu vào {tm(r['map_id'])}", 'Nguồn tu vi và nguyên liệu; quay lại khi cần nguyên liệu'], 'TU_VI', 'TUY_CHON', 'MOB', 'MOB_AI', r['level'],
        mat=f"mất nguồn tu vi ở {len(sp)} khu quái của {tm(r['map_id'])}; mục tiêu nhiệm vụ diệt {r['_ten']} hết đối tượng")

for r in L.doc('boss.csv'):
    i = r['boss_id']
    if i in have: continue
    d = DAT.get(i, []); c = CC.get(i, []); v = BV11.get(i, {})
    the(i, 'BOSS', r['_ten'], [
        f"{r['_ngoai_hinh']}; asset BOSS_V11_{i[6:]}",
        '; '.join(f"{tm(x['map_id'])} ({x['x']},{x['y']}) – {x['kieu']}" for x in d),
        '; '.join(f"{x['kieu']}: {ACT.get(x['act_id'], {}).get('khung_gio', 'theo nhiệm vụ')}" for x in d[:1]),
        f"Level {r['level']}; {d[0]['so_nguoi_min']}–{d[0]['so_nguoi_max']} người" if d else f"Level {r['level']}",
        'Đánh theo pha (boss_phase.csv), né vòng cảnh báo; cơ chế riêng: ' + ', '.join(x['ma'] for x in c),
        '; '.join(x['_mo_ta'] for x in c)[:400] or 'Boss có pha và chiêu theo boss_phase.csv',
        f"Khoảnh khắc truyện ({v.get('_chuong', '')}) thành trận đánh; rơi rương theo drop_pool BOSS={i}",
        'Hồi theo lịch / mỗi lượt phó bản', ';'.join(x['act_id'] for x in d if x['act_id']), 'Nhiệm vụ chính tuyến hoặc thông báo lịch',
        'Lặp theo lịch; phần thưởng đáng theo boss_value.csv'], 'TU_VI', 'DOI', 'BOSS', 'BOSS', r['level'],
        mat=f"mất trận đánh {r['_ten']} và rương drop_pool BOSS={i}; đứt nối {len(d)} chỗ đặt, {len(c)} cơ chế riêng, nhiệm vụ / hoạt động dẫn tới")

for r in L.doc('npc.csv'):
    i = r['npc_id']
    if i in have: continue
    the(i, 'NPC', r['_ten'], [r['_ngoai_hinh'] + '; xương người, idle thở', f"{tm(r['map_id'])} ô ({r['x']},{r['y']})", 'Đứng cố định',
        f"Vào được {tm(r['map_id'])}" + (f"; chỉ hiện khi làm {r['hien_khi_quest']}" if r['hien_khi_quest'] else ''),
        'Chạm NPC → hội thoại 1–3 câu (npc_dialogue.csv) → nút chức năng', f"Chức năng: {r['chuc_nang']} {r['tham_chieu']}".strip(),
        'Điểm chạm nội dung: mở phó bản / chiến trường / nhiệm vụ / dịch vụ', 'Luôn có mặt', f"{r['map_id']};{r['tham_chieu']}",
        f"Lần đầu vào {tm(r['map_id'])}", 'Dùng suốt thời gian nội dung của map còn giá trị'], 'TIEN_ICH', 'TUY_CHON', 'NPC', 'NPC', 0,
        mat=f"mất cửa vào / dịch vụ {r['chuc_nang']} ở {tm(r['map_id'])}; nhiệm vụ gọi NPC này không trả được")

for r in L.doc('quest.csv'):
    i = r['quest_id']
    if i in have: continue
    ob = OBJ.get(i, []); rw = REW.get(i, [])
    the(i, 'NHIEM_VU', r['_ten'], ['Dòng trong khung theo dõi nhiệm vụ (HUD trái) + mũi tên dẫn đường', f"Nhận: {r['npc_nhan']}; trả: {r['npc_tra']}",
        f"Tự mở khi đạt {lvt(r['level_yc'])} và xong {r['quest_truoc']}", f"Từ {lvt(r['level_yc'])}; cần xong {r['quest_truoc']}",
        'Chạm dòng nhiệm vụ để tự đi tới; ' + '; '.join(f"{o['stt']}. {o['_mo_ta']}" for o in ob),
        'Thưởng: ' + ', '.join(f"{x['loai']} {x['ma']} ×{x['so_luong']}" for x in rw), r['_mo_ta'],
        'Làm 1 lần; không bỏ được nhiệm vụ chính tuyến' if r['chuoi'] == 'CHINH' else 'Làm 1 lần',
        ';'.join(filter(None, [r['quest_truoc'], r['npc_nhan']] + [o['doi_tuong'] for o in ob])), 'Tự hiện trong khung nhiệm vụ',
        'Làm 1 lần; thứ ở lại là phần thưởng và mạch truyện'], 'CO_TRUYEN', 'MOT_MINH', 'UI_HUD', 'QUEST', r['level_yc'],
        mat=f"đứt chuỗi nhiệm vụ sau {i}; mất thưởng {', '.join(x['ma'] or x['loai'] for x in rw)} và đoạn truyện {r['_ten']}")

for r in L.doc('activity.csv'):
    i = r['act_id']
    if i in have: continue
    the(i, 'HOAT_DONG', r['_ten'], ['Thẻ trong màn Hoạt động (lịch ngày) có giờ, lượt còn, phần thưởng', f"Màn Hoạt động; NPC {r['npc'] or '—'}",
        f"Mở ở {lvt(r['level_mo'])}", f"Từ {lvt(r['level_mo'])}; {r['hinh_thuc']}; {r['luot']}", 'Màn Hoạt động → Đi ngay → Vào',
        f"Thưởng: {r['thuong']}", 'Lý do online theo giờ và gặp người khác; nội dung truyện lặp được', 'Lượt reset 0h mỗi ngày (hoạt động tuần: 0h thứ Hai)',
        r['npc'] or i, 'Mở cùng nhiệm vụ chính tuyến tương ứng hoặc khi đủ level', 'Lặp theo lịch tới hết game'], 'XA_HOI', 'DOI', 'UI_PANEL', 'ACTIVITY', r['level_mo'],
        mat=f"mất lý do online lúc {r['khung_gio']}; mất thưởng {r['thuong']}")

for r in L.doc('item.csv'):
    i = r['item_id']
    if i in have: continue
    the(i, 'VAT_PHAM', r['ten'], [f"Icon {r['icon']} 32 px, viền phẩm {r['pham']}", '; '.join(f"{s['loai_nguon']} {s['ma_nguon']}" for s in SRC.get(i, [])),
        '; '.join(s['chi_tiet'] for s in SRC.get(i, [])), f"Từ {REALM.get('REALM_0' + r['canh_gioi_yc'], 'Phàm nhân')}; chồng tối đa {r['stack_max']}",
        'Bấm giữ trong túi → Dùng / theo nơi dùng', '; '.join(u['chi_tiet'] for u in USE.get(i, [])),
        '; '.join(f"{u['loai_dung']} {u['ma_dich']}" for u in USE.get(i, [])) + ' – vật phẩm có nguồn và nơi dùng rõ (LT3)',
        f"{'Giao dịch được' if r['khoa'] == 'KHONG' else 'Khóa'}; vĩnh viễn; mất khi dùng", ';'.join(s['ma_nguon'] for s in SRC.get(i, [])),
        'Lần đầu nhận từ nguồn', 'Dùng theo nơi dùng ở item_use.csv'], 'SINH_TON', 'MOT_MINH', 'ICON_ITEM', 'ITEM_USE', 0,
        mat=f"mất {'; '.join(u['chi_tiet'] for u in USE.get(i, []))}; đứt {len(SRC.get(i, []))} nguồn")

L.ghi('ton_tai.csv', TT + out, FC)
L.gop('bo_di_mat_gi.csv', BD, ('ma',))
print('thẻ mới', len(out))
