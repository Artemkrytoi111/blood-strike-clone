// Менеджер матча Фазы 1: 10 игроков (1 человек + 9 ботов), респаун 2 сек,
// гонка убийств до 10 (ArenaMode). Строит ботов в коде — без префабов.
using System.Collections.Generic;
using BloodStrikeClone.Logic;
using BloodStrikeClone.Modes;
using BloodStrikeClone.Player;
using BloodStrikeClone.UI;
using BloodStrikeClone.Weapons;
using UnityEngine;

namespace BloodStrikeClone.Core
{
    public class MatchManager : MonoBehaviour
    {
        public int botCount = 9;
        public float matchDurationSeconds = 300f;

        public bool IsMatchOver { get; private set; }
        public float RemainingTime { get; private set; }
        public GameObject LocalPlayer { get; private set; }

        private GameModeBase _mode;
        private HUDController _hud;
        private readonly List<GameObject> _players = new();
        private readonly Dictionary<GameObject, RespawnTimer> _respawnTimers = new();
        private readonly Dictionary<GameObject, int> _kills = new();

        private void Awake()
        {
            _mode = GetComponent<GameModeBase>();
            if (_mode == null)
            {
                _mode = gameObject.AddComponent<ArenaMode>();
            }

            RemainingTime = matchDurationSeconds;
        }

        private void Start()
        {
            _hud = FindFirstObjectByType<HUDController>();

            GameObject player = GameObject.FindWithTag("Player");
            if (player == null)
            {
                Debug.LogError("[MatchManager] No GameObject tagged 'Player' in the scene.");
                return;
            }

            LocalPlayer = player;
            RegisterPlayer(player, isLocalPlayer: true);
            SpawnBots();
            _mode.OnMatchStart();
        }

        private void Update()
        {
            if (IsMatchOver)
            {
                return;
            }

            RemainingTime -= Time.deltaTime;
            if (RemainingTime <= 0f)
            {
                RemainingTime = 0f;
                EndMatchByTimer();
                return;
            }

            TickRespawns(Time.deltaTime);
        }

        public int GetKills(GameObject player)
        {
            return player != null && _kills.TryGetValue(player, out int kills) ? kills : 0;
        }

        private void RegisterPlayer(GameObject player, bool isLocalPlayer)
        {
            _players.Add(player);
            _kills[player] = 0;
            _respawnTimers[player] = new RespawnTimer();
            if (_mode is ArenaMode arena)
            {
                arena.RegisterPlayer(player);
            }

            HealthController health = player.GetComponent<HealthController>();
            if (health != null)
            {
                health.OnDied += OnPlayerDied;
            }

            if (isLocalPlayer)
            {
                WeaponData primary = Resources.Load<WeaponData>("Weapons/M4A1");
                WeaponData secondary = Resources.Load<WeaponData>("Weapons/MP7");
                WeaponSwitcher switcher = player.GetComponent<WeaponSwitcher>();
                switcher?.Initialize(primary, secondary);
            }
        }

        private void SpawnBots()
        {
            GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("BotSpawn");
            WeaponData botWeapon = Resources.Load<WeaponData>("Weapons/M4A1");
            Transform playerTransform = LocalPlayer != null ? LocalPlayer.transform : null;

            for (int i = 0; i < botCount; i++)
            {
                Vector3 spawn = spawnPoints.Length > 0
                    ? spawnPoints[i % spawnPoints.Length].transform.position
                    : new Vector3(Random.Range(-20f, 20f), 0f, Random.Range(-20f, 20f));

                GameObject bot = AI.BotFactory.BuildBot($"Bot_{i + 1:D2}", spawn, playerTransform, botWeapon);
                RegisterPlayer(bot, isLocalPlayer: false);
            }
        }

        private void OnPlayerDied(HealthController health)
        {
            GameObject victim = health.gameObject;
            GameObject killer = health.LastAttacker;

            if (killer != null && killer != victim && _kills.ContainsKey(killer))
            {
                _kills[killer]++;
            }

            int killerKills = killer != null ? GetKills(killer) : 0;
            _hud?.ShowMessage(killer != null
                ? $"{killer.name} eliminated {victim.name}"
                : $"{victim.name} died");

            victim.SetActive(false);
            _respawnTimers[victim].Kill();

            if (_mode.OnElimination(victim, killer, killerKills))
            {
                EndMatch(killer);
            }
        }

        private void TickRespawns(float deltaTime)
        {
            foreach (GameObject player in _players)
            {
                RespawnTimer timer = _respawnTimers[player];
                if (!timer.IsDead)
                {
                    continue;
                }

                timer.RespawnAllowed = _mode.RespawnAllowed && !IsMatchOver;
                timer.Tick(deltaTime);
                if (timer.IsReady && !player.activeSelf)
                {
                    RespawnPlayer(player);
                }
            }
        }

        private void RespawnPlayer(GameObject player)
        {
            GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("BotSpawn");
            Vector3 spawn = spawnPoints.Length > 0
                ? spawnPoints[Random.Range(0, spawnPoints.Length)].transform.position
                : Vector3.zero;

            if (player == LocalPlayer)
            {
                GameObject playerSpawn = GameObject.FindWithTag("PlayerSpawn");
                if (playerSpawn != null)
                {
                    spawn = playerSpawn.transform.position;
                }
            }

            player.transform.position = spawn;
            player.transform.rotation = Quaternion.identity;

            HealthController health = player.GetComponent<HealthController>();
            health?.ResetHealth();
            player.GetComponent<ArmorController>()?.ResetArmor();

            // Возрождённый игрок получает M4A1 (канон с 10.11.2026, промт §9).
            WeaponData m4 = Resources.Load<WeaponData>("Weapons/M4A1");
            player.GetComponent<WeaponSwitcher>()?.GiveWeapon(m4);

            player.SetActive(true);
        }

        private void EndMatch(GameObject winner)
        {
            if (IsMatchOver)
            {
                return;
            }

            IsMatchOver = true;
            GameManager.Instance?.EndMatch(winner);
        }

        private void EndMatchByTimer()
        {
            GameObject winner = _mode.GetWinnerByTimer();
            EndMatch(winner);
        }
    }
}
