// ADS (прицеливание): сужение FOV, меньше разброс, медленнее движение.
// PROPOSED: базовый FOV 100 (промт §13), в ADS — 70.
using UnityEngine;

namespace BloodStrikeClone.Weapons
{
    public class ADSController : MonoBehaviour
    {
        public float baseFieldOfView = 100f;
        public float adsFieldOfView = 70f;
        public float aimMoveSpeedMultiplier = 0.6f;

        public bool IsAiming { get; private set; }

        private Camera _camera;
        private WeaponSwitcher _switcher;
        private float _aimBlend;

        private void Awake()
        {
            _camera = GetComponentInChildren<Camera>();
            _switcher = GetComponent<WeaponSwitcher>();
        }

        public void SetAiming(bool aiming)
        {
            IsAiming = aiming;
        }

        private void Update()
        {
            float target = IsAiming ? 1f : 0f;
            float speed = 1f / Mathf.Max(0.05f, _switcher != null && _switcher.CurrentWeapon != null
                ? _switcher.CurrentWeapon.EffectiveAdsTime
                : 0.25f);
            _aimBlend = Mathf.MoveTowards(_aimBlend, target, speed * Time.deltaTime);

            if (_camera != null)
            {
                _camera.fieldOfView = Mathf.Lerp(baseFieldOfView, adsFieldOfView, _aimBlend);
            }
        }
    }
}
