# Starbound Escape

A 2D Action Platformer with **Roguelike** elements built in **Unity**. Players choose a character and fight across multiple maps featuring diverse enemies, bosses, power-up items, and real-time escalating difficulty.

## Technical Overview

- **Engine:** Unity `6000.6.4f1`
- **Render Pipeline:** Universal Render Pipeline 2D (`com.unity.render-pipelines.universal`)
- **Key Packages:**
  - `com.unity.inputsystem` (`1.20.0`)
  - `com.unity.cinemachine` (`6.6.0`)
  - `com.unity.2d.*` (Animation, Aseprite, PSDImporter, Tilemap, SpriteShape)
  - `com.unity.timeline` (`6.6.0`)
  - `com.unity.ugui` & UI Toolkit (`UIDocument`)

## Key Features

- **Character Selection (`CharacterSelectionController.cs`):** Choose between 2 playable characters—**Astronaut** and **Bandit**—in `CharacterSelectScene.unity`.
- **Hybrid Melee & Ranged Combat (`PlayerController.cs`):**
  - Melee attack (`Slash`, `1s` cooldown) and ranged gunplay (`Shoot`, 5-round magazine, `2s` reload).
  - Supports ladder climbing (`climbableLayer`), object interaction (`IInteractable`), item drops (`ItemDrop`, `ItemData`), chests (`Chest`, `RareChest`), shrines (`ShrineGresha`), teleport portals (`TeleportPortal`), and hazards (`SpikeTrap`).
- **Roguelike Progression & Cross-Level Persistence (`GameManager.cs`):**
  - Persists player health, gold, and collected items across stages (`SavedPlayerData`).
  - Dynamic difficulty scaling over elapsed playtime (`EASY` → `MEDIUM` → `HARD` → `NIGHTMARE` → `LUNATIC`).
- **Diverse Enemies & Bosses:**
  - Standard enemies: `BugEnemyController`, `ClaymanController`, `GolemController`, `ImpController`, and more.
  - Bosses: `BossController`, `BossImpController`, `BossLizardController`, `BossController5`, and more.

## Level Progression (Build Settings)

1. `Assets/Scenes/SplashScreen.unity`
2. `Assets/Scenes/Menu.unity`
3. `Assets/Scenes/CharacterSelectScene.unity`
4. `Assets/Scenes/Map 1.unity`
5. `Assets/Scenes/Map 2 (Huyen).unity`
6. `Assets/Scenes/Map 3.unity`
7. `Assets/Scenes/Map 4(Quyen).unity`
8. `Assets/Scenes/Map 5(LanAnh.unity`

## Default Controls

As configured in `PlayerController.cs`:

| Action | Keyboard / Mouse |
| --- | --- |
| Move / Climb Ladder | `W A S D` or Arrow Keys |
| Jump | `Space`, `W`, or `Up Arrow` |
| Shoot | `Left Click`, `J`, or `E` |
| Melee Slash | `Right Click`, `K`, or `Q` |
| Interact (Chest, Shrine, Portal) | `F` or `E` |

## Project Structure

```text
Starbound Escape/
├── Assets/
│   ├── Scenes/          # SplashScreen, Menu, CharacterSelectScene, and Map 1 -> 5
│   ├── Scripts/
│   │   ├── Core/        # GameManager, AudioManager, ParallaxBackground, SimpleObjectPooler
│   │   ├── Enemy/       # Enemy and Boss controllers
│   │   ├── EnemySpawn/  # EnemySpawner
│   │   ├── Interactable/# Chest, RareChest, ShrineGresha, TeleportPortal, ItemData, ItemDrop
│   │   ├── Player/      # PlayerController, PlayerStats, PlayerInventory, PlayerSpawner, Projectile
│   │   ├── UI/          # SplashScreenController, MainMenuController, CharacterSelectionController, UIManager
│   │   └── Bẫy/         # SpikeTrap
│   ├── Map2/, Map3_th/, Map5_lanh/  # Stage-specific assets and scripts
│   └── Settings/        # URP 2D & Input System configuration
├── Packages/
└── ProjectSettings/
```

## Getting Started

1. Open **Unity Hub** with **Unity `6000.6.4f1`**.
2. Click **Add → Add project from disk** and open the `Starbound Escape/` folder.
3. Open `Assets/Scenes/SplashScreen.unity` (or `Assets/Scenes/Menu.unity`) and press **Play**.
