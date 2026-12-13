# v10: sinh tài liệu 44–48 từ CSV. Chạy cuối pipeline; số trong tài liệu luôn khớp dữ liệu.
import csv, collections, statistics
G = __import__("os").environ.get("NT_GDD", __import__("os").path.normpath(__import__("os").path.join(__import__("os").path.dirname(__import__("os").path.abspath(__file__)), "..", ".."))) + "/"
D = G + "data/"


def L(f):
    return list(csv.DictReader(open(D + f, encoding="utf-8")))


def tb(rows, cols, head=None):
    head = head or cols
    o = ["| " + " | ".join(head) + " |", "|" + "---|" * len(head)]
    for r in rows:
        o.append("| " + " | ".join(str(r[c] if isinstance(r, dict) else r[i]).replace("|", "/").replace("\n", " ") for i, c in enumerate(cols)) + " |")
    return "\n".join(o)


def pc(x):
    return f"{round(float(x) * 100)}%"


SN = {"SECT_KIM": "Kim", "SECT_THO": "Thổ", "SECT_HOA": "Hỏa", "SECT_THUY": "Thủy", "SECT_MOC": "Mộc"}
AN = {"BAN": "BẬN 1h+4h treo", "CHUAN": "CHUẨN 3h+9h", "CAY": "CÀY 6h+14h"}


def doc44():
    cn = L("cam_nang_trang.csv")
    return f"""# 44 – Cẩm nang người chơi (web hướng dẫn + bản cập nhật)

> v10. Nguồn: `cam_nang_trang.csv`. Bản mẫu chạy được: `tools/sim/gen_camnang.py` → `web_camnang/index.html` (artifact "Cẩm nang Nghịch Thiên" – tên artifact cũ, nội dung đổi sang Tán Tu ở v11).

## 1. Mục tiêu đo được
- Người chơi mới đọc **Tân thủ + Chọn phái** dưới 5 phút, chọn phái xong không phải hỏi lại trên kênh cộng đồng.
- Mọi số trên web (tỉ lệ, giá thuê, ngày lên cảnh giới, lịch) **sinh từ CSV** – không ai gõ tay số. Đổi CSV → chạy `gen_camnang.py` → web khớp.
- Mỗi bản cập nhật có patch note theo mẫu §4, đăng cùng ngày bảo trì.

## 2. Cây trang
{tb(cn, ["trang_id", "ten", "noi_dung", "nguon_du_lieu"], ["Trang", "Tên", "Nội dung", "Lấy số từ"])}

## 3. Luật ngôn phong (bắt buộc, skill `nt-cam-nang` kiểm)
| # | Luật | Sai | Đúng |
|---|---|---|---|
| 1 | Nói "bạn", câu ngắn ≤ 25 chữ | "Người chơi cần tiến hành thu thập…" | "Bạn nhặt đủ 10 lá là đổi được." |
| 2 | Không lộ mã nội bộ (ID, tên cột, bp) | "ACT_BOSS_TG 11:30" | "Boss thế giới 11:30" |
| 3 | Số luôn kèm đơn vị và ý nghĩa | "+600 bp" | "+6% vùng chiêu" |
| 4 | Tỉ lệ ngẫu nhiên phải công khai đủ | "Có cơ hội ra Cực phẩm" | "Cực phẩm 2%" |
| 5 | Nói thẳng điều bất lợi | (giấu việc đổi phái không được) | "Không đổi phái được." |
| 6 | Mỗi trang có 1 hành động tiếp theo | — | "Đọc trang Chọn phái trước." |
| 7 | Không văn chương, không tên riêng truyện có sẵn | "Thiên địa chấn động…" | "6 đợt sét, chọn 1 trong 4 thẻ." |
| 8 | Nerf phải ghi số cũ → mới và lý do 1 câu | "Điều chỉnh Hộ Mạch Đan" | "Hộ Mạch Đan +12% → +6% máu: để may rủi có ý nghĩa." |

## 4. Mẫu patch note
```
# Bản cập nhật <số> – <ngày>
Tóm tắt 1 câu: bản này cho bạn <điều mới chính>.
## Mới
- <Tên>: <làm gì> – mở từ <cảnh giới>, <giờ nếu có>.
## Thay đổi
- <Tên>: <cũ> → <mới>. Vì: <1 câu>.
## Sửa lỗi
- <Hiện tượng người chơi thấy> – đã sửa.
## Bù
- <Quà bù nếu bảo trì quá giờ hẹn>.
```
Luật: mục "Thay đổi" **không được rỗng nếu CHANGELOG_GDD có dòng đổi số**; skill `nt-ban-cap-nhat` (S10) lấy diff CSV giữa 2 tag để sinh nháp.

## 5. Vận hành
| Việc | Ai | Khi |
|---|---|---|
| Sinh lại web từ CSV | `nt-cam-nang` (S11) | Mỗi lần CSV đổi, trước bảo trì |
| Nháp patch note từ diff | `nt-ban-cap-nhat` (S10) | Ngày bảo trì −1 |
| Đọc duyệt giọng văn | Dev/người viết | Trước đăng |
| Đăng web + kênh cộng đồng | Người vận hành | Giờ mở server sau bảo trì |
"""


def doc45():
    th = L("deco_theme.csv"); q = L("deco_quota.csv"); pr = L("deco_prop.csv"); ro = L("fashion_roll.csv"); hs = L("han_su_dung.csv"); sx = L("su_kien_xu.csv")
    qa = collections.defaultdict(int)
    for r in q: qa[r["map_id"]] += int(r["so_cho"])
    gio = collections.defaultdict(int)
    for p in pr: gio[p["theme_id"]] += int(p["gio_ve"])
    for t in th: t["gio_tong"] = gio[t["theme_id"]] + int(t["gio_ve"])
    rows = [r for r in ro if r["chi_so"] == "ATK"]
    for r in ro: r["tl"] = f"{int(r['ti_le_pham_bp']) / 100:g}%"; r["min"] = f"{int(r['gia_tri_min_bp']) / 100:g}%"; r["max"] = f"{int(r['gia_tri_max_bp']) / 100:g}%"
    for r in hs: r["gia"] = f"{int(r['ti_le_gia_bp']) / 100:g}%"
    ev = L("playtest_sukien.csv")
    agg = []
    for a in ("BAN", "CHUAN", "CAY"):
        rr = [r for r in ev if r["arch"] == a]
        c = collections.Counter(r["mat_na_pham"] for r in rr)
        agg.append([AN[a], f"{sum(r['trang_phuc'] == 'VV' for r in rr)}/{len(rr)}", ", ".join(f"{k} {v}" for k, v in c.most_common()), f"{statistics.mean(float(r['lan_tay']) for r in rr):.1f}", f"{statistics.mean(float(r['ngay_tham_gia']) for r in rr):.0f}"])
    return f"""# 45 – Sự kiện: trang trí map, chỉ số ngẫu nhiên, hạn sử dụng

> v10. Nguồn: `deco_theme.csv`, `deco_prop.csv`, `deco_quota.csv`, `fashion_roll.csv`, `han_su_dung.csv`, `su_kien_xu.csv`. Kết quả chơi thử: `playtest_sukien.csv`.

## 1. Vòng giữ chân
Ngày tham gia → xu sự kiện → (a) đổi bản thuê/vĩnh viễn trang phục chính, (b) tẩy chỉ số mặt nạ/vũ khí → mốc ngày tặng 3 ngày mặc thử → thích bộ đó → cày tiếp để mua đứt. **120 ngày dùng cộng dồn cùng một món = vĩnh viễn** – người chỉ thuê vẫn có đích.

## 2. Xu sự kiện
{tb(sx, ["khoa", "gia_tri", "ghi_chu"], ["Khóa", "Giá trị", "Ý nghĩa"])}

Trần 200 xu/ngày chặn người cày 14 giờ bỏ xa người 1 giờ quá 5 lần (40+20×1 = 60 so với 200 = 3,3 lần).

## 3. Hạn sử dụng (cột `han_ngay` trong shop)
{tb(hs, ["han_id", "so_ngay", "gia", "cach_nhan"], ["Mã", "Ngày", "Giá so với vĩnh viễn", "Có ở đâu"])}

Luật: hết hạn món vẫn nằm trong tủ (xám), bấm Gia hạn; ngày đã dùng cộng vào mốc 120. Món thuê **không cộng chỉ số** (chỉ món vĩnh viễn hoặc món có dòng ngẫu nhiên mới cộng) → thuê là mua nhìn, không mua sức mạnh.

## 4. Chỉ số ngẫu nhiên (mặt nạ, vũ khí sự kiện)
Mỗi món 1 dòng; dòng chọn theo trọng số, phẩm chọn theo tỉ lệ công khai, giá trị đều trong khoảng phẩm × trần dòng.

{tb(rows, ["roll_id", "ten_pham", "tl", "min", "max", "tay_gia_tri_xu", "doi_dong_xu"], ["Loại", "Phẩm", "Tỉ lệ", "Từ (% trần)", "Đến (% trần)", "Tẩy giá trị (xu)", "Đổi dòng (xu)"])}

Trần dòng (bp): mặt nạ ATK/HP 150, Tu vi 300, Rơi đồ 200; vũ khí ATK 150, HP 100, Tu vi 200, Rơi đồ 150. Tẩy cho chọn giữ cũ/mới. **Không bán lượt tẩy bằng Linh Ngọc** (LT16/LT24 chặn trong validator).

## 5. Trang trí map theo mùa
{tb(th, ["theme_id", "ten", "mo_ta", "thoi_tiet_vfx", "nhac", "mau_lut", "gio_tong"], ["Chủ đề", "Tên", "Đồ trang trí", "Thời tiết", "Nhạc", "Màu LUT", "Giờ vẽ"])}

Cách làm (không đụng tilemap): map có lớp `DECO_SLOT` gồm điểm neo theo 6 loại chỗ (đèn, cây, cổng, sạp, cờ, thảm nền). Khi pack sự kiện bật, client đặt prop của chủ đề vào điểm neo đúng loại; hết sự kiện gỡ. 1 prop dùng chung mọi map. Số điểm neo theo map: {", ".join(f"{k} {v}" for k, v in qa.items())}.

Chi phí art: mỗi chủ đề 6 prop + 1 LUT ≈ {max(t['gio_tong'] for t in th)} giờ vẽ. Server không đổi gì (prop chỉ client).

## 6. Kết quả chơi thử 260 ngày (4 sự kiện × 5 phái)
{tb(agg, [0, 1, 2, 3, 4], ["Kiểu chơi", "Có trang phục vĩnh viễn", "Phẩm mặt nạ cuối", "Lần tẩy TB", "Ngày tham gia TB"])}

Đọc: người chơi 1 giờ vẫn có trang phục vĩnh viễn ở 3/4 sự kiện và mặt nạ phẩm Tốt; người cày có Cực phẩm khoảng 1/2 sự kiện. Mặt nạ Cực phẩm ATK +1,5% – đủ để săn, không đủ lệch PvP (trần thời trang chung 5%).
"""


def doc46():
    ag = L("agent_skill.csv")
    return f"""# 46 – Agent skill cho Claude Code (bảo vệ dự án)

> v10. Nguồn: `agent_skill.csv`. Mỗi skill là 1 thư mục `.claude/skills/<tên>/SKILL.md` + script trong `tools/`. Luật chung: skill **không bao giờ sửa CSV mà không chạy `tools/sim/run_sim.sh` (validator + kiểm chéo + parity)**; mọi kết quả ghi vào `CHANGELOG_GDD.md`.

## 1. Danh sách
{tb(ag, ["ma", "ten", "loai", "dung_khi", "lam_gi", "cong_kiem", "luot"], ["Mã", "Tên", "Loại", "Dùng khi", "Làm gì", "Cổng kiểm", "Đợt"])}

## 2. Thứ tự xây
Đợt 1: S0 nền tảng (`tools/sim/run_sim.sh` đã có sẵn trong gói) + A1 kiểm dữ liệu → S1 thẻ tồn tại → S2 trang phục → S10, S11, S13, S14. Đợt 2: chiêu/VFX, quay video, phát hành. Đợt 3: quái/boss, sự kiện, cân bằng, deco. Đợt 4: map. Subagent (A*) chỉ đọc + báo cáo, không ghi file.

## 3. Checklist quay video (skill `nt-quay-video`)
| Hạng mục | Yêu cầu |
|---|---|
| Khung | Dọc 1080×1920 30fps (TikTok/Reels/Shorts) **và** ngang 1920×1080 60fps (YouTube, trang chủ) |
| Vùng an toàn dọc | Chữ và nhân vật chính trong khung giữa 1080×1420 (chừa 250px trên, 250px dưới cho UI nền tảng) |
| Camera | Zoom pixel nguyên (2× hoặc 3×), tắt làm mượt ảnh, khóa camera theo nhân vật, không rung quá 4px |
| Build | Build quay riêng: ẩn tên tài khoản, ẩn ID, ẩn panel debug, ẩn số server; chat giả lập bằng tên NPC |
| Kịch bản | 3 giây đầu là khoảnh khắc mạnh nhất (sét Thiên Kiếp, combo nổ); tổng 15–30 giây dọc, 60–90 giây ngang |
| Phụ đề | Tiếng Việt, cỡ ≥ 48px trên khung dọc, viền đen 3px; không dùng thuật ngữ nội bộ (luật 44 §3) |
| Âm thanh | Nhạc tự sáng tác hoặc có giấy phép ghi rõ trong `ref/am_nhac.md`; SFX game giữ ở −6 dB so với nhạc |
| Không được có | Số liệu chưa chốt (ghi "đang thử nghiệm"), vật phẩm nạp tiền chưa công bố, tên riêng truyện có sẵn |
| Đầu ra | `video/<ngày>_<chủ đề>_{{doc,ngang}}.mp4` + ảnh bìa 1080×1920 + file mô tả (tiêu đề ≤ 60 ký tự, 3 hashtag) |
| Cổng kiểm | Skill chạy ffprobe: đúng kích thước, fps, thời lượng; chụp 3 khung (0s, giữa, cuối) để người duyệt |

## 4. Rủi ro
- Skill sinh nhiều file nhanh → dự án phình. Chặn: S1 báo file không có `art_id`/`dev_id` hoặc không ai tham chiếu.
- Skill sửa số theo cảm tính. Chặn: mọi đổi số phải qua mô phỏng (`run_sim.sh` chế độ ĐO) và ghi kết quả trước/sau; bộ CHỈNH (`v9_combat`, `v9_econ`, `v10_kiep`) chỉ Lead GD chạy.
"""


def doc47():
    ks = L("kiep_sim.csv"); kd = L("ket_dan_pham.csv"); cv = L("chieu_van.csv"); kh = L("chieu_khieu.csv"); db = L("doat_bao_rule.csv"); cvt = L("chieu_van_pvp_test.csv"); li = L("lich_ngay.csv")
    for r in ks:
        r["cb"] = pc(r["co_chuan_bi"]); r["kcb"] = pc(r["khong_chuan_bi"]); r["tm"] = pc(r["thang_tam_ma_khi_qua_set"]) if r["thang_tam_ma_khi_qua_set"] not in ("", "–") else "–"
        r["sect"] = " / ".join(pc(r["co_chuan_bi_" + s]) for s in ("KIM", "THO", "HOA", "THUY", "MOC"))
    for r in cv: r["v1"] = f"{int(r['gia_tri_cap1_bp']) / 100:g}%"; r["v5"] = f"{int(r['gia_tri_cap5_bp']) / 100:g}%"; r["pvp"] = f"×{int(r['pvp_he_so_bp']) / 10000:g}"
    for r in cvt: r["s"] = SN[r["sect_id"]]
    for r in kd: r["hp"] = f"+{int(r['thuong_hp_bp']) / 100:g}%"
    mx = max(float(r["them_100"]) for r in cvt)
    return f"""# 47 – Hệ thống mới v10

> Nguồn: `thien_kiep.csv`, `kiep_sim.csv`, `ket_dan_pham.csv`, `chieu_van.csv`, `chieu_khieu.csv`, `doat_bao_rule.csv`, `lich_ngay.csv`, `outfit` (cột `trang_thai_art`, `du_phong`, `giai_doan`).

## 1. Thiên Kiếp – đổi công thức (v10)
- Sát thương sét = `k × máu gốc của chính bạn × ngẫu nhiên(0,6–1,8)`, **bỏ qua phòng thủ**. Lý do: công thức cũ theo phòng thủ làm Kim qua 24%, Thổ 100%.
- Đồ chuẩn bị nerf: Hộ Mạch Đan +12% → **+6% máu**; Hộ Tâm Đan 2% → **1%/đợt**; Tị Lôi Phù 2 → **1 lá**; linh mạch/hộ pháp −5% sét.
- `k` tìm bằng chia đôi cho tỉ lệ qua sét có chuẩn bị = 70% (83% ở kiếp có Tâm Ma) – bảng chỉnh: `kiep_tune_log.csv`.

## 2. Tâm Ma Kiếp (đợt 7, từ Nguyên Anh)
Đấu bóng của chính mình trong tâm cảnh: **máu đầy cả 2 bên**, bóng mạnh ×`tam_ma_hs` cộng thêm 30% phần máu bạn đã mất ở 6 đợt sét; không có vòng thu hẹp; 60 giây; hết giờ xử theo % máu còn (v10.1: hòa thì so % sát thương – xem dưới). AI: `AI_TAMMA` (dùng đúng bộ chiêu của bạn). Thẻ Định Tâm: bóng −8%.

Hệ số bóng riêng (phái, kiếp): `tam_ma_phai.csv` – chỉnh bằng mô phỏng để mọi phái thắng Tâm Ma ≈ 87%. Server: hệ số bóng = `tam_ma_hs_bp × he_so_bong_bp / 10000`.
**Luật tâm cảnh (v10.1, chốt thiết kế):** (1) hồi máu/khiên của người chơi ×0,5; (2) bóng chỉ chép chiêu gây sát thương và khống chế, **không chép hồi máu/khiên**; (3) từ giây 20 Tâm Hỏa đốt cả hai 1,5% máu tối đa/giây; (4) hết 60 giây: ai còn nhiều % máu hơn thắng, **hòa thì so % sát thương đã gây** – không còn "hòa = thắng".
Vì sao: gương phái Mộc trước kéo hết giờ với máu đầy nên luôn thắng (bóng chạm trần ×2,6). Mô phỏng 1D cho kết quả 0/1 theo ai ra khống chế trước nên **chưa dùng để chỉnh hệ số** – `tam_ma_phai.csv` giữ số v10; hệ số Mộc chốt bằng chơi thử thật ở kiếp Nguyên Anh (test Tết Dương), mục tiêu 80–90% như 4 phái kia.

{tb(ks, ["canh_gioi", "cb", "kcb", "tm", "sect"], ["Lên", "Có chuẩn bị", "Không chuẩn bị", "Thắng Tâm Ma khi qua sét", "Có chuẩn bị Kim/Thổ/Hỏa/Thủy/Mộc"])}

## 3. Phẩm Kết Đan
Phẩm theo % máu còn sau kiếp Kết Đan, ngưỡng theo phân vị mô phỏng.

{tb(kd, ["pham", "hp_con_pct_min", "hp", "thien_tuong_id", "thong_bao_server", "tay_dan"], ["Phẩm", "Máu còn ≥ %", "Máu tối đa vĩnh viễn", "Thiên tượng", "Thông báo server", "Độ lại"])}

## 4. Khiếu chiêu + Chiêu Văn
{tb(kh, ["khieu", "dieu_kien", "gia_tri", "mo_ta", "tran_tong_bp", "ghep"], ["Khiếu", "Điều kiện", "Giá trị", "Mô tả", "Trần tổng (bp)", "Ghép"])}

{tb(cv, ["cv_id", "ten", "hieu_ung", "v1", "v5", "hinh_dang_ap_dung", "pvp"], ["Mã", "Tên", "Hiệu ứng", "Cấp 1", "Cấp 5", "Hình dạng chiêu", "PvP"])}

Kiểm PvP (một phái max Chiêu Văn, phái kia không): nếu tính đủ giá trị, phái đó thắng tới **{pc(mx)}** – vì thế PvP chỉ tính ×0,3 (v10.1, trước ×0,5): thêm tối đa **{max(float(r['them_pvp']) - float(r['khong_chieu_van']) for r in cvt) * 100:+.0f} điểm %** tỉ lệ thắng (trần +12 điểm, LT24, KC_058; mô phỏng 1D rất nhạy: +3% sát thương đủ để Kim lv54 qua ngưỡng hạ gục trong 1 combo). Bảng `chieu_van_pvp_test.csv`.

Quy đổi sức mạnh (v10.1, kiểm chéo bắt trần +10% không đo được): mỗi Chiêu Văn có `he_so_quy_doi_bp` (chiêu chiếm ~25% sát thương; hiệu ứng phụ tính nửa) → `diem_suc_manh_bp` ở cấp 5 ≤ 400 (4%). Trần +10% tính trên tổng điểm; vượt thì server co đều. Phân Quang giảm 20–40% → 10–20% sát thương tia thêm. Bạo (chỉ đánh quái) PvP = 0.

## 5. Huyết Hoang Đoạt Bảo
{tb(db, ["khoa", "gia_tri", "ghi_chu"], ["Khóa", "Giá trị", "Ý nghĩa"])}

v10.1: Đoạt Bảo mở lv 37 nhưng Cấm Chế mở lv 46 – Rương Đồng không còn khóa cứng, chỉ phá chậm 8 giây (bị đánh là ngắt), có Cấm Chế cấp 1 hoặc Nhập Môn Hậu Thổ thì 2 giây.

## 6. Lịch ngày
{tb(li, ["ngay", "gio", "phut", "act_id", "quy_mo", "ghi_chu"], ["Ngày", "Giờ", "Phút", "Hoạt động", "Quy mô", "Ghi chú"])}

Luật: không 2 hoạt động quy mô SERVER trùng giờ; mỗi khung 2 giờ tối đa 1 hoạt động bắt buộc (validator LT26).

## 7. Trang phục giai đoạn 1 (10 bộ vẽ, 40 bộ dữ liệu)
- Cột `giai_doan` (1/2/3), `trang_thai_art` (CHUA_VE/DA_VE), `du_phong` (outfit_id dùng thay khi chưa vẽ).
- Client: nếu `trang_thai_art != DA_VE` → hiện `du_phong`, shop ẩn món. Thêm bộ mới = thêm dòng CSV + thả sprite đúng tên → không sửa code.
- LT23: chuỗi dự phòng không vòng, kết thúc ở bộ `DA_VE` (KC_061: hiện 11 bộ DA_VE / 41).
"""


def doc48():
    mo = L("playtest_moc.csv"); kt = L("playtest_kinhte.csv"); db = L("playtest_doatbao.csv"); ki = L("playtest_kiep.csv")
    for r in mo: r["a"] = AN[r["arch"]]; r["s"] = SN[r["sect_id"]]
    for r in db: r["a"] = AN[r["arch"]]; r["s"] = SN[r["sect_id"]]; r["rut"] = pc(r["ti_le_rut"])
    kq = collections.defaultdict(list)
    for r in ki: kq[(r["arch"], r["den"])].append(int(r["so_lan"]))
    krow = [[AN[a], d, f"{statistics.mean(v):.1f}", max(v)] for (a, d), v in kq.items()]
    km = collections.defaultdict(list)
    for r in kt: km[(r["arch"], r["canh_gioi"])].append(r)
    kr = [[AN[a], c, f"{statistics.mean(float(x['tieu_tren_kiem']) for x in v):.2f}", f"{statistics.mean(float(x['thuoc_pct']) for x in v):.1f}%", f"{statistics.mean(float(x['cuong_hoa_pct']) for x in v):.0f}%",
           f"{statistics.mean(float(x['tinh_luyen_pct']) for x in v):.0f}%", f"{statistics.mean(float(x['tay_dp_pct']) for x in v):.0f}%", f"{statistics.mean(float(x['ton_cuoi_ngay_thu_nhap']) for x in v):.1f}"] for (a, c), v in km.items()]
    return f"""# 48 – Số liệu chơi thử (Cây tu luyện Tán Tu – artifact cũ tên "Cây tu luyện Nghịch Thiên")

> v10. Engine: `tools/sim/v10_playtest.py` (Python) = `playtest_engine.js` (web) – cùng RNG mulberry32, kiểm khớp 15/15 bằng `parity_playtest.js`. Mỗi ô = 1 nhân vật chơi 260 ngày từ ngày mở server.

## 1. Giả định
| Kiểu | Chơi chủ động/ngày | Treo/ngày | Hành vi |
|---|---|---|---|
| BẬN | 1 giờ | 4 giờ | Làm nhiệm vụ tông, 1 bí cảnh, không săn boss |
| CHUẨN | 3 giờ | 9 giờ | Đủ hoạt động lịch, chuẩn bị kiếp |
| CÀY | 6 giờ | 14 giờ | Mọi hoạt động, tẩy mặt nạ tới Cực phẩm |

Tu vi/giờ, thu nhập, giá cường hóa lấy đúng CSV (`realm`, `exp_rate`, `cuong_hoa`); độ kiếp dùng `kiep_sim`; sự kiện theo `content_pack` 2027.

## 2. Ngày đạt cảnh giới
{tb(mo, ["a", "s", "ngay_R2", "ngay_R3", "ngay_R4", "ngay_R5", "ngay_R6", "ngay_R7", "level_ngay_30", "level_ngay_90", "tong_lan_do_kiep", "lan_truot"], ["Kiểu", "Phái", "Trúc Cơ", "Kết Đan", "Nguyên Anh", "Hóa Thần", "Anh Biến", "Vấn Đỉnh", "Lv ngày 30", "Lv ngày 90", "Lần độ kiếp", "Trượt"])}

Chênh giữa 5 phái cùng kiểu chơi ≤ 9 ngày ở Vấn Đỉnh → không phái nào bị bỏ lại vì công thức kiếp mới.

**Ngày chạm cấp 63 (tối đa GĐ1):** {", ".join(f"{AN[a]} {min(int(r['ngay_lv63']) for r in mo if r['arch'] == a and r['ngay_lv63'])}–{max(int(r['ngay_lv63']) for r in mo if r['arch'] == a and r['ngay_lv63'])}" for a in ("CHUAN", "CAY"))}; BẬN chưa tới cấp 63 ở ngày 260. Kế hoạch cũ ghi ~180 ngày cho 2 giờ + 8 giờ treo – người chơi chuẩn 3 + 9 nhanh hơn ~20%. Sau cấp 63 trang bị vẫn tiến (file 49): ngày 260 người chơi chuẩn mới đưa {min(int(r['sao_tinh_luyen_260']) for r in mo if r['arch'] == 'CHUAN')}–{max(int(r['sao_tinh_luyen_260']) for r in mo if r['arch'] == 'CHUAN')}/150 cấp tinh luyện.

## 3. Số lần độ kiếp mỗi cảnh giới
{tb(krow, [0, 1, 2, 3], ["Kiểu", "Lên", "Lần TB", "Nhiều nhất"])}

## 4. Kinh tế theo cảnh giới (trung bình 5 phái)
{tb(kr, [0, 1, 2, 3, 4, 5, 6, 7], ["Kiểu", "Cảnh giới", "Tiêu / kiếm", "Tiền thuốc", "Cường hóa", "Tinh luyện", "Tẩy luyện", "Tồn (ngày thu nhập)"])}

v10.1: thêm tinh luyện dòng phụ (từ Hóa Thần) và Tẩy Luyện Phù giá tăng dần làm hố tiêu cuối game (file 49). Trước v10.1, Vấn Đỉnh tiêu/kiếm chỉ 0,36–0,63 vì đồ cường hóa xong là hết chỗ tiêu. BẬN ở Vấn Đỉnh vẫn thấp vì đang để dành cường hóa bậc 7 (45 ngày cuối của 260 ngày), không phải lạm phát.

## 5. Huyết Hoang Đoạt Bảo
{tb(db, ["a", "s", "phien", "rut", "tan_hon", "chieu_van", "lt_moi_phien", "gap_cay_cung_thoi_gian"], ["Kiểu", "Phái", "Phiên", "Rút ra kịp", "Tàn hồn", "Chiêu Văn", "Linh thạch mỗi phiên (20 phút)", "Gấp cày cùng 20 phút"])}

Đọc: Đoạt Bảo cho khoảng 1,3–1,5 lần cày bãi cùng thời gian (ngã mất một nửa đồ nhặt). v10 ghi nhầm cột "Linh thạch mỗi phiên" là số quy ra 1 giờ (×3) – kiểm chéo Gemini đọc thành ~20 lần cày; v10.1 tách 2 cột.

## 6. Sự kiện
Xem `45 §6` (cùng nguồn `playtest_sukien.csv`).

## 7. Giới hạn của mô phỏng
- Không mô phỏng chợ người chơi (giá do người chơi đặt) – thu nhập dùng giá NPC.
- Đoạt Bảo dùng tỉ lệ rút ra theo sức mạnh, không mô phỏng 40 người đánh nhau thật.
- Cần đối chiếu bằng log thật ở đợt test Tết Dương: so 3 cột ngày Trúc Cơ / Kết Đan / Nguyên Anh; lệch > 25% → chỉnh `exp_rate` trước khi mở nội bộ.
"""


def doc49():
    tl = L("tinh_luyen.csv"); tll = L("tinh_luyen_luat.csv"); dp = L("dong_phu.csv"); dpl = L("dong_phu_luat.csv"); gl = L("gift_code_loai.csv"); glu = L("gift_code_luat.csv")
    kt = L("playtest_kinhte.csv"); mo = L("playtest_moc.csv"); bo = L("boss_object.csv")
    for r in tl: r["tl"] = f"{int(r['ti_le_bp']) / 100:g}%"; r["tg"] = f"+{int(r['tang_gia_tri_bp']) / 100:g}%"; r["tb"] = "Giữ nguyên" if r["that_bai"] == "GIU" else "Tụt 1 cấp"
    for r in dp: r["b1"] = f"{int(r['max_bac1']) / 100:g}%" if r["don_vi"] == "PCT_BP" else r["max_bac1"]; r["b7"] = f"{int(r['max_bac7']) / 100:g}%" if r["don_vi"] == "PCT_BP" else r["max_bac7"]; r["pve"] = "Chỉ PvE" if r["chi_pve"] == "1" else ""
    vd = [r for r in kt if r["canh_gioi"] == "Vấn Đỉnh"]
    vrow = [[AN[r["arch"]], SN[r["sect_id"]], r["tieu_tren_kiem"], r["cuong_hoa_pct"] + "%", r["tinh_luyen_pct"] + "%", r["tay_dp_pct"] + "%", r["ton_cuoi_ngay_thu_nhap"]] for r in vd if r["sect_id"] == "SECT_KIM" or r["arch"] == "CHUAN"]
    lv63 = {a: [int(r["ngay_lv63"]) for r in mo if r["arch"] == a and r["ngay_lv63"]] for a in ("CHUAN", "CAY")}
    return f"""# 49 – Trang bị cuối game, chống lạm phát, gift code (v10.1)

> Nguồn: `tinh_luyen.csv`, `tinh_luyen_luat.csv`, `dong_phu.csv`, `dong_phu_luat.csv`, `gift_code_loai.csv`, `gift_code_luat.csv`, `playtest_kinhte.csv`. Người dùng hỏi 11/12: max cấp ~141 ngày thì đồ ra sao, kinh tế có lạm phát về sau, có gift code không.

## 1. Bản chất ở các game cày cuốc (tham khảo)
| Game | Cách giữ người chơi sau max cấp | Học gì |
|---|---|---|
| NSO | Đồ cấp + cường hóa +16, tinh luyện dòng, tẩy luyện bằng vật phẩm | Thiết kế gốc file 04 §5 đã lấy từ đây – v10.1 bật sớm ở GĐ1 |
| MU Origin | Tiến cấp đồ: 3 món thấp → 1 món cao, chỉ số cường hóa/gia cố **kế thừa** sang món mới | Đổi đồ không mất công (file 04 §3.6 chuyển cường hóa đã có) |
| Diablo III (Enchanter) | Đổi 1 dòng chỉ số, giá tăng mỗi lần trên cùng món | Hố tiêu không đáy, lợi ích giảm dần |
| Ultima Online, Runes of Magic | Hố tiêu bằng dịch vụ NPC, phí đổi màu, phí giao dịch | Tiêu không làm mạnh hơn: tốt cho cân bằng |
| VLTK Mobile, Yulgang (VN) | Gift code nhập ở web/Phúc lợi, quà vào hộp thư, có hạn và giới hạn lượt | Gift code là kênh kéo người về fanpage – phải có trần |

Nguyên lý: kinh tế MMO là **vòi** (quái, nhiệm vụ, boss, Đoạt Bảo, gift code) và **cống** (cường hóa, tinh luyện, tẩy, phí). Vòi chạy theo giờ chơi, không bao giờ tắt; cống của mình trước v10.1 tắt khi đồ cường hóa xong → linh thạch dồn lại → giá chợ tăng (lạm phát).

## 2. Đồ sau cấp 63: 4 tầng, đều đã có trong thiết kế
| Tầng | Mở | Bản chất | Hết việc khi |
|---|---|---|---|
| Bậc đồ 7 (Thái Cổ) | Vấn Đỉnh | Đổi đồ theo cảnh giới (file 04 §2.2) | Có đủ 10 ô phẩm Bảo/Tiên – săn phẩm Tiên (4 dòng) lâu |
| Cường hóa +13 → +16 | Trúc Cơ 5 trở lên | Tỉ lệ 15% → 5%, trượt về +12 (file 04 §3) | +16 cả 10 ô gần như không ai đạt |
| **Tinh luyện dòng phụ 0–5** | **Hóa Thần (v10.1)** | Mỗi cấp +10% giá trị dòng; cấp 4–5 trượt tụt | 30 dòng lên cấp 5 cần ~{round(sum(float(r['ky_vong_gio']) for r in tl) * 30):,} giờ thu nhập |
| **Tẩy luyện dòng phụ** | Có dòng phụ | Rút lại loại + giá trị 1 dòng; phù giá tăng 12%/lần trong tuần | Không đáy – dòng hoàn hảo trên 10 ô gần như không có |

### 2.1 Tinh luyện
{tb(tl, ["cap", "tl", "tb", "stn_tinhluyen", "gio_thu_nhap_moi_lan", "tg", "ky_vong_gio"], ["Lên cấp", "Tỉ lệ", "Trượt", "Tinh Luyện Thạch", "Phí (giờ thu nhập/lần)", "Giá trị dòng", "Kỳ vọng giờ để lên"])}

{tb(tll, ["khoa", "gia_tri", "ghi_chu"], ["Khóa", "Giá trị", "Ý nghĩa"])}

Phí tính theo **giờ thu nhập của cảnh giới hiện tại** (không cố định) nên luôn có ý nghĩa: người Hóa Thần (12.000 LT/giờ) thử cấp 1 mất 6.000 LT, người Vấn Đỉnh (70.000 LT/giờ) mất 35.000 LT.

### 2.2 Dòng phụ (file 04 §2.4 – v10.1 đưa vào CSV)
{tb(dp, ["dong_id", "ten", "o_ra", "b1", "b7", "pve"], ["Mã", "Dòng", "Ô ra", "Tối đa bậc 1", "Tối đa bậc 7", ""])}

{tb(dpl, ["khoa", "gia_tri", "ghi_chu"], ["Khóa", "Giá trị", "Ý nghĩa"])}

Khóa Dòng Phù: giữ dòng Linh Ngọc cũ (10 LN) và thêm đường linh thạch 20.000 LT – **chờ chốt lập trường nạp** (file 29).

## 3. Kết quả chống lạm phát (chơi thử 260 ngày)
{tb(vrow, [0, 1, 2, 3, 4, 5, 6], ["Kiểu", "Phái", "Tiêu/kiếm Vấn Đỉnh", "Cường hóa", "Tinh luyện", "Tẩy luyện", "Tồn (ngày thu nhập)"])}

- Trước v10.1: Vấn Đỉnh tiêu/kiếm 0,36–0,63 – linh thạch dồn lại không có chỗ tiêu. Sau: chuẩn và cày ≈ 0,99, tồn ≤ 1,5 ngày thu nhập. BẬN ở Vấn Đỉnh còn 0,53 vì đang để dành cường hóa bậc 7 trong 45 ngày cuối (chưa đạt +13 nên chưa mở tinh luyện/tẩy) – đó là tiết kiệm, không phải lạm phát.
- Cấp 63: người chơi chuẩn ngày {min(lv63['CHUAN'])}–{max(lv63['CHUAN'])}, cày ngày {min(lv63['CAY'])}–{max(lv63['CAY'])}. Ngày 260 người chơi chuẩn mới có {min(int(r['sao_tinh_luyen_260']) for r in mo if r['arch'] == 'CHUAN')}–{max(int(r['sao_tinh_luyen_260']) for r in mo if r['arch'] == 'CHUAN')}/150 cấp tinh luyện → còn việc tới GĐ2.
- Mô phỏng giả định Tinh Luyện Thạch đủ (không chặn). Thực tế đá từ Đoạt Bảo, boss, map VIP sẽ chặn trước – cần đối chiếu log test.

## 4. Gift code
{tb(gl, ["loai", "ten", "luot_moi_tk", "han_ngay", "tran_gio_thu_nhap", "qua_mau", "khi_nao"], ["Loại", "Tên", "Lượt/tài khoản", "Hạn (ngày)", "Trần (giờ thu nhập)", "Quà mẫu", "Khi nào phát"])}

{tb(glu, ["khoa", "gia_tri", "ghi_chu"], ["Khóa", "Giá trị", "Ý nghĩa"])}

Trong mô phỏng: gift code ≈ 2 giờ thu nhập ngày đầu + 2 giờ mỗi 30 ngày (≈ 0,5% thu nhập) – không đổi tiến độ. Gift code là công cụ **kéo người về kênh chính thức**, không phải nguồn sức mạnh.

## 5. Sửa từ kiểm chéo Gemini (10/12)
| Lỗi | Sửa |
|---|---|
| File 47 ghi XONG, dữ liệu DA_VE | File 47 + file gộp dùng DA_VE |
| 1 ô = 32 px ở VFX, 64 px ở tileset | Thống nhất 64 px; khung VFX 64–384 px = kich_thuoc_o × 64 |
| QST_MAIN_402 trỏ ACT_NGUHANH | Đổi ACT_PHOBAN_NH; LT29 mới còn bắt QST_MAIN_301 trỏ DGN_KHAOHACH → thêm ACT_KHAOHACH |
| Thiếu nhiệm vụ Tẩy Đan | QST_TAYDAN đủ 3 bảng + thẻ |
| Chiêu Văn trần +10% không đo được | Cột quy đổi `diem_suc_manh_bp` (≤ 4%/món); Bạo PvP = 0; PvP ×0,3 |
| Đoạt Bảo "gấp 20 lần cày" | Đọc nhầm cột ×3; tách cột – thực tế 1,3–1,5 lần |
| Rương Đồng cần Cấm Chế chưa mở | Phá chậm 8 giây thay vì khóa |
| Thực thể boss triệu hồi chưa khai báo | `boss_object.csv` + LT30 |
| Mã EQ_T*_PHAM* không có trong item | `dev_spec` EQ_ID: mã sinh động, cố ý không có trong item.csv |
| PvP khắc ±15% quá tuyệt đối | ±10%; mô phỏng 1D vẫn còn 42/60 kèo ≥ 90% – cần PvP thật |
| Nhập Môn Hỏa yếu | Mọi mức cường hóa vũ khí −8% phí + luyện đan cấp 1–2 +5% |
| Quyền lợi Hóa Thần sót Đoạt Bảo, KC_007 sai chữ | Sửa |
| Vấn Đáp trùng giờ bí cảnh | Trả lời được trong bí cảnh/Đoạt Bảo |

Mỗi lỗi AI tìm ra thành 1 luật kiểm: LT29 (đối tượng nhiệm vụ), LT30 (thực thể boss), LT31 (gift code), LT32 (tinh luyện, quy đổi Chiêu Văn); KC_064–068.
"""


if __name__ == "__main__":
    for n, f, fn in ((44, "44_cam_nang_nguoi_choi.md", doc44), (45, "45_su_kien_deco_random_han.md", doc45), (46, "46_agent_skill.md", doc46), (47, "47_he_thong_v10.md", doc47), (48, "48_so_lieu_choi_thu.md", doc48), (49, "49_trang_bi_cuoi_game_kinh_te.md", doc49)):
        open(G + f, "w", encoding="utf-8").write(fn())
    print("docs 44–49 xong")
