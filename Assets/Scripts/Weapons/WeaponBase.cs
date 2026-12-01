// Базовый ствол: магазин, перезарядка, темп, разброс, обвесы.
// Конкретная баллистика — в подклассах (HitscanWeapon).
using BloodStrikeClone.Logic;
using UnityEngine;

namespace BloodStrikeClone.Weapons
{
    public abstract class WeaponBase : MonoBehaviour
    {
        public WeaponData Data { get; private set; }
        public AttachmentSystem Attachments { get; } = new();

        public int AmmoInMagazine { get; private set; }
        public bool IsReloading { get; private set; }
        public bool IsAutomatic => Data != null && Data.automatic;

        /// <summary>Фаза 1: запас патронов бесконечный (лут с патронами — Фаза 3).</summary>
        public bool InfiniteReserveAmmo => true;

        public Transform Muzzle { get; private set; }

        public event System.Action<WeaponBase> OnFired;
        public event System.Action<WeaponBase> OnReloaded;

        public int MagazineSize => Data == null
            ? 0
            : Mathf.Max(1, Data.magazineSize + Attachments.MagazineSizeBonus);

        public float EffectiveRecoilVertical => Data == null
            ? 0f
            : Data.recoilVertical * Attachments.RecoilMultiplier;

        public float EffectiveRecoilHorizontal => Data == null
            ? 0f
            : Data.recoilHorizontal * Attachments.RecoilMultiplier;

        public float EffectiveFireInterval => Data == null
            ? 0.1f
            : 60f / Mathf.Max(1f, Data.fireRateRpm * Attachments.RpmMultiplier);

        public float EffectiveAdsTime => Data == null
            ? 0.25f
            : Data.adsTimeSeconds * Attachments.AdsTimeMultiplier;

        private float _fireCooldown;
        private float _reloadTimer;
        private int _shotsInBurst;
        private RecoilPattern _recoilPattern;

        public virtual void Initialize(WeaponData data)
        {
            Data = data;
            AmmoInMagazine = MagazineSize;
            _recoilPattern = new RecoilPattern(
                EffectiveRecoilVertical, EffectiveRecoilHorizontal);

            Muzzle = new GameObject("Muzzle").transform;
            Muzzle.SetParent(transform, false);
            Muzzle.localPosition = new Vector3(0f, -0.05f, 0.6f);
        }

        public bool CanFire()
        {
            return Data != null && !IsReloading && AmmoInMagazine > 0 && _fireCooldown <= 0f;
        }

        /// <summary>Кик текущего выстрела очереди (детерминированный паттерн).</summary>
        public (float pitch, float yaw) NextRecoilOffset()
        {
            return _recoilPattern == null
                ? (0f, 0f)
                : _recoilPattern.OffsetForShot(_shotsInBurst);
        }

        public abstract bool Fire(Vector3 origin, Vector3 direction, GameObject shooter);

        protected bool ConsumeShot()
        {
            if (!CanFire())
            {
                return false;
            }

            AmmoInMagazine--;
            _fireCooldown = EffectiveFireInterval;
            _shotsInBurst++;
            OnFired?.Invoke(this);
            return true;
        }

        protected Vector3 ApplySpread(Vector3 direction, bool aiming)
        {
            float spreadDegrees = Data == null
                ? 1f
                : aiming
                    ? Data.spreadAds * Attachments.SpreadAdsMultiplier
                    : Data.spreadHip;
            float spreadRadians = spreadDegrees * Mathf.Deg2Rad;
            Vector3 spreadDir = direction
                + transform.right * Random.Range(-spreadRadians, spreadRadians)
                + transform.up * Random.Range(-spreadRadians, spreadRadians);
            return spreadDir.normalized;
        }

        public void StartReload()
        {
            if (Data == null || IsReloading || AmmoInMagazine >= MagazineSize)
            {
                return;
            }

            IsReloading = true;
            _reloadTimer = Data.reloadSeconds;
        }

        protected virtual void Update()
        {
            if (_fireCooldown > 0f)
            {
                _fireCooldown -= Time.deltaTime;
            }

            if (IsReloading)
            {
                _reloadTimer -= Time.deltaTime;
                if (_reloadTimer <= 0f)
                {
                    IsReloading = false;
                    AmmoInMagazine = MagazineSize;
                    OnReloaded?.Invoke(this);
                }
            }
        }

        protected void ResetBurst()
        {
            _shotsInBurst = 0;
        }
    }
}
