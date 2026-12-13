# v10: kiểm Chiêu Văn trong PvP – một phái có Chiêu Văn tối ưu (+x% sát thương) còn 4 phái không có: tỉ lệ thắng thay đổi bao nhiêu
import csv
from v8_common import L, W, SECTS
import v9_combat as C

HS = {}
for r in L("pvp_he_so.csv"):
    HS.setdefault(int(r["level"]), {})[r["sect_id"][5:]] = int(r["he_so_bp"]) / 10000


def avg(M, s):
    return sum(M[(s, b)][0] for b in SECTS if b != s) / 4


def run(boosts=None, levels=(36, 54)):
    from v10_systems import CV_RULE
    boosts = boosts or (0.10, 0.10 * CV_RULE["pvp_he_so_bp"] / 10000)
    out = []
    for L_ in levels:
        base = HS[L_]
        M0 = C.pvp_matrix(L_, mods=dict(base), n=24)
        for s in SECTS:
            row = dict(level=L_, sect_id=f"SECT_{s}", khong_chieu_van=round(avg(M0, s), 3))
            for b in boosts:
                m = dict(base); m[s] *= 1 + b
                M = C.pvp_matrix(L_, mods=m, n=24)
                row["them_100" if b == 0.10 else "them_pvp"] = round(avg(M, s), 3)
            out.append(row)
    W("chieu_van_pvp_test.csv", out)
    return out


if __name__ == "__main__":
    for r in run():
        print(r)
