using BloodStrikeClone.Logic;
using NUnit.Framework;

namespace BloodStrikeClone.Tests
{
    public class SlidePhysicsTests
    {
        [Test]
        public void Speed_DecaysLinearly()
        {
            Assert.AreEqual(9f, SlidePhysics.SpeedAt(9f, 0f, 4f), 0.001f);
            Assert.AreEqual(5f, SlidePhysics.SpeedAt(9f, 1f, 4f), 0.001f);
            Assert.AreEqual(0f, SlidePhysics.SpeedAt(9f, 3f, 4f), 0.001f);
        }

        [Test]
        public void Distance_MatchesIntegral()
        {
            // 9 м/с, спад 4 м/с²: остановка через 2.25 с, путь 10.125 м.
            Assert.AreEqual(10.125f, SlidePhysics.Distance(9f, 10f, 4f), 0.001f);
            Assert.AreEqual(2.25f, SlidePhysics.Duration(9f, 4f), 0.001f);
        }

        [Test]
        public void Distance_ClampsAtStopTime()
        {
            float d1 = SlidePhysics.Distance(9f, 2.25f, 4f);
            float d2 = SlidePhysics.Distance(9f, 100f, 4f);
            Assert.AreEqual(d1, d2, 0.001f);
        }
    }
}
