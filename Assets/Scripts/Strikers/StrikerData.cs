// Баланс страйкера. Канон из промта §5: Ethan — барьер 400 HP / 30 сек.
// Остальные цифры — PROPOSED, ждут утверждения пользователя.
using UnityEngine;

namespace BloodStrikeClone.Strikers
{
    [CreateAssetMenu(fileName = "StrikerData", menuName = "BloodStrike/Striker Data")]
    public class StrikerData : ScriptableObject
    {
        public string displayName = "Ethan";
        public string activeAbilityName = "Protection Matrix";
        public string passiveAbilityName = "Power Slide";

        [TextArea]
        public string balanceNotes = "Barrier 400 HP / 30 s is canonical (prompt §5). Other numbers are PROPOSED.";

        [Header("Активная способность")]
        public float activeCooldownSeconds = 45f;
        public float barrierHealth = 400f;
        public float barrierDurationSeconds = 30f;
        public float barrierWidth = 3f;
        public float barrierHeight = 2.5f;

        [Header("Пассивная способность")]
        public float powerSlideMultiplier = 1.6f;
    }
}
