// Контроллер бота: движение, обзор, стрельба. Решения — в BotBrain.
using BloodStrikeClone.Weapons;
using UnityEngine;

namespace BloodStrikeClone.AI
{
    [RequireComponent(typeof(CharacterController))]
    public class BotController : MonoBehaviour
    {
        public float walkSpeed = 3.5f;
        public float chaseSpeed = 5f;
        public float eyeHeight = 1.5f;

        public Transform Target { get; private set; }
        public Vector3 MoveTarget { get; set; }
        public bool HasMoveTarget { get; set; }
        public float MoveSpeed { get; set; }

        private CharacterController _controller;
        private HitscanWeapon _weapon;
        private float _verticalVelocity;

        public void Initialize(Transform target, WeaponData weaponData)
        {
            Target = target;
            if (weaponData != null)
            {
                _weapon = gameObject.AddComponent<HitscanWeapon>();
                _weapon.Initialize(weaponData);
            }
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            MoveSpeed = walkSpeed;
        }

        public bool HasLineOfSight(Transform target)
        {
            if (target == null)
            {
                return false;
            }

            Vector3 eye = transform.position + Vector3.up * eyeHeight;
            Vector3 targetChest = target.position + Vector3.up * 1.2f;
            Vector3 direction = targetChest - eye;
            float distance = direction.magnitude;
            if (!Physics.Raycast(eye, direction.normalized, out RaycastHit hit, distance + 0.5f))
            {
                return true;
            }

            Transform current = hit.collider.transform;
            while (current != null)
            {
                if (current == target)
                {
                    return true;
                }

                current = current.parent;
            }

            return false;
        }

        public void FaceTarget(Vector3 point)
        {
            Vector3 direction = point - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f)
            {
                return;
            }

            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }

        /// <summary>Выстрел по цели. Точность 0..1: доля выстрелов без ошибки.</summary>
        public bool ShootAt(Transform target, float accuracy)
        {
            if (_weapon == null || target == null)
            {
                return false;
            }

            Vector3 origin = transform.position + Vector3.up * eyeHeight;
            Vector3 aimPoint = target.position + Vector3.up * 1.2f;
            Vector3 direction = (aimPoint - origin).normalized;

            if (Random.value > accuracy)
            {
                direction = ApplyMissError(direction);
            }

            return _weapon.Fire(origin, direction, gameObject);
        }

        private static Vector3 ApplyMissError(Vector3 direction)
        {
            float errorDegrees = Random.Range(2f, 5f);
            float errorRadians = errorDegrees * Mathf.Deg2Rad;
            Vector3 error = Vector3.Cross(direction, Vector3.up).normalized * Random.Range(-errorRadians, errorRadians)
                + Vector3.up * Random.Range(-errorRadians, errorRadians);
            return (direction + error).normalized;
        }

        private void Update()
        {
            Vector3 move = Vector3.zero;
            if (HasMoveTarget)
            {
                Vector3 toTarget = MoveTarget - transform.position;
                toTarget.y = 0f;
                if (toTarget.magnitude > 0.5f)
                {
                    move = toTarget.normalized * MoveSpeed;
                }
            }

            if (_controller.isGrounded)
            {
                if (_verticalVelocity < 0f)
                {
                    _verticalVelocity = -2f;
                }
            }
            else
            {
                _verticalVelocity += -20f * Time.deltaTime;
            }

            _controller.Move(new Vector3(move.x, _verticalVelocity, move.z) * Time.deltaTime);
        }
    }
}
