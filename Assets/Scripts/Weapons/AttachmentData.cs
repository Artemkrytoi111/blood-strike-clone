// Данные одного обвеса. Обвес меняет цифры ствола множителями.
// PROPOSED: значения по умолчанию ждут утверждения пользователя.
using UnityEngine;

namespace BloodStrikeClone.Weapons
{
    public enum AttachmentSlot
    {
        Barrel,
        Muzzle,
        Magazine,
        Sight,
        Stock,
        Grip,
        Laser,
        Underbarrel
    }

    [CreateAssetMenu(fileName = "AttachmentData", menuName = "BloodStrike/Attachment Data")]
    public class AttachmentData : ScriptableObject
    {
        public string displayName = "Compensator";
        public AttachmentSlot slot = AttachmentSlot.Muzzle;

        [TextArea]
        public string balanceNotes = "PROPOSED defaults — not canonical, awaiting user approval.";

        public float damageMultiplier = 1f;
        public float recoilMultiplier = 1f;
        public float rpmMultiplier = 1f;
        public float adsTimeMultiplier = 1f;
        public float moveSpeedMultiplier = 1f;
        public float spreadAdsMultiplier = 1f;
        public int magazineSizeBonus;
    }
}
