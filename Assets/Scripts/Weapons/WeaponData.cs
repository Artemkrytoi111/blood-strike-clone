// Баланс одного ствола. ВСЕ цифры — здесь, не в коде.
// Числа по умолчанию — PROPOSED (не канон промта), ждут утверждения
// пользователя. Канон из промта: только классы оружия и мета-тиры.
using BloodStrikeClone.Logic;
using UnityEngine;

namespace BloodStrikeClone.Weapons
{
    public enum WeaponClass
    {
        AR,
        SMG,
        LMG,
        Sniper,
        Marksman,
        Shotgun,
        Pistol,
        Special
    }

    [CreateAssetMenu(fileName = "WeaponData", menuName = "BloodStrike/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        public string displayName = "M4A1";
        public WeaponClass weaponClass = WeaponClass.AR;

        [TextArea]
        public string balanceNotes = "PROPOSED defaults — not canonical, awaiting user approval.";

        [Header("Урон")]
        public float damageChest = 25f;
        public float headMultiplier = 1.6f;
        public float limbMultiplier = 0.8f;

        [Header("Темп и магазин")]
        public float fireRateRpm = 700f;
        public int magazineSize = 30;
        public float reloadSeconds = 2.2f;
        public bool automatic = true;

        [Header("Отдача и разброс")]
        public float recoilVertical = 1.2f;
        public float recoilHorizontal = 0.5f;
        public float spreadHip = 2.5f;
        public float spreadAds = 0.3f;

        [Header("Прочее")]
        public float adsTimeSeconds = 0.25f;
        public float moveSpeedMultiplier = 1f;
        public float falloffStart = 20f;
        public float falloffEnd = 50f;
        public float falloffMultiplier = 0.6f;

        public float FireInterval => 60f / Mathf.Max(1f, fireRateRpm);

        public float DamageFor(BodyPart part, float distance)
        {
            return DamageCalculator.DamageForHit(
                damageChest, part, distance,
                falloffStart, falloffEnd, falloffMultiplier,
                headMultiplier, limbMultiplier);
        }
    }
}
