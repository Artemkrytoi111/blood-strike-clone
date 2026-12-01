// Обвесы на стволе: один обвес на слот. Множители перемножаются,
// бонус к магазину суммируется. Фаза 1: слоты Barrel/Muzzle/Magazine/
// Sight/Stock/Grip/Laser/Underbarrel, радиальное меню — Фаза 5.
using System.Collections.Generic;
using UnityEngine;

namespace BloodStrikeClone.Weapons
{
    public class AttachmentSystem
    {
        private readonly Dictionary<AttachmentSlot, AttachmentData> _equipped = new();

        public void Equip(AttachmentData attachment)
        {
            if (attachment == null)
            {
                return;
            }

            _equipped[attachment.slot] = attachment;
        }

        public void Remove(AttachmentSlot slot)
        {
            _equipped.Remove(slot);
        }

        public AttachmentData GetEquipped(AttachmentSlot slot)
        {
            return _equipped.TryGetValue(slot, out AttachmentData data) ? data : null;
        }

        public float DamageMultiplier => Product(a => a.damageMultiplier);
        public float RecoilMultiplier => Product(a => a.recoilMultiplier);
        public float RpmMultiplier => Product(a => a.rpmMultiplier);
        public float AdsTimeMultiplier => Product(a => a.adsTimeMultiplier);
        public float MoveSpeedMultiplier => Product(a => a.moveSpeedMultiplier);
        public float SpreadAdsMultiplier => Product(a => a.spreadAdsMultiplier);

        public int MagazineSizeBonus
        {
            get
            {
                int bonus = 0;
                foreach (AttachmentData data in _equipped.Values)
                {
                    bonus += data.magazineSizeBonus;
                }

                return bonus;
            }
        }

        private float Product(System.Func<AttachmentData, float> pick)
        {
            float result = 1f;
            foreach (AttachmentData data in _equipped.Values)
            {
                result *= pick(data);
            }

            return result;
        }
    }
}
