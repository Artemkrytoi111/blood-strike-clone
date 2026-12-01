using BloodStrikeClone.Logic;
using NUnit.Framework;

namespace BloodStrikeClone.Tests
{
    public class RecoilPatternTests
    {
        [Test]
        public void SameShotIndex_SameOffset()
        {
            var pattern = new RecoilPattern(1.2f, 0.5f);
            var a = pattern.OffsetForShot(4);
            var b = pattern.OffsetForShot(4);
            Assert.AreEqual(a.pitch, b.pitch, 0.0001f);
            Assert.AreEqual(a.yaw, b.yaw, 0.0001f);
        }

        [Test]
        public void Pitch_GrowsWithShotIndex()
        {
            var pattern = new RecoilPattern(1.2f, 0.5f);
            float first = pattern.OffsetForShot(0).pitch;
            float tenth = pattern.OffsetForShot(9).pitch;
            Assert.Greater(tenth, first);
        }

        [Test]
        public void Yaw_StaysWithinHorizontalKick()
        {
            var pattern = new RecoilPattern(1.2f, 0.5f);
            for (int i = 0; i < 40; i++)
            {
                float yaw = pattern.OffsetForShot(i).yaw;
                Assert.LessOrEqual(System.Math.Abs(yaw), 0.5f + 0.0001f);
            }
        }
    }
}
