// Паркур: vault (перепрыгивание препятствий до 1.2 м) и wall-run.
// Зиплайны и глайдер — Фаза 3 (карта Valley).
using UnityEngine;

namespace BloodStrikeClone.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class ParkourController : MonoBehaviour
    {
        public float vaultMaxHeight = 1.2f;
        public float vaultDuration = 0.45f;
        public float wallRunGravityMultiplier = 0.15f;
        public float wallRunMinSpeed = 4f;

        public bool IsVaulting { get; private set; }
        public bool IsWallRunning { get; private set; }
        public float WallRunGravityMultiplier => IsWallRunning ? wallRunGravityMultiplier : 1f;

        private CharacterController _controller;
        private MovementController _movement;
        private float _vaultTime;
        private Vector3 _vaultStart;
        private Vector3 _vaultEnd;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _movement = GetComponent<MovementController>();
        }

        /// <summary>Попытка перепрыгнуть препятствие впереди. true — vault начался.</summary>
        public bool TryVault()
        {
            if (IsVaulting || _controller == null)
            {
                return false;
            }

            Vector3 origin = transform.position + Vector3.up * 0.9f;
            if (!Physics.Raycast(origin, transform.forward, out RaycastHit hit, 1.3f))
            {
                return false;
            }

            if (hit.point.y - transform.position.y > vaultMaxHeight)
            {
                return false;
            }

            Vector3 headCheck = transform.position + Vector3.up * 1.6f;
            if (Physics.Raycast(headCheck, transform.forward, 1.3f))
            {
                return false;
            }

            Vector3 landing = hit.point + transform.forward * 0.7f;
            landing.y = hit.point.y + 0.05f;
            if (!Physics.Raycast(landing + Vector3.up * 0.5f, Vector3.down, out _, 1f))
            {
                return false;
            }

            _vaultStart = transform.position;
            _vaultEnd = landing;
            _vaultTime = 0f;
            IsVaulting = true;
            return true;
        }

        private void Update()
        {
            if (IsVaulting)
            {
                _vaultTime += Time.deltaTime;
                float t = Mathf.Clamp01(_vaultTime / vaultDuration);
                Vector3 pos = Vector3.Lerp(_vaultStart, _vaultEnd, t);
                pos.y += Mathf.Sin(t * Mathf.PI) * 0.3f;
                transform.position = pos;
                if (t >= 1f)
                {
                    IsVaulting = false;
                }

                return;
            }

            UpdateWallRun();
        }

        private void UpdateWallRun()
        {
            bool wasRunning = IsWallRunning;
            IsWallRunning = false;

            if (_controller == null || _controller.isGrounded)
            {
                return;
            }

            if (_movement == null || _movement.CurrentSpeed < wallRunMinSpeed)
            {
                return;
            }

            Vector3 chest = transform.position + Vector3.up * 1.2f;
            bool wallLeft = Physics.Raycast(chest, -transform.right, 1.2f);
            bool wallRight = Physics.Raycast(chest, transform.right, 1.2f);
            IsWallRunning = wallLeft || wallRight;

            if (IsWallRunning && !wasRunning)
            {
                // Лёгкое притяжение к стене, чтобы не отлипать.
                Vector3 towardWall = wallLeft ? -transform.right : transform.right;
                _controller.Move(towardWall * 0.5f * Time.deltaTime);
            }
        }
    }
}
