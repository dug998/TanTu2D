using Game.Shared.Model;
using Game.Shared.Net;
using Xunit;

namespace Game.Tests
{
    public class RulesTests
    {
        [Theory]
        [InlineData("Ab", true)]
        [InlineData("VươngLâm", true)]
        [InlineData("Đạo123", true)]
        [InlineData("A", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        [InlineData("Vương Lâm", false)]
        [InlineData("abc_def", false)]
        [InlineData("Mườihaikýtựnè", false)]
        [InlineData("Mườihaikýtựn", true)]
        public void NameRules_LengthAndCharacters(string name, bool expected)
        {
            Assert.Equal(expected, NameRules.IsValid(name));
        }

        [Fact]
        public void MoveDir_AllDirectionsUnitLength_StopIsZero()
        {
            for (byte dir = 0; dir < MoveDir.Count; dir++)
            {
                Assert.InRange(MoveDir.ToVector(dir).Length, 0.999f, 1.001f);
                Vec2 v = MoveDir.ToVector(dir);
                Assert.Equal(dir, MoveDir.FromVector(v.X, v.Y));
            }

            Assert.Equal(Vec2.Zero, MoveDir.ToVector(MoveDir.Stop));
            Assert.Equal(MoveDir.Stop, MoveDir.FromVector(0f, 0f));
            Assert.False(MoveDir.IsValid(8));
            Assert.True(MoveDir.IsValid(MoveDir.Stop));
        }

        [Fact]
        public void MoveDir_UpIsTwo_RightIsZero()
        {
            Assert.Equal(2, MoveDir.FromVector(0f, 1f));
            Assert.Equal(0, MoveDir.FromVector(1f, 0f));
            Assert.Equal(6, MoveDir.FromVector(0f, -1f));
        }

        [Theory]
        [InlineData(10000, 4f)]
        [InlineData(11000, 4.4f)]
        public void Speed_FromSectBasisPoints(int bp, float expected)
        {
            Assert.Equal(expected, MoveRules.SpeedFromBp(bp), 3);
        }
    }
}
