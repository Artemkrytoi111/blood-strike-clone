using BloodStrikeClone.Logic;
using NUnit.Framework;

namespace BloodStrikeClone.Tests
{
    public class RespawnTimerTests
    {
        [Test]
        public void Kill_StartsTwoSecondTimer()
        {
            var timer = new RespawnTimer();
            timer.Kill();
            Assert.IsTrue(timer.IsDead);
            Assert.AreEqual(RespawnTimer.RespawnDelaySeconds, timer.RemainingSeconds, 0.001f);
            Assert.AreEqual(2f, RespawnTimer.RespawnDelaySeconds, 0.001f);
        }

        [Test]
        public void Tick_DoesNotRespawnEarly()
        {
            var timer = new RespawnTimer();
            timer.Kill();
            timer.Tick(1.9f);
            Assert.IsTrue(timer.IsDead);
        }

        [Test]
        public void Tick_RespawnsAfterTwoSeconds()
        {
            var timer = new RespawnTimer();
            timer.Kill();
            timer.Tick(1f);
            timer.Tick(1f);
            Assert.IsTrue(timer.IsReady);
            Assert.IsFalse(timer.IsDead);
        }

        [Test]
        public void FinalPhase_NoRespawn()
        {
            var timer = new RespawnTimer { RespawnAllowed = false };
            timer.Kill();
            timer.Tick(10f);
            Assert.IsTrue(timer.IsDead);
        }
    }
}
