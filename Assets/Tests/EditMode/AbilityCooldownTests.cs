using BloodStrikeClone.Logic;
using NUnit.Framework;

namespace BloodStrikeClone.Tests
{
    public class AbilityCooldownTests
    {
        [Test]
        public void TryUse_StartsCooldown()
        {
            var cd = new AbilityCooldown(45f);
            Assert.IsTrue(cd.TryUse());
            Assert.IsFalse(cd.IsReady);
            Assert.AreEqual(45f, cd.RemainingSeconds, 0.001f);
        }

        [Test]
        public void TryUse_BlockedWhileCoolingDown()
        {
            var cd = new AbilityCooldown(45f);
            cd.TryUse();
            Assert.IsFalse(cd.TryUse());
        }

        [Test]
        public void Tick_ReadiesAfterCooldown()
        {
            var cd = new AbilityCooldown(45f);
            cd.TryUse();
            cd.Tick(44.9f);
            Assert.IsFalse(cd.IsReady);
            cd.Tick(0.2f);
            Assert.IsTrue(cd.IsReady);
            Assert.IsTrue(cd.TryUse());
        }
    }
}
