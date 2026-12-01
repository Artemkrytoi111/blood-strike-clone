// Хитскан-ствол: мгновенный луч, урон по IDamageable.
// Часть тела — по Hitbox на коллайдере, иначе грудь.
using BloodStrikeClone.Core;
using BloodStrikeClone.Logic;
using UnityEngine;

namespace BloodStrikeClone.Weapons
{
    public class HitscanWeapon : WeaponBase
    {
        public float maxRange = 200f;

        private float _timeSinceLastShot = 10f;

        public override bool Fire(Vector3 origin, Vector3 direction, GameObject shooter)
        {
            return DoFire(origin, direction, shooter, aiming: false);
        }

        /// <summary>Выстрел с учётом прицеливания (игрок). Разброс меньше в ADS.</summary>
        public bool FireAimed(Vector3 origin, Vector3 direction, GameObject shooter, bool aiming)
        {
            return DoFire(origin, direction, shooter, aiming);
        }

        private bool DoFire(Vector3 origin, Vector3 direction, GameObject shooter, bool aiming)
        {
            if (!ConsumeShot())
            {
                return false;
            }

            _timeSinceLastShot = 0f;
            Vector3 shotDir = ApplySpread(direction, aiming);
            if (!Physics.Raycast(origin, shotDir, out RaycastHit hit, maxRange))
            {
                return true;
            }

            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target == null || IsSelfHit(hit.collider.transform, shooter))
            {
                return true;
            }

            BodyPart part = hit.collider.GetComponent<Hitbox>()?.bodyPart ?? BodyPart.Chest;
            float damage = Data.DamageFor(part, hit.distance);
            if (target is Player.HealthController health)
            {
                health.ApplyDamage(damage, part, hit.distance, Data, shooter);
            }
            else
            {
                target.ApplyDamage(damage);
            }

            return true;
        }

        private static bool IsSelfHit(Transform hitTransform, GameObject shooter)
        {
            if (shooter == null)
            {
                return false;
            }

            Transform current = hitTransform;
            while (current != null)
            {
                if (current.gameObject == shooter)
                {
                    return true;
                }

                current = current.parent;
            }

            return false;
        }

        protected override void Update()
        {
            base.Update();
            _timeSinceLastShot += Time.deltaTime;
            if (_timeSinceLastShot > 0.5f)
            {
                ResetBurst();
            }
        }
    }
}
