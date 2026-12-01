// Базовый режим игры: правила респауна, победы, таймеры.
// Конкретные режимы — подклассы (ArenaMode — Фаза 1, остальные — Фаза 4).
using UnityEngine;

namespace BloodStrikeClone.Modes
{
    public abstract class GameModeBase : MonoBehaviour
    {
        /// <summary>Разрешён ли респаун в текущем состоянии режима.</summary>
        public virtual bool RespawnAllowed => true;

        /// <summary>Вызывается при элиминации. Возвращает true, если матч окончен.</summary>
        public abstract bool OnElimination(GameObject victim, GameObject killer, int killerKills);

        /// <summary>Победитель по истечении таймера (null — ничья).</summary>
        public abstract GameObject GetWinnerByTimer();

        public virtual void OnMatchStart()
        {
        }
    }
}
