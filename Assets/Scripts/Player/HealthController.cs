// Здоровье: 100 HP (канон, промт §7). Урон сначала идёт в броню,
// остаток — в HP. Смерть — событие, на которое реагирует MatchManager.
using System;
using BloodStrikeClone.Core;
using BloodStrikeClone.Logic;
using UnityEngine;

namespace BloodStrikeClone.Player
{
    public class HealthController : MonoBehaviour, IDamageable
    {
        public const float MaxHealth = 100f;

        public float Health { get; private set; } = MaxHealth;
        public bool IsDead { get; private set; }

        /// <summary>Кто нанёс последний урон (для учёта убийств).</summary>
        public GameObject LastAttacker { get; private set; }

        public event Action<float> OnDamaged;
        public event Action<HealthController> OnDied;
        public event Action<float> OnHealed;

        private ArmorController _armor;

        private void Awake()
        {
            _armor = GetComponent<ArmorController>();
        }

        public void ApplyDamage(float damage, BodyPart part, float distance, Weapons.WeaponData weapon, GameObject attacker = null)
        {
            if (IsDead || damage <= 0f)
            {
                return;
            }

            LastAttacker = attacker;

            float finalDamage = weapon != null
                ? weapon.DamageFor(part, distance)
                : DamageCalculator.DamageForHit(damage, part, distance, 20f, 50f, 0.6f, 1.6f, 0.8f);

            ApplyDamageRaw(finalDamage);
        }

        public void ApplyDamage(float damage)
        {
            ApplyDamageRaw(damage);
        }

        private void ApplyDamageRaw(float damage)
        {
            if (IsDead || damage <= 0f)
            {
                return;
            }

            float remaining = damage;
            if (_armor != null)
            {
                remaining = _armor.AbsorbDamage(damage);
            }

            Health -= remaining;
            OnDamaged?.Invoke(damage);

            if (Health <= 0f)
            {
                Health = 0f;
                IsDead = true;
                OnDied?.Invoke(this);
            }
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f)
            {
                return;
            }

            Health = Mathf.Min(MaxHealth, Health + amount);
            OnHealed?.Invoke(amount);
        }

        public void ResetHealth()
        {
            Health = MaxHealth;
            IsDead = false;
        }
    }
}
