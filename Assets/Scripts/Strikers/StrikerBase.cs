// Страйкер: 2 способности — активная (вручную, на кулдауне)
// и пассивная (работает весь матч). Уровень 3 и 5 усиливают
// способности — прокачка в Фазе 5.
using UnityEngine;

namespace BloodStrikeClone.Strikers
{
    public abstract class StrikerBase : MonoBehaviour
    {
        public StrikerData Data { get; protected set; }
        public AbilityBase ActiveAbility { get; protected set; }
        public AbilityBase PassiveAbility { get; protected set; }

        /// <summary>Уровень страйкера (1 — базовый; 3 и 5 усиливают способности, Фаза 5).</summary>
        public int Level { get; protected set; } = 1;

        public void ActivateAbility()
        {
            ActiveAbility?.TryActivate();
        }

        protected void LoadData(string strikerName)
        {
            Data = Resources.Load<StrikerData>($"Strikers/{strikerName}");
        }
    }
}
