# Blood Strike Clone — Unity 6 + Blender 4.x

Mechanics-faithful fan remake of Blood Strike (NetEase). All models, textures
and sounds are original, made from scratch in Blender or from open CC0/MIT
sources. No ripped game files, no copied code, art or audio from the game.

## Phase 1 — MVP (this commit)

- FPS core: movement, sprint, crouch, slide (slide-shoot, slide-cancel),
  parkour (vault, wall-run), shooting with recoil pattern, ADS, reload.
- Health 100 HP, armor plates, healing (bandage/medkit, interrupted by damage).
- Striker Ethan: Protection Matrix barrier (400 HP / 30 s, canonical) +
  Power Slide passive.
- Weapons: M4A1, MP7, Kar98k + attachments (Compensator, Extended Magazine,
  Red Dot Sight). Balance numbers are **PROPOSED defaults** (see
  `Assets/Resources/`) — they are not canonical and await user approval.
- Arena mode: 10 players (you + 9 bots), respawn 2 s (canonical), first to
  10 eliminations wins, 5-minute timer.
- Map: Apex Arena (`Assets/Scenes/ApexArena.unity`).
- EditMode tests for the pure game logic (`Assets/Tests/EditMode`).

## Setup (Windows)

1. Install **Unity 6** (6000.0.23f1 or newer) via Unity Hub.
2. Clone the repo: `git clone https://github.com/Artemkrytoi111/blood-strike-clone.git`
3. Open the folder in Unity Hub → **Open**. First import downloads URP,
   Input System, TextMeshPro and the Test Framework (needs internet).
4. Open the scene `Assets/Scenes/ApexArena.unity` and press **Play**.

## Controls (PC)

| Key | Action |
|---|---|
| WASD | Move |
| Shift | Sprint |
| Space | Jump / vault over low obstacles |
| C / Ctrl | Crouch / slide (while sprinting) |
| Q / E | Lean |
| Mouse | Look, LMB fire, RMB aim (ADS) |
| R | Reload |
| 1 / 2 | Switch weapon (M4A1 / MP7) |
| 4 | Striker ability (Protection Matrix) |
| H / J | Bandage / medkit |
| R (after match end) | Restart match |

## Project layout

- `Assets/Scripts/Core` — GameManager, MatchManager, damage/TTK/respawn logic
- `Assets/Scripts/Player` — FPS controller, movement, slide, parkour, health
- `Assets/Scripts/Weapons` — weapons, attachments, recoil, ADS
- `Assets/Scripts/Strikers` — Ethan + abilities
- `Assets/Scripts/AI` — bots (patrol / chase / attack)
- `Assets/Scripts/Modes` — game modes (Arena in Phase 1)
- `Assets/Scripts/UI` — runtime-built HUD
- `Assets/Resources/Weapons|Attachments|Strikers` — balance ScriptableObjects
- `Assets/Tests/EditMode` — NUnit tests for pure logic
- `Blender/` — .blend sources (Phase 2)

## Known Phase 1 limitations

- Weapon viewmodels are placeholder cubes; real Blender FBX models come in Phase 2.
- No lobby, no network (Netcode for GameObjects arrives in Phase 3),
  no URP render pipeline asset yet — the project opens with the built-in
  renderer; create a Universal Render Pipeline Asset in
  Edit → Project Settings → Graphics when you want URP visuals.
- Bot difficulty is fixed (reaction 0.5 s, accuracy 0.45) — tunable in `BotBrain`.

## License

Code in this repo is original work for a fan remake. Blood Strike is a
trademark of NetEase. This project is not affiliated with or endorsed by
NetEase.
