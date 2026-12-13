#!/usr/bin/env python3
"""v12 – Boss lớp 1–2 thành dữ liệu chạy được (Q108). 16 boss: B101–B103, B201–B207, B301–B306.
Ghi: boss.csv, boss_phase.csv, mob_skill.csv, effect.csv, boss_object.csv, boss_value.csv, boss_dat.csv (mới),
boss_co_che.csv (mới), activity.csv, drop_pool.csv, item.csv, co_giao_dich.csv, boss_v11.csv (khuon_chi_so = chính nó), vfx_spec.csv."""
import sys, os, collections
sys.path.insert(0, os.path.dirname(__file__))
import _lib as L

EF_COLS = L.cot('effect.csv')
EF, MSK, PHA, OBJ, VFX = [], [], [], [], []


def ef(i, loai, muc, gia=None, ms=None, buff=None, kieu=None, ban_kinh=None, kc=None, chi_so=None, so_lan=None, chu_ky=None, zone=None, con=None, mo_ta=''):
    r = {c: '' for c in EF_COLS}
    r.update(effect_id=i, loai=loai, muc_tieu=muc, gia_tri_lv1=gia or '', thoi_gian_lv1_ms=ms or '', buff_id=buff or '', kieu_st=kieu or '',
             ban_kinh_x100=ban_kinh or '', khoang_cach_x100=kc or '', chi_so=chi_so or '', so_lan=so_lan or '', chu_ky_ms=chu_ky or '',
             zone_hinh=zone or '', con=con or '', _mo_ta=mo_ta)
    EF.append(r)
    return i


def dmg(i, pct, muc='AREA_ENEMY', kieu=None):
    return ef(i, 'DAMAGE', muc, gia=str(pct * 100), kieu=kieu, mo_ta=f'Sát thương {pct}% Công boss/quái')


def msk(i, hinh, ten, cb, cd, effs, tam=None, rong=None, bk=None, goc=None, diem=None, mau='#FF3B3B'):
    cb = max(cb, 1000)  # KC_053: chiêu boss cảnh báo ≥ 1 giây
    MSK.append(dict(mskill_id=i, hinh_dang=hinh, tam_x100=tam or '', rong_x100=rong or '', ban_kinh_x100=bk or '', goc_do=goc or '', so_diem=diem or '',
                    canh_bao_ms=str(cb), cd_ms=str(cd), effects=';'.join(effs), vfx='VFX_' + i, _ten=ten))
    VFX.append((i, hinh, bk or rong or '', ten, cb, mau))
    return i


def pha(b, n, hp, he, ky, vao='', trieu='', mt=''):
    PHA.append(dict(boss_id=b, pha=str(n), hp_tu_bp=str(hp), he=he, ky_nang=';'.join(ky), effects_vao_pha=vao, trieu_hoi=trieu, _mo_ta=mt))


def obj(i, loai, b, hp, cong, ai, ten, mt):
    OBJ.append(dict(obj_id=i, loai=loai, boss_id=b, hp_pct_boss_bp=str(hp), cong_pct_boss_bp=str(cong), ai_profile=ai, chet_khi_boss_chet='1', _ten=ten, _mo_ta=mt))


# ===================== Chỉ số chạy (boss.csv) =====================
# Mẫu theo boss cũ: phó bản đội 1.500.000 / 384.600 (BOSS_010); thế giới 6.000.000 / 315.800 (BOSS_001). Một mình: 400.000 / 150.000.
# hp_bp, cong_bp nhân trên quái thường cùng level (file 06 §5); phó bản nhân thêm he_so_hp_bp theo số người (server_config.pho_ban_so_nguoi).
BOSS = [
 # id, loai, level, he, map, hp_bp, cong_bp, cuong_no_ms, cuong_no_bp, reset_ms, ten, ngoai_hinh
 ('BOSS_B101', 'PHO_BAN', 6, 'HOA', 'MAP_910', 400000, 150000, 300000, 500, 30000, 'Sư huynh ký danh tham đan', 'Đệ tử áo nâu bạc màu, mặt gian, đeo hồ lô thuốc lớn bên hông (KHUON_NV)'),
 ('BOSS_B102', 'THE_GIOI', 9, 'MOC', 'MAP_102', 2000000, 100000, None, None, 30000, 'Yêu lang Hậu Sơn', 'Sói xám to gấp 2, bờm gió xanh (KHUON_4_CHAN phóng to)'),
 ('BOSS_B103', 'KHIEU_CHIEN', 9, 'KIM', 'MAP_104', 120000, 120000, 180000, 1000, 10000, 'Đệ tử Huyền Đạo Tông', 'Đệ tử áo lam đậm viền trắng, kiếm dài, cờ Huyền Đạo sau lưng (KHUON_NV)'),
 ('BOSS_B201', 'PHO_BAN', 15, 'HOA', 'MAP_911', 900000, 250000, 480000, 500, 30000, 'Đằng Lệ (đích tôn Đằng gia)', 'Công tử áo gấm đỏ thêu kim, quạt sắt, kiêu ngạo (KHUON_NV)'),
 ('BOSS_B202', 'PHO_BAN', 17, 'THUY', 'MAP_912', 1500000, 384600, 600000, 500, 30000, 'Thi vương Thi Âm Tông', 'Xác vương khô quấn vải đen, mũ miện xương, móng dài tím (KHUON_HON_THUONG)'),
 ('BOSS_B203', 'BI_CANH', 18, 'THUY', 'MAP_802', 3000000, 300000, None, None, 30000, 'Du Hồn Vương', 'Hồn ma khổng lồ tím đen, thân là trăm du hồn quấn vào nhau (KHUON_KHOI phóng to)'),
 ('BOSS_B204', 'BI_CANH', 18, 'NONE', 'MAP_802', 2000000, 300000, None, None, 60000, 'Tướng quân Hỏa Phần / Tuyên Vũ', 'Tướng giáp nặng; Hỏa Phần giáp đỏ cam lửa, Tuyên Vũ giáp lam bạc mây (KHUON_NGUOI_LON, 2 bộ màu)'),
 ('BOSS_B205', 'THE_GIOI', 18, 'HOA', 'MAP_920', 6000000, 315800, None, None, 30000, 'Hỏa Thú lão tổ', 'Thú lửa bốn chân to như nhà, lưng nứt dung nham, bờm lửa (KHUON_THU_LON)'),
 ('BOSS_B206', 'SONG_SOT', 18, 'THO', 'MAP_202', 200000, 0, None, None, 0, 'Mắt trận Tỏa Quốc Đại Trận', 'Cột trận đá vàng nâu khắc trận văn, quả cầu sáng xoay ở đỉnh (vật thể, không di chuyển)'),
 ('BOSS_B207', 'SONG_SOT', 16, 'NONE', 'MAP_201', 99999999, 500000, None, None, 0, 'Bóng lão tổ truy sát', 'Bóng người khổng lồ màu khói đen, mắt đỏ, nửa trong suốt (KHUON_NGUOI_LON, shader bóng)'),
 ('BOSS_B301', 'PHO_BAN', 21, 'HOA', 'MAP_913', 1500000, 384600, 600000, 500, 30000, 'Chưởng môn Đấu Tà Phái', 'Lão ma áo đen huyết văn, tay phải đỏ máu, áo choàng xương (KHUON_NGUOI_THUONG)'),
 ('BOSS_B302', 'PHO_BAN', 24, 'KIM', 'MAP_914', 1500000, 384600, 600000, 500, 30000, 'Ma hồn kiếm linh', 'Hồn ma đầu to mặt hề trên thanh kiếm gãy lơ lửng (KHUON_HON_THUONG)'),
 ('BOSS_B303', 'THE_GIOI', 27, 'THUY', 'MAP_304', 6000000, 315800, None, None, 30000, 'Đảo chủ hải yêu', 'Người cá khổng lồ đuôi rắn biển, cầm đinh ba san hô, vương miện vỏ sò (KHUON_THU_LON)'),
 ('BOSS_B304', 'TRUY_THUONG', 24, 'NONE', 'MAP_304', 99999999, 800000, None, None, 0, 'Bát Cực Ma Quân (hình chiếu truy sát)', 'Ma tu khổng lồ tám tay hư ảnh, áo choàng đen, chỉ hiện nửa người trên (KHUON_NGUOI_LON)'),
 ('BOSS_B305', 'BI_CANH', 26, 'THO', 'MAP_921', 1500000, 384600, 600000, 500, 30000, 'Khôi lỗi Thổ Hành', 'Khôi lỗi đất đá cao 3 ô, khớp nối trận văn vàng (KHUON_KHOI_LOI_THUONG)'),
 ('BOSS_B306', 'BI_CANH', 27, 'KIM', 'MAP_922', 1500000, 384600, 900000, 500, 30000, 'Trận linh Cấm Chế Sơn', 'Linh thể trong suốt hình người ngồi thiền, quanh thân 8 trận kỳ xoay (KHUON_KHOI_LOI_THUONG)'),
]

# ===================== Pha, chiêu, vật thể =====================
def thiet_ke():
    # B101 – dạy né vùng
    a = msk('MSK_B101_CHEM', 'NON', 'Chém ngang', 900, 6000, [dmg('EF_B101_CHEM', 150)], tam=200, goc=90)
    b = msk('MSK_B101_NEMBINH', 'TRON_DIEM', 'Ném bình đan nổ', 1500, 9000, [dmg('EF_B101_NEM', 180)], tam=600, bk=120, diem=3)
    c = msk('MSK_B101_UONGDAN', 'BUFF', 'Uống trộm đan', 1200, 30000, [ef('EF_B101_HOI', 'HEAL_MAXHP', 'SELF', gia='500', mo_ta='Hồi 5% HP tối đa; bị ngắt nếu nhận ≥ 3 đòn trong lúc cảnh báo')])
    pha('BOSS_B101', 1, 10000, 'HOA', [a, b], mt='Dạy né: vòng đỏ hiện 1,5 giây trước khi bình nổ')
    pha('BOSS_B101', 2, 5000, 'HOA', [a, b, c], mt='Dưới 50%: uống trộm đan hồi máu; đánh ngắt kịp thì không hồi')
    # B102
    a = msk('MSK_B102_VO', 'THANG', 'Vồ', 1000, 7000, [dmg('EF_B102_VO', 160)], tam=500, rong=150)
    b = msk('MSK_B102_HU', 'TRON_QUANH', 'Hú gọi gió', 1500, 15000, [dmg('EF_B102_HU', 80), ef('EF_B102_HU_CHAM', 'APPLY_BUFF', 'AREA_ENEMY', gia='3000', ms='3000', buff='BUFF_CHAM', mo_ta='Chậm 30% 3 giây')], bk=500)
    pha('BOSS_B102', 1, 10000, 'MOC', [a])
    pha('BOSS_B102', 2, 5000, 'MOC', [a, b], mt='Dưới 50%: hú, cả sân chậm 3 giây')
    # B103 – trận danh dự 1:1
    a = msk('MSK_B103_KIEM', 'THANG', 'Huyền Đạo kiếm khí', 800, 5000, [dmg('EF_B103_KIEM', 140)], tam=400, rong=100)
    b = msk('MSK_B103_LUOT', 'LUOT', 'Lướt kiếm', 700, 8000, [dmg('EF_B103_LUOT', 120)], tam=500, rong=100)
    c = msk('MSK_B103_KHIEN', 'BUFF', 'Huyền Đạo hộ thể', 1000, 20000, [ef('EF_B103_KHIEN', 'SHIELD_MAXHP', 'SELF', gia='1500', ms='6000', buff='BUFF_KHIEN', mo_ta='Khiên 15% HP tối đa 6 giây')])
    pha('BOSS_B103', 1, 10000, 'KIM', [a, b])
    pha('BOSS_B103', 2, 4000, 'KIM', [a, b, c], mt='Dưới 40%: dựng khiên; NPC đồng môn hô hào (chỉ thoại)')
    # B201 – phục kích
    a = msk('MSK_B201_QUAT', 'NON', 'Thiết phiến quét', 900, 6000, [dmg('EF_B201_QUAT', 170)], tam=300, goc=120)
    b = msk('MSK_B201_HOA', 'TRON_DIEM', 'Đằng gia hỏa phù', 1200, 10000, [dmg('EF_B201_HOA', 200), ef('EF_B201_THIEU', 'APPLY_BUFF', 'AREA_ENEMY', ms='4000', buff='BUFF_THIEU', mo_ta='Thiêu 4 giây')], tam=600, bk=150, diem=2)
    obj('OBJ_B201_HOVE', 'LINH_THU', 'BOSS_B201', 600, 2500, 'AI_CAN_CD', 'Hộ vệ Đằng gia', 'Lính áo đỏ cầm đao; 6 con đi cùng xe, mỗi con 6% HP boss, đánh 25% công boss')
    pha('BOSS_B201', 1, 10000, 'HOA', [a], trieu='OBJ_B201_HOVE:6', mt='Đoàn xe đi qua hẻm; xem boss_co_che PHUC_KICH')
    pha('BOSS_B201', 2, 5000, 'HOA', [a, b], mt='Dưới 50%: ném hỏa phù 2 điểm')
    # B202 – đốt quan tài
    a = msk('MSK_B202_VUOT', 'NON', 'Vuốt thi độc', 900, 6000, [dmg('EF_B202_VUOT', 160), ef('EF_B202_DOC', 'APPLY_BUFF', 'AREA_ENEMY', ms='5000', buff='BUFF_DOC_TANG', mo_ta='Độc cộng dồn 5 giây')], tam=250, goc=100)
    b = msk('MSK_B202_THIKHI', 'TRON_DIEM', 'Thi khí bộc phát', 1500, 12000, [dmg('EF_B202_THIKHI', 220)], tam=700, bk=200)
    obj('OBJ_B202_QUANTAI', 'VAT_THE', 'BOSS_B202', 300, 0, '', 'Quan tài đá', 'Vật thể đứng yên, 4 cái; còn cái nào thì boss hồi 1% HP mỗi 3 giây; đánh vỡ = đốt (VFX cháy)')
    obj('OBJ_B202_THIBINH', 'LINH_THU', 'BOSS_B202', 400, 2000, 'AI_CAN_CD', 'Thi binh', 'Xác lính đội mũ sắt gỉ, 4 con mỗi đợt')
    pha('BOSS_B202', 1, 10000, 'THUY', [a], trieu='OBJ_B202_QUANTAI:4', mt='4 quan tài hồi máu cho boss: xem boss_co_che DOT_VAT_THE')
    pha('BOSS_B202', 2, 6000, 'THUY', [a, b], trieu='OBJ_B202_THIBINH:4', mt='Dưới 60%: gọi 4 thi binh')
    pha('BOSS_B202', 3, 3000, 'THUY', [a, b], trieu='OBJ_B202_THIBINH:4', mt='Dưới 30%: gọi thêm 4 thi binh')
    # B203 – nuốt du hồn, hắc phong
    a = msk('MSK_B203_HONTRAO', 'TRON_QUANH', 'Hồn trào', 1200, 8000, [dmg('EF_B203_TRAO', 180)], bk=350)
    b = msk('MSK_B203_HACPHONG', 'THANG', 'Hắc phong', 1500, 20000, [dmg('EF_B203_PHONG', 60), ef('EF_B203_DAY', 'KNOCKBACK', 'AREA_ENEMY', kc='600', mo_ta='Đẩy lùi 6 ô theo hướng gió')], tam=1200, rong=400, mau='#6B4C9A')
    pha('BOSS_B203', 1, 10000, 'THUY', [a, b], mt='Mỗi 30 giây nuốt du hồn quanh 10 ô: xem NUOT_HON')
    pha('BOSS_B203', 2, 4000, 'THUY', [a, b], vao=ef('EF_B203_NO', 'STAT_MOD', 'SELF', gia='3000', chi_so='CAST_SPD', mo_ta='Dưới 40%: tốc đánh +30%'))
    # B204 – tướng phe
    a = msk('MSK_B204_TRAM', 'NON', 'Trảm quân', 1000, 6000, [dmg('EF_B204_TRAM', 200)], tam=300, goc=120)
    b = msk('MSK_B204_HIEULENH', 'TRON_QUANH', 'Hiệu lệnh', 1500, 25000, [ef('EF_B204_HIEU', 'APPLY_BUFF', 'AREA_ALLY', gia='2000', ms='10000', buff='BUFF_CUONG_NO', mo_ta='Lính phe mình +20% công 10 giây')], bk=800, mau='#E8C547')
    pha('BOSS_B204', 1, 10000, 'NONE', [a, b], mt='Hệ theo phe: Hỏa Phần = HOA, Tuyên Vũ = THUY (boss_dat.phe)')
    # B205 – núi lửa
    a = msk('MSK_B205_PHUN', 'TRON_DIEM', 'Núi lửa phun', 1500, 12000, [dmg('EF_B205_PHUN', 250), ef('EF_B205_THIEU', 'APPLY_BUFF', 'AREA_ENEMY', ms='5000', buff='BUFF_THIEU', mo_ta='Thiêu 5 giây')], tam=1500, bk=200, diem=3)
    b = msk('MSK_B205_VUOT', 'NON', 'Vuốt lửa', 1000, 7000, [dmg('EF_B205_VUOT', 220)], tam=400, goc=120)
    c = msk('MSK_B205_PHUN_NHANH', 'TRON_DIEM', 'Núi lửa phun dữ dội', 1200, 8000, ['EF_B205_PHUN', 'EF_B205_THIEU'], tam=1500, bk=200, diem=6)
    pha('BOSS_B205', 1, 10000, 'HOA', [a, b], mt='Phun 3 vòng mỗi 12 giây')
    pha('BOSS_B205', 2, 5000, 'HOA', [c, b], mt='Dưới 50%: 6 vòng mỗi 8 giây')
    # B206 – mắt trận (không đánh, chỉ kênh phá)
    obj('OBJ_B206_TRANLINH', 'LINH_THU', 'BOSS_B206', 500, 0, 'AI_CAN_CD', 'Trận linh canh mắt trận', 'Linh thể đá vàng; 3 con quanh mỗi mắt trận, đánh bằng công quái thường cùng level ×3')
    a = msk('MSK_B206_XUNG', 'TRON_QUANH', 'Trận văn xung kích', 1500, 15000, [ef('EF_B206_DAY', 'KNOCKBACK', 'AREA_ENEMY', kc='400', mo_ta='Đẩy người đang kênh ra 4 ô')], bk=300, mau='#E8C547')
    pha('BOSS_B206', 1, 10000, 'THO', [a], trieu='OBJ_B206_TRANLINH:3', mt='Phá bằng KENH_PHA, không bằng sát thương')
    # B207 – bóng truy sát (không giết được)
    a = msk('MSK_B207_VO', 'TRON_DIEM', 'Bàn tay khói', 1200, 6000, [ef('EF_B207_VO', 'DAMAGE_MAXHP_PCT', 'AREA_ENEMY', gia='2000', mo_ta='Trúng: mất 20% HP tối đa, bỏ qua thủ (xem CHAY_THOAT)'), ef('EF_B207_DAY', 'KNOCKBACK', 'AREA_ENEMY', kc='300', mo_ta='Đẩy lùi 3 ô')], tam=300, bk=150, diem=2)
    pha('BOSS_B207', 1, 10000, 'NONE', [a], mt='Không thể bị đánh; chạy tới khe nứt trong 90 giây')
    # B301 – hút máu dây
    a = msk('MSK_B301_HUYETTRAO', 'NON', 'Huyết trảo', 900, 6000, [dmg('EF_B301_TRAO', 180)], tam=300, goc=90)
    b = msk('MSK_B301_HUTDAY', 'DON', 'Huyết tuyến', 1000, 18000, [ef('EF_B301_HUT', 'DAMAGE', 'TARGET', gia='300', kieu='DOT_MAU', so_lan='6', chu_ky='1000', mo_ta='Hút 3% HP tối đa mỗi giây trong 6 giây, hồi cho boss bằng lượng hút (xem HUT_MAU_DAY)')], tam=1000)
    c = msk('MSK_B301_HUYETTRAN', 'TRON_QUANH', 'Huyết trận', 2000, 20000, [dmg('EF_B301_TRAN', 260)], bk=600)
    obj('OBJ_B301_COT', 'VAT_THE', 'BOSS_B301', 400, 0, '', 'Cột huyết trận', '4 cột; mỗi cột còn đứng thì Huyết tuyến hồi boss thêm 25%')
    pha('BOSS_B301', 1, 10000, 'HOA', [a, b], trieu='OBJ_B301_COT:4')
    pha('BOSS_B301', 2, 5000, 'HOA', [a, b, c], mt='Dưới 50%: huyết trận cả sân, cảnh báo 2 giây – chạy ra mép')
    # B302 – kiếm linh, thu phục
    a = msk('MSK_B302_KIEMVU', 'TRON_DIEM', 'Kiếm vũ', 1200, 9000, [dmg('EF_B302_VU', 160)], tam=800, bk=100, diem=6)
    b = msk('MSK_B302_XUYEN', 'THANG', 'Kiếm xuyên tâm', 1000, 8000, [dmg('EF_B302_XUYEN', 240)], tam=900, rong=120)
    c = msk('MSK_B302_CHUI', 'TRON_QUANH', 'Mắng chửi (choáng)', 1500, 25000, [ef('EF_B302_CHOANG', 'APPLY_BUFF', 'AREA_ENEMY', ms='1500', buff='BUFF_CHOANG', mo_ta='Choáng 1,5 giây – kiếm linh mắng người chơi (thoại hài, dong_hanh_loi)')], bk=400, mau='#E8C547')
    pha('BOSS_B302', 1, 10000, 'KIM', [a, b])
    pha('BOSS_B302', 2, 5000, 'KIM', [a, b, c], mt='Dưới 50%: vừa đánh vừa chửi; ≤ 5% HP thì dừng: THU_PHUC')
    # B303 – sóng dâng
    a = msk('MSK_B303_DINHBA', 'THANG', 'Đinh ba xuyên', 1000, 7000, [dmg('EF_B303_DINH', 230)], tam=900, rong=150)
    b = msk('MSK_B303_SONG', 'TRON_QUANH', 'Sóng cuộn', 1500, 14000, [dmg('EF_B303_SONG', 150), ef('EF_B303_KEO', 'PULL', 'AREA_ENEMY', kc='300', mo_ta='Kéo vào tâm 3 ô')], bk=600, mau='#3FA9F5')
    pha('BOSS_B303', 1, 10000, 'THUY', [a, b], mt='Sân đảo bán kính 18 ô')
    pha('BOSS_B303', 2, 6600, 'THUY', [a, b], mt='Sóng dâng: sân còn 12 ô (SONG_DANG)')
    pha('BOSS_B303', 3, 3300, 'THUY', [a, b], mt='Sóng dâng: sân còn 8 ô')
    # B304 – truy sát
    a = msk('MSK_B304_MATHU', 'TRON_DIEM', 'Bát cực ma thủ', 2000, 20000, [ef('EF_B304_MATHU', 'DAMAGE_MAXHP_PCT', 'AREA_ENEMY', gia='4000', mo_ta='Trúng: mất 40% HP tối đa, bỏ qua thủ (xem TRUY_SAT)')], tam=0, bk=250, diem=1)
    pha('BOSS_B304', 1, 10000, 'NONE', [a], mt='Hiện ở vị trí người bị truy mỗi 20 phút; xem TRUY_SAT')
    # B305 – ô sụp
    a = msk('MSK_B305_DAM', 'TRON_QUANH', 'Thạch quyền', 1000, 7000, [dmg('EF_B305_DAM', 200)], bk=300)
    b = msk('MSK_B305_NEM', 'TRON_DIEM', 'Ném tảng đất', 1500, 10000, [dmg('EF_B305_NEM', 220)], tam=1000, bk=150, diem=3)
    pha('BOSS_B305', 1, 10000, 'THO', [a, b], mt='Ô sụp mỗi 10 giây (O_SUP)')
    pha('BOSS_B305', 2, 5000, 'THO', [a, b], vao=ef('EF_B305_GIAP', 'APPLY_BUFF', 'SELF', gia='5000', ms='10000', buff='BUFF_TIEN_GIAP_BOSS', mo_ta='Giáp đất giảm 50% sát thương 10 giây'), mt='Dưới 50%: ô sụp mỗi 6 giây')
    # B306 – mê cung
    a = msk('MSK_B306_KIM', 'TRON_DIEM', 'Trận kỳ phi kiếm', 1200, 8000, [dmg('EF_B306_KIM', 180)], tam=1200, bk=120, diem=4)
    b = msk('MSK_B306_PHONG', 'TRON_QUANH', 'Phong cấm', 1500, 16000, [ef('EF_B306_TROI', 'APPLY_BUFF', 'AREA_ENEMY', ms='2000', buff='BUFF_TROI', mo_ta='Trói 2 giây')], bk=400, mau='#E8C547')
    obj('OBJ_B306_TRANNHAN', 'VAT_THE', 'BOSS_B306', 500, 0, '', 'Trận nhãn', '4 trận nhãn ở 4 góc mê cung; còn trận nhãn thì trận linh miễn sát thương')
    pha('BOSS_B306', 1, 10000, 'KIM', [a], trieu='OBJ_B306_TRANNHAN:4', vao=ef('EF_B306_MIEN', 'APPLY_BUFF', 'SELF', ms='3600000', buff='BUFF_BAY_MIEN', mo_ta='Miễn sát thương tới khi 4 trận nhãn vỡ (ME_CUNG)'))
    pha('BOSS_B306', 2, 6000, 'KIM', [a, b])
    pha('BOSS_B306', 3, 3000, 'KIM', [a, b], mt='Dưới 30%: màn cấm chế đổi mỗi 10 giây thay vì 20')


# ===================== Cơ chế riêng (boss_co_che.csv) =====================
CO_CHE = [
 ('BOSS_B101', 'DANH_DAN', 'thua_mat_bp=5000', 'Thua: mất 50% số đan nhiệm vụ đang giữ (không mất đồ khác); thắng: lấy lại đủ + thưởng'),
 ('BOSS_B102', 'QUA_DEU', 'nguong_st_bp=50;chu_ky_phut=15;bao_truoc_giay=30', 'Xuất hiện mỗi 15 phút ở MAP_102 (24,20); tiếng hú báo trước 30 giây; ai gây ≥ 0,5% HP boss đều nhận rương'),
 ('BOSS_B103', 'DANH_DU', 'thua_mat=0', '1 đấu 1 trong vòng tròn 8 ô; thua không mất gì, đánh lại ngay; NPC đồng môn đứng xem, nói theo pha'),
 ('BOSS_B201', 'PHUC_KICH', 'bui_ban_kinh=150;phat_hien_o=600;don_dau_bp=5000;don_dau_ms=10000;bao_dong_cong_bp=2000', 'Nấp trong bụi (đứng trong OBJ_911_BUI_NAP) thì đoàn xe không thấy. Đòn đầu từ bụi: +50% sát thương 10 giây và hộ vệ choáng 2 giây. Bị phát hiện (đứng ngoài bụi trong 6 ô khi xe tới): báo động, boss +20% công cả trận'),
 ('BOSS_B202', 'DOT_VAT_THE', 'obj=OBJ_B202_QUANTAI;hoi_bp=100;chu_ky_ms=3000', 'Mỗi quan tài còn nguyên: boss hồi 1% HP mỗi 3 giây (cộng dồn). Đánh vỡ quan tài = đốt (VFX cháy 4 frame)'),
 ('BOSS_B203', 'NUOT_HON', 'chu_ky_ms=30000;ban_kinh_o=10;mob=MOB_DUHON;cong_moi_con_bp=300;toi_da_tang=10', 'Mỗi 30 giây nuốt mọi Du Hồn trong 10 ô: mỗi con +3% công (tối đa 10 tầng, mất khi rời chiến). Người chơi diệt du hồn quanh hang để ngăn'),
 ('BOSS_B203', 'DAY_RA', 'mskill=MSK_B203_HACPHONG;chu_ky_ms=20000', 'Hắc phong đẩy lùi theo hướng; rơi khỏi đảo đá = về doanh trại phe, không chết'),
 ('BOSS_B204', 'PHE', 'phe=HOA_PHAN|TUYEN_VU;thuong_phe=RUONG_PHE;buff_phe_bp=1000;buff_phe_gio=2', 'Mỗi phe một tướng ở doanh trại mình. Phe nào hạ tướng phe kia: cả phe (mọi người cùng phe trên server, kể cả không online) +10% tu vi treo 2 giờ; người tham gia nhận rương phe'),
 ('BOSS_B205', 'NUI_LUA', 'chu_ky_ms=12000;chu_ky_pha2_ms=8000', 'Nhịp phun cố định: người chơi học nhịp để né. Rơi trứng Thú Hỏa Phần (rương Vàng 3%)'),
 ('BOSS_B206', 'KENH_PHA', 'so_mat=5;kenh_ms=3000;moi_lan_bp=2000;thoi_han_phut=20;khoa_truyen_tong_phut=60', '5 mắt trận ở MAP_201–204 + MAP_002 (boss_dat). Đứng trong vòng mắt trận 3 giây không bị ngắt (bị đánh hoặc di chuyển là ngắt) thì mắt trận mất 20%. Hết 20 phút còn mắt trận: Truyền Tống Trận Hằng Nhạc Trấn tắt 60 phút'),
 ('BOSS_B207', 'CHAY_THOAT', 'thoi_han_giay=90;trung_mat_hp_bp=2000;dich=NPC_KHENUT_201', 'Cảnh riêng của nhiệm vụ: chạy từ cổng Nam MAP_201 tới khe nứt trong 90 giây; bóng lão tổ đuổi theo, đòn trúng mất 20% HP. Chết hoặc hết giờ: làm lại từ đầu, không mất gì'),
 ('BOSS_B301', 'HUT_MAU_DAY', 'cat_day_dung_giua=1;boss_choang_ms=3000;cot_tang_bp=2500', 'Huyết tuyến nối boss → 1 người 6 giây. Đồng đội đứng chắn giữa dây thì dây đứt, boss choáng 3 giây. Mỗi cột huyết trận còn đứng: lượng hồi +25%'),
 ('BOSS_B302', 'THU_PHUC', 'nguong_bp=500;kenh_ms=5000;pet=PET_KHILINH;chi_quest=QST_L2_12', 'HP ≤ 5%: boss ngừng đánh, hiện nút "Thu phục" cho người đang làm QST_L2_12 (kênh 5 giây). Người khác trong đội nhận rương thường. Thu phục xong: nhận khí linh (PET_KHILINH)'),
 ('BOSS_B303', 'SONG_DANG', 'ban_kinh_o=18|12|8;ngoai_vong_hp_bp=500', 'Sân đảo thu hẹp theo pha; đứng ngoài vòng mất 5% HP mỗi giây (nước biển)'),
 ('BOSS_B304', 'TRUY_SAT', 'thoi_han_phut=100;chu_ky_phut=20;muc_tieu=sat_khi_cao_nhat;level_min=22;map=MAP_301|MAP_302|MAP_303|MAP_304;thuong_song_lt_gio=4;thuong_ha_lt_gio=2', 'Đầu sự kiện chọn người có sát khí cao nhất đang online ở 4 map Kết Đan (≥ lv 22). Tên người đó hiện trên bản đồ cho mọi người. Mỗi 20 phút Ma Quân hiện ở chỗ người đó tung 1 đòn (cảnh báo 2 giây). Sống đủ 100 phút: nhận LT bằng 4 giờ cày + danh hiệu. Ai hạ người bị truy: nhận LT 2 giờ cày, không tính sát khí'),
 ('BOSS_B305', 'O_SUP', 'luoi=6x6;so_o=6;canh_bao_ms=2000;chu_ky_ms=10000|6000;roi_mat_hp_bp=3000', 'Sàn 6×6 ô; mỗi chu kỳ 6 ô ngẫu nhiên nứt (cảnh báo 2 giây) rồi sụp; ai đứng trên rơi xuống mất 30% HP, đưa về ô an toàn gần nhất. Ô sụp liền lại sau 15 giây'),
 ('BOSS_B306', 'ME_CUNG', 'vong=5;doi_man_ms=20000|10000;tran_nhan=4;thuong=ITM_CAMCHE_TANTHIEN', 'Mê cung 5 vòng màn cấm chế, màn đổi chỗ mỗi 20 giây. 4 trận nhãn ở 4 góc; còn trận nhãn thì trận linh miễn sát thương. Qua lần đầu: nhận Cấm Chế Tàn Thiên (+1 cấp khởi đầu khi mở hệ đạo Cấm Chế ở Anh Biến)'),
]

# ===================== Chỗ đặt + lịch (boss_dat.csv) =====================
DAT = [
 # boss, stt, map, x, y, kieu, act, so_min, so_max, luot, phe, ghi_chu
 ('BOSS_B101', 1, 'MAP_910', 20, 12, 'PHO_BAN', 'ACT_PB_B101', 1, 1, '1 lần theo nhiệm vụ QST_TT_10', '', 'Cảnh riêng 1 người'),
 ('BOSS_B102', 1, 'MAP_102', 24, 20, 'LICH', 'ACT_B102', 1, 100, 'Không giới hạn', '', 'Bãi trống giữa tầng 1 (thiết kế map lớp 1 §6)'),
 ('BOSS_B103', 1, 'MAP_104', 44, 10, 'NHIEM_VU', 'ACT_B103', 1, 1, '1 lần theo nhiệm vụ cuối Ngưng Khí', '', 'Sân đá đỉnh hẻm (thiết kế map lớp 1 §8)'),
 ('BOSS_B201', 1, 'MAP_911', 20, 15, 'PHO_BAN', 'ACT_PB_B201', 1, 3, '2 lượt/ngày (lượt nhiệm vụ không tính)', '', 'Đoàn xe đi từ (0,15) sang (39,15)'),
 ('BOSS_B202', 1, 'MAP_912', 20, 10, 'PHO_BAN', 'ACT_PB_B202', 2, 5, '2 lượt/ngày', '', 'Sảnh thi vương; 4 quan tài ở (12,8) (28,8) (12,22) (28,22)'),
 ('BOSS_B203', 1, 'MAP_802', 32, 22, 'LICH', 'ACT_VUCNGOAI_DUHON', 5, 60, 'Mỗi người 1 rương/lượt', '', 'Hang Du Hồn Vương ở đài trung tâm'),
 ('BOSS_B204', 1, 'MAP_802', 6, 24, 'LICH', 'ACT_VUCNGOAI_TUONG', 10, 100, '1 lượt/tuần', 'HOA_PHAN', 'Tướng phe Hỏa Phần trong doanh trại Tây'),
 ('BOSS_B204', 2, 'MAP_802', 58, 24, 'LICH', 'ACT_VUCNGOAI_TUONG', 10, 100, '1 lượt/tuần', 'TUYEN_VU', 'Tướng phe Tuyên Vũ trong doanh trại Đông'),
 ('BOSS_B205', 1, 'MAP_920', 24, 14, 'LICH', 'ACT_HOATHU', 10, 100, '2 lượt/ngày', '', 'Miệng núi lửa; người vào từ vành Nam (24,32)'),
 ('BOSS_B206', 1, 'MAP_202', 32, 24, 'SU_KIEN', 'ACT_TOAQUOC', 1, 100, '1 lượt/tuần', '', 'Mắt trận 1 – ngã ba đá xanh'),
 ('BOSS_B206', 2, 'MAP_203', 30, 20, 'SU_KIEN', 'ACT_TOAQUOC', 1, 100, '1 lượt/tuần', '', 'Mắt trận 2 – trạm gác Đằng gia'),
 ('BOSS_B206', 3, 'MAP_204', 26, 26, 'SU_KIEN', 'ACT_TOAQUOC', 1, 100, '1 lượt/tuần', '', 'Mắt trận 3 – bia Thi Âm'),
 ('BOSS_B206', 4, 'MAP_201', 22, 22, 'SU_KIEN', 'ACT_TOAQUOC', 1, 100, '1 lượt/tuần', '', 'Mắt trận 4 – đầu cầu treo Tây'),
 ('BOSS_B206', 5, 'MAP_002', 24, 24, 'SU_KIEN', 'ACT_TOAQUOC', 1, 100, '1 lượt/tuần', '', 'Mắt trận 5 – cạnh Truyền Tống Trận Hằng Nhạc Trấn (vùng an toàn vẫn đặt được vì không có PK)'),
 ('BOSS_B207', 1, 'MAP_201', 30, 40, 'NHIEM_VU', 'ACT_B207', 1, 1, '1 lần theo nhiệm vụ QST_L2_05', '', 'Cảnh riêng: xuất phát cổng Nam, đích NPC_KHENUT_201 (42,8)'),
 ('BOSS_B301', 1, 'MAP_913', 20, 15, 'PHO_BAN', 'ACT_PB_B301', 2, 5, '2 lượt/ngày', '', '4 cột huyết trận (10,8) (30,8) (10,22) (30,22)'),
 ('BOSS_B302', 1, 'MAP_914', 20, 12, 'PHO_BAN', 'ACT_PB_B302', 2, 5, '2 lượt/ngày', '', 'Bệ kiếm lớn giữa thung'),
 ('BOSS_B303', 1, 'MAP_304', 32, 24, 'LICH', 'ACT_HAIYEU', 10, 100, '2 lượt/ngày', '', 'Đảo giữa vịnh, miếu hải yêu'),
 ('BOSS_B304', 1, 'MAP_304', 0, 0, 'THEO_NGUOI', 'ACT_TRUYSAT', 1, 100, '1 lượt/tuần', '', 'Hiện ở chỗ người bị truy (x,y = 0: theo người)'),
 ('BOSS_B305', 1, 'MAP_921', 24, 24, 'PHO_BAN', 'ACT_PB_B305', 2, 5, '1 lượt/ngày', '', 'Sàn ô 6×6 giữa map'),
 ('BOSS_B306', 1, 'MAP_922', 24, 24, 'PHO_BAN', 'ACT_PB_B306', 2, 5, '1 lượt/ngày', '', 'Đài tâm; trận nhãn (6,6) (42,6) (6,42) (42,42)'),
]

# ===================== Hoạt động =====================
ACT = [
 ('ACT_PB_B101', 5, 'Theo nhiệm vụ', 'Một mình (cảnh riêng)', '1 lần (thua làm lại)', 'Đan nhiệm vụ, tu vi', 'NPC_PB_910', 'Đan phòng hậu viện'),
 ('ACT_B103', 9, 'Theo nhiệm vụ', 'Một mình (1 đấu 1, cảnh riêng)', '1 lần (thua đánh lại ngay)', 'Tu vi, đá cường hóa', '', 'Trận danh dự'),
 ('ACT_B207', 16, 'Theo nhiệm vụ', 'Một mình (cảnh riêng)', '1 lần (thua làm lại)', 'Mở Vực Ngoại', 'NPC_KHENUT_201', 'Thoát Quyết Minh'),
 ('ACT_B102', 3, 'Mỗi 15 phút, 8h–23h', 'Tự do', 'Không giới hạn', 'Rương tân thủ cho mọi người gây ≥ 0,5% HP', '', 'Yêu lang Hậu Sơn'),
 ('ACT_PB_B201', 15, 'Cả ngày', 'Một mình/đội 1–3', '2 lượt', 'Rương phó bản, tu vi', 'NPC_PB_911', 'Phục kích Đằng gia'),
 ('ACT_PB_B202', 17, 'Cả ngày', 'Đội 2–5', '2 lượt', 'Rương phó bản, hồn phách', 'NPC_PB_912', 'Thi Âm cổ mộ'),
 ('ACT_VUCNGOAI', 15, 'Cả ngày', 'Tự do theo phe', '—', 'Du hồn tinh, xác pháp bảo, tu vi ×1,2', 'NPC_KHENUT_201', 'Vực Ngoại Chiến Trường'),
 ('ACT_VUCNGOAI_DUHON', 16, '10h, 13h, 16h, 19h, 22h (15 phút)', 'Cả map (2 phe)', '5 lượt', 'Rương theo sát thương', 'NPC_KHENUT_201', 'Du Hồn Vương'),
 ('ACT_VUCNGOAI_TUONG', 16, 'Chủ nhật 20h (30 phút)', 'Theo phe', '1 lượt/tuần', 'Rương phe; phe thắng +10% tu vi treo 2 giờ', 'NPC_VUCNGOAI_002', 'Tướng quân hai phe'),
 ('ACT_HOATHU', 16, '12h00, 20h00 (15 phút)', 'Cả server', '2 lượt', 'Rương theo hạng sát thương; trứng Thú Hỏa Phần', 'NPC_HOAPHAN_002', 'Hỏa Thú lão tổ'),
 ('ACT_TOAQUOC', 16, 'Thứ Năm 20h (20 phút)', 'Cả server', '1 lượt/tuần', 'Rương phá trận; thất bại: khóa truyền tống 60 phút', '', 'Tỏa Quốc Đại Trận'),
 ('ACT_PB_B301', 20, 'Cả ngày', 'Đội 2–5', '2 lượt', 'Rương phó bản, yêu hạch cấp 3', 'NPC_PB_913', 'Đấu Tà ma điện'),
 ('ACT_PB_B302', 23, 'Cả ngày', 'Đội 2–5', '2 lượt', 'Rương phó bản; lần nhiệm vụ: khí linh', 'NPC_PB_914', 'Kiếm mộ cốc'),
 ('ACT_HAIYEU', 26, '14h00, 18h30 (15 phút)', 'Cả server', '2 lượt', 'Rương theo hạng sát thương', '', 'Đảo chủ hải yêu'),
 ('ACT_TRUYSAT', 22, 'Thứ Bảy 20h (100 phút)', 'Cả server', '1 lượt/tuần', 'Người bị truy sống: 4 giờ LT + danh hiệu; người hạ: 2 giờ LT', '', 'Vạn Ma truy sát lệnh'),
 ('ACT_PB_B305', 25, 'Cả ngày', 'Đội 2–5', '1 lượt', 'Băng tinh ký ức (lần đầu), yêu hạch', 'NPC_COTHAN_304', 'Thổ Hành Chi Địa'),
 ('ACT_PB_B306', 26, 'Cả ngày', 'Đội 2–5', '1 lượt', 'Cấm Chế Tàn Thiên (lần đầu), trận kỳ', 'NPC_COTHAN_304', 'Cấm Chế Sơn'),
]

# ===================== Vật phẩm mới + đồ rơi =====================
ITEM_COLS = L.cot('item.csv')
ITEMS = [
 ('ITM_TRUNG_HOAPHAN', 'Trứng Thú Hỏa Phần', 'LINH_THU', 3, 2, 'GD', 'Ấp ở ổ trứng động phủ (6 giờ) → PET_HOAPHAN'),
 ('ITM_DUHON_TINH', 'Du Hồn Tinh', 'NGUYEN_LIEU', 2, 2, 'GD', 'Rơi ở Vực Ngoại; nộp Sứ Giả Chiến Trường đổi đồ phe, hoặc luyện đan Thần Thức'),
 ('ITM_XAC_PHAP_BAO', 'Xác pháp bảo vỡ', 'NGUYEN_LIEU', 2, 2, 'GD', 'Nhặt ở Vực Ngoại; nguyên liệu luyện khí'),
 ('ITM_BANGTINH_KYUC', 'Băng tinh ký ức', 'DAC_BIET', 4, 3, 'KHOA', 'Mảnh truyện Cổ Thần; sưu tầm (94 khối ở lớp 3); khối đầu từ B305'),
 ('ITM_CAMCHE_TANTHIEN', 'Cấm Chế Tàn Thiên', 'DAC_BIET', 4, 3, 'KHOA', 'Qua B306 lần đầu; khi mở hệ đạo Cấm Chế (Anh Biến) được +1 cấp khởi đầu'),
 ('ITM_KHILINH_AN', 'Khí Linh Ấn', 'DAC_BIET', 4, 3, 'KHOA', 'Thu phục B302; dùng để nhận khí linh PET_KHILINH'),
 ('ITM_LENH_PHE', 'Lệnh bài phe', 'CHUC_NANG', 2, 2, 'KHOA', 'Chọn phe Hỏa Phần / Tuyên Vũ ở Vực Ngoại; đổi phe 1 lần/tuần'),
]
CHEST = {  # boss: [(pool, item, ti_le_bp, min, max)]
 'BOSS_B101': [('POOL_B101', 'PIL_HP_1', 10000, 5, 5), ('POOL_B101', 'CUR_LT_KHOA', 10000, 200, 300)],
 'BOSS_B102': [('POOL_B102', 'CUR_LT_KHOA', 10000, 100, 200), ('POOL_B102', 'STN_CH_01', 5000, 1, 2), ('POOL_B102', 'MAT_HACH_1', 3000, 1, 1)],
 'BOSS_B103': [('POOL_B103', 'CUR_LT_KHOA', 10000, 300, 400), ('POOL_B103', 'STN_CH_02', 10000, 1, 2)],
 'BOSS_B201': [('POOL_B201', 'CUR_LT_KHOA', 10000, 600, 900), ('POOL_B201', 'STN_CH_03', 10000, 1, 2), ('POOL_B201', 'MAT_HACH_2', 5000, 1, 2)],
 'BOSS_B202': [('POOL_B202', 'CUR_LT_KHOA', 10000, 800, 1200), ('POOL_B202', 'ITM_HONPHACH_1', 10000, 1, 2), ('POOL_B202', 'MAT_HACH_2', 8000, 1, 2)],
 'BOSS_B203': [('POOL_B203', 'ITM_DUHON_TINH', 10000, 3, 6), ('POOL_B203', 'ITM_XAC_PHAP_BAO', 5000, 1, 2), ('POOL_B203', 'CUR_LT_KHOA', 10000, 600, 1000)],
 'BOSS_B204': [('POOL_B204', 'ITM_DUHON_TINH', 10000, 5, 10), ('POOL_B204', 'CUR_LT_KHOA', 10000, 1200, 1800)],
 'BOSS_B205': [('POOL_B205', 'CUR_LT_KHOA', 10000, 1600, 2400), ('POOL_B205', 'ITM_HONPHACH_1', 10000, 1, 2), ('POOL_B205', 'ITM_TRUNG_HOAPHAN', 300, 1, 1)],
 'BOSS_B206': [('POOL_B206', 'CUR_LT_KHOA', 10000, 800, 1200), ('POOL_B206', 'STN_CH_04', 5000, 1, 1)],
 'BOSS_B301': [('POOL_B301', 'CUR_LT_KHOA', 10000, 2000, 3000), ('POOL_B301', 'MAT_HACH_3', 10000, 1, 2), ('POOL_B301', 'ITM_HONPHACH_1', 6000, 1, 2)],
 'BOSS_B302': [('POOL_B302', 'CUR_LT_KHOA', 10000, 2000, 3000), ('POOL_B302', 'MAT_HACH_3', 10000, 1, 2), ('POOL_B302', 'STN_CH_05', 5000, 1, 1)],
 'BOSS_B303': [('POOL_B303', 'CUR_LT_KHOA', 10000, 4000, 6000), ('POOL_B303', 'ITM_HONPHACH_2', 5000, 1, 1), ('POOL_B303', 'MAT_HACH_3', 10000, 2, 3)],
 'BOSS_B305': [('POOL_B305', 'MAT_HACH_3', 10000, 2, 3), ('POOL_B305', 'CUR_LT_KHOA', 10000, 2000, 3000)],
 'BOSS_B306': [('POOL_B306', 'ITM_TRANKY', 10000, 1, 2), ('POOL_B306', 'MAT_HACH_3', 10000, 2, 3), ('POOL_B306', 'CUR_LT_KHOA', 10000, 2000, 3000)],
}
LT_GQD = {1: 300, 2: 800, 3: 2000}
REALM_OF = lambda lv: 1 if lv <= 9 else 2 if lv <= 18 else 3


def chay():
    thiet_ke()
    s = L.schema()
    L.them_enum(s, 'BOSS_LOAI', ['KHIEU_CHIEN', 'SONG_SOT', 'TRUY_THUONG'])
    L.them_enum(s, 'EFFECT_LOAI', ['DAMAGE_MAXHP_PCT'])
    L.bang(s, 'boss_dat', 'boss_dat.csv', None, 'v12: chỗ đặt, kiểu xuất hiện, lịch của boss truyện (Q108)', [
        ('boss_id', 'ref:boss', ''), ('stt', 'int', 'Một boss nhiều chỗ (mắt trận, 2 tướng)'), ('map_id', 'ref:map', ''), ('x', 'int', 'Ô; 0 = theo người'), ('y', 'int', ''),
        ('kieu', 'str', 'CO_DINH / LICH / PHO_BAN / NHIEM_VU / SU_KIEN / THEO_NGUOI'), ('act_id', 'str?', 'activity.csv'), ('so_nguoi_min', 'int', ''), ('so_nguoi_max', 'int', ''),
        ('luot', 'text', ''), ('phe', 'str?', 'HOA_PHAN / TUYEN_VU'), ('_ghi_chu', 'text', '')])
    L.bang(s, 'boss_co_che', 'boss_co_che.csv', None, 'v12: cơ chế riêng của boss ngoài pha/chiêu – mỗi mã là 1 module server (thiet_ke_lop2.md §4)', [
        ('boss_id', 'ref:boss', ''), ('ma', 'str', 'Mã module: DANH_DAN, QUA_DEU, DANH_DU, PHUC_KICH, DOT_VAT_THE, NUOT_HON, DAY_RA, PHE, NUI_LUA, KENH_PHA, CHAY_THOAT, HUT_MAU_DAY, THU_PHUC, SONG_DANG, TRUY_SAT, O_SUP, ME_CUNG'),
        ('tham_so', 'str', 'khóa=giá trị; nhiều giá trị theo pha cách bằng |'), ('_mo_ta', 'text', '')])
    L.ghi_schema(s)
    # boss.csv
    rows = [dict(boss_id=a, loai_boss=b, level=str(c), he=d, map_id=e, hp_bp=str(f), cong_bp=str(g), thu_bp='15000',
                 cuong_no_sau_ms=str(h or ''), cuong_no_bp_moi_phut=str(i or ''), reset_khong_ai_ms=str(j), ai_profile='AI_BOSS', trang_thai='DUYET', _ten=k, _ngoai_hinh=l)
            for a, b, c, d, e, f, g, h, i, j, k, l in BOSS]
    L.gop('boss.csv', rows, ('boss_id',))
    ids = {r[0] for r in BOSS}
    L.xoa_theo('boss_phase.csv', lambda r: r['boss_id'] in ids)
    L.ghi('boss_phase.csv', L.doc('boss_phase.csv') + PHA)
    L.gop('mob_skill.csv', MSK, ('mskill_id',))
    L.gop('effect.csv', EF, ('effect_id',))
    L.gop('boss_object.csv', OBJ, ('obj_id',))
    L.ghi('boss_co_che.csv', [dict(boss_id=a, ma=b, tham_so=c, _mo_ta=d) for a, b, c, d in CO_CHE], ['boss_id', 'ma', 'tham_so', '_mo_ta'])
    L.ghi('boss_dat.csv', [dict(boss_id=a, stt=str(b), map_id=c, x=str(d), y=str(e), kieu=f, act_id=g, so_nguoi_min=str(h), so_nguoi_max=str(i), luot=j, phe=k, _ghi_chu=l)
                           for a, b, c, d, e, f, g, h, i, j, k, l in DAT], ['boss_id', 'stt', 'map_id', 'x', 'y', 'kieu', 'act_id', 'so_nguoi_min', 'so_nguoi_max', 'luot', 'phe', '_ghi_chu'])
    # boss_v11 trỏ chỉ số về chính nó
    bv = L.doc('boss_v11.csv')
    for r in bv:
        if r['boss_id'] in ids: r['khuon_chi_so'] = r['boss_id']
    L.ghi('boss_v11.csv', bv)
    # activity
    L.gop('activity.csv', [dict(act_id=a, level_mo=str(b), khung_gio=c, hinh_thuc=d, luot=e, thuong=f, npc=g, _ten=h) for a, b, c, d, e, f, g, h in ACT], ('act_id',))
    # item + cờ giao dịch
    it = []
    for i, ten, loai, pham, cg, khoa, _ in ITEMS:
        r = {c: '' for c in ITEM_COLS}
        r.update(item_id=i, ten=ten, loai=loai, pham=str(pham), canh_gioi_yc=str(cg), stack_max='999' if loai == 'NGUYEN_LIEU' else '99', khoa='KHONG' if khoa == 'GD' else 'CO',
                 ban_npc='0', vut_duoc='1' if khoa == 'GD' else '0', kieu_han='VINH_VIEN', icon='ICO_' + i)
        it.append(r)
    L.gop('item.csv', it, ('item_id',))
    # drop pool
    L.xoa_theo('drop_pool.csv', lambda r: r['pool_id'].startswith('POOL_B') and r['pool_id'][6:9].isdigit())
    dp = L.doc('drop_pool.csv')
    for b, ds in CHEST.items():
        for pool, item, tl, a, c in ds:
            dp.append(dict(pool_id=pool, item_id=item, ti_le_bp=str(tl), sl_min=str(a), sl_max=str(c), dieu_kien='BOSS=' + b, ghi_chu='v12 Q108'))
    L.ghi('drop_pool.csv', dp)
    # nguồn + nơi dùng vật phẩm mới
    src = [('ITM_TRUNG_HOAPHAN', 'DROP', 'POOL_B205', 'Rương boss Hỏa Thú 3%'), ('ITM_DUHON_TINH', 'DROP', 'POOL_B203', 'Du Hồn Vương 3–6'),
           ('ITM_DUHON_TINH', 'DROP', 'POOL_B204', 'Tướng phe 5–10'), ('ITM_DUHON_TINH', 'ACTIVITY', 'ACT_VUCNGOAI', 'Du Hồn ở Vực Ngoại rơi 20%'),
           ('ITM_XAC_PHAP_BAO', 'DROP', 'POOL_B203', 'Du Hồn Vương 50%'), ('ITM_XAC_PHAP_BAO', 'GATHER', 'OBJ_802_XAC_PHAP_BAO', 'Nhặt ở xác pháp bảo cắm đá, 1 lần/30 phút mỗi điểm'),
           ('ITM_BANGTINH_KYUC', 'QUEST', 'QST_L2_14', 'Qua Thổ Hành Chi Địa lần đầu'), ('ITM_CAMCHE_TANTHIEN', 'QUEST', 'QST_L2_15', 'Qua Cấm Chế Sơn lần đầu'),
           ('ITM_KHILINH_AN', 'QUEST', 'QST_L2_12', 'Thu phục kiếm linh B302'), ('ITM_LENH_PHE', 'QUEST', 'QST_L2_06', 'Vào Vực Ngoại lần đầu, chọn phe'),
           ('ITM_LENH_PHE', 'SHOP', 'SHOP_PHE', 'Đổi phe: 50 Du Hồn Tinh')]
    use = [('ITM_TRUNG_HOAPHAN', 'CONSUME', 'PET_HOAPHAN', 'Ấp ở ổ trứng động phủ 6 giờ'), ('ITM_DUHON_TINH', 'EXCHANGE', 'SHOP_PHE', 'Tiền đổi đồ phe'),
           ('ITM_DUHON_TINH', 'CRAFT_INPUT', 'RC_DUHON_HONPHACH', '×5 → 1 Hồn phách hạ phẩm (luyện đan)'), ('ITM_XAC_PHAP_BAO', 'CRAFT_INPUT', 'RC_XAC_PHAP_BAO', '×3 → đá cường hóa cấp 4 (luyện khí)'),
           ('ITM_BANGTINH_KYUC', 'COLLECT', 'BO_BANGTINH', 'Sưu tầm băng tinh (lớp 3: 94 khối)'), ('ITM_CAMCHE_TANTHIEN', 'UNLOCK', 'FEAT_DAO_CAMCHE', '+1 cấp khởi đầu hệ Cấm Chế'),
           ('ITM_KHILINH_AN', 'UNLOCK', 'PET_KHILINH', 'Nhận khí linh'), ('ITM_LENH_PHE', 'UNLOCK', 'ACT_VUCNGOAI', 'Mang lệnh = thuộc phe')]
    L.gop('item_source.csv', [dict(item_id=a, loai_nguon=b, ma_nguon=c, chi_tiet=d) for a, b, c, d in src], ('item_id', 'loai_nguon', 'ma_nguon'))
    L.gop('item_use.csv', [dict(item_id=a, loai_dung=b, ma_dich=c, chi_tiet=d) for a, b, c, d in use], ('item_id', 'loai_dung', 'ma_dich'))
    sc = L.cot('shop.csv')
    sh = [dict(zip(sc, ['SHOP_PHE', 'ITM_LENH_PHE', '50', 'ITM_DUHON_TINH', '2', 'TUAN', '1', '', '', '0'])),
          dict(zip(sc, ['SHOP_PHE', 'STN_CH_04', '20', 'ITM_DUHON_TINH', '2', 'NGAY', '5', '', '', '0'])),
          dict(zip(sc, ['SHOP_PHE', 'ITM_HONPHACH_1', '30', 'ITM_DUHON_TINH', '2', 'NGAY', '3', '', '', '0']))]
    L.gop('shop.csv', sh, ('shop_id', 'item_id'))
    rc = L.cot('recipe.csv')
    L.gop('recipe.csv', [dict(zip(rc, ['RC_DUHON_HONPHACH', 'LUYEN_DAN', 'ITM_HONPHACH_1', '1', 'ITM_DUHON_TINH:5', '3', '8000', '5', '20'])),
                         dict(zip(rc, ['RC_XAC_PHAP_BAO', 'LUYEN_KHI', 'STN_CH_04', '1', 'ITM_XAC_PHAP_BAO:3', '3', '8000', '5', '20']))], ('recipe_id',))
    # boss_value
    bvr = []
    for a, loai, lv, *_ in BOSS:
        if a not in CHEST: continue
        R = REALM_OF(lv); gio = LT_GQD[R]
        phut = {'PHO_BAN': 10, 'THE_GIOI': 15, 'BI_CANH': 15, 'KHIEU_CHIEN': 3, 'SONG_SOT': 20}.get(loai, 15)
        lt = next((x for x in CHEST[a] if x[1] == 'CUR_LT_KHOA'), None)
        tb = (lt[3] + lt[4]) // 2 if lt else 0
        cay = gio * phut // 60
        bvr.append(dict(boss_id=a, cap=str(lv), lich=next((d[2] for d in ACT if d[0] == next((x[6] for x in DAT if x[0] == a), '')), 'Theo nhiệm vụ'),
                        so_nguoi=next((f'{x[7]}–{x[8]}' for x in DAT if x[0] == a), ''), phut=str(phut), lt_cay_cung_thoi_gian=str(cay), lt_ky_vong_dong=str(tb), lt_ky_vong_vang=str(tb * 2),
                        doc_quyen=', '.join(sorted({x[1] for x in CHEST[a] if not x[1].startswith('CUR_')})), he_so_dang=f'{tb / max(cay, 1):.1f}×',
                        ket_luan='ĐÁNG' if tb >= cay else 'XEM LẠI'))
    bvr.append(dict(boss_id='BOSS_B207', cap='16', lich='Theo nhiệm vụ QST_L2_05', so_nguoi='1', phut='2', lt_cay_cung_thoi_gian='0', lt_ky_vong_dong='0', lt_ky_vong_vang='0',
                    doc_quyen='Mở Vực Ngoại Chiến Trường', he_so_dang='—', ket_luan='ĐÁNG: cảnh truyện bắt buộc, không thưởng tiền'))
    bvr.append(dict(boss_id='BOSS_B304', cap='24', lich='Thứ Bảy 20h (100 phút)', so_nguoi='1 bị truy + cả server', phut='100', lt_cay_cung_thoi_gian=str(2000 * 100 // 60),
                    lt_ky_vong_dong='4000', lt_ky_vong_vang='8000', doc_quyen='Danh hiệu Vạn Ma Bất Diệt (người sống)', he_so_dang='2,4×', ket_luan='ĐÁNG cho người bị truy; người săn 2 giờ LT/lần hạ'))
    L.gop('boss_value.csv', bvr, ('boss_id',))
    # vfx_spec cho chiêu boss mới
    vf = L.doc('vfx_spec.csv'); fc = L.cot('vfx_spec.csv')
    have = {r[fc[0]] for r in vf}
    hinh_vfx = {'TRON_DIEM': 'TRON_TAI_DIEM', 'TRON_QUANH': 'TRON_QUANH', 'THANG': 'DUONG_THANG', 'NON': 'HINH_NON', 'LUOT': 'DUONG_THANG', 'DON': 'DON_MUC_TIEU', 'BUFF': 'QUANH_THAN'}
    for i, h, kt, ten, cb, mau in VFX:
        vid = 'VFX_' + i
        r = {c: '' for c in fc}
        boss = 'BOSS_' + i.split('_')[1]
        vals = dict(vfx_id=vid, nguon=i, loai='CHIEU_BOSS', hinh=hinh_vfx.get(h, 'TRON_QUANH'), kich_thuoc_o=f'{int(kt) / 100:.1f}' if kt else '',
                    mo_ta_vung=f'{ten} ({boss}): vòng cảnh báo rồi trúng', canh_bao_ms=str(cb), mau_chinh=mau, mau_phu='#FFFFFF', lop='DECAL_DAT+TREN_NHAN_VAT',
                    frame_trung='3', hit_stop_ms='60', rung_man_px='2', so_sat_thuong='CHU_THUONG', khung_hinh='6–8 frame 12 fps', do_ro='Mọi người 100%', am_thanh='SFX_' + i, _ten=ten)
        r.update({k: v for k, v in vals.items() if k in fc})
        vf = [x for x in vf if x[fc[0]] != vid] + [r]
    L.ghi('vfx_spec.csv', vf, fc)
    print('boss', len(BOSS), 'pha', len(PHA), 'mskill', len(MSK), 'effect', len(EF), 'obj', len(OBJ), 'co_che', len(CO_CHE), 'dat', len(DAT))


if __name__ == '__main__':
    chay()
