// Лечение: бинты и аптечки, с временем и прерыванием уроном.
// PROPOSED: бинт +25 HP за 3 с, аптечка +100 HP за 5 с.
using UnityEngine;

namespace BloodStrikeClone.Player
{
    public class HealingController : MonoBehaviour
    {
        public enum HealType
        {
            Bandage,
            Medkit
        }

        public bool IsHealing { get; private set; }

        private HealthController _health;
        private HealType _currentType;
        private float _healTimer;
        private float _healDuration;

        private void Awake()
        {
            _health = GetComponent<HealthController>();
            if (_health != null)
            {
                _health.OnDamaged += _ => CancelHeal();
            }
        }

        public void StartHeal(HealType type)
        {
            if (IsHealing || _health == null || _health.IsDead || _health.Health >= HealthController.MaxHealth)
            {
                return;
            }

            _currentType = type;
            _healDuration = type == HealType.Bandage ? 3f : 5f;
            _healTimer = 0f;
            IsHealing = true;
        }

        public void CancelHeal()
        {
            IsHealing = false;
        }

        private void Update()
        {
            if (!IsHealing || _health == null)
            {
                return;
            }

            _healTimer += Time.deltaTime;
            if (_healTimer >= _healDuration)
            {
                IsHealing = false;
                _health.Heal(_currentType == HealType.Bandage ? 25f : HealthController.MaxHealth);
            }
        }
    }
}
