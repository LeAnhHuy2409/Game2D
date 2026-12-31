# Captain Blaster

A 2D Space Shooter game built with **Unity**. Players pilot a spaceship, dodge incoming meteors, and shoot them down from above to rack up points.

## Technical Overview

- **Engine:** Unity `6000.6.4f1`
- **Render Pipeline:** Universal Render Pipeline 2D (`com.unity.render-pipelines.universal`)
- **Key Packages:**
  - `com.unity.2d.*` (Sprite, Animation, Tilemap, SpriteShape, Aseprite, PSDImporter)
  - `com.unity.inputsystem`
  - `com.unity.ugui`
  - `com.unity.visualscripting`

## Gameplay & Controls

| Action | Controls | Description |
| --- | --- | --- |
| Move Spaceship | `W A S D` or Arrow Keys (`Horizontal` / `Vertical`) | Move freely within screen bounds (`xLimit = 7`, `yLimit = 5`, `speed = 10`) |
| Shoot Laser | `Space` (`Jump`) | Fire a laser projectile forward with a `reload = 0.5s` cooldown |

### Core Mechanics
- **Infinite Scrolling Background (`BackgroundScroll.cs`):** Continuously scrolls the space backdrop vertically (`speed = -2`).
- **Meteor Spawning (`SpawnMeteor.cs` & `meteor.cs`):** Spawns meteors at random X positions (`-7` to `7`) every `1–3s` with randomized downward speed (`-1` to `-5`).
- **Collision & Scoring (`Bullet.cs`, `ShipControl.cs`, `GameManager.cs`):**
  - Laser hits destroy meteors, play an explosion sound (`AudioSource`), and increment the score (`AddScore()`).
  - Colliding with a meteor triggers `GameOver()`, stops the background music, displays the Game Over text, and pauses time (`Time.timeScale = 0`), with replay support via `PlayAgain()`.
- **Out-of-Bounds Cleanup (`Shredder.cs`):** Destroys off-screen bullets and meteors to keep performance clean.

## Project Structure

```text
Captain Blaster/
├── Assets/
│   ├── Animation/       # Animations & Animator Controllers (ship, meteor)
│   ├── Audio/           # Background music & SFX (looper, quick_laser, xxplosion)
│   ├── Prefabs/         # Bullet and meteor prefabs (bullet_0, meteor_0)
│   ├── Scenes/          # Main scene (SampleScene.unity)
│   ├── Scripts/         # C# scripts (GameManager, ShipControl, Bullet, meteor, SpawnMeteor, BackgroundScroll, Shredder)
│   ├── Settings/        # URP 2D & Input System configuration
│   └── Sprites/         # Spaceship, laser, meteor, and starry sky sprites
├── Packages/
└── ProjectSettings/
```

## Getting Started

1. Open **Unity Hub** and install **Unity `6000.6.4f1`**.
2. Click **Add → Add project from disk** and select the `Captain Blaster/` folder.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play** to start playing.
