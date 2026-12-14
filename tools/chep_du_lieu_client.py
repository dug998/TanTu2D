# Chép các CSV client cần để HIỂN THỊ (không có số cân bằng) từ docs/gdd/data sang Assets/_MainProject/Resources/Data.
# Chạy lại sau mỗi lần sửa CSV trong danh sách hoặc sau "Cập nhật tài liệu". Dùng: python tools/chep_du_lieu_client.py
import os, shutil
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')
NGUON = os.path.join(GOC, 'docs', 'gdd', 'data')
DICH = os.path.join(GOC, 'Assets', '_MainProject', 'Resources', 'Data')
DANH_SACH = ['map.csv', 'error_code.csv', 'text.csv', 'realm.csv', 'thien_kiep_the.csv', 'effect.csv', 'skill.csv', 'sect.csv', 'buff.csv', 'vfx_spec.csv']   # thêm file khi client cần hiển thị thêm
os.makedirs(DICH, exist_ok=True)
for ten in DANH_SACH:
    shutil.copyfile(os.path.join(NGUON, ten), os.path.join(DICH, ten))
    print('chep', ten)
