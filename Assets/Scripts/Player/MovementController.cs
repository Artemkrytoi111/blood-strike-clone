// Движение FPS: бег, спринт, присед, прыжок. Скорость зависит от оружия.
// PROPOSED (не канон промта): ходьба 5 м/с, спринт 7.5, присед 2.5.
using UnityEngine;

namespace BloodStrikeClone.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class MovementController : MonoBehaviour
    {
        public float walkSpeed = 5f;
        public float sprintSpeed = 7.5f;
        public float crouchSpeed = 2.5f;
        public float jumpVelocity = 5.5f;
        public float gravity = -20f;
        public float standingHeight = 1.8f;
        public float crouchHeight = 1.2f;

        public Vector3 Velocity { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsCrouching { get; private set; }
        public float CurrentSpeed => new Vector3(Velocity.x, 0f, Velocity.z).magnitude;

        /// <summary>Внешняя скорость (слайд, паркур) — перебивает ввод, пока активна.</summary>
        public Vector3 OverrideVelocity { get; set; }
        public bool OverrideActive { get; set; }

        private CharacterController _controller;
        private SlideController _slide;
        private ParkourController _parkour;
        private Weapons.WeaponSwitcher _weapons;
        private Vector2 _moveInput;
        private bool _sprintInput;
        private bool _crouchInput;
        private float _verticalVelocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _slide = GetComponent<SlideController>();
            _parkour = GetComponent<ParkourController>();
            _weapons = GetComponent<Weapons.WeaponSwitcher>();
        }

        public void SetMoveInput(Vector2 move, bool sprint, bool crouch)
        {
            _moveInput = move;
            _sprintInput = sprint;
            _crouchInput = crouch;
        }

        public void Jump()
        {
            if (!_controller.isGrounded)
            {
                return;
            }

            if (_slide != null && _slide.IsSliding)
            {
                _slide.CancelSlide();
            }

            _verticalVelocity = jumpVelocity;
        }

        private void Update()
        {
            bool sliding = _slide != null && _slide.IsSliding;
            bool vaulting = _parkour != null && _parkour.IsVaulting;
            if (vaulting)
            {
                return;
            }

            IsCrouching = _crouchInput || sliding;
            _controller.height = IsCrouching ? crouchHeight : standingHeight;

            IsSprinting = _sprintInput && _moveInput.y > 0.1f && !IsCrouching && !sliding;

            float speed = IsCrouching ? crouchSpeed : IsSprinting ? sprintSpeed : walkSpeed;
            if (_weapons != null && _weapons.CurrentWeapon != null)
            {
                speed *= _weapons.CurrentWeapon.Data.moveSpeedMultiplier;
            }

            if (_weapons != null && _weapons.IsAiming)
            {
                speed *= 0.6f;
            }

            Vector3 horizontal;
            if (OverrideActive)
            {
                horizontal = OverrideVelocity;
            }
            else
            {
                Vector3 wishDir = (transform.forward * _moveInput.y + transform.right * _moveInput.x).normalized;
                horizontal = wishDir * speed;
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
                float gravityScale = _parkour != null && _parkour.IsWallRunning
                    ? _parkour.WallRunGravityMultiplier
                    : 1f;
                _verticalVelocity += gravity * gravityScale * Time.deltaTime;
            }

            Velocity = new Vector3(horizontal.x, _verticalVelocity, horizontal.z);
            _controller.Move(Velocity * Time.deltaTime);
        }
    }
}
