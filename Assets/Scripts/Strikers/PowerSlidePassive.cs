// Пассивка Ethan: следующий слайд намного быстрее.
// Работает всегда: ставит постоянный множитель скорости слайда.
// PROPOSED: множитель 1.6.
using BloodStrikeClone.Player;
using UnityEngine;

namespace BloodStrikeClone.Strikers
{
    public class PowerSlidePassive : AbilityBase
    {
        public void Initialize(GameObject owner, StrikerData data)
        {
            SlideController slide = owner.GetComponent<SlideController>();
            if (slide != null && data != null)
            {
                slide.PassiveSpeedMultiplier = data.powerSlideMultiplier;
            }
        }

        public override bool TryActivate()
        {
            // Пассивка не активируется вручную — всегда включена.
            return false;
        }
    }
}
