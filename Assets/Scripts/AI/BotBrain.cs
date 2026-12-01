// Мозг бота: патруль → погоня → бой. PROPOSED: реакция 0.5 с,
// точность 0.45, дистанция обнаружения 30 м, дистанция боя 22 м.
using UnityEngine;

namespace BloodStrikeClone.AI
{
    [RequireComponent(typeof(BotController))]
    public class BotBrain : MonoBehaviour
    {
        public float detectionRange = 30f;
        public float attackRange = 22f;
        public float reactionSeconds = 0.5f;
        public float accuracy = 0.45f;
        public float arenaHalfSize = 25f;

        private enum State
        {
            Patrol,
            Chase,
            Attack
        }

        private BotController _controller;
        private State _state = State.Patrol;
        private Vector3 _patrolPoint;
        private float _acquiredTime;
        private float _burstLeft;
        private float _pauseTimer;

        private void Awake()
        {
            _controller = GetComponent<BotController>();
            PickPatrolPoint();
        }

        private void Update()
        {
            Transform target = _controller.Target;
            if (target == null || !target.gameObject.activeSelf)
            {
                Patrol();
                return;
            }

            float distance = Vector3.Distance(transform.position, target.position);
            bool visible = distance <= detectionRange && _controller.HasLineOfSight(target);

            if (visible && _state == State.Patrol)
            {
                _state = State.Chase;
                _acquiredTime = Time.time;
            }

            switch (_state)
            {
                case State.Patrol:
                    Patrol();
                    break;
                case State.Chase:
                    if (!visible)
                    {
                        _state = State.Patrol;
                        break;
                    }

                    if (distance <= attackRange)
                    {
                        _state = State.Attack;
                        _burstLeft = 4f;
                    }
                    else
                    {
                        _controller.MoveSpeed = _controller.chaseSpeed;
                        _controller.MoveTarget = target.position;
                        _controller.HasMoveTarget = true;
                        _controller.FaceTarget(target.position);
                    }

                    break;
                case State.Attack:
                    if (!visible || distance > attackRange + 4f)
                    {
                        _state = State.Chase;
                        break;
                    }

                    _controller.HasMoveTarget = false;
                    _controller.FaceTarget(target.position);
                    Attack(target);
                    break;
            }
        }

        private void Patrol()
        {
            _controller.MoveSpeed = _controller.walkSpeed;
            _controller.HasMoveTarget = true;
            _controller.MoveTarget = _patrolPoint;
            if (Vector3.Distance(transform.position, _patrolPoint) < 1.5f)
            {
                PickPatrolPoint();
            }
        }

        private void Attack(Transform target)
        {
            if (Time.time - _acquiredTime < reactionSeconds)
            {
                return;
            }

            if (_pauseTimer > 0f)
            {
                _pauseTimer -= Time.deltaTime;
                return;
            }

            if (_burstLeft > 0f)
            {
                if (_controller.ShootAt(target, accuracy))
                {
                    _burstLeft -= 1f;
                }

                if (_burstLeft <= 0f)
                {
                    _pauseTimer = 0.8f;
                    _burstLeft = 4f;
                }
            }
        }

        private void PickPatrolPoint()
        {
            _patrolPoint = new Vector3(
                Random.Range(-arenaHalfSize, arenaHalfSize),
                0f,
                Random.Range(-arenaHalfSize, arenaHalfSize));
        }
    }
}
