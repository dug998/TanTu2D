using System;
using System.Collections.Generic;
using Game.Shared.Map;
using Game.Shared.Model;
using Game.Shared.Skill;
using Xunit;

namespace Game.Tests
{
    /// <summary>Kiểm thử bộ máy chiêu và buff (Game.Shared.Skill): toán kỹ năng, hình học, buff, điều kiện.</summary>
    public class SkillTests
    {
        [Fact]
        public void SkillShapes_Parse_ParsesAllValidValues_AndThrowsOnUnknown()
        {
            Assert.Equal(SkillShape.Don, SkillShapes.Parse("DON"));
            Assert.Equal(SkillShape.Thang, SkillShapes.Parse("THANG"));
            Assert.Equal(SkillShape.Non, SkillShapes.Parse("NON"));
            Assert.Equal(SkillShape.TronQuanh, SkillShapes.Parse("TRON_QUANH"));
            Assert.Equal(SkillShape.TronDiem, SkillShapes.Parse("TRON_DIEM"));
            Assert.Equal(SkillShape.Luot, SkillShapes.Parse("LUOT"));
            Assert.Equal(SkillShape.Buff, SkillShapes.Parse("BUFF"));
            Assert.Equal(SkillShape.Hoi, SkillShapes.Parse("HOI"));
            Assert.Equal(SkillShape.TrieuHoi, SkillShapes.Parse("TRIEU_HOI"));
            Assert.Equal(SkillShape.BiDong, SkillShapes.Parse("BI_DONG"));

            Assert.Throws<FormatException>(() => SkillShapes.Parse("KHONG_TON_TAI"));
            Assert.Throws<FormatException>(() => SkillShapes.Parse(""));
            Assert.Throws<FormatException>(() => SkillShapes.Parse(null));
        }

        [Fact]
        public void SkillMath_Lerp_InterpolatesAndClampsLevel()
        {
            Assert.Equal(12000, SkillMath.Lerp(12000, 16500, 1));
            Assert.Equal(16500, SkillMath.Lerp(12000, 16500, 10));
            Assert.Equal(14000, SkillMath.Lerp(12000, 16500, 5));
            Assert.Equal(12000, SkillMath.Lerp(12000, 16500, 0));
            Assert.Equal(16500, SkillMath.Lerp(12000, 16500, 11));

            var fixedDuration = new SkillEffectRow { ThoiGianLv1Ms = 6000, ThoiGianLv10Ms = 0 };
            Assert.Equal(6000, SkillMath.DurationMs(fixedDuration, 1));
            Assert.Equal(6000, SkillMath.DurationMs(fixedDuration, 10));

            var scalingDuration = new SkillEffectRow { ThoiGianLv1Ms = 2000, ThoiGianLv10Ms = 2900 };
            Assert.Equal(2000, SkillMath.DurationMs(scalingDuration, 1));
            Assert.Equal(2500, SkillMath.DurationMs(scalingDuration, 6));
            Assert.Equal(2900, SkillMath.DurationMs(scalingDuration, 10));

            Assert.Equal(1.5f, SkillMath.Tiles(150));
        }

        [Fact]
        public void SkillMath_MaxLevelForRealm_And_MpCost_MatchRules()
        {
            Assert.Equal(4, SkillMath.MaxLevelForRealm(0));
            Assert.Equal(4, SkillMath.MaxLevelForRealm(1));
            Assert.Equal(5, SkillMath.MaxLevelForRealm(2));
            Assert.Equal(10, SkillMath.MaxLevelForRealm(7));
            Assert.Equal(10, SkillMath.MaxLevelForRealm(9));

            Assert.Equal(20L, SkillMath.MpCost(1000L, 200));
            Assert.Equal(1L, SkillMath.MpCost(10L, 1));
            Assert.Equal(0L, SkillMath.MpCost(1000L, 0));
        }

        [Fact]
        public void SkillGeometry_InLine_ChecksAxisWidthAndBehind()
        {
            var origin = new Vec2(0f, 0f);
            var dir = new Vec2(1f, 0f);
            float length = 4f;
            float width = 2f;

            // Điểm trên trục trong tầm trúng
            Assert.True(SkillGeometry.InLine(origin, dir, length, width, new Vec2(2f, 0f), 0f));
            // Điểm ở rìa ngang trong width/2 trúng
            Assert.True(SkillGeometry.InLine(origin, dir, length, width, new Vec2(2f, 0.9f), 0f));
            // Lệch ngang quá width/2 trượt
            Assert.False(SkillGeometry.InLine(origin, dir, length, width, new Vec2(2f, 1.2f), 0f));
            // Chạm rìa nhờ targetRadius vẫn trúng
            Assert.True(SkillGeometry.InLine(origin, dir, length, width, new Vec2(2f, 1.2f), 0.3f));
            // Quá tầm chiều dài trượt
            Assert.False(SkillGeometry.InLine(origin, dir, length, width, new Vec2(4.5f, 0f), 0f));
            // Sau lưng trượt
            Assert.False(SkillGeometry.InLine(origin, dir, length, width, new Vec2(-0.5f, 0f), 0.3f));
        }

        [Fact]
        public void SkillGeometry_InCone_120Deg_ChecksAngleRangeAndOrigin()
        {
            var origin = new Vec2(0f, 0f);
            var dir = new Vec2(1f, 0f);
            float length = 4f;
            float angleDeg = 120f;

            Vec2 at50Deg = CreatePolarPoint(origin, 3f, 50.0);
            Vec2 at70Deg = CreatePolarPoint(origin, 3f, 70.0);
            Vec2 outOfRange = CreatePolarPoint(origin, 4.5f, 10.0);

            Assert.True(SkillGeometry.InCone(origin, dir, length, angleDeg, at50Deg, 0f));
            Assert.False(SkillGeometry.InCone(origin, dir, length, angleDeg, at70Deg, 0f));
            Assert.False(SkillGeometry.InCone(origin, dir, length, angleDeg, outOfRange, 0f));
            // Điểm trùng origin luôn trúng
            Assert.True(SkillGeometry.InCone(origin, dir, length, angleDeg, origin, 0f));

            // Kiểm tra Normalize với vector gần 0 và InCircle
            Assert.Equal(new Vec2(1f, 0f), SkillGeometry.Normalize(Vec2.Zero));
            Assert.True(SkillGeometry.InCircle(origin, 2f, new Vec2(2.2f, 0f), 0.3f));
            Assert.False(SkillGeometry.InCircle(origin, 2f, new Vec2(2.6f, 0f), 0.3f));
        }

        [Fact]
        public void SkillGeometry_ResolveDash_StopsBeforeSolidAndBounds_AndMovesFullWhenClear()
        {
            var gridWithWall = new CollisionGrid(10, 3, Vec2.Zero);
            gridWithWall.SetCell(5, 0, CellType.Solid);
            gridWithWall.SetCell(5, 1, CellType.Solid);
            gridWithWall.SetCell(5, 2, CellType.Solid);

            // Gặp tường ở x=5: dừng trước x=5 (X < 5 và >= 4.5)
            Vec2 stoppedAtWall = SkillGeometry.ResolveDash(gridWithWall, new Vec2(1.5f, 1.5f), new Vec2(1f, 0f), 6f);
            Assert.True(stoppedAtWall.X < 5f && stoppedAtWall.X >= 4.5f);
            Assert.Equal(1.5f, stoppedAtWall.Y);

            // Không tường: tới đủ 4 ô
            var openGrid = new CollisionGrid(10, 3, Vec2.Zero);
            Vec2 fullDash = SkillGeometry.ResolveDash(openGrid, new Vec2(1.5f, 1.5f), new Vec2(1f, 0f), 4f);
            Assert.True(Vec2.Approximately(new Vec2(5.5f, 1.5f), fullDash, 1e-4f));

            // Ra ngoài biên: dừng trong biên [MinX, MaxX)
            Vec2 stoppedAtBound = SkillGeometry.ResolveDash(openGrid, new Vec2(8.5f, 1.5f), new Vec2(1f, 0f), 4f);
            Assert.True(stoppedAtBound.X >= openGrid.MinX && stoppedAtBound.X < openGrid.MaxX);
            Assert.True(stoppedAtBound.X >= 9.5f);

            // Grid null: đi thẳng đủ quãng
            Vec2 noGridDash = SkillGeometry.ResolveDash(null, new Vec2(1f, 2f), new Vec2(0f, 1f), 5f);
            Assert.True(Vec2.Approximately(new Vec2(1f, 7f), noGridDash, 1e-4f));
        }

        [Fact]
        public void BuffSet_ApplyRules_And_StatModBp_WorkAsSpecified()
        {
            var set = new BuffSet();

            // LAY_LON: giữ giá trị lớn và thời gian hết hạn lớn hơn
            BuffRow slowRow = CreateSlowBuffRow();
            Assert.Equal(BuffChange.Added, set.Apply(slowRow, 10L, 3000, 2000, 1000L, 500L, 1));
            Assert.Equal(BuffChange.Refreshed, set.Apply(slowRow, 20L, 2000, 4000, 1000L, 700L, 2));

            BuffInstance slowInst = set.Get(slowRow.Id);
            Assert.NotNull(slowInst);
            Assert.Equal(3000, slowInst.ValueBp);
            Assert.Equal(10L, slowInst.SourceId);
            Assert.Equal(5000L, slowInst.ExpireMs);

            Assert.Equal(BuffChange.Refreshed, set.Apply(slowRow, 30L, 4500, 1000, 1000L, 900L, 5));
            Assert.Equal(4500, slowInst.ValueBp);
            Assert.Equal(30L, slowInst.SourceId);
            Assert.Equal(900L, slowInst.SourceAtk);
            Assert.Equal(5, slowInst.SourceLevel);
            Assert.Equal(5000L, slowInst.ExpireMs);

            // LAM_MOI: thay giá trị, nguồn và đặt lại ExpireMs
            BuffRow burnRow = CreateBurnBuffRow();
            Assert.Equal(BuffChange.Added, set.Apply(burnRow, 1L, 3500, 3000, 1000L, 400L, 10));
            Assert.Equal(BuffChange.Refreshed, set.Apply(burnRow, 2L, 2000, 2000, 1500L, 250L, 1));
            BuffInstance burnInst = set.Get(burnRow.Id);
            Assert.Equal(2000, burnInst.ValueBp);
            Assert.Equal(2L, burnInst.SourceId);
            Assert.Equal(3500L, burnInst.ExpireMs);

            // CONG_TANG: cộng tầng tới TangToiDa
            BuffRow poisonRow = CreatePoisonStackBuffRow(maxStacks: 3);
            Assert.Equal(BuffChange.Added, set.Apply(poisonRow, 5L, 2000, 8000, 1000L, 600L, 1));
            Assert.Equal(1, set.Get(poisonRow.Id).Stacks);
            Assert.Equal(BuffChange.Refreshed, set.Apply(poisonRow, 5L, 2200, 8000, 2000L, 600L, 2));
            Assert.Equal(2, set.Get(poisonRow.Id).Stacks);
            Assert.Equal(BuffChange.Refreshed, set.Apply(poisonRow, 5L, 2500, 8000, 3000L, 600L, 3));
            Assert.Equal(3, set.Get(poisonRow.Id).Stacks);
            Assert.Equal(BuffChange.Refreshed, set.Apply(poisonRow, 5L, 2500, 8000, 4000L, 600L, 3));
            Assert.Equal(3, set.Get(poisonRow.Id).Stacks);
            Assert.Equal(12000L, set.Get(poisonRow.Id).ExpireMs);

            // StatModBp: buff xấu trả dấu âm và bị kẹp bởi GioiHanTongBp
            var statSet = new BuffSet();
            BuffRow slow1 = CreateSlowBuffRow(); // MOVE_SPD, XAU, cap 7000
            BuffRow slow2 = new BuffRow
            {
                Id = "BUFF_UYAP",
                Nhom = "GIAM",
                Tot = false,
                TangToiDa = 1,
                LuatGanLai = "LAY_LON",
                ChiSo = "MOVE_SPD",
                GioiHanTongBp = 3000
            };
            statSet.Apply(slow1, 1L, 5000, 5000, 0L, 0L, 1);
            Assert.Equal(-5000, statSet.StatModBp("MOVE_SPD"));

            statSet.Apply(slow2, 2L, 4000, 5000, 0L, 0L, 1);
            // -5000 + (-4000) = -9000 -> kẹp theo cap lớn nhất 7000 => -7000
            Assert.Equal(-7000, statSet.StatModBp("MOVE_SPD"));

            // Buff tốt trả dấu dương và kẹp theo cap
            var defBuff = new BuffRow
            {
                Id = "BUFF_TANG_THU",
                Nhom = "TANG",
                Tot = true,
                TangToiDa = 2,
                LuatGanLai = "CONG_TANG",
                ChiSo = "DEF",
                GioiHanTongBp = 6000
            };
            statSet.Apply(defBuff, 1L, 4000, 5000, 0L, 0L, 1);
            Assert.Equal(4000, statSet.StatModBp("DEF"));
            statSet.Apply(defBuff, 1L, 4000, 5000, 0L, 0L, 1);
            // 4000 × 2 = 8000 -> kẹp 6000
            Assert.Equal(6000, statSet.StatModBp("DEF"));
        }

        [Fact]
        public void BuffSet_Tick_TriggersThreeTicksAndExpiresAt3000()
        {
            var set = new BuffSet();
            BuffRow burnRow = CreateBurnBuffRow(); // TickMs = 1000
            set.Apply(burnRow, 1L, 2000, 3000, 0L, 1000L, 1);

            var dueTicks = new List<BuffInstance>();
            var expired = new List<BuffInstance>();

            // Tại 500ms: chưa tới nhịp tick đầu
            set.Tick(500L, dueTicks, expired);
            Assert.Empty(dueTicks);
            Assert.Empty(expired);
            Assert.Single(set.Active);

            // Tại 1000ms: tick lần 1
            dueTicks.Clear();
            expired.Clear();
            set.Tick(1000L, dueTicks, expired);
            Assert.Single(dueTicks);
            Assert.Empty(expired);
            Assert.Single(set.Active);

            // Tại 2000ms: tick lần 2
            dueTicks.Clear();
            expired.Clear();
            set.Tick(2000L, dueTicks, expired);
            Assert.Single(dueTicks);
            Assert.Empty(expired);
            Assert.Single(set.Active);

            // Tại 3000ms: tick lần 3 và hết hạn
            dueTicks.Clear();
            expired.Clear();
            set.Tick(3000L, dueTicks, expired);
            Assert.Single(dueTicks);
            Assert.Single(expired);
            Assert.Empty(set.Active);
            Assert.False(set.Has(burnRow.Id));
        }

        [Fact]
        public void BuffSet_Flags_And_BuffRules_ResolveForBoss()
        {
            var set = new BuffSet();
            Assert.False(set.BlocksMove);
            Assert.False(set.BlocksAttack);
            Assert.False(set.BlocksSkill);
            Assert.False(set.ImmuneToControl);

            BuffRow rootRow = new BuffRow
            {
                Id = "BUFF_TROI",
                Nhom = "KHONG_CHE",
                Tot = false,
                TangToiDa = 1,
                LuatGanLai = "LAM_MOI",
                ChanDiChuyen = true,
                ChanDanhThuong = false,
                ChanThanThong = false,
                LenBoss = "DOI_THANH_CHAM_50"
            };
            BuffRow immuneRow = new BuffRow
            {
                Id = "BUFF_MIEN_KC",
                Nhom = "TANG",
                Tot = true,
                TangToiDa = 1,
                LuatGanLai = "LAM_MOI",
                LenBoss = "BINH_THUONG"
            };
            BuffRow bleedRow = new BuffRow
            {
                Id = "BUFF_CHAYMAU",
                Nhom = "GAY_HAI",
                Tot = false,
                TangToiDa = 1,
                LuatGanLai = "LAM_MOI",
                LenBoss = "MIEN"
            };
            BuffRow chamRow = CreateSlowBuffRow();

            set.Apply(rootRow, 1L, 0, 2000, 0L, 0L, 1);
            Assert.True(set.BlocksMove);
            Assert.False(set.BlocksAttack);
            Assert.False(set.BlocksSkill);

            set.Apply(immuneRow, 1L, 0, 1000, 0L, 0L, 1);
            Assert.True(set.ImmuneToControl);

            Assert.True(BuffRules.IsControl(rootRow));
            Assert.False(BuffRules.IsControl(chamRow));

            BuffRow resolvedRoot = BuffRules.ResolveForBoss(rootRow, chamRow, out bool skipRoot);
            Assert.False(skipRoot);
            Assert.Same(chamRow, resolvedRoot);

            BuffRow resolvedBleed = BuffRules.ResolveForBoss(bleedRow, chamRow, out bool skipBleed);
            Assert.True(skipBleed);
            Assert.Null(resolvedBleed);

            BuffRow resolvedNormal = BuffRules.ResolveForBoss(chamRow, chamRow, out bool skipNormal);
            Assert.False(skipNormal);
            Assert.Same(chamRow, resolvedNormal);
        }

        [Fact]
        public void SkillConditions_Check_And_BonusVsBuffBp_WorkCorrectly()
        {
            var targetBuffs = new BuffSet();

            var targetHasBuffEffect = new SkillEffectRow
            {
                Id = "EF_TEST_COND",
                DieuKien = "TARGET_HAS_BUFF",
                DieuKienThamSo = "BUFF_CHAM;BUFF_DONGBANG"
            };
            var firstHitEffect = new SkillEffectRow
            {
                Id = "EF_TEST_FIRST",
                DieuKien = "FIRST_HIT"
            };
            var noConditionEffect = new SkillEffectRow
            {
                Id = "EF_TEST_NONE",
                DieuKien = ""
            };

            Assert.True(SkillConditions.Check(noConditionEffect, targetBuffs, firstHit: false));
            Assert.True(SkillConditions.Check(firstHitEffect, targetBuffs, firstHit: true));
            Assert.False(SkillConditions.Check(firstHitEffect, targetBuffs, firstHit: false));
            Assert.False(SkillConditions.Check(targetHasBuffEffect, targetBuffs, firstHit: true));

            // Có BUFF_DONGBANG (1 trong 2 buff) -> đúng
            targetBuffs.Apply(CreateFreezeBuffRow(), 1L, 0, 2000, 0L, 0L, 1);
            Assert.True(SkillConditions.Check(targetHasBuffEffect, targetBuffs, firstHit: false));

            // BonusVsBuffBp: kiểm tra cả BuffId và DieuKienThamSo
            var passiveIce = new SkillEffectRow
            {
                Id = "EF_THUY_P02_1",
                Loai = "BONUS_VS_BUFF",
                GiaTriLv1 = 500,
                GiaTriLv10 = 1400,
                BuffId = "BUFF_CHAM",
                DieuKienThamSo = "BUFF_CHAM;BUFF_DONGBANG"
            };
            var passiveFire = new SkillEffectRow
            {
                Id = "EF_HOA_P02_1",
                Loai = "BONUS_VS_BUFF",
                GiaTriLv1 = 500,
                GiaTriLv10 = 1400,
                BuffId = "BUFF_THIEU"
            };
            var unrelatedPassive = new SkillEffectRow
            {
                Id = "EF_KIM_P01_1",
                Loai = "STAT_MOD",
                GiaTriLv1 = 200,
                GiaTriLv10 = 1200
            };

            var passives = new[] { passiveIce, passiveFire, unrelatedPassive };
            var levels = new[] { 10, 1, 10 };

            // Mục tiêu chỉ có BUFF_DONGBANG -> khớp passiveIce (lv10 = 1400), không khớp passiveFire
            Assert.Equal(1400, SkillConditions.BonusVsBuffBp(passives, levels, targetBuffs));

            // Gắn thêm BUFF_THIEU -> cộng thêm passiveFire (lv1 = 500) => 1900
            targetBuffs.Apply(CreateBurnBuffRow(), 1L, 2000, 3000, 0L, 500L, 1);
            Assert.Equal(1900, SkillConditions.BonusVsBuffBp(passives, levels, targetBuffs));

            // Gắn thêm BUFF_CHAM -> passiveIce vẫn chỉ cộng 1 lần (không cộng đúp)
            targetBuffs.Apply(CreateSlowBuffRow(), 1L, 2500, 2000, 0L, 0L, 1);
            Assert.Equal(1900, SkillConditions.BonusVsBuffBp(passives, levels, targetBuffs));
        }

        private static Vec2 CreatePolarPoint(Vec2 origin, float radius, double angleDeg)
        {
            double rad = angleDeg * (Math.PI / 180.0);
            return new Vec2(
                origin.X + radius * (float)Math.Cos(rad),
                origin.Y + radius * (float)Math.Sin(rad));
        }

        private static BuffRow CreateSlowBuffRow()
        {
            return new BuffRow
            {
                Id = "BUFF_CHAM",
                Nhom = "GIAM",
                Tot = false,
                TangToiDa = 1,
                LuatGanLai = "LAY_LON",
                LenBoss = "BINH_THUONG",
                ChiSo = "MOVE_SPD",
                GioiHanTongBp = 7000
            };
        }

        private static BuffRow CreateFreezeBuffRow()
        {
            return new BuffRow
            {
                Id = "BUFF_DONGBANG",
                Nhom = "KHONG_CHE",
                Tot = false,
                TangToiDa = 1,
                LuatGanLai = "LAM_MOI",
                ChanDiChuyen = true,
                ChanDanhThuong = true,
                ChanThanThong = true,
                NgatVanChieu = true,
                LenBoss = "DOI_THANH_CHAM_50"
            };
        }

        private static BuffRow CreateBurnBuffRow()
        {
            return new BuffRow
            {
                Id = "BUFF_THIEU",
                Nhom = "GAY_HAI",
                Tot = false,
                TangToiDa = 1,
                LuatGanLai = "LAM_MOI",
                LenBoss = "BINH_THUONG",
                TickMs = 1000,
                TickLoai = "DMG_PCT_ATK",
                KieuSt = "DOT_THIEU"
            };
        }

        private static BuffRow CreatePoisonStackBuffRow(int maxStacks)
        {
            return new BuffRow
            {
                Id = "BUFF_DOC_TANG",
                Nhom = "GAY_HAI",
                Tot = false,
                TangToiDa = maxStacks,
                LuatGanLai = "CONG_TANG",
                LenBoss = "BINH_THUONG",
                TickMs = 1000,
                TickLoai = "DMG_PCT_ATK",
                KieuSt = "DOT_DOC"
            };
        }
    }
}
