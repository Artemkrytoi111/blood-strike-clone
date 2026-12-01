// FPS-контроллер игрока: обзор мышью, ввод, маршрутизация в подсистемы.
// Клавиши (промт §7): WASD — движение, Shift — спринт, Space — прыжок,
// C/Ctrl — присесть/слайд, Q/E — наклон, R — перезарядка, 1/2 — оружие,
// 4 — способность страйкера, F — взаимодействие.
using UnityEngine;
using UnityEngine.InputSystem;

namespace BloodStrikeClone.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Обзор")]
        public float mouseSensitivity = 1.5f;
        public float baseFieldOfView = 100f;
        public float leanAngle = 12f;

        [Header("Ссылки")]
        public Camera playerCamera;

        public MovementController Movement { get; private set; }
        public SlideController Slide { get; private set; }
        public ParkourController Parkour { get; private set; }
        public HealthController Health { get; private set; }
        public ArmorController Armor { get; private set; }
        public HealingController Healing { get; private set; }
        public Weapons.WeaponSwitcher WeaponSwitcher { get; private set; }
        public Weapons.RecoilController Recoil { get; private set; }
        public Weapons.ADSController ADS { get; private set; }
        public Strikers.StrikerBase Striker { get; private set; }

        private float _pitch;
        private float _yaw;

        private void Awake()
        {
            Movement = GetComponent<MovementController>();
            Slide = GetComponent<SlideController>();
            Parkour = GetComponent<ParkourController>();
            Health = GetComponent<HealthController>();
            Armor = GetComponent<ArmorController>();
            Healing = GetComponent<HealingController>();
            WeaponSwitcher = GetComponent<Weapons.WeaponSwitcher>();
            Recoil = GetComponent<Weapons.RecoilController>();
            ADS = GetComponent<Weapons.ADSController>();
            Striker = GetComponent<Strikers.StrikerBase>();

            if (playerCamera == null)
            {
                playerCamera = GetComponentInChildren<Camera>();
            }
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (playerCamera != null)
            {
                playerCamera.fieldOfView = baseFieldOfView;
            }
        }

        private void Update()
        {
            if (Health != null && Health.IsDead)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (keyboard == null || mouse == null)
            {
                return;
            }

            HandleLook(mouse);
            HandleMovement(keyboard);
            HandleWeapons(keyboard, mouse);
            HandleAbility(keyboard);
            HandleHeal(keyboard);
        }

        private void HandleLook(Mouse mouse)
        {
            Vector2 delta = mouse.delta.ReadValue();
            _yaw += delta.x * mouseSensitivity * 0.1f;
            _pitch -= delta.y * mouseSensitivity * 0.1f;
            _pitch = Mathf.Clamp(_pitch, -89f, 89f);
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);

            float lean = 0f;
            if (Keyboard.current.qKey.isPressed) lean += leanAngle;
            if (Keyboard.current.eKey.isPressed) lean -= leanAngle;

            if (playerCamera != null)
            {
                float recoilPitch = Recoil != null ? Recoil.PitchOffset : 0f;
                float recoilYaw = Recoil != null ? Recoil.YawOffset : 0f;
                playerCamera.transform.localRotation = Quaternion.Euler(_pitch + recoilPitch, recoilYaw, lean);
            }
        }

        private void HandleMovement(Keyboard keyboard)
        {
            Vector2 move = Vector2.zero;
            if (keyboard.wKey.isPressed) move.y += 1f;
            if (keyboard.sKey.isPressed) move.y -= 1f;
            if (keyboard.dKey.isPressed) move.x += 1f;
            if (keyboard.aKey.isPressed) move.x -= 1f;
            move = Vector2.ClampMagnitude(move, 1f);

            bool sprint = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            bool crouchHeld = keyboard.cKey.isPressed || keyboard.leftCtrlKey.isPressed;

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                if (Parkour != null && Parkour.TryVault())
                {
                    // Перепрыгнули препятствие вместо обычного прыжка.
                }
                else
                {
                    Movement?.Jump();
                }
            }

            if (crouchHeld && sprint && Slide != null)
            {
                Slide.TryStartSlide();
            }
            else if (!crouchHeld && Slide != null && Slide.IsSliding)
            {
                Slide.CancelSlide();
            }

            Movement?.SetMoveInput(move, sprint, crouchHeld);
        }

        private void HandleWeapons(Keyboard keyboard, Mouse mouse)
        {
            if (WeaponSwitcher == null)
            {
                return;
            }

            bool fireHeld = mouse.leftButton.isPressed;
            bool firePressed = mouse.leftButton.wasPressedThisFrame;
            WeaponSwitcher.SetFireInput(fireHeld, firePressed);

            bool aiming = mouse.rightButton.isPressed;
            WeaponSwitcher.SetAiming(aiming);

            if (keyboard.rKey.wasPressedThisFrame)
            {
                WeaponSwitcher.StartReload();
            }

            if (keyboard.digit1Key.wasPressedThisFrame)
            {
                WeaponSwitcher.EquipSlot(0);
            }

            if (keyboard.digit2Key.wasPressedThisFrame)
            {
                WeaponSwitcher.EquipSlot(1);
            }
        }

        private void HandleAbility(Keyboard keyboard)
        {
            if (keyboard.digit4Key.wasPressedThisFrame)
            {
                Striker?.ActivateAbility();
            }
        }

        private void HandleHeal(Keyboard keyboard)
        {
            // Фаза 1: H — бинт, J — аптечка. В Фазе 5 — через инвентарь/колесо.
            if (keyboard.hKey.wasPressedThisFrame)
            {
                Healing?.StartHeal(HealingController.HealType.Bandage);
            }

            if (keyboard.jKey.wasPressedThisFrame)
            {
                Healing?.StartHeal(HealingController.HealType.Medkit);
            }
        }
    }
}
