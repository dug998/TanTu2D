# 33 – Máy trạng thái và trường hợp biên của lõi (file 01, 02, 03, 07, 20)

> Mục đích: biến luật mô tả thành **luồng xử lý có trạng thái, điều kiện chuyển, mã lỗi và trường hợp biên**, để Claude Code code thẳng vào `Game.Server`. Số liệu lấy từ CSV v6 (file 32). Gói tin theo file 27.
>
> Mọi máy trạng thái chạy ở server. Client chỉ gửi lệnh và hiển thị trạng thái server gửi về. Thời gian dùng đồng hồ server (ms). Ngẫu nhiên dùng RNG có seed theo nhân vật (file 21 mục 4).

## 1. Thi triển kỹ năng (file 03)

### 1.1 Trạng thái nhân vật khi đánh

```
SAN_SANG ──CAST_SKILL hợp lệ──► (van_chieu_ms > 0 ? VAN_CHIEU : THI_TRIEN)
VAN_CHIEU ──hết van_chieu_ms──► THI_TRIEN
VAN_CHIEU ──bị CHOANG/DONGBANG/DAYLUI (buff.ngat_van_chieu=1)──► SAN_SANG  [hồi chiêu ×0,5, hoàn 50% linh lực]
VAN_CHIEU ──người chơi di chuyển──► SAN_SANG  [như bị ngắt]
THI_TRIEN ──tới frame_trung──► chạy skill.effects theo thứ tự ──► HOI_PHUC_ANIM ──► SAN_SANG
```

### 1.2 Kiểm tra khi nhận `CAST_SKILL` (theo đúng thứ tự, lỗi đầu tiên thì dừng)

| # | Điều kiện | Mã lỗi trả về |
| --- | --- | --- |
| 1 | Nhân vật còn sống | `DA_CHET` |
| 2 | Kỹ năng đã học, đúng phái, đã gắn vào ô | `CHUA_HOC` |
| 3 | Không có buff `chan_than_thong=1` (choáng, đóng băng, câm) | `BI_KHONG_CHE` |
| 4 | Không có `chan_di_chuyen=1` nếu `hinh_dang = LUOT` (trói chặn lướt) | `BI_TROI` |
| 5 | Hết hồi chiêu riêng (`cd_ms` × (1 − CD_REDUCE), CD_REDUCE tối đa 30%) | `DANG_HOI_CHIEU` |
| 6 | Hết khóa chung 500 ms kể từ thần thông trước | `KHOA_CHUNG` |
| 7 | Đủ linh lực: `linh_luc_bp` × MP tối đa / 10000 | `THIEU_LINH_LUC` |
| 8 | Có mục tiêu hợp lệ theo `chon` (mục 1.3) | `KHONG_MUC_TIEU` |
| 9 | Mục tiêu/điểm trong `tam_x100` (+ RANGE_UP nếu kỹ năng tầm xa: `tam_x100 ≥ 300`) | `NGOAI_TAM` |
| 10 | Có đường nhìn (đòn tầm xa, vùng tại điểm) | `BI_CHAN_TAM_NHIN` |
| 11 | Không đứng trong khu an toàn nếu kỹ năng có `DAMAGE` | `KHU_AN_TOAN` |

Qua đủ thì: trừ linh lực, đặt hồi chiêu, đặt khóa chung, phát `SKILL_CAST` cho các client trong tầm nhìn.

### 1.3 Chọn mục tiêu theo `skill.chon`

| `chon` | Luật |
| --- | --- |
| `ENEMY` | Mục tiêu đang khóa → kẻ đang đánh mình → kẻ gần nhất trong tầm. Không có thì lỗi 8 |
| `SELF` | Bản thân |
| `ALLY_OR_SELF` | Đồng đội đang khóa nếu là đồng đội; không thì đồng đội có % HP thấp nhất trong tầm; không ai thì bản thân |
| `PARTY` | Mọi thành viên đội trong `ban_kinh_x100` quanh mình, gồm bản thân |
| `DEAD_ALLY` | Đồng đội đã ngã gần nhất trong tầm; không có thì chạy effect có `dieu_kien = NO_DEAD_ALLY` |
| `POINT` | Điểm client gửi; mặc định vị trí mục tiêu đang khóa; vượt tầm thì kéo về điểm xa nhất trong tầm |

### 1.4 Hình dạng vùng (`hinh_dang`) – tính trên lưới, đơn vị ô ×100

| Hình | Vùng trúng |
| --- | --- |
| `DON` | 1 mục tiêu |
| `THANG` | Hình chữ nhật dài `tam_x100`, rộng `rong_x100`, từ người dùng theo hướng mục tiêu. `xuyen=1`: trúng mọi mục tiêu; không thì chỉ cái đầu tiên |
| `NON` | Hình quạt bán kính `tam_x100`, góc `goc_do`, tâm là người dùng |
| `TRON_QUANH` | Hình tròn `ban_kinh_x100` quanh người dùng |
| `TRON_DIEM` | Hình tròn `ban_kinh_x100` tại điểm. `so_vung = 3`: 3 vòng cách điểm 1,5 ô, lệch nhau 120° |
| `LUOT` | Đường lướt; effect `FIRST_HIT` áp lên mục tiêu đầu tiên chạm phải |

Số mục tiêu tối đa của chiêu vùng: **10** (lấy gần nhất). Boss luôn được tính.

### 1.5 Trường hợp biên – kỹ năng

| Tình huống | Xử lý |
| --- | --- |
| Mục tiêu chết trước `frame_trung` | Đòn `DON` mất, không hoàn linh lực, vẫn hồi chiêu |
| Mục tiêu ra khỏi tầm giữa lúc vận chiêu | Vẫn trúng nếu còn trong tầm × 1,2; không thì trượt |
| Lướt gặp tường hoặc ô `block`/`low`/`water` | Dừng ở ô trống cuối cùng |
| Lướt vào khu an toàn | Vẫn di chuyển, bỏ qua effect `DAMAGE` |
| 2 khiên cùng lúc | Trừ khiên sắp hết hạn trước; tổng khiên ≤ 50% HP tối đa |
| Buff cùng mã từ 2 người | `luat_gan_lai`: `LAY_LON` giữ giá trị lớn hơn, thời gian dài hơn; `CONG_TANG` mỗi người cộng tầng riêng tới `tang_toi_da`; DOT từ 2 người khác nhau tồn tại song song |
| Khống chế lên boss / thủ lĩnh | `len_boss = DOI_THANH_CHAM_50`: đổi thành `BUFF_CHAM` 5000 cùng thời gian |
| Khống chế liên tiếp lên người chơi | `giam_dan_pvp = 1`: lần 2 trong 10 giây ×0,5 thời gian, lần 3 miễn (`BUFF_MIEN_KC`) |
| Vật triệu hồi khi chủ chết / rời map / đổi khu | Biến mất ngay |
| Triệu hồi lần 2 khi vật cũ còn | Vật cũ biến mất, tạo vật mới |
| Hồi sinh (`REVIVE`) trong Luận Kiếm Đài, tông chiến | Không hồi sinh; chạy effect `NO_DEAD_ALLY` |
| Cấp kỹ năng vượt trần `min(10, R+3)` | Server từ chối `SKILL_UPGRADE` với `VUOT_CAP_CANH_GIOI` |
| Gửi `CAST_SKILL` dồn dập (lag) | Server chỉ nhận 1 lệnh / 100 ms / nhân vật, lệnh dư bỏ qua không báo lỗi |
| Hết linh lực giữa chiêu nhiều lần đánh | Chiêu đã thi triển chạy đủ, linh lực chỉ trừ lúc bắt đầu |

## 2. Tu vi, tầng và điểm chặn (file 02 mục 2)

### 2.1 Trạng thái tu luyện của nhân vật

```
BINH_THUONG ──thanh đầy, tầng không phải 3/6/9──► lên tầng, BINH_THUONG
BINH_THUONG ──thanh đầy ở tầng 3 hoặc 6──► CHAN_BINH_CANH
BINH_THUONG ──thanh đầy ở tầng 9──► CHO_DO_KIEP      (Phàm nhân → Ngưng Khí: qua nhiệm vụ QST_TT_12)
CHAN_BINH_CANH ──PHACHUONG_DO thành công──► lên tầng, đổ kho tích trữ, BINH_THUONG
CHAN_BINH_CANH ──thất bại──► CHAN_BINH_CANH (thanh còn 90%, tích lũy +8%, tối đa +40%)
CHO_DO_KIEP ──KIEP_START──► DANG_DO_KIEP (mục 4)
DANG_DO_KIEP ──thành công──► cảnh giới mới tầng 1, BINH_THUONG
DANG_DO_KIEP ──thất bại──► CHO_DO_KIEP (phạt theo kiep_fail_penalty)
```

### 2.2 Nhận tu vi (mọi nguồn)

```
nhan = goc × rate.exp_<nguồn> × rate_map × (1 + Σ cộng thêm) × (1 − Σ trừ)     (file 25 mục 1.1)
while nhan > 0:
    if trạng_thái == BINH_THUONG:
        thiếu = tu_vi_can(level) − thanh
        if nhan < thiếu: thanh += nhan; nhan = 0
        else: nhan −= thiếu; lên_tầng(); gửi thưởng tầng
    else:  # bị chặn
        chỗ_trống = tu_vi_can(level + 1) − kho_tich_tru
        vào_kho = min(nhan, chỗ_trống); kho_tich_tru += vào_kho; nhan −= vào_kho
        if nhan > 0: báo "Tu vi tràn" (1 lần / 60 giây); nhan = 0
```

### 2.3 Trường hợp biên – tu vi

| Tình huống | Xử lý |
| --- | --- |
| Một lần nhận vượt nhiều tầng | Lên lần lượt, mỗi tầng cộng thưởng, dừng ở điểm chặn đầu tiên |
| Dùng đan tu vi khi kho sắp đầy (≥ 80%) | Client hỏi xác nhận; server vẫn nhận, phần tràn mất |
| Level 63 (Vấn Đỉnh 9) đầy thanh | Không còn nơi nhận; tu vi tràn mất; tuổi ngừng tăng |
| Tổ đội khác cảnh giới | Chia theo file 19; người bị chặn vẫn vào kho tích trữ |
| Số âm hoặc vượt int64 | Kẹp về [0, 9.000.000.000.000.000]; ghi log cảnh báo |
| Chết vì quái | Trừ 1% tu vi tầng hiện tại, không xuống tầng, không trừ kho tích trữ |

## 3. Phá bình cảnh (file 02 mục 2.1)

```
ti_le = pha_chuong.ti_le_<3_4|6_7>_bp(realm)
      + 1000 nếu dùng PIL_NGUNGKHI (tối đa 1 viên)
      + 500 nếu đứng ở linh mạch hoặc động phủ có Tụ Linh Trận (cấp 3: 1000)
      + tich_luy_bp (mỗi lần thất bại +800, tối đa 4000)
      + rate.phachuong_cong_bp (file 25)
ti_le = min(ti_le, 10000)
thành công nếu rng(0..9999) < ti_le
```

| Tình huống | Xử lý |
| --- | --- |
| Không có `PIL_PHACHUONG_R` đúng cấp | Lỗi `THIEU_DAN`, popup nút "Mua" hoặc "Đi luyện đan" |
| Đang chiến đấu | Lỗi `DANG_CHIEN_DAU` |
| Bấm 2 lần liên tiếp | Lần 2 bị bỏ qua khi lần 1 chưa trả kết quả (khóa theo nhân vật) |
| Mất kết nối sau khi gửi | Kết quả đã tính vẫn lưu; lần đăng nhập sau gửi lại `CULTIVATION_UPDATE` |
| Thành công | `tich_luy_bp = 0`, đổ kho tích trữ vào tầng mới |

## 4. Độ Thiên Kiếp (file 02 mục 3)

### 4.1 Trạng thái phiên kiếp

```
CHUAN_BI ──KIEP_PREVIEW──► CHUAN_BI (trả dự báo 500 lần mô phỏng)
CHUAN_BI ──KIEP_START hợp lệ──► trừ đan + vật phẩm hỗ trợ ──► DOT(i=1)
DOT(i):
   PHAT_THE   : rút 4 thẻ (≥1 AN_TOAN, lọc gioi_han + cam_o_dot + can_ho_phap), gửi KIEP_WAVE, hạn 15000 ms
   CHO_CHON   : KIEP_PICK hợp lệ  ──► AP_THE
                hết hạn           ──► chọn thẻ "Gợi ý" ──► AP_THE
   AP_THE     : chạy effects của thẻ (×1,5 nếu đang có KIEP_CHARGE_NEXT); KIEP_REROLL quay lại PHAT_THE (không tính đợt)
   SET        : số tia = [1,1,2,2,3,3][i]; mỗi tia cách 600 ms; tính sát thương mục 4.2
   KIEM_TRA   : HP ≤ 0 ──► THAT_BAI ; i == 6 ──► THANH_CONG ; còn lại ──► DOT(i+1)
THANH_CONG / THAT_BAI ──► gửi KIEP_RESULT(finished=true) ──► đóng phiên, ghi log đầy đủ
```

### 4.2 Sát thương một tia

```
HP_chuan(R) = base_stats.hp(level_tầng9(R)) × thien_kiep.he_so_hp_chuan
tho(i)      = HP_chuan × k_R_bp/10000 × (1 + g_R_bp/10000)^(i−1) × rng(10000..15000)/10000
dot(i)      = tho(i) × (1 − giam_thu(L_tầng9)) × (1 − khang_loi) × (1 + Σ KIEP_WAVE_DMG_MOD đang hiệu lực)
                     × (1 − Σ KIEP_HOPHAP_DMG_DOWN)
tia         = dot(i) / số_tia ; tia bị chặn bởi KIEP_BLOCK_BOLT hoặc Tị Lôi Phù = 0
khang_loi   = min(5000, linh mạch/Tụ Linh Trận + 200×số_hộ_pháp(≤5) + 400×số_lần_thất_bại(≤5) + rate.thienkiep)
```

- Ngẫu nhiên `rng` tung **một lần mỗi đợt** (các tia trong đợt bằng nhau), để dự báo min–max chính xác.
- Khiên thường **không** chặn sét. Không hồi máu tự nhiên trong kiếp.
- `KIEP_LAST_STAND` kiểm tra sau từng tia.

### 4.3 Thẻ "Gợi ý"

Với mỗi thẻ trong 4 thẻ: mô phỏng 100 lần phần còn lại của kiếp với chính sách "luôn chọn thẻ AN_TOAN hồi máu nhiều nhất". Thẻ có tỉ lệ sống cao nhất là Gợi ý. Hòa thì ưu tiên `AN_TOAN` → trọng số rút thấp hơn. Ngân sách: tối đa 20 ms CPU mỗi lần tính. Vượt thì giảm số lần mô phỏng xuống 30.

### 4.4 Trường hợp biên – Thiên Kiếp

| Tình huống | Xử lý (v6) |
| --- | --- |
| Mất kết nối giữa kiếp | **Đề xuất v6:** server tạm dừng tối đa 60 giây chờ quay lại. Quá 60 giây thì tự chạy tiếp bằng thẻ Gợi ý tới hết, kết quả tính bình thường. Thay cho luật v5 "tính là thất bại" (file 02 mục 3.7) – **studio chốt (Q102)**, thay luật v5 |
| Server khởi động lại giữa kiếp | Hoàn đan và vật phẩm hỗ trợ, phiên hủy, ghi log |
| Người khác vào vòng trận | Vòng trận là vùng riêng: người khác bị đẩy ra ngoài, chỉ người hộ pháp đã đăng ký đứng được ở vòng ngoài |
| Bị tấn công (PK) trong khi độ kiếp | Không thể: người độ kiếp miễn mọi sát thương ngoài sét |
| Người hộ pháp rời đi giữa chừng | Hiệu ứng hộ pháp tính theo số người còn đứng trong vòng lúc bắt đầu mỗi đợt |
| Thẻ `TK_07` khi đã dùng trong lượt | Không rút thẻ này lần 2 trong lượt |
| `TK_06` ở đợt 6 | Không xuất hiện ở đợt 6 (không còn lượt sau) |
| HP sau thẻ trừ máu ≤ 0 | Thẻ trừ máu không giết được: tối thiểu còn 1 HP |
| Hết 15 giây khi đang mở popup khác | Vẫn tự chọn Gợi ý |
| Gửi `KIEP_PICK` sai số đợt hoặc chỉ số thẻ | Bỏ qua, không báo lỗi |

## 5. Nhiệm vụ (file 07, bảng `quest`, `quest_objective`, `quest_reward`)

### 5.1 Trạng thái

```
KHOA ──level ≥ level_yc và quest_truoc đã DA_TRA──► CO_THE_NHAN
CO_THE_NHAN ──npc_nhan trống: tự nhận | QUEST_ACCEPT tại npc_nhan──► DANG_LAM (objective stt=1)
DANG_LAM ──objective hiện tại đủ so_luong──► objective kế; hết objective ──► XONG_CHUA_TRA
XONG_CHUA_TRA ──npc_tra trống: tự trả | QUEST_SUBMIT tại npc_tra──► DA_TRA (phát thưởng) ──► nếu tu_dong_nhan_tiep: nhận quest kế
```

- Objective làm **lần lượt theo `stt`** (không song song), để mũi tên dẫn đường luôn chỉ một chỗ.
- `NPCR_<VAI_TRO>` quy về NPC có `vai_tro` đó và `sect_id` = phái người chơi. `SECT_HOME` = map tông môn của phái.

### 5.2 Sự kiện cập nhật tiến độ

| `loai` | Sự kiện server lắng nghe | Đếm |
| --- | --- | --- |
| `TALK` | Mở hội thoại với NPC | 1 |
| `KILL` | Quái `doi_tuong` chết, người chơi có điểm thù > 0 hoặc cùng đội trong 20 ô | +1 mỗi con |
| `COLLECT_DROP` | Giết bất kỳ quái trong `map_id` → tung `ti_le_roi_bp` → rơi vật phẩm nhiệm vụ (chỉ người đó nhặt được) | theo số lượng trong túi |
| `USE_ITEM` / `EQUIP_ANY` / `BUY` | Dùng / mặc / mua | +1 |
| `MEDITATE` | Giữ ngồi thiền gần `doi_tuong` (≤ 2 ô) | +1 mỗi giây |
| `BREAKTHROUGH` | Đạt cảnh giới `doi_tuong` | 1 |
| `REACH` | Vào map `doi_tuong` (nếu có x, y: trong 2 ô của điểm đó) | 1 |
| `DELIVER_ITEM` | Hội thoại với `npc_tra`, đủ vật phẩm → trừ vật phẩm | 1 |
| `CLEAR_DUNGEON` / `TOWER_FLOOR` / `BOSS_PARTICIPATE` / `HOLD_POINT` / `REGISTER_EVENT` | Sự kiện kết thúc từ hệ thống hoạt động (file 08) | theo `so_luong` |
| `CHOOSE_SECT` / `CHOOSE_CHANTRUYEN` / `LEARN_SKILL` / `JOIN_PARTY` / `JOIN_GUILD` / `CAPTURE_PET` / `CRAFT_PILL` / `SOCKET_PUNCH` / `CUTSCENE` / `TELEPORT` | Hành động tương ứng hoàn tất | 1 |

### 5.3 Trường hợp biên – nhiệm vụ

| Tình huống | Xử lý |
| --- | --- |
| Vật phẩm nhiệm vụ rơi khi túi đầy | Vật phẩm nhiệm vụ không chiếm ô túi (túi nhiệm vụ riêng) |
| Bỏ vật phẩm nhiệm vụ | Không cho bỏ, không bán, không giao dịch |
| Giết quái khi đang làm nhiệm vụ của người khác cùng đội | `KILL` tính cho mọi thành viên đang làm cùng objective trong 20 ô |
| Thưởng trang bị khi túi đầy | Gửi qua thư (file 14), báo "Phần thưởng đã gửi vào thư" |
| Cảnh giới vượt `level_yc` rất xa (nhận muộn) | Vẫn nhận được; thưởng không đổi |
| NPC `hien_khi_quest` | Chỉ hiện với người đang làm quest đó (sứ giả 5 tông) |
| Dữ liệu quest đổi khi người chơi đang làm | Giữ tiến độ theo `stt`; nếu `so_luong` mới nhỏ hơn tiến độ thì coi là đủ |

## 6. AI quái (file 20, bảng `ai_profile`, `mob_rank`, `mob_skill`)

```
DUNG ──hết nghi_min..nghi_max──► TUAN (điểm ngẫu nhiên trong ban_kinh_tuan quanh tâm khu)
DUNG/TUAN ──(chu_dong=1 và người chơi trong tam_phat_hien) hoặc bị đánh──► DUOI
DUOI ──trong tam_danh──► DANH (mỗi chu_ky_danh_ms; dùng mob_skill khi hết cd, có canh_bao_ms)
DANH ──mục tiêu ra khỏi tam_danh──► DUOI
DUOI/DANH ──mục tiêu chết/biến mất──► mục tiêu kế trong bảng thù, không còn ai ──► QUAY_VE
DUOI/DANH ──cách tâm khu > leash_x100 (leash 0 = không giới hạn) hoặc bo_cuoc_ms không gây sát thương──► QUAY_VE
QUAY_VE: tốc độ × quay_ve_toc_bp, miễn sát thương, tới tâm thì hồi đầy HP, xóa bảng thù ──► DUNG
CHET ──2000 ms──► biến mất ──spawn.hoi_sinh_giay (hoặc mob_rank.hoi_sinh_ms)──► hồi sinh ngẫu nhiên trong khu
```

| Tình huống | Xử lý |
| --- | --- |
| Đổi mục tiêu | Chỉ khi điểm thù người mới > `doi_muc_tieu_bp` × điểm người hiện tại |
| Người chơi dùng phi kiếm bay qua `water` | Quái không bay đuổi không tới thì sau `bo_cuoc_ms` quay về |
| Khu không có người chơi > 5 phút | Tạm dừng AI cả khu (file 25 mục 3) |
| Quái kẹt (không tìm được đường 3 lần liền) | Dịch chuyển về tâm khu, hồi đầy HP |
| Boss `AI_BOSS` | Không quay về theo leash; reset khi không còn người chơi trong 20 ô quá `boss.reset_khong_ai_ms` |

## 7. Chết và hồi sinh (file 01 mục 4)

| Tình huống | Xử lý |
| --- | --- |
| Chết vì quái | Mất 1% tu vi tầng hiện tại; popup 2 nút: "Hồi sinh ở điểm gần nhất" (50% HP) và "Hồi sinh tại chỗ" (cần `ITM_HOISINH`) |
| Chết khi treo máy | Tự hồi sinh sau 5 giây ở điểm gần nhất, tự quay lại bãi treo nếu còn thuốc (file 20 mục 3) |
| Chết trong hoạt động | Theo luật hoạt động (file 08), không mất tu vi |
| Buff khi chết | Xóa buff có `qua_chet = 0` |
| Vật triệu hồi | Biến mất |

## 8. Tiêu chí hoàn thành

- [ ] Mỗi máy trạng thái ở mục 1, 2, 4, 5, 6 có class riêng trong `Game.Server`, test đủ mọi mũi tên chuyển trạng thái.
- [ ] Bảng kiểm tra mục 1.2 trả đúng mã lỗi theo thứ tự.
- [ ] Mô phỏng Thiên Kiếp 10.000 lần với người chơi chuẩn: có chuẩn bị ≈ 70% vượt, không chuẩn bị ≈ 20% (sai số ±5%); nếu lệch thì chỉnh `k_R_bp`, `g_R_bp` trong CSV, không sửa code.
- [ ] Mọi dòng "Trường hợp biên" trong file này có ít nhất 1 test.
