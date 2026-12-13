# Nạp data/*.csv vào MySQL theo sql/khoa.json. Dùng: python tools/load_sql.py --host 127.0.0.1 --user root --password xxx
# Cần: pip install pymysql. Chạy sql/schema.sql trước.
import argparse, csv, json, os
import pymysql
_t = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); B = os.environ.get('NT_GDD') or (_t if os.path.isdir(os.path.join(_t, 'data')) else os.path.join(_t, 'docs', 'gdd'))  # chạy được cả trong bộ tài liệu lẫn dự án (docs/gdd)
a = argparse.ArgumentParser(); a.add_argument('--host', default='127.0.0.1'); a.add_argument('--user', default='root'); a.add_argument('--password', default=''); a.add_argument('--db', default='tantu')
o = a.parse_args(); k = json.load(open(os.path.join(B, 'sql', 'khoa.json')))
con = pymysql.connect(host=o.host, user=o.user, password=o.password, database=o.db, charset='utf8mb4'); cur = con.cursor()
cur.execute('SET FOREIGN_KEY_CHECKS=0')
for n in k['thu_tu_nap']:
    rows = list(csv.DictReader(open(os.path.join(B, 'data', n + '.csv'), encoding='utf-8')))
    cur.execute(f'DELETE FROM `{n}`')
    if rows:
        cols = list(rows[0].keys()); q = f"INSERT INTO `{n}` ({','.join('`'+c+'`' for c in cols)}) VALUES ({','.join(['%s']*len(cols))})"
        cur.executemany(q, [[(r[c] if r[c] != '' else None) for c in cols] for r in rows])
    print(n, len(rows))
cur.execute('SET FOREIGN_KEY_CHECKS=1'); con.commit(); print('xong')
