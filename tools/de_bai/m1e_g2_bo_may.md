# Việc G2: bộ máy Thiên Kiếp (C# thuần, Game.Shared) + test

Thiết kế: `docs/gdd/02_canh_gioi.md` §3.3–3.5, §3.7; `docs/gdd/47_he_thong_v10.md` §1 (công thức v10 THẮNG §3.3 cũ). Dữ liệu: `docs/gdd/data/thien_kiep.csv`, `thien_kiep_the.csv`, các dòng `EF_TK_*` trong `docs/gdd/data/effect.csv`. Quyết định đã chốt: `docs/TU_QUYET.md` dòng "soát #9", "#10", "#11".
Mẫu phong cách: `Assets/_MainProject/Scripts/Shared/Cultivation/*.cs`. Ngẫu nhiên: `Game.Shared.Random.IRandom` (`NextInt(min, maxExclusive)`), cài đặt `XorShiftRandom`.

Tạo thư mục `Assets/_MainProject/Scripts/Shared/Kiep/`, namespace `Game.Shared.Kiep`. Mỗi public type 1 file. Không dùng UnityEngine, không LINQ trong vòng lặp nóng (cho phép ở chỗ không nóng), không static mutable.

## Kiểu dữ liệu (dòng CSV, server tự nạp – bạn chỉ khai báo)
- `KiepRow` (class): `string DenRealm; string DanId; int KBp; int GBp; int SoDot; int GiayChonThe; bool TamMa;`
- `KiepCardKind` enum: `AnToan, ChienLuoc, MaoHiem` (+ static class `KiepCardKinds` có `Parse(string)` cho "AN_TOAN"/"CHIEN_LUOC"/"MAO_HIEM").
- `KiepLimit` enum: `None, MoiKiep, MoiLuot, MoiCanhGioi` (+ trong `KiepCardKinds` thêm `ParseLimit(string)` cho NONE/MOI_KIEP/MOI_LUOT/MOI_CANH_GIOI).
- `KiepCardRow` (class): `string Id; KiepCardKind Kind; bool Hiem; int TrongSo; KiepLimit Limit; int LimitCount; bool CanHoPhap; int CamODot (0 = không cấm); string[] Effects; string Icon; string Ten;`
- `KiepEffectRow` (class): `string Id; string Loai; string MucTieu; int GiaTri (gia_tri_lv1); int TiLeBp; int SoLan; string ChiSo; string DieuKien; int DieuKienThamSo; int SoDot; int TreDot; string MoTa;`
- `KiepSetup` (class): `KiepRow Row; IReadOnlyList<KiepCardRow> Cards; IReadOnlyDictionary<string, KiepEffectRow> Effects; long HpGoc; long Hp; long HpMax; int KhangLoiBp; int HoPhap;`

## `KiepRun` (class, trạng thái 1 lần độ kiếp)
Hằng: `FullBp = 10000`, `KhangLoiMaxBp = 5000`, roll sét `[6000, 18000]` bp (v10: ×0,6–1,8) – đặt hằng có chú thích nguồn file 47 §1. Ngưỡng nguy hiểm 50%/100% (file 02 §3.3).
- `KiepRun(KiepSetup setup, IRandom rng)`: Wave = 1, Hp/HpMax từ setup, khang loi kẹp ≤ 5000, rồi rút thẻ đợt 1.
- Thuộc tính: `int Wave` (đợt sắp giáng, 1..SoDot), `int TotalWaves`, `long Hp`, `long HpMax`, `bool Finished`, `bool Success`, `IReadOnlyList<KiepCardRow> Offer` (4 thẻ hoặc ít hơn nếu bể không đủ), `int RecommendedIndex`, `int PermaHpMaxBp` (cộng dồn từ `KIEP_PERMA_HPMAX`, chỉ có nghĩa khi Success), `int BoltsThisWave` = (Wave+1)/2 (đợt 1–2: 1 tia, 3–4: 2, 5–6: 3).
- `long BaseDamage(int wave)` = HpGoc × KBp/10000 × (1+GBp/10000)^(wave−1) (tính bằng double rồi làm tròn xuống long cũng được).
- `KiepDamageRange GetDamageRange()` (struct `KiepDamageRange { long Min; long Max; }`): tổng sát thương đợt hiện tại sau mọi giảm trừ đã biết, với roll 6000 và 18000, nhân thêm (số tia không bị chặn / số tia).
- `Game.Shared.Net.Messages.KiepDanger GetDanger()`: Max < 50% Hp → AnToan; < 100% Hp → NguyHiem; còn lại RatNguyHiem. (Enum `KiepDanger` có ở `Shared/Net/Messages/KiepDanger.cs`.)
- `KiepPickOutcome Pick(int index)` (struct `{ string Log; bool Rerolled; }`): áp mọi effect của thẻ theo bảng dưới, tăng bộ đếm giới hạn, log = $"Chọn {Ten} trước đợt sét {Wave}: {các MoTa nối bằng "; "}". Nếu thẻ có `KIEP_REROLL` thì rút lại 4 thẻ mới cho cùng đợt (Rerolled = true). Index sai hoặc Finished → ném `ArgumentOutOfRangeException`/`InvalidOperationException`.
- `KiepStrike Strike()` (class `KiepStrike { long[] Hits; int Blocked; long HpAfter; bool Finished; bool Success; int Wave; }`): giáng đợt hiện tại:
  - roll = rng.NextInt(6000, 18001); tổng = BaseDamage × roll/10000 × (10000+modĐợt)/10000 × (10000−giảm)/10000 × (10000−khángLôi)/10000 (giảm kẹp [0, 9000]).
  - chia đều cho BoltsThisWave tia (dư cho tia cuối); `chặn = min(số chặn đã đặt cho đợt này, số tia)` → các tia ĐẦU bị chặn có Hits = 0.
  - áp từng tia: Hp −= hit; sau mỗi tia nếu Tử Chiến đang giữ và Hp×10000 < HpMax×ngưỡng → Hp = max(Hp,0) + HpMax×giá_trị/10000, bỏ giữ. Hp ≤ 0 → Hp = 0, Finished, thất bại, dừng.
  - sống: Wave++; Wave > TotalWaves → Finished + Success; nếu chưa xong thì reset bộ đếm MOI_LUOT và rút thẻ đợt mới.
  - Không hồi máu tự nhiên.
- `KiepRun Clone()` sao chép sâu toàn bộ trạng thái (rng dùng chung được) – dùng cho gợi ý.
- `IReadOnlyList<string> DescribeActive()`: chuỗi ngắn các hiệu ứng còn hiệu lực, ví dụ "Giảm sét 8%", "Chặn 1 tia", "Đợt 4 +15%", "Tụ Khí", "Tử Chiến" (để client hiện).

### Rút thẻ (file 02 §3.5 + soát #11)
Bể hợp lệ: chưa chạm giới hạn (MoiKiep & MoiCanhGioi: số lần đã chọn trong lần độ kiếp này < LimitCount; MoiLuot: số lần trong đợt này < LimitCount), `CanHoPhap` chỉ khi HoPhap > 0, `CamODot != Wave`, thẻ có effect `KIEP_CHARGE_NEXT` không xuất hiện ở đợt cuối (file 33 §4.4), thẻ có effect `MucTieu == "TAM_MA"` chỉ khi Row.TamMa. Rút 4 thẻ không lặp theo TrongSo. Nếu không có thẻ AnToan nào mà bể còn AnToan → thay thẻ cuối bằng 1 thẻ AnToan rút theo trọng số. Sau khi rút, tính `RecommendedIndex`.

### Gợi ý (TU_QUYET: "mô phỏng" = nhìn trước 1 bước, tất định)
Với mỗi thẻ i trong Offer: clone, Pick(i), rồi giáng giả tất cả đợt còn lại với roll cố định 12000 (giữa 6000–18000), không chọn thêm thẻ, Thiên Cơ Cược tính kỳ vọng 0 (không roll). Điểm = Hp cuối (chết = −1 kèm số đợt sống được để phân thứ tự). Chọn điểm cao nhất, hòa lấy index nhỏ. KHÔNG được gọi rng trong lúc tính gợi ý (tách hàm giáng tất định riêng).

### Bộ xử lý effect (một hàm cho mỗi `Loai`, switch theo Loai). "Đợt kế" = đợt Wave hiện tại (thẻ chọn trước khi đợt đó giáng). Đợt áp dụng = Wave+TreDot .. Wave+TreDot+SoDot−1; SoDot = 0 nghĩa là tới hết kiếp.
- `HEAL_MAXHP`: điều kiện `HP_BELOW` (Hp×10000 < HpMax×DieuKienThamSo), `HP_NOT_BELOW` (ngược lại), rỗng = luôn. Hồi HpMax×GiaTri/10000, kẹp ≤ HpMax.
- `KIEP_BLOCK_BOLT`: đặt chặn GiaTri tia cho các đợt áp dụng.
- `STAT_MOD` với MucTieu SELF (chỉ số DEF): soát #9 → cộng GiaTri vào giảm sát thương sét (bp) cho các đợt áp dụng. MucTieu TAM_MA: bỏ qua (chưa có Tâm Ma).
- `KIEP_HOPHAP_DMG_DOWN`: giảm = GiaTri × min(HoPhap, SoLan) cho các đợt áp dụng.
- `KIEP_CHARGE_NEXT`: lần Pick kế tiếp nhân GiaTri của các effect với GiaTriCharge/10000 (15000 = ×1,5); dùng xong mất.
- `KIEP_HP_COST_MAX`: Hp −= HpMax×GiaTri/10000, không xuống dưới 1. `KIEP_HP_COST_CUR`: Hp −= Hp×GiaTri/10000, không dưới 1.
- `KIEP_REROLL`: rút lại thẻ (xem Pick).
- `KIEP_WAVE_DMG_MOD`: cộng GiaTri (có thể âm) vào mod đợt cho các đợt áp dụng.
- `KIEP_PERMA_HPMAX` (DieuKien ON_KIEP_SUCCESS): PermaHpMaxBp += GiaTri.
- `KIEP_LAST_STAND`: giữ Tử Chiến (ngưỡng = DieuKienThamSo, hồi = GiaTri), 1 lần.
- `KIEP_GAMBLE`: rng.NextInt(0,10000) < TiLeBp → mod −GiaTri, ngược lại +GiaTri, cho các đợt áp dụng.
- Loai khác: bỏ qua (không ném lỗi).
Lưu mod/giảm/chặn theo mảng chỉ số đợt (kích thước SoDot+2), không dùng Dictionary.

## `KiepSimulator` (static class)
`int EstimateSuccessBp(KiepSetup setup, int runs, IRandom rng)`: chạy `runs` lần KiepRun, mỗi lượt Pick(RecommendedIndex) rồi Strike (Rerolled thì Pick tiếp), trả số lần thành công ×10000/runs.

## Test: tạo `server/Game.Tests/KiepTests.cs` (xUnit, namespace theo file test khác)
Dựng dữ liệu tay trong test (không đọc CSV): KiepRow REALM_02 (KBp 1794, GBp 1000, 6 đợt, 15 giây, TamMa false) và các thẻ/effect chép đúng số từ CSV cho TK_01, TK_02, TK_03, TK_06, TK_07, TK_09, TK_12, TK_13. Dùng `XorShiftRandom` với seed cố định hoặc lớp IRandom giả trả giá trị định sẵn (đặt trong file test, private nested class được). Tối thiểu các ca:
1. BaseDamage đợt 1 và đợt 3 đúng công thức; BoltsThisWave 1,1,2,2,3,3.
2. GetDamageRange: min/max ứng roll 6000/18000; có chặn 1 tia ở đợt 1 tia → (0,0).
3. Pick TK_01 hồi 8% kẹp ≤ HpMax; Pick TK_06 rồi TK_01 lượt sau hồi 12%.
4. Strike: chặn đặt bởi TK_02 làm Hits[0] = 0, Blocked = 1; Hp không đổi.
5. Chết khi Hp về 0 → Finished, !Success; sống qua 6 đợt (HpGoc nhỏ so với Hp) → Success.
6. Tử Chiến kích hoạt khi Hp < 15%.
7. Rút thẻ: luôn có ≥1 AnToan; TK_13 (TAM_MA) không bao giờ xuất hiện khi TamMa = false (lặp 200 lần rút); TK_12 không xuất hiện ở đợt 6; TK_07 sau khi chọn thì không có trong lần rút lại cùng đợt; TK_06 không xuất hiện ở đợt 6.
8. Gợi ý không đổi trạng thái rng (hai KiepRun cùng seed, một bên gọi RecommendedIndex nhiều lần, kết quả Strike như nhau).
9. EstimateSuccessBp trả trong [0, 10000] và tất định với cùng seed.

Chỉ tạo/sửa: các file mới trong `Assets/_MainProject/Scripts/Shared/Kiep/` và `server/Game.Tests/KiepTests.cs`. Không tạo .meta, không sửa file khác. Kiểm kỹ mọi tên member khớp nhau để biên dịch được (Game.Shared target netstandard2.1, C# 9: không dùng `record`, không file-scoped namespace, không `init`).
