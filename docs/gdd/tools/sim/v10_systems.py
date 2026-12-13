# v10: dữ liệu hệ mới. run_items() chạy ngay sau dựng vật phẩm (trước ton_tai); run_tables() chạy sau ton_tai_v8.
# Thuê 3/7/30/90 ngày/vĩnh viễn, chỉ số ngẫu nhiên đồ sự kiện, trang trí map theo mùa, lịch khung giờ, Huyết Hoang Đoạt Bảo,
# Chiêu Văn + khiếu chiêu, xung thần thức, dự phòng trang phục, khóa server, danh sách agent skill, trang cẩm nang.
import json, collections
from v8_common import L, W, D, SECTS, SECT_TEN
from items_v7 import item_row

# ---------------- hạn dùng ----------------
HAN = [("HAN_3D", 3, 1000, "Quà mốc ngày của sự kiện (ngày 1, 3, 5, 7, 10) – không bán"),
       ("HAN_7D", 7, 2000, "Shop sự kiện, Trân Bảo"),
       ("HAN_30D", 30, 4500, "Shop sự kiện, Trân Bảo"),
       ("HAN_90D", 90, 7000, "Trân Bảo; shop sự kiện chỉ mở ở 3 ngày cuối"),
       ("HAN_VV", 0, 10000, "Shop sự kiện (đủ xu cả mùa), Trân Bảo, tích đủ 120 ngày")]
TICH_NGAY_VV = 120
EVENT_XU = dict(co_ban=40, moi_gio=20, tran=200, moc_3d=[1, 3, 5, 7, 10])   # xu sự kiện mỗi ngày = min(trần, cơ bản + mỗi giờ chơi × giờ); quà 3 ngày ở các ngày mốc
# ---------------- chỉ số ngẫu nhiên ----------------
ROLL_TIER = [("THUONG", "Thường", 6000, 2000, 4000), ("TOT", "Tốt", 2800, 4000, 6500), ("HIEM", "Hiếm", 1000, 6500, 9000), ("CUC", "Cực phẩm", 200, 9000, 10000)]
ROLL_MAX = {"MAT_NA": {"ATK": 150, "HP": 150, "TU_VI": 300, "ROI_DO": 200}, "VU_KHI": {"ATK": 150, "HP": 100, "TU_VI": 200, "ROI_DO": 150}}
ROLL_W = {"MAT_NA": {"ATK": 25, "HP": 25, "TU_VI": 30, "ROI_DO": 20}, "VU_KHI": {"ATK": 40, "HP": 20, "TU_VI": 20, "ROI_DO": 20}}
TAY = {"MAT_NA": (60, 120), "VU_KHI": (80, 160)}       # xu sự kiện: tẩy giá trị (giữ dòng), đổi dòng
# ---------------- trang trí theo mùa ----------------
CHO = [("DEN", "Đèn treo / đèn lồng", 3), ("CAY", "Cây / chậu cảnh", 4), ("CONG", "Cổng chào", 4), ("SAP", "Sạp hàng", 3), ("CO", "Cờ / phướn", 2), ("NEN", "Thảm nền / tuyết phủ", 3)]
THEMES = [("DECO_TET", "PACK_TET", "Tết", "Mai vàng, đào, câu đối đỏ, đèn lồng đỏ, bánh chưng bày sạp", "Cánh hoa mai bay", "BGM_TET", "#FFD54A"),
          ("DECO_GIOTO", "PACK_GIOTO", "Giỗ Tổ", "Trống đồng, cờ ngũ sắc, cổng tre", "Khói hương mỏng", "BGM_GIOTO", "#C9A227"),
          ("DECO_HE", "PACK_HE", "Hè", "Thuyền, lưới, dừa, đèn cá", "Bọt sóng, đom đóm tối", "BGM_HE", "#5BC0EB"),
          ("DECO_TRUNGTHU", "PACK_TRUNGTHU", "Trung Thu", "Đèn ông sao, đèn kéo quân, cây đa, mâm cỗ", "Đèn trời bay lên", "BGM_TRUNGTHU", "#FF9F1C"),
          ("DECO_HALLOWEEN", "PACK_HALLOWEEN", "Bách Quỷ", "Đèn giấy đen, bí đỏ khắc mặt, mạng nhện, quỷ hỏa", "Sương tím thấp", "BGM_BACHQUY", "#7B2CBF"),
          ("DECO_NOEL", "PACK_NOEL", "Tuyết Linh", "Cây tùng phủ tuyết, chuông, người tuyết", "Tuyết rơi", "BGM_TUYETLINH", "#E6FBFF")]
DECO_MAPS = [("MAP_001", 1.0), ("MAP_002", 1.5), ("MAP_008", 1.5), ("MAP_009", 1.5), ("MAP_908", 1.0)] + [(f"MAP_00{i}", 0.5) for i in range(3, 8)]
# ---------------- lịch ngày ----------------
LICH = [("MOI_NGAY", "08:00", 60, "ACT_LINHHUYET", "PHONG", 1500), ("MOI_NGAY", "11:30", 20, "ACT_BOSS_TG", "SERVER", 3500),
        ("MOI_NGAY", "12:00", 60, "ACT_LINHHUYET", "PHONG", 2000), ("MOI_NGAY", "12:30", 10, "ACT_VANDAP", "SERVER", 2500),
        ("MOI_NGAY", "13:00", 20, "ACT_DOATBAO", "PHONG", 1500), ("MOI_NGAY", "18:00", 60, "ACT_LINHHUYET", "PHONG", 2000),
        ("MOI_NGAY", "19:30", 20, "ACT_BOSS_TG", "SERVER", 4500), ("MOI_NGAY", "20:00", 30, "ACT_LUANKIEM", "SERVER", 2000),
        ("T2", "21:00", 30, "ACT_GT_PHOBAN", "GIA_TOC", 3000), ("T3", "21:00", 30, "ACT_TONGCHIEN", "SERVER", 4000),
        ("T4", "21:00", 25, "ACT_THUHO", "TONG", 3500), ("T5", "21:00", 30, "ACT_TONGCHIEN", "SERVER", 4000),
        ("T6", "21:00", 30, "ACT_GT_DAUGIA", "GIA_TOC", 2500), ("T7", "21:00", 40, "ACT_GT_CHIEN", "GIA_TOC", 3500),
        ("CN", "21:00", 30, "ACT_THIENKHIEN", "SERVER", 4000), ("MOI_NGAY", "22:00", 60, "ACT_LINHHUYET", "PHONG", 1500),
        ("MOI_NGAY", "22:15", 20, "ACT_DOATBAO", "PHONG", 2000)]
# ---------------- Huyết Hoang Đoạt Bảo ----------------
DB_RULE = [("so_nguoi_phong", 40, "Người mỗi phòng; đủ người thì mở phòng mới"), ("thoi_luong_phut", 20, "Thời lượng"),
           ("tran_rut_1_phut", 8, "Trận rút lui thứ nhất mở (đứng 5 giây để rút)"), ("tran_rut_2_phut", 14, ""), ("tran_rut_3_phut", 18, ""),
           ("di_hai_ti_le_bp", 5000, "Ngã xuống: Di Hài giữ 50% đồ NHẶT TRONG TRẬN; trang bị đang mặc không mất"),
           ("ruong_1_so", 24, "Rương Gỗ mỗi phòng"), ("ruong_2_so", 8, "Rương Đồng Cấm Chế (cần Cấm Chế cấp 1)"), ("ruong_3_so", 2, "Rương Huyết Ngọc, có tinh anh canh"),
           ("ruong_3_cam_che_cap", 4, "Cấm Chế cấp để mở Rương Huyết Ngọc không tốn thời gian (thiếu thì mất 20 giây phá)"),
           ("tan_hon_moi_ha", 1, "Hạ 1 người được 1 Tàn hồn tu sĩ (dùng cho Phiên Đạo – Luyện Hồn)"), ("luot_ngay", 2, "Số lần vào có thưởng mỗi ngày"),
           ("sat_khi", 0, "Không cộng sát khí trong Đoạt Bảo"), ("level_mo", 37, "Hóa Thần 1"), ("map_mau", "MAP_801", "Dùng lại Huyết Hoang Chiến Vực làm bản phòng")]
DB_POOL = {"POOL_DOATBAO_1": [("STN_CH_06", 6000, 1, 2), ("ITM_TANQUYEN_TRUNG", 3000, 1, 1), ("CV_HOI", 400, 1, 1), ("CV_RONG", 400, 1, 1)],
           "POOL_DOATBAO_2": [("STN_CH_06", 8000, 2, 3), ("STN_TINHLUYEN", 4000, 1, 1), ("CV_PHA", 1200, 1, 1), ("CV_CHIMANG", 1200, 1, 1), ("CV_KEODAI", 1200, 1, 1),
                              ("CV_TIET", 1200, 1, 1)],
           "POOL_DOATBAO_3": [("STN_TINHLUYEN", 10000, 1, 2), ("CV_TIA", 2500, 1, 1), ("CV_HUT", 2500, 1, 1), ("CV_KHIEN", 2500, 1, 1), ("CV_NO", 2500, 1, 1),
                              ("CV_CHAM", 1500, 1, 1), ("CV_THIEU", 1500, 1, 1)]}
# ---------------- Chiêu Văn ----------------
CV = [  # id, tên, hiệu ứng, lv1, lv5 (bp), áp dụng hình dạng, phái cho phép, tham số VFX, PvE/PvP
    ("CV_RONG", "Chiêu Văn Khoáng", "Vùng chiêu +", 600, 2000, "TRON_QUANH;TRON_DIEM;NON;THANG", "", "kich_thuoc ×(1+giá trị)"),
    ("CV_HOI", "Chiêu Văn Tốc", "Hồi chiêu −", 300, 1000, "ALL", "", ""),
    ("CV_KEODAI", "Chiêu Văn Trường", "Thời gian trạng thái của chiêu +", 600, 2000, "ALL", "", "thời gian decal ×(1+giá trị)"),
    ("CV_TIA", "Chiêu Văn Phân Quang", "Thêm 1 tia, sát thương tia thêm = giá trị × chiêu gốc", 1000, 2000, "DON;THANG", "", "so_tia +1"),
    ("CV_CHAM", "Chiêu Văn Hàn", "Thêm Chậm 2 giây, giá trị = % chậm", 800, 2000, "ALL", "THUY;MOC;THO", "viền màu Thủy"),
    ("CV_THIEU", "Chiêu Văn Viêm", "Thêm Thiêu 3 giây, giá trị = % Công mỗi giây", 200, 600, "ALL", "HOA", "viền màu Hỏa"),
    ("CV_HUT", "Chiêu Văn Huyết", "Hút máu theo % sát thương chiêu", 100, 400, "ALL", "", ""),
    ("CV_PHA", "Chiêu Văn Phá", "Xuyên thủ +", 300, 1000, "ALL", "", ""),
    ("CV_TIET", "Chiêu Văn Tiết", "Linh lực tiêu hao −", 800, 2500, "ALL", "", ""),
    ("CV_KHIEN", "Chiêu Văn Thuẫn", "Khiên theo % HP tối đa khi dùng chiêu", 100, 400, "ALL", "", "vòng khiên mỏng 0,3 giây"),
    ("CV_CHIMANG", "Chiêu Văn Nhuệ", "Chí mạng của chiêu +", 200, 700, "ALL", "", ""),
    ("CV_NO", "Chiêu Văn Bạo", "Hạ quái: nổ r1,5 ô, sát thương = giá trị × chiêu (chỉ PvE)", 1500, 3500, "ALL", "", "nổ nhỏ màu phái"),
]
KHIEU = [(1, "SKILL_LV", 4, "Cấp chiêu 4"), (2, "SKILL_LV", 8, "Cấp chiêu 8"), (3, "DAO_CAMCHE", 5, "Cấm Chế cấp 5 (mở khiếu 3 cho mọi chiêu)")]
CV_RULE = dict(pvp_he_so_bp=3000, tran_tong_bp=1000, ghep="3 cùng loại cùng cấp + 2.000 LT × cấp → cấp + 1", cap_max=5)
# ---------------- agent skill ----------------
AGENT = [
    ("S0", "nt-nen-tang", "SKILL", "Một lần, trước mọi skill", "Đưa mô phỏng + bộ sinh vào tools/sim/, 1 lệnh run_all, CI", "Kết quả mô phỏng trùng bản đang dùng", 1),
    ("S1", "nt-the-ton-tai", "SKILL", "Thêm bất kỳ thứ gì", "12 câu + art_id + dev_id; câu 7 'Bỏ … thì'", "LT1–LT15", 1),
    ("S2", "nt-trang-phuc", "SKILL", "Thêm trang phục, mặt nạ, vũ khí, lưng, mũ", "PixelLab theo khung xương, ép palette, cắt sheet, neo, tên file, dòng dữ liệu", "Neo, palette, chuỗi dự phòng; LT16, LT21", 1),
    ("S3", "nt-tao-chieu", "SKILL", "Tạo/sửa kỹ năng, combo, Chiêu Văn", "Dòng skill/effect/combo/vfx_spec + mô phỏng 5 phái", "Bản sắc giữ hạng, PvP 40–60%, LT17–LT20, LT24", 2),
    ("S4", "nt-vfx-chieu", "SKILL", "Có dòng vfx_spec chưa làm", "Prefab Unity: decal đúng cỡ, cảnh báo, frame trúng, hit-stop, rung; quay GIF", "Vùng VFX ≤ vùng server, không đỏ cảnh báo", 2),
    ("S5", "nt-quai-boss", "SKILL", "Thêm quái, boss, NPC", "Sprite, AI, chiêu quái + cảnh báo, spawn, bảng rơi, giá trị boss", "Mô phỏng kinh tế (thuốc ≤ 15%)", 3),
    ("S6", "nt-su-kien", "SKILL", "Thêm sự kiện / gói nội dung", "content_pack, shop (hạn dùng), rơi, bộ, roll, trang trí, lịch; gọi S2, S12", "LT16, LT22, LT25–LT27, thử chơi", 3),
    ("S7", "nt-can-bang", "SKILL", "Sau mọi thay đổi số", "Chạy mô phỏng, so trước/sau, báo cáo; không tự sửa", "–", 3),
    ("S8", "nt-map", "SKILL", "Dựng map từ map_brief/sect_zone", "Tilemap nhiều tầng, cổng, điểm quái, lớp DECO_SLOT", "Đồ thị map, tầng khu quái, LT27", 4),
    ("S9", "nt-quay-video", "SKILL", "Cần clip quảng bá / thông báo bản cập nhật", "Dựng cảnh quay theo file 31 + 46: build tag, seed, tài khoản thử, ẩn UI, Cinemachine, Recorder 1080×1920 30 fps + 1920×1080 60 fps, vùng an toàn, phụ đề", "Checklist quay; soát bởi soat-video", 2),
    ("S10", "nt-ban-cap-nhat", "SKILL", "Mỗi bản cập nhật", "Đọc CHANGELOG + khác biệt CSV → bài cập nhật giọng người với người cho cẩm nang + bài mạng xã hội", "soat-ngon-phong; mọi số khớp CSV", 1),
    ("S11", "nt-cam-nang", "SKILL", "Dữ liệu đổi / thêm hệ mới", "Sinh trang cẩm nang người chơi từ CSV + đoạn viết tay (file 44)", "Không còn mã trong chữ; số khớp CSV", 1),
    ("S12", "nt-deco-su-kien", "SKILL", "Mùa lễ mới", "deco_theme/prop/quota + prompt PixelLab đạo cụ + LUT màu + hạt thời tiết", "LT27; ảnh qua soat-art", 3),
    ("S13", "nt-test-choi", "SKILL", "Sau mọi thay đổi số hoặc hệ mới", "Chạy bộ máy thử chơi v10 (Python = web), xuất playtest_*.csv, so với ngưỡng file 48", "Parity Python/web; ngưỡng file 48", 1),
    ("S14", "nt-kiem-ten", "SKILL", "Đặt tên mới (phái, map, NPC, vật phẩm)", "So với danh sách tên cấm (tên truyện, game cạnh tranh), báo trùng", "Danh sách cấm 0 trùng", 1),
    ("S15", "nt-phat-hanh", "SKILL", "Trước mỗi bản build gửi người chơi", "Checklist build: phiên bản, CHANGELOG, cẩm nang, bài cập nhật, video, bảo trì", "Đủ checklist", 2),
    ("A1", "kiem-du-lieu", "SUBAGENT", "Cuối mọi skill", "Chạy validate_data + kiem_cheo_auto, đổi lỗi thành danh sách sửa", "Chỉ đọc + chạy script", 1),
    ("A2", "soat-art", "SUBAGENT", "Có ảnh mới", "So ảnh với art_spec/art_ref", "Chỉ đọc", 1),
    ("A3", "phan-tich-can-bang", "SUBAGENT", "Có số mới", "Chạy mô phỏng, chấm, không sửa", "Chỉ đọc + chạy", 2),
    ("A4", "tra-gdd", "SUBAGENT", "Cần tra thiết kế", "Tìm đúng file/mục", "Chỉ đọc", 1),
    ("A5", "soat-ngon-phong", "SUBAGENT", "Có chữ cho người chơi", "Soát theo luật ngôn phong file 44: câu ngắn, xưng bạn, không mã, số có đơn vị", "Chỉ đọc", 1),
    ("A6", "soat-video", "SUBAGENT", "Có clip mới", "Soát clip theo checklist file 46: độ phân giải, vùng an toàn, không lộ tài khoản/thông tin nội bộ, nhạc có quyền", "Chỉ đọc", 2),
]
CAM_NANG = [("CN_TRANGCHU", "Trang chủ", "Game là gì, hôm nay có gì (lịch), tin mới", "lich_ngay, content_pack"),
            ("CN_TANTHU", "Tân thủ 30 phút đầu", "Tạo nhân vật → chọn phái → treo máy → nhiệm vụ tông", "quest, tutorial_step"),
            ("CN_7NGAY", "7 ngày đầu", "Mỗi ngày làm gì, lên tới đâu (số từ thử chơi)", "playtest_moc"),
            ("CN_PHAI", "Chọn phái", "5 phái: mạnh, yếu, hợp ai, giống NSO phái nào", "sect_identity, sect_profile"),
            ("CN_CANHGIOI", "Cảnh giới và Thiên Kiếp", "Lên cảnh giới được gì, mất bao lâu, chuẩn bị kiếp thế nào", "realm_quyen_loi, kiep_sim, playtest_moc"),
            ("CN_HOATDONG", "Hoạt động và lịch", "Lịch theo giờ, đáng làm gì nếu chỉ có 1 giờ", "lich_ngay, activity"),
            ("CN_SUKIEN", "Sự kiện đang diễn ra", "Lịch, quà, tỉ lệ chỉ số mặt nạ, giá thuê", "content_pack, fashion_roll, han_su_dung"),
            ("CN_CAPNHAT", "Bản cập nhật", "Bài cập nhật mới nhất, giọng người với người", "CHANGELOG"),
            ("CN_HOIDAP", "Hỏi đáp", "Câu hỏi người mới hay hỏi", "viết tay")]


def run_items():
    """Ngay sau items_v7: bỏ vật phẩm thuê riêng (_7D, _30D) – hạn dùng thành thuộc tính dòng shop; thêm Chiêu Văn, Tàn hồn tu sĩ, thiên tượng."""
    items = L("item.csv"); F = list(items[0].keys())
    rent = {r["item_id"] for r in items if r["item_id"].endswith(("_7D", "_30D"))}
    have = {r["item_id"] for r in items}
    for r in [x for x in items if x["item_id"] in rent]:
        base = r["item_id"].rsplit("_", 1)[0]
        if base not in have:                       # món trước chỉ có bản thuê → tạo bản gốc, hạn do dòng shop quyết
            items.append(dict(r, item_id=base, ten=r["ten"].replace(" (7 ngày)", "").replace(" (30 ngày)", ""), kieu_han="VINH_VIEN", thoi_han="", icon="ICO_" + base))
            have.add(base)
    items = [r for r in items if r["item_id"] not in rent]
    for cid, ten, *_ in CV:
        items.append(item_row(item_id=cid, ten=ten, loai="CHIEU_VAN", pham=3, stack_max=99, khoa="KHONG"))
    items.append(item_row(item_id="ITM_TANHON_TU", ten="Tàn hồn tu sĩ", loai="NGUYEN_LIEU", pham=4, stack_max=99, khoa="KHI_NHAN"))
    for p in (1, 2, 3):
        items.append(item_row(item_id=f"COS_TT_{p}", ten=f"Thiên tượng {['Nhất', 'Nhị', 'Tam'][p - 1]} phẩm", loai="PHO_DIEN", pham=5, stack_max=1, khoa="KHI_NHAN"))
    W("item.csv", items, F)
    shop = L("shop.csv"); SF = list(shop[0].keys())
    if "han_ngay" not in SF:
        SF.append("han_ngay")
    perm = {(r["shop_id"], r["item_id"], r["tien_te"]): int(r["gia"]) for r in shop if r["item_id"] not in rent}
    out, made = [], set()
    for r in shop:
        if r["item_id"] in rent:
            base = r["item_id"].rsplit("_", 1)[0]; d = int(r["item_id"].rsplit("_", 1)[1][:-1])
            key = (r["shop_id"], base, r["tien_te"])
            vv = perm.get(key) or int(round(int(r["gia"]) / (2000 if d == 7 else 4500) * 10000, -1))
            if key in made:
                continue
            made.add(key)
            ev = r["shop_id"].startswith("SHOP_SUKIEN")
            for hid, nd, bp, _ in HAN:
                if nd == 3:
                    continue
                if key in perm and nd == 0:
                    continue                      # vĩnh viễn đã có dòng sẵn
                out.append(dict(r, item_id=base, gia=int(round(vv * bp / 10000)), han_ngay=nd, gioi_han="KHONG" if nd else r["gioi_han"],
                                so_luong_gioi_han="" if nd else r["so_luong_gioi_han"], mo_tu="NGAY_CUOI_3" if (ev and nd == 90) else r["mo_tu"]))
        else:
            r.setdefault("han_ngay", 0)
            if r.get("han_ngay") in ("", None):
                r["han_ngay"] = 0
            out.append(r)
    for r in out:
        r.setdefault("han_ngay", 0)
    # Chiêu Văn: shop Thủ hộ / tông (cống hiến) bán 3 loại cơ bản cấp 1
    for cid in ("CV_HOI", "CV_TIET", "CV_RONG"):
        out.append(dict(shop_id="SHOP_TONGMON", item_id=cid, gia=3000, tien_te="CUR_CONGHIEN", canh_gioi_yc=3, gioi_han="TUAN", so_luong_gioi_han=1, mo_tu="", den="", han_ngay=0))
    W("shop.csv", out, SF)
    pool = L("drop_pool.csv"); PF = list(pool[0].keys())
    for pid, rows in DB_POOL.items():
        for iid, bp, a, b in rows:
            pool.append(dict(pool_id=pid, item_id=iid, ti_le_bp=bp, sl_min=a, sl_max=b, dieu_kien="", ghi_chu="v10: rương Huyết Hoang Đoạt Bảo"))
    for iid, bp in (("CV_KEODAI", 1500), ("CV_CHIMANG", 1500), ("CV_PHA", 1500)):
        pool.append(dict(pool_id="POOL_CHEST_THAP", item_id=iid, ti_le_bp=bp, sl_min=1, sl_max=1, dieu_kien="", ghi_chu="v10: Chiêu Văn ở rương mốc tháp"))
    for b in ("BOSS_003", "BOSS_004", "BOSS_005", "BOSS_006", "BOSS_008"):
        for iid in ("CV_TIA", "CV_HUT", "CV_KHIEN", "CV_NO", "CV_CHAM", "CV_THIEU"):
            pool.append(dict(pool_id="POOL_CHEST_BOSS_VANG", item_id=iid, ti_le_bp=500, sl_min=1, sl_max=1, dieu_kien=f"BOSS={b}", ghi_chu="v10: Chiêu Văn ở rương Vàng boss"))
    W("drop_pool.csv", pool, PF)
    # dọn tham chiếu tới vật phẩm thuê cũ
    for f in ("item_source.csv", "item_use.csv"):
        rows = L(f)
        if rows:
            W(f, [r for r in rows if r["item_id"] not in rent], list(rows[0].keys()))
    tx = L("text.csv")
    if tx:
        TF = list(tx[0].keys())
        W("text.csv", [r for r in tx if r[TF[0]].split(".", 1)[-1] not in rent], TF)
    cfg = json.load(open(D + "/server_config.json", encoding="utf-8"))
    cfg["han_su_dung"] = dict(tich_ngay_doi_vinh_vien=TICH_NGAY_VV, het_han="Giữ trong tủ, xám, nút Gia hạn", cong_don="Mua thêm cùng món cộng dồn ngày")
    cfg["server"]["cum_server"] = "CUM_1"
    cfg["xep_hang"] = dict(khoa="server_id", ghi_chu="v10: mọi bảng xếp hạng khóa theo server_id để mở liên server ở GĐ sau không đổi dữ liệu")
    json.dump(cfg, open(D + "/server_config.json", "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    return rent


def run_tables():
    """Sau ton_tai_v8 + v9_fashion.run_tables: các bảng mới v10."""
    W("su_kien_xu.csv", [dict(khoa="co_ban", gia_tri=EVENT_XU["co_ban"], ghi_chu="Xu mỗi ngày tham gia sự kiện"),
                          dict(khoa="moi_gio", gia_tri=EVENT_XU["moi_gio"], ghi_chu="Xu thêm mỗi giờ chơi chủ động"),
                          dict(khoa="tran", gia_tri=EVENT_XU["tran"], ghi_chu="Tối đa xu mỗi ngày"),
                          dict(khoa="moc_3d", gia_tri=";".join(map(str, EVENT_XU["moc_3d"])), ghi_chu="Ngày sự kiện nhận bản 3 ngày của trang phục chính")])
    W("han_su_dung.csv", [dict(han_id=a, so_ngay=b, ti_le_gia_bp=c, cach_nhan=d, ghi_chu=f"Tích đủ {TICH_NGAY_VV} ngày cùng một món → thành vĩnh viễn") for a, b, c, d in HAN])
    pc = L("fashion_piece.csv"); PF = list(pc[0].keys())
    roll = []
    for p in pc:
        if p["slot_id"] in ROLL_MAX and p["pack_id"] not in ("PACK_CANHGIOI",) and p["piece_id"].startswith(("MASK_", "WSK_")):
            rid = f"ROLL_{p['slot_id']}"
            p["chi_so"] = "ROLL"; p["gia_tri_bp"] = max(ROLL_MAX[p["slot_id"]].values())
            p["_hinh"] = p["_hinh"] + f"; chỉ số ngẫu nhiên theo {rid}"
    W("fashion_piece.csv", pc, PF)
    for slot in ROLL_MAX:
        for k, mx in ROLL_MAX[slot].items():
            for tid, ten, bp, lo, hi in ROLL_TIER:
                roll.append(dict(roll_id=f"ROLL_{slot}", chi_so=k, trong_so_dong=ROLL_W[slot][k], pham=tid, ten_pham=ten, ti_le_pham_bp=bp,
                                 gia_tri_min_bp=round(mx * lo / 10000), gia_tri_max_bp=round(mx * hi / 10000),
                                 tay_gia_tri_xu=TAY[slot][0], doi_dong_xu=TAY[slot][1], tien_te_tay="XU_SU_KIEN; hết sự kiện: LT = 2 giờ thu nhập cảnh giới",
                                 cong_khai="Tỉ lệ hiện trên vật phẩm và trang cẩm nang"))
    W("fashion_roll.csv", roll)
    W("deco_theme.csv", [dict(theme_id=a, pack_id=b, ten=c, mo_ta=d, thoi_tiet_vfx=e, nhac=f, mau_lut=g, lut_file=f"LUT_{a}.png", gio_ve=len(CHO) * 3 + 3 + 1)
                         for a, b, c, d, e, f, g in THEMES])
    props = []
    for a, b, c, d, *_ in THEMES:
        for cho, ten, h in CHO:
            props.append(dict(prop_id=f"{a}_{cho}", theme_id=a, loai_cho=cho, ten=f"{ten} – {c}", sprite=f"{a}_{cho}.png", kich_thuoc="32×32 – 64×96 theo art_spec DECO_PROP",
                              gio_ve=h, mo_ta=d))
    W("deco_prop.csv", props)
    q = []
    for m, hs in DECO_MAPS:
        for cho, _, _ in CHO:
            n = {"DEN": 12, "CAY": 6, "CONG": 2, "SAP": 4, "CO": 8, "NEN": 1}[cho]
            q.append(dict(map_id=m, loai_cho=cho, so_cho=max(1, round(n * hs)), ghi_chu="Điểm đặt trong lớp DECO_SLOT của tilemap (dev xuất ra deco_anchor khi dựng map)"))
    W("deco_quota.csv", q)
    W("lich_ngay.csv", [dict(ngay=a, gio=b, phut=c, act_id=d, quy_mo=e, uoc_ccu_bp=f) for a, b, c, d, e, f in LICH])
    W("doat_bao_rule.csv", [dict(khoa=a, gia_tri=b, ghi_chu=c) for a, b, c in DB_RULE])
    W("chieu_van.csv", [dict(cv_id=a, ten=b, hieu_ung=c, gia_tri_cap1_bp=d, gia_tri_cap5_bp=e, hinh_dang_ap_dung=f, phai_cho_phep=g, vfx_tham_so=h,
                             pvp_he_so_bp=CV_RULE["pvp_he_so_bp"], ghi_chu="Nội suy tuyến tính cấp 1→5") for a, b, c, d, e, f, g, h in CV])
    W("chieu_khieu.csv", [dict(khieu=a, dieu_kien=b, gia_tri=c, mo_ta=d, tran_tong_bp=CV_RULE["tran_tong_bp"], ghep=CV_RULE["ghep"]) for a, b, c, d in KHIEU])
    dc = L("dao_cap.csv"); DF = list(dc[0].keys())
    for c in ("xung_ban_kinh_o", "xung_hoi_ms"):
        if c not in DF: DF.append(c)
    for r in dc:
        if r["dao_id"] == "DAO_THANTHUC":
            cap = int(r["cap"]); r["xung_ban_kinh_o"] = 6 + cap; r["xung_hoi_ms"] = 60000 - 2000 * (cap - 1)
        else:
            r.setdefault("xung_ban_kinh_o", ""); r.setdefault("xung_hoi_ms", "")
    W("dao_cap.csv", dc, DF)
    act = L("activity.csv"); AF = list(act[0].keys())
    if not any(a["act_id"] == "ACT_DOATBAO" for a in act):
        act.append(dict(act_id="ACT_DOATBAO", level_mo=37, khung_gio="13h00, 22h15 (20 phút)", hinh_thuc="Một mình/đội, phòng 40 người", luot="2 lượt có thưởng/ngày",
                        thuong="Rương Gỗ/Đồng/Huyết Ngọc (Chiêu Văn, đá cường hóa), Tàn hồn tu sĩ", npc="", _ten="Huyết Hoang Đoạt Bảo"))
    W("activity.csv", act, AF)
    W("agent_skill.csv", [dict(ma=a, ten=b, loai=c, dung_khi=d, lam_gi=e, cong_kiem=f, luot=g) for a, b, c, d, e, f, g in AGENT])
    W("cam_nang_trang.csv", [dict(trang_id=a, ten=b, noi_dung=c, nguon_du_lieu=d) for a, b, c, d in CAM_NANG])
    # thiên tượng là lớp hào quang
    pc = L("fashion_piece.csv"); PF = list(pc[0].keys())
    for p in (1, 2, 3):
        if not any(x["piece_id"] == f"COS_TT_{p}" for x in pc):
            pc.append({**{f: "" for f in PF}, **dict(piece_id=f"COS_TT_{p}", slot_id="HAO_QUANG_THAN", gioi="ALL", kieu_ve="NEW", pack_id="PACK_COBAN", chi_so="", gia_tri_bp=0,
                                                     gio_ve=2, sprite=f"COS_TT_{p}.png", _ten=f"Thiên tượng {p} phẩm", _hinh="Hào quang Kết Đan phẩm cao")})
    W("fashion_piece.csv", pc, PF)
    return True


if __name__ == "__main__":
    run_items(); run_tables()
