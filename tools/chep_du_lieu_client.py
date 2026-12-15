# Chép các CSV client cần để HIỂN THỊ (không có số cân bằng) từ docs/gdd/data sang Assets/_MainProject/Resources/Data.
# Chạy lại sau mỗi lần sửa CSV trong danh sách hoặc sau "Cập nhật tài liệu". Dùng: python tools/chep_du_lieu_client.py
import os, shutil
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')
NGUON = os.path.join(GOC, 'docs', 'gdd', 'data')
DICH = os.path.join(GOC, 'Assets', '_MainProject', 'Resources', 'Data')
DANH_SACH = [
    'map.csv', 'error_code.csv', 'text.csv', 'realm.csv', 'thien_kiep_the.csv',
    'effect.csv', 'skill.csv', 'sect.csv', 'buff.csv', 'vfx_spec.csv',
    'item.csv', 'material.csv', 'dong_phu.csv', 'dong_phu_luat.csv', 'equip_base.csv',
    'cuong_hoa.csv', 'cuong_hoa_bac.csv', 'do_tinh_luat.csv', 'npc.csv',
    'map_thong_so_lop1.csv', 'map_thong_so_lop2.csv', 'map_gate.csv', 'npc_dialogue.csv',
    'quest.csv', 'quest_objective.csv', 'lop_noi_dung.csv', 'tan_hon_loi.csv', 'mob.csv', 'boss.csv', 'mob_skill.csv',
]   # thêm file khi client cần hiển thị thêm
os.makedirs(DICH, exist_ok=True)
for ten in DANH_SACH:
    shutil.copyfile(os.path.join(NGUON, ten), os.path.join(DICH, ten))
    print('chep', ten)
