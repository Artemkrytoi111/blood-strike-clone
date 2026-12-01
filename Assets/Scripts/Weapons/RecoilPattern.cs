// Чистая логика: детерминированный паттерн отдачи.
// Вертикаль растёт с номером выстрела в очереди, горизонталь —
// синусоида (влево-вправо). Один и тот же индекс всегда даёт
// один и тот же кик — спрей можно выучить и контролировать.
using System;

namespace BloodStrikeClone.Logic
{
    public sealed class RecoilPattern
    {
        private readonly float _vertical;
        private readonly float _horizontal;

        public RecoilPattern(float verticalKick, float horizontalKick)
        {
            _vertical = Math.Max(0f, verticalKick);
            _horizontal = Math.Max(0f, horizontalKick);
        }

        /// <summary>Инкрементальный кик выстрела N (0 — первый выстрел очереди).</summary>
        public (float pitch, float yaw) OffsetForShot(int shotIndex)
        {
            int n = Math.Max(0, shotIndex);
            float pitch = _vertical * (1f + 0.1f * Math.Min(n, 10));
            float yaw = _horizontal * (float)Math.Sin(n * 0.9);
            return (pitch, yaw);
        }
    }
}
