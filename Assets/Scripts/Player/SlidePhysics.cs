// Чистая логика: физика слайда (подката). Скорость линейно падает
// от начальной до нуля; дистанция — интеграл скорости.
// Никаких зависимостей от UnityEngine — покрыта EditMode-тестами.
using System;

namespace BloodStrikeClone.Logic
{
    public static class SlidePhysics
    {
        public static float SpeedAt(float initialSpeed, float elapsedSeconds, float decayPerSecond)
        {
            return Math.Max(0f, initialSpeed - decayPerSecond * elapsedSeconds);
        }

        public static float Distance(float initialSpeed, float durationSeconds, float decayPerSecond)
        {
            if (decayPerSecond <= 0f)
            {
                return initialSpeed * Math.Max(0f, durationSeconds);
            }

            float stopTime = initialSpeed / decayPerSecond;
            float t = Math.Min(Math.Max(0f, durationSeconds), stopTime);
            return initialSpeed * t - 0.5f * decayPerSecond * t * t;
        }

        public static float Duration(float initialSpeed, float decayPerSecond)
        {
            if (decayPerSecond <= 0f)
            {
                return float.PositiveInfinity;
            }

            return Math.Max(0f, initialSpeed / decayPerSecond);
        }
    }
}
