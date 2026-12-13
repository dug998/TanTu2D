using System;
using Game.Shared.Combat;
using Xunit;

namespace Game.Tests.Combat
{
    /// <summary>Kiểm thử công thức sát thương, ngũ hành, chỉ số cuối, lực chiến và nội suy PvP.</summary>
    public class DamageCalculatorTests
    {
        [Fact]
        public void Compute_Def2000AtLevel63_ReducesDamageBy36Point7Percent()
        {
            // Ví dụ mục 2 bước 3 (file 01): Thủ = 2000, L_công = 63 → K = 300 + 50*63 = 3450.
            // giảm = 2000 / (2000 + 3450) = 2000 / 5450 ≈ 0,3669725 (36,7%).
            // ATK = 100000, không bạo (roll 0,99 >= 0,05), dao động 1,00 (roll 0,5 → 0,95 + 0,05):
            // cuối = floor(100000 * 3450 / 5450) = floor(63302,752...) = 63302.
            DamageInput input = CreateNeutralInput(atk: 100000, def: 2000);
            input.AttackerLevel = 63;
            FixedRandom rng = new FixedRandom(0.99f, 0.5f);

            DamageResult result = DamageCalculator.Compute(input, rng);
            double reductionPercent = (1.0 - result.Amount / 100000.0) * 100.0;

            Assert.True(result.Hit);
            Assert.False(result.Crit);
            Assert.Equal(63302L, result.Amount);
            Assert.InRange(reductionPercent, 36.6, 36.8);
        }

        [Fact]
        public void Compute_TrucCoAttacksNguyenAnh_Applies70PercentRealmSuppression()
        {
            // Ví dụ mục 2 bước 5 (file 01): Trúc Cơ (R2) đánh Nguyên Anh (R4) → d = -2.
            // A = max(0,4; 1 + 0,15 * (-2)) = 0,70.
            // ATK = 1000, DEF = 0, dao động = 1,00 → cuối = floor(1000 * 0,70) = 700.
            DamageInput input = CreateNeutralInput(atk: 1000, def: 0);
            input.AttackerRealm = 2;
            input.DefenderRealm = 4;
            FixedRandom rng = new FixedRandom(0.99f, 0.5f);

            DamageResult result = DamageCalculator.Compute(input, rng);

            Assert.Equal(700L, result.Amount);
        }

        [Fact]
        public void Compute_RealmSuppression_ClampsAtMin40Percent()
        {
            // d = 1 - 6 = -5 → 1 + 0,15 * (-5) = 0,25 → kẹp tối thiểu 0,40.
            // ATK = 1000, DEF = 0, dao động = 1,00 → cuối = floor(1000 * 0,40) = 400.
            DamageInput input = CreateNeutralInput(atk: 1000, def: 0);
            input.AttackerRealm = 1;
            input.DefenderRealm = 6;
            FixedRandom rng = new FixedRandom(0.99f, 0.5f);

            DamageResult result = DamageCalculator.Compute(input, rng);

            Assert.Equal(400L, result.Amount);
        }

        [Fact]
        public void Compute_RealmSuppression_ClampsAtMax130Percent()
        {
            // d = 7 - 2 = +5 → 1 + 0,10 * 5 = 1,50 → kẹp tối đa 1,30.
            // ATK = 1000, DEF = 0, dao động = 1,00 → cuối = floor(1000 * 1,30) = 1300.
            DamageInput input = CreateNeutralInput(atk: 1000, def: 0);
            input.AttackerRealm = 7;
            input.DefenderRealm = 2;
            FixedRandom rng = new FixedRandom(0.99f, 0.5f);

            DamageResult result = DamageCalculator.Compute(input, rng);

            Assert.Equal(1300L, result.Amount);
        }

        [Fact]
        public void Compute_HitChance_ClampsAtMin60PercentAndHitsBelowBoundary()
        {
            // HIT = 0, EVA = 10000, L = 0 → 0,90 + (-10000)/100 = -99,1 → kẹp 0,60.
            // Rút (1) trúng = 0,59 < 0,60 → trúng; rút (2) bạo = 0,99; rút (3) dao động = 0,50 → 1000.
            DamageInput input = CreateNeutralInput(atk: 1000, def: 0);
            input.AlwaysHit = false;
            input.Attacker.Hit = 0;
            input.Defender.Eva = 10000;
            FixedRandom rng = new FixedRandom(0.59f, 0.99f, 0.5f);

            DamageResult result = DamageCalculator.Compute(input, rng);

            Assert.True(result.Hit);
            Assert.Equal(1000L, result.Amount);
            Assert.Equal(3, rng.CallsCount);
        }

        [Fact]
        public void Compute_HitChance_ClampsAtMin60PercentAndMissSkipsExtraRolls()
        {
            // HIT = 0, EVA = 10000 → kẹp 0,60. Rút (1) = 0,60 >= 0,60 → trượt.
            // Trượt dừng ngay, không rút thêm số ngẫu nhiên cho bạo kích hay dao động (chỉ 1 lần gọi).
            DamageInput input = CreateNeutralInput(atk: 1000, def: 0);
            input.AlwaysHit = false;
            input.Attacker.Hit = 0;
            input.Defender.Eva = 10000;
            FixedRandom rng = new FixedRandom(0.60f);

            DamageResult result = DamageCalculator.Compute(input, rng);

            Assert.False(result.Hit);
            Assert.False(result.Crit);
            Assert.Equal(0L, result.Amount);
            Assert.Equal(0L, result.Lifesteal);
            Assert.Equal(1, rng.CallsCount);
        }

        [Fact]
        public void Compute_HitChance_ClampsAtMax100Percent()
        {
            // HIT = 10000, EVA = 0, L = 0 → 0,90 + 10000/100 = 100,9 → kẹp 1,00.
            // Rút (1) = 0,9999 < 1,00 → vẫn trúng.
            DamageInput input = CreateNeutralInput(atk: 1000, def: 0);
            input.AlwaysHit = false;
            input.Attacker.Hit = 10000;
            input.Defender.Eva = 0;
            FixedRandom rng = new FixedRandom(0.9999f, 0.99f, 0.5f);

            DamageResult result = DamageCalculator.Compute(input, rng);

            Assert.True(result.Hit);
            Assert.Equal(1000L, result.Amount);
            Assert.Equal(3, rng.CallsCount);
        }

        [Fact]
        public void Compute_AlwaysHit_SkipsHitRollEvenWhenEvaHuge()
        {
            // AlwaysHit = true → bỏ qua bước 1, chỉ rút 2 số (bạo kích và dao động).
            DamageInput input = CreateNeutralInput(atk: 1000, def: 0);
            input.AlwaysHit = true;
            input.Attacker.Hit = 0;
            input.Defender.Eva = 10000;
            FixedRandom rng = new FixedRandom(0.99f, 0.5f);

            DamageResult result = DamageCalculator.Compute(input, rng);

            Assert.True(result.Hit);
            Assert.Equal(1000L, result.Amount);
            Assert.Equal(2, rng.CallsCount);
        }

        [Fact]
        public void Compute_ElementPve_CounterCounteredAndNeutral()
        {
            // PvE: Kim khắc Mộc → E = 1,25 (12500 bp) → 1000 * 1,25 = 1250.
            DamageInput counterInput = CreateNeutralInput(atk: 1000, def: 0);
            counterInput.AttackerElement = Element.Kim;
            counterInput.DefenderElement = Element.Moc;
            DamageResult counterRes = DamageCalculator.Compute(counterInput, new FixedRandom(0.99f, 0.5f));

            // PvE: Mộc bị Kim khắc → E = 0,75 (7500 bp) → 1000 * 0,75 = 750.
            DamageInput counteredInput = CreateNeutralInput(atk: 1000, def: 0);
            counteredInput.AttackerElement = Element.Moc;
            counteredInput.DefenderElement = Element.Kim;
            DamageResult counteredRes = DamageCalculator.Compute(counteredInput, new FixedRandom(0.99f, 0.5f));

            // PvE: Kim và Thủy không khắc nhau → E = 1,00 (10000 bp) → 1000.
            DamageInput neutralInput = CreateNeutralInput(atk: 1000, def: 0);
            neutralInput.AttackerElement = Element.Kim;
            neutralInput.DefenderElement = Element.Thuy;
            DamageResult neutralRes = DamageCalculator.Compute(neutralInput, new FixedRandom(0.99f, 0.5f));

            Assert.Equal(12500, counterRes.ElementBp);
            Assert.Equal(1250L, counterRes.Amount);
            Assert.Equal(7500, counteredRes.ElementBp);
            Assert.Equal(750L, counteredRes.Amount);
            Assert.Equal(10000, neutralRes.ElementBp);
            Assert.Equal(1000L, neutralRes.Amount);
        }

        [Fact]
        public void Compute_ElementPvp_AppliesV10Point1PlusMinus10Percent()
        {
            // PvP v10.1: khắc ±10% (11000 / 9000 bp) và nhân 0,5 PvP (PvpSectBp = 10000).
            // Kim → Mộc: 1000 * 1,10 * 0,5 = 550.
            DamageInput counterInput = CreateNeutralInput(atk: 1000, def: 0);
            counterInput.AttackerElement = Element.Kim;
            counterInput.DefenderElement = Element.Moc;
            counterInput.Pvp = true;
            DamageResult counterRes = DamageCalculator.Compute(counterInput, new FixedRandom(0.99f, 0.5f));

            // Mộc → Kim: 1000 * 0,90 * 0,5 = 450.
            DamageInput counteredInput = CreateNeutralInput(atk: 1000, def: 0);
            counteredInput.AttackerElement = Element.Moc;
            counteredInput.DefenderElement = Element.Kim;
            counteredInput.Pvp = true;
            DamageResult counteredRes = DamageCalculator.Compute(counteredInput, new FixedRandom(0.99f, 0.5f));

            Assert.Equal(11000, counterRes.ElementBp);
            Assert.Equal(550L, counterRes.Amount);
            Assert.Equal(9000, counteredRes.ElementBp);
            Assert.Equal(450L, counteredRes.Amount);
        }

        [Fact]
        public void Compute_ElementNone_AlwaysNeutral10000()
        {
            // Hệ None ở bất kỳ phía nào → E = 1,00 (10000 bp) cả PvE lẫn PvP.
            DamageInput pveInput = CreateNeutralInput(atk: 1000, def: 0);
            pveInput.AttackerElement = Element.None;
            pveInput.DefenderElement = Element.Kim;
            DamageResult pveRes = DamageCalculator.Compute(pveInput, new FixedRandom(0.99f, 0.5f));

            DamageInput pvpInput = CreateNeutralInput(atk: 1000, def: 0);
            pvpInput.AttackerElement = Element.Kim;
            pvpInput.DefenderElement = Element.None;
            pvpInput.Pvp = true;
            DamageResult pvpRes = DamageCalculator.Compute(pvpInput, new FixedRandom(0.99f, 0.5f));

            Assert.Equal(10000, pveRes.ElementBp);
            Assert.Equal(1000L, pveRes.Amount);
            Assert.Equal(10000, pvpRes.ElementBp);
            Assert.Equal(500L, pvpRes.Amount);
        }

        [Fact]
        public void ElementRules_CycleAndParse_MatchGddAndSectCsv()
        {
            // Vòng khắc: Kim → Mộc → Thổ → Thủy → Hỏa → Kim.
            Assert.True(ElementRules.Counters(Element.Kim, Element.Moc));
            Assert.True(ElementRules.Counters(Element.Moc, Element.Tho));
            Assert.True(ElementRules.Counters(Element.Tho, Element.Thuy));
            Assert.True(ElementRules.Counters(Element.Thuy, Element.Hoa));
            Assert.True(ElementRules.Counters(Element.Hoa, Element.Kim));

            Assert.False(ElementRules.Counters(Element.Moc, Element.Kim));
            Assert.False(ElementRules.Counters(Element.Kim, Element.Kim));
            Assert.False(ElementRules.Counters(Element.None, Element.Kim));
            Assert.False(ElementRules.Counters(Element.Kim, Element.None));

            Assert.Equal(Element.Kim, ElementRules.Parse("KIM"));
            Assert.Equal(Element.Moc, ElementRules.Parse("MOC"));
            Assert.Equal(Element.Tho, ElementRules.Parse("THO"));
            Assert.Equal(Element.Thuy, ElementRules.Parse("THUY"));
            Assert.Equal(Element.Hoa, ElementRules.Parse("HOA"));
            Assert.Equal(Element.Kim, ElementRules.Parse("  kim  "));
            Assert.Equal(Element.None, ElementRules.Parse(""));
            Assert.Equal(Element.None, ElementRules.Parse(null));
        }

        [Fact]
        public void Compute_ElementBonus_ClampsBetween0Point8And1Point5AndIgnoresNone()
        {
            // Cùng hệ Hỏa (E = 1,0): ElemAtk = 800, ElemRes[Hỏa] = 0 → 1 + 0,8 = 1,8 → kẹp 1,5 → 1500.
            DamageInput highInput = CreateNeutralInput(atk: 1000, def: 0);
            highInput.AttackerElement = Element.Hoa;
            highInput.DefenderElement = Element.Hoa;
            highInput.Attacker.ElemAtk = 800;
            DamageResult highRes = DamageCalculator.Compute(highInput, new FixedRandom(0.99f, 0.5f));

            // ElemAtk = 0, ElemRes[Hỏa] = 500 → 1 - 0,5 = 0,5 → kẹp 0,8 → 800.
            DamageInput lowInput = CreateNeutralInput(atk: 1000, def: 0);
            lowInput.AttackerElement = Element.Hoa;
            lowInput.DefenderElement = Element.Hoa;
            lowInput.Defender.ElemRes[(int)Element.Hoa - 1] = 500;
            DamageResult lowRes = DamageCalculator.Compute(lowInput, new FixedRandom(0.99f, 0.5f));

            // Hệ công None → bonus_hệ = 1,0 bất kể ElemAtk → 1000.
            DamageInput noneInput = CreateNeutralInput(atk: 1000, def: 0);
            noneInput.AttackerElement = Element.None;
            noneInput.DefenderElement = Element.Hoa;
            noneInput.Attacker.ElemAtk = 800;
            DamageResult noneRes = DamageCalculator.Compute(noneInput, new FixedRandom(0.99f, 0.5f));

            Assert.Equal(1500L, highRes.Amount);
            Assert.Equal(800L, lowRes.Amount);
            Assert.Equal(1000L, noneRes.Amount);
        }

        [Fact]
        public void Compute_Penetration_CapsAt50Percent()
        {
            // PEN = 8000 bp (80%) bị kẹp về 5000 bp (50%).
            // DEF = 600 → DEFhl = 600 * (1 - 0,5) = 300; L = 0 → K = 300.
            // giảm = 300 / (300 + 300) = 0,5 → cuối = floor(1000 * 0,5) = 500.
            DamageInput input = CreateNeutralInput(atk: 1000, def: 600);
            input.Attacker.PenBp = 8000;
            FixedRandom rng = new FixedRandom(0.99f, 0.5f);

            DamageResult result = DamageCalculator.Compute(input, rng);

            Assert.Equal(500L, result.Amount);
        }

        [Fact]
        public void Compute_CritChance_CapsAt75PercentAndDefaultCritIs1Point5x()
        {
            // CritBp = 9500, CritResBp = 0 → kẹp tối đa 7500 bp (0,75). CritDmgBp mặc định = 5000 (×1,5).
            DamageInput critInput = CreateNeutralInput(atk: 1000, def: 0);
            critInput.Attacker.CritBp = 9500;
            // Roll 0,74 < 0,75 → bạo → 1000 * 1,5 = 1500.
            DamageResult critRes = DamageCalculator.Compute(critInput, new FixedRandom(0.74f, 0.5f));

            DamageInput nonCritInput = CreateNeutralInput(atk: 1000, def: 0);
            nonCritInput.Attacker.CritBp = 9500;
            // Roll 0,75 >= 0,75 → không bạo → 1000 * 1,0 = 1000.
            DamageResult nonCritRes = DamageCalculator.Compute(nonCritInput, new FixedRandom(0.75f, 0.5f));

            Assert.True(critRes.Crit);
            Assert.Equal(1500L, critRes.Amount);
            Assert.False(nonCritRes.Crit);
            Assert.Equal(1000L, nonCritRes.Amount);
        }

        [Fact]
        public void Compute_CritResExceedsCrit_ClampsCritChanceAtZero()
        {
            // CritBp = 500, CritResBp = 1000 → kẹp về 0 bp. Roll 0,0 không nhỏ hơn 0,0 → không bạo.
            DamageInput input = CreateNeutralInput(atk: 1000, def: 0);
            input.Attacker.CritBp = 500;
            input.Defender.CritResBp = 1000;

            DamageResult result = DamageCalculator.Compute(input, new FixedRandom(0.0f, 0.5f));

            Assert.False(result.Crit);
            Assert.Equal(1000L, result.Amount);
        }

        [Fact]
        public void Compute_MinimumFinalDamage_IsAlwaysAtLeastOne()
        {
            // ATK = 1, hệ số 10%, Thủ = 10000, PvP → sát thương thực rất nhỏ (< 1) nhưng luôn kẹp >= 1.
            DamageInput input = CreateNeutralInput(atk: 1, def: 10000);
            input.SkillCoefBp = 1000;
            input.Pvp = true;
            input.PvpSectBp = 7540;

            DamageResult result = DamageCalculator.Compute(input, new FixedRandom(0.99f, 0.0f));

            Assert.True(result.Hit);
            Assert.Equal(1L, result.Amount);
        }

        [Fact]
        public void Compute_PvpSectMultiplierAndDmgUpDmgDownCap()
        {
            // ATK = 1000, DEF = 0, DmgUp = 2000 (+20%), DmgDown = 6000 (kẹp 4000 → ×0,60),
            // PvP = true (×0,5), PvpSectBp = 8170 (SECT_KIM L18 trong pvp_he_so.csv → ×0,817).
            // cuối = floor(1000 * 1,20 * 0,60 * 0,5 * 0,817) = floor(294,12) = 294.
            DamageInput input = CreateNeutralInput(atk: 1000, def: 0);
            input.Attacker.DmgUpBp = 2000;
            input.Defender.DmgDownBp = 6000;
            input.Pvp = true;
            input.PvpSectBp = 8170;

            DamageResult result = DamageCalculator.Compute(input, new FixedRandom(0.99f, 0.5f));

            Assert.Equal(294L, result.Amount);
        }

        [Fact]
        public void Compute_Lifesteal_CapsAt15PercentAndPvpTimes0Point6()
        {
            // LifestealBp = 2500 bị kẹp về 1500 (15%).
            // PvE: cuối = 1000 → hút huyết = floor(1000 * 1500 / 10000) = 150.
            DamageInput pveInput = CreateNeutralInput(atk: 1000, def: 0);
            pveInput.Attacker.LifestealBp = 2500;
            DamageResult pveRes = DamageCalculator.Compute(pveInput, new FixedRandom(0.99f, 0.5f));

            // PvP (PvpSectBp = 10000): cuối = 500 → hút huyết = floor(75 * 0,6) = 45 (TU_QUYET 13/12 soát #12).
            DamageInput pvpInput = CreateNeutralInput(atk: 1000, def: 0);
            pvpInput.Attacker.LifestealBp = 2500;
            pvpInput.Pvp = true;
            DamageResult pvpRes = DamageCalculator.Compute(pvpInput, new FixedRandom(0.99f, 0.5f));

            Assert.Equal(1000L, pveRes.Amount);
            Assert.Equal(150L, pveRes.Lifesteal);
            Assert.Equal(500L, pvpRes.Amount);
            Assert.Equal(45L, pvpRes.Lifesteal);
        }

        [Fact]
        public void Compute_VarianceRange_Applies0Point95To1Point05()
        {
            // Roll dao động = 0,0 → ×0,95 → floor(950) = 950.
            DamageInput lowInput = CreateNeutralInput(atk: 1000, def: 0);
            DamageResult lowRes = DamageCalculator.Compute(lowInput, new FixedRandom(0.99f, 0.0f));

            // Roll dao động = 0,9999 → 0,95 + 0,09999 = 1,04999 → floor(1049,99) = 1049.
            DamageInput highInput = CreateNeutralInput(atk: 1000, def: 0);
            DamageResult highRes = DamageCalculator.Compute(highInput, new FixedRandom(0.99f, 0.9999f));

            Assert.Equal(950L, lowRes.Amount);
            Assert.Equal(1049L, highRes.Amount);
        }

        [Fact]
        public void Compute_SkillCoefAndFlatDamage_AppliesInStep2()
        {
            // ATK = 500, SkillCoefBp = 15000 (150%), SkillFlat = 250 → thô = 500 * 1,5 + 250 = 1000.
            DamageInput input = CreateNeutralInput(atk: 500, def: 0);
            input.SkillCoefBp = 15000;
            input.SkillFlat = 250;

            DamageResult result = DamageCalculator.Compute(input, new FixedRandom(0.99f, 0.5f));

            Assert.Equal(1000L, result.Amount);
        }

        [Fact]
        public void DotPerTick_AppliesDefElementAndRealmWithoutCritOrVariance()
        {
            // Mục 2b: ATK = 1000, hệ số 50% → thô = 500.
            // B3: L = 0 (K = 300), DEF = 300 → giảm 50% → 250.
            // B4: Kim khắc Mộc (PvE) → ×1,25 = 312,5.
            // B5: R2 đánh R4 (d = -2) → ×0,70 = 218,75 → floor = 218.
            DamageInput input = CreateNeutralInput(atk: 1000, def: 300);
            input.SkillCoefBp = 5000;
            input.AttackerElement = Element.Kim;
            input.DefenderElement = Element.Moc;
            input.AttackerRealm = 2;
            input.DefenderRealm = 4;

            long dot = DamageCalculator.DotPerTick(input);

            Assert.Equal(218L, dot);
        }

        [Fact]
        public void Heal_NonCritCritAndPvpReduction_MatchesSection2b()
        {
            // ATK = 1000, hệ số 100%, tăng hồi +20%, giảm hồi -10% → cơ bản = 1000 * 1,0 * 1,2 * 0,9 = 1080.
            // healerCritBp = 2000 (20%) → tỉ lệ bạo hồi = 10% (0,10).
            // PvE không bạo (roll 0,10 >= 0,10): 1080.
            long normalPve = DamageCalculator.Heal(1000, 10000, 2000, 1000, false, new FixedRandom(0.10f), 2000);
            // PvE bạo (roll 0,09 < 0,10): 1080 * 1,5 = 1620.
            long critPve = DamageCalculator.Heal(1000, 10000, 2000, 1000, false, new FixedRandom(0.09f), 2000);
            // PvP bạo (×1,5 và PvP ×0,5): 1080 * 1,5 * 0,5 = 810.
            long critPvp = DamageCalculator.Heal(1000, 10000, 2000, 1000, true, new FixedRandom(0.09f), 2000);

            Assert.Equal(1080L, normalPve);
            Assert.Equal(1620L, critPve);
            Assert.Equal(810L, critPvp);
        }

        [Fact]
        public void StatCalculator_BaseStatsLevel9_MatchesCsvRow9()
        {
            // Công thức mục 1.3 ở L = 9 (khớp base_stats.csv dòng L = 9):
            // HP  = 200 + 60*9 + 3*81 = 200 + 540 + 243 = 983
            // MP  = 100 + 20*9 + 81 = 361
            // ATK = floor(20 + 6*9 + 0,3*81) = floor(98,3) = 98
            // DEF = floor(10 + 3*9 + 0,15*81) = floor(49,15) = 49
            // HIT = 100 + 5*9 = 145
            // EVA = 50 + 3*9 = 77
            StatBlock l9 = StatCalculator.CalculateBaseStats(9);

            Assert.Equal(983L, l9.Hp);
            Assert.Equal(361L, l9.Mp);
            Assert.Equal(98L, l9.Atk);
            Assert.Equal(49L, l9.Def);
            Assert.Equal(145L, l9.Hit);
            Assert.Equal(77L, l9.Eva);
        }

        [Fact]
        public void StatCalculator_BaseStatsLevel0And63_MatchCsvMilestones()
        {
            // Mốc L = 0 (Phàm nhân): HP 200, MP 100, ATK 20, DEF 10, HIT 100, EVA 50.
            // Mốc L = 63 (Vấn Đỉnh 9): HP 15887, MP 5329, ATK 1588, DEF 794, HIT 415, EVA 239.
            StatBlock l0 = StatCalculator.CalculateBaseStats(0);
            StatBlock l63 = StatCalculator.CalculateBaseStats(63);

            Assert.Equal(200L, l0.Hp);
            Assert.Equal(20L, l0.Atk);
            Assert.Equal(15887L, l63.Hp);
            Assert.Equal(5329L, l63.Mp);
            Assert.Equal(1588L, l63.Atk);
            Assert.Equal(794L, l63.Def);
            Assert.Equal(415L, l63.Hit);
            Assert.Equal(239L, l63.Eva);
        }

        [Fact]
        public void StatCalculator_Final_ScalesNumericStatsAndPreservesBp()
        {
            // Mục 1.4: percentBp = 1500 (+15%):
            // Hp 1000→1150, Mp 500→575, Atk 100→115, Def floor(50*1,15)=57,
            // Hit 100→115, Eva floor(50*1,15)=57, ElemAtk 20→23; các chỉ số bp giữ nguyên.
            StatBlock flat = new StatBlock
            {
                Hp = 1000,
                Mp = 500,
                Atk = 100,
                Def = 50,
                Hit = 100,
                Eva = 50,
                ElemAtk = 20,
                CritBp = 750,
                PenBp = 1200
            };
            flat.ElemRes[0] = 30;

            StatBlock finalStats = StatCalculator.Final(flat, 1500);

            Assert.Equal(1150L, finalStats.Hp);
            Assert.Equal(575L, finalStats.Mp);
            Assert.Equal(115L, finalStats.Atk);
            Assert.Equal(57L, finalStats.Def);
            Assert.Equal(115L, finalStats.Hit);
            Assert.Equal(57L, finalStats.Eva);
            Assert.Equal(23L, finalStats.ElemAtk);
            Assert.Equal(750, finalStats.CritBp);
            Assert.Equal(1200, finalStats.PenBp);
            Assert.Equal(30L, finalStats.ElemRes[0]);
        }

        [Fact]
        public void StatCalculator_CombatPower_MatchesHandCalculation()
        {
            // Công thức mục 6:
            // ATK(100)*2 = 200; DEF(51)*1,5 = 76,5; HP(1000)*0,2 = 200; MP(500)*0,1 = 50;
            // HIT(120) + EVA(80) = 200;
            // (CRIT 0,05 + CRIT_DMG 0,50*0,5 + CRIT_RES 0,02 + PEN 0,10 + DMG_UP 0,05 + DMG_DOWN 0,03) * 1000
            //   = (0,05 + 0,25 + 0,02 + 0,10 + 0,05 + 0,03) * 1000 = 0,50 * 1000 = 500;
            // ELEM_ATK(40)*2 = 80; Tổng_ELEM_RES(10+20+30+40+50 = 150)*0,5 = 75;
            // Tổng = 200 + 76,5 + 200 + 50 + 200 + 500 + 80 + 75 = 1381,5 → floor = 1381.
            StatBlock stats = new StatBlock
            {
                Atk = 100,
                Def = 51,
                Hp = 1000,
                Mp = 500,
                Hit = 120,
                Eva = 80,
                CritBp = 500,
                CritDmgBp = 5000,
                CritResBp = 200,
                PenBp = 1000,
                DmgUpBp = 500,
                DmgDownBp = 300,
                ElemAtk = 40,
                ElemRes = new long[] { 10, 20, 30, 40, 50 }
            };

            long power = StatCalculator.CombatPower(stats);

            Assert.Equal(1381L, power);
        }

        [Fact]
        public void PvpCoef_Interpolate_LinearBetweenMarksAndClampsOutOfRange()
        {
            // Mốc SECT_KIM từ pvp_he_so.csv: (18, 8170), (36, 9160), (54, 9510).
            // L = 0 (< 18) → 8170; L = 27 (giữa 18 và 36) → 8170 + (9160 - 8170) * 9 / 18 = 8665;
            // L = 45 (giữa 36 và 54) → 9160 + (9510 - 9160) * 9 / 18 = 9335; L = 63 (> 54) → 9510.
            (int level, int bp)[] marks =
            {
                (18, 8170),
                (36, 9160),
                (54, 9510)
            };

            Assert.Equal(8170, PvpCoef.Interpolate(0, marks));
            Assert.Equal(8170, PvpCoef.Interpolate(18, marks));
            Assert.Equal(8665, PvpCoef.Interpolate(27, marks));
            Assert.Equal(9160, PvpCoef.Interpolate(36, marks));
            Assert.Equal(9335, PvpCoef.Interpolate(45, marks));
            Assert.Equal(9510, PvpCoef.Interpolate(54, marks));
            Assert.Equal(9510, PvpCoef.Interpolate(63, marks));
        }

        [Fact]
        public void PvpCoef_Interpolate_HandlesUnsortedDecreasingMarksAndEmpty()
        {
            // Mốc SECT_THO truyền không theo thứ tự: (54, 8910), (18, 10020), (36, 9430).
            // L = 27 (giữa 18 và 36) → 10020 + (9430 - 10020) * 9 / 18 = 10020 - 295 = 9725.
            (int level, int bp)[] unsorted =
            {
                (54, 8910),
                (18, 10020),
                (36, 9430)
            };

            Assert.Equal(10020, PvpCoef.Interpolate(5, unsorted));
            Assert.Equal(9725, PvpCoef.Interpolate(27, unsorted));
            Assert.Equal(8910, PvpCoef.Interpolate(60, unsorted));
            Assert.Equal(StatBlock.BaseBp, PvpCoef.Interpolate(27, Array.Empty<(int, int)>()));
        }

        [Fact]
        public void StatBlock_Clone_DeepCopiesElemRes()
        {
            StatBlock original = new StatBlock { Atk = 100 };
            original.ElemRes[0] = 50;

            StatBlock cloned = original.Clone();
            cloned.Atk = 999;
            cloned.ElemRes[0] = 500;

            Assert.Equal(100L, original.Atk);
            Assert.Equal(50L, original.ElemRes[0]);
        }

        private static DamageInput CreateNeutralInput(long atk, long def)
        {
            return new DamageInput
            {
                Attacker = new StatBlock { Atk = atk },
                Defender = new StatBlock { Def = def },
                AttackerLevel = 0,
                AttackerRealm = 0,
                DefenderRealm = 0,
                AttackerElement = Element.None,
                DefenderElement = Element.None,
                SkillCoefBp = StatBlock.BaseBp,
                SkillFlat = 0,
                AlwaysHit = true,
                Pvp = false,
                PvpSectBp = StatBlock.BaseBp
            };
        }
    }
}
