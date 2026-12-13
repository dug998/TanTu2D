# Sinh lại docs/gdd/35_so_ton_tai.md từ data/ton_tai.csv. Chạy: python3 docs/gdd/tools/gen_so_ton_tai.py docs/gdd
import csv, collections
import sys, os
BASE = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), '..')
T = list(csv.DictReader(open(os.path.join(BASE, 'data', 'ton_tai.csv'), encoding='utf-8')))
ORDER = ["CANH_GIOI","PHAI","CHUC_VI_TONG","TIEM_NANG","TRANG_PHUC","KY_NANG","TRANG_THAI","TRANG_BI_BAC","TRANG_BI_O","VAT_PHAM","NGUYEN_LIEU","TIEN_TE",
         "MAP","QUAI","BOSS","NPC","NHIEM_VU","HOAT_DONG","THE_KIEP","DANH_HIEU",
         "KHU_TONG","QUAN_HE_TONG","HE_DAO","CHUONG_TRUYEN","PHO_DIEN","DAO_LU",
         "PHOI_HOP","O_THOI_TRANG","BO_THOI_TRANG","SUU_TAM","GOI_NOI_DUNG"]
TEN = {"CANH_GIOI":"Cảnh giới","PHAI":"Phái","CHUC_VI_TONG":"Chức vị tông","TIEM_NANG":"Tiềm năng","TRANG_PHUC":"Trang phục cảnh giới","KY_NANG":"Kỹ năng",
       "TRANG_THAI":"Trạng thái","TRANG_BI_BAC":"Bậc trang bị","TRANG_BI_O":"Ô trang bị","VAT_PHAM":"Vật phẩm","NGUYEN_LIEU":"Nguyên liệu bãi","TIEN_TE":"Tiền tệ và điểm",
       "MAP":"Map","QUAI":"Quái","BOSS":"Boss","NPC":"NPC","NHIEM_VU":"Nhiệm vụ","HOAT_DONG":"Hoạt động","THE_KIEP":"Thẻ Thiên Kiếp","DANH_HIEU":"Danh hiệu",
       "KHU_TONG":"Khu tông môn","QUAN_HE_TONG":"Quan hệ tông","HE_DAO":"Hệ đạo","CHUONG_TRUYEN":"Chương truyện","PHO_DIEN":"Phô diễn","DAO_LU":"Đạo lữ",
       "PHOI_HOP":"Phối hợp chiêu","O_THOI_TRANG":"Ô thời trang","BO_THOI_TRANG":"Bộ thời trang","SUU_TAM":"Mốc sưu tầm","GOI_NOI_DUNG":"Gói nội dung"}
Q = [("q1_hinh_hai","Trông ra sao"),("q2_xuat_hien","Ở đâu"),("q3_cach_co","Có bằng cách nào"),("q4_dieu_kien","Điều kiện"),("q5_cach_dung","Thao tác"),
     ("q6_tac_dung","Tác dụng"),("q7_muc_dich","Vì sao tồn tại / bỏ đi thì mất gì"),("q8_vong_doi","Vòng đời"),("q9_lien_ket","Liên kết"),("q10_gap_lan_dau","Gặp lần đầu"),
     ("q11_gia_tri_lau_dai","Về lâu dài được gì"),("q12_choi_cung","Chơi cùng ai")]
g = collections.defaultdict(list)
for r in T: g[r["nhom"]].append(r)
out = ["# 35 – Sổ tồn tại (bản đọc của `data/ton_tai.csv`)", "",
       "> Sinh tự động từ `data/ton_tai.csv`. **Sửa ở CSV, không sửa file này.** Luật ở file 34 và 38. Mỗi thẻ trả lời 12 câu, kèm luật vẽ (`art_id`, file 38 mục 2) và luật code (`dev_id`, file 38 mục 3).", "",
       "| Nhóm | Số thẻ |", "| --- | --- |"] + [f"| {TEN[k]} | {len(g[k])} |" for k in ORDER] + [""]
for k in ORDER:
    out.append(f"## {TEN[k]}\n")
    for r in g[k]:
        tag = "" if r["trang_thai"] == "DU" else f" [{r['trang_thai']}]"
        out.append(f"### `{r['ma']}` {r['ten']}{tag}\n")
        out.append(f"Vòng lặp: `{r['vong_lap']}` · gặp ở level {r['level_gap']} · art `{r.get('art_id','')}` · dev `{r.get('dev_id','')}`\n")
        for c, t in Q:
            v = r[c].replace(";", "; ") if c == "q9_lien_ket" else r[c]
            out.append(f"{Q.index((c,t))+1}. **{t}:** {v}")
        if r["ghi_chu"]: out.append(f"\n_Ghi chú: {r['ghi_chu']}_")
        out.append("")
open(os.path.join(BASE, '35_so_ton_tai.md'), 'w', encoding='utf-8').write("\n".join(out))
