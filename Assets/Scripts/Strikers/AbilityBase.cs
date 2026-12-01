// База способности: кулдаун на чистой логике AbilityCooldown.
using BloodStrikeClone.Logic;
using UnityEngine;

namespace BloodStrikeClone.Strikers
{
    public abstract class AbilityBase : MonoBehaviour
    {
        public float CooldownSeconds { get; protected set; }

        public bool IsReady => _cooldown == null || _cooldown.IsReady;
        public float RemainingCooldown => _cooldown == null ? 0f : _cooldown.RemainingSeconds;

        protected AbilityCooldown _cooldown;
        protected GameObject Owner { get; private set; }

        public virtual void Initialize(GameObject owner, float cooldownSeconds)
        {
            Owner = owner;
            CooldownSeconds = cooldownSeconds;
            _cooldown = new AbilityCooldown(cooldownSeconds);
        }

        /// <summary>Попытка активации. false — кулдаун или условия не выполнены.</summary>
        public abstract bool TryActivate();

        protected virtual void Update()
        {
            _cooldown?.Tick(Time.deltaTime);
        }

        protected bool StartCooldown()
        {
            return _cooldown == null || _cooldown.TryUse();
        }
    }
}
