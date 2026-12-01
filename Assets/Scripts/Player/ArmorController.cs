// Броня: пластины поглощают урон раньше HP. PROPOSED: максимум 100.
// Порядок урона: броня → HP (промт §7).
using UnityEngine;

namespace BloodStrikeClone.Player
{
    public class ArmorController : MonoBehaviour
    {
        public const float MaxArmor = 100f;

        public float Armor { get; private set; }

        public void AddArmor(float amount)
        {
            Armor = Mathf.Min(MaxArmor, Armor + Mathf.Max(0f, amount));
        }

        /// <summary>Поглотить урон бронёй. Возвращает урон, дошедший до HP.</summary>
        public float AbsorbDamage(float damage)
        {
            float absorbed = Mathf.Min(Armor, Mathf.Max(0f, damage));
            Armor -= absorbed;
            return damage - absorbed;
        }

        public void ResetArmor()
        {
            Armor = 0f;
        }
    }
}
