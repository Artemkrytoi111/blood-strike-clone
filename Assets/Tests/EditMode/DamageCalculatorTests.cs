using BloodStrikeClone.Logic;
using NUnit.Framework;

namespace BloodStrikeClone.Tests
{
    public class DamageCalculatorTests
    {
        [Test]
        public void Headshot_MultipliesBaseDamage()
        {
            float damage = DamageCalculator.DamageForHit(25f, BodyPart.Head, 10f, 20f, 50f, 0.6f, 1.6f, 0.8f);
            Assert.AreEqual(40f, damage, 0.001f);
        }

        [Test]
        public void LimbHit_ReducesDamage()
        {
            float damage = DamageCalculator.DamageForHit(25f, BodyPart.Limbs, 10f, 20f, 50f, 0.6f, 1.6f, 0.8f);
            Assert.AreEqual(20f, damage, 0.001f);
        }

        [Test]
        public void Falloff_ReducesDamageWithDistance()
        {
            float close = DamageCalculator.DamageForHit(25f, BodyPart.Chest, 10f, 20f, 50f, 0.6f, 1.6f, 0.8f);
            float far = DamageCalculator.DamageForHit(25f, BodyPart.Chest, 50f, 20f, 50f, 0.6f, 1.6f, 0.8f);
            float mid = DamageCalculator.DamageForHit(25f, BodyPart.Chest, 35f, 20f, 50f, 0.6f, 1.6f, 0.8f);
            Assert.AreEqual(25f, close, 0.001f);
            Assert.AreEqual(15f, far, 0.001f);
            Assert.AreEqual(20f, mid, 0.001f);
        }

        [Test]
        public void SplitDamage_ArmorAbsorbsFirst()
        {
            var (hp, armor) = DamageCalculator.SplitDamage(40f, 25f);
            Assert.AreEqual(15f, hp, 0.001f);
            Assert.AreEqual(25f, armor, 0.001f);
        }

        [Test]
        public void SplitDamage_NoArmor_AllGoesToHp()
        {
            var (hp, armor) = DamageCalculator.SplitDamage(40f, 0f);
            Assert.AreEqual(40f, hp, 0.001f);
            Assert.AreEqual(0f, armor, 0.001f);
        }
    }
}
