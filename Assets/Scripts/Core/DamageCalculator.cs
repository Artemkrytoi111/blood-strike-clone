// Чистая логика: урон по частям тела и падение урона с дистанцией.
// Никаких зависимостей от UnityEngine — покрыта EditMode-тестами.
using System;

namespace BloodStrikeClone.Logic
{
    public enum BodyPart
    {
        Head,
        Chest,
        Limbs
    }

    public static class DamageCalculator
    {
        /// <summary>Итоговый урон одного попадания.</summary>
        public static float DamageForHit(
            float baseDamage,
            BodyPart part,
            float distance,
            float falloffStart,
            float falloffEnd,
            float falloffMultiplier,
            float headMultiplier,
            float limbMultiplier)
        {
            if (baseDamage <= 0f)
            {
                return 0f;
            }

            float damage = part switch
            {
                BodyPart.Head => baseDamage * headMultiplier,
                BodyPart.Limbs => baseDamage * limbMultiplier,
                _ => baseDamage,
            };

            if (distance > falloffStart && falloffMultiplier < 1f)
            {
                float span = Math.Max(0.0001f, falloffEnd - falloffStart);
                float t = Math.Min(1f, (distance - falloffStart) / span);
                damage *= 1f - (1f - falloffMultiplier) * t;
            }

            return Math.Max(0f, damage);
        }

        /// <summary>
        /// Распределение урона: сначала броня, остаток — в HP.
        /// Возвращает (урон в HP, урон в броню).
        /// </summary>
        public static (float hpDamage, float armorDamage) SplitDamage(float damage, float armor)
        {
            float armorDamage = Math.Min(Math.Max(0f, armor), Math.Max(0f, damage));
            return (Math.Max(0f, damage) - armorDamage, armorDamage);
        }
    }
}
