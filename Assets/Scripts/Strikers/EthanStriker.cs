// Ethan: активная — Protection Matrix (барьер 400 HP / 30 сек, канон),
// пассивная — Power Slide (следующий слайд быстрее).
using UnityEngine;

namespace BloodStrikeClone.Strikers
{
    public class EthanStriker : StrikerBase
    {
        private void Awake()
        {
            LoadData("Ethan");
            if (Data == null)
            {
                Debug.LogError("[EthanStriker] StrikerData 'Ethan' not found in Resources/Strikers.");
                return;
            }

            var active = gameObject.AddComponent<ProtectionMatrixAbility>();
            active.Initialize(gameObject, Data);
            ActiveAbility = active;

            var passive = gameObject.AddComponent<PowerSlidePassive>();
            passive.Initialize(gameObject, Data);
            PassiveAbility = passive;
        }
    }
}
