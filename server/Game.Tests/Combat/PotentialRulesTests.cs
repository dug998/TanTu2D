using Game.Shared.Combat;
using Xunit;

namespace Game.Tests.Combat
{
    /// <summary>Kiểm thử quy tắc tiềm năng (mục 1.1): tổng điểm, chặn 60% và cộng chỉ số.</summary>
    public class PotentialRulesTests
    {
        [Fact]
        public void TotalPoints_PhamNhanLevel0_Returns20()
        {
            // Khởi đầu Phàm nhân (level 0, 0 đột phá): 20 + 5*0 + 10*0 = 20.
            Assert.Equal(20, PotentialRules.TotalPoints(0, 0));
        }

        [Fact]
        public void TotalPoints_VanDinh9_Returns395()
        {
            // Vấn Đỉnh tầng 9 (level 63, 6 lần đột phá): 20 + 5*63 + 10*6 = 20 + 315 + 60 = 395.
            Assert.Equal(395, PotentialRules.TotalPoints(63, 6));
        }

        [Fact]
        public void CanAdd_AtExact60PercentCap_ReturnsTrue()
        {
            // Tổng = 20 → 60% = 12; tổng = 395 → 60% = floor(237,0) = 237.
            Potential empty = new Potential();

            Assert.True(PotentialRules.CanAdd(empty, 20, 12, 0, 0, 0));
            Assert.True(PotentialRules.CanAdd(empty, 395, 237, 0, 0, 0));
        }

        [Fact]
        public void CanAdd_Exceeds60PercentCap_ReturnsFalse()
        {
            // Tổng = 20 → 60% = 12; cộng 13 vào một tiềm năng → bị chặn.
            Potential current = new Potential(10, 0, 0, 0);

            Assert.False(PotentialRules.CanAdd(current, 20, 3, 0, 0, 0));
            Assert.True(PotentialRules.CanAdd(current, 20, 2, 0, 0, 0));
        }

        [Fact]
        public void CanAdd_Floors60PercentCapWhenNotExactInteger()
        {
            // Tổng = 21 → 60% = 12,6 → làm tròn xuống = 12 (13 bị chặn, 12 hợp lệ).
            Potential empty = new Potential();

            Assert.True(PotentialRules.CanAdd(empty, 21, 12, 0, 0, 0));
            Assert.False(PotentialRules.CanAdd(empty, 21, 13, 0, 0, 0));
        }

        [Fact]
        public void CanAdd_ExceedsTotalPoints_ReturnsFalse()
        {
            // Tổng = 20, đã cộng 10 + 5 = 15 (còn 5 điểm).
            // Cộng thêm (0, 0, 3, 3) = +6 → tổng 21 > 20 dù mỗi chỉ số <= 12 → sai.
            Potential current = new Potential(10, 5, 0, 0);

            Assert.False(PotentialRules.CanAdd(current, 20, 0, 0, 3, 3));
            Assert.True(PotentialRules.CanAdd(current, 20, 0, 0, 3, 2));
        }

        [Fact]
        public void CanAdd_NegativeDelta_ReturnsFalse()
        {
            // Không cho trừ điểm bằng CanAdd (tẩy điểm phải dùng PIL_TAYTUY).
            Potential current = new Potential(5, 0, 0, 0);

            Assert.False(PotentialRules.CanAdd(current, 20, -1, 0, 0, 0));
        }

        [Fact]
        public void Apply_Melee_AppliesLucAndThanAndMp()
        {
            // Cận chiến (Kim, Thổ, Hỏa): Lực +3 Công, Ngộ Tính +1 Công & +15 MP.
            // Luc = 10, Than = 4 → Atk += 10*3 + 4*1 = 34; Mp += 4*15 = 60.
            StatBlock stats = new StatBlock { Atk = 20, Mp = 100 };
            Potential potential = new Potential(10, 4, 0, 0);

            PotentialRules.Apply(stats, potential, melee: true);

            Assert.Equal(54L, stats.Atk);
            Assert.Equal(160L, stats.Mp);
        }

        [Fact]
        public void Apply_Ranged_AppliesLucAndThanAndMp()
        {
            // Tầm xa (Thủy, Mộc): Lực +1 Công, Ngộ Tính +3 Công & +15 MP.
            // Luc = 10, Than = 4 → Atk += 10*1 + 4*3 = 22; Mp += 4*15 = 60.
            StatBlock stats = new StatBlock { Atk = 20, Mp = 100 };
            Potential potential = new Potential(10, 4, 0, 0);

            PotentialRules.Apply(stats, potential, melee: false);

            Assert.Equal(42L, stats.Atk);
            Assert.Equal(160L, stats.Mp);
        }

        [Fact]
        public void Apply_ThanPhap_AddsHitEvaAndCritBp()
        {
            // Thân Pháp = 10: +30 HIT, +20 EVA, +20 bp Bạo kích (500 → 520).
            StatBlock stats = new StatBlock { Hit = 100, Eva = 50 };
            Potential potential = new Potential(0, 0, 10, 0);

            PotentialRules.Apply(stats, potential, melee: true);

            Assert.Equal(130L, stats.Hit);
            Assert.Equal(70L, stats.Eva);
            Assert.Equal(520, stats.CritBp);
        }

        [Fact]
        public void Apply_CanCot_FloorsTotalDefSum()
        {
            // Căn Cốt: +25 HP, +1,5 Thủ (làm tròn xuống trên tổng).
            // CanCot = 1 → HP +25, DEF +floor(1,5) = +1.
            // CanCot = 3 → HP +75, DEF +floor(4,5) = +4 (không phải 3 * 1 = 3).
            // CanCot = 4 → HP +100, DEF +floor(6,0) = +6.
            StatBlock s1 = new StatBlock { Hp = 200, Def = 10 };
            StatBlock s3 = new StatBlock { Hp = 200, Def = 10 };
            StatBlock s4 = new StatBlock { Hp = 200, Def = 10 };

            PotentialRules.Apply(s1, new Potential(0, 0, 0, 1), melee: true);
            PotentialRules.Apply(s3, new Potential(0, 0, 0, 3), melee: true);
            PotentialRules.Apply(s4, new Potential(0, 0, 0, 4), melee: true);

            Assert.Equal(225L, s1.Hp);
            Assert.Equal(11L, s1.Def);
            Assert.Equal(275L, s3.Hp);
            Assert.Equal(14L, s3.Def);
            Assert.Equal(300L, s4.Hp);
            Assert.Equal(16L, s4.Def);
        }
    }
}
