// Барьер: объект с HP, который принимает урон пуль.
// Фаза 1: блокирует все пули. Односторонность (только чужие пули) —
// Фаза 3, когда появятся команды.
using System;
using BloodStrikeClone.Core;
using UnityEngine;

namespace BloodStrikeClone.Strikers
{
    public class Barrier : MonoBehaviour, IDamageable
    {
        public float Health { get; private set; }
        public bool IsDead { get; private set; }

        public event Action OnDestroyed;

        private float _lifetime;

        public void Initialize(float health, float lifetimeSeconds)
        {
            Health = health;
            _lifetime = lifetimeSeconds;
        }

        public void ApplyDamage(float damage)
        {
            if (IsDead || damage <= 0f)
            {
                return;
            }

            Health -= damage;
            if (Health <= 0f)
            {
                DestroyBarrier();
            }
        }

        private void Update()
        {
            if (IsDead)
            {
                return;
            }

            _lifetime -= Time.deltaTime;
            if (_lifetime <= 0f)
            {
                DestroyBarrier();
            }
        }

        private void DestroyBarrier()
        {
            if (IsDead)
            {
                return;
            }

            IsDead = true;
            OnDestroyed?.Invoke();
            Destroy(gameObject);
        }
    }
}
