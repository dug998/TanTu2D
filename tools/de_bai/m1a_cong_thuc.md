# Việc M1a: công thức chiến đấu (C# thuần) + test

Đọc kỹ trước khi viết: `docs/gdd/01_chi_so_cong_thuc.md` (mục 1.1, 1.3, 1.4, 2 bước 1–8, 2b "Sát thương theo thời gian", "Hồi máu", "Khiên", 6 Lực chiến, phần PvP v9 + v10.1), `docs/gdd/data/base_stats.csv`, `docs/gdd/data/sect.csv` (cột `he`, `kieu_danh` CAN/XA), `docs/gdd/data/pvp_he_so.csv`.
Khi bảng trong file .md khác CSV thì **CSV đúng**.

## Chỉ được tạo các file sau (không sửa file nào khác)
Thư mục `Assets/_MainProject/Scripts/Shared/Combat/`, namespace `Game.Shared.Combat`. Code C# thuần (KHÔNG `using UnityEngine`), chạy được cả .NET 8 lẫn Unity (C# 9: không dùng `record`, không file-scoped namespace, không `init`). Một public type mỗi file.

1. `Element.cs` – enum byte: `None=0, Kim=1, Moc=2, Tho=3, Thuy=4, Hoa=5`. Thêm `ElementRules` (file riêng `ElementRules.cs`): `Parse(string he)` ("KIM"→Kim…, rỗng→None); `Counters(Element a, Element b)` theo vòng Kim→Mộc→Thổ→Thủy→Hỏa→Kim; `RelationBp(Element atk, Element def, bool pvp)` trả 12500/7500/10000 (PvE) và 11000/9000/10000 (PvP, v10.1 ±10%); None ở bất kỳ phía nào → 10000.
2. `StatBlock.cs` – class chỉ số chiến đấu: `long Hp, Mp, Atk, Def, Hit, Eva, ElemAtk`; `long[] ElemRes` (5 phần tử, index = (int)Element − 1); các % lưu **bp số nguyên**: `CritBp` (mặc định 500), `CritDmgBp` (5000), `CritResBp`, `PenBp`, `LifestealBp`, `DmgUpBp`, `DmgDownBp`. Có `Clone()`. Hằng giới hạn: PEN tối đa 5000, LIFESTEAL 1500, DMG_DOWN 4000 (áp khi tính, không áp khi gán).
3. `Potential.cs` – 4 điểm `Luc, Than, ThanPhap, CanCot` (int). `PotentialRules.cs`: `TotalPoints(int level, int realmBreakthroughs)` = 20 + 5×level + 10×breakthroughs; `CanAdd(Potential p, int total, int luc, int than, int thanPhap, int canCot)` theo chặn 60% (một tiềm năng không vượt 60% **tổng điểm đã có**, làm tròn xuống) và không vượt tổng; `Apply(StatBlock s, Potential p, bool melee)` cộng theo mục 1.1 (Lực: +3 Công nếu cận chiến, +1 nếu tầm xa; Ngộ Tính: +3 Công tầm xa / +1 cận chiến, +15 Linh lực (Mp); Thân Pháp: +3 HIT, +2 EVA, +2 bp Bạo kích mỗi điểm; Căn Cốt: +25 HP, +1,5 Thủ → tổng làm tròn xuống).
4. `StatCalculator.cs` – `Final(StatBlock flatSum, int percentBp)` theo 1.4: mỗi chỉ số số (Hp, Mp, Atk, Def, Hit, Eva, ElemAtk) × (1 + percentBp/10000), làm tròn xuống; chỉ số bp giữ nguyên. `CombatPower(StatBlock s)` theo mục 6 (bp → thập phân), trả long làm tròn xuống.
5. `DamageInput.cs` – class: `StatBlock Attacker, Defender; int AttackerLevel; int AttackerRealm, DefenderRealm` (R 0–7); `Element AttackerElement, DefenderElement; int SkillCoefBp` (mặc định 10000); `long SkillFlat; bool AlwaysHit; bool Pvp; int PvpSectBp` (mặc định 10000, lấy từ pvp_he_so do người gọi nội suy).
6. `DamageResult.cs` – struct: `bool Hit; bool Crit; long Amount; int ElementBp; long Lifesteal`.
7. `DamageCalculator.cs` – static, MỘT hàm `DamageResult Compute(DamageInput i, IRandom rng)` chạy đúng 8 bước mục 2 (dùng `Game.Shared.Random.IRandom`; số thực `double` bên trong, chỉ làm tròn xuống ở kết quả cuối):
   - B1 trúng: `clamp(0.90 + (HIT − EVA)/(10×(L+10)), 0.60, 1.00)`; bỏ qua nếu AlwaysHit. Trượt → Hit=false, Amount=0, KHÔNG rút thêm số ngẫu nhiên.
   - B2 thô = ATK × SkillCoefBp/10000 + SkillFlat.
   - B3 Thủ: `DEFhl = DEF×(1−min(PEN,5000)/10000)`, `K = 300 + 50×L`, `giảm = DEFhl/(DEFhl+K)`.
   - B4 E = ElementRules.RelationBp(…, Pvp)/10000; `bonus_hệ = clamp(1 + (ElemAtk − ElemRes[hệ công])/1000, 0.8, 1.5)` (hệ công None → 1).
   - B5 áp chế: d = AttackerRealm − DefenderRealm; d<0 → max(0.4, 1+0.15d); d>0 → min(1.3, 1+0.10d).
   - B6 bạo: tỉ lệ = clamp(Crit − CritRes, 0, 7500) bp; bạo → ×(1 + CritDmg/10000).
   - B7 cuối = … × (1+DmgUp) × (1−min(DmgDown,4000)) × (Pvp ? 0.5 × PvpSectBp/10000 : 1) × ngẫu nhiên [0.95, 1.05); `max(1, floor)`. Lifesteal = floor(cuối × min(LS,1500)/10000), PvP ×0,6 (TU_QUYET 13/12 soát #12).
   - Thứ tự rút số ngẫu nhiên cố định và ghi trong comment: (1) trúng nếu cần, (2) bạo, (3) dao động.
   - Thêm `DotPerTick(...)` cho sát thương theo thời gian (mục 2b: qua B3, B4, B5; không bạo, không ngẫu nhiên) và `Heal(long atk, int coefBp, int healUpBp, int healDownBp, bool pvp, IRandom rng, int healerCritBp)` (bạo = ½ Crit người hồi, ×1,5; PvP ×0,5 – TU_QUYET 13/12 soát #12). Kẹp HP tối đa là việc của người gọi.
8. `PvpCoef.cs` – `static int Interpolate(int level, (int level, int bp)[] marks)`: nội suy tuyến tính giữa mốc, ngoài khoảng lấy mốc gần nhất (theo cột ghi_chu pvp_he_so.csv). Không đọc file ở đây; người gọi truyền mốc.

## Test (tạo file mới) `server/Game.Tests/Combat/DamageCalculatorTests.cs` và `server/Game.Tests/Combat/PotentialRulesTests.cs`
xunit, namespace `Game.Tests.Combat`. Tạo `server/Game.Tests/Combat/FixedRandom.cs` (implement IRandom trả lần lượt các giá trị float cho trước; NextInt tính từ NextFloat) để test tất định. Phủ:
- Ví dụ trong file 01: Thủ 2.000 bị L63 đánh → giảm 36,7% (±0,1%); Trúc Cơ (R2) đánh Nguyên Anh (R4) → A = 0,70; base_stats L9 = HP 983, Công 98 (tính bằng công thức 1.3 → khớp CSV dòng 9).
- Trúng: kẹp 60%/100%, AlwaysHit không rút số.
- Khắc hệ PvE 1,25/0,75, PvP 1,10/0,90, None = 1.
- Bạo kích kẹp 75%; không bạo ×1; bạo mặc định ×1,5.
- Cuối luôn ≥ 1; PvP ×0,5 × hệ số phái; hút huyết kẹp 15%, PvP ×0,6; hồi máu PvP ×0,5.
- Tiềm năng: chặn 60%, tổng điểm Vấn Đỉnh 9 (level 63, 6 lần đột phá) = 395; Căn Cốt làm tròn xuống.
- PvpCoef: giữa mốc nội suy, ngoài khoảng lấy mốc gần nhất.
- Lực chiến: một ví dụ tính tay.
Ít nhất 25 test. Mọi số kỳ vọng tính tay, ghi phép tính trong comment.

## Báo cáo cuối
Danh sách file, mỗi bước công thức nằm ở dòng nào, và mọi chỗ bạn phải tự chọn vì tài liệu không nói rõ.
