// Смена оружия: 2 слота, создание стволов, огонь, перезарядка, ADS.
// Вьюмодель Фазы 1 — куб-заглушка; Фаза 2 заменит на FBX из Blender.
using UnityEngine;

namespace BloodStrikeClone.Weapons
{
    public class WeaponSwitcher : MonoBehaviour
    {
        public WeaponBase CurrentWeapon { get; private set; }
        public int CurrentSlot { get; private set; }
        public bool IsAiming => _ads != null && _ads.IsAiming;

        private readonly WeaponBase[] _slots = new WeaponBase[2];
        private ADSController _ads;
        private RecoilController _recoil;
        private Camera _camera;
        private bool _fireHeld;
        private bool _firePressedEdge;

        private void Awake()
        {
            _ads = GetComponent<ADSController>();
            _recoil = GetComponent<RecoilController>();
            _camera = GetComponentInChildren<Camera>();
        }

        /// <summary>Выдать оружие в слоты. Вызывается из MatchManager при спауне.</summary>
        public void Initialize(WeaponData primary, WeaponData secondary)
        {
            _slots[0] = CreateWeapon(primary, "WeaponSlot0");
            _slots[1] = CreateWeapon(secondary, "WeaponSlot1");
            EquipSlot(0);
        }

        public void GiveWeapon(WeaponData data)
        {
            _slots[CurrentSlot] = CreateWeapon(data, $"WeaponSlot{CurrentSlot}");
            EquipSlot(CurrentSlot);
        }

        public void EquipSlot(int slot)
        {
            if (slot < 0 || slot > 1 || _slots[slot] == null)
            {
                return;
            }

            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i] != null)
                {
                    _slots[i].gameObject.SetActive(i == slot);
                }
            }

            CurrentSlot = slot;
            CurrentWeapon = _slots[slot];
        }

        public void SetFireInput(bool held, bool pressedEdge)
        {
            _fireHeld = held;
            _firePressedEdge = pressedEdge;
        }

        public void SetAiming(bool aiming)
        {
            _ads?.SetAiming(aiming);
        }

        public void StartReload()
        {
            CurrentWeapon?.StartReload();
        }

        private void Update()
        {
            if (CurrentWeapon == null || _camera == null)
            {
                return;
            }

            bool wantFire = CurrentWeapon.IsAutomatic ? _fireHeld : _firePressedEdge;
            if (!wantFire)
            {
                return;
            }

            Vector3 origin = _camera.transform.position;
            Vector3 direction = _camera.transform.forward;

            // Кик берём ДО выстрела: первый выстрел очереди — индекс 0.
            (float pitch, float yaw) = CurrentWeapon.NextRecoilOffset();

            bool fired = CurrentWeapon is HitscanWeapon hitscan
                ? hitscan.FireAimed(origin, direction, gameObject, IsAiming)
                : CurrentWeapon.Fire(origin, direction, gameObject);

            if (fired)
            {
                _recoil?.AddRecoil(pitch, yaw);
            }
        }

        private WeaponBase CreateWeapon(WeaponData data, string slotName)
        {
            if (data == null)
            {
                return null;
            }

            GameObject weaponObject = new GameObject(slotName);
            weaponObject.transform.SetParent(_camera != null ? _camera.transform : transform, false);
            weaponObject.transform.localPosition = new Vector3(0.25f, -0.22f, 0.5f);

            // Вьюмодель-заглушка Фазы 1. Фаза 2: FBX из Blender.
            GameObject viewmodel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            viewmodel.name = "ViewmodelPlaceholder";
            viewmodel.transform.SetParent(weaponObject.transform, false);
            viewmodel.transform.localScale = new Vector3(0.08f, 0.12f, 0.7f);
            Object.Destroy(viewmodel.GetComponent<Collider>());

            HitscanWeapon weapon = weaponObject.AddComponent<HitscanWeapon>();
            weapon.Initialize(data);
            weaponObject.SetActive(false);
            return weapon;
        }
    }
}
