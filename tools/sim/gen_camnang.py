# v10: sinh trang cẩm nang người chơi (bản mẫu) từ CSV + đoạn viết tay theo luật ngôn phong file 44.
# Skill nt-cam-nang chạy lại file này mỗi khi dữ liệu đổi: số trong trang luôn khớp CSV.
import csv, html, os, collections, re
from v8_common import L, R_TEN

OUT = __import__("os").environ.get("NT_GDD", __import__("os").path.normpath(__import__("os").path.join(__import__("os").path.dirname(__import__("os").path.abspath(__file__)), "..", ".."))) + "/web_camnang/index.html"
E = html.escape


def num(x):
    return f"{int(round(float(x))):,}".replace(",", ".")


def pct(x):
    return f"{round(float(x) * 100)}%"


realms = L("realm_quyen_loi.csv"); idt = {r["sect_id"]: r for r in L("sect_identity.csv")}; prof = {r["sect_id"]: r for r in L("sect_profile.csv")}
sect = {r["sect_id"]: r for r in L("sect.csv")}; moc = L("playtest_moc.csv"); ks = L("kiep_sim.csv"); lich = L("lich_ngay.csv")
act = {a["act_id"]: a for a in L("activity.csv")}; cp = [p for p in L("content_pack.csv") if p["loai"] == "EVENT"]; roll = L("fashion_roll.csv"); han = L("han_su_dung.csv")
sx = {r["khoa"]: r["gia_tri"] for r in L("su_kien_xu.csv")}; combo = L("combo.csv")
NSO = {"SECT_KIM": "Kiếm", "SECT_THO": "(NSO chưa có – đây là tank thật)", "SECT_HOA": "Đao / Tiêu", "SECT_THUY": "Cung / Kunai", "SECT_MOC": "Quạt"}
MANH = {"SECT_KIM": ("Đòn đơn mạnh nhất game, lướt áp sát, giảm hồi máu đối thủ", "Máu mỏng, gần như không khống chế – vào sai lúc là nằm"),
        "SECT_THO": ("Lì đòn nhất, khống chế nhiều nhất, tự tạo khiên khi lao vào", "Đánh chậm, khó đuổi người chạy"),
        "SECT_HOA": ("Dọn quái nhanh nhất, kích nổ thiêu đốt cho số to", "Máu vừa, tốn linh lực, không khống chế"),
        "SECT_THUY": ("Đóng băng, làm chậm, giữ khoảng cách giỏi nhất", "Đòn đơn yếu nếu không biết vỡ băng"),
        "SECT_MOC": ("Hồi máu, khiên cả đội, độc chồng tầng thắng trận dài", "Tự đánh quái chậm nhất")}
HOP = {"SECT_KIM": "thích chủ động, bấm nhanh, chấp nhận chết để kết liễu", "SECT_THO": "thích đứng trước đỡ cho cả đội, ít chết",
       "SECT_HOA": "thích nhìn quái chết hàng loạt, cày nhanh", "SECT_THUY": "thích kiểm soát, đánh từ xa, kéo dài trận", "SECT_MOC": "thích giữ đội sống, chơi lâu dài"}


def rng(a, k):
    v = [int(r[k]) for r in moc if r["arch"] == a and r[k]]
    return ("–" if not v else str(min(v)) if min(v) == max(v) else f"{min(v)}–{max(v)}")


def page_home():
    days = collections.OrderedDict()
    rows = "".join(f"<tr><td>{E(r['gio'])}</td><td>{E({'MOI_NGAY': 'Mỗi ngày', 'T2': 'Thứ Hai', 'T3': 'Thứ Ba', 'T4': 'Thứ Tư', 'T5': 'Thứ Năm', 'T6': 'Thứ Sáu', 'T7': 'Thứ Bảy', 'CN': 'Chủ nhật'}[r['ngay']])}</td>"
                   f"<td>{E(act[r['act_id']]['_ten'])}</td><td>{r['phut']} phút</td></tr>" for r in lich)
    evs = "".join(f"<li><b>{E(p['ten'])}</b> – {p['bat_dau'][3:]}/{p['bat_dau'][:2]} đến {p['ket_thuc'][3:]}/{p['ket_thuc'][:2]}</li>" for p in cp)
    return f"""<section id="trang-chu"><h1>Tán Tu: Bên Lề Thiên Đạo</h1>
<p class="lead">Game tu tiên 2D nhìn từ trên xuống. Bạn bắt đầu là một phàm nhân ở Vương Gia Thôn, vào một trong 5 tông môn, rồi tu từ Ngưng Khí lên Vấn Đỉnh.
Treo máy vẫn lên cấp, nhưng mỗi lần lên đại cảnh giới bạn phải tự mình vượt Thiên Kiếp.</p>
<div class="cards"><a href="#tan-thu">Mới vào game? Đọc 5 phút</a><a href="#phai">Chọn phái nào?</a><a href="#canh-gioi">Thiên Kiếp chuẩn bị gì?</a><a href="#cap-nhat">Bản cập nhật mới</a></div>
<h2>Lịch hằng ngày</h2><div class="tw"><table><tr><th>Giờ</th><th>Ngày</th><th>Hoạt động</th><th>Kéo dài</th></tr>{rows}</table></div>
<h2>Sự kiện trong năm</h2><ul>{evs}</ul></section>"""


def page_tanthu():
    return f"""<section id="tan-thu"><h1>Tân thủ: 30 phút đầu</h1>
<ol class="steps">
<li><b>Tạo nhân vật.</b> Chọn nam hoặc nữ. Ngoại hình đổi được sau bằng thời trang, nên đừng lo chọn sai.</li>
<li><b>Đi theo mũi tên nhiệm vụ chính.</b> 12 bước đầu dạy bạn đánh, nhặt đồ, dùng thuốc. Mất khoảng 20 phút.</li>
<li><b>Chọn phái ở cuối chuỗi tân thủ.</b> Không đổi phái được, nên đọc trang <a href="#phai">Chọn phái</a> trước. Vào phái là đổi áo ngay tại sơn môn.</li>
<li><b>Bật treo máy.</b> Treo ở bãi quái đúng cấp, nhân vật tự đánh và tự uống thuốc. Thoát game vẫn bế quan nhận tu vi.</li>
<li><b>Làm nhiệm vụ tông môn mỗi ngày.</b> Đây là nguồn cống hiến chính – thứ để lên chức trong tông và mua đồ ở shop tông.</li>
</ol>
<p class="tip">Mẹo: túi đồ đầy là treo máy dừng nhặt. Ghé sạp tạp hóa ở làng bán đồ thừa trước khi đi ngủ.</p></section>"""


def page_7ngay():
    rows = "".join(f"<tr><td>{n}</td><td>{rng(a, 'ngay_R2')}</td><td>{rng(a, 'ngay_R3')}</td><td>{rng(a, 'ngay_R4')}</td><td>{rng(a, 'ngay_R5')}</td></tr>"
                   for a, n in (("BAN", "1 giờ chơi + 4 giờ treo"), ("CHUAN", "3 giờ chơi + 9 giờ treo"), ("CAY", "6 giờ chơi + 14 giờ treo")))
    return f"""<section id="7-ngay"><h1>7 ngày đầu: lên tới đâu?</h1>
<p>Bảng dưới là số ngày (tính từ ngày mở server) để lên từng cảnh giới, lấy từ mô phỏng chơi thử 5 phái. Chơi càng đều càng sát.</p>
<div class="tw"><table><tr><th>Bạn chơi</th><th>Trúc Cơ</th><th>Kết Đan</th><th>Nguyên Anh</th><th>Hóa Thần</th></tr>{rows}</table></div>
<ul><li><b>Ngày 1–2:</b> xong tân thủ, vào phái, treo máy qua đêm.</li>
<li><b>Ngày 3–5:</b> người chơi đều tay độ kiếp Trúc Cơ. Mở Thần Thức – nhớ thử xung thần thức để tìm rương ẩn.</li>
<li><b>Ngày 6–7:</b> đi Bí cảnh Linh Huyệt theo đội (8h, 12h, 18h, 22h), làm quen Luận Kiếm lúc 20h.</li></ul></section>"""


def page_phai():
    out = ['<section id="phai"><h1>Chọn phái</h1><p>Năm phái theo ngũ hành, khắc nhau theo vòng: Kim khắc Mộc, Mộc khắc Thổ, Thổ khắc Thủy, Thủy khắc Hỏa, Hỏa khắc Kim. Đánh phái bị mình khắc được thêm 10% sát thương khi đấu người.</p>']
    for sid in ("SECT_KIM", "SECT_THO", "SECT_HOA", "SECT_THUY", "SECT_MOC"):
        s = sect[sid]; p = prof[sid]; i = idt[sid]
        bars = "".join(f"<div class='bar'><span>{n}</span><i style='width:{float(i[k]) * 10}%'></i></div>" for k, n in
                       (("mo_phong_don", "Đòn đơn"), ("mo_phong_don_quai", "Dọn quái"), ("mo_phong_song", "Sống sót"), ("mo_phong_khong", "Khống chế"), ("mo_phong_ho_tro", "Hỗ trợ")))
        cb = [c for c in combo if c["loai"] == "NOI_PHAI" and c["sect_an"] == sid]
        out.append(f"""<article class="sect"><h2>{E(s['ten'])} <small>hệ {E(s['he'].title())} · vũ khí {E(s['vu_khi'])}</small></h2>
<p><i>{E(p['triet_ly'])}.</i> {E(p['vi_tri'])}.</p>{bars}
<p><b>Mạnh:</b> {E(MANH[sid][0])}. <b>Yếu:</b> {E(MANH[sid][1])}.</p>
<p><b>Hợp với bạn nếu</b> bạn {E(HOP[sid])}. Người chơi NSO cũ: giống {E(NSO[sid])}.</p>
<p><b>Combo đầu tiên nên tập:</b> {E(re.sub(r'\b[A-Z]\d\d ', '', cb[0]['thu_tu_bam']))} – {E(cb[0]['_vi_sao_hay'].split(':')[0])}.</p></article>""")
    out.append("</section>")
    return "".join(out)


def page_canhgioi():
    tm = {r["canh_gioi"]: r for r in ks}
    rows = "".join(f"<tr><td><b>{E(r['ten'])}</b></td><td>{E(r['mo_he'] if r['mo_he'] != 'Chưa' else '–')}</td><td>{E(r['muc_tieu_ngan'])}</td>"
                   f"<td>{pct(tm[r['ten']]['co_chuan_bi']) + ' / ' + pct(tm[r['ten']]['khong_chuan_bi']) if r['ten'] in tm else '–'}</td></tr>" for r in realms)
    return f"""<section id="canh-gioi"><h1>Cảnh giới và Thiên Kiếp</h1>
<p>Từ Ngưng Khí lên Trúc Cơ trở đi, mỗi lần lên đại cảnh giới là một lần độ Thiên Kiếp: 6 đợt sét, trước mỗi đợt bạn chọn 1 trong 4 thẻ.
Từ <b>Nguyên Anh</b> có thêm đợt 7 <b>Tâm Ma</b>: bạn đánh với bóng của chính mình trong 60 giây. Bóng dùng đúng chiêu của bạn – bạn hiểu build của mình tới đâu, Tâm Ma khó tới đó.</p>
<div class="tw"><table><tr><th>Cảnh giới</th><th>Mở hệ</th><th>Nên làm</th><th>Qua kiếp (có / không chuẩn bị)</th></tr>{rows}</table></div>
<h2>Chuẩn bị trước kiếp (chênh nhau gấp 4 lần)</h2>
<ul><li><b>Hộ Mạch Đan</b>: +6% máu suốt kiếp. <b>Hộ Tâm Đan</b>: hồi 1% máu đầu mỗi đợt. <b>Tị Lôi Phù</b>: chặn hẳn 1 tia sét (để dành cho đợt 5–6).</li>
<li>Đứng ở linh mạch hoặc nhờ người hộ pháp: giảm 5% sát thương sét.</li>
<li>Thất bại không mất cấp: thanh tu vi còn 70%, lần sau dễ hơn một chút.</li>
<li>Gặp thẻ <b>Định Tâm</b> ở kiếp có Tâm Ma: lấy nó nếu máu còn trên 60% – bóng yếu đi 8%.</li></ul>
<h2>Phẩm Kết Đan</h2><p>Qua kiếp Kết Đan với càng nhiều máu, kim đan càng tốt: Nhất phẩm (khoảng 1% người chơi) được +3% máu tối đa vĩnh viễn, hào quang thiên tượng và thông báo cả server. Ai lỡ phẩm thấp được độ lại 1 lần ở Nguyên Anh.</p></section>"""


def page_hoatdong():
    return """<section id="hoat-dong"><h1>Hoạt động: chỉ có 1 giờ thì làm gì?</h1>
<ol><li>Nhiệm vụ tông môn (cống hiến, tu vi) – 15 phút.</li><li>Một lượt Bí cảnh Linh Huyệt theo đội – 20 phút.</li>
<li>Boss thế giới nếu trúng 11:30 hoặc 19:30 – rương boss bằng 2–4 giờ cày.</li><li>Còn lại: bật treo máy ở bãi đúng cấp rồi đi ngủ.</li></ol>
<h2>Huyết Hoang Đoạt Bảo (từ Hóa Thần)</h2>
<p>13:00 và 22:15 mỗi ngày, phòng 40 người, 20 phút. Lục rương, hạ tinh anh canh rương, rồi đứng vào trận rút lui (mở ở phút 8, 14, 18).
Rút ra kịp thì giữ hết; ngã thì để lại một nửa đồ <b>nhặt trong trận</b> – trang bị đang mặc không mất. Đây là nơi rơi Chiêu Văn hiếm.</p></section>"""


def page_sukien():
    rt = "".join(f"<tr><td>{E(r['ten_pham'])}</td><td>{int(r['ti_le_pham_bp']) / 100:g}%</td></tr>" for r in roll if r["roll_id"] == "ROLL_MAT_NA" and r["chi_so"] == "ATK")
    hr = "".join(f"<tr><td>{'Vĩnh viễn' if r['so_ngay'] == '0' else r['so_ngay'] + ' ngày'}</td><td>{int(r['ti_le_gia_bp']) / 100:g}% giá vĩnh viễn</td><td>{E(r['cach_nhan'])}</td></tr>" for r in han)
    return f"""<section id="su-kien"><h1>Sự kiện</h1>
<p>Mỗi sự kiện có 1 bộ trang phục chính, vài món nhỏ (mặt nạ, vũ khí, đồ đeo lưng, mũ) và trang trí lại làng, thành, quảng trường tông theo mùa.
Mỗi ngày tham gia bạn nhận {sx['co_ban']} xu + {sx['moi_gio']} xu cho mỗi giờ chơi (tối đa {sx['tran']} xu/ngày). Các ngày {sx['moc_3d'].replace(';', ', ')} của sự kiện tặng thêm 3 ngày mặc thử bộ chính.</p>
<h2>Mặt nạ và vũ khí sự kiện có chỉ số ngẫu nhiên</h2><p>Mỗi món ra 1 dòng chỉ số (Công, Máu, Tu vi hoặc Rơi đồ). Tỉ lệ phẩm công khai:</p>
<div class="tw"><table><tr><th>Phẩm</th><th>Tỉ lệ</th></tr>{rt}</table></div>
<p>Tẩy lại giá trị: 60 xu, được chọn giữ bản cũ hoặc mới. Lượt tẩy chỉ dùng xu sự kiện (hết sự kiện thì dùng linh thạch) – không bán bằng tiền nạp.</p>
<h2>Thuê hay mua đứt</h2><div class="tw"><table><tr><th>Hạn</th><th>Giá</th><th>Có ở đâu</th></tr>{hr}</table></div>
<p class="tip">Ngày đã dùng không mất: mặc đủ 120 ngày cùng một món (thuê nhiều lần cộng dồn) là món đó thành vĩnh viễn.</p></section>"""


def page_trangbi():
    tl = L("tinh_luyen.csv"); gl = L("gift_code_loai.csv")
    rows = "".join(f"<tr><td>{r['cap']}</td><td>{int(r['ti_le_bp']) / 100:g}%</td><td>{'Giữ nguyên' if r['that_bai'] == 'GIU' else 'Tụt 1 cấp'}</td><td>+{int(r['tang_gia_tri_bp']) / 100:g}%</td></tr>" for r in tl)
    gc = "".join(f"<li><b>{E(r['ten'])}</b> – {E(r['khi_nao'])}. Hạn {r['han_ngay']} ngày.</li>" for r in gl)
    return f"""<section id="trang-bi"><h1>Trang bị: lên cấp tối đa rồi làm gì?</h1>
<p>Cấp tối đa giai đoạn 1 là 63 (người chơi đều tay khoảng 4–5 tháng). Đồ thì chưa bao giờ "xong":</p>
<ol><li><b>Đổi đồ theo cảnh giới.</b> Mỗi cảnh giới một bậc đồ. Đồ phẩm Tiên có 4 dòng phụ – hiếm, đáng săn.</li>
<li><b>Cường hóa tới +16.</b> Từ +13 tỉ lệ thấp và trượt về +12. Đổi đồ mới thì chuyển cường hóa sang, chỉ mất 1 mức.</li>
<li><b>Tinh luyện dòng phụ (từ Hóa Thần).</b> Mỗi dòng 5 cấp, mỗi cấp +10% giá trị dòng. Cần Tinh Luyện Thạch (Đoạt Bảo, boss, map VIP) và linh thạch.</li>
<li><b>Tẩy luyện.</b> Không ưng dòng phụ thì mua Tẩy Luyện Phù ở Luyện Khí Sư để rút lại. Phù rẻ ở lần đầu mỗi tuần, đắt dần trong tuần – nên tẩy đều mỗi tuần thay vì dồn một ngày.</li></ol>
<div class="tw"><table><tr><th>Tinh luyện lên cấp</th><th>Tỉ lệ</th><th>Trượt</th><th>Giá trị dòng</th></tr>{rows}</table></div>
<p class="tip">Phí tinh luyện tính theo thu nhập ở cảnh giới của bạn, nên lúc nào cũng "đáng tiền" – không có chuyện đồ cũ quá rẻ hay quá đắt.</p>
<h2>Gift code</h2><p>Nhập ở Phúc lợi → Gift code (hoặc trang này khi đăng nhập). Quà vào hộp thư, là đồ khóa. Mỗi mã 1 lần mỗi tài khoản mỗi server.</p><ul>{gc}</ul>
<p>Gift code là quà nhỏ cảm ơn bạn theo dõi kênh chính thức – tổng mỗi tháng không quá vài giờ cày, không có trang bị hay Linh Ngọc lớn. Đừng tin trang ngoài bán "code VIP".</p></section>"""


def page_capnhat():
    return """<section id="cap-nhat"><h1>Bản cập nhật v10.1</h1>
<p class="lead">Sửa lỗi và thêm việc cho người chơi lâu năm:</p>
<ul><li><b>Tinh luyện dòng phụ</b> mở từ Hóa Thần (trước để bản sau). <b>Tẩy Luyện Phù</b> giá tăng dần trong tuần.</li>
<li><b>Thay đổi:</b> khắc hệ khi đấu người 15% → 10% (kèo phái đỡ "oẳn tù tì"). Chiêu Văn trong PvP 50% → 30%. Chiêu Văn Phân Quang 20–40% → 10–20% (một mình nó quá mạnh). Nhập Môn Xích Viêm: giảm 8% phí mọi mức cường hóa vũ khí + luyện đan cấp 1–2 dễ hơn.</li>
<li><b>Đoạt Bảo:</b> chưa có Cấm Chế vẫn mở được Rương Đồng, chỉ mất 8 giây.</li>
<li><b>Tâm Ma:</b> bóng không còn hồi máu; hòa thì so sát thương đã gây.</li>
<li><b>Sửa:</b> nhiệm vụ Ngũ Hành Huyễn Cảnh không nhận tiến độ; thêm nhiệm vụ Tẩy Đan; Vấn Đáp trả lời được khi đang trong bí cảnh.</li>
<li><b>Gift code</b> – xem trang Trang bị.</li></ul>
<h2>Bản v10</h2>
<p class="lead">Bản này chủ yếu thêm thử thách khi đột phá và thêm lý do để chơi sự kiện. Tóm tắt nhanh:</p>
<ul><li><b>Tâm Ma Kiếp.</b> Từ Nguyên Anh, sau 6 đợt sét bạn phải thắng bóng của chính mình. Thua tính như độ kiếp thất bại.</li>
<li><b>Phẩm Kết Đan.</b> Còn càng nhiều máu sau kiếp Kết Đan, kim đan càng phẩm cao, được thêm máu vĩnh viễn.</li>
<li><b>Khiếu chiêu và Chiêu Văn.</b> Mỗi chiêu mở 3 khiếu để khắc Chiêu Văn: rộng vùng, nhanh hồi chiêu, thêm tia… Tổng không quá +10% sát thương, đấu người chỉ tính một nửa.</li>
<li><b>Huyết Hoang Đoạt Bảo.</b> Hoạt động mới từ Hóa Thần, 13:00 và 22:15.</li>
<li><b>Sự kiện:</b> trang trí map theo mùa, mặt nạ chỉ số ngẫu nhiên, thuê 3 / 7 / 30 / 90 ngày hoặc mua đứt.</li>
<li><b>Chỉnh lại:</b> Hộ Mạch Đan còn +6% máu, Hộ Tâm Đan 1%/đợt, Tị Lôi Phù 1 lá – để chuẩn bị và may rủi đều có ý nghĩa. Sét giờ tính theo máu của chính bạn, phái nào độ kiếp cũng khó như nhau.</li></ul>
<p class="tip">Có góp ý? Gửi ở kênh cộng đồng – tụi mình đọc hết.</p></section>"""


def page_hoidap():
    qa = [("Treo máy cả đêm có bị chết hết thuốc không?", "Quái thường ở bãi đúng cấp đánh nhẹ; tiền thuốc khoảng 5% số linh thạch kiếm được (phái cận chiến cao nhất 14%). Mang đủ thuốc là treo tới sáng."),
          ("Tôi chỉ chơi 1 tiếng mỗi ngày, có theo kịp không?", "Có. Người chơi 1 giờ + treo 4 giờ tới Kết Đan khoảng ngày 20, Hóa Thần khoảng ngày 83. Chậm hơn người cày nhưng không bị khóa nội dung nào."),
          ("Thua Thiên Kiếp có mất cấp không?", "Không. Mất đan độ kiếp, thanh tu vi còn 70%, lần sau dễ hơn một chút."),
          ("Nạp tiền có mạnh hơn nhiều không?", "Thời trang mua bằng Linh Ngọc cộng tối đa 5% Công/Máu (có trần chung cho mọi món). Lượt tẩy chỉ số mặt nạ không bán bằng tiền nạp."),
          ("Đổi phái được không?", "Không. Đọc trang Chọn phái trước khi chọn."),
          ("Lên cấp tối đa rồi còn gì làm?", "Còn tinh luyện và tẩy dòng phụ cho 10 món đồ – người chơi đều tay sau 4 tháng vẫn chưa xong một nửa. Xem trang Trang bị."),
          ("Đồ thuê hết hạn thì sao?", "Món vẫn nằm trong tủ (xám), bấm Gia hạn là mặc tiếp. Ngày đã dùng vẫn cộng vào mốc 120 ngày lên vĩnh viễn.")]
    return '<section id="hoi-dap"><h1>Hỏi đáp</h1>' + "".join(f"<details><summary>{E(q)}</summary><p>{E(a)}</p></details>" for q, a in qa) + "</section>"


PAGES = [("trang-chu", "Trang chủ", page_home), ("tan-thu", "Tân thủ", page_tanthu), ("7-ngay", "7 ngày đầu", page_7ngay), ("phai", "Chọn phái", page_phai),
         ("canh-gioi", "Cảnh giới", page_canhgioi), ("hoat-dong", "Hoạt động", page_hoatdong), ("su-kien", "Sự kiện", page_sukien), ("trang-bi", "Trang bị", page_trangbi), ("cap-nhat", "Cập nhật", page_capnhat),
         ("hoi-dap", "Hỏi đáp", page_hoidap)]


def build():
    body = "".join(f[2]() for f in PAGES)
    nav = "".join(f'<a href="#{a}">{E(b)}</a>' for a, b, _ in PAGES)
    doc = f"""<!DOCTYPE html><html lang="vi"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Cẩm nang Tán Tu: Bên Lề Thiên Đạo</title><style>
:root{{color-scheme:light dark;--bg:#f7f4ec;--ink:#221d17;--mute:#6b6257;--line:#ddd3c3;--acc:#1f6f5c;--acc2:#c9a227;--card:#fffdf8}}
@media(prefers-color-scheme:dark){{:root{{--bg:#16140f;--ink:#ece6da;--mute:#a59b8c;--line:#3a342b;--acc:#4fb394;--acc2:#e0b84a;--card:#1f1c16}}}}
*{{box-sizing:border-box}}body{{margin:0;background:var(--bg);color:var(--ink);font:16px/1.6 system-ui,-apple-system,"Segoe UI",Roboto,sans-serif}}
header{{position:sticky;top:0;background:var(--bg);border-bottom:1px solid var(--line);z-index:2}}nav{{display:flex;gap:4px;overflow-x:auto;padding:8px 12px;scrollbar-width:none}}
nav a{{white-space:nowrap;padding:6px 12px;border-radius:999px;color:var(--ink);text-decoration:none;border:1px solid var(--line);font-size:14px}}nav a.on{{background:var(--acc);color:#fff;border-color:var(--acc)}}
main{{max-width:780px;margin:0 auto;padding:16px}}section{{display:none}}section.on{{display:block}}h1{{font-size:26px;margin:8px 0 12px}}h2{{font-size:19px;margin:22px 0 8px}}
.lead{{font-size:17px}}.tip{{background:var(--card);border-left:4px solid var(--acc2);padding:10px 12px;border-radius:6px}}a{{color:var(--acc)}}
.cards{{display:grid;grid-template-columns:1fr 1fr;gap:8px;margin:14px 0}}.cards a{{background:var(--card);border:1px solid var(--line);border-radius:10px;padding:14px;text-decoration:none;color:var(--ink);font-weight:600}}
.tw{{overflow-x:auto}}table{{border-collapse:collapse;width:100%;font-size:14px}}th,td{{border-bottom:1px solid var(--line);padding:6px 8px;text-align:left;vertical-align:top}}th{{color:var(--mute);font-weight:600}}
.sect{{background:var(--card);border:1px solid var(--line);border-radius:12px;padding:12px 14px;margin:12px 0}}.sect small{{color:var(--mute);font-weight:400;font-size:13px}}
.bar{{display:grid;grid-template-columns:90px 1fr;align-items:center;gap:8px;font-size:13px;margin:3px 0}}.bar i{{display:block;height:8px;background:var(--acc);border-radius:4px}}
details{{border-bottom:1px solid var(--line);padding:8px 0}}summary{{font-weight:600;cursor:pointer}}ol.steps li{{margin:6px 0}}footer{{color:var(--mute);font-size:13px;text-align:center;padding:24px}}
</style></head><body><header><nav>{nav}</nav></header><main>{body}</main>
<footer>Bản mẫu cẩm nang – số liệu lấy từ dữ liệu thiết kế GDD v10, sẽ đổi khi cân bằng lại.</footer>
<script>function go(){{const h=(location.hash||'#trang-chu').slice(1);let ok=false;document.querySelectorAll('section').forEach(s=>{{const on=s.id==h;s.classList.toggle('on',on);ok=ok||on}});
if(!ok)document.getElementById('trang-chu').classList.add('on');document.querySelectorAll('nav a').forEach(a=>a.classList.toggle('on',a.getAttribute('href')=='#'+(ok?h:'trang-chu')));scrollTo(0,0)}}
addEventListener('hashchange',go);go();</script></body></html>"""
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    open(OUT, "w", encoding="utf-8").write(doc)
    return OUT


if __name__ == "__main__":
    print(build())
