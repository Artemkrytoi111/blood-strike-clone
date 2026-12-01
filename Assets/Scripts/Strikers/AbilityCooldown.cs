// Чистая логика: кулдаун способности.
// Никаких зависимостей от UnityEngine — покрыта EditMode-тестами.
using System;

namespace BloodStrikeClone.Logic
{
    public sealed class AbilityCooldown
    {
        public float CooldownSeconds { get; }

        public float RemainingSeconds { get; private set; }

        public bool IsReady => RemainingSeconds <= 0f;

        public AbilityCooldown(float cooldownSeconds)
        {
            CooldownSeconds = Math.Max(0f, cooldownSeconds);
        }

        /// <summary>Попытка использовать способность. true — использована, кулдаун запущен.</summary>
        public bool TryUse()
        {
            if (!IsReady)
            {
                return false;
            }

            RemainingSeconds = CooldownSeconds;
            return true;
        }

        public void Tick(float deltaSeconds)
        {
            if (RemainingSeconds > 0f && deltaSeconds > 0f)
            {
                RemainingSeconds = Math.Max(0f, RemainingSeconds - deltaSeconds);
            }
        }
    }
}
