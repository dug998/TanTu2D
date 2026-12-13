# Chia lớp làm trước/làm sau (Q100). Chạy lại được sau mỗi lần sinh asset_list.
# Lớp 1: bản test đầu offline (tân thủ → Trúc Cơ, 3 phái). Lớp 2: bản nội bộ online (thêm 2 phái, tới Kết Đan, xã hội).
# Lớp 3: Nguyên Anh + Hóa Thần. Lớp 4: Anh Biến + Vấn Đỉnh. Lớp 5: gốc Bước 2 (chỉ cờ, không nội dung).
import csv, json, re, os, collections, sys
D = os.path.join(os.path.dirname(__file__), '..', '..', 'data')
def R(f): return list(csv.DictReader(open(os.path.join(D, f))))
L1_SECTS = {'KIM', 'HOA', 'THUY'}   # ⚠ chờ khách hàng xác nhận 3 phái đang có trong base
# Lớp 1 = file 17 §2c: tân thủ → Trúc Cơ 1 (độ kiếp đầu), 6 map vùng + 3 tông của 3 phái, offline
L1_MAPS = {'MAP_001', 'MAP_002', 'MAP_101', 'MAP_102', 'MAP_103', 'MAP_104', 'MAP_201', 'MAP_003', 'MAP_005', 'MAP_006', 'MAP_903', 'MAP_910'}
# v12: đối tượng đặt trên map lớp 1 nhưng thuộc tính năng lớp 2 (Q108)
EP_LOP = {'NPC_GIATOC_002': 2, 'NPC_HOAPHAN_002': 2, 'NPC_VUCNGOAI_002': 2, 'NPC_KHENUT_201': 2}
L1_LEVEL = 10
lv = {int(r['level']): r['realm_id'] for r in R('level_exp.csv')}
mp = {r['map_id']: r['realm_id'] for r in R('map.csv')}
mob = {r['mob_id']: mp.get(r['map_id'], '') for r in R('mob.csv')}
mobmap = {r['mob_id']: r['map_id'] for r in R('mob.csv')}
npc = {r['npc_id']: mp.get(r['map_id'], '') for r in R('npc.csv')}
npcmap = {r['npc_id']: r['map_id'] for r in R('npc.csv')}
boss = {r['boss_id'].replace('BOSS_', ''): r['realm_id'] for r in R('boss_v11.csv')}
khuon = collections.defaultdict(list)
for r in R('boss_v11.csv'): khuon[r['khuon_chi_so']].append(r['realm_id'])
skill = {r['skill_id']: lv.get(int(r['mo_level'] or 1), 'REALM_01') for r in R('skill.csv')}
skill_lv = {r['skill_id']: int(r['mo_level'] or 1) for r in R('skill.csv')}
item = {r['item_id']: ('REALM_03' if r['su_kien_id'] else r['canh_gioi_yc']) for r in R('item.csv')}
dao = {r['dao_id']: r['realm_mo'] for r in R('dao_he.csv')}
mnt = {r['mount_id']: r['realm_mo'] for r in R('toa_ky_v11.csv')}
def rnum(x):
    m = re.search(r'(\d+)$', x or ''); return int(m.group(1)) if m else None
def lop(realm, sect=None, l1=False):
    n = rnum(realm) if isinstance(realm, str) else realm
    if n is None: n = 1
    if n <= 1 or (n == 2 and l1): return 1 if (sect is None or sect in L1_SECTS) else 2
    if n == 2: return 2
    return {3: 2, 4: 3, 5: 3, 6: 4, 7: 4}.get(n, 5)
def asset_realm(a, nhom):
    m = re.match(r'(?:ICO|VFX)_SKL_([A-Z]+)_(A\d+)', a)
    if m:
        k = f'SKL_{m.group(1)}_{m.group(2)}'; return skill.get(k, 'REALM_02'), m.group(1), skill_lv.get(k, 99) <= L1_LEVEL
    m = re.match(r'CHR_([A-Z]+)_[MF]_T(\d+)', a)
    if m: return min(int(m.group(2)) - 1, 7), m.group(1), True
    m = re.match(r'(?:WPN_([A-Z]+)_|ICO_EQ_\w+_|ICO_WPN_([A-Z]+)_)T(\d+)$', a)
    if m: return int(m.group(3)), (m.group(1) or m.group(2)), True
    m = re.match(r'OBJ_(\d{3})_', a)
    if m: return mp.get('MAP_' + m.group(1), 'REALM_01'), None, ('MAP_' + m.group(1)) in L1_MAPS
    m = re.match(r'(?:BLD|ICO_STN_VAN)_([A-Z]+)_', a)
    if m and m.group(1) in ('KIM', 'THO', 'HOA', 'THUY', 'MOC'): return 1, m.group(1), True
    m = re.match(r'(?:BOSS_V11_|VFX_BV11_)(B\d+)', a)
    if m: return boss.get(m.group(1), 'REALM_04'), None, False
    m = re.match(r'BOSS_(\d+)$', a)
    if m: return min(rnum(x) for x in khuon.get(a, ['REALM_04'])), None, False
    if a in mob: return mob[a], None, mobmap[a] in L1_MAPS
    m = re.match(r'NPC_SPR_(NPC_\d+)', a)
    if m: return npc.get(m.group(1), 'REALM_01'), None, npcmap.get(m.group(1)) in L1_MAPS
    m = re.match(r'NPC_TRAM_(\d+)', a)
    if m: return mp.get('MAP_' + m.group(1), 'REALM_01'), None, ('MAP_' + m.group(1)) in L1_MAPS
    m = re.match(r'(?:ICO_)?(MNT_\w+)', a)
    if m and m.group(1) in mnt: return mnt[m.group(1)], None, False
    m = re.match(r'ICO_MNT_(\d+)', a)
    if m: return mnt.get('MNT_' + m.group(1), 'REALM_02'), None, False
    m = re.match(r'ICO_(?:ITM_|PIL_|MAT_)?(.+)', a)
    if m:
        for k in (m.group(1), 'ITM_' + m.group(1), 'PIL_' + m.group(1), 'MAT_' + m.group(1)):
            if k in item: return (2 if k in ('ITM_LENHBAI_LN', 'ITM_SUCDIA_7', 'ITM_SUCDIA_30') else (item[k] or 1)), None, True
    m = re.match(r'VFX_(DAO_[A-Z]+)', a)
    if m and m.group(1) in dao: return dao[m.group(1)], None, False
    if nhom.startswith('Phô diễn'): return 3, None, False
    if 'sự kiện' in nhom.lower() or 'Thời trang' in nhom: return 3, None, False
    if 'bù v11' in nhom: return 3, None, False
    if 'v11' in nhom or 'pháp bảo' in nhom.lower(): return 4, None, False
    return 1, None, True   # chung: UI, thân gốc, VFX nền, icon trạng thái
def frames(f):
    s = sum(int(x) for x in re.findall(r'(\d+)(?=,|$)', f.replace(' ', ''))) if f else 0
    return s or 1
out = []; tong = collections.Counter(); fr = collections.Counter(); nh = collections.defaultdict(collections.Counter)
for r in R('asset_list.csv'):
    realm, sect, l1 = asset_realm(r['asset_id'], r['nhom'])
    l = lop(realm, sect, l1); f = frames(r['frame'])
    out.append((r['asset_id'], l, realm if isinstance(realm, str) else f'REALM_{realm:02d}', sect or '', f))
    tong[l] += 1; fr[l] += f; nh[l][r['nhom']] += 1
with open(os.path.join(D, 'lop_asset.csv'), 'w', newline='') as h:
    w = csv.writer(h, lineterminator='\n'); w.writerow(['asset_id', 'lop', 'realm', 'phai', 'frame_uoc']); w.writerows(out)
# nội dung
nd = []
for k, v in mp.items(): nd.append((k, 'MAP', v, 1 if k in L1_MAPS else max(2, lop(v))))
for r in R('mob.csv'): nd.append((r['mob_id'], 'MOB', mob[r['mob_id']], 1 if r['map_id'] in L1_MAPS else max(2, lop(mob[r['mob_id']]))))
for k, v in boss.items(): nd.append(('BOSS_' + k, 'BOSS', v, lop(v)))  # Ngưng Khí → lớp 1; Trúc Cơ → lớp 2
for r in R('skill.csv'): nd.append((r['skill_id'], 'SKILL', skill[r['skill_id']], lop(skill[r['skill_id']], r['sect_id'].replace('SECT_', ''), skill_lv[r['skill_id']] <= L1_LEVEL)))
for r in R('quest.csv'):
    ql = int(r['level_yc'] or 1); q = lv.get(ql, 'REALM_01'); nd.append((r['quest_id'], 'QUEST', q, lop(q, None, ql <= L1_LEVEL)))
for r in R('npc.csv'):
    s = r['sect_id'].replace('SECT_', '') or None; nd.append((r['npc_id'], 'NPC', npc[r['npc_id']], 1 if (r['map_id'] in L1_MAPS and (s is None or s in L1_SECTS)) else max(2, lop(npc[r['npc_id']], s))))
nd = [(a, b, c, EP_LOP.get(a, d)) for a, b, c, d in nd]
with open(os.path.join(D, 'lop_noi_dung.csv'), 'w', newline='') as h:
    w = csv.writer(h, lineterminator='\n'); w.writerow(['doi_tuong_id', 'loai', 'realm', 'lop']); w.writerows(nd)
c = collections.Counter((x[1], x[3]) for x in nd)
s = json.load(open(os.path.join(D, '_schema.json')))
s['tables']['lop_asset'] = {"file": "lop_asset.csv", "key": "asset_id", "desc": "Q100: lớp làm của từng asset (sinh bởi tools/v11/gen_chia_lop.py)",
  "cols": [{"name": "asset_id", "type": "id", "desc": ""}, {"name": "lop", "type": "int", "desc": ""}, {"name": "realm", "type": "str", "desc": ""}, {"name": "phai", "type": "str?", "desc": ""}, {"name": "frame_uoc", "type": "int", "desc": ""}]}
s['tables']['lop_noi_dung'] = {"file": "lop_noi_dung.csv", "key": "doi_tuong_id", "desc": "Q100: lớp làm của map, quái, boss, kỹ năng, nhiệm vụ, NPC",
  "cols": [{"name": "doi_tuong_id", "type": "id", "desc": ""}, {"name": "loai", "type": "str", "desc": ""}, {"name": "realm", "type": "str", "desc": ""}, {"name": "lop", "type": "int", "desc": ""}]}
json.dump(s, open(os.path.join(D, '_schema.json'), 'w'), ensure_ascii=False, indent=2)
kq = {'asset': {l: [tong[l], fr[l]] for l in sorted(tong)}, 'noi_dung': {f'{k[0]}_L{k[1]}': v for k, v in sorted(c.items())},
      'nhom_L1': nh[1].most_common(12)}
print(json.dumps(kq, ensure_ascii=False))
