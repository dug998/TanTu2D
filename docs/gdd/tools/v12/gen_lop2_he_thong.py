#!/usr/bin/env python3
"""v12 – Bảng hệ thống lớp 2 còn thiếu (chia_lop.md, Q108): gia tộc, nghề bậc 1–9, linh điền, động phủ, lịch sự kiện."""
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
import _lib as L

GT_CAP = [  # file 09 §1.2
 (1, 20, 0, 0, 0, '', 0, 'Lãnh địa, quỹ, thương điếm bậc 1'),
 (2, 25, 15, 30000, 500000, '', 0, 'Gia tộc chiến, kỹ năng gia tộc bậc 2, thương điếm bậc 2'),
 (3, 30, 20, 100000, 2000000, '', 0, 'Phó bản gia tộc độ khó 2, thương điếm bậc 3'),
 (4, 35, 25, 300000, 8000000, 'REALM_05', 1, 'Danh hiệu gia tộc, thương điếm bậc 4, tranh tọa trấn quốc gia'),
 (5, 40, 30, 1000000, 30000000, 'REALM_05', 3, 'Hào quang gia tộc, kỹ năng gia tộc bậc 5'),
]
GT_KN = [  # file 09 §1.5: hiệu quả mỗi cấp, trần = he_so × cấp gia tộc
 ('GTK_TULINH', 'Tụ Linh', 'EXP_GAIN', 100, 2, 'Tu vi treo +1%/cấp'), ('GTK_CUONGTHAN', 'Cường Thân', 'HP', 100, 2, 'HP +1%/cấp'),
 ('GTK_LOIKHI', 'Lợi Khí', 'ATK', 100, 2, 'Công +1%/cấp'), ('GTK_HOTHE', 'Hộ Thể', 'DEF', 100, 2, 'Thủ +1%/cấp'),
 ('GTK_PHUCDUYEN', 'Phúc Duyên', 'TI_LE_ROI', 100, 1, 'Tỉ lệ rơi đồ +1%/cấp'),
]
NGHE = [  # Q77 + recipe.csv dùng cap_nghe 0–9: thống nhất bậc 1–9 (thay bảng 1–10 ở file 18 §2.1)
 (1, 0, 'REALM_01', 'Ngưng Khí', 0), (2, 100, 'REALM_02', 'Trúc Cơ', 0), (3, 400, 'REALM_03', 'Kết Đan', 1), (4, 1000, 'REALM_04', 'Nguyên Anh', 1),
 (5, 2500, 'REALM_05', 'Hóa Thần', 1), (6, 5000, 'REALM_05', 'Hóa Thần (cuối)', 1), (7, 10000, 'REALM_06', 'Anh Biến', 1), (8, 18000, 'REALM_07', 'Vấn Đỉnh', 1),
 (9, 30000, 'REALM_07', 'Công thức hiếm', 1),
]
SEED = [  # file 18 §5.3
 ('SEED_LINHCHI', 'HERB_LINHCHI', 'REALM_01', 120, 3, 5, 'SHOP Dược Sư 100 LT'), ('SEED_TRUCLINH', 'HERB_TRUCLINH', 'REALM_02', 240, 3, 5, 'SHOP Dược Sư 500 LT'),
 ('SEED_HUYETSAM', 'HERB_HUYETSAM', 'REALM_03', 360, 2, 4, 'Rơi bãi Kết Đan 1%'), ('SEED_TUYETLIEN', 'HERB_TUYETLIEN', 'REALM_04', 480, 2, 4, 'Rơi bãi Nguyên Anh 1%'),
 ('SEED_TUTINH', 'HERB_TUTINH', 'REALM_05', 600, 2, 3, 'Rơi bãi Hóa Thần 1%'), ('SEED_THAICO', 'HERB_THAICO', 'REALM_06', 720, 1, 3, 'Rơi bãi Anh Biến, Vấn Đỉnh 1%'),
]
DP = [  # file 18 §5.1, §5.2
 (1, 0, '', 0, 0, 2, 1, 0, 1, 3000, 0, 0), (2, 200000, 'MAT_HACH_3', 20, 0, 3, 2, 1, 1, 4000, 500, 500),
 (3, 1000000, 'MAT_HACH_4', 30, 0, 4, 3, 1, 2, 4000, 500, 500), (4, 5000000, 'MAT_HACH_5', 40, 0, 5, 4, 2, 2, 4500, 500, 1000),
 (5, 20000000, 'MAT_HACH_6', 50, 5, 6, 5, 3, 3, 5000, 1000, 1500),
]
EVENT = [
 ('EVT_MOSERVER', 'Mở server', 'THEO_SERVER', 'ngày mở server', '+7 ngày', 0, 'Đua top cảnh giới, quà đăng nhập 7 ngày, mục tiêu 7 ngày (file 15 §3.1)', 2),
 ('EVT_TET', 'Tân Xuân Tụ Phúc (Tết Đinh Mùi 2027)', 'CO_DINH', '2027-01-30T00:00+07:00', '2027-02-15T23:59+07:00', 3, 'Từ 23 tháng Chạp tới mùng 10 tháng Giêng; mùng 1 = 6/2/2027 (file 15 §3.2). Ngày dương đổi mỗi năm, nhập vào đây, không tính trong code', 2),
 ('EVT_GIOTO', 'Lạc Hồng Truyền Thuyết', 'CO_DINH', '', '', 3, 'Quanh mùng 10 tháng 3 âm lịch, 7 ngày – nhập ngày trước khi mở lớp 3', 3),
 ('EVT_HE', 'Hải Đảo Linh Hội', 'CO_DINH', '2027-06-01T00:00+07:00', '2027-07-31T23:59+07:00', 3, '2 đợt mỗi đợt 1 tháng', 3),
 ('EVT_TRUNGTHU', 'Nguyệt Hạ Đoàn Viên', 'CO_DINH', '', '', 3, '1–20 tháng 8 âm lịch – nhập ngày trước khi mở lớp 3', 3),
 ('EVT_HALLOWEEN', 'Bách Quỷ Dạ Hành', 'CO_DINH', '2027-10-25T00:00+07:00', '2027-11-02T23:59+07:00', 3, '', 3),
 ('EVT_NOEL', 'Tuyết Linh', 'CO_DINH', '2027-12-20T00:00+07:00', '2028-01-02T23:59+07:00', 3, '', 3),
]


TU_DAO = [  # Q22, Q34, Q39, Q95; concept phần 1 §2.12. Số khởi điểm, chỉnh bằng tt-can-bang (chế độ đo)
 ('THUAN', 'Thuận Tu', 10000, 10000, 0, 0, '', '', '', 'Tu vi ×1,0; thiên kiếp 6 đợt như file 02'),
 ('NGHICH', 'Nghịch Tu', 8000, 10800, 1, 300, 'EF_HONGLOI_1;EF_HONGLOI_2', '19', 'VFX_HONGLOI',
  'Tu vi ×0,8; chỉ số ×1,08 khi đánh người CÙNG đại cảnh giới; thiên kiếp thêm 1 đợt Thiên Khiển; đứng yên > 3 phút ở map ngoài vùng an toàn: 3% mỗi phút bị 1 tia lôi phạt (cảnh báo 1,5 giây, né được, 10% HP). Từ Kết Đan 1 mở Hồng Lôi Cực Cảnh'),
]


def chay():
    s = L.schema()
    L.bang(s, 'tu_dao', 'tu_dao.csv', 'ma', 'v12: đạo tâm Thuận / Nghịch Tu (Q22, Q34, Q39, Q95) – chọn ở Trúc Cơ 2 qua QST_L2_00, đổi 1 lần (mất 50% tu vi tầng hiện tại)', [
        ('ma', 'id', ''), ('ten', 'text', ''), ('he_so_tu_vi_bp', 'bp', ''), ('he_so_cung_canh_bp', 'bp', 'Nhân chỉ số khi đánh người cùng đại cảnh'),
        ('dot_kiep_them', 'int', ''), ('loi_phat_moi_phut_bp', 'bp', 'Xác suất mỗi phút khi đứng yên quá 3 phút ngoài vùng an toàn'),
        ('than_thong_effects', 'list:ref:effect?', 'Hồng Lôi Cực Cảnh'), ('than_thong_mo_level', 'int?', ''), ('than_thong_vfx', 'str?', ''), ('_mo_ta', 'text', '')])
    L.bang(s, 'gia_toc_cap', 'gia_toc_cap.csv', 'cap', 'v12: cấp gia tộc (file 09 §1.2)', [
        ('cap', 'int', ''), ('cho_theo_cap', 'int', 'Số chỗ; +10 mỗi trưởng lão Nguyên Anh (tối đa 2)'), ('tv_toi_thieu', 'int', 'Thành viên tối thiểu để nâng'),
        ('diem_xay_dung', 'int', ''), ('chi_phi_lt', 'int64', 'Trừ quỹ'), ('realm_toa_tran', 'ref:realm?', 'Cảnh giới thành viên tọa trấn cần có'),
        ('so_toa_tran', 'int', ''), ('_mo_them', 'text', '')])
    L.bang(s, 'gia_toc_kynang', 'gia_toc_kynang.csv', 'kn_id', 'v12: kỹ năng gia tộc (file 09 §1.5)', [
        ('kn_id', 'id', ''), ('ten', 'text', ''), ('chi_so', 'str', 'STAT hoặc TI_LE_ROI'), ('moi_cap_bp', 'bp', ''), ('he_so_tran', 'int', 'Cấp tối đa = hệ số × cấp gia tộc'),
        ('_mo_ta', 'text', '')])
    L.bang(s, 'nghe_bac', 'nghe_bac.csv', 'bac', 'v12: bậc nghề 1–9 (Q77, khớp recipe.cap_nghe); nghề chính tới 9, nghề phụ tới 6', [
        ('bac', 'int', ''), ('kinh_nghiem_can', 'int', 'Tích lũy'), ('realm_mo', 'ref:realm', 'Mở công thức của cảnh giới'), ('_ten', 'text', ''),
        ('can_thi', 'int', '1 = phải thi ở công hội (luyện thành công 3 lần liên tiếp công thức bậc đó)')])
    L.bang(s, 'seed', 'seed.csv', 'seed_id', 'v12: linh điền (file 18 §5.3)', [
        ('seed_id', 'ref:item', ''), ('herb_id', 'str', 'Thảo dược thu được'), ('realm', 'ref:realm', ''), ('phut_lon', 'int', ''), ('thu_min', 'int', ''), ('thu_max', 'int', ''),
        ('_nguon', 'text', '')])
    L.bang(s, 'dong_phu_cap', 'dong_phu_cap.csv', 'cap', 'v12: cấp động phủ + Tụ Linh Trận (file 18 §5.1–5.2)', [
        ('cap', 'int', ''), ('chi_phi_lt', 'int64', ''), ('yeu_hach', 'str?', ''), ('so_hach', 'int', ''), ('cuc_pham_lt', 'int', ''), ('o_linh_dien', 'int', ''),
        ('cap_lo', 'int', 'Lò đan / lò rèn / bàn phù'), ('cap_tu_linh', 'int', ''), ('o_ap_trung', 'int', ''), ('be_quan_bp', 'bp', 'Bế quan offline khi thoát trong động phủ'),
        ('pha_binh_canh_bp', 'bp', ''), ('khang_loi_bp', 'bp', '')])
    L.bang(s, 'event', 'event.csv', 'event_id', 'v12: lịch sự kiện (file 15 §1–2). Rơi: event_drop.csv; shop + đổi quà: shop.csv SHOP_SUKIEN_*', [
        ('event_id', 'id', ''), ('ten', 'text', ''), ('kieu_lich', 'str', 'THEO_SERVER / CO_DINH'), ('bat_dau', 'str?', 'UTC+7'), ('ket_thuc', 'str?', ''),
        ('ngay_doi_qua_cuoi', 'int', 'Ngày thêm sau khi kết thúc'), ('_ghi_chu', 'text', ''), ('lop', 'int', 'Lớp làm')])
    L.ghi_schema(s)
    L.ghi('gia_toc_cap.csv', [dict(cap=str(a), cho_theo_cap=str(b), tv_toi_thieu=str(c), diem_xay_dung=str(d), chi_phi_lt=str(e), realm_toa_tran=f, so_toa_tran=str(g), _mo_them=h)
                              for a, b, c, d, e, f, g, h in GT_CAP])
    L.ghi('gia_toc_kynang.csv', [dict(kn_id=a, ten=b, chi_so=c, moi_cap_bp=str(d), he_so_tran=str(e), _mo_ta=f) for a, b, c, d, e, f in GT_KN])
    L.ghi('nghe_bac.csv', [dict(bac=str(a), kinh_nghiem_can=str(b), realm_mo=c, _ten=d, can_thi=str(e)) for a, b, c, d, e in NGHE])
    L.ghi('seed.csv', [dict(seed_id=a, herb_id=b, realm=c, phut_lon=str(d), thu_min=str(e), thu_max=str(f), _nguon=g) for a, b, c, d, e, f, g in SEED])
    L.ghi('dong_phu_cap.csv', [dict(cap=str(a), chi_phi_lt=str(b), yeu_hach=c, so_hach=str(d), cuc_pham_lt=str(e), o_linh_dien=str(f), cap_lo=str(g), cap_tu_linh=str(h),
                                    o_ap_trung=str(i), be_quan_bp=str(j), pha_binh_canh_bp=str(k), khang_loi_bp=str(l)) for a, b, c, d, e, f, g, h, i, j, k, l in DP])
    L.ghi('event.csv', [dict(event_id=a, ten=b, kieu_lich=c, bat_dau=d, ket_thuc=e, ngay_doi_qua_cuoi=str(f), _ghi_chu=g, lop=str(h)) for a, b, c, d, e, f, g, h in EVENT])
    L.ghi('tu_dao.csv', [dict(ma=a, ten=b, he_so_tu_vi_bp=str(c), he_so_cung_canh_bp=str(d), dot_kiep_them=str(e), loi_phat_moi_phut_bp=str(f), than_thong_effects=g,
                              than_thong_mo_level=h, than_thong_vfx=i, _mo_ta=j) for a, b, c, d, e, f, g, h, i, j in TU_DAO])
    ec = L.cot('effect.csv')
    def ef(**k):
        r = {c: '' for c in ec}; r.update(k); return r
    L.gop('effect.csv', [
        ef(effect_id='EF_HONGLOI_1', loai='DAMAGE', muc_tieu='TARGET', gia_tri_lv1='40000', kieu_st='TRUE', tham_chieu='TRAN_HP_MUC_TIEU_BP=2500',
           _mo_ta='Hồng Lôi: 400% Công, sát thương chuẩn; lên người chơi tối đa 25% HP tối đa mục tiêu (không giết một đòn, Q39). Hồi chiêu 180 giây'),
        ef(effect_id='EF_HONGLOI_2', loai='APPLY_BUFF', muc_tieu='SELF', thoi_gian_lv1_ms='8000', buff_id='BUFF_KHIHUYET_SUY',
           _mo_ta='Phản phệ: bản thân suy khí huyết 8 giây sau khi dùng')], ('effect_id',))
    vc = L.cot('vfx_spec.csv'); r = {c: '' for c in vc}
    r.update(vfx_id='VFX_HONGLOI', nguon='TU_DAO_NGHICH', loai='CHIEU_NGUOI_CHOI', hinh='DON_MUC_TIEU', kich_thuoc_o='1.0', mo_ta_vung='1 tia sét đỏ lõi trắng giáng từ trời xuống mục tiêu',
             canh_bao_ms='0', mau_chinh='#C8372D', mau_phu='#FFFFFF', lop='TREN_NHAN_VAT', frame_trung='3', hit_stop_ms='80', rung_man_px='4', so_sat_thuong='CHU_TO',
             khung_hinh='3–5 frame + 1 frame chớp trắng (Q51)', do_ro='Mọi người 100%', am_thanh='SFX_HONGLOI', _ten='Hồng Lôi Cực Cảnh')
    L.gop('vfx_spec.csv', [r], ('vfx_id',))
    u = L.cot('unlock.csv'); un = L.doc('unlock.csv')
    for x in un:
        if x['unlock_id'] == 'FEAT_PK': x['level_yc'] = '12'
        if x['unlock_id'] == 'FEAT_GIATOC': x['level_yc'] = '14'
    L.ghi('unlock.csv', un, u)
    L.gop('unlock.csv', [dict(zip(u, ['FEAT_DAOTAM', '11', 'QST_L2_00', 'UI_BTN_DAOTAM', '1', 'thiet_ke_lop2.md §2', 'Đạo tâm Thuận / Nghịch Tu'])),
                         dict(zip(u, ['FEAT_HONGLOI', '19', 'QST_L2_09', '', '1', 'thiet_ke_lop2.md §2', 'Hồng Lôi Cực Cảnh (chỉ Nghịch Tu)']))], ('unlock_id',))
    sc = L.schema(); L.them_enum(sc, 'OBJ_LOAI', ['CHOOSE_DAOTAM']); L.ghi_schema(sc)
    print('ok')


if __name__ == '__main__':
    chay()
