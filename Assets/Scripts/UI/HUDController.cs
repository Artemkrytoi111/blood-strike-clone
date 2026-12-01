// HUD Фазы 1: строится кодом (без сцены UI). HP, броня, патроны,
// таймер, убийства, кулдаун способности, сообщения, экран конца матча.
// Полноценное лобби и меню — Фаза 5.
using BloodStrikeClone.Core;
using BloodStrikeClone.Player;
using BloodStrikeClone.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace BloodStrikeClone.UI
{
    public class HUDController : MonoBehaviour
    {
        private Text _healthText;
        private Text _armorText;
        private Text _ammoText;
        private Text _timerText;
        private Text _killsText;
        private Text _abilityText;
        private Text _messageText;
        private Text _crosshairText;
        private Text _centerText;

        private PlayerController _player;
        private MatchManager _matchManager;
        private GameManager _gameManager;
        private float _messageTimer;

        private void Awake()
        {
            BuildUI();
        }

        private void Start()
        {
            _player = FindFirstObjectByType<PlayerController>();
            _matchManager = FindFirstObjectByType<MatchManager>();
            _gameManager = FindFirstObjectByType<GameManager>();
        }

        public void ShowMessage(string message)
        {
            if (_messageText == null)
            {
                return;
            }

            _messageText.text = message;
            _messageTimer = 3f;
        }

        public void ShowEndScreen(GameObject winner)
        {
            if (_centerText == null)
            {
                return;
            }

            bool localWon = _matchManager != null && winner == _matchManager.LocalPlayer;
            string title = localWon ? "VICTORY" : winner == null ? "DRAW" : "DEFEAT";
            _centerText.text = $"{title}\nWinner: {(winner != null ? winner.name : "—")}\nPress R to restart";
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            if (_messageTimer > 0f)
            {
                _messageTimer -= Time.deltaTime;
                if (_messageTimer <= 0f && _messageText != null)
                {
                    _messageText.text = string.Empty;
                }
            }

            if (_player == null || _gameManager == null)
            {
                return;
            }

            if (_healthText != null && _player.Health != null)
            {
                _healthText.text = $"HP {_player.Health.Health:0}";
            }

            if (_armorText != null && _player.Armor != null)
            {
                _armorText.text = $"ARMOR {_player.Armor.Armor:0}";
            }

            if (_ammoText != null && _player.WeaponSwitcher?.CurrentWeapon != null)
            {
                WeaponBase weapon = _player.WeaponSwitcher.CurrentWeapon;
                _ammoText.text = weapon.IsReloading
                    ? "RELOADING..."
                    : $"{weapon.Data.displayName}  {weapon.AmmoInMagazine} / ∞";
            }

            if (_timerText != null && _matchManager != null)
            {
                int seconds = Mathf.CeilToInt(_matchManager.RemainingTime);
                _timerText.text = $"{seconds / 60:0}:{seconds % 60:00}";
            }

            if (_killsText != null && _matchManager?.LocalPlayer != null)
            {
                _killsText.text = $"KILLS {_matchManager.GetKills(_matchManager.LocalPlayer)} / 10";
            }

            if (_abilityText != null && _player.Striker?.ActiveAbility != null)
            {
                var ability = _player.Striker.ActiveAbility;
                _abilityText.text = ability.IsReady
                    ? "[4] Protection Matrix — READY"
                    : $"[4] Protection Matrix — {ability.RemainingCooldown:0}s";
            }
        }

        private void BuildUI()
        {
            GameObject canvasObject = new GameObject("HUDCanvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();

            _crosshairText = CreateText(canvasObject.transform, "Crosshair", "+",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 28);
            _healthText = CreateText(canvasObject.transform, "Health", "HP 100",
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(140f, 30f), 22);
            _armorText = CreateText(canvasObject.transform, "Armor", "ARMOR 0",
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(140f, 60f), 22);
            _ammoText = CreateText(canvasObject.transform, "Ammo", "M4A1  30 / ∞",
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-180f, 30f), 22);
            _timerText = CreateText(canvasObject.transform, "Timer", "5:00",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), 24);
            _killsText = CreateText(canvasObject.transform, "Kills", "KILLS 0 / 10",
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-160f, -30f), 22);
            _abilityText = CreateText(canvasObject.transform, "Ability", string.Empty,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 70f), 18);
            _messageText = CreateText(canvasObject.transform, "Message", string.Empty,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), 18);
            _centerText = CreateText(canvasObject.transform, "Center", string.Empty,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 80f), 32);
        }

        private static Text CreateText(
            Transform parent, string name, string content,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, int fontSize)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text text = textObject.AddComponent<Text>();
            text.text = content;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = TextAnchor.MiddleCenter;

            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(320f, 40f);
            return text;
        }
    }
}
