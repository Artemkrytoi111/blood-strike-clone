using BloodStrikeClone.Logic;
using NUnit.Framework;

namespace BloodStrikeClone.Tests
{
    public class TTKCalculatorTests
    {
        [Test]
        public void M4A1_ChestShots_4Shots_026Seconds()
        {
            // PROPOSED: M4A1, 25 урона в грудь, 700 RPM, цель 100 HP.
            int shots = TTKCalculator.ShotsToKill(100f, 25f);
            float ttk = TTKCalculator.TimeToKill(700f, shots);
            Assert.AreEqual(4, shots);
            Assert.AreEqual(0.257f, ttk, 0.01f);
        }

        [Test]
        public void Kar98k_ChestShots_2Shots_15Seconds()
        {
            // PROPOSED: Kar98k, 85 урона в грудь, 40 RPM, цель 100 HP.
            int shots = TTKCalculator.ShotsToKill(100f, 85f);
            float ttk = TTKCalculator.TimeToKill(40f, shots);
            Assert.AreEqual(2, shots);
            Assert.AreEqual(1.5f, ttk, 0.001f);
        }

        [Test]
        public void OneShotKill_TTKIsZero()
        {
            Assert.AreEqual(0f, TTKCalculator.TimeToKill(600f, 1), 0.001f);
        }

        [Test]
        public void ZeroDamage_NeverKills()
        {
            Assert.AreEqual(int.MaxValue, TTKCalculator.ShotsToKill(100f, 0f));
        }
    }
}
