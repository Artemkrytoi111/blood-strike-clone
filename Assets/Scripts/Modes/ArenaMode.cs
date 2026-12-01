// Арена Фазы 1: гонка убийств. Первый до 10 элиминаций побеждает;
// если время вышло — побеждает тот, у кого больше убийств.
// PROPOSED: 10 убийств и 5 минут — условие победы Фазы 1, не канон.
// Респаун — 2 секунды (канон), всегда разрешён до конца матча.
using System.Collections.Generic;
using UnityEngine;

namespace BloodStrikeClone.Modes
{
    public class ArenaMode : GameModeBase
    {
        public int killsToWin = 10;

        private readonly Dictionary<GameObject, int> _kills = new();

        public void RegisterPlayer(GameObject player)
        {
            if (player != null && !_kills.ContainsKey(player))
            {
                _kills[player] = 0;
            }
        }

        public int GetKills(GameObject player)
        {
            return player != null && _kills.TryGetValue(player, out int kills) ? kills : 0;
        }

        public override bool OnElimination(GameObject victim, GameObject killer, int killerKills)
        {
            if (killer != null)
            {
                _kills[killer] = killerKills;
            }

            return killer != null && killerKills >= killsToWin;
        }

        public override GameObject GetWinnerByTimer()
        {
            GameObject winner = null;
            int best = -1;
            foreach (KeyValuePair<GameObject, int> entry in _kills)
            {
                if (entry.Value > best)
                {
                    best = entry.Value;
                    winner = entry.Key;
                }
            }

            return winner;
        }
    }
}
