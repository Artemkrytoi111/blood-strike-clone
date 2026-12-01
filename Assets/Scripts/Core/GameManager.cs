// Координатор игры: состояния (меню → матч → конец), синглтон.
// Лобби — Фаза 5; Фаза 1 стартует матч сразу.
using BloodStrikeClone.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BloodStrikeClone.Core
{
    public enum GameState
    {
        Menu,
        Playing,
        Ended
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; } = GameState.Menu;
        public GameObject MatchWinner { get; private set; }

        private MatchManager _matchManager;
        private HUDController _hud;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _matchManager = GetComponent<MatchManager>();
            _hud = FindFirstObjectByType<HUDController>();
        }

        private void Start()
        {
            StartMatch();
        }

        public void StartMatch()
        {
            State = GameState.Playing;
        }

        public void EndMatch(GameObject winner)
        {
            if (State == GameState.Ended)
            {
                return;
            }

            State = GameState.Ended;
            MatchWinner = winner;
            _hud?.ShowEndScreen(winner);
        }

        private void Update()
        {
            // R после конца матча — рестарт сцены.
            if (State == GameState.Ended && UnityEngine.InputSystem.Keyboard.current != null
                && UnityEngine.InputSystem.Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
}
