// Чистая логика: сколько выстрелов и сколько времени нужно на убийство.
// Никаких зависимостей от UnityEngine — покрыта EditMode-тестами.
using System;

namespace BloodStrikeClone.Logic
{
    public static class TTKCalculator
    {
        public static int ShotsToKill(float hp, float damagePerShot)
        {
            if (damagePerShot <= 0f || hp <= 0f)
            {
                return int.MaxValue;
            }

            return (int)Math.Ceiling(hp / damagePerShot);
        }

        /// <summary>
        /// Время от первого выстрела до смертельного. Первый выстрел — в момент 0.
        /// </summary>
        public static float TimeToKill(float rpm, int shotsToKill)
        {
            if (shotsToKill <= 1 || rpm <= 0f)
            {
                return 0f;
            }

            return (shotsToKill - 1) * (60f / rpm);
        }

        public static float TimeToKill(float rpm, float hp, float damagePerShot)
        {
            return TimeToKill(rpm, ShotsToKill(hp, damagePerShot));
        }
    }
}
