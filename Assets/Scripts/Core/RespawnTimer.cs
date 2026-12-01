// Чистая логика: таймер респауна. Канон Blood Strike — 2 секунды.
// Никаких зависимостей от UnityEngine — покрыта EditMode-тестами.

namespace BloodStrikeClone.Logic
{
    public sealed class RespawnTimer
    {
        /// <summary>Базовый таймер респауна в Blood Strike — 2 секунды (канон, промт §9).</summary>
        public const float RespawnDelaySeconds = 2f;

        /// <summary>Разрешён ли респаун вообще (в финальной фазе матча — нет).</summary>
        public bool RespawnAllowed { get; set; } = true;

        public bool IsDead { get; private set; }

        public float RemainingSeconds { get; private set; }

        public bool IsReady => !IsDead;

        public void Kill()
        {
            IsDead = true;
            RemainingSeconds = RespawnDelaySeconds;
        }

        public void Tick(float deltaSeconds)
        {
            if (!IsDead || !RespawnAllowed || deltaSeconds <= 0f)
            {
                return;
            }

            RemainingSeconds -= deltaSeconds;
            if (RemainingSeconds <= 0f)
            {
                RemainingSeconds = 0f;
                IsDead = false;
            }
        }
    }
}
