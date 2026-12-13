# v10.1: sửa lỗi kiểm chéo (Gemini 10/12) + trang bị cuối game (Tinh Luyện, dòng phụ), chống lạm phát, gift code.
# run_data(): sau v10_systems.run_tables (mọi bảng đã có). run_cards(): sau v10_tontai, trước v9_tontai.
import csv, os, glob
from v8_common import L, W, D, R_LV, R_TEN

# ---------- hằng số thiết kế (nguồn sự thật = CSV sinh ra ở đây) ----------
TL_CAP = [  # file 04 §5 (thiết kế cũ, NSO) – v10.1 đưa vào GĐ1 từ Hóa Thần + thêm phí linh thạch theo giờ thu nhập (hố tiêu cuối game)
    # cấp, tỉ lệ bp, thất bại, Tinh Luyện Thạch, giờ thu nhập mỗi lần thử
    (1, 8000, "GIU", 1, 0.5), (2, 6000, "GIU", 1, 0.75), (3, 4000, "GIU", 2, 1.0), (4, 2500, "TUT_1", 3, 1.5), (5, 1500, "TUT_1", 5, 2.0)]
TL_RULE = [("mo_tu_realm", "REALM_05", "Mở ở Hóa Thần trong GĐ1 (file 04 §5 ghi 'bản sau' – v10.1 bật sớm làm hố tiêu)"),
           ("tang_moi_cap_bp", 1000, "Mỗi cấp tinh luyện +10% giá trị dòng phụ (cấp 5: +50%)"),
           ("dong_tham_chieu", 30, "Mô phỏng: 10 ô × 3 dòng (phẩm Bảo trung bình)"),
           ("pvp_he_so_bp", 10000, "Dòng phụ đã có trần PvP riêng (dong_phu_luat.tran_tong_pvp_bp); tinh luyện không giảm thêm"),
           ("phi", "LT = giờ thu nhập cảnh giới hiện tại × gio_thu_nhap_moi_lan", "Phí theo thu nhập nên luôn có ý nghĩa ở mọi cảnh giới")]
DONG_PHU = [  # file 04 §2.4 – trước chỉ có trong markdown, v10.1 đưa vào CSV (nguồn sự thật)
    ("ATK_PCT", "Công %", "VK;HU;NH;DC", 300, 800, "PCT_BP", 0), ("HP_PCT", "HP %", "MU;AO;QU;DA", 300, 800, "PCT_BP", 0),
    ("DEF_PCT", "Thủ %", "MU;AO;QU;GI", 300, 800, "PCT_BP", 0), ("CRIT", "Bạo kích", "VK;DC;NH;HU", 150, 400, "PCT_BP", 0),
    ("CRIT_DMG", "Bạo thương", "VK;DC", 500, 1500, "PCT_BP", 0), ("CRIT_RES", "Kháng bạo", "AO;QU;MU", 150, 400, "PCT_BP", 0),
    ("PEN", "Xuyên thủ", "VK;NH", 150, 500, "PCT_BP", 0), ("LIFESTEAL", "Hút huyết", "VK", 50, 150, "PCT_BP", 0),
    ("ELEM_ATK", "Ngũ hành công", "VK;NH;DC;NB", 15, 120, "DIEM", 0), ("ELEM_RES", "Kháng một hệ", "NB;DA;AO", 20, 160, "DIEM", 0),
    ("DMG_UP", "Tăng sát thương", "DC;NH", 100, 400, "PCT_BP", 0), ("DMG_RED", "Giảm sát thương nhận", "AO;DA", 100, 400, "PCT_BP", 0),
    ("MOVE", "Tốc chạy", "GI", 300, 800, "PCT_BP", 0), ("CDR", "Giảm hồi chiêu", "NB;DC", 100, 400, "PCT_BP", 0),
    ("HEAL_UP", "Hiệu quả hồi máu", "NB;HU", 300, 800, "PCT_BP", 0), ("TU_VI", "Tu vi nhận khi treo", "DA;NB", 200, 500, "PCT_BP", 1),
    ("DROP", "Tỉ lệ rơi đồ", "GI;NH", 200, 500, "PCT_BP", 1)]
DP_RULE = [("so_dong_theo_pham", "PHAM:0;PHAP:1;LINH:2;BAO:3;TIEN:4", "File 04 §2.4; Tiên thêm 1 dòng đặc biệt"),
           ("gia_tri", "max × ngẫu nhiên 40–100%", "Bậc 2–6 nội suy tuyến tính bậc 1 → bậc 7"),
           ("tay_vat_pham", "ITM_TAYLUYEN", "Tẩy Luyện Phù rút lại loại + giá trị 1 dòng; ITM_KHOA_DONG khóa giữ dòng khác"),
           ("gia_tay_gio", 0.5, "v10.1: Tẩy Luyện Phù ở Luyện Khí Sư giá = 0,5 giờ thu nhập cảnh giới × 1,12^(số phù đã mua trong tuần), tối thiểu 5.000 LT"),
           ("tang_moi_luot", 1.12, "Giá tăng 12% mỗi phù trong tuần; reset 0:00 thứ Hai"),
           ("giu_cu_moi", 1, "v10.1: sau mỗi lần tẩy được chọn giữ dòng cũ hay mới"),
           ("tran_tong_pvp_bp", 1500, "Tổng Công%/HP%/Thủ%/Tăng ST/Giảm ST từ dòng phụ tính trong PvP tối đa +15% mỗi loại")]
GC_LOAI = [  # loại, tên, lượt/tài khoản, hạn ngày, trần giá trị (giờ thu nhập), quà mẫu, khi nào phát
    ("GC_TANTHU", "Quà tân thủ", 1, 30, 2, "PIL_HP_1:20;PIL_HOMACH:1;ITM_TRUYENTONG:3", "Đăng ký tài khoản / cẩm nang; nhập trong 30 ngày đầu của nhân vật"),
    ("GC_SUKIEN", "Code sự kiện", 1, 7, 2, "PIL_HOTAM:1;STN_CH_03:2", "Mỗi sự kiện mùa 1 code (file 45), đăng ở cẩm nang + kênh cộng đồng"),
    ("GC_CONGDONG", "Code cộng đồng", 1, 7, 2, "STN_TINHLUYEN:2;PIL_HP_2:20", "Mốc kênh cộng đồng (1k, 5k, 10k thành viên), livestream ra mắt"),
    ("GC_BOITHUONG", "Code bồi thường", 1, 3, 4, "PIL_HOMACH:1;STN_CH_04:2", "Bảo trì quá giờ hẹn: 1 giờ thu nhập mỗi giờ trễ, tối đa 4 giờ"),
    ("GC_TEST", "Code tri ân thử nghiệm", 1, 30, 3, "COS_TEST_HUYHIEU:1;PIL_HOTAM:1", "Người chơi đợt test Tết Dương / nội bộ Tết Âm – kèm danh hiệu không chỉ số")]
GC_RULE = [("tran_thang_gio", 6, "Tổng quà gift code mỗi tài khoản mỗi tháng ≤ 6 giờ thu nhập (≈ 1,5% thu nhập tháng người chơi chuẩn)"),
           ("khoa", "KHI_NHAN", "Mọi quà gift code là đồ khóa – không bán chợ, không giao dịch"),
           ("cam", "LINH_NGOC>50;TRANG_BI;CHIEU_VAN;THOI_TRANG_CHI_SO;DO_NAP_DOC_QUYEN", "Không phát: Linh Ngọc quá 50, trang bị, Chiêu Văn, thời trang có chỉ số, món chỉ bán nạp"),
           ("dinh_dang", "10 ký tự A–Z 2–9 (bỏ 0 O 1 I), không phân biệt hoa thường", "Dễ gõ trên điện thoại"),
           ("rang_buoc", "server_id;tai_khoan", "1 lượt mỗi tài khoản mỗi server; code tạo theo server"),
           ("chong_do", "5 lần sai / 10 phút → khóa nhập 30 phút", "Chống dò mã"),
           ("nhan_qua", "HOP_THU", "Quà vào hộp thư, hạn nhận 7 ngày"),
           ("nhap_o", "Phúc lợi → Gift code; trang cẩm nang (đăng nhập)", "2 chỗ nhập, cùng 1 API")]
# bp quy về % sát thương cả vòng: chiêu chiếm ~25% sát thương; hiệu ứng phụ (vùng, thời gian, khống chế) tính nửa
CV_QUY_DOI = {"CV_RONG": 1250, "CV_HOI": 2800, "CV_KEODAI": 1000, "CV_TIA": 2000, "CV_CHAM": 1000, "CV_THIEU": 5000, "CV_HUT": 5000,
              "CV_PHA": 2500, "CV_TIET": 800, "CV_KHIEN": 5000, "CV_CHIMANG": 5000, "CV_NO": 1000}


def _replace_all(old, new, files=None):
    n = 0
    for p in files or glob.glob(D + "/*.csv"):
        s = open(p, encoding="utf-8").read()
        if old in s:
            open(p, "w", encoding="utf-8").write(s.replace(old, new)); n += 1
    return n


def _upsert(fname, rows, key):
    cur = L(fname); F = list(cur[0].keys()) if cur else list(rows[0].keys())
    for r in rows:
        for k in r:
            if k not in F:
                F.append(k)
    have = {tuple(c[k] for k in key) for c in cur}
    cur += [dict({f: "" for f in F}, **r) for r in rows if tuple(str(r[k]) for k in key) not in have]
    W(fname, cur, F)


def tl_expected():
    """Kỳ vọng giờ thu nhập để lên từng cấp (Markov: cấp 4–5 trượt tụt 1)."""
    E = []
    for c, p, f, n, h in TL_CAP:
        pr = p / 10000
        prev = E[-1] if E else 0.0
        E.append((h + (1 - pr) * prev) / pr if f == "TUT_1" else h / pr)
    return E


def run_data():
    # P0-3: mã hoạt động cũ trong nhiệm vụ chính tuyến + thẻ NPC
    _replace_all("ACT_NGUHANH", "ACT_PHOBAN_NH")
    # LT29 (mới) bắt thêm: QST_MAIN_301 trỏ DGN_KHAOHACH chưa khai báo → hoạt động riêng
    _upsert("activity.csv", [dict(act_id="ACT_KHAOHACH", level_mo=19, khung_gio="Theo nhiệm vụ", hinh_thuc="Một mình (cảnh riêng)", luot="1 lần (thua làm lại không giới hạn)",
                                  thuong="Mở chức Chân Truyền + chọn hướng Chân Truyền", npc="", _ten="Khảo hạch Chân Truyền")], ["act_id"])
    _replace_all("DGN_KHAOHACH", "ACT_KHAOHACH")
    # P0-4: nhiệm vụ Tẩy Đan (độ lại phẩm Kết Đan ở Nguyên Anh)
    _upsert("quest.csv", [dict(quest_id="QST_TAYDAN", chuoi="NHANH", thu_tu=0, level_yc=R_LV[4], quest_truoc="", npc_nhan="NPCR_TRUYENCONG", npc_tra="NPCR_TRUYENCONG",
                               tu_dong_nhan_tiep=0, _ten="Tẩy Đan", _mo_ta="Độ lại phẩm Kết Đan một lần: đan cũ tan, vào tâm cảnh độ đợt 4–6 của kiếp Kết Đan")], ["quest_id"])
    _upsert("quest_objective.csv", [dict(quest_id="QST_TAYDAN", stt=1, loai="DELIVER_ITEM", doi_tuong="PIL_HOMACH:1", so_luong=1, map_id="SECT_HOME", x=22, y=26, ti_le_roi_bp="", _mo_ta="Nộp 1 Hộ Mạch Đan"),
                                    dict(quest_id="QST_TAYDAN", stt=2, loai="BREAKTHROUGH", doi_tuong="REALM_03", so_luong=1, map_id="", x="", y="", ti_le_roi_bp="", _mo_ta="Độ lại 3 đợt sét cuối của kiếp Kết Đan trong tâm cảnh – lấy phẩm cao hơn trong 2 lần (KET_DAN_PHAM)")], ["quest_id", "stt"])
    _upsert("quest_reward.csv", [dict(quest_id="QST_TAYDAN", loai="ITEM", ma="PIL_HOTAM", so_luong=1, tham_so="Phẩm Kết Đan lấy bản cao hơn (KET_DAN_PHAM)")], ["quest_id", "loai", "ma"])
    # P0-5: Chiêu Văn – CV_NO chỉ PvE; thêm cột quy đổi sức mạnh để trần +10% đo được
    cv = L("chieu_van.csv"); F = list(cv[0].keys())
    if "diem_suc_manh_bp" not in F:
        F += ["he_so_quy_doi_bp", "diem_suc_manh_bp"]
    for r in cv:
        if r["cv_id"] == "CV_NO":
            r["pvp_he_so_bp"] = 0
        hs = CV_QUY_DOI.get(r["cv_id"], 2500)
        r["he_so_quy_doi_bp"] = hs; r["diem_suc_manh_bp"] = int(int(r["gia_tri_cap5_bp"]) * hs / 10000)
    W("chieu_van.csv", cv, F)
    kh = L("chieu_khieu.csv")
    for r in kh:
        r["mo_ta"] = r["mo_ta"].split(" (trần")[0] + " (trần tính trên tổng diem_suc_manh_bp của mọi Chiêu Văn đang khắc; vượt thì server co đều)"
    W("chieu_khieu.csv", kh)
    # P1: Đoạt Bảo mở lv 37 nhưng Cấm Chế lv 46 → Rương Đồng phá chậm thay vì khóa
    dr = L("doat_bao_rule.csv")
    for r in dr:
        if r["khoa"] == "ruong_2_so":
            r["ghi_chu"] = "Rương Đồng: chưa có Cấm Chế thì phá 8 giây (bị đánh là ngắt); Cấm Chế cấp 1 hoặc Nhập Môn Hậu Thổ thì 2 giây"
    if not any(r["khoa"] == "ruong_2_pha_giay" for r in dr):
        dr += [dict(khoa="ruong_2_pha_giay", gia_tri=8, ghi_chu="Giây phá Rương Đồng khi chưa có Cấm Chế (v10.1)"),
               dict(khoa="ruong_2_pha_giay_cam_che", gia_tri=2, ghi_chu="Giây phá khi có Cấm Chế cấp 1 / Nhập Môn Hậu Thổ")]
    W("doat_bao_rule.csv", dr)
    # P2: quyền lợi Hóa Thần sót Đoạt Bảo
    rq = L("realm_quyen_loi.csv")
    for r in rq:
        if r.get("realm_id", r.get(list(r.keys())[0])) == "REALM_05" and "Đoạt Bảo" not in r["mo_hoat_dong"]:
            r["mo_hoat_dong"] = r["mo_hoat_dong"] + ", Huyết Hoang Đoạt Bảo (13:00, 22:15)"
    W("realm_quyen_loi.csv", rq)
    # P2: Nhập Môn Xích Viêm yếu → mọi mức cường hóa vũ khí + luyện đan cấp thấp
    sp = L("sect_profile.csv")
    for r in sp:
        if r["sect_id"] == "SECT_HOA":
            r["nhap_mon"] = "Hỏa Luyện Sơ Pháp: cường hóa vũ khí mọi mức giảm 8% phí linh thạch; luyện đan cấp 1–2 +5% thành công"
    W("sect_profile.csv", sp)
    # P2: thực thể boss triệu hồi chưa khai báo → boss_object.csv
    W("boss_object.csv", [
        dict(obj_id="BOSS_003_ANH", loai="PHAN_THAN", boss_id="BOSS_003", hp_pct_boss_bp=1000, cong_pct_boss_bp=3000, ai_profile="AI_TRIEUHOI_DUNG", chet_khi_boss_chet=1, _ten="Ảo ảnh Hỏa Hồ", _mo_ta="Phân thân 10% máu boss, đánh 30% công boss"),
        dict(obj_id="OBJ_LONGVU", loai="VAT_THE", boss_id="BOSS_004", hp_pct_boss_bp=200, cong_pct_boss_bp=0, ai_profile="", chet_khi_boss_chet=1, _ten="Lông vũ sấm", _mo_ta="Vật thể đứng yên; phá đủ 4 kéo boss xuống sớm"),
        dict(obj_id="MOB_THIENBINH", loai="LINH_THU", boss_id="BOSS_006", hp_pct_boss_bp=300, cong_pct_boss_bp=2000, ai_profile="AI_CAN_BD", chet_khi_boss_chet=1, _ten="Thiên binh", _mo_ta="Lính triệu hồi theo đợt 6 con"),
        dict(obj_id="OBJ_TINHTHE", loai="VAT_THE", boss_id="BOSS_009", hp_pct_boss_bp=300, cong_pct_boss_bp=0, ai_profile="", chet_khi_boss_chet=1, _ten="Tinh thể hồi máu", _mo_ta="Mỗi cái hồi boss 1% máu/giây tới khi bị phá")])
    # ---- trang bị cuối game, dòng phụ, gift code ----
    W("tinh_luyen.csv", [dict(cap=c, ti_le_bp=p, that_bai=f, stn_tinhluyen=n, gio_thu_nhap_moi_lan=h, tang_gia_tri_bp=c * 1000, ky_vong_gio=round(e, 2))
                         for (c, p, f, n, h), e in zip(TL_CAP, tl_expected())])
    W("tinh_luyen_luat.csv", [dict(khoa=a, gia_tri=b, ghi_chu=c) for a, b, c in TL_RULE])
    W("dong_phu.csv", [dict(dong_id=a, ten=b, o_ra=c, max_bac1=d, max_bac7=e, don_vi=f, chi_pve=g) for a, b, c, d, e, f, g in DONG_PHU])
    W("dong_phu_luat.csv", [dict(khoa=a, gia_tri=b, ghi_chu=c) for a, b, c in DP_RULE])
    W("gift_code_loai.csv", [dict(loai=a, ten=b, luot_moi_tk=c, han_ngay=d, tran_gio_thu_nhap=e, qua_mau=f, khi_nao=g) for a, b, c, d, e, f, g in GC_LOAI])
    W("gift_code_luat.csv", [dict(khoa=a, gia_tri=b, ghi_chu=c) for a, b, c in GC_RULE])
    # vật phẩm mới
    items = L("item.csv"); F = list(items[0].keys()); have = {r["item_id"] for r in items}
    def add(**k):
        if k["item_id"] not in have:
            r = {f: "" for f in F}; r.update(k); items.append(r); have.add(k["item_id"])
    add(item_id="COS_TEST_HUYHIEU", ten="Danh hiệu Người Mở Đường", loai="PHO_DIEN", pham=5, stack_max=1, khoa="KHI_NHAN", ban_npc=0, vut_duoc=0, kieu_han="VINH_VIEN", icon="ICO_COS_TEST_HUYHIEU")
    W("item.csv", items, F)
    pools = L("drop_pool.csv"); PF = list(pools[0].keys())
    for row in (dict(pool_id="POOL_CHEST_BOSS_VANG", item_id="STN_TINHLUYEN", ti_le_bp=6000, sl_min=1, sl_max=3, dieu_kien="BOSS=BOSS_007", ghi_chu="v10.1: Tinh Luyện Thạch cho boss Anh Biến+"),):
        if not any(p["pool_id"] == row["pool_id"] and p["item_id"] == row["item_id"] for p in pools):
            pools.append(row)
    W("drop_pool.csv", pools, PF)
    _upsert("item_source.csv", [dict(item_id="STN_TINHLUYEN", loai_nguon="DROP", ma_nguon="POOL_CHEST_BOSS_VANG", chi_tiet="Rương Vàng boss Anh Biến+ 60%"),
                                dict(item_id="COS_TEST_HUYHIEU", loai_nguon="SYSTEM", ma_nguon="GC_TEST", chi_tiet="Code tri ân thử nghiệm")], ["item_id", "loai_nguon", "ma_nguon"])
    _upsert("item_use.csv", [                             dict(item_id="COS_TEST_HUYHIEU", loai_dung="EQUIP", ma_dich="THOI_TRANG", chi_tiet="Danh hiệu trên đầu, không chỉ số")], ["item_id", "loai_dung", "ma_dich"])
    shop = L("shop.csv"); SF = list(shop[0].keys())
    if not any(r["item_id"] == "ITM_KHOA_DONG" and r["tien_te"] == "CUR_LT" for r in shop):
        base = next(r for r in shop if r["item_id"] == "ITM_KHOA_DONG")
        shop.append(dict(base, gia=20000, tien_te="CUR_LT"))
    W("shop.csv", shop, SF)
    _upsert("item_source.csv", [dict(item_id="ITM_KHOA_DONG", loai_nguon="SHOP", ma_nguon="SHOP_LUYENKHI", chi_tiet="20.000 LT (v10.1, giá tăng như Tẩy Luyện Phù)")], ["item_id", "loai_nguon", "ma_nguon", "chi_tiet"])
    # dev_spec: quy ước mã trang bị sinh động + hệ mới
    _upsert("dev_spec.csv", [
        dict(dev_id="EQ_ID", ten="Mã trang bị sinh động", module="Game.Shared.Items", bang="equip_base.csv", may_trang_thai="Không", goi_tin="",
             server_quyet="Mã EQ_T{bậc 0–7}_PHAM{1–5} = trang bị bậc × phẩm, sinh từ equip_base (chỉ số) × phẩm; không có dòng trong item.csv; ô (VK/AO…) chọn khi rơi/chế",
             client_chi="Icon theo ô + viền phẩm", cam="Không thêm EQ_* vào item.csv", test_chap_nhan="Cho: recipe ra EQ_T3_PHAM2; Khi: chế; Thì: nhận 1 trang bị bậc 3 phẩm 2, ô ngẫu nhiên trong ô của công thức, chỉ số = equip_base × hệ số phẩm",
             log="EQ_CREATE", file_gdd="04, 49"),
        dict(dev_id="TINH_LUYEN", ten="Tinh luyện dòng phụ", module="Game.Server.Items", bang="tinh_luyen.csv; tinh_luyen_luat.csv", may_trang_thai="Không", goi_tin="TL_REQ/TL_RES",
             server_quyet="Quay tỉ lệ theo cấp; trừ Tinh Luyện Thạch + LT = giờ thu nhập cảnh giới × gio_thu_nhap_moi_lan; cấp 4–5 trượt tụt 1",
             client_chi="Thanh cấp 0–5 cạnh dòng, hiện giá trị sau tinh luyện", cam="Không bán bảo hiểm chống tụt bằng Linh Ngọc", test_chap_nhan="Cho: dòng Công% cấp 3, thu nhập 70.000/giờ; Khi: thử lên 4 và trượt; Thì: dòng về cấp 2, mất 3 Tinh Luyện Thạch + 105.000 LT",
             log="TL_UP", file_gdd="04 §5, 49"),
        dict(dev_id="TAY_DONG_PHU", ten="Tẩy luyện dòng phụ", module="Game.Server.Items", bang="dong_phu.csv; dong_phu_luat.csv", may_trang_thai="Không", goi_tin="DP_REQ/DP_RES",
             server_quyet="Rút loại dòng theo ô (dong_phu.o_ra), giá trị max × 40–100%; giá Tẩy Luyện Phù ×1,12 mỗi phù trong tuần; Khóa Dòng giữ dòng khác", client_chi="So sánh cũ/mới, chọn giữ",
             cam="Không trùng loại dòng trên một món", test_chap_nhan="Cho: đã mua 3 phù tuần này, thu nhập 70.000/giờ; Khi: mua phù thứ 4; Thì: giá = 35.000 × 1,12³ ≈ 49.172 LT",
             log="DP_ROLL", file_gdd="04 §2.4, 49"),
        dict(dev_id="GIFT_CODE", ten="Gift code", module="Game.Server.Mail", bang="gift_code_loai.csv; gift_code_luat.csv", may_trang_thai="Không", goi_tin="GC_REDEEM",
             server_quyet="Kiểm mã + server + lượt + hạn + trần tháng; quà vào hộp thư; đồ khóa", client_chi="Ô nhập 10 ký tự, báo lỗi rõ (sai / hết hạn / đã nhập / quá trần tháng)",
             cam="Không phát Linh Ngọc > 50, trang bị, Chiêu Văn, đồ nạp độc quyền", test_chap_nhan="Cho: tài khoản đã nhận 5 giờ quà tháng này; Khi: nhập code 2 giờ; Thì: từ chối 'quá trần tháng', không tốn lượt",
             log="GC_REDEEM", file_gdd="49")], ["dev_id"])
    # lịch: Vấn Đáp trả lời được khi đang trong bí cảnh
    li = L("lich_ngay.csv"); LF = list(li[0].keys())
    if "ghi_chu" not in LF:
        LF.append("ghi_chu")
    for r in li:
        if r["act_id"] == "ACT_VANDAP":
            r["ghi_chu"] = "Trả lời được khi đang trong bí cảnh/Đoạt Bảo (bảng nổi, không rời bản đồ)"
    W("lich_ngay.csv", li, LF)


def run_cards():
    import v10_tontai as V
    card = V.card
    card("TINH_LUYEN", "TRANG_BI_O", "Tinh luyện dòng phụ", "Thanh 5 nấc vàng cạnh mỗi dòng phụ trong tooltip trang bị; Lò Luyện ở Luyện Khí Sư",
         "Luyện Khí Sư ở thành, Lò Luyện trong túi từ Hóa Thần", "Tự mở khi lên Hóa Thần (v10.1 – file 04 §5 trước để 'bản sau')", "Hóa Thần trở lên; có Tinh Luyện Thạch + linh thạch",
         "Chọn dòng → Tinh luyện; cấp 1–3 trượt giữ nguyên, cấp 4–5 trượt tụt 1", "Mỗi cấp +10% giá trị dòng (cấp 5: +50%); phí LT theo giờ thu nhập cảnh giới hiện tại",
         "Mục tiêu dài sau cường hóa, hút linh thạch cuối game mà không cần vẽ thêm", "Vĩnh viễn trên món; tẩy dòng thì cấp về 0",
         ["STN_TINHLUYEN", "REALM_05", "EQ_ID"], "Lên Hóa Thần: hướng dẫn 1 bước tinh luyện dòng đầu tiên",
         "Đưa 30 dòng lên cấp 3 mất vài ngày, lên cấp 5 cần hàng trăm ngày – luôn còn việc để làm tới hết giai đoạn 1", "MOT_MINH", "UI_PANEL", "TINH_LUYEN", R_LV[5], "TRANG_BI")
    card("TAY_DONG_PHU", "TRANG_BI_O", "Tẩy luyện dòng phụ", "Bảng so sánh dòng cũ/mới, màu theo % giá trị tối đa",
         "Luyện Khí Sư; Tẩy Luyện Phù, Khóa Dòng Phù ở SHOP_LUYENKHI", "Mua Tẩy Luyện Phù bằng linh thạch (giá tăng 12% mỗi phù trong tuần)", "Trang bị có dòng phụ (phẩm Pháp trở lên)",
         "Tẩy 1 dòng, chọn giữ cũ/mới; khóa dòng khác bằng Khóa Dòng Phù", "Rút lại loại + giá trị 1 dòng (max × 40–100%)",
         "Hố tiêu linh thạch không đáy nhưng lợi ích giảm dần – giữ giá chợ ổn định", "Giá phù reset 0:00 thứ Hai",
         ["ITM_TAYLUYEN", "ITM_KHOA_DONG", "TINH_LUYEN"], "Món phẩm Linh đầu tiên: Luyện Khí Sư có dấu !",
         "Từ Kết Đan tới hết giai đoạn 1 luôn có dòng để săn", "MOT_MINH", "UI_PANEL", "TAY_DONG_PHU", R_LV[3], "TRANG_BI")
    for a, b, c, d, e, f, g in GC_LOAI:
        card(a, "HOAT_DONG", b, "Ô nhập 10 ký tự ở Phúc lợi → Gift code; quà vào hộp thư", g, "Nhập mã đúng trước hạn", f"{c} lượt/tài khoản/server; hạn {d} ngày",
             "Gõ mã → Nhận → mở hộp thư", f"Quà khóa trị giá ≤ {e} giờ thu nhập ({f.replace(';', ', ')})",
             "Kéo người chơi về kênh chính thức và bù đắp đúng lúc mà không phá kinh tế", "Hết hạn thì mã vô hiệu",
             ["GIFT_CODE", "GC_RULE"], "Trang cẩm nang và kênh cộng đồng đăng mã", "Mỗi tháng tổng quà ≤ 6 giờ thu nhập – nhận đều không làm lệch tiến độ",
             "SERVER", "UI_PANEL", "GIFT_CODE", 0, "SU_KIEN")
    card("GC_RULE", "HOAT_DONG", "Luật gift code", "Không có hình – luật server", "Server", "–", "–", "Server kiểm mỗi lần nhập",
         "Trần 6 giờ thu nhập/tháng, đồ khóa, cấm Linh Ngọc > 50 / trang bị / Chiêu Văn / đồ nạp", "Giữ gift code là quà nhỏ – không thành nguồn lạm phát",
         "Áp dụng mọi mã", ["GIFT_CODE"], "–", "Bảo vệ giá chợ suốt vòng đời server", "SERVER", "UI_PANEL", "GIFT_CODE", 0, "SU_KIEN")
    card("COS_TEST_HUYHIEU", "DANH_HIEU", "Danh hiệu Người Mở Đường", "Chữ vàng nhạt trên đầu, khung mây", "Hộp thư", "Code tri ân thử nghiệm (GC_TEST)", "Đã chơi đợt test",
         "Bật ở màn Danh hiệu", "Không chỉ số", "Cảm ơn người chơi test – thứ tiền không mua được", "Vĩnh viễn", ["GC_TEST"], "Mở hộp thư sau khi nhập code",
         "Dấu ấn người chơi đầu tiên suốt đời server", "SERVER", "NAMEPLATE", "COSMETIC", 0, "PHO_DIEN")
    card("ACT_KHAOHACH", "HOAT_DONG", "Khảo hạch Chân Truyền", "Đấu trường nhỏ trong Diễn Võ Trường, phân thân trưởng lão mờ xanh (sprite trưởng lão + shader bóng)",
         "Diễn Võ Trường của tông (cảnh riêng)", "Nhận nhiệm vụ QST_MAIN_301 ở chưởng môn", "Kết Đan (level 19), xong QST_MAIN_204",
         "Đánh thắng phân thân trưởng lão một mình trong 90 giây; thua làm lại ngay", "Mở chức Chân Truyền và tầng 3 tông môn; chọn hướng Chân Truyền",
         "Cổng kiểm tra kỹ năng đầu tiên của tông – dạy người chơi dùng combo trước Thiên Kiếp Nguyên Anh", "Làm 1 lần",
         ["QST_MAIN_301", "SECT_ZONE"], "Kết Đan 1: chưởng môn gọi lên Diễn Võ Trường", "Chức Chân Truyền giữ suốt game, mở khu tầng 3",
         "MOT_MINH", "BOSS", "QUEST", 19, "CHIEN_DAU")
    card("QST_TAYDAN", "NHIEM_VU", "Tẩy Đan", "Hội thoại với Truyền Công Trưởng Lão, ô nhiệm vụ nhánh màu tím", "Truyền Công Đường của tông", "Nhận ở Truyền Công Trưởng Lão",
         f"Từ Nguyên Anh (level {R_LV[4]}), 1 lần duy nhất", "Nộp 1 Hộ Mạch Đan, vào tâm cảnh độ lại 3 đợt sét cuối kiếp Kết Đan",
         "Phẩm Kết Đan lấy bản cao hơn trong 2 lần; thưởng 1 Hộ Tâm Đan", "Cho người lỡ phẩm thấp một lần sửa sai – bớt áp lực ở kiếp đầu tiên có phẩm",
         "Làm 1 lần rồi đóng", ["KET_DAN_PHAM", "PIL_HOMACH", "NPCR_TRUYENCONG"], "Lên Nguyên Anh: Truyền Công Trưởng Lão có dấu !",
         "Phẩm cao hơn giữ +HP vĩnh viễn tới cuối game", "MOT_MINH", "UI_PANEL", "KET_DAN_PHAM", R_LV[4], "DOT_PHA")
    for r in L("boss_object.csv"):
        card(r["obj_id"], "QUAI", r["_ten"], r["_mo_ta"], f"Trận {r['boss_id']}", "Boss triệu hồi theo boss_phase", "Đang đánh boss", "Đánh/phá",
             f"{int(r['hp_pct_boss_bp']) / 100:g}% máu boss; công {int(r['cong_pct_boss_bp']) / 100:g}% boss", "Thêm việc phụ trong trận boss để đội phân vai",
             "Chết khi boss chết", [r["boss_id"]], f"Lần đầu đánh {r['boss_id']}", "Học được ưu tiên mục tiêu trong trận đội", "DOI", "BOSS", "BOSS", 30, "CHIEN_DAU")
    V.W("ton_tai.csv", V.T, V.F)
